// U-130a level editor: the level drawn in the Scene view by the game's own code. Sim.MakeBody (boxes, textures, decor) and CityBackdrop's
// level skins are private, so they are called by reflection: no change in the game, and a renamed method only drops the editor back to
// plain boxes of the right size and colour (`gameLook` false, the window says so). Nothing here simulates; objects are never saved.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace CityBlast.LevelEd
{
    public class LevelEditorPreview
    {
        const string RootName = "CityBlast Level Editor (xem trước)";
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
        GameObject host, level; Sim sim; CityBackdrop skin; Material lawn, sand;
        readonly Dictionary<int, GameObject> go = new Dictionary<int, GameObject>();
        readonly List<KeyValuePair<Renderer, MaterialPropertyBlock>> tinted = new List<KeyValuePair<Renderer, MaterialPropertyBlock>>();
        public bool gameLook; public string why = "";
        public bool Alive { get { return host != null; } }
        // Unity throws away materials made in code when it loads the scene again after Play, but keeps our hidden objects: everything would be pink
        public bool Broken { get { return host != null && (lawn == null || sand == null); } }

        public static Vector3 U(double[] v) { return new Vector3((float)v[0], (float)v[1], -(float)v[2]); }   // file -> Unity
        public static double[] File(Vector3 v) { return new double[] { v.x, v.y, -v.z }; }

        // also removes one left behind by a script reload: its colliders would be in the way of a real Play
        public static void Sweep()
        {
            foreach (var g in Resources.FindObjectsOfTypeAll<GameObject>()) if (g != null && g.name == RootName && g.transform.parent == null && !EditorUtility.IsPersistent(g)) UnityEngine.Object.DestroyImmediate(g);
        }

        public void Clear()
        {
            tinted.Clear(); go.Clear(); FreeSim(); if (host != null) UnityEngine.Object.DestroyImmediate(host); host = null; skin = null; level = null;
            if (lawn != null) UnityEngine.Object.DestroyImmediate(lawn); if (sand != null) UnityEngine.Object.DestroyImmediate(sand); Sweep();
        }

        void FreeSim()
        {   // Sim frees its meshes in OnDestroy, which does not run outside Play
            if (sim == null) return;
            foreach (var n in new[] { "boxMeshCache", "kdMeshes", "pmCache" })
            {
                var f = typeof(Sim).GetField(n, F); var c = f == null ? null : f.GetValue(sim) as System.Collections.IDictionary; if (c == null) continue;
                foreach (var v in c.Values) { var o = v as UnityEngine.Object; if (o != null) UnityEngine.Object.DestroyImmediate(o); }
                c.Clear();
            }
            var root = typeof(Sim).GetField("root", F); if (root != null) { var r = root.GetValue(sim) as GameObject; root.SetValue(sim, null); if (r != null) UnityEngine.Object.DestroyImmediate(r); }   // else Sim.OnDestroy uses Destroy, an error outside Play
            UnityEngine.Object.DestroyImmediate(sim.gameObject); sim = null;
        }

        public void Rebuild(LevelDoc d)
        {
            if (Broken) Clear(); tinted.Clear(); go.Clear();
            var L = LevelData.FromJson(d.Save(false, null));   // exactly what the game would load
            if (host == null) { Sweep(); host = new GameObject(RootName); MakeWorld(); }
            FreeSim(); if (level != null) UnityEngine.Object.DestroyImmediate(level);
            sand.color = new Color32(0xF0, 0xD2, 0x98, 255); var pad = host.transform.Find("Pad"); pad.localPosition = new Vector3(L.padX, 0.01f, L.padZ); pad.localScale = new Vector3(L.padR * 2, 0.01f, L.padR * 2);
            gameLook = false; why = "";
            try { GameLook(L); gameLook = true; }
            catch (Exception e) { why = (e.InnerException ?? e).Message; FreeSim(); if (level != null) UnityEngine.Object.DestroyImmediate(level); PlainLook(L); }
            for (int i = 0; i < d.blocks.Count; i++) go[d.blocks[i].uid] = sim.blocks[i].go;
            Strip(host);
        }

        static T Need<T>(T m, string what) where T : class { if (m == null) throw new MissingMemberException(what); return m; }

        void GameLook(LevelData L)
        {
            var tS = typeof(Sim); var make = Need(tS.GetMethod("MakeBody", F), "Sim.MakeBody"); var fRoot = Need(tS.GetField("root", F), "Sim.root"); var fCube = Need(tS.GetField("cube", F), "Sim.cube"); var fMat = Need(tS.GetField("baseMat", F), "Sim.baseMat");
            NewSim(L); fRoot.SetValue(sim, level);
            if ((UnityEngine.Object)fCube.GetValue(null) == null) { var t = GameObject.CreatePrimitive(PrimitiveType.Cube); fCube.SetValue(null, t.GetComponent<MeshFilter>().sharedMesh); UnityEngine.Object.DestroyImmediate(t); }
            if ((UnityEngine.Object)fMat.GetValue(null) == null) fMat.SetValue(null, ToyMat());
            foreach (var m in sim.blocks) make.Invoke(sim, new object[] { m, m.spawn, m.d.q, m.half, m.anchor, m.def });
            // the per-level colours (slot + name + building letter), as CityBackdrop puts them on after Game.Begin
            try
            {
                var tB = typeof(CityBackdrop); if (skin == null) { skin = host.AddComponent<CityBackdrop>(); skin.Init(ToyMat()); }
                Need(tB.GetMethod("SkinLevelMaterials", F), "CityBackdrop.SkinLevelMaterials").Invoke(skin, new object[] { sim }); skin.ApplyStructuralTierCues(sim);
            }
            catch (Exception e) { why = "chưa phủ được màu riêng của màn (" + (e.InnerException ?? e).Message + ")"; }
        }

        void NewSim(LevelData L)
        {
            level = new GameObject("Level"); level.transform.SetParent(host.transform, false); var sg = new GameObject("Sim"); sg.transform.SetParent(host.transform, false);
            sim = sg.AddComponent<Sim>(); sim.L = L; sim.blocks.Clear();
            foreach (var b in L.blocks)
            {
                sim.blocks.Add(new Member { i = b.i, d = b, def = L.mats[b.key], half = b.h, spawn = b.spawn, hp = b.hp, mass = b.mass, anchor = b.anchor, keep = b.keep, prop = b.prop, color = b.keep ? new Color(0.55f, 0.75f, 1f) : b.color });
                if (!b.anchor && !b.keep && !b.prop) sim.buildingH = Mathf.Max(sim.buildingH, b.spawn.y + b.h.y);
            }
        }

        void PlainLook(LevelData L)
        {
            NewSim(L);
            foreach (var m in sim.blocks)
            {
                var g = new GameObject(m.def.key + " " + m.i); g.transform.SetParent(level.transform, false); g.transform.SetPositionAndRotation(m.spawn, m.d.q);
                var v = GameObject.CreatePrimitive(m.d.cyl ? PrimitiveType.Cylinder : PrimitiveType.Cube); v.name = "mesh"; v.transform.SetParent(g.transform, false);
                v.transform.localScale = m.d.cyl ? new Vector3(m.half.x * 2, m.half.y, m.half.z * 2) : m.half * 2; m.go = g; m.mr = v.GetComponent<MeshRenderer>(); m.mr.sharedMaterial = sand;
                var p = new MaterialPropertyBlock(); p.SetColor("_Color", m.color); m.mr.SetPropertyBlock(p);
            }
        }

        static Material ToyMat()
        {
            var sh = Shader.Find("CityBlast/HybridCasualToy"); var m = sh != null ? new Material(sh) : Resources.Load<Material>("Toy") != null ? new Material(Resources.Load<Material>("Toy")) : new Material(Shader.Find("Standard")); m.enableInstancing = true; return m;
        }

        void MakeWorld()
        {
            lawn = ToyMat(); sand = ToyMat(); var grass = Resources.Load<Texture2D>("UI/tx-grass"); if (grass != null) { lawn.mainTexture = grass; lawn.mainTextureScale = new Vector2(145, 145); } else lawn.color = new Color32(0x7E, 0xB3, 0x54, 255);
            Prim(PrimitiveType.Cube, "Ground", new Vector3(0, -0.16f, 0), new Vector3(1600, 0.02f, 1600), lawn); Prim(PrimitiveType.Cylinder, "Pad", Vector3.zero, Vector3.one, sand);
            var s = new GameObject("Sun").AddComponent<Light>(); s.transform.SetParent(host.transform, false); s.type = LightType.Directional; s.color = new Color32(0xFF, 0xEF, 0xCC, 255); s.intensity = 1.18f; s.shadows = LightShadows.Soft; s.shadowStrength = 0.74f; s.transform.rotation = Quaternion.Euler(41, -34, 0);   // App.Awake's sun
        }
        void Prim(PrimitiveType t, string n, Vector3 p, Vector3 s, Material m) { var g = GameObject.CreatePrimitive(t); g.name = n; g.transform.SetParent(host.transform, false); g.transform.localPosition = p; g.transform.localScale = s; g.GetComponent<MeshRenderer>().sharedMaterial = m; }

        static void Strip(GameObject root)
        {
            foreach (var r in root.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(r);
            foreach (var c in root.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.HideAndDontSave;
        }

        // while dragging: only the pictures move, the level is rebuilt when the mouse is released
        public void Offset(LevelDoc d, HashSet<int> sel, Vector3 by) { foreach (var b in d.blocks) { GameObject g; if (sel.Contains(b.uid) && go.TryGetValue(b.uid, out g) && g != null) g.transform.position = U(b.spawn) + by; } }

        public void Tint(HashSet<int> red)
        {
            foreach (var t in tinted) if (t.Key != null) t.Key.SetPropertyBlock(t.Value); tinted.Clear();
            foreach (var u in red)
            {
                GameObject g; if (!go.TryGetValue(u, out g) || g == null) continue;
                foreach (var r in g.GetComponentsInChildren<Renderer>())
                {
                    MaterialPropertyBlock old = null; if (r.HasPropertyBlock()) { old = new MaterialPropertyBlock(); r.GetPropertyBlock(old); }
                    tinted.Add(new KeyValuePair<Renderer, MaterialPropertyBlock>(r, old)); var p = new MaterialPropertyBlock(); r.GetPropertyBlock(p); p.SetColor("_Color", new Color(1f, 0.15f, 0.12f)); r.SetPropertyBlock(p);
                }
            }
        }

        // ------------------------------------------------------------------ the phone picture: the game's own opening camera (CameraRig.Frame)
        // extents = the level's box on that screen, 0..1 (x min, x max, y min, y max)
        public Texture2D Phone(out Vector4 extents)
        {
            const int W = 540, H = 1174;   // iPhone 1320 x 2868
            extents = Vector4.zero; if (sim == null) return null;
            float sd = QualitySettings.shadowDistance, sc = QualitySettings.shadowCascade2Split; var am = RenderSettings.ambientMode; Color a0 = RenderSettings.ambientSkyColor, a1 = RenderSettings.ambientEquatorColor, a2 = RenderSettings.ambientGroundColor; bool fog = RenderSettings.fog;
            var g = new GameObject("PhoneCam") { hideFlags = HideFlags.HideAndDontSave }; RenderTexture rt = null; var act = RenderTexture.active;
            try
            {
                var cam = g.AddComponent<Camera>(); cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(0x98, 0xD6, 0xFF, 255);
                rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; var rig = g.AddComponent<CameraRig>(); rig.Setup(cam); float k = H / 852f; rig.topInsetPx = (102 + 59) * k; rig.botInsetPx = (94 + 34) * k;   // Hud insets + iPhone safe area
                RenderSettings.fog = false; rig.Frame(sim, false);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color32(0x9E, 0xCA, 0xF5, 255); RenderSettings.ambientEquatorColor = new Color32(0xC8, 0xD6, 0xE8, 255); RenderSettings.ambientGroundColor = new Color32(0xB8, 0x9F, 0x7A, 255);
                extents = new Vector4(9, -9, 9, -9);
                foreach (var m in sim.blocks)
                {
                    if (m.anchor || m.prop) continue; var b = new Bounds(m.spawn, m.half * 2);
                    for (int c = 0; c < 8; c++) { var v = cam.WorldToViewportPoint(new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z)); extents = new Vector4(Mathf.Min(extents.x, v.x), Mathf.Max(extents.y, v.x), Mathf.Min(extents.z, v.y), Mathf.Max(extents.w, v.y)); }
                }
                cam.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave }; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); return t;
            }
            finally
            {
                RenderTexture.active = act; UnityEngine.Object.DestroyImmediate(g); if (rt != null) UnityEngine.Object.DestroyImmediate(rt);
                QualitySettings.shadowDistance = sd; QualitySettings.shadowCascade2Split = sc; RenderSettings.ambientMode = am; RenderSettings.ambientSkyColor = a0; RenderSettings.ambientEquatorColor = a1; RenderSettings.ambientGroundColor = a2; RenderSettings.fog = fog;
            }
        }
    }
}
