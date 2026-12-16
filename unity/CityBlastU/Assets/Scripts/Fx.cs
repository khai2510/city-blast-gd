// Pooled stylized 3D VFX for CityBlast (Built-in Render Pipeline — pre-v2 baseline kept untouched while new VFX animations await approval):
using UnityEngine;

namespace CityBlast
{
    public class Fx : MonoBehaviour
    {
        public static Fx I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; }

        public bool reduceMotion;

        ParticleSystem core, fire, ring, groundRing, smoke, dust, sparks, chips, scorch, motes;
        Texture2D soft, puff, ringTex, chipTex, blot;
        Light blastLight;
        float lightIntensity;
        int scorchN;

        static readonly Color DustA = new Color32(0xE8, 0xCF, 0xA6, 255);
        static readonly Color DustB = new Color32(0xC9, 0xA2, 0x7A, 255);
        static readonly Color FireHot = new Color32(0xFF, 0xF4, 0xDC, 255);
        static readonly Color FireGold = new Color32(0xFF, 0xCB, 0x2E, 255);
        static readonly Color FireOrange = new Color32(0xFD, 0x70, 0x2A, 255);
        static readonly Color SmokeDark = new Color32(0x4F, 0x5A, 0x68, 220);

        void Awake()
        {
            I = this;
            soft = MakeTex(64, (x, y) => { float r = Mathf.Sqrt(x * x + y * y); float a = Mathf.Clamp01(1f - r); return a * a; });
            puff = MakeTex(64, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), ang = Mathf.Atan2(y, x);
                float bump = 0.86f + 0.10f * Mathf.Sin(ang * 4f + 0.5f) + 0.06f * Mathf.Cos(ang * 7f);
                return Mathf.Clamp01((bump - r) / 0.45f);
            });
            ringTex = MakeTex(128, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y);
                return Mathf.Clamp01(1f - Mathf.Abs(r - 0.84f) / 0.10f);
            });
            chipTex = MakeTex(32, (x, y) =>
            {
                float m = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
                return m < 0.78f ? 1f : Mathf.Clamp01((0.92f - m) / 0.14f);
            });
            blot = MakeTex(64, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                float e = 0.76f + 0.12f * Mathf.Sin(a * 5f) + 0.08f * Mathf.Sin(a * 11f + 1f);
                return Mathf.Clamp01((e - r) / 0.25f) * 0.55f;
            });

            core = Sys("core", soft, 0.24f, ParticleSystemRenderMode.Billboard, 30, additive: true, shrinkToZero: true, expandRing: false, gravity: 0f);
            fire = Sys("fire", puff, 0.42f, ParticleSystemRenderMode.Billboard, 90, additive: true, shrinkToZero: false, expandRing: false, gravity: -0.25f, spin: true);
            ring = Sys("ring", ringTex, 0.42f, ParticleSystemRenderMode.Billboard, 28, additive: true, shrinkToZero: false, expandRing: true, gravity: 0f);
            groundRing = Sys("groundRing", ringTex, 0.46f, ParticleSystemRenderMode.HorizontalBillboard, 32, additive: true, shrinkToZero: false, expandRing: true, gravity: 0f);
            sparks = Sys("sparks", soft, 0.52f, ParticleSystemRenderMode.Stretch, 180, additive: true, shrinkToZero: true, expandRing: false, gravity: 1.45f);

            smoke = Sys("smoke", puff, 1.05f, ParticleSystemRenderMode.Billboard, 150, additive: false, shrinkToZero: false, expandRing: false, gravity: -0.18f, spin: true);
            dust = Sys("dust", puff, 1.9f, ParticleSystemRenderMode.Billboard, 220, additive: false, shrinkToZero: false, expandRing: false, gravity: -0.05f, spin: true);
            chips = Sys("chips", chipTex, 1.15f, ParticleSystemRenderMode.Billboard, 240, additive: false, shrinkToZero: true, expandRing: false, gravity: 1.85f, spin: true);
            scorch = Sys("scorch", blot, 9999f, ParticleSystemRenderMode.HorizontalBillboard, 28, additive: false, shrinkToZero: false, expandRing: false, gravity: 0f);
            scorch.GetComponent<ParticleSystemRenderer>().sortingFudge = 50;

            motes = BuildAmbientMotes();

            var lg = new GameObject("fx blastLight");
            lg.transform.SetParent(transform);
            blastLight = lg.AddComponent<Light>();
            blastLight.type = LightType.Point;
            blastLight.color = new Color32(0xFF, 0x9C, 0x3D, 255);
            blastLight.range = 26f;
            blastLight.intensity = 0f;
            blastLight.shadows = LightShadows.None;
            blastLight.enabled = false;
        }

        void Update()
        {
            if (lightIntensity > 0.01f && blastLight != null)
            {
                lightIntensity *= Mathf.Pow(0.0012f, Time.unscaledDeltaTime);
                blastLight.intensity = lightIntensity;
                if (lightIntensity <= 0.05f) { lightIntensity = 0f; blastLight.intensity = 0f; blastLight.enabled = false; }
            }
        }

        static Texture2D MakeTex(int n, System.Func<float, float, float> a)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    px[y * n + x] = new Color(1, 1, 1, a((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f));
            t.SetPixels(px); t.Apply(); return t;
        }

        static Material ParticleMat(Texture2D tex, bool additive)
        {
            Shader sh = null;
            if (additive)
            {
                sh = Shader.Find("Legacy Shaders/Particles/Additive");
                if (sh == null) sh = Shader.Find("Mobile/Particles/Additive");
            }
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh) { mainTexture = tex };
            return m;
        }

        ParticleSystem Sys(string name, Texture2D tex, float life, ParticleSystemRenderMode renderMode, int max, bool additive, bool shrinkToZero, bool expandRing, float gravity, bool spin = false)
        {
            var g = new GameObject("fx " + name);
            g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = max;
            main.startLifetime = life;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            if (spin) main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);

            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            if (name == "fire")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(FireHot, 0f), new GradientColorKey(FireGold, 0.28f), new GradientColorKey(FireOrange, 0.72f), new GradientColorKey(SmokeDark, 1f) },
                    new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.9f, 0.55f), new GradientAlphaKey(0f, 1f) });
            }
            else
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, name == "core" ? 0.35f : 0.32f), new GradientAlphaKey(0f, 1f) });
            }
            col.color = grad;

            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            if (expandRing)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.18f), new Keyframe(0.55f, 0.88f), new Keyframe(1f, 1.05f)));
            else if (shrinkToZero)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.65f, 0.7f), new Keyframe(1f, 0f)));
            else if (name == "smoke" || name == "dust" || name == "fire")
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.42f), new Keyframe(0.45f, 1f), new Keyframe(1f, 1.18f)));
            else
                sz.enabled = false;

            if (spin)
            {
                var rot = ps.rotationOverLifetime;
                rot.enabled = true;
                rot.z = new ParticleSystem.MinMaxCurve(-2.4f, 2.4f);
            }

            if (name == "sparks" || name == "chips")
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = name == "sparks" ? 0.08f : 0.04f;
                lim.limit = 32f;
            }

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ParticleMat(tex, additive);
            r.renderMode = renderMode;
            if (renderMode == ParticleSystemRenderMode.Stretch)
            {
                r.velocityScale = 0.09f;
                r.lengthScale = 1.6f;
            }
            ps.Play();
            return ps;
        }

        ParticleSystem BuildAmbientMotes()
        {
            var g = new GameObject("fx motes");
            g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.maxParticles = 18;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 7.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
            main.startColor = new Color(1f, 0.96f, 0.84f, 0.28f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var em = ps.emission; em.enabled = true; em.rateOverTime = 2.6f;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(24f, 14f, 24f);

            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(FireHot, 0f), new GradientColorKey(FireGold, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.32f, 0.25f), new GradientAlphaKey(0.28f, 0.75f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ParticleMat(soft, additive: false);
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        public void SetAmbientBounds(Vector3 center, float radius)
        {
            if (motes == null) return;
            motes.transform.position = center;
            var sh = motes.shape;
            float d = Mathf.Clamp(radius * 1.6f, 16f, 44f);
            sh.scale = new Vector3(d, Mathf.Clamp(radius * 0.9f, 10f, 22f), d);
            if (reduceMotion) motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            else if (!motes.isPlaying) motes.Play();
        }

        int N(float n) { return Mathf.Max(1, Mathf.RoundToInt(reduceMotion ? n * 0.5f : n)); }

        void Emit(ParticleSystem ps, Vector3 p, Vector3 v, float size, float life, Color c)
        {
            if (ps == null) return;
            var e = new ParticleSystem.EmitParams
            {
                position = p,
                velocity = v,
                startSize = size,
                startLifetime = life,
                startColor = c,
                applyShapeToPosition = false
            };
            ps.Emit(e, 1);
        }

        public void PlaceRing(Vector3 pos, float radius)
        {
            Emit(ring, pos, Vector3.zero, radius * 1.15f, 0.36f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.7f));
            Emit(groundRing, new Vector3(pos.x, Mathf.Max(0.06f, pos.y - 0.1f), pos.z), Vector3.zero, radius * 1.8f, 0.42f, new Color(FireOrange.r, FireOrange.g, FireOrange.b, 0.5f));
            for (int i = 0; i < N(6); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) + 0.3f;
                Emit(sparks, pos, d.normalized * Random.Range(3f, 6.5f), Random.Range(0.12f, 0.2f), Random.Range(0.22f, 0.34f), FireGold);
            }
        }

        public void Blast(Vector3 o, float R, int waveN, Color smokeTint)
        {
            float wk = Mathf.Min(1f, 1.7f / Mathf.Sqrt(Mathf.Max(1, waveN)));
            if (blastLight != null && !reduceMotion)
            {
                blastLight.transform.position = o + Vector3.up * 0.8f;
                blastLight.range = Mathf.Clamp(R * 5.5f, 18f, 34f);
                lightIntensity = Mathf.Max(lightIntensity, 5.8f * wk);
                blastLight.intensity = lightIntensity;
                blastLight.enabled = true;
            }

            Emit(core, o, Vector3.zero, 2.3f * R, 0.22f, FireHot);
            Emit(fire, o, Vector3.up * 0.6f, 2.1f * R, 0.38f, FireGold);
            for (int i = 0; i < N(4 * wk); i++)
            {
                var dir = Random.onUnitSphere;
                Emit(fire, o + dir * R * 0.22f, dir * Random.Range(1.2f, 3.2f) + Vector3.up * 1.2f, R * Random.Range(1.1f, 1.75f), Random.Range(0.32f, 0.48f), Color.Lerp(FireGold, FireOrange, Random.value));
            }

            Emit(ring, o, Vector3.zero, 3.6f * R, 0.4f, new Color(FireHot.r, FireHot.g, FireHot.b, 0.85f));
            if (o.y < 10f)
                Emit(groundRing, new Vector3(o.x, 0.08f, o.z), Vector3.zero, 4.0f * R, 0.48f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.65f));

            for (int i = 0; i < N(9 * wk); i++)
            {
                var col = Color.Lerp(SmokeDark, smokeTint, Random.Range(0.25f, 0.72f));
                col.a = 0.78f;
                Emit(smoke, o + Random.insideUnitSphere * R * 0.35f, new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(1.0f, 2.8f), Random.Range(-1.2f, 1.2f)), R * Random.Range(0.75f, 1.35f), Random.Range(0.75f, 1.15f), col);
            }

            for (int i = 0; i < N(18 * wk); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.15f;
                Emit(sparks, o + Random.insideUnitSphere * 0.4f, d.normalized * Random.Range(9f, 19f), Random.Range(0.14f, 0.26f), Random.Range(0.32f, 0.58f), Color.Lerp(FireHot, FireOrange, Random.value));
            }

            float n4 = 16f * Mathf.Min(1f, 2.2f / Mathf.Sqrt(Mathf.Max(1, waveN)));
            for (int i = 0; i < N(n4); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.38f;
                var dc = Color.Lerp(DustA, DustB, Random.value); dc.a = 0.62f;
                Emit(dust, o, d.normalized * Random.Range(1.8f, 4.4f), R * Random.Range(0.75f, 1.25f), Random.Range(1.4f, 2.0f), dc);
            }

            if (scorchN < 28 && o.y < 14f)
            {
                scorchN++;
                float k = Mathf.Clamp(1.15f - o.y / 14f, 0.5f, 1.15f);
                Emit(scorch, new Vector3(o.x, 0.03f, o.z), Vector3.zero, R * Random.Range(1.05f, 1.35f) * k, 9999f, new Color(0.14f, 0.11f, 0.09f, 0.9f));
            }
        }

        public void Chips(Vector3 o, Color c, float wk)
        {
            for (int i = 0; i < N(10 * wk); i++)
            {
                var v = Random.onUnitSphere * Random.Range(5f, 10f); v.y = Mathf.Abs(v.y) + 2.5f;
                Emit(chips, o, v, Random.Range(0.18f, 0.34f), Random.Range(0.75f, 1.1f), c);
            }
        }

        public void Break(Vector3 p, Color c, bool impact)
        {
            int count = N(impact ? 5 : 7);
            for (int i = 0; i < count; i++)
            {
                var d = Random.onUnitSphere;
                var vel = new Vector3(d.x, Mathf.Abs(d.y) * 0.9f + 0.35f, d.z).normalized * Random.Range(2.4f, 6.2f);
                var shade = Color.Lerp(c, Color.white, Random.Range(-0.15f, 0.12f)); shade.a = 1f;
                Emit(chips, p + Random.insideUnitSphere * 0.35f, vel, Random.Range(0.24f, 0.42f), Random.Range(0.85f, 1.25f), shade);
            }
            for (int i = 0; i < N(2); i++)
                Emit(dust, p, Random.insideUnitSphere * 0.9f + Vector3.up * 0.4f, Random.Range(1.5f, 2.2f), Random.Range(0.95f, 1.35f), new Color(DustA.r, DustA.g, DustA.b, 0.65f));
            if (impact)
                Emit(sparks, p, Random.onUnitSphere * 4.5f + Vector3.up * 2f, 0.16f, 0.22f, FireHot);
        }

        float landT; int landN;
        public void Landing(Vector3 p)
        {
            if (Time.time - landT > 0.09f) { landT = Time.time; landN = 0; }
            if (landN >= 7) return;
            landN++;
            var gp = new Vector3(p.x, 0.25f, p.z);
            for (int i = 0; i < N(3); i++)
            {
                var d = Random.onUnitSphere; d.y = 0.12f;
                Emit(dust, gp, d.normalized * Random.Range(1.4f, 2.6f), Random.Range(2.2f, 3.2f), Random.Range(1.1f, 1.5f), new Color(DustA.r, DustA.g, DustA.b, 0.58f));
            }
            Emit(groundRing, new Vector3(p.x, 0.06f, p.z), Vector3.zero, 3.2f, 0.38f, new Color(DustA.r, DustA.g, DustA.b, 0.42f));
        }

        public void SettleCloud(Vector3 c, float r)
        {
            for (int i = 0; i < N(7); i++)
                Emit(dust, c + new Vector3(Random.Range(-r, r), 0.5f, Random.Range(-r, r)), Random.insideUnitSphere * 0.5f, Random.Range(3.2f, 4.4f), Random.Range(1.4f, 1.9f), new Color(DustA.r, DustA.g, DustA.b, 0.52f));
        }

        public void SmokeColumn(Vector3 c)
        {
            for (int i = 0; i < N(24); i++)
                Emit(dust, c + new Vector3(Random.Range(-1.2f, 1.2f), 0.5f + i * 0.16f, Random.Range(-1.2f, 1.2f)), new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(3.2f, 4.8f), Random.Range(-0.4f, 0.4f)), Random.Range(4.8f, 6.6f), 2.1f, new Color(0.80f, 0.66f, 0.50f, 0.42f));
        }

        public void Fuse(Vector3 p)
        {
            for (int i = 0; i < N(3); i++)
                Emit(sparks, p, Random.onUnitSphere * 2.8f + Vector3.up * 1.8f, Random.Range(0.11f, 0.18f), Random.Range(0.22f, 0.36f), Color.Lerp(FireHot, FireGold, Random.value));
        }

        public void Clear()
        {
            foreach (var ps in new[] { core, fire, ring, groundRing, smoke, dust, sparks, chips, scorch })
                if (ps != null) ps.Clear();
            scorchN = 0;
            lightIntensity = 0f;
            if (blastLight != null) { blastLight.intensity = 0f; blastLight.enabled = false; }
        }
    }
}
