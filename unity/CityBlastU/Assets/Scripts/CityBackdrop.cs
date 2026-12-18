// Living Hybrid-Casual City Diorama around the demolition lot (U-61 + U-56):
// - 360-deg sunlit sky dome + repeating pastel city skyline & clouds band (CitySkyBand.shader + UI/la-skyline)
// - Organic soft-edged sandy demolition lot sized cleanly past every building footprint (0/36 curb slicing!)
// - Two-lane paved asphalt road behind the lot (aligned perpendicular to the opening 45-deg view) with sidewalks
// - Hand-painted prop atlas (1 batched draw call + 1 contact-shadow draw call): wooden fence, street lamps,
//   construction props (mixer, brick pallets, timber, cinder stacks, sand pile, wheelbarrow, dumpster, cabin,
//   striped barricades, cones), park benches, fire hydrants, taxis, vans, lush bushes & double tree line
// - Stylized 3D spectators safely behind the back fence + distant pastel neighborhood houses + drifting 3D clouds
// Zero physics, zero colliders, zero scoring impact, strict pillar-sightline clearance (+/-45 deg).
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: clean static Atlas lookup table
    public class CityBackdrop : MonoBehaviour
    {
        struct AtlasCell
        {
            public float u0, v0, u1, v1, asp, w, foot, sh;
            public AtlasCell(float u0, float v0, float u1, float v1, float asp, float w, float foot, float sh)
            {
                this.u0 = u0; this.v0 = v0; this.u1 = u1; this.v1 = v1;
                this.asp = asp; this.w = w; this.foot = foot; this.sh = sh;
            }
        }

        static readonly Dictionary<string, AtlasCell> Atlas = new Dictionary<string, AtlasCell>
        {
            { "tree1",     new AtlasCell(0.219727f, 0.711749f, 0.377930f, 0.989071f, 0.7980f, 3.60f, 0.03f, 0.45f) },
            { "tree2",     new AtlasCell(0.666016f, 0.450820f, 0.785156f, 0.670765f, 0.7578f, 3.00f, 0.03f, 0.45f) },
            { "tree3",     new AtlasCell(0.198242f, 0.036885f, 0.289062f, 0.204918f, 0.7561f, 2.30f, 0.03f, 0.42f) },
            { "bush1",     new AtlasCell(0.296875f, 0.038251f, 0.426758f, 0.204918f, 1.0902f, 1.80f, 0.07f, 0.52f) },
            { "bush2",     new AtlasCell(0.434570f, 0.075137f, 0.537109f, 0.204918f, 1.1053f, 1.45f, 0.07f, 0.52f) },
            { "cinder",    new AtlasCell(0.544922f, 0.225410f, 0.701172f, 0.431694f, 1.0596f, 1.65f, 0.06f, 0.58f) },
            { "pallet",    new AtlasCell(0.792969f, 0.454918f, 0.957031f, 0.670765f, 1.0633f, 1.80f, 0.07f, 0.58f) },
            { "timber",    new AtlasCell(0.708984f, 0.225410f, 0.877930f, 0.431694f, 1.1457f, 2.40f, 0.07f, 0.56f) },
            { "barricade", new AtlasCell(0.304688f, 0.445355f, 0.469727f, 0.670765f, 1.0242f, 1.95f, 0.05f, 0.48f) },
            { "cone",      new AtlasCell(0.183594f, 0.217213f, 0.318359f, 0.431694f, 0.8790f, 0.78f, 0.06f, 0.55f) },
            { "sand",      new AtlasCell(0.007812f, 0.015027f, 0.190430f, 0.204918f, 1.3453f, 2.75f, 0.09f, 0.54f) },
            { "barrow",    new AtlasCell(0.007812f, 0.442623f, 0.197266f, 0.670765f, 1.1617f, 1.75f, 0.05f, 0.48f) },
            { "mixer",     new AtlasCell(0.385742f, 0.748634f, 0.555664f, 0.989071f, 0.9886f, 2.10f, 0.05f, 0.54f) },
            { "skip",      new AtlasCell(0.477539f, 0.448087f, 0.658203f, 0.670765f, 1.1350f, 2.95f, 0.07f, 0.60f) },
            { "toilet",    new AtlasCell(0.076172f, 0.700820f, 0.211914f, 0.989071f, 0.6588f, 1.35f, 0.04f, 0.55f) },
            { "lamp",      new AtlasCell(0.007812f, 0.681694f, 0.068359f, 0.989071f, 0.2756f, 0.88f, 0.03f, 0.48f) },
            { "bench",     new AtlasCell(0.773438f, 0.758197f, 0.973633f, 0.989071f, 1.2130f, 2.05f, 0.05f, 0.50f) },
            { "hydrant",   new AtlasCell(0.205078f, 0.442623f, 0.296875f, 0.670765f, 0.5629f, 0.72f, 0.04f, 0.52f) },
            { "fence",     new AtlasCell(0.007812f, 0.215847f, 0.175781f, 0.431694f, 1.0886f, 2.55f, 0.05f, 0.36f) },
            { "van",       new AtlasCell(0.563477f, 0.755464f, 0.765625f, 0.989071f, 1.2105f, 4.30f, 0.06f, 0.50f) },
            { "taxi",      new AtlasCell(0.326172f, 0.218579f, 0.537109f, 0.431694f, 1.3846f, 3.90f, 0.06f, 0.50f) },
        };

        GameObject root;
        Mesh cubeMesh, icoMesh;
        Texture2D blobTex;
        Material matBase, matSkyBand, matSandPad, matRoad, matSidewalk, matAtlas, matBlob, matCloud;
        Material matSkin, matDarkPants, matHelmetYel, matHelmetWht, matHouseTrim, matHouseWin;
        readonly List<Material> jacketMats = new List<Material>();
        readonly List<Material> houseWallMats = new List<Material>();
        readonly List<Material> houseRoofMats = new List<Material>();
        readonly List<Material> farHouseWallMats = new List<Material>();
        readonly List<Material> farHouseRoofMats = new List<Material>();
        readonly Dictionary<string, Material> skinMatCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> skinTexCache = new Dictionary<string, Texture2D>();
        readonly Dictionary<BlockData, Material> blockMatByData = new Dictionary<BlockData, Material>();
        readonly Dictionary<Material, Material> fragMatCache = new Dictionary<Material, Material>();
        readonly List<GameObject> dynamicPieces = new List<GameObject>();
        readonly List<Mesh> ownedMeshes = new List<Mesh>();
        readonly List<Transform> cloudNodes = new List<Transform>();

        Sim activeSim;
        float curPadX, curPadZ, curPadR, curLotR, curFootR, curYaw;
        int curSeed;
        bool pendingSimSync;

        // Public diagnostic count of distinct props around the lot (U-56)
        public int PropCount { get; private set; }

        public void Init(Material toyMat)
        {
            matBase = toyMat;
            cubeMesh = GrabMesh(PrimitiveType.Cube);
            icoMesh = BuildFacetedIcosphere();

            // 1) 360-deg sunlit sky + repeating pastel skyline & clouds
            var skyTex = Resources.Load<Texture2D>("UI/la-skyline");
            if (skyTex != null)
            {
                skyTex.wrapModeU = TextureWrapMode.Repeat;
                skyTex.wrapModeV = TextureWrapMode.Clamp;
                skyTex.anisoLevel = 4;
            }
            var skySh = Shader.Find("CityBlast/CitySkyBand");
            matSkyBand = new Material(skySh != null ? skySh : Shader.Find("Unlit/Transparent"));
            if (skyTex != null) matSkyBand.mainTexture = skyTex;
            if (skySh != null)
            {
                matSkyBand.SetFloat("_RepeatX", 6f);
                matSkyBand.SetFloat("_HazeAmt", 0.14f);
            }

            // 2) Soft organic sandy demolition pad (tire tracks + damp rim + real-time shadow receive)
            var sandTex = Resources.Load<Texture2D>("UI/la-sand");
            if (sandTex == null) sandTex = Resources.Load<Texture2D>("UI/tx-dirt");
            if (sandTex != null) { sandTex.wrapMode = TextureWrapMode.Repeat; sandTex.anisoLevel = 4; }
            var padSh = Shader.Find("CityBlast/SoftSandPad");
            matSandPad = padSh != null
                ? new Material(padSh)
                : MakeMat(new Color32(0xF0, 0xD2, 0x98, 255), "UI/tx-dirt", new Vector2(4f, 4f));
            if (sandTex != null) matSandPad.mainTexture = sandTex;

            // 3) Two-lane asphalt road + concrete sidewalk
            var roadTex = Resources.Load<Texture2D>("UI/tx-road");
            if (roadTex != null)
            {
                roadTex.wrapModeU = TextureWrapMode.Clamp;
                roadTex.wrapModeV = TextureWrapMode.Repeat;
                roadTex.anisoLevel = 8;
            }
            matRoad = MakeMat(Color.white, null, Vector2.one);
            if (roadTex != null) matRoad.mainTexture = roadTex;
            matSidewalk = MakeMat(new Color32(0xE2, 0xDE, 0xD4, 255), null, Vector2.one);

            // 4) Batched hand-painted prop atlas + soft ground contact shadow blobs
            var atlasTex = Resources.Load<Texture2D>("UI/la-atlas");
            if (atlasTex != null) { atlasTex.wrapMode = TextureWrapMode.Clamp; atlasTex.anisoLevel = 4; }
            var propSh = Shader.Find("CityBlast/BackdropPropSprite");
            matAtlas = new Material(propSh != null ? propSh : Shader.Find("Unlit/Transparent Cutout"));
            if (atlasTex != null) matAtlas.mainTexture = atlasTex;

            matBlob = new Material(Shader.Find("Sprites/Default"));
            blobTex = BuildRadialShadowTex();
            matBlob.mainTexture = blobTex;
            matBlob.color = new Color(0.28f, 0.18f, 0.09f, 0.34f);

            // 5) Stylized 3D spectator, neighborhood house & cloud materials (HybridCasualToy instanced)
            matCloud = new Material(Shader.Find("Unlit/Color")) { color = new Color32(0xFA, 0xFD, 0xFF, 255) };
            matSkin = MakeMat(new Color32(0xF6, 0xC8, 0xA2, 255), null, Vector2.one);
            matDarkPants = MakeMat(new Color32(0x2E, 0x3A, 0x52, 255), null, Vector2.one);
            matHelmetYel = MakeMat(new Color32(0xFF, 0xC6, 0x24, 255), null, Vector2.one);
            matHelmetWht = MakeMat(new Color32(0xF4, 0xF7, 0xFB, 255), null, Vector2.one);
            matHouseTrim = MakeMat(new Color32(0xF2, 0xEC, 0xE0, 255), null, Vector2.one);
            matHouseWin = MakeMat(new Color32(0x78, 0x9F, 0xBC, 255), null, Vector2.one);

            jacketMats.Add(MakeMat(new Color32(0xF2, 0x6A, 0x2E, 255), null, Vector2.one)); // safety orange
            jacketMats.Add(MakeMat(new Color32(0x2F, 0x8C, 0xE8, 255), null, Vector2.one)); // sky jacket
            jacketMats.Add(MakeMat(new Color32(0xE8, 0x45, 0x45, 255), null, Vector2.one)); // crimson hoodie
            jacketMats.Add(MakeMat(new Color32(0x46, 0xB8, 0x6A, 255), null, Vector2.one)); // emerald vest
            jacketMats.Add(MakeMat(new Color32(0xFF, 0xB8, 0x2E, 255), null, Vector2.one)); // hi-vis amber

            // Soft atmospheric pastel neighborhood tones (never compete visually with hero buildings)
            houseWallMats.Add(MakeMat(new Color32(0xEE, 0xE4, 0xD2, 255), null, Vector2.one)); // warm cream
            houseWallMats.Add(MakeMat(new Color32(0xE8, 0xD6, 0xC6, 255), null, Vector2.one)); // muted apricot
            houseWallMats.Add(MakeMat(new Color32(0xDC, 0xE5, 0xEC, 255), null, Vector2.one)); // airy pastel blue
            houseWallMats.Add(MakeMat(new Color32(0xE1, 0xE7, 0xDC, 255), null, Vector2.one)); // soft sage plaster
            houseWallMats.Add(MakeMat(new Color32(0xE6, 0xDC, 0xCE, 255), null, Vector2.one)); // sand stucco

            houseRoofMats.Add(MakeMat(new Color32(0xB8, 0x6B, 0x56, 255), null, Vector2.one)); // muted terracotta
            houseRoofMats.Add(MakeMat(new Color32(0x67, 0x7E, 0x96, 255), null, Vector2.one)); // dusty slate blue
            houseRoofMats.Add(MakeMat(new Color32(0x6E, 0x94, 0x74, 255), null, Vector2.one)); // soft sage roof
            houseRoofMats.Add(MakeMat(new Color32(0xA6, 0x84, 0x63, 255), null, Vector2.one)); // warm muted cedar

            // Softly sky-hazed far-midground town tones so distant blocks recede behind hero silhouettes
            farHouseWallMats.Add(MakeMat(new Color32(0xD8, 0xDF, 0xDF, 255), null, Vector2.one)); // hazy warm mist
            farHouseWallMats.Add(MakeMat(new Color32(0xD0, 0xDC, 0xE6, 255), null, Vector2.one)); // hazy sky plaster
            farHouseWallMats.Add(MakeMat(new Color32(0xD5, 0xDF, 0xD6, 255), null, Vector2.one)); // hazy sage
            farHouseRoofMats.Add(MakeMat(new Color32(0x9E, 0x82, 0x7B, 255), null, Vector2.one)); // misty terracotta
            farHouseRoofMats.Add(MakeMat(new Color32(0x7B, 0x93, 0xA8, 255), null, Vector2.one)); // misty slate
            farHouseRoofMats.Add(MakeMat(new Color32(0x7F, 0x9E, 0x88, 255), null, Vector2.one)); // misty sage

            // Refresh Lawn tiling slightly so wildflowers look lush and crisp at phone scale
            var lawnTr = transform.Find("Lawn");
            if (lawnTr != null)
            {
                var mr = lawnTr.GetComponent<MeshRenderer>();
                if (mr != null && mr.sharedMaterial != null)
                    mr.sharedMaterial.mainTextureScale = new Vector2(145f, 145f);
            }

            root = new GameObject("CityBackdrop");
            root.transform.SetParent(transform, false);
        }

        public void RebuildForPad(float padX, float padZ, float padR)
        {
            curPadX = padX;
            curPadZ = padZ;
            curPadR = Mathf.Max(10f, padR);
            curFootR = Mathf.Max(8f, padR * 0.72f);
            curLotR = Mathf.Max(curPadR + 4.0f, 16.5f);
            curYaw = -Mathf.PI * 0.25f;   // matches U-12a opening camera yaw when L.yawDeg == 0
            curSeed = Mathf.Abs(Mathf.RoundToInt(padX * 17f + padZ * 31f + padR * 13f)) + 7;
            activeSim = null;
            blockMatByData.Clear();
            pendingSimSync = true;
            BuildScene();
        }

        void LateUpdate()
        {
            // One-shot sync after Game.Begin builds Sim so lotR covers 100% of blocks (0/36 curb slicing!)
            // and the back road + fence + spectators align cleanly behind the level's exact opening yaw.
            if (pendingSimSync)
            {
                Sim sim = null;
                var sims = GetComponentsInChildren<Sim>();
                for (int i = sims.Length - 1; i >= 0; i--)
                {
                    var s = sims[i];
                    if (s != null && s.gameObject.activeInHierarchy && s.blocks != null && s.blocks.Count > 0 && s.L != null)
                    {
                        sim = s;
                        break;
                    }
                }
                if (sim != null)
                {
                    pendingSimSync = false;
                    float maxR = 0f;
                    for (int i = 0; i < sim.blocks.Count; i++)
                    {
                        var m = sim.blocks[i];
                        if (m.prop) continue;
                        float dx = Mathf.Abs(m.spawn.x - curPadX) + m.half.x;
                        float dz = Mathf.Abs(m.spawn.z - curPadZ) + m.half.z;
                        float r = Mathf.Sqrt(dx * dx + dz * dz);
                        if (r > maxR) maxR = r;
                    }
                    float face = Mathf.Round(sim.L.yawDeg * Mathf.Deg2Rad / (Mathf.PI * 0.5f)) * (Mathf.PI * 0.5f);
                    float openYaw = face - Mathf.PI * 0.25f;
                    float newLotR = Mathf.Clamp(Mathf.Max(curPadR + 3.5f, maxR + 4.8f, 16.5f), 16.5f, 44f);
                    int newSeed = 101 + sim.L.slot * 37;
                    if (Mathf.Abs(newLotR - curLotR) > 0.6f || Mathf.Abs(maxR - curFootR) > 0.6f ||
                        Mathf.Abs(openYaw - curYaw) > 0.05f || newSeed != curSeed)
                    {
                        curFootR = Mathf.Max(6f, maxR);
                        curLotR = newLotR;
                        curYaw = openYaw;
                        curSeed = newSeed;
                        BuildScene();
                    }
                    // U-43: purely visual architectural material polish for L1-5 (zero physics/collider/logic edits)
                    SkinLevelMaterials(sim);
                }
            }

            // U-75: keep newly spawned fragments visually matched to their parent block's exact material/skin (0-frame lag, 100% instanced)
            if (activeSim != null && activeSim.frags != null && activeSim.frags.Count > 0 && blockMatByData.Count > 0)
            {
                var frags = activeSim.frags;
                for (int i = 0; i < frags.Count; i++)
                {
                    var fr = frags[i];
                    if (fr == null || fr.mr == null || fr.d == null) continue;
                    if (!blockMatByData.TryGetValue(fr.d, out var parentMat) || parentMat == null) continue;
                    var fMat = GetFragMat(parentMat);
                    if (fr.mr.sharedMaterial != fMat)
                        fr.mr.sharedMaterial = fMat;
                }
            }

            // Gentle cloud drift (paused when Reduce motion is enabled)
            if (cloudNodes.Count > 0 && !Save.D.rm)
            {
                float dt = Time.unscaledDeltaTime;
                for (int i = 0; i < cloudNodes.Count; i++)
                {
                    var ct = cloudNodes[i];
                    if (ct != null) ct.RotateAround(root.transform.position, Vector3.up, (0.35f + (i % 3) * 0.14f) * dt);
                }
            }
        }

        void ClearDynamic()
        {
            for (int i = 0; i < dynamicPieces.Count; i++)
                if (dynamicPieces[i] != null) Destroy(dynamicPieces[i]);
            dynamicPieces.Clear();
            for (int i = 0; i < ownedMeshes.Count; i++)
                if (ownedMeshes[i] != null) Destroy(ownedMeshes[i]);
            ownedMeshes.Clear();
            cloudNodes.Clear();
            PropCount = 0;
        }

        void OnDestroy()
        {
            ClearDynamic();
            foreach (var kv in skinMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            skinMatCache.Clear();
            foreach (var kv in fragMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            fragMatCache.Clear();
            blockMatByData.Clear();
            activeSim = null;
            skinTexCache.Clear();
            if (icoMesh != null) { Destroy(icoMesh); icoMesh = null; }
            if (blobTex != null) { Destroy(blobTex); blobTex = null; }
        }

        void BuildScene()
        {
            ClearDynamic();
            if (root == null) return;
            root.transform.position = new Vector3(curPadX, 0f, curPadZ);

            // Opening-view horizontal basis:
            //   fwd   = direction camera looks (from lot TOWARD the distant skyline/back road)
            //   right = left-to-right across the portrait frame
            Vector3 fwd = new Vector3(Mathf.Sin(curYaw), 0f, Mathf.Cos(curYaw));
            Vector3 right = new Vector3(Mathf.Cos(curYaw), 0f, -Mathf.Sin(curYaw));

            // 1) 360-deg sky + pastel city skyline cylinder (always stays outside the furthest end/zoom camera; Cull Back prevents outside occlusion)
            float skyR = Mathf.Max(265f, curLotR * 7.2f);
            float skyH = skyR * 0.43f;
            var skyMesh = BuildCylinderBand(skyR, skyH, -2.0f, 64);
            var skyGo = AddMesh("SkylineBand", skyMesh, Vector3.zero, Vector3.one, matSkyBand, false, false);
            skyGo.transform.localRotation = Quaternion.Euler(0f, curYaw * Mathf.Rad2Deg + 18f, 0f);

            // 2) Organic soft-edged sandy demolition lot (NEVER slices any building!)
            float quadSpan = (curLotR + 3.0f) * 2f;
            var padMesh = BuildGroundQuad(quadSpan, quadSpan);
            if (matSandPad.HasProperty("_PadRadius")) matSandPad.SetFloat("_PadRadius", curLotR);
            if (matSandPad.HasProperty("_ShadowRadius")) matSandPad.SetFloat("_ShadowRadius", Mathf.Max(6f, curFootR * 0.92f));
            AddMesh("OrganicSandPad", padMesh, new Vector3(0f, 0.008f, 0f), Vector3.one, matSandPad, false, true);

            // 3) Two-lane paved asphalt road + concrete sidewalks behind the lot
            float vRoad = curLotR + 6.8f;
            float roadW = 7.2f;
            float roadLen = 360f;
            Quaternion roadRot = Quaternion.LookRotation(fwd, Vector3.up);
            var roadMesh = BuildRoadStrip(roadLen, 8.75f);
            var roadGo = AddMesh("BackRoad", roadMesh, fwd * vRoad + Vector3.up * 0.016f, new Vector3(roadLen, 0.04f, roadW), matRoad, false, true);
            roadGo.transform.localRotation = roadRot;

            // Concrete sidewalks flanking the road (front curb + back spectator promenade)
            var swNear = AddBox("SidewalkNear", fwd * (vRoad - roadW * 0.5f - 0.95f) + Vector3.up * 0.03f, new Vector3(roadLen, 0.08f, 1.9f), matSidewalk, false, true);
            swNear.transform.localRotation = roadRot;
            var swFar = AddBox("SidewalkFar", fwd * (vRoad + roadW * 0.5f + 1.15f) + Vector3.up * 0.03f, new Vector3(roadLen, 0.08f, 2.3f), matSidewalk, false, true);
            swFar.transform.localRotation = roadRot;

            // 4) Collect all hand-painted atlas props (1 batched draw call + 1 shadow blob draw call)
            var sprV = new List<Vector3>();
            var sprUV = new List<Vector2>();
            var sprUV2 = new List<Vector4>();
            var sprCol = new List<Color>();
            var sprT = new List<int>();

            var shV = new List<Vector3>();
            var shUV = new List<Vector2>();
            var shT = new List<int>();

            var rng = new System.Random(curSeed);
            float NextF(float lo, float hi) { return lo + (float)rng.NextDouble() * (hi - lo); }

            void EmitProp(string key, Vector3 pos, float scaleMul, bool mirrorX, bool countAsProp)
            {
                if (!Atlas.TryGetValue(key, out var c)) return;
                float w = c.w * scaleMul;
                float h = w / c.asp;
                float yBot = -c.foot * h;
                float yTop = h + yBot;
                float pull = Mathf.Min(0.45f * w, 1.4f);

                float uL = mirrorX ? c.u1 : c.u0;
                float uR = mirrorX ? c.u0 : c.u1;
                float shade = NextF(0.95f, 1.03f);
                Color col = new Color(shade, shade, shade, 1f);

                int b = sprV.Count;
                sprV.Add(pos); sprV.Add(pos); sprV.Add(pos); sprV.Add(pos);
                sprUV.Add(new Vector2(uL, c.v0));
                sprUV.Add(new Vector2(uR, c.v0));
                sprUV.Add(new Vector2(uL, c.v1));
                sprUV.Add(new Vector2(uR, c.v1));
                sprUV2.Add(new Vector4(-w * 0.5f, yBot, pull, 0f));
                sprUV2.Add(new Vector4( w * 0.5f, yBot, pull, 0f));
                sprUV2.Add(new Vector4(-w * 0.5f, yTop, pull, 0f));
                sprUV2.Add(new Vector4( w * 0.5f, yTop, pull, 0f));
                sprCol.Add(col); sprCol.Add(col); sprCol.Add(col); sprCol.Add(col);
                sprT.Add(b); sprT.Add(b + 1); sprT.Add(b + 2);
                sprT.Add(b + 1); sprT.Add(b + 3); sprT.Add(b + 2);

                // Soft grounded radial shadow ellipse underneath every prop
                int sb = shV.Count;
                float sw = w * c.sh * 0.85f;
                float sd = w * c.sh * 0.58f;
                Vector3 p0 = pos + Vector3.up * 0.025f;
                shV.Add(p0 + right * (-sw) + fwd * (-sd));
                shV.Add(p0 + right * ( sw) + fwd * (-sd));
                shV.Add(p0 + right * (-sw) + fwd * ( sd));
                shV.Add(p0 + right * ( sw) + fwd * ( sd));
                shUV.Add(new Vector2(0, 0)); shUV.Add(new Vector2(1, 0));
                shUV.Add(new Vector2(0, 1)); shUV.Add(new Vector2(1, 1));
                shT.Add(sb); shT.Add(sb + 1); shT.Add(sb + 2);
                shT.Add(sb + 1); shT.Add(sb + 3); shT.Add(sb + 2);

                if (countAsProp) PropCount++;
            }

            Vector3 ToWorld(float u, float v) { return right * u + fwd * v; }

            // 4a) Continuous wooden perimeter fence behind the back sidewalk
            float vFence = vRoad + roadW * 0.5f + 2.5f;
            float fenceSpan = Mathf.Max(54f, curLotR * 2.1f);
            for (float u = -fenceSpan; u <= fenceSpan; u += 2.35f)
                EmitProp("fence", ToWorld(u, vFence), 1.0f, false, Mathf.Abs(u) <= curLotR * 1.4f && (Mathf.RoundToInt(u) % 4 == 0));

            // 4b) Street lamps lining the back promenade (every 12.5 m)
            float lampStep = 12.5f;
            for (float u = -fenceSpan + 4f; u <= fenceSpan - 4f; u += lampStep)
                EmitProp("lamp", ToWorld(u, vFence - 1.25f), 1.15f, false, true);

            // 4c) Vehicles on the two-lane road (yellow taxis + orange site vans, clear of center hero pillars)
            float vLaneNear = vRoad - 1.7f;
            float vLaneFar = vRoad + 1.7f;
            float carSpread = Mathf.Max(13f, curLotR * 0.65f);
            EmitProp("taxi", ToWorld(-carSpread - 4.5f, vLaneNear), 1.05f, true, true);
            EmitProp("van",  ToWorld( carSpread + 3.5f, vLaneFar),  1.05f, false, true);
            EmitProp("taxi", ToWorld( carSpread + 16.5f, vLaneNear), 1.02f, true, true);
            EmitProp("van",  ToWorld(-carSpread - 18.0f, vLaneFar),  1.02f, false, true);

            // 4d) Construction site clusters on LEFT & RIGHT flanks of the sand pad (100% outside building footprint & camera cone!)
            float flankU = Mathf.Max(curFootR + 3.0f, curLotR * 0.78f);
            // Keep props strictly on/just outside the sand edge, never near the camera-facing front pillars
            float flankVBack = Mathf.Clamp(curFootR * 0.28f, 2.5f, curLotR * 0.45f);
            float flankVMid = -0.8f;

            // Left flank cluster 1 (cement mixer + cinder stack + brick pallet)
            EmitProp("mixer",     ToWorld(-flankU - 0.8f, flankVBack),        1.05f, false, true);
            EmitProp("cinder",    ToWorld(-flankU - 3.2f, flankVBack + 1.4f), 1.00f, false, true);
            EmitProp("pallet",    ToWorld(-flankU - 2.6f, flankVBack - 1.6f), 1.00f, false, true);
            // Left flank cluster 2 (barricade + cones + wheelbarrow)
            EmitProp("barricade", ToWorld(-flankU - 0.5f, flankVMid - 2.4f),  1.00f, false, true);
            EmitProp("cone",      ToWorld(-flankU + 1.0f, flankVMid - 3.2f),  1.00f, false, true);
            EmitProp("cone",      ToWorld(-flankU - 1.9f, flankVMid - 3.0f),  1.00f, false, true);
            EmitProp("barrow",    ToWorld(-flankU - 3.1f, flankVMid - 0.4f),  1.02f, true,  true);

            // Right flank cluster 1 (sand pile + timber stack + skip dumpster)
            EmitProp("sand",      ToWorld( flankU + 1.2f, flankVBack + 0.5f), 1.05f, false, true);
            EmitProp("timber",    ToWorld( flankU + 3.4f, flankVBack - 1.5f), 1.00f, false, true);
            EmitProp("skip",      ToWorld( flankU + 2.8f, flankVBack + 3.2f), 1.02f, false, true);
            // Right flank cluster 2 (site cabin + barricade + cones + cinder)
            EmitProp("toilet",    ToWorld( flankU + 3.8f, flankVMid - 0.6f),  1.05f, false, true);
            EmitProp("barricade", ToWorld( flankU + 0.7f, flankVMid - 2.6f),  1.00f, true,  true);
            EmitProp("cone",      ToWorld( flankU - 0.8f, flankVMid - 3.4f),  1.00f, false, true);
            EmitProp("cone",      ToWorld( flankU + 2.1f, flankVMid - 3.1f),  1.00f, false, true);
            EmitProp("cinder",    ToWorld( flankU + 2.4f, flankVMid + 1.8f),  0.96f, true,  true);

            // 4e) Park benches, fire hydrants, bushes & framing trees along the grassy verge (outside the sand pad & front cone!)
            float lawnR = curLotR + 3.2f;
            EmitProp("bench",   ToWorld(-flankU - 5.2f, vRoad - roadW * 0.5f - 1.6f), 1.05f, false, true);
            EmitProp("bench",   ToWorld( flankU + 5.2f, vRoad - roadW * 0.5f - 1.6f), 1.05f, true,  true);
            EmitProp("hydrant", ToWorld(-flankU - 2.0f, vRoad - roadW * 0.5f - 1.2f), 1.05f, false, true);
            EmitProp("hydrant", ToWorld( flankU + 2.0f, vRoad - roadW * 0.5f - 1.2f), 1.05f, false, true);
            EmitProp("hydrant", ToWorld(-lawnR - 1.2f, -3.5f), 1.00f, false, true);
            EmitProp("bench",   ToWorld( lawnR + 2.5f, -4.5f), 1.00f, true,  true);

            // Lush bushes scattered along left/right lawn edges & near sidewalk corners (avoiding center foreground!)
            for (int i = 0; i < 16; i++)
            {
                float side = (i % 2 == 0) ? -1f : 1f;
                int k = i / 2;
                float u = side * (lawnR + NextF(0.6f, 9.5f));
                float v = Mathf.Lerp(-curLotR * 0.65f, vRoad - roadW * 0.5f - 2.2f, k / 7f) + NextF(-1.5f, 1.5f);
                EmitProp((i % 3 == 0) ? "bush2" : "bush1", ToWorld(u, v), NextF(0.90f, 1.22f), (i % 2) == 1, true);
            }

            // Lush staggered double tree line behind the wooden fence + flanking trees on far left/right lawn
            float vTrees = vFence + 3.0f;
            for (float u = -fenceSpan; u <= fenceSpan; u += NextF(5.2f, 7.8f))
            {
                string tk = (rng.NextDouble() < 0.45) ? "tree1" : ((rng.NextDouble() < 0.72) ? "tree2" : "tree3");
                float sc = NextF(1.18f, 1.62f);
                EmitProp(tk, ToWorld(u, vTrees + NextF(0f, 3.8f)), sc, rng.NextDouble() < 0.5, Mathf.Abs(u) <= curLotR * 1.6f);
            }
            // Side framing trees on left & right open lawn (never in front of hero building!)
            float[] sideVs = { -curLotR * 0.35f, curLotR * 0.12f, curLotR * 0.55f, curLotR * 0.88f };
            for (int i = 0; i < sideVs.Length; i++)
            {
                float uOff = lawnR + 4.8f + (i % 2) * 3.8f;
                EmitProp((i % 2 == 0) ? "tree1" : "tree2", ToWorld(-uOff, sideVs[i]), NextF(1.05f, 1.32f), false, true);
                EmitProp((i % 2 == 0) ? "tree2" : "tree1", ToWorld( uOff, sideVs[i] + 1.2f), NextF(1.05f, 1.32f), true, true);
            }

            // U-43: Midground park tree belts behind the neighborhood rows (same 1 batched draw call, eliminates empty green void!)
            float vMidGrove1 = vTrees + 24.5f;
            for (float u = -fenceSpan * 1.25f; u <= fenceSpan * 1.25f; u += NextF(7.5f, 11.2f))
            {
                string tk = (rng.NextDouble() < 0.45) ? "tree1" : ((rng.NextDouble() < 0.78) ? "tree2" : "tree3");
                EmitProp(tk, ToWorld(u, vMidGrove1 + NextF(-2.5f, 5.5f)), NextF(1.45f, 1.95f), rng.NextDouble() < 0.5, false);
            }
            float vMidGrove2 = vTrees + 48.0f;
            for (float u = -fenceSpan * 1.55f; u <= fenceSpan * 1.55f; u += NextF(9.0f, 13.5f))
            {
                string tk = (rng.NextDouble() < 0.50) ? "tree1" : "tree2";
                EmitProp(tk, ToWorld(u, vMidGrove2 + NextF(-3.0f, 8.0f)), NextF(1.75f, 2.35f), rng.NextDouble() < 0.5, false);
            }

            // U-36: Subtle sparse park grove & outer lawn corner details (same 1 batched draw call, 0 building occlusion)
            // 1) Soft far-midground park trees bridging the open green strip toward the skyline
            float vMidGrove3 = vTrees + 74.0f;
            for (float u = -fenceSpan * 1.45f; u <= fenceSpan * 1.45f; u += NextF(13.5f, 19.5f))
            {
                string tk = (rng.NextDouble() < 0.45) ? "tree1" : ((rng.NextDouble() < 0.80) ? "tree2" : "tree3");
                EmitProp(tk, ToWorld(u, vMidGrove3 + NextF(-4.0f, 9.0f)), NextF(1.85f, 2.45f), rng.NextDouble() < 0.5, false);
            }
            // 2) Low park shrubs softening the grass between back fence trees and distant house row 1
            for (int i = 0; i < 8; i++)
            {
                float t = (i + 0.5f) / 8f;
                float u = Mathf.Lerp(-fenceSpan * 0.72f, fenceSpan * 0.72f, t) + NextF(-2.5f, 2.5f);
                float v = vTrees + NextF(6.5f, 17.5f);
                EmitProp((i % 2 == 0) ? "bush1" : "bush2", ToWorld(u, v), NextF(0.95f, 1.30f), (i % 3) == 0, false);
            }
            // 3) Outer foreground lawn corner details (strictly |u| >= 0.82*curLotR so center building sightline stays 100% open!)
            float fgCornerU = Mathf.Max(curFootR + 5.2f, curLotR * 0.84f);
            float fgCornerV = -curLotR * 0.82f;
            EmitProp("bush1",   ToWorld(-fgCornerU,         fgCornerV),         NextF(0.92f, 1.12f), false, true);
            EmitProp("bush2",   ToWorld(-fgCornerU - 3.0f,  fgCornerV - 2.6f),  NextF(0.88f, 1.08f), true,  true);
            EmitProp("bench",   ToWorld(-fgCornerU - 2.4f,  fgCornerV - 0.5f),  0.96f,               false, true);
            EmitProp("tree3",   ToWorld(-fgCornerU - 5.2f,  fgCornerV + 2.4f),  NextF(0.95f, 1.12f), false, true);

            EmitProp("bush2",   ToWorld( fgCornerU + 0.4f,  fgCornerV + 0.3f),  NextF(0.90f, 1.10f), true,  true);
            EmitProp("bush1",   ToWorld( fgCornerU + 3.2f,  fgCornerV - 2.4f),  NextF(0.92f, 1.12f), false, true);
            EmitProp("hydrant", ToWorld( fgCornerU + 2.0f,  fgCornerV - 1.1f),  0.96f,               false, true);
            EmitProp("tree3",   ToWorld( fgCornerU + 5.4f,  fgCornerV + 2.0f),  NextF(0.95f, 1.12f), true,  true);

            // Emit batched atlas mesh + shadow blob mesh (2 draw calls total for all props!)
            if (sprV.Count > 0)
            {
                var propMesh = new Mesh { name = "BackdropPropsBatch" };
                propMesh.SetVertices(sprV);
                propMesh.SetUVs(0, sprUV);
                propMesh.SetUVs(1, sprUV2);
                propMesh.SetColors(sprCol);
                propMesh.SetTriangles(sprT, 0);
                propMesh.bounds = new Bounds(Vector3.zero, new Vector3(400f, 80f, 400f));
                ownedMeshes.Add(propMesh);
                AddMesh("AtlasProps", propMesh, Vector3.zero, Vector3.one, matAtlas, false, false);
            }
            if (shV.Count > 0)
            {
                var blobMesh = new Mesh { name = "BackdropShadowsBatch" };
                blobMesh.SetVertices(shV);
                blobMesh.SetUVs(0, shUV);
                blobMesh.SetTriangles(shT, 0);
                blobMesh.RecalculateBounds();
                ownedMeshes.Add(blobMesh);
                AddMesh("AtlasPropShadows", blobMesh, Vector3.zero, Vector3.one, matBlob, false, false);
            }

            // 5) Stylized 3D spectators safely behind the back sidewalk / fence (U-56)
            float vSpec = vFence - 1.05f;
            float specBaseU = Mathf.Max(8.5f, curFootR * 0.55f);
            float[] specOffsets = { -specBaseU - 5.2f, -specBaseU - 3.6f, -specBaseU - 1.5f, -specBaseU + 0.4f,
                                     specBaseU - 0.4f,  specBaseU + 1.6f,  specBaseU + 3.7f,  specBaseU + 5.4f };
            for (int i = 0; i < specOffsets.Length; i++)
            {
                Vector3 sp = ToWorld(specOffsets[i], vSpec + NextF(-0.35f, 0.35f));
                SpawnSpectator(sp, roadRot, i);
                PropCount++;
            }

            // 6) Layered pastel 3D neighborhood behind the tree line (U-43: fills midground depth cleanly to skyline)
            float vHouses1 = vTrees + 13.5f;
            float houseInnerU = Mathf.Max(15.5f, curLotR * 0.78f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 4; k++)
                {
                    float hu = side * (houseInnerU + k * 14.0f + NextF(-1.4f, 1.8f));
                    float hv = vHouses1 + NextF(-2.0f, 4.8f);
                    float hw = NextF(6.4f, 9.2f);
                    float hh = NextF(5.2f, 8.4f);
                    float hd = NextF(5.8f, 7.6f);
                    SpawnDistantHouse(ToWorld(hu, hv), roadRot, hw, hh, hd, (side < 0 ? 0 : 4) + k, false);
                }
            }
            // Second midground town row (leaves clean park-tree vista behind central hero spire so silhouettes stay razor sharp)
            float vHouses2 = vTrees + 34.5f;
            float[] row2Us = { -66f, -50f, -35f, -21f, 21f, 35f, 50f, 66f };
            for (int k = 0; k < row2Us.Length; k++)
            {
                float hu = row2Us[k] + NextF(-1.8f, 1.8f);
                float hv = vHouses2 + NextF(-3.0f, 5.5f);
                float hw = NextF(7.0f, 10.0f);
                float hh = NextF(6.0f, 9.6f);
                float hd = NextF(6.2f, 8.0f);
                SpawnDistantHouse(ToWorld(hu, hv), roadRot, hw, hh, hd, 8 + k, true);
            }
            // Third soft horizon town silhouettes (flanks only — center stays open green park into pastel city skyline)
            float vHouses3 = vTrees + 58.0f;
            float[] row3Us = { -78f, -58f, -40f, -25f, 25f, 40f, 58f, 78f };
            for (int k = 0; k < row3Us.Length; k++)
            {
                float hu = row3Us[k] + NextF(-2.5f, 2.5f);
                float hv = vHouses3 + NextF(-4.0f, 7.0f);
                float hw = NextF(8.5f, 12.5f);
                float hh = NextF(7.5f, 12.5f);
                float hd = NextF(7.0f, 9.0f);
                SpawnDistantHouse(ToWorld(hu, hv), roadRot, hw, hh, hd, 18 + k, true);
            }

            // 7) Subtle 3D puffy clouds floating high in the sky
            float cloudR = Mathf.Max(115f, curLotR * 3.8f);
            for (int i = 0; i < 6; i++)
            {
                float ang = curYaw + (i - 2.5f) * 0.55f;
                float cy = 54f + (i % 3) * 9f;
                Vector3 cp = new Vector3(Mathf.Sin(ang) * cloudR, cy, Mathf.Cos(ang) * cloudR);
                SpawnCloud(cp, NextF(1.0f, 1.55f));
            }
        }

        void SpawnSpectator(Vector3 pos, Quaternion facing, int idx)
        {
            var g = new GameObject("Spectator_" + idx);
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = facing;
            dynamicPieces.Add(g);

            // Chunky low-poly toy figure (~1.75 m tall): legs + colorful jacket torso + head + safety hard hat
            AddChild(g.transform, cubeMesh, new Vector3(0f, 0.42f, 0f), new Vector3(0.42f, 0.74f, 0.28f), matDarkPants);
            AddChild(g.transform, cubeMesh, new Vector3(0f, 1.06f, 0f), new Vector3(0.56f, 0.62f, 0.34f), jacketMats[idx % jacketMats.Count]);
            AddChild(g.transform, icoMesh,  new Vector3(0f, 1.56f, 0f), Vector3.one * 0.24f, matSkin);
            AddChild(g.transform, icoMesh,  new Vector3(0f, 1.72f, 0f), new Vector3(0.30f, 0.16f, 0.30f), (idx % 2 == 0) ? matHelmetYel : matHelmetWht);
        }

        void SpawnDistantHouse(Vector3 pos, Quaternion rot, float w, float h, float d, int idx, bool farRow)
        {
            var g = new GameObject("CityHouse_" + idx);
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = rot;
            dynamicPieces.Add(g);

            Material wallM = farRow ? farHouseWallMats[idx % farHouseWallMats.Count] : houseWallMats[idx % houseWallMats.Count];
            Material roofM = farRow ? farHouseRoofMats[idx % farHouseRoofMats.Count] : houseRoofMats[idx % houseRoofMats.Count];
            bool cast = !farRow;
            AddChild(g.transform, cubeMesh, new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), wallM, cast, !farRow);
            // Crisp cornice eave + stepped pitched roof silhouette (more architectural than a flat cube)
            AddChild(g.transform, cubeMesh, new Vector3(0f, h + 0.22f, 0f), new Vector3(w + 0.65f, 0.44f, d + 0.65f), matHouseTrim, cast, !farRow);
            AddChild(g.transform, cubeMesh, new Vector3(0f, h + 0.90f, 0f), new Vector3(w * 0.90f, 0.92f, d * 0.86f), roofM, cast, false);
            AddChild(g.transform, cubeMesh, new Vector3(0f, h + 1.66f, 0f), new Vector3(w * 0.66f, 0.72f, d * 0.58f), roofM, false, false);
            if (!farRow && (idx % 2 == 0))
                AddChild(g.transform, cubeMesh, new Vector3(w * 0.26f, h + 2.15f, d * 0.14f), new Vector3(0.85f, 1.35f, 0.85f), matHouseTrim, false, false);
            // Subtle architectural windows facing the demolition lot
            int floors = Mathf.Clamp(Mathf.FloorToInt(h / 2.8f), 1, farRow ? 4 : 3);
            int cols = w > 9.0f ? 3 : 2;
            for (int f = 0; f < floors; f++)
            {
                float wy = 1.65f + f * 2.45f;
                if (wy > h - 0.9f) break;
                for (int c = 0; c < cols; c++)
                {
                    float wx = cols == 2 ? (c == 0 ? -w * 0.23f : w * 0.23f) : (c - 1) * (w * 0.28f);
                    AddChild(g.transform, cubeMesh, new Vector3(wx, wy, -d * 0.5f - 0.04f), new Vector3(0.95f, 1.15f, 0.08f), matHouseWin, false, false);
                }
            }
        }

        // U-43 / U-75: Architectural material & color polish for L1-15 + parent material map for seamless fragment matching (L1-36)
        void SkinLevelMaterials(Sim sim)
        {
            activeSim = sim;
            blockMatByData.Clear();
            if (sim == null || sim.L == null || sim.blocks == null) return;
            int slot = sim.L.slot;
            string lvlName = sim.L.name ?? "";
            bool isOctagon = lvlName.IndexOf("Octagon", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isLeaningBell = slot == 6 && lvlName.IndexOf("Leaning", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isMillChimneys = slot == 7 && lvlName.IndexOf("Mill", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isStarFort = slot == 8 && lvlName.IndexOf("Star", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isWedgeTower = slot == 9 && lvlName.IndexOf("Wedge", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTwinBridge = slot == 10 && lvlName.IndexOf("Twin", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isClockSpire = slot == 11 && lvlName.IndexOf("Clock", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTieredPagoda = slot == 12 && lvlName.IndexOf("Pagoda", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isDecoSteps = slot == 13 && lvlName.IndexOf("Deco", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isDomeOpera = slot == 14 && lvlName.IndexOf("Opera", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isFireHall = slot == 15 && lvlName.IndexOf("Fire", System.StringComparison.OrdinalIgnoreCase) >= 0;

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.mr == null || m.def == null) continue;
                string k = m.def.key ?? "";
                if (isLeaningBell && m.def.hide && k == "g7uBkCore")
                {
                    // Keep m.mr.enabled false (intact core hidden), but assign ivory limestone material so shattered frags/debris match the tower shell
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE4, 0xDC, 0xCA), 0.92f);
                }
                else if (isMillChimneys && m.def.hide && k == "g7uChCore")
                {
                    // Keep chimney core hidden when intact, but skin its material to terracotta brick so mid-collapse fragments match the brick chimneys
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xE8, 0xC4, 0xB4), 0.06f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0x9A, 0x84), 0.10f, Hex32(0xC8, 0x5C, 0x40));
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x84, 0x71), 0.10f, Hex32(0xA3, 0x44, 0x2F));
                        RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xE8, 0xDD), 0.10f, Hex32(0x4A, 0x58, 0x6A));
                        RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x7D, 0x79), 0.10f, Hex32(0x3A, 0x40, 0x48));
                    }
                }
                else if (isMillChimneys && m.def.hide && k == "g7uRoofM")
                {
                    // Sawtooth factory roof core: timber material for shattered fragments + slate/wood/sky-glass polish on visible kd roofs
                    m.mr.sharedMaterial = GetSkinMat("tx-wood", Hex32(0xB4, 0x7E, 0x4E), 0.55f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x8E, 0x95, 0x9D), 0.08f, Hex32(0x5E, 0x6D, 0x7C));
                        RetintKdMatches(m.go, m.mr, Hex32(0x9D, 0xA5, 0xAD), 0.08f, Hex32(0xB8, 0x82, 0x52));
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xD3, 0xDD), 0.08f, Hex32(0x74, 0xA8, 0xC8));
                    }
                }
                else if (isStarFort && m.def.hide && k == "g7uChCore")
                {
                    // L8 Star Fort corner round towers (A/B/C/D): terracotta brick core for shattered debris + matte kiln brick drums, terracotta tile cones, ivory stone parapet & orange flags
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xEB, 0xC6, 0xB4), 0.06f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xA9, 0x93), 0.09f, Hex32(0xC8, 0x6A, 0x4D), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0xA7, 0x52, 0x3A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDC), 0.09f, Hex32(0xEC, 0xE4, 0xD3), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA3, 0xB6), 0.09f, Hex32(0xC4, 0x53, 0x34), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x93, 0xA6), 0.09f, Hex32(0x9E, 0x3E, 0x26), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x80, 0x75), 0.09f, Hex32(0xF2, 0x6A, 0x1B), -1f, 0.05f);
                    }
                }
                else if (isStarFort && m.def.hide && k == "g7uBkCore")
                {
                    // L8 Star Fort central keep (T, 45 m): deep fortress brick core for shattered debris + warm terracotta keep walls, relief bands, terracotta tile spire & orange banner
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xE6, 0xBE, 0xAC), 0.08f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xA9, 0x93), 0.09f, Hex32(0xC2, 0x62, 0x46), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0x9D, 0x4B, 0x34), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDC), 0.09f, Hex32(0xED, 0xE5, 0xD4), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA3, 0xB6), 0.09f, Hex32(0xC4, 0x53, 0x34), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x80, 0x75), 0.09f, Hex32(0xF2, 0x6A, 0x1B), -1f, 0.05f);
                    }
                }
                else if (isWedgeTower && m.def.hide && k == "g7uWgCore")
                {
                    // L9 Wedge Tower shaft (floors 2-9): terracotta brick core for shattered fragments + warm historical terracotta facade, slate-blue glass windows & ivory limestone trim
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xEB, 0xC6, 0xB2), 0.10f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0x9D, 0x87), 0.08f, Hex32(0xCC, 0x68, 0x4A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.08f, Hex32(0x52, 0x7E, 0x9B), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0xE0, 0xCF), 0.08f, Hex32(0xE6, 0xDD, 0xC9), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF0, 0xE4), 0.08f, Hex32(0xF2, 0xEB, 0xDC), -1f, 0.04f);
                    }
                }
                else if (isWedgeTower && m.def.hide && k == "g7uWgHead")
                {
                    // L9 Wedge Tower heavy top crown (floors 10-12, Wrecking Ball target): ivory limestone core for shattered debris + deep slate-blue windows, dark slate mansard blocks & burnished bronze dome
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEA, 0xE2, 0xD0), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.08f, Hex32(0x46, 0x6E, 0x8B), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x9C, 0xA7, 0xB0), 0.08f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xCD, 0xC0), 0.08f, Hex32(0x96, 0x70, 0x3E), -1f, 0.12f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x8F, 0xB8, 0xAB), 0.08f, Hex32(0x6E, 0x50, 0x2B), -1f, 0.08f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x80, 0x75), 0.08f, Hex32(0xF2, 0x6A, 0x1B), -1f, 0.05f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0xE0, 0xCF), 0.08f, Hex32(0xE4, 0xDA, 0xC6), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF0, 0xE4), 0.08f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                    }
                }
                else if (isTwinBridge && m.def.hide && k == "g7uTwCore")
                {
                    // L10 Twin Bridge twin towers (T/U, 45 m): terracotta brick core for shattered debris + rich architectural brick, crisp slate-blue glass windows & matte slate pyramid spires (no plastic silver glare)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xE8, 0xC0, 0xAE), 0.10f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.06f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.06f, Hex32(0x3A, 0x46, 0x56), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0x9A, 0x83), 0.06f, Hex32(0xC4, 0x5E, 0x42), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xB5, 0xD2, 0xE2), 0.06f, Hex32(0x58, 0x86, 0xA4), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE3, 0xD5), 0.06f, Hex32(0xE6, 0xDD, 0xCC), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xEA), 0.06f, Hex32(0xF0, 0xE8, 0xD8), -1f, 0.04f);
                    }
                }
                else if (isTwinBridge && m.def.hide && k == "g7uRoofK")
                {
                    // L10 Twin Bridge foreground market hall roof (M/N): warm timber core for shattered debris + honey-cedar timber roof slopes & dark wood ridge
                    m.mr.sharedMaterial = GetSkinMat("tx-wood", Hex32(0xAC, 0x76, 0x46), 0.55f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xB8, 0x93), 0.08f, Hex32(0xB0, 0x76, 0x46), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.08f, Hex32(0x78, 0x4C, 0x2E), -1f, 0.03f);
                    }
                }
                else if (isTwinBridge && m.def.glass)
                {
                    // L10 Twin Bridge skybridge (B) glass mullions: warm timber framing matching U10/2-ART.md
                    if (m.go != null)
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x9C, 0x7A), 0.08f, Hex32(0xA8, 0x6E, 0x3E), -1f, 0.05f);
                }
                else if (isClockSpire && m.def.hide && k == "g7uCsCore")
                {
                    // L11 Clock Spire brick shaft (C, 6-34 m): terracotta brick core for shattered debris + rich architectural brick, slate-blue lancet windows & warm limestone corner buttresses
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xEB, 0xC4, 0xB0), 0.10f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xC6, 0x60, 0x42), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x4A, 0x70, 0x8D), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xEA, 0xE1, 0xCF), -1f, 0.04f);
                    }
                }
                else if (isClockSpire && m.def.hide && k == "g7uCsHead")
                {
                    // L11 Clock Spire heavy clock room & spire (C, 34-46 m): ivory limestone core for shattered debris + matte slate spire/pinnacles, burnished gold clock bezels & high-contrast hands
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEA, 0xE2, 0xD0), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.06f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.06f, Hex32(0x3A, 0x46, 0x56), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xC8, 0x9B, 0x3C), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.06f, Hex32(0x34, 0x3A, 0x46), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xE0, 0xD5, 0xBF), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xED, 0xE5, 0xD4), -1f, 0.04f);
                    }
                }
                else if (isTieredPagoda && m.def.hide && k == "g7uPgCore")
                {
                    // L12 Tiered Pagoda upper plastered tiers (P, 36 cores): warm cream plaster/stone core for shattered debris + dark timber lattice/brackets, warm cedar corner posts & cream walls
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEA, 0xE2, 0xD0), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x9B, 0x72), 0.06f, Hex32(0x8C, 0x53, 0x2B), -1f, 0.05f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x71, 0x66), 0.06f, Hex32(0x3A, 0x2A, 0x22), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xED, 0xE4, 0xD2), -1f, 0.04f);
                    }
                }
                else if (isTieredPagoda && m.def.hide && k == "g7uPgRoof")
                {
                    // L12 Tiered Pagoda 5 heavy curved roofs (P): deep crimson tile core + retint pale slate ribs (#879AA9) & salmon slopes to rich crimson tile, dark timber balconies & burnished gold/bronze finial
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xA6, 0x34, 0x2C), 0.95f, 0.54f, 0.02f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x9A, 0xA9), 0.06f, Hex32(0x7E, 0x26, 0x20), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0x7D, 0x73), 0.06f, Hex32(0xA6, 0x34, 0x2C), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x6C, 0x63), 0.06f, Hex32(0x84, 0x29, 0x22), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x7D), 0.06f, Hex32(0xD8, 0xA9, 0x3E), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD2, 0xA2, 0x3C), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xAD, 0x78), 0.06f, Hex32(0x8C, 0x6A, 0x30), -1f, 0.14f);
                    }
                }
                else if (isDecoSteps && m.def.hide && (k == "g7uDcCore" || k == "g7uDcCoreL"))
                {
                    // L13 Deco Steps 3 stepped Art Deco towers (A/B/C): 3 distinct early-20th-century brick tones for shattered debris + deep vertical glass strips, spandrels, cream limestone courses & sunburst gold crown
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (bid == "A")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xE4, 0xB2, 0x8E), 0.16f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xB8, 0x94), 0.06f, Hex32(0xC8, 0x7A, 0x4B), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xA0, 0x7F), 0.06f, Hex32(0xA6, 0x5E, 0x36), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x9A, 0xAA), 0.06f, Hex32(0x3B, 0x58, 0x6E), -1f, 0.15f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x73, 0x87, 0x96), 0.06f, Hex32(0x28, 0x3B, 0x4A), -1f, 0.10f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xDC, 0xAD, 0x4A), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xDD, 0xD2, 0xBC), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE8, 0xD6), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA5, 0xAF, 0xB9), 0.06f, Hex32(0x58, 0x68, 0x76), -1f, 0.16f);
                        }
                    }
                    else if (bid == "B")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xEC, 0xD0, 0xA2), 0.22f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xCB, 0x9F), 0.06f, Hex32(0xD8, 0x98, 0x58), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB1, 0x87), 0.06f, Hex32(0xAE, 0x74, 0x3E), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x9A, 0xAA), 0.06f, Hex32(0x3B, 0x58, 0x6E), -1f, 0.15f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x73, 0x87, 0x96), 0.06f, Hex32(0x28, 0x3B, 0x4A), -1f, 0.10f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xDC, 0xAD, 0x4A), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xDD, 0xD2, 0xBC), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE8, 0xD6), -1f, 0.04f);
                        }
                    }
                    else
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xDA, 0x9C, 0x84), 0.14f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xA1, 0x85), 0.06f, Hex32(0xB8, 0x5B, 0x3C), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0x89, 0x70), 0.06f, Hex32(0x8E, 0x43, 0x2B), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x9A, 0xAA), 0.06f, Hex32(0x3B, 0x58, 0x6E), -1f, 0.15f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x73, 0x87, 0x96), 0.06f, Hex32(0x28, 0x3B, 0x4A), -1f, 0.10f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xDC, 0xAD, 0x4A), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xDD, 0xD2, 0xBC), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE8, 0xD6), -1f, 0.04f);
                        }
                    }
                }
                else if (isDecoSteps && m.def.hide && k == "g7uDcLedge")
                {
                    // L13 Deco Steps setback limestone ledges (6 slabs across A/B/C): cream limestone core for shattered debris + gold trim strip
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEF, 0xE7, 0xD6), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xD8, 0xA8, 0x44), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                    }
                }
                else if (isDomeOpera && m.def.hide && k == "g7uDoCore")
                {
                    // L14 Dome Opera cream body & cylindrical drum (V, 82 cores): warm cream limestone core for shattered debris + warm gold-cream walls, deep slate windows & crisp ivory columns/pilasters
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE4, 0xCF, 0xA6), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xE9, 0xD3), 0.04f, Hex32(0xE2, 0xC9, 0x9A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE6, 0xDA, 0xC0), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                    }
                }
                else if (isDomeOpera && m.def.hide && k == "g7uDoHead")
                {
                    // L14 Dome Opera heavy verdigris copper dome & lantern (V, 10 cores): patina copper-green core for shattered fragments + rich copper dome, deep teal ribs & burnished gold base ring/finial
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0x4E, 0x9C, 0x84), 0.94f, 0.56f, 0.08f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x9A, 0xD0, 0xC1), 0.06f, Hex32(0x4A, 0x9A, 0x82), -1f, 0.10f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x71, 0xA6, 0x98), 0.06f, Hex32(0x26, 0x5D, 0x4C), -1f, 0.06f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xD8, 0x91), 0.06f, Hex32(0xD8, 0xA6, 0x38), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE6, 0xDA, 0xC0), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                    }
                }
                else if (isFireHall && m.def.hide && k == "g7uFhCore")
                {
                    // L15 Fire Hall red brick hose-drying tower (T, 27 cores): classic crimson firehouse brick core for shattered debris + deep corner piers, slate glass & cream limestone bands
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xD8, 0x7A, 0x68), 0.06f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x8B, 0x7A), 0.06f, Hex32(0xB8, 0x42, 0x32), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x7C, 0x6C), 0.06f, Hex32(0x8C, 0x30, 0x24), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x38, 0x56, 0x6E), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                    }
                }
                else if (isFireHall && m.def.hide && k == "g7uFhHead")
                {
                    // L15 Fire Hall bell loggia & slate pyramid cap (T, 9 cores): warm cream limestone core for shattered debris + matte slate cap, burnished bronze alarm bell & deep arch shadows
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEB, 0xE2, 0xCE), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.05f, Hex32(0x36, 0x42, 0x52), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD2, 0xA2, 0x38), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x76, 0x71), 0.05f, Hex32(0x36, 0x2B, 0x26), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xD8, 0xCC, 0xB2), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                        // Open belfry visual fix: hide the 4 protruding cream full-disc cyls (which clip through the slate spire)
                        // and the 4 opaque recess plates so the open 4-column belfry cleanly frames the golden brass fire bell.
                        var kdRenderers = m.go.GetComponentsInChildren<MeshRenderer>(true);
                        for (int r = 0; r < kdRenderers.Length; r++)
                        {
                            var kr = kdRenderers[r];
                            if (kr == null || kr == m.mr) continue;
                            Vector3 ls = kr.transform.localScale;
                            Vector3 lp = kr.transform.localPosition;
                            bool protrudingDisc = ls.y <= 0.15f && ls.x >= 3.5f && ls.x <= 4.8f && ls.z >= 3.5f && ls.z <= 4.8f && Mathf.Abs(lp.y - 1.225f) < 0.35f;
                            bool opaquePlate = ls.y >= 2.0f && ls.y <= 2.8f && (ls.x <= 0.12f || ls.z <= 0.12f);
                            if (protrudingDisc || opaquePlate) kr.enabled = false;
                        }
                    }
                }
                else if (slot >= 1 && slot <= 15 && !m.keep && !m.prop && !m.def.glass && !m.def.hide)
                {
                    Material skin = null;

                    if (slot == 1) // Pillar Stage: deep russet stilts, honey wood pavilion, slate blue-grey curved roofs
                    {
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xD2, 0xBA), 0.92f);
                        else if (k == "wpost")
                        {
                            bool groundStilt = (m.spawn.z < 3f && m.spawn.y < 12.6f) || (m.spawn.z >= 3f && m.spawn.y < 5.3f);
                            skin = groundStilt
                                ? GetSkinMat("tx-wood", Hex32(0x8D, 0x47, 0x2E), 0.88f)
                                : GetSkinMat("tx-wood", Hex32(0xB4, 0x6F, 0x3E), 0.65f);
                        }
                        else if (k == "mdW" || k == "wPod") skin = GetSkinMat("tx-wood", Hex32(0xA8, 0x69, 0x3C), 0.62f);
                        else if (k == "wwall") skin = GetSkinMat("tx-wood", Hex32(0xE8, 0xC3, 0x8B), 0.42f);
                        else if (k == "g7uRoof" || k == "g7uRoofH") skin = GetSkinMat("tx-stone", Hex32(0x4E, 0x65, 0x7A), 0.95f);

                        // Harmonize pale slate kd curved eaves into rich cohesive East-Asian roof slate
                        if (m.go != null && (k == "g7uRoof" || k == "g7uRoofH" || k == "mdW"))
                            RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x9A, 0xA9), 0.14f, Hex32(0x5A, 0x72, 0x87));
                    }
                    else if (slot == 2) // Spire Belfry: dark russet 4 legs, weathered dark shingle spire/roofs, warm log church & cottages
                    {
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xCF, 0xB8), 0.92f);
                        else if (k == "wpost") skin = GetSkinMat("tx-wood", Hex32(0x86, 0x40, 0x28), 0.88f);
                        else if (k == "mdW") skin = GetSkinMat("tx-wood", Hex32(0x8E, 0x5B, 0x37), 0.72f);
                        else if (k == "wwall")
                        {
                            bool towerShaft = Mathf.Abs(m.spawn.x) < 4.5f && m.spawn.z < -4.0f && m.spawn.y > 7.5f;
                            bool sideCottage = Mathf.Abs(m.spawn.x) >= 6.5f;
                            if (towerShaft) skin = GetSkinMat("tx-stone", Hex32(0x74, 0x54, 0x3F), 0.95f);
                            else if (sideCottage) skin = GetSkinMat("tx-wood", Hex32(0xD4, 0xA7, 0x6F), 0.45f);
                            else skin = GetSkinMat("tx-wood", Hex32(0xBE, 0x83, 0x4E), 0.55f);
                        }
                        else if (k == "g7uShin" || k == "g7uShinH") skin = GetSkinMat("tx-stone", Hex32(0x55, 0x3C, 0x2E), 0.96f, 0.54f, 0.02f);
                    }
                    else if (slot == 3) // Clock House: crisp Nordic cream-white clapboard, deep slate tower legs, terracotta-red metal roofs
                    {
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xC0), 0.92f);
                        else if (k == "wpost")
                        {
                            bool towerLeg = Mathf.Abs(m.spawn.x) < 4.5f && m.spawn.y < 6.5f;
                            skin = towerLeg
                                ? GetSkinMat("tx-wood", Hex32(0x41, 0x55, 0x69), 0.96f)
                                : GetSkinMat("tx-wood", Hex32(0x57, 0x6C, 0x80), 0.95f);
                        }
                        else if (k == "wwall") skin = GetSkinMat("tx-wood", Hex32(0xF5, 0xF0, 0xE3), 1.00f);
                        else if (k == "mdW") skin = GetSkinMat("tx-wood", Hex32(0x7E, 0x8C, 0x99), 0.92f);
                        else if (k == "g7uRoof" || k == "g7uShin") skin = GetSkinMat("tx-stone", Hex32(0xCA, 0x49, 0x3A), 0.96f);

                        if (m.go != null && (k == "g7uRoof" || k == "g7uShin"))
                            RetintKdMatches(m.go, m.mr, Hex32(0xE4, 0x87, 0x78), 0.14f, Hex32(0xCE, 0x54, 0x45));
                    }
                    else if (slot == 4) // Pile Light (Brick intro!): white coastal 6-leg lighthouse, signal-red keeper room, true terracotta brick houses
                    {
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCF, 0xBF), 0.92f);
                        else if (k == "wpost") skin = GetSkinMat("tx-wood", Hex32(0xF0, 0xED, 0xE5), 1.00f);
                        else if (k == "wwall")
                            skin = (m.spawn.y < 5.0f)
                                ? GetSkinMat("tx-wood", Hex32(0xF0, 0xED, 0xE5), 1.00f)
                                : GetSkinMat("tx-wood", Hex32(0xC8, 0x3E, 0x31), 1.00f);
                        else if (k == "mdW") skin = GetSkinMat("tx-wood", Hex32(0xE2, 0xDE, 0xD5), 0.98f);
                        else if (k == "g7uRoof") skin = GetSkinMat("tx-stone", Hex32(0x3D, 0x44, 0x4E), 0.98f);
                        else if (k == "bk" || k == "bkw" || k == "a1mdB") skin = GetSkinMat("tx-brick", Hex32(0xFA, 0xEA, 0xE2), 0.00f);
                        else if (k == "g7uShin") skin = GetSkinMat("tx-stone", Hex32(0x8E, 0x5E, 0x38), 0.95f, 0.55f, 0.02f);
                    }
                    else if (slot == 5) // Red Barn (current L5) or Octagon Farm (future U5)
                    {
                        if (isOctagon)
                        {
                            if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xCF, 0xBA), 0.92f);
                            else if (k == "bk" || k == "bkw" || k == "a1mdB") skin = GetSkinMat("tx-brick", Hex32(0xFA, 0xEA, 0xE2), 0.00f);
                            else if (k == "wpost") skin = GetSkinMat("tx-wood", Hex32(0x78, 0x3E, 0x28), 0.88f);
                            else if (k == "g7uRoof" || k == "g7roofL") skin = GetSkinMat("tx-stone", Hex32(0x5E, 0x67, 0x72), 0.95f);
                            else if (k == "wwall")
                                skin = (m.spawn.z > 3.5f)
                                    ? GetSkinMat("tx-wood", Hex32(0xBC, 0x36, 0x2E), 0.98f)
                                    : GetSkinMat("tx-wood", Hex32(0xCA, 0x94, 0x5B), 0.45f);
                        }
                        else
                        {
                            if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xCF, 0xBA), 0.90f);
                            else if (k == "g7roofL") skin = GetSkinMat("tx-stone", Hex32(0x4E, 0x5B, 0x68), 0.95f);
                            else if (k == "wpost") skin = GetSkinMat("tx-wood", Hex32(0xA6, 0x64, 0x38), 0.42f);
                        }
                    }
                    else if (isLeaningBell) // L6 Leaning Bell (U-43): weathered stone-brick tower plinth, 3 warm Mediterranean brick townhouses, terracotta tile roofs
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                        else if (k == "a1mdB") skin = GetSkinMat("tx-stone", Hex32(0xDE, 0xD5, 0xC2), 0.92f);
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "T") skin = GetSkinMat("tx-brick", Hex32(0xE6, 0xCA, 0xBA), 0.28f);
                            else if (bid == "B") skin = GetSkinMat("tx-brick", Hex32(0xFA, 0xE6, 0xDC), 0.00f);
                            else if (bid == "C") skin = GetSkinMat("tx-brick", Hex32(0xF8, 0xD2, 0xAC), 0.24f);
                            else skin = GetSkinMat("tx-brick", Hex32(0xC8, 0x80, 0x6E), 0.22f);
                        }
                        else if (k == "g7uShin" || k == "g7uRoof")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xC2, 0x56, 0x34), 0.95f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.14f, Hex32(0xCE, 0x62, 0x3D));
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.14f, Hex32(0x8E, 0x3D, 0x26));
                            }
                        }
                    }
                    else if (isMillChimneys) // L7 Mill Chimneys (U-43): kiln-brick chimney plinths, brighter textile mill brick, honey timber shed with dark shingle roof
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                        else if (k == "a1mdB") skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xD6, 0xC5), 0.92f);
                        else if (k == "bk" || k == "bkw")
                        {
                            skin = bid == "M"
                                ? GetSkinMat("tx-brick", Hex32(0xFC, 0xE2, 0xD4), 0.00f)
                                : GetSkinMat("tx-brick", Hex32(0xDB, 0xB8, 0xAC), 0.12f);
                        }
                        else if (k == "wpost") skin = GetSkinMat("tx-wood", Hex32(0x9A, 0x5A, 0x32), 0.65f);
                        else if (k == "mdW") skin = GetSkinMat("tx-wood", Hex32(0xAE, 0x6E, 0x3E), 0.55f);
                        else if (k == "wwall") skin = GetSkinMat("tx-wood", Hex32(0xE8, 0xBC, 0x84), 0.38f);
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x82, 0x54, 0x32), 0.95f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xE4, 0x87, 0x78), 0.12f, Hex32(0x8B, 0x5B, 0x37));
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.12f, Hex32(0x63, 0x3E, 0x24));
                            }
                        }
                    }
                    else if (isStarFort) // L8 Star Fort (U-43, HARD): cohesive kiln terracotta tower/keep plinths, darker fortress brick curtain walls (F/L) to highlight tower targets, ivory stone trim
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        bool isCurtain = bid == "F" || bid == "L";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDD, 0xD4, 0xC2), 0.92f);
                        else if (k == "a1mdB")
                        {
                            if (isCurtain)
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x72, 0x60), 0.28f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0x9C, 0x4A, 0x36), -1f, 0.04f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE4, 0xDC, 0xCA), 0.92f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (isCurtain)
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x72, 0x60), 0.28f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0x9C, 0x4A, 0x36), -1f, 0.04f);
                            }
                            else if (bid == "T")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xE0, 0xB4, 0xA0), 0.18f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xEA, 0xC2, 0xB0), 0.14f);
                            }
                        }
                    }
                    else if (isWedgeTower) // L9 Wedge Tower (U-43, Ball): cohesive terracotta wedge ground floor, deeper flanking brick townhouses (A/B) with warm terracotta tile roofs
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD3, 0xC1), 0.92f);
                        else if (k == "a1mdB")
                        {
                            skin = bid == "W"
                                ? GetSkinMat("tx-stone", Hex32(0xE8, 0xDF, 0xCD), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xE2, 0xD9, 0xC8), 0.92f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "W")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xEC, 0xC8, 0xB4), 0.14f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.08f, Hex32(0x4A, 0x74, 0x94), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC0, 0x8A, 0x77), 0.08f, Hex32(0xB8, 0x61, 0x46), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0xE0, 0xCF), 0.08f, Hex32(0xE6, 0xDD, 0xC9), -1f, 0.04f);
                                }
                            }
                            else if (bid == "A")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xD6, 0xA2, 0x90), 0.18f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xDF, 0xAC, 0x96), 0.16f);
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xB2, 0x4E, 0x32), 0.95f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.12f, Hex32(0xC6, 0x5C, 0x39), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.12f, Hex32(0x8B, 0x3B, 0x24), -1f, 0.03f);
                            }
                        }
                    }
                    else if (isTwinBridge) // L10 Twin Bridge (U-43, Multi-wave): brighter sunlit market hall foreground (M/N), deeper cohesive twin towers ground floor (T/U), warm timber skybridge (B)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        bool isMarket = bid == "M" || bid == "N";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD3, 0xC1), 0.92f);
                        else if (k == "a1mdB")
                        {
                            skin = isMarket
                                ? GetSkinMat("tx-stone", Hex32(0xDF, 0xD2, 0xBE), 0.90f)
                                : GetSkinMat("tx-stone", Hex32(0xE6, 0xDD, 0xCC), 0.92f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (isMarket)
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xFA, 0xD4, 0xBC), 0.08f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0x81, 0x76), 0.06f, Hex32(0xD8, 0x48, 0x36), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x7A, 0x69, 0x5E), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0x9C, 0x86), 0.06f, Hex32(0xCE, 0x76, 0x56), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xE2, 0xB6, 0xA2), 0.16f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB5, 0xD2, 0xE2), 0.06f, Hex32(0x52, 0x7E, 0x9B), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x74, 0x64, 0x5A), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "mdW")
                        {
                            skin = GetSkinMat("tx-wood", Hex32(0xB8, 0x7E, 0x4A), 0.48f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x9C, 0x7A), 0.08f, Hex32(0xA8, 0x6E, 0x3E), -1f, 0.05f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.08f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                            }
                        }
                    }
                    else if (isClockSpire) // L11 Clock Spire (U-43, U-83): cohesive brick tower base (C), 3 stepped-tone brick townhouses (P/Q/R) with vivid striped awnings & warm terracotta tile roofs
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD3, 0xC1), 0.92f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xDF, 0xD5, 0xC0), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xE6, 0xDD, 0xCB), 0.92f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xEA, 0xE1, 0xCF), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "C")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xEA, 0xC2, 0xAE), 0.14f);
                                if (m.go != null)
                                {
                                    // Supports both classic bkw walls and U-83 openSkin decor walls hosted on corner bk piers (0 color collisions)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xC6, 0x60, 0x42), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x4A, 0x70, 0x8D), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x5E, 0x46, 0x38), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xDE, 0xD3, 0xBD), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xEA, 0xE1, 0xCF), -1f, 0.04f);
                                }
                            }
                            else if (bid == "P")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xF6, 0xD8, 0xCA), 0.04f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x56, 0x84, 0xA2), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0x82, 0x76), 0.06f, Hex32(0xD6, 0x42, 0x34), -1f, 0.05f);
                                }
                            }
                            else if (bid == "Q")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xF8, 0xCF, 0xA8), 0.22f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x56, 0x84, 0xA2), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0xA3, 0xC5), 0.06f, Hex32(0x3D, 0x7C, 0xB2), -1f, 0.05f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xCA, 0x86, 0x72), 0.22f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x56, 0x84, 0xA2), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x76, 0xBA, 0xA1), 0.06f, Hex32(0x3E, 0x99, 0x74), -1f, 0.05f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xBA, 0x52, 0x34), 0.95f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.12f, Hex32(0xC8, 0x5B, 0x38), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.12f, Hex32(0x8C, 0x3C, 0x24), -1f, 0.03f);
                            }
                        }
                    }
                    else if (isTieredPagoda) // L12 Tiered Pagoda (U-43, U-83): stone podium + cream plastered pagoda ground floor (P), cream shrine hall (H), terracotta bell pavilion (B) with bronze bell & crimson tile roofs
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = bid == "P"
                                ? GetSkinMat("tx-stone", Hex32(0xC8, 0xC0, 0xB0), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xCF, 0xC7, 0xB8), 0.92f);
                            if (m.go != null && bid == "P")
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xC4, 0xBC, 0xB0), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xCA, 0xC2), 0.06f, Hex32(0xA2, 0x9A, 0x8E), -1f, 0.04f);
                            }
                        }
                        else if (k == "a1mdB")
                        {
                            if (bid == "P")
                            {
                                skin = GetSkinMat("tx-wood", Hex32(0x6C, 0x44, 0x28), 0.65f);
                            }
                            else if (bid == "B")
                            {
                                skin = GetSkinMat("tx-wood", Hex32(0x78, 0x4A, 0x2A), 0.55f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xAD, 0x78), 0.06f, Hex32(0x8C, 0x6A, 0x30), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD2, 0xA2, 0x3C), -1f, 0.18f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xD5, 0xC2), 0.92f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "P")
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xE6, 0xCE, 0xBE), 0.35f)
                                    : GetSkinMat("tx-brick", Hex32(0xEF, 0xE6, 0xD6), 0.85f);
                                if (m.go != null)
                                {
                                    // Supports both classic bkw walls and U-83 openSkin plaster/timber decor hosted on corner bk piers (0 color collisions)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xBE, 0xB6, 0xA8), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x9B, 0x72), 0.06f, Hex32(0x8C, 0x53, 0x2B), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x71, 0x66), 0.06f, Hex32(0x3A, 0x2A, 0x22), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xED, 0xE4, 0xD2), -1f, 0.04f);
                                }
                            }
                            else if (bid == "H")
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xE2, 0xB6, 0x9E), 0.24f)
                                    : GetSkinMat("tx-brick", Hex32(0xED, 0xE3, 0xD0), 0.85f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x54, 0x7F, 0x9C), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.06f, Hex32(0xE6, 0xDE, 0xC8), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xE4, 0x9E, 0x86), 0.10f)
                                    : GetSkinMat("tx-brick", Hex32(0xEA, 0xDC, 0xC8), 0.72f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x54, 0x7F, 0x9C), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.06f, Hex32(0xE6, 0xDE, 0xC8), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x9E, 0x32, 0x2A), 0.95f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0x7D, 0x73), 0.08f, Hex32(0xA6, 0x34, 0x2C), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.08f, Hex32(0x7E, 0x26, 0x20), -1f, 0.03f);
                            }
                        }
                    }
                    else if (isDecoSteps) // L13 Deco Steps (U-43, U-83): 3 stepped Art Deco brick bases (A ochre-terracotta, B golden buff, C deep terracotta) + cream limestone decks & dark glass lobbies
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDA, 0xD1, 0xC0), 0.92f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xDD, 0xD2, 0xBC), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xEA, 0xE1, 0xCE), 0.92f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "A") skin = GetSkinMat("tx-brick", Hex32(0xE4, 0xB2, 0x8E), 0.20f);
                            else if (bid == "B") skin = GetSkinMat("tx-brick", Hex32(0xF2, 0xCE, 0x9C), 0.30f);
                            else skin = GetSkinMat("tx-brick", Hex32(0xDC, 0x98, 0x80), 0.14f);

                            if (m.go != null)
                            {
                                // Supports both classic bkw walls and U-83 openSkin decor walls hosted on corner bk piers (0 color collisions)
                                if (bid == "A")
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xB8, 0x94), 0.06f, Hex32(0xC8, 0x7A, 0x4B), -1f, 0.04f);
                                else if (bid == "B")
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xCB, 0x9F), 0.06f, Hex32(0xD8, 0x98, 0x58), -1f, 0.04f);
                                else
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xA1, 0x85), 0.06f, Hex32(0xB8, 0x5B, 0x3C), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x9A, 0xAA), 0.06f, Hex32(0x3B, 0x58, 0x6E), -1f, 0.15f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xDC, 0xAD, 0x4A), -1f, 0.18f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xDD, 0xD2, 0xBC), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                            }
                        }
                    }
                    else if (isDomeOpera) // L14 Dome Opera (U-43, U-83, HARD): heavy ochre rusticated dome piers (V), bright ivory portico (F), warm cream opera wings (A/B) with matte slate mansard roofs
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                            if (m.go != null)
                            {
                                if (bid == "V")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF0, 0xE5, 0xCE), 0.04f, Hex32(0xD8, 0xC5, 0xA0), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE8, 0xDE, 0xC8), -1f, 0.04f);
                                }
                                else if (bid == "F")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE8, 0xDE, 0xC8), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "a1mdB")
                        {
                            if (bid == "V")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xF4, 0xEC, 0xDC), 0.92f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                            }
                            else if (bid == "F")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xF2, 0xEA, 0xDA), 0.92f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF0, 0xE5, 0xCE), 0.04f, Hex32(0xDE, 0xC4, 0x98), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xD8, 0x91), 0.06f, Hex32(0xD8, 0xA6, 0x38), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE6, 0xDC, 0xC8), 0.92f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "V")
                            {
                                if (k == "bk")
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xCE, 0xA8, 0x76), 0.34f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xC2, 0xA3), 0.06f, Hex32(0xA6, 0x84, 0x54), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xEA, 0xE0, 0xCC), -1f, 0.04f);
                                    }
                                }
                                else
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xE6, 0xCF, 0xA4), 0.60f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE6, 0xDA, 0xC0), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x48, 0x36, 0x2C), -1f, 0.04f);
                                    }
                                }
                            }
                            else if (bid == "F")
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xF5, 0xEE, 0xDF), 0.88f)
                                    : GetSkinMat("tx-brick", Hex32(0xEC, 0xDC, 0xBC), 0.72f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE6, 0xDA, 0xC0), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF8, 0xF3, 0xE6), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x4A, 0x38, 0x2E), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                if (k == "bk")
                                {
                                    skin = bid == "A"
                                        ? GetSkinMat("tx-brick", Hex32(0xDC, 0xC2, 0x98), 0.45f)
                                        : GetSkinMat("tx-brick", Hex32(0xD4, 0xB8, 0x8E), 0.45f);
                                    if (m.go != null)
                                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEC, 0xE4, 0xD3), -1f, 0.04f);
                                }
                                else
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xE4, 0xCC, 0xA0), 0.58f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xF0, 0xE8, 0xD8), -1f, 0.04f);
                                    }
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x46, 0x54, 0x66), 0.95f, 0.54f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.07f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x34, 0x40, 0x50), -1f, 0.04f);
                            }
                        }
                    }
                    else if (isFireHall) // L15 Fire Hall (U-43, U-83, Keep intro): bold crimson fire station (T) with 3 arched engine doors + 2 warm terracotta sheds (P/Q); blue school (keep) untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xD8, 0xCC, 0xB2), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            if (bid == "T")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xEB, 0xE2, 0xCE), 0.92f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE0, 0xD6, 0xC4), 0.92f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "T")
                            {
                                if (k == "bk")
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xCA, 0x6E, 0x5E), 0.06f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xD8, 0xCC, 0xB2), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                                    }
                                }
                                else
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xDF, 0x82, 0x6E), 0.04f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x62, 0x6E), 0.05f, Hex32(0x7C, 0x1C, 0x26), -1f, 0.06f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x72, 0x78), 0.05f, Hex32(0xA6, 0x2D, 0x34), -1f, 0.06f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x38, 0x56, 0x6E), -1f, 0.15f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                                    }
                                }
                            }
                            else
                            {
                                skin = bid == "P"
                                    ? GetSkinMat("tx-brick", Hex32(0xEC, 0xB4, 0x9C), 0.06f)
                                    : GetSkinMat("tx-brick", Hex32(0xCC, 0x80, 0x6C), 0.10f);
                                if (m.go != null && k == "bk")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                                }
                                else if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xB4, 0x50, 0x30), 0.95f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x9D, 0x7D), 0.07f, Hex32(0xBA, 0x56, 0x34), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x88, 0x3C, 0x24), -1f, 0.03f);
                            }
                        }
                    }

                    if (skin != null)
                        m.mr.sharedMaterial = skin;

                    // U-43 visual fix: stand upright horizontal protruding "kd cyl" arch discs on wall panels (L03..L15, visual-only)
                    if (m.go != null && m.d != null && (k == "wwall" || k == "bkw"))
                        FixWallArchDiscs(m);
                }

                // Always remember each block's final rendered material so its fragments keep the exact same texture/skin
                if (m.d != null && m.mr.sharedMaterial != null)
                    blockMatByData[m.d] = m.mr.sharedMaterial;
            }
        }

        // Cached subtly darkened fragment material preserving parent texture, _TexDesat, and hue (U-75)
        Material GetFragMat(Material parentMat)
        {
            if (parentMat == null) return null;
            if (fragMatCache.TryGetValue(parentMat, out var cached) && cached != null) return cached;
            Color c = parentMat.color;
            // Preserve exact color keys for keep/barrel so HybridCasualToy special shading stays active
            bool isSpecial =
                (Mathf.Abs(c.r - 0.694f) + Mathf.Abs(c.g - 0.830f) + Mathf.Abs(c.b - 1.000f) < 0.06f) ||
                (Mathf.Abs(c.r - 1.000f) + Mathf.Abs(c.g - 0.739f) + Mathf.Abs(c.b - 0.724f) < 0.06f);
            if (isSpecial)
            {
                fragMatCache[parentMat] = parentMat;
                return parentMat;
            }
            var m = new Material(parentMat)
            {
                color = Color.Lerp(c, new Color(0.18f, 0.15f, 0.13f, 1f), 0.12f),
                enableInstancing = true
            };
            fragMatCache[parentMat] = m;
            return m;
        }

        // Visual-only fix for wall-mounted "kd cyl" arch heads exported unrotated (localRotation = identity) at half + diameter/2,
        // which otherwise protrude horizontally out from facades like flat awnings (L03, L04, L06-L12, L14, L15).
        // Stands each disc upright flush onto the wall face behind the inner glass/door layer; idempotent & no-op once already rotated.
        static void FixWallArchDiscs(Member m)
        {
            Vector3 h = m.d.h;
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.gameObject.name != "kd cyl") continue;
                var tr = r.transform;
                if (Quaternion.Angle(tr.localRotation, Quaternion.identity) >= 0.5f) continue;
                Vector3 ls = tr.localScale;
                if (ls.y > 0.15f || ls.x < 0.8f || Mathf.Abs(ls.x - ls.z) > 0.05f) continue;
                Vector3 lp = tr.localPosition;
                bool onX = Mathf.Abs(lp.z) < 0.05f && Mathf.Abs(Mathf.Abs(lp.x) - (h.x + ls.x * 0.5f)) < 0.08f;
                bool onZ = Mathf.Abs(lp.x) < 0.05f && Mathf.Abs(Mathf.Abs(lp.z) - (h.z + ls.z * 0.5f)) < 0.08f;
                if (!onX && !onZ) continue;
                float t = ls.y > 0.105f ? 0.115f : 0.076f;
                if (onX)
                {
                    tr.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    tr.localScale = new Vector3(ls.x, t, ls.z);
                    tr.localPosition = new Vector3(Mathf.Sign(lp.x) * (h.x + t * 0.5f), lp.y, lp.z);
                }
                else
                {
                    tr.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    tr.localScale = new Vector3(ls.x, t, ls.z);
                    tr.localPosition = new Vector3(lp.x, lp.y, Mathf.Sign(lp.z) * (h.z + t * 0.5f));
                }
            }
        }

        void RetintKdMatches(GameObject blockGo, MeshRenderer mainMr, Color fromCol, float tol, Color toCol, float hemiOverride = -1f, float specOverride = -1f)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                float diff = Mathf.Abs(c.r - fromCol.r) + Mathf.Abs(c.g - fromCol.g) + Mathf.Abs(c.b - fromCol.b);
                if (diff <= tol)
                    r.sharedMaterial = GetSkinMat(null, toCol, 0f, hemiOverride, specOverride);
            }
        }

        Material GetSkinMat(string texName, Color col, float texDesat, float hemiOverride = -1f, float specOverride = -1f)
        {
            string key = (texName ?? "plain") + "_" + ColorUtility.ToHtmlStringRGBA(col) + "_" + Mathf.RoundToInt(texDesat * 100f)
                + "_" + Mathf.RoundToInt(hemiOverride * 100f) + "_" + Mathf.RoundToInt(specOverride * 100f);
            if (skinMatCache.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(matBase) { color = col, enableInstancing = true };
            if (!string.IsNullOrEmpty(texName))
            {
                if (!skinTexCache.TryGetValue(texName, out var tx) || tx == null)
                {
                    tx = Resources.Load<Texture2D>("UI/" + texName);
                    skinTexCache[texName] = tx;
                }
                if (tx != null) m.mainTexture = tx;
            }
            else if (m.HasProperty("_MainTex"))
            {
                m.mainTexture = null;
            }
            if (m.HasProperty("_TexDesat")) m.SetFloat("_TexDesat", texDesat);
            if (hemiOverride >= 0f && m.HasProperty("_HemiStrength")) m.SetFloat("_HemiStrength", hemiOverride);
            if (specOverride >= 0f && m.HasProperty("_SpecStrength")) m.SetFloat("_SpecStrength", specOverride);
            skinMatCache[key] = m;
            return m;
        }

        static Color Hex32(byte r, byte g, byte b) { return new Color32(r, g, b, 255); }

        void SpawnCloud(Vector3 pos, float scale)
        {
            var g = new GameObject("Cloud");
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos;
            dynamicPieces.Add(g);
            cloudNodes.Add(g.transform);

            AddChild(g.transform, icoMesh, new Vector3(0f, 0f, 0f), new Vector3(8.5f, 3.8f, 5.2f) * scale, matCloud, false, false);
            AddChild(g.transform, icoMesh, new Vector3(-5.2f, -0.7f, 0.4f) * scale, new Vector3(5.6f, 2.9f, 4.2f) * scale, matCloud, false, false);
            AddChild(g.transform, icoMesh, new Vector3( 5.4f, -0.5f, -0.3f) * scale, new Vector3(6.2f, 3.1f, 4.4f) * scale, matCloud, false, false);
        }

        void AddChild(Transform parent, Mesh mesh, Vector3 pos, Vector3 scale, Material mat, bool castShadow = true, bool recvShadow = true)
        {
            var c = new GameObject("p");
            c.transform.SetParent(parent, false);
            c.transform.localPosition = pos;
            c.transform.localScale = scale;
            c.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = c.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = recvShadow;
        }

        Mesh GrabMesh(PrimitiveType t)
        {
            var g = GameObject.CreatePrimitive(t);
            var m = g.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(g);
            return m;
        }

        Mesh BuildCylinderBand(float radius, float height, float yBase, int segs)
        {
            var verts = new Vector3[(segs + 1) * 2];
            var uvs = new Vector2[(segs + 1) * 2];
            var tris = new int[segs * 6];
            for (int i = 0; i <= segs; i++)
            {
                float u = i / (float)segs;
                float a = u * Mathf.PI * 2f;
                float x = Mathf.Sin(a) * radius;
                float z = Mathf.Cos(a) * radius;
                verts[i * 2]     = new Vector3(x, yBase, z);
                verts[i * 2 + 1] = new Vector3(x, yBase + height, z);
                uvs[i * 2]       = new Vector2(u, 0f);
                uvs[i * 2 + 1]   = new Vector2(u, 1f);
            }
            for (int i = 0; i < segs; i++)
            {
                int k = i * 6, v = i * 2;
                // Inward-facing winding (BackSide cylinder viewed from inside)
                tris[k]     = v;
                tris[k + 1] = v + 1;
                tris[k + 2] = v + 2;
                tris[k + 3] = v + 2;
                tris[k + 4] = v + 1;
                tris[k + 5] = v + 3;
            }
            var m = new Mesh { name = "CitySkyBandMesh" };
            m.vertices = verts;
            m.uv = uvs;
            m.triangles = tris;
            m.RecalculateBounds();
            ownedMeshes.Add(m);
            return m;
        }

        Mesh BuildGroundQuad(float sizeX, float sizeZ)
        {
            float hx = sizeX * 0.5f, hz = sizeZ * 0.5f;
            var m = new Mesh { name = "OrganicPadQuad" };
            m.vertices = new[] { new Vector3(-hx, 0, -hz), new Vector3(hx, 0, -hz), new Vector3(-hx, 0, hz), new Vector3(hx, 0, hz) };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            m.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            m.triangles = new[] { 0, 2, 1, 1, 2, 3 };
            m.RecalculateBounds();
            ownedMeshes.Add(m);
            return m;
        }

        Mesh BuildRoadStrip(float lengthX, float tileLen)
        {
            float repV = lengthX / Mathf.Max(1f, tileLen);
            var m = new Mesh { name = "AsphaltRoadStrip" };
            // Unit XZ quad scaled by transform (roadLen, 0.04, roadW) so HybridCasualToy treats it cleanly as a ground plane
            m.vertices = new[] { new Vector3(-0.5f, 0, -0.5f), new Vector3(0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f) };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            // tx-road.png has yellow lines along U=0/1 and white dashes along V -> map U across road Z, V along road X
            m.uv = new[] { new Vector2(0, 0), new Vector2(0, repV), new Vector2(1, 0), new Vector2(1, repV) };
            m.triangles = new[] { 0, 2, 1, 1, 2, 3 };
            m.RecalculateBounds();
            ownedMeshes.Add(m);
            return m;
        }

        static Texture2D BuildRadialShadowTex()
        {
            const int S = 64;
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[S * S];
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f) / S * 2f - 1f;
                    float dy = (y + 0.5f) / S * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = 1f - Mathf.SmoothStep(0.22f, 1.0f, r);
                    px[y * S + x] = new Color(1f, 1f, 1f, a * a);
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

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

        GameObject AddBox(string name, Vector3 pos, Vector3 scale, Material mat, bool castShadow = true, bool recvShadow = true)
        {
            return AddMesh(name, cubeMesh, pos, scale, mat, castShadow, recvShadow);
        }

        GameObject AddMesh(string name, Mesh mesh, Vector3 pos, Vector3 scale, Material mat, bool castShadow = true, bool recvShadow = true)
        {
            var g = new GameObject(name);
            g.transform.SetParent(root.transform, false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = recvShadow;
            dynamicPieces.Add(g);
            return g;
        }
    }
}
