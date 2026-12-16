// 3D effects, after the web (base fxFlash / fxRing / dust / jBoom, feel Q4, materials-fx defaults; numbers in
// unity/PORT-NOTES.md §FX). One code-built ParticleSystem per look, emitted by hand (Emit), soft-circle and ring textures
// made at start, material on the built-in "Sprites/Default" shader (always in a build). Reduce motion halves the counts.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class Fx : MonoBehaviour
    {
        public static Fx I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        public bool reduceMotion;
        ParticleSystem fire, ring, smoke, dust, sparks, chips, scorch;
        Texture2D soft, ringTex, blot;
        int scorchN;
        static readonly Color DustA = new Color32(0xE8, 0xCF, 0xA6, 255), DustB = new Color32(0xC9, 0xA2, 0x7A, 255);

        void Awake()
        {
            I = this;
            soft = MakeTex(64, (x, y) => { float r = Mathf.Sqrt(x * x + y * y); return Mathf.Clamp01(1f - r) * Mathf.Clamp01(1f - r); });
            ringTex = MakeTex(128, (x, y) => { float r = Mathf.Sqrt(x * x + y * y); return Mathf.Clamp01(1f - Mathf.Abs(r - 0.82f) / 0.12f); });
            blot = MakeTex(64, (x, y) => { float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x); float e = 0.75f + 0.12f * Mathf.Sin(a * 5f) + 0.08f * Mathf.Sin(a * 11f + 1f); return Mathf.Clamp01((e - r) / 0.25f) * 0.55f; });
            fire = Sys("fire", soft, 0.37f, false, 60);
            ring = Sys("ring", ringTex, 0.4f, false, 20);
            smoke = Sys("smoke", soft, 0.8f, false, 120);
            dust = Sys("dust", soft, 2.0f, false, 160);
            sparks = Sys("sparks", soft, 0.35f, false, 80);
            chips = Sys("chips", soft, 1.0f, false, 160);
            scorch = Sys("scorch", blot, 9999f, true, 24);
        }

        static Texture2D MakeTex(int n, System.Func<float, float, float> a)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) px[y * n + x] = new Color(1, 1, 1, a((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f));
            t.SetPixels(px); t.Apply(); return t;
        }

        ParticleSystem Sys(string name, Texture2D tex, float life, bool flat, int max)
        {
            var g = new GameObject("fx " + name); g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.maxParticles = max; main.startLifetime = life;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, name == "fire" ? 0.62f : 0.3f), new GradientAlphaKey(0, 1) });
            col.color = grad;
            if (name == "smoke" || name == "dust" || name == "fire" || name == "ring")
            { var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, name == "ring" ? 0.2f : 0.45f, 1, 1)); }
            var r = g.GetComponent<ParticleSystemRenderer>();
            var sh2 = Shader.Find("Sprites/Default");
            r.sharedMaterial = new Material(sh2) { mainTexture = tex };
            r.renderMode = flat ? ParticleSystemRenderMode.HorizontalBillboard : ParticleSystemRenderMode.Billboard;
            r.sortingFudge = flat ? 50 : 0;
            ps.Play();
            return ps;
        }

        int N(float n) { return Mathf.Max(1, Mathf.RoundToInt(reduceMotion ? n * 0.5f : n)); }

        void Emit(ParticleSystem ps, Vector3 p, Vector3 v, float size, float life, Color c)
        {
            var e = new ParticleSystem.EmitParams { position = p, velocity = v, startSize = size, startLifetime = life, startColor = c, applyShapeToPosition = false };
            ps.Emit(e, 1);
        }

        // ---- the primary blast (R = the blast radius)
        public void Blast(Vector3 o, float R, int waveN, Color smokeTint)
        {
            float wk = Mathf.Min(1f, 1.7f / Mathf.Sqrt(Mathf.Max(1, waveN)));
            Emit(fire, o, Vector3.zero, 2.4f * R, 0.37f, new Color(1f, 0.95f, 0.8f));
            Emit(fire, o, Vector3.zero, 1.9f * R, 0.3f, new Color(1f, 0.62f, 0.2f));
            Emit(ring, o, Vector3.zero, 3.4f * R, 0.4f, new Color(1, 1, 1, 0.85f));
            for (int i = 0; i < N(7); i++) Emit(smoke, o + Random.insideUnitSphere * R * 0.3f, new Vector3(0, Random.Range(0.24f, 0.72f), 0) + Random.insideUnitSphere * 0.5f, 1.4f * R * Random.Range(0.45f, 0.75f), Random.Range(0.6f, 0.85f), Color.Lerp(new Color32(0xFF, 0xF4, 0xDC, 220), smokeTint, 0.5f));
            for (int i = 0; i < N(5 * wk); i++) Emit(sparks, o, Random.onUnitSphere * 11f, 0.18f, Random.Range(0.25f, 0.38f), new Color(1f, 0.85f, 0.4f));
            float n4 = 14f * Mathf.Min(1f, 2.2f / Mathf.Sqrt(Mathf.Max(1, waveN)));
            for (int i = 0; i < N(n4); i++) { var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.4f; Emit(dust, o, d.normalized * Random.Range(1.2f, 3.4f), R * Random.Range(0.75f, 1.2f), 2f * Random.Range(0.8f, 1f), new Color(Color.Lerp(DustA, DustB, Random.value).r, Color.Lerp(DustA, DustB, Random.value).g, Color.Lerp(DustA, DustB, Random.value).b, 0.62f)); }
            if (scorchN < 24 && o.y < 14f) { scorchN++; float k = Mathf.Clamp(1.15f - o.y / 14f, 0.5f, 1.15f); Emit(scorch, new Vector3(o.x, 0.02f, o.z), Vector3.zero, R * Random.Range(1f, 1.3f) * k, 9999f, new Color(0.15f, 0.12f, 0.1f, 1f)); }
        }

        // the member it mostly hit: chips of that colour
        public void Chips(Vector3 o, Color c, float wk)
        {
            for (int i = 0; i < N(8 * wk); i++) { var v = Random.onUnitSphere * Random.Range(5f, 9f); v.y = Mathf.Abs(v.y) + 2f; Emit(chips, o, v, Random.Range(0.12f, 0.25f), Random.Range(0.7f, 0.95f), c); }
        }

        // a member breaks: 4 crumbs (3 on an impact) in its colour + 2 dust puffs
        public void Break(Vector3 p, Color c, bool impact)
        {
            for (int i = 0; i < N(impact ? 3 : 4); i++) { var d = Random.onUnitSphere; d.y = 0; Emit(chips, p + Random.insideUnitSphere * 0.4f, d.normalized * Random.Range(1.5f, 3.5f) + Vector3.up * Random.Range(0.5f, 2.5f), 0.3f, Random.Range(0.9f, 1.3f), c); }
            for (int i = 0; i < N(2); i++) Emit(dust, p, Random.insideUnitSphere * 0.6f, 1.7f, 1.2f, new Color32(0xEC, 0xEA, 0xE6, 204));
        }

        float landT; int landN;
        public void Landing(Vector3 p)
        {
            if (Time.time - landT > 0.1f) { landT = Time.time; landN = 0; }
            if (landN >= 6) return; landN++;
            for (int i = 0; i < 2; i++) { var d = Random.onUnitSphere; d.y = 0.1f; Emit(dust, new Vector3(p.x, 0.3f, p.z), d.normalized * 1.5f, 3f * 1.6f * 0.5f, 1.2f, new Color(DustA.r, DustA.g, DustA.b, 0.6f)); }
        }

        public void SettleCloud(Vector3 c, float r)
        {
            for (int i = 0; i < N(6); i++) Emit(dust, c + new Vector3(Random.Range(-r, r), 0.5f, Random.Range(-r, r)), Random.insideUnitSphere * 0.4f, Random.Range(3.3f, 4.2f), Random.Range(1.5f, 1.9f), new Color(DustA.r, DustA.g, DustA.b, 0.55f));
        }

        public void SmokeColumn(Vector3 c)
        {
            for (int i = 0; i < N(22); i++) Emit(dust, c + new Vector3(Random.Range(-1f, 1f), 0.5f + i * 0.15f, Random.Range(-1f, 1f)), new Vector3(0, Random.Range(3.4f, 5f), 0), Random.Range(5.2f, 6.8f), 2f, new Color(0.79f, 0.64f, 0.48f, 0.4f));
        }

        public void Fuse(Vector3 p) { for (int i = 0; i < 2; i++) Emit(sparks, p, Random.onUnitSphere * 2f + Vector3.up, 0.1f, 0.3f, new Color(1f, 0.8f, 0.3f)); }

        public void Clear() { foreach (var ps in new[] { fire, ring, smoke, dust, sparks, chips, scorch }) ps.Clear(); scorchN = 0; }
    }
}
