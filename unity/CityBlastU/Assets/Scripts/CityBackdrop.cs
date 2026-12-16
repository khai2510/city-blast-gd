// Clean Open-Playground Hybrid-Casual backdrop around the demolition pad.
// Preserves the locked sunlit matte-plastic toy theme (warm golden-sand demolition pad, raised concrete apron,
// chunky 3D yellow/black hazard curb blocks, and calm sunlit sage-green lawn melting into sky horizon)
// while removing ALL distracting surrounding buildings/streets/cars so 100% of visual focus stays on the playable target building!
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class CityBackdrop : MonoBehaviour
    {
        GameObject root;
        Mesh cubeMesh, cylMesh, icoMesh, coneMesh;
        Material matBase, matSand, matHazYel, matHazBlk, matSidewalk, matTrunk;
        readonly List<Material> foliageMats = new List<Material>();
        readonly List<GameObject> dynamicPieces = new List<GameObject>();

        public void Init(Material toyMat)
        {
            matBase = toyMat;
            cubeMesh = GrabMesh(PrimitiveType.Cube);
            cylMesh = GrabMesh(PrimitiveType.Cylinder);
            icoMesh = BuildFacetedIcosphere();
            coneMesh = BuildFacetedCone(7);

            matSand = MakeMat(Color.white, "UI/tx-dirt", new Vector2(3f, 3f));
            matHazYel = MakeMat(new Color32(0xFF, 0xD2, 0x2E, 255), null, Vector2.one);
            matHazBlk = MakeMat(new Color32(0x23, 0x2D, 0x3C, 255), null, Vector2.one);
            matSidewalk = MakeMat(new Color32(0xD8, 0xDC, 0xE2, 255), null, Vector2.one);
            matTrunk = MakeMat(new Color32(0x8C, 0x5D, 0x37, 255), null, Vector2.one);

            foliageMats.Add(MakeMat(new Color32(0x63, 0xC8, 0x4E, 255), null, Vector2.one));
            foliageMats.Add(MakeMat(new Color32(0x7B, 0xD6, 0x58, 255), null, Vector2.one));
            foliageMats.Add(MakeMat(new Color32(0x4F, 0xAD, 0x44, 255), null, Vector2.one));

            root = new GameObject("CityBackdrop");
            root.transform.SetParent(transform, false);
        }

        Mesh GrabMesh(PrimitiveType t)
        {
            var g = GameObject.CreatePrimitive(t);
            var m = g.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(g);
            return m;
        }

        // True flat-shaded low-poly icosphere (iconic hybrid-casual tree canopy)
        static Mesh BuildFacetedIcosphere()
        {
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            var v = new List<Vector3>
            {
                new Vector3(-1,  t,  0).normalized, new Vector3( 1,  t,  0).normalized, new Vector3(-1, -t,  0).normalized, new Vector3( 1, -t,  0).normalized,
                new Vector3( 0, -1,  t).normalized, new Vector3( 0,  1,  t).normalized, new Vector3( 0, -1, -t).normalized, new Vector3( 0,  1, -t).normalized,
                new Vector3( t,  0, -1).normalized, new Vector3( t,  0,  1).normalized, new Vector3(-t,  0, -1).normalized, new Vector3(-t,  0,  1).normalized,
            };
            int[] idx =
            {
                0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
                1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
                4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
            };
            var tris = new List<int>();
            var verts = new List<Vector3>();
            for (int i = 0; i < idx.Length; i += 3)
            {
                Vector3 a = v[idx[i]], b = v[idx[i + 1]], c = v[idx[i + 2]];
                Vector3 ab = (a + b).normalized, bc = (b + c).normalized, ca = (c + a).normalized;
                AddFlatTri(verts, tris, a, ab, ca);
                AddFlatTri(verts, tris, b, bc, ab);
                AddFlatTri(verts, tris, c, ca, bc);
                AddFlatTri(verts, tris, ab, bc, ca);
            }
            var m = new Mesh { name = "LowPolyIco" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // True flat-shaded low-poly pine cone canopy
        static Mesh BuildFacetedCone(int sides)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            Vector3 apex = new Vector3(0f, 1f, 0f);
            Vector3 baseC = new Vector3(0f, -0.5f, 0f);
            for (int i = 0; i < sides; i++)
            {
                float a0 = (i / (float)sides) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)sides) * Mathf.PI * 2f;
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * 0.72f, -0.5f, Mathf.Sin(a0) * 0.72f);
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * 0.72f, -0.5f, Mathf.Sin(a1) * 0.72f);
                AddFlatTri(verts, tris, apex, p1, p0);
                AddFlatTri(verts, tris, baseC, p0, p1);
            }
            var m = new Mesh { name = "LowPolyCone" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static void AddFlatTri(List<Vector3> verts, List<int> tris, Vector3 a, Vector3 b, Vector3 c)
        {
            int s = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
        }

        Material MakeMat(Color c, string texPath, Vector2 tiling)
        {
            var m = new Material(matBase) { color = c, enableInstancing = true };
            if (!string.IsNullOrEmpty(texPath))
            {
                var tx = Resources.Load<Texture2D>(texPath);
                if (tx != null) { m.mainTexture = tx; m.mainTextureScale = tiling; }
            }
            return m;
        }

        public void RebuildForPad(float padX, float padZ, float padR)
        {
            for (int i = 0; i < dynamicPieces.Count; i++)
                if (dynamicPieces[i] != null) Destroy(dynamicPieces[i]);
            dynamicPieces.Clear();

            float halfPad = Mathf.Clamp(padR * 1.05f, 8.2f, 18.5f);
            float padSide = halfPad * 2f;
            float apronW = 1.6f;

            root.transform.position = new Vector3(padX, 0f, padZ);

            // 1) Crisp demolition site island floating cleanly on open sunlit sage-green lawn:
            //    Raised light-concrete outer rim + warm golden-sand demolition pad
            AddBox("SidewalkBase", new Vector3(0, 0.02f, 0), new Vector3(padSide + apronW * 2f, 0.05f, padSide + apronW * 2f), matSidewalk);
            AddBox("SandPad", new Vector3(0, 0.048f, 0), new Vector3(padSide, 0.04f, padSide), matSand);

            // 2) Chunky 3D alternating yellow & charcoal hazard curb blocks clearly marking the playable boundary!
            BuildHazardCurbLine(new Vector3(0, 0, halfPad + 0.35f), true, padSide, hasGap: true);
            BuildHazardCurbLine(new Vector3(0, 0, -halfPad - 0.35f), true, padSide, hasGap: true);
            BuildHazardCurbLine(new Vector3(halfPad + 0.35f, 0, 0), false, padSide, hasGap: true);
            BuildHazardCurbLine(new Vector3(-halfPad - 0.35f, 0, 0), false, padSide, hasGap: true);

            // 3) Minimal, widely-spaced low-poly trees far outside the 4 corners ONLY (ZERO decorative buildings, roads, or cars!)
            //    Keeps 95%+ of the background pure open lawn + seamless sky so the playable target building is 100% unmistakable.
            float farCorner = halfPad + 11.5f;
            Vector3[] distantTrees =
            {
                new Vector3( farCorner, 0,  farCorner),
                new Vector3(-farCorner, 0,  farCorner),
                new Vector3( farCorner, 0, -farCorner),
                new Vector3(-farCorner, 0, -farCorner),
            };
            for (int i = 0; i < distantTrees.Length; i++)
                SpawnLowPolyTree(distantTrees[i], 0.92f + (i % 2) * 0.14f, i % 2);
        }

        void BuildHazardCurbLine(Vector3 center, bool alongX, float length, bool hasGap)
        {
            float segLen = 1.15f;
            int count = Mathf.Max(6, Mathf.FloorToInt(length / segLen));
            float start = -(count - 1) * segLen * 0.5f;
            for (int i = 0; i < count; i++)
            {
                float u = start + i * segLen;
                // Clean vehicle entry opening in the center of each curb edge
                if (hasGap && Mathf.Abs(u) < 2.2f) continue;
                Vector3 pos = center + (alongX ? new Vector3(u, 0.18f, 0f) : new Vector3(0f, 0.18f, u));
                Vector3 sz = alongX ? new Vector3(segLen * 0.96f, 0.32f, 0.58f) : new Vector3(0.58f, 0.32f, segLen * 0.96f);
                AddBox("HazBlock", pos, sz, (i % 2 == 0) ? matHazYel : matHazBlk);
            }
        }

        void SpawnLowPolyTree(Vector3 pos, float scale, int style)
        {
            AddMesh("Trunk", cylMesh, pos + new Vector3(0, 0.85f * scale, 0), new Vector3(0.36f, 0.85f, 0.36f) * scale, matTrunk);
            if (style == 0)
            {
                AddMesh("IcoCanopy", icoMesh, pos + new Vector3(0, 2.35f * scale, 0), Vector3.one * (1.42f * scale), foliageMats[0]);
                AddMesh("IcoBush", icoMesh, pos + new Vector3(0.95f * scale, 0.45f * scale, 0.65f * scale), Vector3.one * (0.58f * scale), foliageMats[1]);
            }
            else
            {
                AddMesh("PineLow", coneMesh, pos + new Vector3(0, 1.85f * scale, 0), new Vector3(1.55f, 1.35f, 1.55f) * scale, foliageMats[2]);
                AddMesh("PineMid", coneMesh, pos + new Vector3(0, 2.75f * scale, 0), new Vector3(1.18f, 1.20f, 1.18f) * scale, foliageMats[0]);
                AddMesh("PineTop", coneMesh, pos + new Vector3(0, 3.55f * scale, 0), new Vector3(0.75f, 1.00f, 0.75f) * scale, foliageMats[1]);
            }
        }

        GameObject AddBox(string name, Vector3 pos, Vector3 scale, Material mat) { return AddMesh(name, cubeMesh, pos, scale, mat); }

        GameObject AddMesh(string name, Mesh mesh, Vector3 pos, Vector3 scale, Material mat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
            dynamicPieces.Add(g);
            return g;
        }
    }
}
