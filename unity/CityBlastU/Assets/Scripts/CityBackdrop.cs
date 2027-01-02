// Living Hybrid-Casual City Diorama around the demolition lot (U-61 + U-56):
// - 360-deg sunlit sky dome + repeating pastel city skyline & clouds band (CitySkyBand.shader + UI/la-skyline)
// - Organic soft-edged sandy demolition lot sized cleanly past every building footprint (0/36 curb slicing!)
// - Two-lane paved asphalt road behind the lot (aligned perpendicular to the opening 45-deg view) with sidewalks
// - Hand-painted prop atlas (1 batched draw call + 1 contact-shadow draw call): wooden fence, street lamps,
//   construction props (mixer, brick pallets, timber, cinder stacks, sand pile, wheelbarrow, dumpster, cabin,
//   striped barricades, cones), park benches, fire hydrants, taxis, vans, lush bushes & double tree line
// - Stylized 3D spectators safely behind the back fence + distant pastel neighborhood houses (U-101: clouds live only in CitySkyBand)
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
        Mesh cubeMesh, icoMesh, cylMesh;
        Texture2D blobTex;
        Material matBase, matSkyBand, matHorizonMeadow, matSandPad, matRoad, matSidewalk, matAtlas, matBlob;
        Material matBackdropVC, matHouseWin;
        Material matNetMesh, matNetPost, matNetCap, matNetBar, matKeepZone, matKeepDome, matKeepXray;
        Mesh keepDomeMesh;
        Texture2D netMeshTex;
        Shader windowGlassShader;
        // U-105: Exact pre-U-117a neighborhood & spectator RGB palettes baked into vertex colors (1 shared Material instead of 31!)
        static readonly Color32 ColSkin      = new Color32(0xF6, 0xC8, 0xA2, 255);
        static readonly Color32 ColDarkPants = new Color32(0x2E, 0x3A, 0x52, 255);
        static readonly Color32 ColHelmetYel = new Color32(0xFF, 0xC6, 0x24, 255);
        static readonly Color32 ColHelmetWht = new Color32(0xF4, 0xF7, 0xFB, 255);
        static readonly Color32 ColHouseTrim   = new Color32(0xF6, 0xF2, 0xE8, 255);
        static readonly Color32 ColHousePlinth = new Color32(0xD2, 0xCB, 0xBE, 255);
        static readonly Color32 ColHouseDoor   = new Color32(0x88, 0x56, 0x34, 255);
        static readonly Color32[] ColJackets =
        {
            new Color32(0xF2, 0x6A, 0x2E, 255), new Color32(0x2F, 0x8C, 0xE8, 255),
            new Color32(0xE8, 0x45, 0x45, 255), new Color32(0x46, 0xB8, 0x6A, 255),
            new Color32(0xFF, 0xB8, 0x2E, 255),
        };
        static readonly Color32[] ColWallNear =
        {
            new Color32(0xE8, 0xDF, 0xCE, 255), new Color32(0xEA, 0xD2, 0xCB, 255),
            new Color32(0xD2, 0xE0, 0xEB, 255), new Color32(0xD9, 0xE4, 0xD2, 255),
            new Color32(0xE8, 0xD8, 0xBC, 255),
        };
        static readonly Color32[] ColRoofNear =
        {
            new Color32(0xD2, 0x62, 0x48, 255), new Color32(0x52, 0x80, 0xA8, 255),
            new Color32(0x52, 0x94, 0x6C, 255), new Color32(0xC0, 0x7A, 0x48, 255),
        };
        static readonly Color32[] ColAwning =
        {
            new Color32(0xD6, 0x5A, 0x48, 255), new Color32(0x4C, 0x92, 0xB2, 255),
            new Color32(0xE2, 0xA4, 0x3C, 255),
        };
        static readonly Color32[] ColWallFar =
        {
            new Color32(0xE4, 0xDB, 0xC9, 255), new Color32(0xE6, 0xCC, 0xC6, 255),
            new Color32(0xCE, 0xDE, 0xEA, 255), new Color32(0xD6, 0xE2, 0xD0, 255),
        };
        static readonly Color32[] ColRoofFar =
        {
            new Color32(0xC8, 0x62, 0x4A, 255), new Color32(0x58, 0x82, 0xA6, 255),
            new Color32(0x58, 0x92, 0x6E, 255),
        };
        readonly Dictionary<string, Material> skinMatCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Material> consolidatedMatCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Material> glassMatCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> skinTexCache = new Dictionary<string, Texture2D>();
        struct FragFacadeSpec
        {
            public string key;
            public int style; // 1=GridTower, 2=RibbonTower, 3=TankShell, 4=SlitCrown, 5=GothicLancet, 6=PrecastSlab
            public float winScale, ledgeScale, accent;
            public Color winCol, ledgeCol, accentCol;
        }
        readonly Dictionary<BlockData, Material> blockMatByData = new Dictionary<BlockData, Material>();
        readonly Dictionary<BlockData, Color> blockShellColorByData = new Dictionary<BlockData, Color>();
        readonly Dictionary<BlockData, FragFacadeSpec> blockFragSpec = new Dictionary<BlockData, FragFacadeSpec>();
        readonly Dictionary<MeshRenderer, Color> instancedDecorColor = new Dictionary<MeshRenderer, Color>();
        readonly Dictionary<Material, Material> fragMatCache = new Dictionary<Material, Material>();
        readonly Dictionary<string, Material> archFragMatCache = new Dictionary<string, Material>();
        readonly Dictionary<string, Material> shellFragMatCache = new Dictionary<string, Material>();
        // U-317: General shell-sliced fragment visuals, shared hidden-core Voronoi partitioning & smooth >= 0.4 s over-maxFrag dissolve
        readonly Dictionary<string, Material> vertColorFragMatCache = new Dictionary<string, Material>();
        readonly List<Mesh> ownedFragMeshes = new List<Mesh>();
        readonly Dictionary<BlockData, BlockShellSnap> blockShellSnaps = new Dictionary<BlockData, BlockShellSnap>();
        readonly Dictionary<BlockData, List<FailedBlockRecord>> failedBlockQueue = new Dictionary<BlockData, List<FailedBlockRecord>>();
        readonly Dictionary<BlockData, SlicedCellResult[]> slicedCellCache = new Dictionary<BlockData, SlicedCellResult[]>();
        readonly Dictionary<BlockData, SlicedCellResult> wholeCellCache = new Dictionary<BlockData, SlicedCellResult>();
        const int MaxSliceBuildsPerFrame = 6;
        const int MaxDissolveGhosts = 72;
        // U-329: Persistent batched static rubble pool (visual-only, 0 Rigidbody/Collider, merged by material, cap 250, oldest dissolves)
        const int MaxStaticRubblePieces = 250;
        const int MaxFallingRubblePieces = 96;
        const int RubbleGridN = 64;
        const float RubbleGridHalf = 32f;
        const float MaxRubblePileHeight = 1.35f;
        readonly HashSet<Member> skinnedFragSet = new HashSet<Member>();
        readonly HashSet<BlockData> liveFragDataScratch = new HashSet<BlockData>();
        readonly List<TrackedFragVis> trackedFrags = new List<TrackedFragVis>();
        readonly List<DissolveGhost> dissolveGhosts = new List<DissolveGhost>();
        readonly List<StaticRubblePiece> staticRubblePieces = new List<StaticRubblePiece>(256);
        readonly Dictionary<Material, StaticRubbleBatch> staticRubbleBatches = new Dictionary<Material, StaticRubbleBatch>();
        readonly List<FallingRubblePiece> fallingRubblePieces = new List<FallingRubblePiece>(32);
        readonly float[] rubbleHeightGrid = new float[RubbleGridN * RubbleGridN];
        float rubbleGridGroundY;
        bool rubbleGridInit;
        float lastRubbleRebuildTime;
        GameObject staticRubbleRoot;
        readonly List<Vector3> rubbleBuildPos = new List<Vector3>(2048);
        readonly List<Vector3> rubbleBuildNrm = new List<Vector3>(2048);
        readonly List<Vector2> rubbleBuildUv  = new List<Vector2>(2048);
        readonly List<Color32> rubbleBuildCol = new List<Color32>(2048);
        readonly List<int>     rubbleBuildTri = new List<int>(4096);
        readonly Dictionary<Mesh, CachedRubbleMesh> rubbleMeshCache = new Dictionary<Mesh, CachedRubbleMesh>();
        readonly List<GameObject> partitionedKdObjects = new List<GameObject>();
        Sim hookedFailSim;
        static readonly int PropDissolve = Shader.PropertyToID("_Dissolve");
        static readonly int PropFragHalf = Shader.PropertyToID("_FragHalf");
        static readonly int PropUseWorldUV = Shader.PropertyToID("_UseWorldUV");
        static readonly int PropUseVertColor = Shader.PropertyToID("_UseVertColor");
        static readonly int PropForceFlatSlab = Shader.PropertyToID("_ForceFlatSlab");

        // U-289: Allow Fx.cs debris particles to query the resolved visible exterior shell color of any block
        public bool TryGetBlockShellColor(BlockData d, out Color col)
        {
            if (d != null && blockShellColorByData.TryGetValue(d, out col)) return true;
            col = Color.white;
            return false;
        }
        readonly List<MeshRenderer> tmpSkinRends = new List<MeshRenderer>(16);
        readonly Dictionary<Member, float> layer7CrackApplied = new Dictionary<Member, float>();
        readonly Dictionary<Member, float> memberStructTier = new Dictionary<Member, float>();
        MaterialPropertyBlock crackMpb;
        readonly List<GameObject> dynamicPieces = new List<GameObject>();
        readonly List<Mesh> ownedMeshes = new List<Mesh>();
        readonly List<Mesh> ownedNetMeshes = new List<Mesh>();
        // U-192: Per-level procedural roof meshes, gravel texture & shared-decor visibility sync (0 colliders, freed on level change / OnDestroy)
        readonly List<Mesh> ownedLevelMeshes = new List<Mesh>();
        readonly List<Material> ownedLevelMats = new List<Material>();
        readonly Dictionary<long, Material> sharedDecorMatCache = new Dictionary<long, Material>();
        struct SyncedDecorVis { public MeshRenderer host; public GameObject detail; }
        readonly List<SyncedDecorVis> syncedDecorVis = new List<SyncedDecorVis>();
        // U-356: Watch large shared kd roof/dome/sail decors across ALL levels so when Sim.CheckSharedDecor disables them,
        // they fracture into compact visual FallingRubblePieces (0 colliders, 0 Sim changes) that preserve texture/color on landing
        // and never pierce standing columns or blue buildings.
        class WatchedSharedDecor
        {
            public Member host;
            public MeshRenderer r;
            public MeshFilter mf;
            public Vector3 lastPos;
            public Quaternion lastRot;
            public Vector3 lastScale;
            public Vector3 lastVel;
            public Vector3 bldCenter;
            public bool detached;
        }
        readonly List<WatchedSharedDecor> watchedSharedDecors = new List<WatchedSharedDecor>();
        int sharedDecorFallsSpawned;
        Texture2D roofGravelTex;
        Material matL33RoofDeck, matL33RoofTrim, matL33RoofCap, matL33RoofDark, matL33RoofUnit, matL33RoofGlass, matL33PodiumLight, matL33PodiumDark;
        // U-183(1): purely visual protected-building ground halo & roof anchors (active only during Plan phase, 0 colliders, 1 draw call)
        class KeepZoneGroup
        {
            public readonly List<Member> members = new List<Member>();
            public Vector3 homeRoof;
            public float cx, cz, hx, hz, minY, topY;
        }
        // U-187: translucent glowing cyan protective dome per blue building (0 colliders, 1 shared mesh + 1 shared material)
        class KeepDomeSlot
        {
            public GameObject go;
            public MeshRenderer mr;
            public MaterialPropertyBlock mpb;
            public float cx, cz, rx, ry, rz;
            public float open, activeK, flashBoost, lastHitTime;
            public readonly Vector4[] imp = new Vector4[]
            {
                new Vector4(0f, 1f, 0f, -1f),
                new Vector4(0f, 1f, 0f, -1f),
                new Vector4(0f, 1f, 0f, -1f),
                new Vector4(0f, 1f, 0f, -1f)
            };
            public int impNext;
        }
        static readonly int PropDomeOpen = Shader.PropertyToID("_Open");
        static readonly int PropDomeActiveK = Shader.PropertyToID("_ActiveK");
        static readonly int PropDomeFlash = Shader.PropertyToID("_FlashBoost");
        static readonly int PropDomeRM = Shader.PropertyToID("_ReduceMotion");
        static readonly int PropDomeImp0 = Shader.PropertyToID("_Imp0");
        static readonly int PropDomeImp1 = Shader.PropertyToID("_Imp1");
        static readonly int PropDomeImp2 = Shader.PropertyToID("_Imp2");
        static readonly int PropDomeImp3 = Shader.PropertyToID("_Imp3");
        readonly List<KeepDomeSlot> keepDomes = new List<KeepDomeSlot>();
        readonly List<KeepZoneGroup> keepZones = new List<KeepZoneGroup>();
        GameObject keepZoneGo, keepXrayGo;
        Mesh keepZoneMesh, keepXrayMesh;
        readonly HashSet<Transform> keepMemberTransforms = new HashSet<Transform>();
        readonly RaycastHit[] keepRayHits = new RaycastHit[16];
        Sim keepZoneBuiltForSim;
        Game activeGame;

        Sim activeSim;
        Transform lastSimTail;
        int lastSimChildCount = -1;
        float curPadX, curPadZ, curPadR, curLotR, curFootR, curYaw;
        int curSeed;
        bool pendingSimSync;

        public static CityBackdrop I { get; private set; }

        void Awake()
        {
            I = this;
        }

        // U-108: Temporarily disable procedural crack overlay (brick/concrete/layer7) until U-108b redesign; toggle true to re-enable.
        public static bool EnableCracks = false;

        // Optional Before/After review preview toggles (default false in production; used for U-77g / U-99a side-by-side capture)
        public static bool PreviewLegacyU77g;
        public static bool PreviewLegacyU99a;

        // Public diagnostic counts (U-56 props, U-95 upgraded glass windows, U-23/L19 Safety Net 3D fences, U-99a structural tiers)
        public int PropCount { get; private set; }
        public int BackdropHouseCount { get; private set; }
        public int LastWindowPaneCount { get; private set; }
        public int LastWindowBlockCount { get; private set; }
        public int LastSafetyNetCount { get; private set; }
        public int ActiveKeepDomeCount { get; private set; }
        public int DomeRippleCount { get; private set; }
        public int LastKeepZoneCount { get; private set; }
        public bool KeepZoneVisible { get { return keepZoneGo != null && keepZoneGo.activeSelf; } }
        public int LastTier1Count { get; private set; }
        public int LastTier2Count { get; private set; }
        public int LastTier3Count { get; private set; }

        public void Init(Material toyMat)
        {
            I = this;
            matBase = toyMat;
            cubeMesh = GrabMesh(PrimitiveType.Cube);
            cylMesh = GrabMesh(PrimitiveType.Cylinder);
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
            if (skySh == null) skySh = Resources.Load<Shader>("Shaders/CitySkyBand");
            matSkyBand = new Material(skySh != null ? skySh : Shader.Find("Sprites/Default"));
            if (skyTex != null) matSkyBand.mainTexture = skyTex;
            if (skySh != null)
            {
                matSkyBand.SetFloat("_RepeatX", 6f);
                // U-308 (LEAD-5): Crisp clear sky & skyline with minimal <= 8% bottom mist
                matSkyBand.SetFloat("_HazeAmt", 0.08f);
                matSkyBand.SetColor("_GroundMist", new Color32(0xC2, 0xE6, 0xFD, 255));
            }
            var horSh = Shader.Find("CityBlast/HorizonMeadow");
            if (horSh == null) horSh = Resources.Load<Shader>("Shaders/HorizonMeadow");
            matHorizonMeadow = new Material(horSh != null ? horSh : Shader.Find("Sprites/Default"));

            // 2) Soft organic sandy demolition pad (tire tracks + damp rim + real-time shadow receive)
            var sandTex = Resources.Load<Texture2D>("UI/la-sand");
            if (sandTex == null) sandTex = Resources.Load<Texture2D>("UI/tx-dirt");
            if (sandTex != null) { sandTex.wrapMode = TextureWrapMode.Repeat; sandTex.anisoLevel = 4; }
            var padSh = Shader.Find("CityBlast/SoftSandPad");
            if (padSh == null) padSh = Resources.Load<Shader>("Shaders/SoftSandPad");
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
            if (propSh == null) propSh = Resources.Load<Shader>("Shaders/BackdropPropSprite");
            matAtlas = new Material(propSh != null ? propSh : Shader.Find("Sprites/Default"));
            if (atlasTex != null) matAtlas.mainTexture = atlasTex;

            matBlob = new Material(Shader.Find("Sprites/Default"));
            blobTex = BuildRadialShadowTex();
            matBlob.mainTexture = blobTex;
            matBlob.color = new Color(0.28f, 0.18f, 0.09f, 0.34f);

            // 5) U-105: Single vertex-colored HybridCasualToy material for all 48 neighborhood houses & 8 spectators (1 SetPass vs 31!)
            matBackdropVC = MakeMat(Color.white, null, Vector2.one);
            if (matBackdropVC.HasProperty("_UseVertColor")) matBackdropVC.SetFloat("_UseVertColor", 1f);
            var winSh = Shader.Find("CityBlast/WindowGlass");
            if (winSh == null) winSh = Resources.Load<Shader>("Shaders/WindowGlass");
            windowGlassShader = winSh;
            if (winSh != null)
            {
                matHouseWin = new Material(winSh) { color = new Color32(0x4A, 0x7A, 0x9C, 255), enableInstancing = true };
                matHouseWin.SetFloat("_UseUV", 1f);
                matHouseWin.SetFloat("_SheenStrength", 0.56f);
                matHouseWin.SetFloat("_FresnelStrength", 0.42f);
                matHouseWin.SetFloat("_SpecStrength", 0.52f);
            }
            else
            {
                matHouseWin = MakeMat(new Color32(0x5A, 0x86, 0xA8, 255), null, Vector2.one);
            }

            // 6) Safety Net booster 3D fence materials (web netMat #FF8A3D + postMat #2B2140, purely visual, zero colliders)
            // U-282: Keep Safety Net fence vivid in foreground (_BackdropMode = 0) so backdrop desaturation/mist never washes it out
            matNetPost = MakeMat(new Color32(0x2B, 0x21, 0x40, 255), null, Vector2.one);
            matNetCap = MakeMat(new Color32(0xFF, 0xB8, 0x24, 255), null, Vector2.one);
            matNetBar = MakeMat(new Color32(0xFF, 0x7A, 0x28, 255), null, Vector2.one);
            if (matNetPost.HasProperty("_BackdropMode")) matNetPost.SetFloat("_BackdropMode", 0f);
            if (matNetCap.HasProperty("_BackdropMode")) matNetCap.SetFloat("_BackdropMode", 0f);
            if (matNetBar.HasProperty("_BackdropMode")) matNetBar.SetFloat("_BackdropMode", 0f);
            netMeshTex = BuildSafetyNetTex();
            matNetMesh = new Material(Shader.Find("Sprites/Default")) { mainTexture = netMeshTex, color = Color.white, renderQueue = 3020 };
            matKeepZone = new Material(Shader.Find("Sprites/Default")) { mainTexture = Texture2D.whiteTexture, color = Color.white, renderQueue = 2990 };
            var domeSh = Shader.Find("CityBlast/KeepShieldDome");
            if (domeSh == null) domeSh = Resources.Load<Shader>("Shaders/KeepShieldDome");
            if (domeSh != null) matKeepDome = new Material(domeSh);
            else matKeepDome = new Material(Shader.Find("Sprites/Default")) { mainTexture = Texture2D.whiteTexture, color = new Color(0.28f, 0.90f, 1f, 0.34f), renderQueue = 3005 };
            keepDomeMesh = BuildKeepDomeMesh();
            var xraySh = Shader.Find("CityBlast/KeepXrayOutline");
            if (xraySh == null) xraySh = Resources.Load<Shader>("Shaders/KeepXrayOutline");
            if (xraySh != null) matKeepXray = new Material(xraySh);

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
            activeGame = null;
            lastSimTail = null;
            lastSimChildCount = -1;
            LastSafetyNetCount = 0;
            LastKeepZoneCount = 0;
            LastTier1Count = 0;
            LastTier2Count = 0;
            LastTier3Count = 0;
            ClearSafetyNetMeshes();
            ClearKeepZoneVisuals();
            ClearLevelRoofVisuals();
            ClearFragmentVisuals();
            blockMatByData.Clear();
            blockShellColorByData.Clear();
            blockFragSpec.Clear();
            instancedDecorColor.Clear();
            memberStructTier.Clear();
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
                    // U-99a: standardized 3-tier structural durability cues (heavy piers, layer7 2-wave shell, hit7 crush-only armor)
                    ApplyStructuralTierCues(sim);
                    // U-183(1): build protected-building ground halo & roof anchor cache (zero colliders, 1 draw call)
                    BuildKeepZoneVisuals(sim);
                }
            }

            // U-317 / U-329: True shell-sliced fragments, persistent batched ground rubble (cap 250) & smooth dissolve
            if (activeSim != null)
            {
                SyncShellSlicedFragments(activeSim);
            }
            else
            {
                if (fallingRubblePieces.Count > 0) UpdateFallingRubblePieces(null);
                FlushDirtyStaticRubbleBatches(false);
                if (dissolveGhosts.Count > 0) UpdateDissolveGhosts();
            }

            // U-43 / layer7 & concrete damage: show crisp cracks & chipped edges on surviving damaged piers/blocks (zero GC, only updates when hp changes)
            if (activeSim != null)
            {
                SyncWatchedSharedDecors(activeSim);
                SyncStructuralDamage(activeSim);
                SyncSafetyNetVisuals(activeSim);
                SyncKeepZoneVisuals();
                SyncKeepDomeVisuals(activeSim);
                SyncLevelDecorVisibility();
            }
            else
            {
                if (keepZoneGo != null && keepZoneGo.activeSelf) keepZoneGo.SetActive(false);
                if (keepXrayGo != null && keepXrayGo.activeSelf) keepXrayGo.SetActive(false);
                HideKeepDomesImmediate();
            }
        }

        public void RebuildSafetyNetVisuals(Sim sim)
        {
            // U-187: old 2.4 m orange fence visuals are retired in favor of the protective dome around each blue building.
            if (sim == null) return;
            var tr = sim.transform;
            int cc = tr.childCount;
            for (int i = 0; i < cc; i++)
            {
                var ch = tr.GetChild(i);
                if (ch == null || ch.name != "net") continue;
                var oldVis = ch.Find("net_vis");
                if (oldVis != null) DestroyImmediate(oldVis.gameObject);
            }
            lastSimChildCount = cc;
            lastSimTail = cc > 0 ? tr.GetChild(cc - 1) : null;
            LastSafetyNetCount = ActiveKeepDomeCount;
        }

        void SyncSafetyNetVisuals(Sim sim)
        {
            if (sim == null) return;
            var tr = sim.transform;
            int cc = tr.childCount;
            Transform tail = cc > 0 ? tr.GetChild(cc - 1) : null;
            if (cc == lastSimChildCount && tail == lastSimTail) return;
            lastSimChildCount = cc;
            lastSimTail = tail;
            for (int i = 0; i < cc; i++)
            {
                var ch = tr.GetChild(i);
                if (ch == null || ch.name != "net") continue;
                var oldVis = ch.Find("net_vis");
                if (oldVis != null) Destroy(oldVis.gameObject);
            }
            LastSafetyNetCount = ActiveKeepDomeCount;
        }

        void BuildSafetyNetVisual(Transform netTr, Vector3 size)
        {
            bool alongX = size.x >= size.z;
            float len = Mathf.Max(0.8f, alongX ? size.x : size.z);
            float h = Mathf.Max(0.8f, size.y);
            float thick = Mathf.Clamp(alongX ? size.z : size.x, 0.12f, 0.5f);

            var vis = new GameObject("net_vis");
            vis.transform.SetParent(netTr, false);

            // 1) Translucent safety-orange diamond netting sheet (double-sided Sprites/Default, exact 1:1 diamond UV scale)
            float sheetH = Mathf.Max(0.4f, h - 0.16f);
            var sheetMesh = BuildNetQuadMesh(len, sheetH, alongX);
            ownedNetMeshes.Add(sheetMesh);
            var sheetGo = new GameObject("sheet");
            sheetGo.transform.SetParent(vis.transform, false);
            sheetGo.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sheetGo.AddComponent<MeshFilter>().sharedMesh = sheetMesh;
            var sheetMr = sheetGo.AddComponent<MeshRenderer>();
            sheetMr.sharedMaterial = matNetMesh;
            sheetMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            sheetMr.receiveShadows = false;

            // 2) Dark indigo steel fence posts + hi-vis amber safety caps every ~2.4 m (matches web postMat 0x2B2140)
            int segs = Mathf.Max(2, Mathf.CeilToInt(len / 2.4f));
            for (int k = 0; k <= segs; k++)
            {
                float t = -len * 0.5f + len * k / segs;
                Vector3 pPos = alongX ? new Vector3(t, 0.07f, 0f) : new Vector3(0f, 0.07f, t);
                AddNetBox(vis.transform, "post" + k, pPos, new Vector3(0.18f, h + 0.14f, 0.18f), matNetPost);
                Vector3 cPos = alongX ? new Vector3(t, h * 0.5f + 0.18f, 0f) : new Vector3(0f, h * 0.5f + 0.18f, t);
                AddNetBox(vis.transform, "cap" + k, cPos, new Vector3(0.24f, 0.12f, 0.24f), matNetCap);
            }

            // 3) Top steel rail, ground curb bar & bright safety-orange top warning bar for instant 393 px readability
            float railLen = len + 0.12f;
            Vector3 curbScale = alongX ? new Vector3(railLen, 0.14f, Mathf.Max(0.16f, thick * 0.62f)) : new Vector3(Mathf.Max(0.16f, thick * 0.62f), 0.14f, railLen);
            AddNetBox(vis.transform, "curb", new Vector3(0f, -h * 0.5f + 0.07f, 0f), curbScale, matNetPost);

            Vector3 topScale = alongX ? new Vector3(railLen, 0.11f, 0.13f) : new Vector3(0.13f, 0.11f, railLen);
            AddNetBox(vis.transform, "topRail", new Vector3(0f, h * 0.5f - 0.03f, 0f), topScale, matNetPost);

            Vector3 barScale = alongX ? new Vector3(len + 0.04f, 0.11f, 0.15f) : new Vector3(0.15f, 0.11f, len + 0.04f);
            AddNetBox(vis.transform, "warnBar", new Vector3(0f, h * 0.5f - 0.16f, 0f), barScale, matNetBar);

            // U-77g: Visual-only corner flank wings, upper catch-net visor & hi-vis safety beacon poles at both fence ends
            // so Safety Net reads clearly from opening camera angle q0 even when the middle of the 2.4 m fence sits behind
            // the blue keep building (0 collider changes).
            if (!PreviewLegacyU77g)
            {
                // Upper angled catch-net visor along main fence (classic demolition debris catch-lip, purely visual)
                float visorH = 0.88f;
                var visorMesh = BuildNetQuadMesh(len, visorH, alongX);
                ownedNetMeshes.Add(visorMesh);
                var visorPivot = new GameObject("topVisor");
                visorPivot.transform.SetParent(vis.transform, false);
                visorPivot.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
                visorPivot.transform.localRotation = alongX ? Quaternion.Euler(34f, 0f, 0f) : Quaternion.Euler(0f, 0f, -34f);
                var visorGo = new GameObject("visorSheet");
                visorGo.transform.SetParent(visorPivot.transform, false);
                visorGo.transform.localPosition = new Vector3(0f, visorH * 0.5f, 0f);
                visorGo.AddComponent<MeshFilter>().sharedMesh = visorMesh;
                var visorMr = visorGo.AddComponent<MeshRenderer>();
                visorMr.sharedMaterial = matNetMesh;
                visorMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                visorMr.receiveShadows = false;
                Vector3 visorLipScale = alongX ? new Vector3(len + 0.16f, 0.13f, 0.15f) : new Vector3(0.15f, 0.13f, len + 0.16f);
                AddNetBox(visorPivot.transform, "visorLip", new Vector3(0f, visorH, 0f), visorLipScale, matNetBar);

                float wingLen = 2.45f;
                float poleH = h + 4.80f;
                float poleMidY = -h * 0.5f + poleH * 0.5f;
                float poleTopY = -h * 0.5f + poleH;
                var wingSheetMesh = BuildNetQuadMesh(wingLen, sheetH, alongX);
                ownedNetMeshes.Add(wingSheetMesh);
                for (int sideSign = -1; sideSign <= 1; sideSign += 2)
                {
                    var wingPivot = new GameObject(sideSign < 0 ? "wingL" : "wingR");
                    wingPivot.transform.SetParent(vis.transform, false);
                    wingPivot.transform.localPosition = alongX
                        ? new Vector3(sideSign * len * 0.5f, 0f, 0f)
                        : new Vector3(0f, 0f, sideSign * len * 0.5f);
                    // Cant 30 deg outward around the keep flanks so both ends clear the keep silhouette at q0 & rotated angles
                    wingPivot.transform.localRotation = Quaternion.Euler(0f, sideSign * 30f, 0f);

                    Vector3 wingMid = alongX
                        ? new Vector3(sideSign * wingLen * 0.5f, 0f, 0f)
                        : new Vector3(0f, 0f, sideSign * wingLen * 0.5f);
                    Vector3 wingTip = alongX
                        ? new Vector3(sideSign * wingLen, 0f, 0f)
                        : new Vector3(0f, 0f, sideSign * wingLen);

                    var wSheet = new GameObject("wingSheet");
                    wSheet.transform.SetParent(wingPivot.transform, false);
                    wSheet.transform.localPosition = wingMid + new Vector3(0f, 0.02f, 0f);
                    wSheet.AddComponent<MeshFilter>().sharedMesh = wingSheetMesh;
                    var wMr = wSheet.AddComponent<MeshRenderer>();
                    wMr.sharedMaterial = matNetMesh;
                    wMr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    wMr.receiveShadows = false;

                    Vector3 wTopScale = alongX ? new Vector3(wingLen + 0.10f, 0.13f, 0.15f) : new Vector3(0.15f, 0.13f, wingLen + 0.10f);
                    AddNetBox(wingPivot.transform, "wingTopRail", wingMid + new Vector3(0f, h * 0.5f - 0.02f, 0f), wTopScale, matNetPost);
                    Vector3 wBarScale = alongX ? new Vector3(wingLen + 0.06f, 0.14f, 0.17f) : new Vector3(0.17f, 0.14f, wingLen + 0.06f);
                    AddNetBox(wingPivot.transform, "wingWarnBar", wingMid + new Vector3(0f, h * 0.5f - 0.18f, 0f), wBarScale, matNetBar);
                    Vector3 wCurbScale = alongX ? new Vector3(wingLen + 0.10f, 0.16f, 0.20f) : new Vector3(0.20f, 0.16f, wingLen + 0.10f);
                    AddNetBox(wingPivot.transform, "wingCurb", wingMid + new Vector3(0f, -h * 0.5f + 0.08f, 0f), wCurbScale, matNetPost);

                    // Tall hi-vis corner beacon pole + dual safety sleeves + amber beacon finial + bold orange/amber pennant flag
                    AddNetBox(wingPivot.transform, "beaconPole", wingTip + new Vector3(0f, poleMidY, 0f), new Vector3(0.20f, poleH, 0.20f), matNetPost);
                    AddNetBox(wingPivot.transform, "beaconSleeveLo", wingTip + new Vector3(0f, h * 0.5f + 1.10f, 0f), new Vector3(0.28f, 0.72f, 0.28f), matNetBar);
                    AddNetBox(wingPivot.transform, "beaconSleeveHi", wingTip + new Vector3(0f, h * 0.5f + 2.55f, 0f), new Vector3(0.28f, 0.68f, 0.28f), matNetCap);
                    AddNetBox(wingPivot.transform, "beaconCap", wingTip + new Vector3(0f, poleTopY + 0.18f, 0f), new Vector3(0.46f, 0.34f, 0.46f), matNetCap);

                    float flagW = 1.75f;
                    Vector3 flagOff = alongX
                        ? new Vector3(-sideSign * (flagW * 0.5f + 0.06f), poleTopY - 0.54f, 0f)
                        : new Vector3(0f, poleTopY - 0.54f, -sideSign * (flagW * 0.5f + 0.06f));
                    Vector3 flagScale = alongX ? new Vector3(flagW, 0.86f, 0.12f) : new Vector3(0.12f, 0.86f, flagW);
                    AddNetBox(wingPivot.transform, "flagBody", wingTip + flagOff, flagScale, matNetBar);
                    Vector3 stripeScale = alongX ? new Vector3(flagW * 0.96f, 0.26f, 0.15f) : new Vector3(0.15f, 0.26f, flagW * 0.96f);
                    AddNetBox(wingPivot.transform, "flagStripe", wingTip + flagOff, stripeScale, matNetCap);
                }
            }
        }

        void AddNetBox(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
        }

        static Mesh BuildNetQuadMesh(float len, float h, bool alongX)
        {
            float hl = len * 0.5f;
            float hh = h * 0.5f;
            float uRep = Mathf.Max(2f, Mathf.Round(len / 1.15f));
            float vRep = Mathf.Max(2f, Mathf.Round(h / 1.15f));
            var verts = alongX
                ? new[] { new Vector3(-hl, -hh, 0f), new Vector3(hl, -hh, 0f), new Vector3(hl, hh, 0f), new Vector3(-hl, hh, 0f) }
                : new[] { new Vector3(0f, -hh, -hl), new Vector3(0f, -hh, hl), new Vector3(0f, hh, hl), new Vector3(0f, hh, -hl) };
            var uvs = new[] { new Vector2(0f, 0f), new Vector2(uRep, 0f), new Vector2(uRep, vRep), new Vector2(0f, vRep) };
            var m = new Mesh { name = "SafetyNetQuad" };
            m.vertices = verts;
            m.uv = uvs;
            m.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static float Smooth01(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }

        static Texture2D BuildSafetyNetTex()
        {
            const int S = 128;
            var t = new Texture2D(S, S, TextureFormat.RGBA32, true)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 8
            };
            var px = new Color[S * S];
            Color fillCol = new Color(1.00f, 0.54f, 0.24f, 0.14f);   // see-through #FF8A3D safety orange tint so diamonds read cleanly at 393 px
            Color rimCol = new Color(0.58f, 0.22f, 0.04f, 0.90f);    // crisp dark-amber strand edge against bright sand
            Color strandCol = new Color(1.00f, 0.48f, 0.14f, 0.96f); // bold orange diamond netting strands
            Color knotCol = new Color(1.00f, 0.84f, 0.38f, 0.98f);   // sunlit amber knots at crossings
            for (int y = 0; y < S; y++)
            {
                float v = (y + 0.5f) / S;
                for (int x = 0; x < S; x++)
                {
                    float u = (x + 0.5f) / S;
                    float a = Mathf.Abs(Mathf.Repeat(u + v, 1f) - 0.5f);
                    float b = Mathf.Abs(Mathf.Repeat(u - v + 1f, 1f) - 0.5f);
                    float d = Mathf.Min(a, b);
                    float outer = 1f - Smooth01(0.088f, 0.125f, d);
                    float inner = 1f - Smooth01(0.052f, 0.084f, d);
                    float knot = (1f - Smooth01(0.055f, 0.110f, a)) * (1f - Smooth01(0.055f, 0.110f, b));
                    Color c = Color.Lerp(fillCol, rimCol, outer);
                    c = Color.Lerp(c, strandCol, inner);
                    c = Color.Lerp(c, knotCol, knot * 0.82f);
                    px[y * S + x] = c;
                }
            }
            t.SetPixels(px);
            t.Apply(true, false);
            return t;
        }

        void ClearSafetyNetMeshes()
        {
            for (int i = 0; i < ownedNetMeshes.Count; i++)
                if (ownedNetMeshes[i] != null) Destroy(ownedNetMeshes[i]);
            ownedNetMeshes.Clear();
        }

        // U-183(1): Protected-building ground perimeter halo + roof anchor helper (purely visual, 0 colliders, 1 draw call)
        void ClearKeepZoneVisuals()
        {
            keepZones.Clear();
            keepMemberTransforms.Clear();
            keepZoneBuiltForSim = null;
            LastKeepZoneCount = 0;
            if (keepZoneGo != null) { Destroy(keepZoneGo); keepZoneGo = null; }
            if (keepZoneMesh != null) { Destroy(keepZoneMesh); keepZoneMesh = null; }
            if (keepXrayGo != null) { Destroy(keepXrayGo); keepXrayGo = null; }
            if (keepXrayMesh != null) { Destroy(keepXrayMesh); keepXrayMesh = null; }
            ClearKeepDomeVisuals();
        }

        void ClearKeepDomeVisuals()
        {
            for (int i = 0; i < keepDomes.Count; i++)
                if (keepDomes[i].go != null) Destroy(keepDomes[i].go);
            keepDomes.Clear();
            ActiveKeepDomeCount = 0;
            DomeRippleCount = 0;
            LastSafetyNetCount = 0;
        }

        void HideKeepDomesImmediate()
        {
            for (int i = 0; i < keepDomes.Count; i++)
            {
                var d = keepDomes[i];
                d.open = 0f; d.activeK = 0f; d.flashBoost = 0f;
                if (d.go != null && d.go.activeSelf) d.go.SetActive(false);
            }
            ActiveKeepDomeCount = 0;
            LastSafetyNetCount = 0;
        }

        static int KeepRoot(int[] p, int i) { while (p[i] != i) { p[i] = p[p[i]]; i = p[i]; } return i; }

        void BuildKeepZoneVisuals(Sim sim)
        {
            ClearKeepZoneVisuals();
            if (sim == null || sim.blocks == null || sim.keepCount == 0 || matKeepZone == null) return;
            keepZoneBuiltForSim = sim;
            activeGame = sim.GetComponent<Game>();

            var ks = new List<Member>();
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m != null && m.keep)
                {
                    if (m.go != null) keepMemberTransforms.Add(m.go.transform);
                    if (!m.anchor) ks.Add(m);
                }
            }
            if (ks.Count == 0) return;

            var p = new int[ks.Count];
            for (int i = 0; i < p.Length; i++) p[i] = i;
            for (int i = 0; i < ks.Count; i++)
                for (int j = i + 1; j < ks.Count; j++)
                {
                    var a = ks[i]; var b = ks[j];
                    float ra = Mathf.Max(a.half.x, a.half.z), rb = Mathf.Max(b.half.x, b.half.z);
                    if (Mathf.Abs(a.spawn.x - b.spawn.x) > ra + rb + 0.5f || Mathf.Abs(a.spawn.z - b.spawn.z) > ra + rb + 0.5f) continue;
                    int fa = KeepRoot(p, i), fb = KeepRoot(p, j);
                    if (fa != fb) p[fb] = fa;
                }

            var by = new Dictionary<int, KeepZoneGroup>();
            for (int i = 0; i < ks.Count; i++)
            {
                int r = KeepRoot(p, i);
                if (!by.TryGetValue(r, out var g)) { g = new KeepZoneGroup(); by[r] = g; keepZones.Add(g); }
                g.members.Add(ks[i]);
            }

            var verts = new List<Vector3>(keepZones.Count * 168);
            var cols = new List<Color32>(keepZones.Count * 168);
            var uvs = new List<Vector2>(keepZones.Count * 168);
            var tris = new List<int>(keepZones.Count * 720);

            for (int gi = 0; gi < keepZones.Count; gi++)
            {
                var g = keepZones[gi];
                float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue, minY = float.MaxValue, topY = 0f;
                Vector3 cSum = Vector3.zero;
                for (int k = 0; k < g.members.Count; k++)
                {
                    var o = g.members[k];
                    cSum += o.spawn;
                    minX = Mathf.Min(minX, o.spawn.x - o.half.x);
                    maxX = Mathf.Max(maxX, o.spawn.x + o.half.x);
                    minZ = Mathf.Min(minZ, o.spawn.z - o.half.z);
                    maxZ = Mathf.Max(maxZ, o.spawn.z + o.half.z);
                    minY = Mathf.Min(minY, o.spawn.y - o.half.y);
                    topY = Mathf.Max(topY, o.spawn.y + o.half.y);
                }
                cSum /= g.members.Count;
                g.cx = 0.5f * (minX + maxX);
                g.cz = 0.5f * (minZ + maxZ);
                g.hx = Mathf.Max(0.5f, 0.5f * (maxX - minX));
                g.hz = Mathf.Max(0.5f, 0.5f * (maxZ - minZ));
                g.minY = Mathf.Max(0f, minY);
                g.topY = Mathf.Max(2.2f, topY);
                g.homeRoof = new Vector3(cSum.x, topY + 1.05f, cSum.z);

                AppendKeepZoneHalo(verts, cols, uvs, tris, g.cx, g.cz, g.hx, g.hz);
            }

            if (verts.Count == 0) return;
            keepZoneMesh = new Mesh { name = "KeepZoneHaloMesh" };
            keepZoneMesh.SetVertices(verts);
            keepZoneMesh.SetColors(cols);
            keepZoneMesh.SetUVs(0, uvs);
            keepZoneMesh.SetTriangles(tris, 0);
            keepZoneMesh.RecalculateBounds();

            keepZoneGo = new GameObject("KeepZoneHalo");
            keepZoneGo.transform.SetParent(transform, false);
            keepZoneGo.AddComponent<MeshFilter>().sharedMesh = keepZoneMesh;
            var mr = keepZoneGo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = matKeepZone;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            keepZoneGo.SetActive(false);
            LastKeepZoneCount = keepZones.Count;
            BuildKeepXrayVisuals(ks);
            BuildKeepDomeVisuals();
        }

        // U-267(b) / U-298(3): Purely visual occluded light-blue silhouette (27% ghost fill + 2pt outer outline, 0 internal wireframe seams, 0 colliders, 1 mesh)
        void BuildKeepXrayVisuals(List<Member> ks)
        {
            if (matKeepXray == null || ks == null || ks.Count == 0) return;
            var groups = new Dictionary<int, List<Member>>();
            for (int i = 0; i < ks.Count; i++)
            {
                var o = ks[i];
                if (o == null) continue;
                int kg = o.kg >= 0 ? o.kg : 0;
                if (!groups.TryGetValue(kg, out var list)) { list = new List<Member>(); groups[kg] = list; }
                list.Add(o);
            }

            var verts = new List<Vector3>(groups.Count * 16);
            var norms = new List<Vector3>(groups.Count * 16);
            var tris = new List<int>(groups.Count * 72);
            float invS3 = 0.57735027f;
            Vector3[] unitCorners =
            {
                new Vector3(-1f, -1f, -1f), new Vector3(1f, -1f, -1f), new Vector3(1f, 1f, -1f), new Vector3(-1f, 1f, -1f),
                new Vector3(-1f, -1f,  1f), new Vector3(1f, -1f,  1f), new Vector3(1f, 1f,  1f), new Vector3(-1f, 1f,  1f),
            };
            int[] boxTris =
            {
                0, 3, 2, 0, 2, 1, // -Z
                4, 5, 6, 4, 6, 7, // +Z
                4, 7, 3, 4, 3, 0, // -X
                1, 2, 6, 1, 6, 5, // +X
                3, 7, 6, 3, 6, 2, // +Y
                0, 1, 5, 0, 5, 4, // -Y
            };

            System.Action<Vector3, Quaternion, Vector3, Vector3> appendObb = (origin, basis, lo, hi) =>
            {
                Vector3 cLocal = (lo + hi) * 0.5f;
                Vector3 hLocal = Vector3.Max((hi - lo) * 0.5f, new Vector3(0.05f, 0.05f, 0.05f));
                Vector3 center = origin + basis * cLocal;
                int vBase = verts.Count;
                for (int c = 0; c < 8; c++)
                {
                    Vector3 s = unitCorners[c];
                    Vector3 localOff = new Vector3(s.x * hLocal.x, s.y * hLocal.y, s.z * hLocal.z);
                    verts.Add(center + basis * localOff);
                    norms.Add(basis * (s * invS3));
                }
                for (int t = 0; t < boxTris.Length; t++) tris.Add(vBase + boxTris[t]);
            };

            foreach (var kv in groups)
            {
                var list = kv.Value;
                if (list.Count == 0) continue;

                // Pick building's yaw orientation from its largest non-roof base/wall member
                Quaternion basis = Quaternion.identity;
                Vector3 origin = Vector3.zero;
                float bestFoot = -1f;
                for (int i = 0; i < list.Count; i++)
                {
                    var o = list[i];
                    Vector3 p = o.go != null ? o.P : o.spawn;
                    origin += p;
                    float foot = o.half.x * o.half.z;
                    string dk = o.def != null ? (o.def.key ?? "") : "";
                    if (!dk.StartsWith("kroof") && foot > bestFoot)
                    {
                        bestFoot = foot;
                        Quaternion rq = o.go != null ? o.go.transform.rotation : Quaternion.identity;
                        basis = Quaternion.Euler(0f, rq.eulerAngles.y, 0f);
                    }
                }
                origin /= list.Count;
                Quaternion invBasis = Quaternion.Inverse(basis);

                Vector3 bodyLo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                Vector3 bodyHi = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                bool hasBody = false;

                Vector3 roofLo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                Vector3 roofHi = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                bool hasRoof = false;

                for (int i = 0; i < list.Count; i++)
                {
                    var o = list[i];
                    string dk = o.def != null ? (o.def.key ?? "") : "";
                    bool isRoof = dk.StartsWith("kroof");
                    Quaternion rot = o.go != null ? o.go.transform.rotation : Quaternion.identity;
                    Vector3 pos = o.go != null ? o.P : o.spawn;
                    for (int c = 0; c < 8; c++)
                    {
                        Vector3 s = unitCorners[c];
                        Vector3 wp = pos + rot * new Vector3(s.x * o.half.x, s.y * o.half.y, s.z * o.half.z);
                        Vector3 lp = invBasis * (wp - origin);
                        if (isRoof)
                        {
                            roofLo = Vector3.Min(roofLo, lp);
                            roofHi = Vector3.Max(roofHi, lp);
                            hasRoof = true;
                        }
                        else
                        {
                            bodyLo = Vector3.Min(bodyLo, lp);
                            bodyHi = Vector3.Max(bodyHi, lp);
                            hasBody = true;
                        }
                    }
                }

                if (hasBody)
                {
                    appendObb(origin, basis, bodyLo, bodyHi);
                    if (hasRoof && roofHi.y > bodyHi.y + 0.15f)
                    {
                        // Overlap rooftop massing slightly into body top so there is ZERO internal gap line
                        roofLo.y = Mathf.Min(roofLo.y, bodyHi.y - 0.25f);
                        appendObb(origin, basis, roofLo, roofHi);
                    }
                }
                else if (hasRoof)
                {
                    appendObb(origin, basis, roofLo, roofHi);
                }
            }
            if (verts.Count == 0) return;

            keepXrayMesh = new Mesh { name = "KeepXrayOutlineMesh" };
            keepXrayMesh.SetVertices(verts);
            keepXrayMesh.SetNormals(norms);
            keepXrayMesh.SetTriangles(tris, 0);
            keepXrayMesh.RecalculateBounds();

            keepXrayGo = new GameObject("KeepXrayOutline");
            keepXrayGo.transform.SetParent(transform, false);
            keepXrayGo.AddComponent<MeshFilter>().sharedMesh = keepXrayMesh;
            var mr = keepXrayGo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = matKeepXray;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            keepXrayGo.SetActive(false);
        }

        static Mesh BuildKeepDomeMesh()
        {
            const int SEG_U = 32;
            const int SEG_V = 14;
            const float POW_XZ = 0.72f;
            const float POW_Y = 0.74f;
            int ringVerts = SEG_U + 1;
            var verts = new Vector3[ringVerts * (SEG_V + 1)];
            var norms = new Vector3[verts.Length];
            var uvs = new Vector2[verts.Length];
            var tris = new int[SEG_U * SEG_V * 6];

            for (int iv = 0; iv <= SEG_V; iv++)
            {
                float vf = (float)iv / SEG_V;
                float elev = vf * Mathf.PI * 0.5f;
                float rVert = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(elev)), POW_Y);
                float y = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(elev)), POW_Y);
                for (int iu = 0; iu <= SEG_U; iu++)
                {
                    float uf = (float)iu / SEG_U;
                    float ang = uf * Mathf.PI * 2f;
                    float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                    float sx = Mathf.Sign(ca) * Mathf.Pow(Mathf.Abs(ca), POW_XZ);
                    float sz = Mathf.Sign(sa) * Mathf.Pow(Mathf.Abs(sa), POW_XZ);
                    int idx = iv * ringVerts + iu;
                    Vector3 p = new Vector3(sx * rVert, y, sz * rVert);
                    verts[idx] = p;
                    // Smooth outward dome normal (pole points straight up)
                    Vector3 n = iv == SEG_V ? Vector3.up : new Vector3(ca * Mathf.Cos(elev), Mathf.Sin(elev) + 0.08f, sa * Mathf.Cos(elev)).normalized;
                    norms[idx] = n;
                    uvs[idx] = new Vector2(uf, vf);
                }
            }
            int ti = 0;
            for (int iv = 0; iv < SEG_V; iv++)
            {
                for (int iu = 0; iu < SEG_U; iu++)
                {
                    int a = iv * ringVerts + iu;
                    int b = a + 1;
                    int c = a + ringVerts;
                    int d = c + 1;
                    tris[ti++] = a; tris[ti++] = c; tris[ti++] = b;
                    tris[ti++] = b; tris[ti++] = c; tris[ti++] = d;
                }
            }
            var mesh = new Mesh { name = "KeepShieldDomeMesh" };
            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        void BuildKeepDomeVisuals()
        {
            ClearKeepDomeVisuals();
            if (keepDomeMesh == null || matKeepDome == null || keepZones.Count == 0) return;
            for (int i = 0; i < keepZones.Count; i++)
            {
                var g = keepZones[i];
                // Compact superellipsoid dome hugging each blue building (encloses roof corners with ~0.5 m margin, never covers nearby TNT/target legs)
                float rx = g.hx * 1.36f + 0.85f;
                float rz = g.hz * 1.36f + 0.85f;
                float ry = Mathf.Max(g.topY * 1.24f + 1.35f, Mathf.Max(rx, rz) * 0.78f);

                var go = new GameObject("KeepShieldDome_" + i);
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(g.cx, 0.02f, g.cz);
                go.transform.localScale = new Vector3(rx, ry, rz);
                go.AddComponent<MeshFilter>().sharedMesh = keepDomeMesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = matKeepDome;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                go.SetActive(false);

                keepDomes.Add(new KeepDomeSlot
                {
                    go = go, mr = mr, mpb = new MaterialPropertyBlock(),
                    cx = g.cx, cz = g.cz, rx = rx, ry = ry, rz = rz,
                    lastHitTime = -9f
                });
            }
        }

        void TriggerDomeImpact(KeepDomeSlot d, Vector3 worldPos, float now)
        {
            if (now - d.lastHitTime < 0.085f) return;
            d.lastHitTime = now;
            Vector3 dir = new Vector3(
                (worldPos.x - d.cx) / Mathf.Max(0.5f, d.rx),
                Mathf.Max(0.05f, worldPos.y / Mathf.Max(0.5f, d.ry)),
                (worldPos.z - d.cz) / Mathf.Max(0.5f, d.rz)
            ).normalized;
            d.imp[d.impNext] = new Vector4(dir.x, dir.y, dir.z, 0f);
            d.impNext = (d.impNext + 1) & 3;
            d.flashBoost = Mathf.Min(1f, d.flashBoost + 0.55f);
            DomeRippleCount++;
        }

        void SyncKeepDomeVisuals(Sim sim)
        {
            if (keepDomes.Count == 0 || sim == null)
            {
                ActiveKeepDomeCount = 0;
                LastSafetyNetCount = 0;
                return;
            }
            if (activeGame == null) activeGame = sim.GetComponent<Game>();
            bool inPlan = activeGame != null && activeGame.phase == Game.Phase.Plan;
            bool isDone = activeGame != null && activeGame.phase == Game.Phase.Done;
            bool wantArmed = inPlan && Hud.I != null && Hud.I.NetArmedVisual;
            // U-267(a): dissolve the dome smoothly (~0.5 s) once the shielded wave settles back into Plan (or Done),
            // without changing Sim.KeepShield / OOPS timing; re-arming Net in Plan brings the dome right back up.
            bool wantShield = sim.KeepShield && !inPlan && !isDone;
            bool wantOn = (wantArmed || wantShield) && sim.keepCount > 0;
            bool rm = Save.D != null && Save.D.rm;
            float dt = Mathf.Min(0.05f, Time.unscaledDeltaTime);
            float openSpeed = rm ? 16f : (wantOn ? 3.8f : 2.0f);
            float now = Time.unscaledTime;

            int activeCnt = 0;
            for (int i = 0; i < keepDomes.Count; i++)
            {
                var d = keepDomes[i];
                if (d.go == null || d.mr == null) continue;
                d.open = Mathf.MoveTowards(d.open, wantOn ? 1f : 0f, openSpeed * dt);
                d.activeK = Mathf.MoveTowards(d.activeK, wantShield ? 1f : 0f, 5f * dt);
                d.flashBoost = Mathf.MoveTowards(d.flashBoost, 0f, 2.2f * dt);

                bool vis = d.open > 0.005f;
                if (d.go.activeSelf != vis) d.go.SetActive(vis);
                if (!vis)
                {
                    for (int k = 0; k < 4; k++) d.imp[k].w = -1f;
                    continue;
                }
                activeCnt++;

                // Advance active ripple waves
                for (int k = 0; k < 4; k++)
                {
                    if (d.imp[k].w >= 0f)
                    {
                        d.imp[k].w += dt;
                        if (d.imp[k].w > 0.70f) d.imp[k].w = -1f;
                    }
                }

                // Purely visual impact detection when shield is live during collapse (0 physics/colliders)
                if (wantShield && !rm)
                {
                    float invRx = 1f / Mathf.Max(0.5f, d.rx);
                    float invRy = 1f / Mathf.Max(0.5f, d.ry);
                    float invRz = 1f / Mathf.Max(0.5f, d.rz);
                    if (now - d.lastHitTime >= 0.085f)
                    {
                        var blocks = sim.blocks;
                        for (int bi = 0; bi < blocks.Count; bi++)
                        {
                            var m = blocks[bi];
                            if (m == null || m.keep || m.anchor || m.prop || m.dead || m.rb == null) continue;
                            if (m.rb.linearVelocity.sqrMagnitude < 3.5f) continue;
                            Vector3 p = m.P;
                            float nx = (p.x - d.cx) * invRx;
                            if (nx > 1.28f || nx < -1.28f) continue;
                            float nz = (p.z - d.cz) * invRz;
                            if (nz > 1.28f || nz < -1.28f) continue;
                            float ny = Mathf.Max(0f, p.y) * invRy;
                            if (nx * nx + ny * ny + nz * nz <= 1.38f)
                            {
                                TriggerDomeImpact(d, p, now);
                                break;
                            }
                        }
                    }
                    if (now - d.lastHitTime >= 0.085f && sim.frags != null)
                    {
                        var frags = sim.frags;
                        for (int fi = 0; fi < frags.Count; fi++)
                        {
                            var fr = frags[fi];
                            if (fr == null || fr.rb == null) continue;
                            if (fr.rb.linearVelocity.sqrMagnitude < 5.0f) continue;
                            Vector3 p = fr.rb.position;
                            float nx = (p.x - d.cx) * invRx;
                            if (nx > 1.24f || nx < -1.24f) continue;
                            float nz = (p.z - d.cz) * invRz;
                            if (nz > 1.24f || nz < -1.24f) continue;
                            float ny = Mathf.Max(0f, p.y) * invRy;
                            if (nx * nx + ny * ny + nz * nz <= 1.32f)
                            {
                                TriggerDomeImpact(d, p, now);
                                break;
                            }
                        }
                    }
                }

                d.mpb.SetFloat(PropDomeOpen, d.open);
                d.mpb.SetFloat(PropDomeActiveK, d.activeK);
                d.mpb.SetFloat(PropDomeFlash, d.flashBoost);
                d.mpb.SetFloat(PropDomeRM, rm ? 1f : 0f);
                d.mpb.SetVector(PropDomeImp0, d.imp[0]);
                d.mpb.SetVector(PropDomeImp1, d.imp[1]);
                d.mpb.SetVector(PropDomeImp2, d.imp[2]);
                d.mpb.SetVector(PropDomeImp3, d.imp[3]);
                d.mr.SetPropertyBlock(d.mpb);
            }
            ActiveKeepDomeCount = activeCnt;
            LastSafetyNetCount = activeCnt;
        }

        static void AppendKeepZoneHalo(List<Vector3> verts, List<Color32> cols, List<Vector2> uvs, List<int> tris,
            float cx, float cz, float hx, float hz)
        {
            const int ARC_SEG = 5;
            const int N = 4 * (ARC_SEG + 1); // 24 smooth perimeter samples
            float ci = Mathf.Min(0.35f, Mathf.Min(hx, hz) * 0.45f);
            float ix = hx - ci, iz = hz - ci;

            // Concentric flat ground glow bands (y = 0.06 m: cleanly above sand/kbase y=0, below TNT rings y=0.08 m; outer edge +0.95 m clears even L33's 1.44 m gap)
            float[] offs = { -0.05f, 0.28f, 0.44f, 0.60f, 0.95f };
            Color32[] bandCols =
            {
                new Color32(0x20, 0x88, 0xFF, 0x36),   // subtle inner pad tint hugging building base
                new Color32(0x16, 0x72, 0xF8, 0xEB),   // crisp sapphire inner ring edge
                new Color32(0xB4, 0xF0, 0xFF, 0xFA),   // bright luminous cyan-white core line (pops at 393 px)
                new Color32(0x24, 0x96, 0xFF, 0xD2),   // vivid electric-blue outer rim
                new Color32(0x24, 0x96, 0xFF, 0x00),   // soft outer feather to transparent
            };

            int baseStart = verts.Count;
            const float Y0 = 0.06f;
            for (int r = 0; r < offs.Length; r++)
            {
                float rad = ci + offs[r];
                Color32 c = bandCols[r];
                for (int q = 0; q < 4; q++)
                {
                    float sx = (q == 0 || q == 3) ? 1f : -1f;
                    float sz = (q == 0 || q == 1) ? 1f : -1f;
                    float a0 = q * Mathf.PI * 0.5f;
                    for (int s = 0; s <= ARC_SEG; s++)
                    {
                        float a = a0 + (s / (float)ARC_SEG) * Mathf.PI * 0.5f;
                        float px = cx + sx * ix + Mathf.Cos(a) * rad;
                        float pz = cz + sz * iz + Mathf.Sin(a) * rad;
                        verts.Add(new Vector3(px, Y0, pz));
                        cols.Add(c);
                        uvs.Add(new Vector2(0.5f, 0.5f));
                    }
                }
            }
            for (int r = 0; r < offs.Length - 1; r++)
            {
                int r0 = baseStart + r * N;
                int r1 = baseStart + (r + 1) * N;
                for (int k = 0; k < N; k++)
                {
                    int kn = (k + 1) % N;
                    tris.Add(r0 + k); tris.Add(r1 + k); tris.Add(r1 + kn);
                    tris.Add(r0 + k); tris.Add(r1 + kn); tris.Add(r0 + kn);
                }
            }

            // Subtle upward holographic light-curtain (y = 0.06 -> 0.88 m at core perimeter +0.44 m) so the zone reads cleanly at low camera pitch
            int skirtStart = verts.Count;
            float skirtRad = ci + 0.44f;
            Color32 skBot = new Color32(0x4A, 0xBA, 0xFF, 0x6B);
            Color32 skTop = new Color32(0x78, 0xD4, 0xFF, 0x00);
            for (int row = 0; row < 2; row++)
            {
                float y = row == 0 ? Y0 : 0.88f;
                Color32 c = row == 0 ? skBot : skTop;
                for (int q = 0; q < 4; q++)
                {
                    float sx = (q == 0 || q == 3) ? 1f : -1f;
                    float sz = (q == 0 || q == 1) ? 1f : -1f;
                    float a0 = q * Mathf.PI * 0.5f;
                    for (int s = 0; s <= ARC_SEG; s++)
                    {
                        float a = a0 + (s / (float)ARC_SEG) * Mathf.PI * 0.5f;
                        float px = cx + sx * ix + Mathf.Cos(a) * skirtRad;
                        float pz = cz + sz * iz + Mathf.Sin(a) * skirtRad;
                        verts.Add(new Vector3(px, y, pz));
                        cols.Add(c);
                        uvs.Add(new Vector2(0.5f, 0.5f));
                    }
                }
            }
            int sb = skirtStart, st = skirtStart + N;
            for (int k = 0; k < N; k++)
            {
                int kn = (k + 1) % N;
                tris.Add(sb + k); tris.Add(st + k); tris.Add(st + kn);
                tris.Add(sb + k); tris.Add(st + kn); tris.Add(sb + kn);
            }
        }

        void SyncKeepZoneVisuals()
        {
            if (activeGame == null && activeSim != null) activeGame = activeSim.GetComponent<Game>();
            bool show = activeGame != null && activeGame.phase == Game.Phase.Plan && activeSim != null && activeSim.keepCount > 0;
            if (keepXrayGo != null && keepXrayGo.activeSelf != show) keepXrayGo.SetActive(show);
            if (keepZoneGo == null || matKeepZone == null) return;
            if (keepZoneGo.activeSelf != show) keepZoneGo.SetActive(show);
            if (!show) return;
            bool rm = Save.D != null && Save.D.rm;
            float a = rm ? 0.92f : (0.84f + 0.16f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.0f)));
            matKeepZone.color = new Color(1f, 1f, 1f, a);
        }

        // U-267(b): Zero-GC line-of-sight check so the HUD roof shield badge dims when a foreground tower hides the blue building
        public bool IsKeepZoneOccluded(int zoneIdx, Camera cam)
        {
            if (cam == null || zoneIdx < 0 || zoneIdx >= keepZones.Count) return false;
            var g = keepZones[zoneIdx];
            Vector3 camPos = cam.transform.position;
            Vector3 roofPt = new Vector3(g.cx, g.topY + 0.35f, g.cz);
            if (IsRayBlockedByNonKeep(camPos, roofPt)) return true;

            float midY = Mathf.Lerp(g.minY, g.topY, 0.55f);
            float hiY = Mathf.Lerp(g.minY, g.topY, 0.72f);
            float ex = g.hx * 0.65f, ez = g.hz * 0.65f;
            int blocked = 0;
            if (IsRayBlockedByNonKeep(camPos, new Vector3(g.cx, midY, g.cz))) blocked++;
            if (IsRayBlockedByNonKeep(camPos, new Vector3(g.cx - ex, hiY, g.cz - ez))) blocked++;
            if (IsRayBlockedByNonKeep(camPos, new Vector3(g.cx + ex, hiY, g.cz - ez))) blocked++;
            if (IsRayBlockedByNonKeep(camPos, new Vector3(g.cx - ex, hiY, g.cz + ez))) blocked++;
            if (IsRayBlockedByNonKeep(camPos, new Vector3(g.cx + ex, hiY, g.cz + ez))) blocked++;
            return blocked >= 3;
        }

        bool IsRayBlockedByNonKeep(Vector3 origin, Vector3 target)
        {
            Vector3 delta = target - origin;
            float dist = delta.magnitude;
            if (dist <= 0.45f) return false;
            int count = Physics.RaycastNonAlloc(origin, delta / dist, keepRayHits, dist - 0.35f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                var col = keepRayHits[i].collider;
                if (col == null) continue;
                if (keepMemberTransforms.Contains(col.transform)) continue;
                // Ignore ground / backdrop colliders below y = 0.05
                if (keepRayHits[i].point.y < 0.05f && col.transform.parent == null) continue;
                return true;
            }
            return false;
        }

        public void FillKeepRoofWorlds(Sim sim, List<Vector3> outPositions)
        {
            outPositions.Clear();
            if (sim == null || sim.keepCount == 0) return;
            if (keepZoneBuiltForSim != sim) BuildKeepZoneVisuals(sim);
            for (int i = 0; i < keepZones.Count; i++)
            {
                var g = keepZones[i];
                Vector3 c = Vector3.zero; float top = 0f; int n = 0;
                for (int k = 0; k < g.members.Count; k++)
                {
                    var o = g.members[k];
                    if (o != null && !o.dead && o.go != null)
                    {
                        var q = o.P;
                        c += q;
                        top = Mathf.Max(top, q.y + o.half.y);
                        n++;
                    }
                }
                outPositions.Add(n > 0 ? new Vector3(c.x / n, top + 1.05f, c.z / n) : g.homeRoof);
            }
        }

        // U-99a: Classify structural blocks into 3 visual durability tiers (100% GPU-instanced _StructTier MPB, 0 new Materials/GOs, 0 collider changes)
        public void ApplyStructuralTierCues(Sim sim)
        {
            memberStructTier.Clear();
            LastTier1Count = 0;
            LastTier2Count = 0;
            LastTier3Count = 0;
            if (sim == null || sim.L == null || sim.blocks == null) return;

            var L = sim.L;
            var l7 = L.layer7Keys;
            bool hasL7 = l7 != null && l7.Count > 0;
            var h7 = L.hit7Keys;
            bool hasRealH7 = h7 != null && h7.Count > 0 && L.hit7Armor >= 0.50f;

            HashSet<int> pierIds = null;
            if (L.groups != null && L.groups.Count > 0)
            {
                pierIds = new HashSet<int>();
                for (int g = 0; g < L.groups.Count; g++)
                {
                    var grp = L.groups[g];
                    if (grp == null || grp.piers == null) continue;
                    for (int p = 0; p < grp.piers.Length; p++) pierIds.Add(grp.piers[p]);
                }
            }

            float tntDmg = L.tntDmg > 1f ? L.tntDmg : 100f;
            if (crackMpb == null) crackMpb = new MaterialPropertyBlock();

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.mr == null || m.def == null || m.d == null) continue;
                if (m.keep || m.prop || m.anchor || m.def.hide || m.def.glass || m.def.key == "tank") continue;

                float tier = 0f;
                if (!PreviewLegacyU99a)
                {
                    if (hasRealH7 && h7.Contains(m.def.key))
                    {
                        tier = 3f;
                        LastTier3Count++;
                    }
                    else if (hasL7 && l7.Contains(m.def.key))
                    {
                        tier = 2f;
                        LastTier2Count++;
                    }
                    else if (pierIds != null && pierIds.Contains(m.i) && m.def.bond != "wood")
                    {
                        float dmgMul = m.def.dmg > 0.05f ? m.def.dmg : 1f;
                        float effTnt = m.d.hp / Mathf.Max(1f, tntDmg * dmgMul * Mathf.Max(0.05f, 1f - m.def.armor));
                        if (effTnt >= 2.8f)
                        {
                            tier = 1f;
                            LastTier1Count++;
                        }
                    }
                }

                if (tier > 0.5f)
                {
                    memberStructTier[m] = tier;
                    ApplyTierToMemberRenderers(m, tier);
                }
                else if (PreviewLegacyU99a && m.go != null)
                {
                    ApplyTierToMemberRenderers(m, 0f);
                }
            }
        }

        bool IsStructuralTierRenderer(Member m, MeshRenderer kr, float tier)
        {
            if (kr == null || kr.sharedMaterial == null) return false;
            if (kr.sharedMaterial.shader != null && kr.sharedMaterial.shader.name == "CityBlast/WindowGlass") return false;
            if (kr == m.mr) return true;
            if (kr.gameObject.name != "kd box") return false;
            Vector3 ls = kr.transform.localScale;
            if (tier < 1.5f)
            {
                // Tier 1 also applies to large outer masonry cladding panels on heavy piers (e.g. L08/L14), skipping small trim & dark doors
                if (ls.y < 1.2f || Mathf.Max(ls.x, ls.z) < 0.45f) return false;
                Color c = RendererBaseColor(kr);
                float lum = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
                return lum >= 0.26f && lum <= 0.86f;
            }
            return ls.y >= 1.5f && Mathf.Max(ls.x, ls.z) >= 0.45f;
        }

        Color RendererBaseColor(MeshRenderer kr)
        {
            if (kr != null && instancedDecorColor.TryGetValue(kr, out var c)) return c;
            return kr != null && kr.sharedMaterial != null ? kr.sharedMaterial.color : Color.white;
        }

        void ApplyTierToMemberRenderers(Member m, float tier)
        {
            if (m.go == null) return;
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(false);
            for (int r = 0; r < mrs.Length; r++)
            {
                var kr = mrs[r];
                if (!IsStructuralTierRenderer(m, kr, tier > 0.5f ? tier : 2f)) continue;
                if (tier <= 0.5f && !kr.HasPropertyBlock()) continue;
                kr.GetPropertyBlock(crackMpb);
                if (!kr.HasPropertyBlock() && kr.sharedMaterial != null)
                    crackMpb.SetColor("_Color", RendererBaseColor(kr));
                crackMpb.SetFloat("_StructTier", tier);
                kr.SetPropertyBlock(crackMpb);
            }
        }

        public void RefreshStructuralDamage(Sim sim) => SyncStructuralDamage(sim);

        void SyncStructuralDamage(Sim sim)
        {
            if (!EnableCracks)
            {
                if (layer7CrackApplied.Count > 0)
                {
                    if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                    foreach (var m in layer7CrackApplied.Keys)
                    {
                        if (m == null || m.go == null) continue;
                        float ownTier = 0f;
                        memberStructTier.TryGetValue(m, out ownTier);
                        var mrs = m.go.GetComponentsInChildren<MeshRenderer>(false);
                        for (int r = 0; r < mrs.Length; r++)
                        {
                            var kr = mrs[r];
                            if (kr == null || kr.sharedMaterial == null) continue;
                            if (kr.sharedMaterial.shader != null && kr.sharedMaterial.shader.name == "CityBlast/WindowGlass") continue;
                            if (!kr.HasPropertyBlock()) continue;
                            kr.GetPropertyBlock(crackMpb);
                            crackMpb.SetColor("_Color", RendererBaseColor(kr));
                            crackMpb.SetFloat("_Crack", 0f);
                            crackMpb.SetFloat("_StructTier", IsStructuralTierRenderer(m, kr, ownTier) ? ownTier : 0f);
                            kr.SetPropertyBlock(crackMpb);
                        }
                    }
                    layer7CrackApplied.Clear();
                }
                return;
            }
            if (sim == null || sim.L == null || sim.blocks == null)
                return;
            var l7 = sim.L.layer7Keys;
            bool hasL7 = l7 != null && l7.Count > 0;
            var blocks = sim.blocks;
            for (int i = 0; i < blocks.Count; i++)
            {
                var m = blocks[i];
                if (m == null || m.dead || m.keep || m.prop || m.anchor || m.def == null || m.go == null) continue;
                if (m.def.hide || m.def.key == "tank") continue;
                float maxHp = m.l7max > 0f ? m.l7max : (m.d != null ? m.d.hp : 0f);
                if (maxHp <= 0f || m.hp >= maxHp) continue;
                bool isL7 = hasL7 && l7.Contains(m.def.key);
                float dmgFrac = Mathf.Clamp01(1f - m.hp / maxHp);
                if (dmgFrac < (isL7 ? 0.05f : 0.12f)) continue;
                // U-77g: Keep crisp full-contrast cracks on layer7 piers (L18), attenuate normal brick/slab/pier cracks to ~0.55x so facades stay clean
                float visCrack = isL7
                    ? Mathf.Clamp01(0.44f + dmgFrac * 1.15f)
                    : (PreviewLegacyU77g
                        ? Mathf.Clamp01(0.26f + dmgFrac * 1.10f)
                        : Mathf.Clamp01(0.14f + dmgFrac * 0.42f));
                if (layer7CrackApplied.TryGetValue(m, out float prev) && Mathf.Abs(prev - visCrack) < 0.04f)
                    continue;
                layer7CrackApplied[m] = visCrack;
                if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                float ownTier = 0f;
                memberStructTier.TryGetValue(m, out ownTier);
                var mrs = m.go.GetComponentsInChildren<MeshRenderer>(false);
                // U-289: Preserve exact original block color on damaged blocks (0 brown tint); only procedural _Crack lines show damage
                for (int r = 0; r < mrs.Length; r++)
                {
                    var kr = mrs[r];
                    if (kr == null || kr.sharedMaterial == null) continue;
                    if (kr.sharedMaterial.shader != null && kr.sharedMaterial.shader.name == "CityBlast/WindowGlass") continue;
                    kr.GetPropertyBlock(crackMpb);
                    Color baseCol = RendererBaseColor(kr);
                    crackMpb.SetColor("_Color", baseCol);
                    crackMpb.SetFloat("_Crack", visCrack);
                    crackMpb.SetFloat("_StructTier", IsStructuralTierRenderer(m, kr, ownTier) ? ownTier : 0f);
                    kr.SetPropertyBlock(crackMpb);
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
            PropCount = 0;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            ClearDynamic();
            ClearSafetyNetMeshes();
            ClearKeepZoneVisuals();
            ClearLevelRoofVisuals();
            ClearFragmentVisuals();
            if (roofGravelTex != null) { Destroy(roofGravelTex); roofGravelTex = null; }
            foreach (var kv in skinMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            skinMatCache.Clear();
            foreach (var kv in consolidatedMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            consolidatedMatCache.Clear();
            foreach (var kv in glassMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            glassMatCache.Clear();
            foreach (var kv in fragMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            fragMatCache.Clear();
            foreach (var kv in archFragMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            archFragMatCache.Clear();
            foreach (var kv in shellFragMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            shellFragMatCache.Clear();
            foreach (var kv in vertColorFragMatCache)
                if (kv.Value != null) Destroy(kv.Value);
            vertColorFragMatCache.Clear();
            blockMatByData.Clear();
            blockShellColorByData.Clear();
            blockFragSpec.Clear();
            instancedDecorColor.Clear();
            activeSim = null;
            lastSimTail = null;
            skinTexCache.Clear();
            if (matBackdropVC != null) { Destroy(matBackdropVC); matBackdropVC = null; }
            if (matHouseWin != null) { Destroy(matHouseWin); matHouseWin = null; }
            if (matSkyBand != null) { Destroy(matSkyBand); matSkyBand = null; }
            if (matHorizonMeadow != null) { Destroy(matHorizonMeadow); matHorizonMeadow = null; }
            if (matSandPad != null) { Destroy(matSandPad); matSandPad = null; }
            if (matRoad != null) { Destroy(matRoad); matRoad = null; }
            if (matSidewalk != null) { Destroy(matSidewalk); matSidewalk = null; }
            if (matAtlas != null) { Destroy(matAtlas); matAtlas = null; }
            if (matBlob != null) { Destroy(matBlob); matBlob = null; }
            if (icoMesh != null) { Destroy(icoMesh); icoMesh = null; }
            if (blobTex != null) { Destroy(blobTex); blobTex = null; }
            if (matNetMesh != null) { Destroy(matNetMesh); matNetMesh = null; }
            if (matNetPost != null) { Destroy(matNetPost); matNetPost = null; }
            if (matNetCap != null) { Destroy(matNetCap); matNetCap = null; }
            if (matNetBar != null) { Destroy(matNetBar); matNetBar = null; }
            if (matKeepZone != null) { Destroy(matKeepZone); matKeepZone = null; }
            if (matKeepDome != null) { Destroy(matKeepDome); matKeepDome = null; }
            if (matKeepXray != null) { Destroy(matKeepXray); matKeepXray = null; }
            if (keepDomeMesh != null) { Destroy(keepDomeMesh); keepDomeMesh = null; }
            if (netMeshTex != null) { Destroy(netMeshTex); netMeshTex = null; }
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

            // 1) 360-deg sky + pastel city skyline cylinder + seamless horizon meadow blend (U-36b: zero pale-blue gap)
            float skyR = Mathf.Max(225f, curLotR * 6.2f);
            float skyH = skyR * 0.44f;
            var skyMesh = BuildCylinderBand(skyR, skyH, -5.5f, 64);
            var skyGo = AddMesh("SkylineBand", skyMesh, Vector3.zero, Vector3.one, matSkyBand, false, false);
            skyGo.transform.localRotation = Quaternion.Euler(0f, curYaw * Mathf.Rad2Deg + 18f, 0f);

            // U-308 (LEAD-5): Push horizon meadow blend beyond Row 4 houses so neighborhood grass stays crisp & clear
            var meadowMesh = BuildHorizonMeadowRing(148f, skyR + 12f, -0.055f, 64);
            AddMesh("HorizonMeadowRing", meadowMesh, Vector3.zero, Vector3.one, matHorizonMeadow, false, false);

            // 2) Organic soft-edged sandy demolition lot (NEVER slices any building!)
            float quadSpan = (curLotR + 3.0f) * 2f;
            var padMesh = BuildGroundQuad(quadSpan, quadSpan);
            if (matSandPad.HasProperty("_PadRadius")) matSandPad.SetFloat("_PadRadius", curLotR);
            if (matSandPad.HasProperty("_ShadowRadius")) matSandPad.SetFloat("_ShadowRadius", Mathf.Max(6f, curFootR * 0.92f));
            if (matSandPad.HasProperty("_ShadowStrength")) matSandPad.SetFloat("_ShadowStrength", 0.20f);
            AddMesh("OrganicSandPad", padMesh, new Vector3(0f, 0.008f, 0f), Vector3.one, matSandPad, false, true);

            // 3) U-190: 360-deg two-lane asphalt road grid + concrete sidewalks around the lot
            //    +fwd keeps exact original vRoad so opening frame q0 stays 100% unchanged;
            //    sides (+/-right) and -fwd sit slightly wider so q0 foreground grass stays clean while 90/180/270-deg views show full city streetscape.
            float vRoad = curLotR + 6.8f;
            float vRoadSide = Mathf.Max(curLotR + 12.5f, 27.0f);
            float roadW = 7.2f;
            // U-297: Expose lot origin & perimeter fence radius to shaders so mist/desaturation applies ONLY behind the fence
            Shader.SetGlobalVector("_CityLotOrigin", new Vector4(curPadX, curPadZ, fwd.x, fwd.z));
            Shader.SetGlobalFloat("_CityFenceR", vRoad + roadW * 0.5f + 2.5f);
            float roadLen = Mathf.Max(360f, skyR * 2f + 16f);
            float roadHalf = roadW * 0.5f;
            Quaternion roadRot = Quaternion.LookRotation(fwd, Vector3.up);
            var roadNetMesh = BuildRoadNetworkMesh(right, fwd, vRoad, vRoadSide, roadW, roadLen, 8.75f);
            AddMesh("BackRoad", roadNetMesh, Vector3.up * 0.016f, Vector3.one, matRoad, false, true);

            // Concrete sidewalks flanking all 4 roads (single batched mesh, zero z-fighting at intersections)
            var swBatch = new BatchMesh();
            swBatch.CurCol = new Color32(255, 255, 255, 255);
            void AddSidewalkStrip(Vector3 dirR, Vector3 dirF, float u0, float u1, float vCenter, float width)
            {
                if (u1 - u0 < 0.5f) return;
                Vector3 center = dirR * ((u0 + u1) * 0.5f) + dirF * vCenter + Vector3.up * 0.03f;
                swBatch.AddBox(center, Quaternion.LookRotation(dirF, Vector3.up), Vector3.zero, new Vector3(u1 - u0, 0.08f, width), true);
            }
            float halfLen = roadLen * 0.5f;
            float swNearW = 1.9f, swFarW = 2.3f;
            // Horizontal roads (+fwd at +vRoad, -fwd at -vRoadSide): split cleanly around +/-vRoadSide vertical roads
            float hSeg1A = -halfLen, hSeg1B = -vRoadSide - roadHalf;
            float hSeg2A = -vRoadSide + roadHalf, hSeg2B = vRoadSide - roadHalf;
            float hSeg3A = vRoadSide + roadHalf, hSeg3B = halfLen;
            float[] hAs = { hSeg1A, hSeg2A, hSeg3A }, hBs = { hSeg1B, hSeg2B, hSeg3B };
            for (int si = 0; si < 3; si++)
            {
                AddSidewalkStrip(right, fwd, hAs[si], hBs[si],  vRoad     - roadHalf - swNearW * 0.5f, swNearW);
                AddSidewalkStrip(right, fwd, hAs[si], hBs[si],  vRoad     + roadHalf + swFarW  * 0.5f, swFarW);
                AddSidewalkStrip(right, fwd, hAs[si], hBs[si], -vRoadSide + roadHalf + swNearW * 0.5f, swNearW);
                AddSidewalkStrip(right, fwd, hAs[si], hBs[si], -vRoadSide - roadHalf - swFarW  * 0.5f, swFarW);
            }
            // Vertical roads (+/-right at +/-vRoadSide): split cleanly around -vRoadSide and +vRoad horizontal roads
            float vSeg1A = -halfLen, vSeg1B = -vRoadSide - roadHalf - swFarW;
            float vSeg2A = -vRoadSide + roadHalf + swNearW, vSeg2B = vRoad - roadHalf - swNearW;
            float vSeg3A =  vRoad     + roadHalf + swFarW,  vSeg3B = halfLen;
            float[] vAs = { vSeg1A, vSeg2A, vSeg3A }, vBs = { vSeg1B, vSeg2B, vSeg3B };
            for (int si = 0; si < 3; si++)
            {
                AddSidewalkStrip(fwd, -right, vAs[si], vBs[si],  vRoadSide - roadHalf - swNearW * 0.5f, swNearW);
                AddSidewalkStrip(fwd, -right, vAs[si], vBs[si],  vRoadSide + roadHalf + swFarW  * 0.5f, swFarW);
                AddSidewalkStrip(fwd, -right, vAs[si], vBs[si], -vRoadSide + roadHalf + swNearW * 0.5f, swNearW);
                AddSidewalkStrip(fwd, -right, vAs[si], vBs[si], -vRoadSide - roadHalf - swFarW  * 0.5f, swFarW);
            }
            var swMesh = swBatch.ToMesh("CitySidewalksBatch", false);
            if (swMesh != null)
            {
                ownedMeshes.Add(swMesh);
                AddMesh("SidewalkNetwork", swMesh, Vector3.zero, Vector3.one, matSidewalk, false, true);
            }

            bool IsOnRoadCorridor(Vector3 wp, float margin)
            {
                float u = Vector3.Dot(wp, right);
                float v = Vector3.Dot(wp, fwd);
                float band = roadHalf + margin;
                if (Mathf.Abs(v - vRoad) < band || Mathf.Abs(v + vRoadSide) < band) return true;
                if (Mathf.Abs(u - vRoadSide) < band || Mathf.Abs(u + vRoadSide) < band) return true;
                return false;
            }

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

            // U-36 / U-36b: Continuous park groves bridging midground neighborhood straight into the skyline treeline (same 1 batched draw call!)
            float vMidGrove3 = vTrees + 74.0f;
            for (float u = -fenceSpan * 1.65f; u <= fenceSpan * 1.65f; u += NextF(11.0f, 15.5f))
            {
                string tk = (rng.NextDouble() < 0.45) ? "tree1" : ((rng.NextDouble() < 0.80) ? "tree2" : "tree3");
                EmitProp(tk, ToWorld(u, vMidGrove3 + NextF(-4.0f, 9.0f)), NextF(1.90f, 2.55f), rng.NextDouble() < 0.5, false);
            }
            float vMidGrove4 = vTrees + 110.0f;
            for (float u = -fenceSpan * 1.90f; u <= fenceSpan * 1.90f; u += NextF(12.0f, 16.8f))
            {
                string tk = (rng.NextDouble() < 0.50) ? "tree1" : "tree2";
                EmitProp(tk, ToWorld(u, vMidGrove4 + NextF(-5.0f, 10.0f)), NextF(2.25f, 2.95f), rng.NextDouble() < 0.5, false);
            }
            float vMidGrove5 = vTrees + 148.0f;
            for (float u = -fenceSpan * 2.20f; u <= fenceSpan * 2.20f; u += NextF(13.5f, 18.5f))
            {
                string tk = (rng.NextDouble() < 0.55) ? "tree1" : "tree2";
                EmitProp(tk, ToWorld(u, vMidGrove5 + NextF(-6.0f, 12.0f)), NextF(2.65f, 3.45f), rng.NextDouble() < 0.5, false);
            }
            // U-190: 360-deg street furniture, vehicles, fences, lamps & park groves across the 3 remaining sectors (+right, -fwd, -right)
            //        Batched into the exact same AtlasProps + AtlasPropShadows meshes (+0 draw calls) while keeping q0 foreground untouched.
            Vector3[] sideRs = { -fwd, -right,  fwd };
            Vector3[] sideFs = { right, -fwd, -right };
            float vFenceSide = vRoadSide + roadW * 0.5f + 2.5f;
            float vTreesSide = vFenceSide + 3.0f;
            float fenceSpanSide = Mathf.Max(46f, curLotR * 1.85f);
            for (int sec = 0; sec < 3; sec++)
            {
                Vector3 sR = sideRs[sec], sF = sideFs[sec];
                Vector3 ToSec(float su, float sv) => sR * su + sF * sv;

                // Perimeter fence & street lamps behind outer sidewalk (skipping road intersections cleanly)
                for (float su = -fenceSpanSide; su <= fenceSpanSide; su += 2.65f)
                {
                    Vector3 fp = ToSec(su, vFenceSide);
                    if (!IsOnRoadCorridor(fp, 1.6f))
                        EmitProp("fence", fp, 1.0f, false, false);
                }
                for (float su = -fenceSpanSide + 5f; su <= fenceSpanSide - 5f; su += 14.0f)
                {
                    Vector3 lp = ToSec(su, vFenceSide - 1.25f);
                    if (!IsOnRoadCorridor(lp, 1.2f))
                        EmitProp("lamp", lp, 1.12f, false, false);
                }

                // 2 vehicles on each side/rear avenue (placed clear of intersections & q0 opening viewport edges)
                float carU = sec == 1
                    ? (vRoadSide + 11.5f)
                    : Mathf.Clamp(vRoadSide * 0.56f, 12f, vRoadSide - 8.5f);
                EmitProp(sec % 2 == 0 ? "taxi" : "van", ToSec(-carU, vRoadSide - 1.7f), 1.02f, sec != 1, false);
                EmitProp(sec % 2 == 0 ? "van" : "taxi", ToSec( carU, vRoadSide + 1.7f), 1.02f, sec == 1, false);

                // Near tree belt behind the fence (same 1 batched draw call)
                for (float su = -fenceSpanSide * 1.05f; su <= fenceSpanSide * 1.05f; su += NextF(6.2f, 8.8f))
                {
                    Vector3 tp = ToSec(su, vTreesSide + NextF(0f, 3.6f));
                    if (IsOnRoadCorridor(tp, 2.2f)) continue;
                    string tk = (rng.NextDouble() < 0.45) ? "tree1" : ((rng.NextDouble() < 0.75) ? "tree2" : "tree3");
                    EmitProp(tk, tp, NextF(1.12f, 1.52f), rng.NextDouble() < 0.5, false);
                }

                // Midground & far park tree belts bridging the 360-deg neighborhood rows straight to the skyline
                float[] gOffs = { 25.0f, 50.0f, 80.0f, 118.0f };
                float[] gSpans = { 1.15f, 1.40f, 1.65f, 1.95f };
                float[] gSteps = { 10.5f, 13.0f, 16.0f, 18.5f };
                float[] gScMin = { 1.40f, 1.70f, 2.00f, 2.35f };
                float[] gScMax = { 1.85f, 2.25f, 2.60f, 3.05f };
                for (int gi = 0; gi < gOffs.Length; gi++)
                {
                    float gv = vTreesSide + gOffs[gi];
                    float span = Mathf.Min(fenceSpanSide * gSpans[gi], gv * 0.96f);
                    for (float su = -span; su <= span; su += NextF(gSteps[gi] * 0.85f, gSteps[gi] * 1.15f))
                    {
                        Vector3 tp = ToSec(su, gv + NextF(-3.0f, 6.5f));
                        float vFwd = Vector3.Dot(tp, fwd);
                        if (vFwd > vTrees + 4f && Mathf.Abs(Vector3.Dot(tp, right)) < fenceSpan * 1.65f) continue;
                        if (IsOnRoadCorridor(tp, 2.8f)) continue;
                        string tk = (rng.NextDouble() < 0.48) ? "tree1" : ((rng.NextDouble() < 0.82) ? "tree2" : "tree3");
                        EmitProp(tk, tp, NextF(gScMin[gi], gScMax[gi]), rng.NextDouble() < 0.5, false);
                    }
                }
            }

            // Distant 360-deg perimeter park belt outside the +fwd arc so horizon stays lush at every angle
            float perimR = Mathf.Max(148f, curLotR * 4.7f);
            for (int i = 0; i < 36; i++)
            {
                float relAng = (i / 36f) * Mathf.PI * 2f;
                if (relAng < 0.85f || relAng > Mathf.PI * 2f - 0.85f) continue;
                float a = curYaw + relAng;
                float rr = perimR + NextF(-8f, 22f);
                Vector3 tp = new Vector3(Mathf.Sin(a) * rr, 0f, Mathf.Cos(a) * rr);
                if (IsOnRoadCorridor(tp, 3.2f)) continue;
                EmitProp((i % 2 == 0) ? "tree1" : "tree2", tp, NextF(2.2f, 3.0f), (i % 3) == 0, false);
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
                propMesh.bounds = new Bounds(Vector3.zero, new Vector3(600f, 80f, 600f));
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

            // 5) + 6) U-36b / U-105 / U-190: Single vertex-colored 360-deg neighborhood & spectator batch (0 backdrop shadow casters, 1 Material)
            BuildNeighborhoodBatches(ToWorld, right, fwd, roadRot, vRoad, vRoadSide, roadW, vFence, vTrees, curLotR, curFootR, NextF, IsOnRoadCorridor);
            // U-101: 3D flying icosphere clouds removed; painted clouds remain cleanly inside distant CitySkyBand.
        }

        // ------------------------------------------------------------------ U-36b / U-105 vertex-colored batched neighborhood + spectators
        sealed class BatchMesh
        {
            public readonly List<Vector3> V = new List<Vector3>(1024);
            public readonly List<Vector3> N = new List<Vector3>(1024);
            public readonly List<Vector2> UV = new List<Vector2>(1024);
            public readonly List<Color32> C = new List<Color32>(1024);
            public readonly List<int> T = new List<int>(1536);
            public Color32 CurCol = new Color32(255, 255, 255, 255);

            public void AddTri(Vector3 a, Vector3 b, Vector3 c, Vector3 hint, Vector2 ua, Vector2 ub, Vector2 uc)
            {
                Vector3 n = Vector3.Cross(b - a, c - a);
                if (n.sqrMagnitude < 1e-8f) return;
                n.Normalize();
                if (Vector3.Dot(n, hint) < 0f)
                {
                    var tv = b; b = c; c = tv;
                    var tu = ub; ub = uc; uc = tu;
                    n = -n;
                }
                int idx = V.Count;
                V.Add(a); V.Add(b); V.Add(c);
                N.Add(n); N.Add(n); N.Add(n);
                UV.Add(ua); UV.Add(ub); UV.Add(uc);
                C.Add(CurCol); C.Add(CurCol); C.Add(CurCol);
                T.Add(idx); T.Add(idx + 1); T.Add(idx + 2);
            }

            public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 hint)
            {
                AddTri(a, b, c, hint, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f));
                AddTri(a, c, d, hint, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0f));
            }

            // U-105: Flat single-quad plate (2 tris vs 12-tri 6-sided box) for thin window panes, far frames, and shutters
            public void AddFacePlate(Vector3 origin, Quaternion rot, Vector3 localCenter, float width, float height, int faceDir)
            {
                float hw = width * 0.5f, hh = height * 0.5f;
                Vector3 W(float x, float y, float z) => origin + rot * (localCenter + new Vector3(x, y, z));
                if (faceDir == 0)
                {
                    Vector3 nz = rot * Vector3.forward;
                    AddQuad(W(-hw, -hh, 0f), W(-hw, hh, 0f), W(hw, hh, 0f), W(hw, -hh, 0f), -nz);
                }
                else if (faceDir < 0)
                {
                    Vector3 nx = rot * Vector3.right;
                    AddQuad(W(0f, -hh, hw), W(0f, hh, hw), W(0f, hh, -hw), W(0f, -hh, -hw), -nx);
                }
                else
                {
                    Vector3 nx = rot * Vector3.right;
                    AddQuad(W(0f, -hh, -hw), W(0f, hh, -hw), W(0f, hh, hw), W(0f, -hh, hw), nx);
                }
            }

            public void AddMeshCopy(Mesh src, Vector3 origin, Quaternion rot, Vector3 localPos, Vector3 localScale, Color32 col)
            {
                if (src == null) return;
                var sv = src.vertices;
                var sn = src.normals;
                var st = src.triangles;
                int baseIdx = V.Count;
                for (int i = 0; i < sv.Length; i++)
                {
                    Vector3 p = Vector3.Scale(sv[i], localScale) + localPos;
                    V.Add(origin + rot * p);
                    Vector3 n = (sn != null && i < sn.Length) ? (rot * sn[i]).normalized : Vector3.up;
                    N.Add(n);
                    UV.Add(Vector2.zero);
                    C.Add(col);
                }
                for (int i = 0; i < st.Length; i++)
                    T.Add(baseIdx + st[i]);
            }

            public void AddBox(Vector3 origin, Quaternion rot, Vector3 localCenter, Vector3 size, bool skipBottom = true)
            {
                float hx = size.x * 0.5f, hy = size.y * 0.5f, hz = size.z * 0.5f;
                Vector3 W(float x, float y, float z) => origin + rot * (localCenter + new Vector3(x, y, z));
                Vector3 nx = rot * Vector3.right, ny = rot * Vector3.up, nz = rot * Vector3.forward;

                // Front (-Z, facing demolition lot)
                AddQuad(W(-hx, -hy, -hz), W(-hx,  hy, -hz), W( hx,  hy, -hz), W( hx, -hy, -hz), -nz);
                // Back (+Z)
                AddQuad(W( hx, -hy,  hz), W( hx,  hy,  hz), W(-hx,  hy,  hz), W(-hx, -hy,  hz),  nz);
                // Left (-X)
                AddQuad(W(-hx, -hy,  hz), W(-hx,  hy,  hz), W(-hx,  hy, -hz), W(-hx, -hy, -hz), -nx);
                // Right (+X)
                AddQuad(W( hx, -hy, -hz), W( hx,  hy, -hz), W( hx,  hy,  hz), W( hx, -hy,  hz),  nx);
                // Top (+Y)
                AddQuad(W(-hx,  hy, -hz), W(-hx,  hy,  hz), W( hx,  hy,  hz), W( hx,  hy, -hz),  ny);
                if (!skipBottom)
                    AddQuad(W(-hx, -hy,  hz), W(-hx, -hy, -hz), W( hx, -hy, -hz), W( hx, -hy,  hz), -ny);
            }

            public void AddFrustumRoof(Vector3 origin, Quaternion rot, float yBase, float w, float d, float h, float topFracX, float topFracZ)
            {
                float bx = w * 0.5f, bz = d * 0.5f;
                float tx = bx * topFracX, tz = bz * topFracZ;
                Vector3 W(float x, float y, float z) => origin + rot * new Vector3(x, y, z);
                Vector3 nx = rot * Vector3.right, ny = rot * Vector3.up, nz = rot * Vector3.forward;

                Vector3 b0 = W(-bx, yBase, -bz), b1 = W(bx, yBase, -bz), b2 = W(bx, yBase, bz), b3 = W(-bx, yBase, bz);
                Vector3 t0 = W(-tx, yBase + h, -tz), t1 = W(tx, yBase + h, -tz), t2 = W(tx, yBase + h, tz), t3 = W(-tx, yBase + h, tz);

                // 4 sloped roof planes
                AddQuad(b0, t0, t1, b1, (-nz + ny).normalized);
                AddQuad(b1, t1, t2, b2, ( nx + ny).normalized);
                AddQuad(b2, t2, t3, b3, ( nz + ny).normalized);
                AddQuad(b3, t3, t0, b0, (-nx + ny).normalized);
                // Top ridge/deck cap
                if (tx > 0.05f && tz > 0.05f)
                    AddQuad(t0, t3, t2, t1, ny);
            }

            public void AddGableRoof(BatchMesh wallBatch, Color32 wallCol, Vector3 origin, Quaternion rot, float yBase, float w, float d, float ridgeH)
            {
                float overX = 0.42f, overZ = 0.45f;
                float rx = w * 0.5f + overX, rz = d * 0.5f + overZ;
                float wx = w * 0.5f, wz = d * 0.5f;
                Vector3 W(float x, float y, float z) => origin + rot * new Vector3(x, y, z);
                Vector3 nx = rot * Vector3.right, ny = rot * Vector3.up, nz = rot * Vector3.forward;

                // Sloped roof deck with real thickness (front & back slopes + ridge cap)
                float th = 0.24f;
                // Front slope (-Z)
                AddQuad(W(-rx, yBase, -rz), W(-rx, yBase + ridgeH, 0f), W(rx, yBase + ridgeH, 0f), W(rx, yBase, -rz), (-nz + ny).normalized);
                // Back slope (+Z)
                AddQuad(W(rx, yBase, rz), W(rx, yBase + ridgeH, 0f), W(-rx, yBase + ridgeH, 0f), W(-rx, yBase, rz), (nz + ny).normalized);
                // Front/back eave fascia strips
                AddQuad(W(-rx, yBase - th, -rz), W(-rx, yBase, -rz), W(rx, yBase, -rz), W(rx, yBase - th, -rz), -nz);
                AddQuad(W(rx, yBase - th, rz), W(rx, yBase, rz), W(-rx, yBase, rz), W(-rx, yBase - th, rz), nz);
                // Left/right sloped verge trims
                AddTri(W(-rx, yBase - th, -rz), W(-rx, yBase + ridgeH, 0f), W(-rx, yBase - th, rz), -nx, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(1, 0));
                AddTri(W( rx, yBase - th,  rz), W( rx, yBase + ridgeH, 0f), W( rx, yBase - th, -rz), nx, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(1, 0));

                // Gable wall end triangles matching wall material cleanly
                Color32 prevCol = wallBatch.CurCol;
                wallBatch.CurCol = wallCol;
                wallBatch.AddTri(W(-wx, yBase, wz), W(-wx, yBase + ridgeH - 0.08f, 0f), W(-wx, yBase, -wz), -nx, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(1, 0));
                wallBatch.AddTri(W( wx, yBase, -wz), W( wx, yBase + ridgeH - 0.08f, 0f), W( wx, yBase, wz), nx, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(1, 0));
                wallBatch.CurCol = prevCol;
            }

            public Mesh ToMesh(string name, bool withColors = true)
            {
                if (V.Count == 0) return null;
                var m = new Mesh { name = name };
                if (V.Count > 65535) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(V);
                m.SetNormals(N);
                m.SetUVs(0, UV);
                if (withColors) m.SetColors(C);
                m.SetTriangles(T, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        void BuildNeighborhoodBatches(
            System.Func<float, float, Vector3> toWorld, Vector3 right, Vector3 fwd, Quaternion roadRot,
            float vRoad, float vRoadSide, float roadW, float vFence, float vTrees, float lotR, float footR,
            System.Func<float, float, float> nextF, System.Func<Vector3, float, bool> isOnRoadCorridor)
        {
            BackdropHouseCount = 0;
            // U-105: Collapse 31 untextured house/spectator materials into 2 vertex-colored batches sharing 1 Material (0 backdrop shadow casters)
            var townRecv = new BatchMesh();
            var townFar  = new BatchMesh();
            var winB     = new BatchMesh();

            // Bake stylized 3D spectators safely behind the back sidewalk / fence directly into townRecv (0 extra draw calls / 0 shadow casters!)
            float vSpec = vFence - 1.05f;
            float specBaseU = Mathf.Max(8.5f, footR * 0.55f);
            float[] specOffsets = { -specBaseU - 5.2f, -specBaseU - 3.6f, -specBaseU - 1.5f, -specBaseU + 0.4f,
                                     specBaseU - 0.4f,  specBaseU + 1.6f,  specBaseU + 3.7f,  specBaseU + 5.4f };
            for (int i = 0; i < specOffsets.Length; i++)
            {
                Vector3 sp = toWorld(specOffsets[i], vSpec + nextF(-0.35f, 0.35f));
                townRecv.AddMeshCopy(cubeMesh, sp, roadRot, new Vector3(0f, 0.42f, 0f), new Vector3(0.42f, 0.74f, 0.28f), ColDarkPants);
                townRecv.AddMeshCopy(cubeMesh, sp, roadRot, new Vector3(0f, 1.06f, 0f), new Vector3(0.56f, 0.62f, 0.34f), ColJackets[i % ColJackets.Length]);
                townRecv.AddMeshCopy(icoMesh,  sp, roadRot, new Vector3(0f, 1.56f, 0f), Vector3.one * 0.24f, ColSkin);
                townRecv.AddMeshCopy(icoMesh,  sp, roadRot, new Vector3(0f, 1.72f, 0f), new Vector3(0.30f, 0.16f, 0.30f), (i % 2 == 0) ? ColHelmetYel : ColHelmetWht);
                PropCount++;
            }

            void EmitFramedWindow(BatchMesh tb, Vector3 origin, Quaternion rot, Vector3 localPos, float ww, float wh, int faceDir, bool shutters, bool farRow)
            {
                // U-105: Flat 2-tri face plates for glass panes, frames & shutters (cuts CityTrimBatch+CityWinBatch from 31.3k tris to ~6k tris with identical front visuals!)
                const float pad = 0.14f;
                if (faceDir == 0)
                {
                    tb.CurCol = ColHouseTrim;
                    tb.AddFacePlate(origin, rot, localPos + new Vector3(0f, 0f, -0.065f), ww + pad * 2f, wh + pad * 2f, 0);
                    if (!farRow)
                        tb.AddBox(origin, rot, localPos + new Vector3(0f, -wh * 0.5f - pad * 0.7f, -0.09f), new Vector3(ww + pad * 2.8f, 0.16f, 0.22f), true);
                    winB.AddFacePlate(origin, rot, localPos + new Vector3(0f, 0f, -0.105f), ww, wh, 0);
                    if (shutters)
                    {
                        float sw = Mathf.Min(0.42f, ww * 0.36f);
                        tb.CurCol = ColHouseDoor;
                        tb.AddFacePlate(origin, rot, localPos + new Vector3(-ww * 0.5f - pad - sw * 0.5f, 0f, -0.075f), sw, wh + pad, 0);
                        tb.AddFacePlate(origin, rot, localPos + new Vector3( ww * 0.5f + pad + sw * 0.5f, 0f, -0.075f), sw, wh + pad, 0);
                    }
                }
                else
                {
                    float s = faceDir;
                    tb.CurCol = ColHouseTrim;
                    tb.AddFacePlate(origin, rot, localPos + new Vector3(s * 0.065f, 0f, 0f), ww + pad * 2f, wh + pad * 2f, faceDir);
                    winB.AddFacePlate(origin, rot, localPos + new Vector3(s * 0.105f, 0f, 0f), ww, wh, faceDir);
                }
            }

            void EmitHouse(Vector3 pos, Quaternion rot, float w, float h, float d, int idx, int arch, bool farRow)
            {
                BackdropHouseCount++;
                BatchMesh wb = farRow ? townFar : townRecv;
                BatchMesh rb = townFar;
                BatchMesh tb = farRow ? townFar : townRecv;
                Color32 wallCol = farRow ? ColWallFar[idx % ColWallFar.Length] : ColWallNear[idx % ColWallNear.Length];
                Color32 roofCol = farRow ? ColRoofFar[idx % ColRoofFar.Length] : ColRoofNear[idx % ColRoofNear.Length];
                Color32 awnCol  = ColAwning[idx % ColAwning.Length];

                // 1) Grounded stone plinth + main architectural wall volume
                float plinthH = farRow ? 0.55f : 0.72f;
                tb.CurCol = ColHousePlinth;
                tb.AddBox(pos, rot, new Vector3(0f, plinthH * 0.5f, 0f), new Vector3(w + 0.24f, plinthH, d + 0.24f));
                wb.CurCol = wallCol;
                wb.AddBox(pos, rot, new Vector3(0f, plinthH + (h - plinthH) * 0.5f, 0f), new Vector3(w, h - plinthH, d));

                // 2) Roof silhouette & architectural crown by archetype (6 distinct low-poly styles)
                if (arch == 0) // Classic Gabled Townhouse + chimney
                {
                    float ridgeH = Mathf.Clamp(d * 0.34f, 1.9f, 3.2f);
                    rb.CurCol = roofCol;
                    rb.AddGableRoof(wb, wallCol, pos, rot, h, w, d, ridgeH);
                    tb.CurCol = ColHousePlinth;
                    tb.AddBox(pos, rot, new Vector3(w * 0.27f, h + ridgeH * 0.65f, d * 0.14f), new Vector3(0.95f, 1.8f, 0.95f));
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(w * 0.27f, h + ridgeH * 0.65f + 0.95f, d * 0.14f), new Vector3(1.16f, 0.20f, 1.16f), true);
                }
                else if (arch == 1) // Hipped Villa Cottage
                {
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(0f, h + 0.18f, 0f), new Vector3(w + 0.68f, 0.36f, d + 0.68f), true);
                    float rh = Mathf.Clamp(Mathf.Min(w, d) * 0.34f, 1.8f, 3.0f);
                    rb.CurCol = roofCol;
                    rb.AddFrustumRoof(pos, rot, h + 0.34f, w + 0.45f, d + 0.45f, rh, 0.48f, 0.08f);
                }
                else if (arch == 2) // Mansard City Apartment with dormers & belt course
                {
                    tb.CurCol = ColHouseTrim;
                    if (h > 5.8f)
                        tb.AddBox(pos, rot, new Vector3(0f, h * 0.48f, 0f), new Vector3(w + 0.28f, 0.26f, d + 0.28f), true);
                    tb.AddBox(pos, rot, new Vector3(0f, h + 0.20f, 0f), new Vector3(w + 0.62f, 0.40f, d + 0.62f), true);
                    float mh = Mathf.Clamp(h * 0.24f, 1.7f, 2.6f);
                    rb.CurCol = roofCol;
                    rb.AddFrustumRoof(pos, rot, h + 0.38f, w + 0.24f, d + 0.24f, mh, 0.72f, 0.70f);
                    // Front dormer windows breaking the mansard slope
                    int dormN = w > 8.6f ? 3 : 2;
                    for (int di = 0; di < dormN; di++)
                    {
                        float dx = dormN == 2 ? (di == 0 ? -w * 0.22f : w * 0.22f) : (di - 1) * (w * 0.27f);
                        float dy = h + 0.38f + mh * 0.46f;
                        float dz = -d * 0.46f;
                        tb.CurCol = ColHouseTrim;
                        tb.AddBox(pos, rot, new Vector3(dx, dy, dz), new Vector3(1.18f, 1.15f, 0.75f), true);
                        winB.AddFacePlate(pos, rot, new Vector3(dx, dy, dz - 0.40f), 0.84f, 0.80f, 0);
                        rb.CurCol = roofCol;
                        rb.AddBox(pos, rot, new Vector3(dx, dy + 0.66f, dz - 0.04f), new Vector3(1.36f, 0.22f, 0.92f), true);
                    }
                }
                else if (arch == 3) // Corner Shopfront / Cafe with balcony + gable roof
                {
                    float ridgeH = Mathf.Clamp(d * 0.30f, 1.7f, 2.8f);
                    rb.CurCol = roofCol;
                    rb.AddGableRoof(wb, wallCol, pos, rot, h, w, d, ridgeH);
                    if (h > 5.6f)
                    {
                        float by = 3.15f;
                        tb.CurCol = ColHouseTrim;
                        tb.AddBox(pos, rot, new Vector3(0f, by, -d * 0.5f - 0.48f), new Vector3(w * 0.78f, 0.22f, 0.96f), false);
                        tb.AddBox(pos, rot, new Vector3(0f, by + 0.52f, -d * 0.5f - 0.88f), new Vector3(w * 0.78f, 0.14f, 0.14f), true);
                        tb.AddBox(pos, rot, new Vector3(-w * 0.36f, by + 0.28f, -d * 0.5f - 0.88f), new Vector3(0.14f, 0.46f, 0.14f), true);
                        tb.AddBox(pos, rot, new Vector3( w * 0.36f, by + 0.28f, -d * 0.5f - 0.88f), new Vector3(0.14f, 0.46f, 0.14f), true);
                    }
                }
                else if (arch == 4) // Modern Terraced Mid-Rise with parapet & rooftop penthouse
                {
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(0f, h + 0.24f, 0f), new Vector3(w + 0.48f, 0.48f, d + 0.48f), true);
                    rb.CurCol = roofCol;
                    rb.AddBox(pos, rot, new Vector3(0f, h + 0.54f, 0f), new Vector3(w * 0.88f, 0.22f, d * 0.86f), true);
                    // Clean mechanical penthouse / rooftop terrace room
                    wb.CurCol = wallCol;
                    wb.AddBox(pos, rot, new Vector3(-w * 0.14f, h + 1.32f, d * 0.08f), new Vector3(w * 0.44f, 1.48f, d * 0.44f));
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(-w * 0.14f, h + 2.12f, d * 0.08f), new Vector3(w * 0.48f, 0.22f, d * 0.48f), true);
                    // Horizontal architectural floor bands
                    if (h > 6.8f)
                    {
                        for (float fy = 3.2f; fy < h - 1.6f; fy += 3.0f)
                            tb.AddBox(pos, rot, new Vector3(0f, fy, 0f), new Vector3(w + 0.24f, 0.20f, d + 0.24f), true);
                    }
                }
                else // Archetype 5: Mediterranean Sunlit House (low terracotta hip + terrace)
                {
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(0f, h + 0.16f, 0f), new Vector3(w + 0.72f, 0.32f, d + 0.72f), true);
                    rb.CurCol = roofCol;
                    rb.AddFrustumRoof(pos, rot, h + 0.30f, w + 0.54f, d + 0.54f, Mathf.Clamp(d * 0.24f, 1.4f, 2.2f), 0.56f, 0.22f);
                    if (h > 5.4f)
                    {
                        tb.CurCol = ColHouseTrim;
                        tb.AddBox(pos, rot, new Vector3(0f, 3.05f, 0f), new Vector3(w + 0.30f, 0.22f, d + 0.30f), true);
                    }
                }

                // 3) Ground-floor doorway / shopfront + colorful awning on Row 1 & Row 2 (adds real neighborhood life!)
                bool hasGroundDoor = !farRow || (h >= 7.0f && (idx % 2 == 0));
                float startWinY = 1.90f;
                if (hasGroundDoor)
                {
                    float doorW = arch == 3 ? 1.55f : 1.35f;
                    float doorH = 2.15f;
                    float doorX = (arch == 3) ? -w * 0.22f : 0f;
                    tb.CurCol = ColHouseTrim;
                    tb.AddFacePlate(pos, rot, new Vector3(doorX, plinthH + doorH * 0.5f, -d * 0.5f - 0.06f), doorW + 0.32f, doorH + 0.22f, 0);
                    tb.CurCol = ColHouseDoor;
                    tb.AddFacePlate(pos, rot, new Vector3(doorX, plinthH + doorH * 0.5f, -d * 0.5f - 0.10f), doorW, doorH, 0);
                    // Cheerful colored entry awning or cafe canopy flush on the front facade (-Z)
                    float awnW = (arch == 3) ? w * 0.84f : doorW + 1.05f;
                    float awnX = (arch == 3) ? 0f : doorX;
                    Vector3 awnBase = pos + rot * new Vector3(awnX, 0f, -d * 0.5f - 0.46f);
                    tb.CurCol = awnCol;
                    tb.AddFrustumRoof(awnBase, rot, plinthH + doorH + 0.06f, awnW, 0.96f, 0.38f, 0.96f, 0.25f);
                    tb.CurCol = ColHouseTrim;
                    tb.AddBox(pos, rot, new Vector3(awnX, plinthH + doorH + 0.02f, -d * 0.5f - 0.92f), new Vector3(awnW + 0.06f, 0.14f, 0.08f), true);

                    if (arch == 3)
                    {
                        EmitFramedWindow(tb, pos, rot, new Vector3(w * 0.18f, plinthH + 1.25f, -d * 0.5f), Mathf.Min(2.4f, w * 0.36f), 1.65f, 0, false, farRow);
                    }
                    else if (w >= 7.2f)
                    {
                        EmitFramedWindow(tb, pos, rot, new Vector3(-w * 0.31f, plinthH + 1.28f, -d * 0.5f), 1.05f, 1.32f, 0, arch == 1 || arch == 5, farRow);
                        EmitFramedWindow(tb, pos, rot, new Vector3( w * 0.31f, plinthH + 1.28f, -d * 0.5f), 1.05f, 1.32f, 0, arch == 1 || arch == 5, farRow);
                    }
                    startWinY = plinthH + doorH + 1.48f;
                }

                // 4) Upper-floor framed reflective windows on FRONT (-Z) & BOTH SIDES (+/-X, never blank walls!)
                int cols = w >= 10.2f ? 4 : (w >= 7.6f ? 3 : 2);
                float floorStep = farRow ? 2.85f : 2.55f;
                float winW = farRow ? 1.15f : 1.05f;
                float winH = farRow ? 1.38f : 1.30f;
                bool useShutters = !farRow && (arch == 1 || arch == 5);
                for (float wy = startWinY; wy <= h - 1.15f; wy += floorStep)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        float t = cols == 1 ? 0f : (c / (float)(cols - 1) - 0.5f);
                        float wx = t * (w - (useShutters ? 2.6f : 2.1f));
                        EmitFramedWindow(tb, pos, rot, new Vector3(wx, wy, -d * 0.5f), winW, winH, 0, useShutters, farRow);
                    }
                }
                // Side facade windows (visible at 45 deg & during camera rotation)
                int sideCols = d >= 7.4f ? 2 : 1;
                for (float wy = Mathf.Max(2.1f, startWinY - (hasGroundDoor ? 0f : 0.2f)); wy <= h - 1.2f; wy += floorStep)
                {
                    for (int c = 0; c < sideCols; c++)
                    {
                        float wz = sideCols == 1 ? 0f : (c == 0 ? -d * 0.23f : d * 0.23f);
                        EmitFramedWindow(tb, pos, rot, new Vector3(-w * 0.5f, wy, wz), 0.95f, 1.20f, -1, false, farRow);
                        EmitFramedWindow(tb, pos, rot, new Vector3( w * 0.5f, wy, wz), 0.95f, 1.20f, +1, false, farRow);
                    }
                }
            }

            // Row 1: Charming detailed neighborhood streetfront behind back fence (leaves clean park pocket behind center hero)
            float vHouses1 = vTrees + 13.5f;
            float houseInnerU = Mathf.Max(15.5f, lotR * 0.78f);
            int[] row1Arch = { 3, 0, 1, 5, 2 };
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 5; k++)
                {
                    float hu = side * (houseInnerU + k * 13.4f + nextF(-1.2f, 1.5f));
                    float hv = vHouses1 + nextF(-1.8f, 4.2f);
                    float hw = nextF(6.8f, 9.4f);
                    float hh = nextF(5.8f, 8.8f);
                    float hd = nextF(6.0f, 7.8f);
                    int idx = (side < 0 ? 0 : 5) + k;
                    EmitHouse(toWorld(hu, hv), roadRot, hw, hh, hd, idx, row1Arch[(k + (side > 0 ? 2 : 0)) % row1Arch.Length], false);
                }
            }

            // Row 2: Midground town blocks (2-3 storey mansards, gabled homes, cafes, terraced mid-rises)
            float vHouses2 = vTrees + 34.5f;
            float[] row2Us = { -76f, -60f, -45f, -31f, -18f, 18f, 31f, 45f, 60f, 76f };
            int[] row2Arch = { 2, 4, 0, 3, 1, 5 };
            for (int k = 0; k < row2Us.Length; k++)
            {
                float hu = row2Us[k] + nextF(-1.6f, 1.6f);
                float hv = vHouses2 + nextF(-2.8f, 5.0f);
                float hw = nextF(7.6f, 10.6f);
                float hh = nextF(7.2f, 11.2f);
                float hd = nextF(6.4f, 8.2f);
                EmitHouse(toWorld(hu, hv), roadRot, hw, hh, hd, 10 + k, row2Arch[k % row2Arch.Length], false);
            }

            // Row 3: Full-width pastel mid-rise town layer (center kept modestly lower so hero tower silhouettes stay crisp!)
            float vHouses3 = vTrees + 59.0f;
            float[] row3Us = { -98f, -81f, -65f, -49f, -34f, -19f, -5f, 9f, 24f, 39f, 55f, 71f, 87f, 103f };
            int[] row3Arch = { 4, 2, 1, 0, 4, 5 };
            for (int k = 0; k < row3Us.Length; k++)
            {
                float hu = row3Us[k] + nextF(-2.0f, 2.0f);
                float hv = vHouses3 + nextF(-3.5f, 6.0f);
                bool centerSpan = Mathf.Abs(hu) < 22f;
                float hw = nextF(8.6f, 11.8f);
                float hh = centerSpan ? nextF(7.2f, 9.6f) : nextF(9.2f, 13.8f);
                float hd = nextF(7.0f, 9.0f);
                EmitHouse(toWorld(hu, hv), roadRot, hw, hh, hd, 20 + k, row3Arch[k % row3Arch.Length], true);
            }

            // Row 4: Soft atmospheric far town belt bridging directly into the misty park groves & distant skyline
            float vHouses4 = vTrees + 91.0f;
            float[] row4Us = { -126f, -106f, -86f, -66f, -46f, -26f, -7f, 12f, 31f, 51f, 71f, 91f, 111f, 130f };
            int[] row4Arch = { 4, 2, 4, 1, 2, 0 };
            for (int k = 0; k < row4Us.Length; k++)
            {
                float hu = row4Us[k] + nextF(-2.8f, 2.8f);
                float hv = vHouses4 + nextF(-4.5f, 7.5f);
                bool centerSpan = Mathf.Abs(hu) < 26f;
                float hw = nextF(10.0f, 14.0f);
                float hh = centerSpan ? nextF(9.0f, 12.2f) : nextF(11.5f, 16.5f);
                float hd = nextF(8.0f, 10.0f);
                EmitHouse(toWorld(hu, hv), roadRot, hw, hh, hd, 34 + k, row4Arch[k % row4Arch.Length], true);
            }

            // U-190: Complete 360-deg city neighborhood on the remaining 3 sectors (+right, -fwd, -right)
            //        All houses face inward toward the lot, stay clear of the 4-way road grid and the opening +fwd block,
            //        preserve a clean central park corridor on Rows 1-2 so camera orbit at D=40..95 m is never occluded,
            //        and batch into the exact same CityTownFarBatch + CityWinBatch (+0 draw calls, 0 shadow casters).
            Vector3[] secRs = { -fwd, -right,  fwd };
            Vector3[] secFs = { right, -fwd, -right };
            float vTreesSide = vRoadSide + roadW * 0.5f + 5.5f;
            int[] secArch1 = { 3, 0, 1, 5, 2 };
            int[] secArch2 = { 2, 4, 0, 1, 5, 3 };
            int[] secArch3 = { 4, 2, 1, 0, 5, 4 };
            int[] secArch4 = { 4, 2, 4, 1, 0, 2 };

            for (int sec = 0; sec < 3; sec++)
            {
                Vector3 sR = secRs[sec], sF = secFs[sec];
                Quaternion sRot = Quaternion.LookRotation(sF, Vector3.up);
                int baseIdx = 48 + sec * 24;

                bool CanPlaceSideHouse(float su, float sv, float hw, float hd, out Vector3 wp)
                {
                    wp = sR * su + sF * sv;
                    // Strictly partition into non-overlapping 90-deg quadrants so adjacent sectors never overlap at 45-deg diagonals
                    if (Mathf.Abs(su) > sv * 0.94f) return false;
                    // Never overlap the original +fwd neighborhood rows
                    float vFwd = Vector3.Dot(wp, fwd);
                    float uFwd = Vector3.Dot(wp, right);
                    if (vFwd > vTrees + 6.0f && Mathf.Abs(uFwd) < 134.0f) return false;
                    // Never sit on any road or sidewalk strip
                    float rad = Mathf.Max(hw, hd) * 0.5f + 3.4f;
                    if (isOnRoadCorridor(wp, rad)) return false;
                    return true;
                }

                // Side Row 1 (flanking streetfront outside the foreground camera pocket, matching +fwd Row 1 so no roofs intrude into bottom foreground)
                float sv1 = vTreesSide + 13.5f;
                float[] sRow1Us = { -(vRoadSide + 25.5f), -(vRoadSide + 12.0f), (vRoadSide + 12.0f), (vRoadSide + 25.5f) };
                for (int k = 0; k < sRow1Us.Length; k++)
                {
                    float su = sRow1Us[k] + nextF(-1.1f, 1.1f);
                    float sv = sv1 + nextF(-1.5f, 3.8f);
                    float hw = nextF(7.0f, 9.2f), hh = nextF(5.8f, 8.4f), hd = nextF(6.0f, 7.4f);
                    if (CanPlaceSideHouse(su, sv, hw, hd, out Vector3 wp))
                        EmitHouse(wp, sRot, hw, hh, hd, baseIdx + k, secArch1[(k + sec) % secArch1.Length], true);
                }

                // Side Row 2 (midground blocks across center + outer flanking blocks)
                float sv2 = vTreesSide + 34.5f;
                float[] sRow2Us = { -66f, -52f, -39f, -11.5f, 11.5f, 39f, 52f, 66f };
                for (int k = 0; k < sRow2Us.Length; k++)
                {
                    float su = sRow2Us[k] + nextF(-1.5f, 1.5f);
                    float sv = sv2 + nextF(-2.4f, 4.6f);
                    bool centerSpan = Mathf.Abs(su) < 18f;
                    float hw = centerSpan ? nextF(7.4f, 9.2f) : nextF(7.8f, 10.4f);
                    float hh = centerSpan ? nextF(6.8f, 9.0f) : nextF(7.2f, 10.6f);
                    float hd = nextF(6.4f, 8.0f);
                    if (CanPlaceSideHouse(su, sv, hw, hd, out Vector3 wp))
                        EmitHouse(wp, sRot, hw, hh, hd, baseIdx + 6 + k, secArch2[(k + sec) % secArch2.Length], true);
                }

                // Side Row 3 (continuous pastel mid-rise across the full sector width including center!)
                float sv3 = vTreesSide + 59.0f;
                float[] sRow3Us = { -78f, -60f, -42f, -24f, -8f, 8f, 24f, 42f, 60f, 78f };
                for (int k = 0; k < sRow3Us.Length; k++)
                {
                    float su = sRow3Us[k] + nextF(-2.0f, 2.0f);
                    float sv = sv3 + nextF(-3.0f, 5.5f);
                    bool centerSpan = Mathf.Abs(su) < 22f;
                    float hw = nextF(8.6f, 11.6f);
                    float hh = centerSpan ? nextF(7.4f, 9.6f) : nextF(9.0f, 13.0f);
                    float hd = nextF(7.0f, 8.8f);
                    if (CanPlaceSideHouse(su, sv, hw, hd, out Vector3 wp))
                        EmitHouse(wp, sRot, hw, hh, hd, baseIdx + 12 + k, secArch3[(k + sec) % secArch3.Length], true);
                }

                // Side Row 4 (atmospheric far skyline belt bridging directly into HorizonMeadowRing & SkylineBand)
                float sv4 = vTreesSide + 91.0f;
                float[] sRow4Us = { -102f, -80f, -58f, -36f, -16f, 6f, 26f, 48f, 70f, 92f };
                for (int k = 0; k < sRow4Us.Length; k++)
                {
                    float su = sRow4Us[k] + nextF(-2.6f, 2.6f);
                    float sv = sv4 + nextF(-4.0f, 7.0f);
                    bool centerSpan = Mathf.Abs(su) < 24f;
                    float hw = nextF(10.0f, 13.6f);
                    float hh = centerSpan ? nextF(9.0f, 11.8f) : nextF(11.2f, 15.8f);
                    float hd = nextF(7.8f, 9.6f);
                    if (CanPlaceSideHouse(su, sv, hw, hd, out Vector3 wp))
                        EmitHouse(wp, sRot, hw, hh, hd, baseIdx + 22 + k, secArch4[(k + sec) % secArch4.Length], true);
                }
            }

            // Commit 3 batched meshes total (2 sharing matBackdropVC + 1 matHouseWin; 0 backdrop shadow casters!)
            void FlushBatch(BatchMesh bm, string name, Material mat, bool cast, bool recv, bool withColors)
            {
                var mesh = bm.ToMesh(name, withColors);
                if (mesh == null) return;
                ownedMeshes.Add(mesh);
                AddMesh(name, mesh, Vector3.zero, Vector3.one, mat, cast, recv);
            }

            FlushBatch(townRecv, "CityTownRecvBatch", matBackdropVC, false, true,  true);
            FlushBatch(townFar,  "CityTownFarBatch",  matBackdropVC, false, false, true);
            FlushBatch(winB,     "CityWinBatch",      matHouseWin,   false, false, false);
        }

        Mesh BuildHorizonMeadowRing(float innerR, float outerR, float y, int segs)
        {
            // U-308 (LEAD-5): Far outer-rim grass skirt beyond Row 4 so the city neighborhood stays vivid & fog-free
            float[] rs = { innerR, Mathf.Lerp(innerR, outerR, 0.30f), Mathf.Lerp(innerR, outerR, 0.65f), outerR };
            Color[] cs =
            {
                new Color(0.46f, 0.72f, 0.38f, 0.00f),
                new Color(0.48f, 0.73f, 0.41f, 0.24f),
                new Color(0.52f, 0.76f, 0.47f, 0.52f),
                new Color(0.62f, 0.82f, 0.60f, 0.76f),
            };
            int rings = rs.Length;
            var verts = new Vector3[rings * (segs + 1)];
            var cols = new Color[verts.Length];
            var tris = new int[(rings - 1) * segs * 6];
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s <= segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    int idx = r * (segs + 1) + s;
                    verts[idx] = new Vector3(Mathf.Sin(a) * rs[r], y, Mathf.Cos(a) * rs[r]);
                    cols[idx] = cs[r];
                }
            }
            int ti = 0;
            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int i0 = r * (segs + 1) + s;
                    int i1 = i0 + 1;
                    int i2 = (r + 1) * (segs + 1) + s;
                    int i3 = i2 + 1;
                    tris[ti++] = i0; tris[ti++] = i2; tris[ti++] = i1;
                    tris[ti++] = i1; tris[ti++] = i2; tris[ti++] = i3;
                }
            }
            var m = new Mesh { name = "HorizonMeadowRingMesh" };
            m.vertices = verts;
            m.colors = cols;
            m.triangles = tris;
            m.RecalculateBounds();
            ownedMeshes.Add(m);
            return m;
        }

        // U-43 / U-75: Architectural material & color polish for L1-18 + parent material map for seamless fragment matching (L1-36)
        void SkinLevelMaterials(Sim sim)
        {
            ClearLevelRoofVisuals();
            ClearFragmentVisuals();
            activeSim = sim;
            blockMatByData.Clear();
            blockShellColorByData.Clear();
            blockFragSpec.Clear();
            instancedDecorColor.Clear();
            layer7CrackApplied.Clear();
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
            bool isTerminusHotel = slot == 16 && lvlName.IndexOf("Terminus", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isBreweryYard = slot == 17 && lvlName.IndexOf("Brewery", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isGateKeep = slot == 18 && lvlName.IndexOf("Gate", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isGranaryWharf = slot == 19 && lvlName.IndexOf("Granary", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTwinSpireMinster = slot == 20 && lvlName.IndexOf("Minster", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isPilotisTower = slot == 21 && lvlName.IndexOf("Pilotis", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isShellHall = slot == 22 && lvlName.IndexOf("Shell", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTealCurtain = slot == 23 && lvlName.IndexOf("Teal", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isCivicSteps = slot == 24 && lvlName.IndexOf("Civic", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTramDepot = slot == 25 && lvlName.IndexOf("Tram", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isHarbourControl = slot == 26 && lvlName.IndexOf("Harbour", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isCrownExchange = slot == 27 && lvlName.IndexOf("Crown", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTankFarm = slot == 28 && lvlName.IndexOf("Tank", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isCarParkTower = slot == 29 && lvlName.IndexOf("Car Park", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isLiftBridge = slot == 30 && lvlName.IndexOf("Lift", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isStarDome = slot == 31 && lvlName.IndexOf("Star Dome", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTheBullet = slot == 32 && lvlName.IndexOf("Bullet", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isShellHall33 = slot == 33 && lvlName.IndexOf("Shell", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isRivetDepot = slot == 34 && lvlName.IndexOf("Rivet", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isGrandStage = slot == 35 && lvlName.IndexOf("Grand Stage", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isHarbourCrane = slot == 36 && lvlName.IndexOf("Harbour Crane", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isOfficeRow = slot == 37 && lvlName.IndexOf("Office Row", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isBracedTower = slot == 38 && lvlName.IndexOf("Braced", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isBlockParty = slot == 39 && lvlName.IndexOf("Block Party", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isTwinStage = slot == 40 && lvlName.IndexOf("Twin Stage", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isHarbourHall = slot == 41 && lvlName.IndexOf("Harbour Hall", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isBackCourt = slot == 42 && lvlName.IndexOf("Back Court", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isFuelYard = slot == 43 && lvlName.IndexOf("Fuel Yard", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isArcadeFront = slot == 44 && lvlName.IndexOf("Arcade Front", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isGlassKeep = slot == 45 && lvlName.IndexOf("Glass Keep", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isNightMarket = slot == 46 && lvlName.IndexOf("Night Market", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isCrownTower = slot == 47 && lvlName.IndexOf("Crown Tower", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isSpiralRow = slot == 49 && lvlName.IndexOf("Spiral Row", System.StringComparison.OrdinalIgnoreCase) >= 0;
            bool isLanternStreet = slot == 51 && lvlName.IndexOf("Lantern Street", System.StringComparison.OrdinalIgnoreCase) >= 0;
            if (isShellHall33) PrepareL33RoofMaterials();

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.mr == null || m.def == null) continue;
                string k = m.def.key ?? "";
                if (isLeaningBell && m.def.hide && k == "g7uBkCore")
                {
                    // Keep m.mr.enabled false (intact core hidden), but assign ivory limestone material so shattered frags/debris match the tower shell
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE4, 0xDC, 0xCA), 0.92f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xE8, 0xDD), 0.08f, Hex32(0xEE, 0xE8, 0xDD), -1f, 0.04f, "tx-stone", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xDA, 0xCC), 0.08f, Hex32(0xE2, 0xDA, 0xCC), -1f, 0.04f, "tx-stone", 0.92f);
                    }
                }
                else if (isMillChimneys && m.def.hide && k == "g7uChCore")
                {
                    // U-346: muted kiln terracotta brick (desat 0.80 eliminates neon red clipping while keeping warm brick texture)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xBC, 0x58, 0x3E), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0x9A, 0x84), 0.10f, Hex32(0xC4, 0x5E, 0x44), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x84, 0x71), 0.10f, Hex32(0xA4, 0x49, 0x34), -1f, 0.04f, "tx-brick", 0.82f);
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
                    // U-346: L8 Star Fort corner round towers (A/B/C/D): kiln terracotta brick drums (desat 0.80, no neon red), slate-blue turret cones (#4A5C6E/#374656) for crisp roof/wall separation, ivory stone parapet & crimson banners
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xC2, 0x60, 0x46), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xA9, 0x93), 0.09f, Hex32(0xC8, 0x66, 0x4A), -1f, 0.04f, "tx-brick", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0xAA, 0x4F, 0x38), -1f, 0.04f, "tx-brick", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDC), 0.09f, Hex32(0xEC, 0xE4, 0xD3), -1f, 0.04f, "tx-stone", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA3, 0xB6), 0.09f, Hex32(0x4A, 0x5C, 0x6E), -1f, 0.06f, "tx-stone", 0.86f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x93, 0xA6), 0.09f, Hex32(0x37, 0x46, 0x56), -1f, 0.06f, "tx-stone", 0.86f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x80, 0x75), 0.09f, Hex32(0xD8, 0x34, 0x2A), -1f, 0.06f);
                    }
                }
                else if (isStarFort && m.def.hide && k == "g7uBkCore")
                {
                    // U-346: L8 Star Fort central keep (T, 45 m): kiln terracotta brick keep walls, slate-blue spire roof (#4A5C6E), ivory stone relief bands & crimson banner
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xB8, 0x56, 0x3E), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xA9, 0x93), 0.09f, Hex32(0xC0, 0x5D, 0x42), -1f, 0.04f, "tx-brick", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0xA0, 0x49, 0x34), -1f, 0.04f, "tx-brick", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDC), 0.09f, Hex32(0xED, 0xE5, 0xD4), -1f, 0.04f, "tx-stone", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA3, 0xB6), 0.09f, Hex32(0x4A, 0x5C, 0x6E), -1f, 0.06f, "tx-stone", 0.86f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x80, 0x75), 0.09f, Hex32(0xD8, 0x34, 0x2A), -1f, 0.06f);
                    }
                }
                else if (isWedgeTower && m.def.hide && k == "g7uWgCore")
                {
                    // U-346: L9 Wedge Tower shaft (floors 2-9): muted kiln terracotta brick (desat 0.80)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xC2, 0x60, 0x46), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0x9D, 0x87), 0.08f, Hex32(0xC6, 0x64, 0x48), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.08f, Hex32(0x52, 0x7E, 0x9B), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0xE0, 0xCF), 0.08f, Hex32(0xE6, 0xDD, 0xC9), -1f, 0.04f, "tx-stone", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF0, 0xE4), 0.08f, Hex32(0xF2, 0xEB, 0xDC), -1f, 0.04f, "tx-stone", 0.92f);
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
                    // U-346: L10 Twin Bridge twin towers (T/U, 45 m): muted kiln terracotta brick (desat 0.80) + slate-blue glass & matte slate spires
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xBC, 0x5A, 0x42), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.06f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.06f, Hex32(0x3A, 0x46, 0x56), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0x9A, 0x83), 0.06f, Hex32(0xC2, 0x60, 0x46), -1f, 0.04f, "tx-brick", 0.82f);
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
                    // U-205 (Khai 22/12): L11 Clock Spire recolored to heritage slate-blue stone + cream limestone pilasters (clearly distinct from red-brick L9/L10, 0 physics change)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0x7B, 0x90, 0xA6), 0.94f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0x6E, 0x87, 0x9E), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x35, 0x55, 0x73), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xF2, 0xEB, 0xD8), -1f, 0.04f);
                    }
                }
                else if (isClockSpire && m.def.hide && k == "g7uCsHead")
                {
                    // U-205 / U-324: L11 Clock Spire cream limestone clock room + oxidized verdigris green copper spire/pinnacles; hidden 8.6x9.6 ceiling plate & 4.3m clock backing discs use cornice limestone so debris never flashes yellow-orange
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEB, 0xE3, 0xD0), 0.94f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.06f, Hex32(0x46, 0xA4, 0x86), -1f, 0.08f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.06f, Hex32(0x34, 0x85, 0x6B), -1f, 0.08f);
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xDA, 0xD0, 0xBA), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD8, 0xA8, 0x38), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.06f, Hex32(0x25, 0x32, 0x48), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xEC, 0xE3, 0xCE), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xF5, 0xEF, 0xE0), -1f, 0.04f);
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
                else if (isTieredPagoda && m.def.hide && k == "g7uShinPg")
                {
                    // U-206 / U-43: L12 Tiered Pagoda side pavilions (H & B, 8 pagoda-style curved roofs): deep crimson tile core for shattered debris + retint ribs/slopes/vermilion posts/timber/cream clerestory/gold finials to match central pagoda P
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xA6, 0x34, 0x2C), 0.95f, 0.54f, 0.02f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x9A, 0xA9), 0.06f, Hex32(0x7E, 0x26, 0x20), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0x7D, 0x73), 0.06f, Hex32(0xA6, 0x34, 0x2C), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x6C, 0x63), 0.06f, Hex32(0x84, 0x29, 0x22), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x76, 0x69), 0.06f, Hex32(0xB6, 0x3A, 0x30), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x71, 0x66), 0.06f, Hex32(0x3A, 0x2A, 0x22), -1f, 0.03f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xED, 0xE4, 0xD2), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x7D), 0.06f, Hex32(0xD8, 0xA9, 0x3E), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD2, 0xA2, 0x3C), -1f, 0.18f);
                    }
                }
                else if (isDecoSteps && m.def.hide && (k == "g7uDcCore" || k == "g7uDcCoreL"))
                {
                    // L13 Deco Steps 3 stepped Art Deco towers (A/B/C): 3 distinct early-20th-century brick tones for shattered debris + deep vertical glass strips, spandrels, cream limestone courses & sunburst gold crown
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (bid == "A")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xBC, 0x72, 0x46), 0.82f);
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
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xCA, 0x8E, 0x52), 0.82f);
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
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xAC, 0x55, 0x38), 0.82f);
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
                    // U-324: L13 Deco Steps setback limestone ledges (6 slabs across A/B/C): top terrace plate uses slightly darker cream limestone (#DBD1BD) instead of bright gold so collapsed slabs never flash canary yellow
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEF, 0xE7, 0xD6), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xEA, 0xD1), 0.04f, Hex32(0xDB, 0xD1, 0xBD), -1f, 0.04f);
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
                        // U-324: hidden 13.5m dome base disc uses drum cream limestone (#D8C6A2); tiny spire finial keeps gold
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xED, 0xD8, 0x91), 0.06f, Hex32(0xD8, 0xC6, 0xA2), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xD8, 0x91), 0.06f, Hex32(0xD8, 0xA6, 0x38), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEA), 0.04f, Hex32(0xE6, 0xDA, 0xC0), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF7), 0.04f, Hex32(0xF7, 0xF1, 0xE3), -1f, 0.04f);
                    }
                }
                else if (isFireHall && m.def.hide && k == "g7uFhCore")
                {
                    // U-346: L15 Fire Hall brick hose-drying tower (T): heritage firehouse crimson-terracotta (desat 0.80, no neon red clipping)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xAE, 0x46, 0x38), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x8B, 0x7A), 0.06f, Hex32(0xB8, 0x4C, 0x3C), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x7C, 0x6C), 0.06f, Hex32(0x90, 0x37, 0x2C), -1f, 0.04f, "tx-brick", 0.82f);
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
                else if (isTerminusHotel && m.def.hide && k == "g7uCsCore")
                {
                    // U-324: L16 Terminus Hotel shaft (T, 64 cores): inner kd=0 cores match outer crimson brick (#C65240, desat 0.82) + crimson-terracotta facade, reflective slate glass & cream limestone pilasters
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xC6, 0x52, 0x40), 0.82f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xD4, 0x5A, 0x46), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                    }
                }
                else if (isTerminusHotel && m.def.hide && k == "g7uCsHead")
                {
                    // U-324: L16 Terminus Hotel clock room & slate mansard roof: hidden 8.6x9.6 ceiling plate & 4.3m clock backing discs use cornice cream limestone (#D8CEB8) so inner g7uCsHead cores never turn yellow-orange
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEB, 0xE2, 0xCE), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x46, 0x54, 0x66), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.05f, Hex32(0x34, 0x40, 0x50), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.05f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD8, 0xCE, 0xB8), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD4, 0xA4, 0x3A), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.05f, Hex32(0x2F, 0x36, 0x42), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.04f, Hex32(0xE2, 0xD8, 0xC4), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.04f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                    }
                }
                else if (isBreweryYard && m.def.hide && k == "g7uCsCore")
                {
                    // U-346: L17 Brewery Yard brewhouse brick shaft (T): warm Victorian brown-terracotta brick (desat 0.82, zero neon red clipping)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xA6, 0x4B, 0x38), 0.82f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xB2, 0x52, 0x3C), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEB, 0xD9, 0xB2), -1f, 0.04f);
                    }
                }
                else if (isBreweryYard && m.def.hide && k == "g7uCsHead")
                {
                    // L17 Brewery Yard heavy verdigris copper cupola & clock room (T, 16 cores): warm cream stone debris + matte aged copper patina (#3E826C/#4E947E, distinct from bright blue keep), burnished brass bezel/finial & dark charcoal clock hands
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE8, 0xD9, 0xB8), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0xB8, 0xAB), 0.06f, Hex32(0x3E, 0x82, 0x6C), -1f, 0.06f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xCE, 0xC2), 0.06f, Hex32(0x4E, 0x94, 0x7E), -1f, 0.08f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x8F, 0x78), 0.06f, Hex32(0x9E, 0x40, 0x2E), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xC8, 0x9B, 0x3C), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.05f, Hex32(0x34, 0x3A, 0x46), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.04f, Hex32(0xE4, 0xD2, 0xAA), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.04f, Hex32(0xEE, 0xDF, 0xBC), -1f, 0.04f);
                    }
                }
                else if (isGateKeep && m.def.hide && k == "g7uCsCore")
                {
                    // L18 Gate Keep (U-43, U18/2-ART.md): warm medieval grey ashlar stone shaft (#9B9385), cut limestone quoins (#CCC4B4) & deep slate lancet glass (#3A5B74)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0x9C, 0x94, 0x86), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0x9B, 0x93, 0x85), -1f, 0.04f, "tx-stone", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xCC, 0xC4, 0xB4), -1f, 0.04f);
                    }
                }
                else if (isGateKeep && m.def.hide && k == "g7uCsHead")
                {
                    // L18 Gate Keep turret & slate spire roof: warm ashlar stone crown, matte slate roof (#465466/#344050), bronze finials & Gothic rose oculus medallions (hide clock hands so it reads as fortress keep, not clock tower)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0x94, 0x8C, 0x7E), 0.90f);
                    if (m.go != null)
                    {
                        var headMrs = m.go.GetComponentsInChildren<MeshRenderer>(false);
                        Color handCol = Hex32(0x72, 0x65, 0x89);
                        for (int r = 0; r < headMrs.Length; r++)
                        {
                            var kr = headMrs[r];
                            if (kr == null || kr == m.mr || kr.sharedMaterial == null) continue;
                            Color c = kr.sharedMaterial.color;
                            float dist = Mathf.Abs(c.r - handCol.r) + Mathf.Abs(c.g - handCol.g) + Mathf.Abs(c.b - handCol.b);
                            if (dist <= 0.18f)
                            {
                                Vector3 ls = kr.transform.localScale;
                                float maxD = Mathf.Max(ls.x, Mathf.Max(ls.y, ls.z));
                                float minD = Mathf.Min(ls.x, Mathf.Min(ls.y, ls.z));
                                if (maxD >= 0.85f && minD <= 0.09f) kr.enabled = false;
                            }
                        }
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x46, 0x54, 0x66), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.05f, Hex32(0x34, 0x40, 0x50), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFE, 0xFC), 0.05f, Hex32(0x3B, 0x4D, 0x62), -1f, 0.12f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.05f, Hex32(0x2C, 0x35, 0x42), -1f, 0.05f);
                        // U-324: hidden 10.6x8.6 ceiling plate & 4.3m oculus backing discs use keep ashlar stone (#968E80) so no orange center square or yellow plate appears after collapse
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0x96, 0x8E, 0x80), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xC8, 0x94, 0x3C), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xA6, 0x9E, 0x90), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xC4, 0xBC, 0xAE), -1f, 0.04f);
                    }
                }
                else if (isGranaryWharf && m.def.hide && k == "g7uCsCore")
                {
                    // U-346: L19 Granary Wharf brick shaft: heritage harbor terracotta (desat 0.80, no neon red clipping)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xAE, 0x50, 0x3B), 0.80f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xB6, 0x55, 0x3E), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x7D, 0x63), 0.06f, Hex32(0x6E, 0x44, 0x27), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xB8, 0x9A, 0x7A), 0.06f, Hex32(0x8C, 0x5D, 0x38), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xE8, 0xDE, 0xC8), -1f, 0.04f);
                    }
                }
                else if (isGranaryWharf && m.def.hide && k == "g7uCsHead")
                {
                    // L19 Granary Wharf top hoist gable & timber pulley crane: warm terracotta-timber pitched roof (#8E4B32/#5E3322, removing raw grey slab), dark timber hoist doors (#6A4024), brass-gold pulley accent (#D9A84E) & forged iron crane (#3D424A)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xDF, 0xD4, 0xBE), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x8E, 0x4B, 0x32), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.05f, Hex32(0x5E, 0x33, 0x22), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x7F, 0x7A), 0.05f, Hex32(0x3D, 0x42, 0x4A), -1f, 0.08f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xBE, 0x5B, 0x44), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x7D, 0x63), 0.06f, Hex32(0x6A, 0x40, 0x24), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xB8, 0x9A, 0x7A), 0.06f, Hex32(0xC8, 0x92, 0x3E), -1f, 0.14f);
                        // U-324: hidden 8.6x9.6 ceiling plate uses cornice sandstone-cream (#D4C7AE)
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD4, 0xC7, 0xAE), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD9, 0xA8, 0x4E), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xE4, 0xD8, 0xC0), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xDB, 0xC2), 0.05f, Hex32(0xE4, 0xD8, 0xC0), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE1, 0xC2), 0.05f, Hex32(0xE8, 0xDC, 0xC4), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEA, 0xE0, 0xCC), -1f, 0.04f);
                    }
                }
                else if (isTwinSpireMinster && m.def.hide && k == "g7uCsCore")
                {
                    // L20 Twin Spire Minster BOSS (U-43, U20/2-ART.md): warm Gothic cream limestone twin tower shafts (#E4DAC6) + sculpted buttress depth (#D5C8B0) + stained cobalt/gold rose window (#2B507A / #E8B43C)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE4, 0xDA, 0xC6), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEE, 0xE4), 0.04f, Hex32(0xE7, 0xDE, 0xC9), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xEA, 0xE4, 0xD7), 0.04f, Hex32(0xD8, 0xCC, 0xB4), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.04f, Hex32(0xF0, 0xE8, 0xD6), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x84, 0xA1, 0xB6), 0.06f, Hex32(0x2B, 0x50, 0x7A), -1f, 0.20f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xDD, 0x94), 0.06f, Hex32(0xE8, 0xB4, 0x3C), -1f, 0.18f);
                    }
                }
                else if (isTwinSpireMinster && m.def.hide && k == "g7uCsHead")
                {
                    // L20 Twin Spire Minster belfries & 8-sided Gothic spires: matte dark slate spires & corner pinnacles (#465466/#364354), warm limestone belfry, crisp shadowed louvers (#4A4743) & gilded finials (#D4A446)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xDF, 0xD5, 0xC0), 0.90f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x46, 0x54, 0x66), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x8F, 0x9D), 0.05f, Hex32(0x36, 0x43, 0x54), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x7D, 0x78), 0.05f, Hex32(0x4A, 0x47, 0x43), -1f, 0.04f);
                        // U-324: hidden 7.6x8.6 ceiling plates on W1/W2 use Gothic limestone (#D4C9B4)
                        RetintKdFlatPlateMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD4, 0xC9, 0xB4), 3.5f, 0.35f, -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD4, 0xA4, 0x46), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEE, 0xE4), 0.04f, Hex32(0xE6, 0xDC, 0xC7), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xEA, 0xE4, 0xD7), 0.04f, Hex32(0xD6, 0xCA, 0xB2), -1f, 0.04f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.04f, Hex32(0xEE, 0xE6, 0xD4), -1f, 0.04f);
                    }
                }
                else if (isPilotisTower && m.def.hide && k == "g7uPtCore")
                {
                    // U-346: L21 Pilotis Tower: textured architectural concrete (tx-concrete + world UV on walls & fracture cores so broken pieces never look like flat beige boxes)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xC2, 0xBE, 0xB4), 0.88f, -1f, 0.04f, true);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x8E, 0xAF, 0xC4), 0.05f, Hex32(0x3D, 0x64, 0x82), -1f, 0.15f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE7, 0xE2), 0.04f, Hex32(0xC4, 0xBF, 0xB5), -1f, 0.04f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.04f, Hex32(0xDF, 0xD9, 0xCE), -1f, 0.04f, "tx-concrete", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.04f, Hex32(0xB3, 0xAE, 0xA4), -1f, 0.04f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBC), 0.04f, Hex32(0x85, 0x80, 0x76), -1f, 0.04f, "tx-concrete", 0.88f);
                    }
                }
                else if (isShellHall && m.def.hide && k == "g7uPtCore")
                {
                    // U-346: L22 Shell Hall hotel tower (T, 60 m): add purely visual non-colliding recessed concrete spandrel core inside each g7uPtCore block so trees NEVER show through inter-floor gaps!
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xD2, 0xCC, 0xC2), 0.88f, -1f, 0.04f, true);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x93, 0xAD, 0xBD), 0.05f, Hex32(0x46, 0x67, 0x7E), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD2, 0xCD), 0.04f, Hex32(0xCA, 0xC5, 0xBC), -1f, 0.04f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xEB, 0xE9, 0xE5), 0.04f, Hex32(0xE8, 0xE3, 0xDA), -1f, 0.04f, "tx-concrete", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF5, 0xF0), 0.04f, Hex32(0xF0, 0xEB, 0xE2), -1f, 0.04f, "tx-concrete", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF7, 0xF4), 0.04f, Hex32(0xF4, 0xEF, 0xE6), -1f, 0.04f, "tx-concrete", 0.90f);
                        if (m.go.transform.Find("u346_core_fill") == null && m.d != null)
                        {
                            var matSpandrel = GetSkinMat("tx-concrete", Hex32(0xD2, 0xCC, 0xC2), 0.88f, -1f, 0.04f, true);
                            Vector3 sz = new Vector3(Mathf.Max(0.4f, m.d.h.x * 2f - 0.12f), Mathf.Max(0.4f, m.d.h.y * 2f - 0.04f), Mathf.Max(0.4f, m.d.h.z * 2f - 0.12f));
                            AddRoofBox(m.go.transform, "u346_core_fill", Vector3.zero, sz, matSpandrel, true);
                        }
                    }
                }
                else if (isShellHall && m.def.hide && k == "g7uShCore")
                {
                    // L22 Shell Hall 3-sail concert hall (S, 20 m): luminous glazed ceramic white shells (#FAF7F0) + deep recessed harbor glass dome core (#3B5C73) + bright limestone debris core
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xF2, 0xEE, 0xE4), 0.92f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xFA, 0xF6), 0.04f, Hex32(0xFA, 0xF7, 0xF0), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF0, 0xEB), 0.04f, Hex32(0xEA, 0xE4, 0xD8), -1f, 0.05f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x84, 0xA2, 0xB3), 0.05f, Hex32(0x3B, 0x5C, 0x73), -1f, 0.18f);
                    }
                }
                else if (isTealCurtain && m.def.hide && k == "g7uPtCore")
                {
                    // L23 Teal Curtain 64 m glass tower (G, U-43, U23/2-ART.md): gleaming teal curtain-wall glass (#248A88 -> WindowGlass) + bright seafoam-silver mullions (#82D8D2) + crisp aluminum spandrels (#E6EEF4) + warm crown light truss
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x76, 0xA8, 0xA8), 0.45f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x73, 0xC3, 0xC2), 0.05f, Hex32(0x24, 0x8A, 0x88), -1f, 0.22f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xBA, 0xEB, 0xE7), 0.05f, Hex32(0x82, 0xD8, 0xD2), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xE6, 0xEE, 0xF4), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xF2, 0xD1), 0.05f, Hex32(0xFF, 0xEF, 0xA8), -1f, 0.22f);
                    }
                }
                else if (isCivicSteps && m.def.hide && k == "g7uPtCore")
                {
                    // L24 Civic Steps (HARD, U-43, U24/2-ART.md): monumental architectural concrete civic tower (C, 62 m) w/ heavy overhanging cornice + cooler steel-concrete rear office wings (O1/O2)
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (bid == "C")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xC5, 0xC8, 0xCC), 0.88f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0x88, 0x95, 0xA2), 0.05f, Hex32(0x3F, 0x55, 0x6B), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xE6, 0xE7), 0.04f, Hex32(0xC7, 0xC9, 0xCC), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xEE, 0xF0), 0.04f, Hex32(0xDD, 0xDC, 0xE0), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0xD6, 0xDA), 0.04f, Hex32(0x9F, 0xA6, 0xB0), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xDC, 0xE0), 0.04f, Hex32(0xB4, 0xBA, 0xC2), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x8B, 0x92, 0x9C), -1f, 0.03f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.05f, Hex32(0x32, 0x3B, 0x48), -1f, 0.14f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFE, 0xFC), 0.04f, Hex32(0xF4, 0xEF, 0xE2), -1f, 0.05f);
                        }
                    }
                    else
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xB4, 0xC0, 0xCC), 0.86f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0x90, 0x9C, 0xAC), 0.05f, Hex32(0x38, 0x50, 0x68), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xDE, 0xE3, 0xE8), 0.04f, Hex32(0xB8, 0xC3, 0xCE), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.04f, Hex32(0xD6, 0xDF, 0xE6), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0xD2, 0xD9), 0.04f, Hex32(0x93, 0xA0, 0xAE), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x70, 0x7E, 0x8E), -1f, 0.08f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.04f, Hex32(0x84, 0x90, 0x9D), -1f, 0.03f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.04f, Hex32(0xAC, 0xB8, 0xC4), -1f, 0.04f);
                        }
                    }
                }
                else if (isTramDepot && m.def.hide && k == "g7uPtCore")
                {
                    // U-346: L25 Tram Depot clock & water tower (D, 62 m) differentiated from L24 grey concrete: warm heritage brown-terracotta brick shaft (#A8583E) + sandstone cornices (#E0D5C0) + dark forged-iron rooftop water tank (#43505E)
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xA8, 0x58, 0x3E), 0.82f, -1f, 0.04f, true);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x9C, 0xB1, 0xBB), 0.05f, Hex32(0x3E, 0x62, 0x7A), -1f, 0.16f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE6, 0xE4, 0xDF), 0.04f, Hex32(0xA8, 0x58, 0x3E), -1f, 0.04f, "tx-brick", 0.82f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF0, 0xEE, 0xE9), 0.04f, Hex32(0xE0, 0xD5, 0xC0), -1f, 0.04f, "tx-stone", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x43, 0x50, 0x5E), -1f, 0.18f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x80, 0x8A, 0x99), 0.04f, Hex32(0x2E, 0x37, 0x42), -1f, 0.20f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x94, 0x9C, 0xA7), 0.04f, Hex32(0x48, 0x54, 0x62), -1f, 0.14f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x65, 0x89), 0.05f, Hex32(0x2E, 0x35, 0x40), -1f, 0.14f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFE, 0xFC), 0.04f, Hex32(0xFE, 0xF3, 0xC7), -1f, 0.06f);
                    }
                }
                else if (isHarbourControl && m.def.hide && k == "g7uPtCore")
                {
                    // U-346: L26 Harbour Control tower (H, 62 m) differentiated from L25 brown brick & L27 dark steel: crisp maritime ivory-white precast concrete (#EAEEF2) + panoramic sky-cyan cab (#288EC8) + deep navy-slate collar (#384B5E)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xEA, 0xEE, 0xF2), 0.92f, -1f, 0.04f, true);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x8E, 0xAF, 0xC4), 0.05f, Hex32(0x36, 0x62, 0x80), -1f, 0.18f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA1, 0xC5, 0xD8), 0.05f, Hex32(0x28, 0x8E, 0xC8), -1f, 0.24f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x77, 0x97, 0xAA), 0.05f, Hex32(0x38, 0x4B, 0x5E), -1f, 0.16f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE7, 0xE2), 0.04f, Hex32(0xEA, 0xEE, 0xF2), -1f, 0.04f, "tx-concrete", 0.92f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.04f, Hex32(0xF4, 0xF7, 0xFA), -1f, 0.05f, "tx-concrete", 0.94f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.04f, Hex32(0xD4, 0xDC, 0xE5), -1f, 0.05f, "tx-concrete", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xAD, 0xB2, 0xBC), 0.04f, Hex32(0xB8, 0xC5, 0xD4), -1f, 0.26f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xFB, 0xFC), 0.04f, Hex32(0xF8, 0xFA, 0xFC), -1f, 0.24f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0x90, 0x83), 0.05f, Hex32(0xEF, 0x44, 0x44), -1f, 0.26f);
                    }
                }
                else if (isCrownExchange && m.def.hide && (k == "g7uPtCore" || k == "g7uXcCrown"))
                {
                    // U-346: L27 Crown Exchange (X 64 m) differentiated from L26 white concrete & L28 golden limestone: dark charcoal-steel tower (#3E4A58) + dark gunmetal crown (#303B48) + brushed silver spandrels (#C8D1DC)
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (k == "g7uXcCrown")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x30, 0x3B, 0x48), 0.82f, 0.62f, 0.18f, true);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.04f, Hex32(0x34, 0x40, 0x4E), 0.62f, 0.18f, "tx-steel", 0.82f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x25, 0x2F, 0x3B), 0.58f, 0.20f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF3, 0xF1), 0.04f, Hex32(0xC8, 0xD1, 0xDC), 0.68f, 0.18f, "tx-steel", 0.84f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.04f, Hex32(0x26, 0x3B, 0x4F), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.04f, Hex32(0x52, 0x60, 0x70), 0.64f, 0.16f, "tx-steel", 0.82f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0x8D, 0x8D), 0.05f, Hex32(0xEF, 0x44, 0x44), -1f, 0.28f);
                        }
                    }
                    else if (bid == "A")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xBA, 0xC4, 0xCE), 0.88f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0x90, 0x9C, 0xAC), 0.04f, Hex32(0x3E, 0x59, 0x70), -1f, 0.18f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xDE, 0xE3, 0xE8), 0.04f, Hex32(0xBA, 0xC4, 0xCE), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.04f, Hex32(0xD8, 0xE0, 0xE8), -1f, 0.05f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0xD2, 0xD9), 0.04f, Hex32(0xAA, 0xB5, 0xC2), -1f, 0.05f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.04f, Hex32(0x96, 0xA2, 0xB0), -1f, 0.05f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.04f, Hex32(0xCF, 0xD7, 0xE0), -1f, 0.05f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x7E, 0x8C, 0x9C), -1f, 0.16f);
                        }
                    }
                    else
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x3E, 0x4A, 0x58), 0.82f, 0.64f, 0.18f, true);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0x8E, 0xAF, 0xC4), 0.05f, Hex32(0x38, 0x62, 0x7E), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEB, 0xE8), 0.04f, Hex32(0x3E, 0x4A, 0x58), 0.64f, 0.18f, "tx-steel", 0.82f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF3, 0xF1), 0.04f, Hex32(0xC8, 0xD1, 0xDC), 0.68f, 0.18f, "tx-steel", 0.84f);
                        }
                    }
                }
                else if (isTankFarm && m.def.hide && k == "g7uPtCore")
                {
                    // U-346: L28 Tank Farm (P 62 m) differentiated from L27 dark steel & white fuel tanks T1/T2: warm golden industrial sandstone/limestone (#D2AE72) + buff ledges (#E6CFA0) + gunmetal steel catwalks (#43505E)
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xD2, 0xAE, 0x72), 0.88f, 0.62f, 0.05f, true);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xE6, 0xE7), 0.04f, Hex32(0xD2, 0xAE, 0x72), 0.62f, 0.05f, "tx-stone", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xEF, 0xF0), 0.04f, Hex32(0xE6, 0xCF, 0xA0), 0.64f, 0.05f, "tx-stone", 0.90f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x6E, 0x7B, 0x8A), 0.58f, 0.22f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xCE, 0x3B), 0.05f, Hex32(0xF5, 0xB8, 0x2E), -1f, 0.22f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.04f, Hex32(0xB6, 0x94, 0x5E), 0.60f, 0.05f, "tx-stone", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBC), 0.04f, Hex32(0x52, 0x5E, 0x6C), -1f, 0.22f);
                        // Separate tall vertical shaft glazing (#385068 -> WindowGlass) from horizontal catwalk gratings & vertical standpipes (#43505E gunmetal steel), and rooftop condenser drum from parapet trim
                        var steelMat = GetSkinMat("tx-steel", Hex32(0x43, 0x50, 0x5E), 0.80f, 0.56f, 0.22f);
                        var bayGlassMat = GetSkinMat(null, Hex32(0x38, 0x50, 0x68), 0f, -1f, 0.22f);
                        var drumMat = GetSkinMat("tx-steel", Hex32(0xCB, 0xD5, 0xE1), 0.80f, 0.56f, 0.22f);
                        var roofTrimMat = GetSkinMat(null, Hex32(0xCE, 0xB6, 0x84), 0f, -1f, 0.05f);
                        m.go.GetComponentsInChildren(true, tmpSkinRends);
                        for (int r = 0; r < tmpSkinRends.Count; r++)
                        {
                            var kr = tmpSkinRends[r];
                            if (kr == null || kr == m.mr || kr.sharedMaterial == null) continue;
                            Color c = kr.sharedMaterial.color;
                            float dSteel = Mathf.Abs(c.r - 0x90 / 255f) + Mathf.Abs(c.g - 0x9C / 255f) + Mathf.Abs(c.b - 0xAC / 255f);
                            if (dSteel <= 0.04f)
                            {
                                Vector3 ls = kr.transform.localScale;
                                bool isTallBay = kr.gameObject.name == "kd box" && ls.y > 4.0f && Mathf.Min(ls.x, ls.z) <= 0.12f;
                                kr.sharedMaterial = isTallBay ? bayGlassMat : steelMat;
                                continue;
                            }
                            float dRoof = Mathf.Abs(c.r - 0xF4 / 255f) + Mathf.Abs(c.g - 0xF1 / 255f) + Mathf.Abs(c.b - 0xED / 255f);
                            if (dRoof <= 0.04f)
                                kr.sharedMaterial = kr.gameObject.name == "kd cyl" ? drumMat : roofTrimMat;
                        }
                    }
                }
                else if (isTankFarm && m.def.hide && (k == "g7uTkCoreL" || k == "g7uTkCore"))
                {
                    // L28 Tank Farm (T1 Ø10 m & T2 Ø9 m domed cylindrical fuel tanks, U-43, U28/2-ART.md): clean off-white industrial tank shells (#DFE6ED avoids sunlit highlight clipping on domes), metallic bolted seam rings (#BDC8D4), gunmetal spiral stairs & vents (#475569), safety-yellow stair posts (#F5B82E)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xDF, 0xE6, 0xED), 0.88f, 0.56f, 0.05f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF5, 0xF7, 0xF9), 0.04f, Hex32(0xDF, 0xE6, 0xED), 0.56f, 0.05f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xE2, 0xE7), 0.04f, Hex32(0xBD, 0xC8, 0xD4), 0.56f, 0.22f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x90, 0x9C, 0xAC), 0.04f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xCE, 0x3B), 0.05f, Hex32(0xF5, 0xB8, 0x2E), -1f, 0.22f);
                    }
                }
                else if (isCarParkTower && m.def.hide && k == "g7uPtCore")
                {
                    // L29 Car Park Tower (O 60 m 70s ribbon-window office tower, U-43, U29/2-ART.md): crisp cool precast concrete horizontal bands (#DCE2E9 w/ tx-concrete) alternating with continuous deep reflective ribbon glazing (#2E475C -> WindowGlass largeCurtain) + darker concrete mechanical penthouse (#8A97A6)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xDC, 0xE2, 0xE9), 0.88f, 0.58f, 0.04f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.04f, Hex32(0x2E, 0x47, 0x5C), -1f, 0.22f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xDC, 0xE2, 0xE9), 0.58f, 0.04f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.04f, Hex32(0xEE, 0xF2, 0xF6), -1f, 0.05f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x8A, 0x97, 0xA6), 0.56f, 0.05f, "tx-concrete", 0.86f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC8, 0xD1, 0xDD), 0.04f, Hex32(0xCB, 0xD5, 0xE1), -1f, 0.24f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x9A, 0xA6, 0xB4), -1f, 0.14f);
                    }
                }
                else if (isLiftBridge && m.def.hide && k == "g7uPtCore")
                {
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (bid == "T1" || bid == "T2")
                    {
                        // L30 Lift Bridge (T1 & T2 62 m twin harbour lift towers, U-43, U30/2-ART.md): harbour concrete shafts (#CBD5E1), structured machine house & corner ribs (#98A7B8), iconic deep crimson pitched roofs (#991B1B / #7F1D1D), cast-iron counterweight sheaves (#475569 + #94A3B8 hubs + #EAB308 brass axles), reflective harbour windows (#34516A & #2E475C -> WindowGlass)
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xCB, 0xD5, 0xE1), 0.88f, 0.56f, 0.05f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xE7, 0xEC, 0xF1), 0.04f, Hex32(0xCB, 0xD5, 0xE1), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC8, 0xD1, 0xDD), 0.04f, Hex32(0x98, 0xA7, 0xB8), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xCB, 0x5C, 0x5C), 0.05f, Hex32(0x99, 0x1B, 0x1B), 0.56f, 0.05f, "tx-stone", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x5F, 0x5F), 0.05f, Hex32(0x7F, 0x1D, 0x1D), -1f, 0.05f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x8E, 0xAF, 0xC4), 0.04f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xCE, 0x3B), 0.05f, Hex32(0xEA, 0xB3, 0x08), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x64, 0x74, 0x8B), 0.56f, 0.22f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0x8D, 0x8D), 0.05f, Hex32(0xEF, 0x44, 0x44), -1f, 0.22f);
                            // Separate counterweight sheaves/frames (#475569 cast iron) from machine-house window bands (#2E475C -> WindowGlass), and inner wheel hubs (#94A3B8 steel) from concrete cornices (#E5ECF2)
                            var castIronMat = GetSkinMat("tx-steel", Hex32(0x47, 0x55, 0x69), 0.80f, 0.56f, 0.22f);
                            var mhGlassMat = GetSkinMat(null, Hex32(0x2E, 0x47, 0x5C), 0f, -1f, 0.22f);
                            var wheelHubMat = GetSkinMat("tx-steel", Hex32(0x94, 0xA3, 0xB8), 0.80f, 0.56f, 0.22f);
                            var corniceMat = GetSkinMat("tx-concrete", Hex32(0xE5, 0xEC, 0xF2), 0.88f, 0.56f, 0.05f);
                            m.go.GetComponentsInChildren(true, tmpSkinRends);
                            for (int r = 0; r < tmpSkinRends.Count; r++)
                            {
                                var kr = tmpSkinRends[r];
                                if (kr == null || kr == m.mr || kr.sharedMaterial == null) continue;
                                Color c = kr.sharedMaterial.color;
                                float dIron = Mathf.Abs(c.r - 0x90 / 255f) + Mathf.Abs(c.g - 0x9C / 255f) + Mathf.Abs(c.b - 0xAC / 255f);
                                if (dIron <= 0.04f)
                                {
                                    Vector3 ls = kr.transform.localScale;
                                    bool isWindowBand = kr.gameObject.name == "kd box" && Mathf.Min(ls.x, ls.z) <= 0.12f;
                                    kr.sharedMaterial = isWindowBand ? mhGlassMat : castIronMat;
                                    continue;
                                }
                                float dTrim = Mathf.Abs(c.r - 0xF2 / 255f) + Mathf.Abs(c.g - 0xF5 / 255f) + Mathf.Abs(c.b - 0xF8 / 255f);
                                if (dTrim <= 0.04f)
                                    kr.sharedMaterial = kr.gameObject.name == "kd cyl" ? wheelHubMat : corniceMat;
                            }
                        }
                    }
                    else if (bid == "Q")
                    {
                        // L30 Lift Bridge (Q 15 m concrete quay warehouse, U-43, U30/2-ART.md): cool quay concrete (#BAC4CE), crisp precast trim (#DCE4EC), reflective warehouse glazing (#3E5970 -> WindowGlass largeCurtain)
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xBA, 0xC4, 0xCE), 0.88f, 0.56f, 0.05f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xDE, 0xE3, 0xE8), 0.04f, Hex32(0xBA, 0xC4, 0xCE), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.04f, Hex32(0xDC, 0xE4, 0xEC), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0xD2, 0xD9), 0.04f, Hex32(0x9C, 0xA9, 0xB8), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.04f, Hex32(0x96, 0xA3, 0xB2), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.04f, Hex32(0x84, 0x93, 0xA4), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x64, 0x74, 0x8B), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x90, 0x9C, 0xAC), 0.04f, Hex32(0x3E, 0x59, 0x70), -1f, 0.22f);
                        }
                    }
                }
                else if (isLiftBridge && m.def.hide && k == "g7uLbDeck")
                {
                    // L30 Lift Bridge (S suspended lift span at y=14 m, U-43, U30/2-ART.md): dark asphalt roadway (#4B5563), crisp dashed white lane markings (#F8FAFC), structural concrete girder (#B8C4D0), steel side beams (#7A8B9E) & painted guardrails (#D4DDE6)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x94, 0xA3, 0xB8), 0.88f, 0.56f, 0.05f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x94, 0x9C, 0xA7), 0.04f, Hex32(0x4B, 0x55, 0x63), 0.56f, 0.05f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xFC, 0xFD, 0xFE), 0.03f, Hex32(0xF8, 0xFA, 0xFC), -1f, 0.05f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xE1, 0xE6), 0.04f, Hex32(0xB8, 0xC4, 0xD0), 0.56f, 0.05f, "tx-concrete", 0.88f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC8, 0xD1, 0xDD), 0.04f, Hex32(0x7A, 0x8B, 0x9E), 0.56f, 0.22f, "tx-steel", 0.80f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xD4, 0xDD, 0xE6), -1f, 0.22f);
                    }
                }
                else if (isOfficeRow && m.def.hide && k == "g7uPtCore")
                {
                    // L37 Office Row (U-43, U37/2-ART.md PA1): T bright limestone brise-soleil + warm amber spandrel + teal glass + curved sail roof; O1-O3 3-step modernist domino palette
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    Color coreCol = bid == "O1" ? Hex32(0xE3, 0xDD, 0xD1)
                        : bid == "O2" ? Hex32(0xD6, 0xDD, 0xE5)
                        : bid == "O3" ? Hex32(0xD8, 0xDF, 0xD6)
                        : Hex32(0xDF, 0xE3, 0xE8);
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", coreCol, 0.88f, 0.56f, 0.04f);
                    if (m.go != null)
                        RetintOfficeRowCore(m.go, m.mr, bid);
                }
                else if (isBracedTower && m.def.hide && k == "g7uPtCore")
                {
                    // L38 Braced Tower (U-43, U38/2-ART.md PA1): T dark charcoal X-braced steel + marine glass; H warm cream limestone + bronze ribbon; K muted terracotta + cream balconies
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    if (bid == "T")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x3B, 0x4A, 0x5C), 0.80f, 0.56f, 0.22f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xAD, 0xBA), 0.04f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x8F, 0x98, 0xA3), 0.04f, Hex32(0x33, 0x41, 0x55), 0.56f, 0.22f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xCB, 0xD7), 0.04f, Hex32(0x64, 0x74, 0x8B), 0.56f, 0.22f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xE1, 0xE5), 0.04f, Hex32(0x2B, 0x3A, 0x4B), 0.56f, 0.20f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xEF, 0xF2, 0xF5), 0.04f, Hex32(0x7A, 0x8A, 0x9C), 0.56f, 0.18f, "tx-steel", 0.80f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xB3, 0xC8), 0.04f, Hex32(0x2E, 0x47, 0x5C), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x7E, 0x98, 0xAD), 0.04f, Hex32(0x26, 0x3B, 0x4F), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xAD, 0xA1), 0.06f, Hex32(0xEF, 0x44, 0x44), -1f, 0.22f);
                        }
                    }
                    else if (bid == "H")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xDF, 0xD3, 0xBF), 0.90f, 0.56f, 0.04f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xDF, 0xD3, 0xBF), 0.56f, 0.04f, "tx-stone", 0.90f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.04f, Hex32(0xEF, 0xE7, 0xD8), 0.56f, 0.04f, "tx-stone", 0.90f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.04f, Hex32(0x2E, 0x47, 0x5C), -1f, 0.22f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.04f, Hex32(0x9A, 0x7B, 0x56), 0.56f, 0.14f, "tx-stone", 0.86f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xC8, 0xD1, 0xDD), 0.04f, Hex32(0xB8, 0x9C, 0x76), -1f, 0.16f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x8E, 0x76, 0x5C), -1f, 0.12f);
                        }
                    }
                    else if (bid == "K")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xC7, 0x83, 0x63), 0.85f, 0.56f, 0.04f);
                        if (m.go != null)
                        {
                            RetintKdMatches(m.go, m.mr, Hex32(0xEB, 0xE9, 0xE5), 0.04f, Hex32(0xC7, 0x83, 0x63), 0.56f, 0.04f, "tx-brick", 0.85f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF5, 0xF0), 0.04f, Hex32(0xF1, 0xE9, 0xDC), 0.56f, 0.04f, "tx-stone", 0.92f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF7, 0xF4), 0.04f, Hex32(0xF3, 0xEC, 0xE0), -1f, 0.04f);
                            RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD2, 0xCD), 0.04f, Hex32(0x4A, 0x3F, 0x38), 0.56f, 0.18f, "tx-steel", 0.82f);
                            RetintKdMatches(m.go, m.mr, Hex32(0x93, 0xAD, 0xBD), 0.04f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                        }
                    }
                }
                else if (isTwinStage && m.def.hide && k == "g7uPtCore")
                {
                    // L40 Twin Stage (U-237 UX 30/12 06h): neutral grey concrete interior/fracture faces (no beige or masonry grid lines) while outer fragment faces carry moss-teal curtain glass + ivory-cream trim
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    m.mr.sharedMaterial = GetSkinMat(null, Hex32(0x9E, 0xA4, 0xAC), 0f, 0.66f, 0.04f);
                    if (m.go != null)
                        RetintTwinStageCore(m, bid);
                }
                else if (isHarbourHall && m.def.hide && k == "g7uPtCore")
                {
                    // L41 Harbour Hall (U-237, U41/2-ART.md PA1): warm heritage terracotta tower + limestone belt courses + sea-slate glass + verdigris lantern crown
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xBA, 0x6F, 0x54), 0.90f, 0.66f, 0.04f);
                    if (m.go != null)
                        RetintHarbourHallCore(m);
                }
                else if (isHarbourHall && m.def.hide && k == "g7uRoofK")
                {
                    // L41 Harbour Hall (U-237, U41/2-ART.md PA1): 4 verdigris patina copper vaults + concrete arch ribs + dark crevice shadow seams (0 colliders)
                    m.mr.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x3B, 0x6D, 0x64), 0.80f, 0.66f, 0.22f);
                    if (m.go != null)
                        SkinHarbourHallVaultBay(m);
                }
                else if (isBackCourt && m.def.hide && k == "g7uPtCore")
                {
                    // L42 Back Court (U-237 UX 30/12): lifted silver-granite front (+22-25%) w/ moss-teal & warm lit bays vs bright sunlit ivory-sandstone rear & W1/W2
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    Color coreCol = bid == "F" ? Hex32(0xA4, 0xAB, 0xB6)
                        : (bid == "W1" || bid == "W2") ? Hex32(0xF8, 0xEF, 0xDC)
                        : Hex32(0xCC, 0xD0, 0xD6);
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", coreCol, 0.92f, (bid == "W1" || bid == "W2") ? 0.88f : 0.74f, 0.04f);
                    if (m.go != null)
                        RetintBackCourtCore(m, bid);
                }
                else if (isFuelYard && m.def.hide && k == "g7uPtCore")
                {
                    // L43 Fuel Yard (U-237, U43/2-ART.md PA1): neutral cool-grey fractured concrete interior + cool precast concrete shafts, gunmetal steel corners/spandrels, safety-yellow catwalks, T1 louver penthouse & T2 twin silver roof tanks
                    string bid = m.d != null ? (m.d.bid ?? "") : "";
                    m.mr.sharedMaterial = GetSkinMat(null, Hex32(0x9E, 0xA6, 0xB0), 0f, 0.66f, 0.04f);
                    if (m.go != null)
                        RetintFuelYardCore(m, bid);
                }
                else if (isArcadeFront && m.def.hide && k == "g7uPtCore")
                {
                    // L44 Arcade Front (U-237, U44/2-ART.md PA1): warm fractured limestone interior + Art Deco ivory-cream shaft, deep teal-slate windows, antique bronze fluted piers & 2-tier stepped lantern crown
                    m.mr.sharedMaterial = GetSkinMat(null, Hex32(0xCA, 0xC2, 0xB4), 0f, 0.72f, 0.04f);
                    if (m.go != null)
                        RetintArcadeFrontCore(m);
                }
                else if (isArcadeFront && m.def.hide && k == "g7uRoofK")
                {
                    // L44 Arcade Front (U-237, U44/2-ART.md PA1): dark architectural slate gable roof (#5A636E) cleanly separating foreground arcade A from Art Deco tower T at 393 px
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", Hex32(0x5A, 0x63, 0x6E), 0.92f, 0.76f, 0.06f);
                    if (m.go != null)
                        SkinArcadeFrontRoof(m);
                }
                else if (isGlassKeep && m.def.hide && k == "g7uPtCore")
                {
                    // L45 Glass Keep (U-237 + U-298(1) + U-304 + U-317): brightened (+15%) silver-sage glass tower G (#88B8B5 WindowGlass) + platinum mullions + matched cool blue-slate fracture core (#6E8494, 0 neon mint, 0 olive/brown chunks)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x6E, 0x84, 0x94), 0.72f, 0.78f, 0.14f);
                    if (m.go != null)
                        RetintGlassKeepCore(m);
                }
                else if (isGlassKeep && m.def.glass && (k == "g7uGcov" || k == "g7uGcovR"))
                {
                    // U-346: L45 Glass Keep podium enclosure: true cool steel-blue-grey WindowGlass walls (#6C8392, zero mint/cyan)
                    // + matte brushed-steel roof deck (#7A8794, desat 0.92) + dark steel mullions (#3E4C57) + outer entrance portal
                    m.mr.sharedMaterial = k == "g7uGcov"
                        ? GetWindowGlassMat(Hex32(0x6C, 0x83, 0x92), true, true)
                        : GetSkinMat("tx-steel", Hex32(0x7A, 0x87, 0x94), 0.92f, 0.78f, 0.24f);
                    if (m.go != null)
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xF6, 0xF8), 0.05f, Hex32(0x3E, 0x4C, 0x57), 0.74f, 0.22f, "tx-steel", 0.80f);
                        if (k == "g7uGcov" && m.spawn.x > 6.5f && Mathf.Abs(m.spawn.z - 1.175f) < 0.8f)
                            BuildGlassKeepEntrance(m);
                    }
                }
                else if (isCrownTower && m.def.hide && (k == "g7uPtCore" || k == "g7uXcCrown"))
                {
                    // L47 Crown Tower (U-237, U47/2-ART.md PA1 + U-289): ivory concrete shaft T (#EAE6DE + #2C4759 WindowGlass) crowned by cantilevered dark bronze-brown observation box (#5C4638 + burnished gold trim & truss #D4A34A + #2C4759 glass)
                    if (k == "g7uXcCrown")
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x5C, 0x46, 0x38), 0.72f, 0.74f, 0.20f);
                        if (m.go != null)
                            RetintCrownTowerCrown(m);
                    }
                    else
                    {
                        m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xEA, 0xE6, 0xDE), 0.88f, 0.84f, 0.04f);
                        if (m.go != null)
                            RetintCrownTowerShaft(m);
                    }
                }
                else if (isSpiralRow && m.def.hide && k == "g7uPtCore")
                {
                    // L49 Spiral Row (U-237, U49/2-ART.md PA1): bright limestone central lantern tower T (#F2EDE2 + #DBD3C4 bands + #314654 ribbon glass) topped by patinated verdigris copper lantern (#499488)
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xF2, 0xED, 0xE2), 0.90f, 0.86f, 0.04f);
                    if (m.go != null)
                        RetintSpiralRowTower(m);
                }
                else if (((slot >= 1 && slot <= 30) || isStarDome || isTheBullet || isShellHall33 || isRivetDepot || isGrandStage || isHarbourCrane || isOfficeRow || isBracedTower || isBlockParty || isTwinStage || isHarbourHall || isBackCourt || isFuelYard || isArcadeFront || isGlassKeep || isNightMarket || isCrownTower || isSpiralRow || isLanternStreet) && !m.keep && !m.prop && !m.def.glass && !m.def.hide)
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
                        else if (k == "bk" || k == "bkw" || k == "a1mdB") skin = GetSkinMat("tx-brick", Hex32(0xC4, 0x63, 0x48), 0.80f);
                        else if (k == "g7uShin") skin = GetSkinMat("tx-stone", Hex32(0x52, 0x5D, 0x6A), 0.94f, 0.55f, 0.03f);
                    }
                    else if (slot == 5) // Red Barn (current L5) or Octagon Farm (future U5) — untouched by U-346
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
                            if (bid == "T") skin = GetSkinMat("tx-brick", Hex32(0xB6, 0x5A, 0x42), 0.80f);
                            else if (bid == "B") skin = GetSkinMat("tx-brick", Hex32(0xC8, 0x68, 0x4A), 0.80f);
                            else if (bid == "C") skin = GetSkinMat("tx-brick", Hex32(0xCE, 0x84, 0x52), 0.82f);
                            else skin = GetSkinMat("tx-brick", Hex32(0xA8, 0x50, 0x3A), 0.80f);
                        }
                        else if (k == "g7uShin" || k == "g7uRoof")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x8E, 0x3D, 0x28), 0.95f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.14f, Hex32(0x9E, 0x47, 0x30));
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.14f, Hex32(0x6E, 0x2D, 0x1E));
                            }
                        }
                    }
                    else if (isMillChimneys) // L7 Mill Chimneys (U-43, U-346): muted kiln-brick chimney plinths, warm terracotta textile mill, honey timber shed
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                        else if (k == "a1mdB") skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xD6, 0xC5), 0.92f);
                        else if (k == "bk" || k == "bkw")
                        {
                            skin = bid == "M"
                                ? GetSkinMat("tx-brick", Hex32(0xC6, 0x65, 0x48), 0.80f)
                                : GetSkinMat("tx-brick", Hex32(0xB0, 0x54, 0x3C), 0.80f);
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
                    else if (isStarFort) // L8 Star Fort (U-43, U-346, HARD): muted kiln terracotta tower/keep plinths, deeper fortress brick curtain walls (F/L) to highlight tower targets, ivory stone trim
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        bool isCurtain = bid == "F" || bid == "L";
                        if (k == "base") skin = GetSkinMat("tx-stone", Hex32(0xDD, 0xD4, 0xC2), 0.92f);
                        else if (k == "a1mdB")
                        {
                            if (isCurtain)
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0x96, 0x46, 0x34), 0.82f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0x88, 0x3E, 0x2E), -1f, 0.04f, "tx-brick", 0.82f);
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
                                skin = GetSkinMat("tx-brick", Hex32(0x96, 0x46, 0x34), 0.82f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x94, 0x80), 0.09f, Hex32(0x88, 0x3E, 0x2E), -1f, 0.04f, "tx-brick", 0.82f);
                            }
                            else if (bid == "T")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB8, 0x56, 0x3E), 0.80f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xC2, 0x60, 0x46), 0.80f);
                            }
                        }
                    }
                    else if (isWedgeTower) // L9 Wedge Tower (U-43, U-346, Ball): muted terracotta wedge ground floor, deeper flanking brick townhouses (A/B) with slate-brown tile roofs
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
                                skin = GetSkinMat("tx-brick", Hex32(0xC2, 0x60, 0x46), 0.80f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.08f, Hex32(0x4A, 0x74, 0x94), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC0, 0x8A, 0x77), 0.08f, Hex32(0xAE, 0x56, 0x3E), -1f, 0.04f, "tx-brick", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0xE0, 0xCF), 0.08f, Hex32(0xE6, 0xDD, 0xC9), -1f, 0.04f);
                                }
                            }
                            else if (bid == "A")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xAD, 0x52, 0x3C), 0.80f);
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xBA, 0x5B, 0x42), 0.80f);
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x7E, 0x3A, 0x2A), 0.94f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.12f, Hex32(0x8E, 0x43, 0x30));
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.12f, Hex32(0x5E, 0x2B, 0x1F));
                            }
                        }
                    }
                    else if (isTwinBridge) // L10 Twin Bridge (U-43, U-346, Multi-wave): muted kiln terracotta market hall (M/N) & twin towers (T/U)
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
                                skin = GetSkinMat("tx-brick", Hex32(0xCA, 0x6E, 0x4E), 0.80f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE8, 0x81, 0x76), 0.06f, Hex32(0xC2, 0x42, 0x34), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x7A, 0x69, 0x5E), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0x9C, 0x86), 0.06f, Hex32(0xBE, 0x66, 0x48), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB8, 0x57, 0x3F), 0.80f);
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
                    else if (isClockSpire) // U-205 (Khai 22/12): L11 Clock Spire slate-blue stone & cream limestone tower (C) with verdigris copper spire + mustard/sage/sandstone townhouses (P/Q/R) & slate-teal roofs (0 red brick, 0 physics change)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDB, 0xD4, 0xC5), 0.94f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xE2, 0xDA, 0xC8), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xE9, 0xE2, 0xD2), 0.94f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xF2, 0xEB, 0xD8), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "C")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0x78, 0x8E, 0xA4), 0.94f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0x6A, 0x83, 0x9A), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x35, 0x55, 0x73), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x58, 0x42, 0x32), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.06f, Hex32(0xED, 0xE5, 0xD1), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.06f, Hex32(0xF2, 0xEB, 0xD8), -1f, 0.04f);
                                }
                            }
                            else if (bid == "P")
                            {
                                // Mustard-amber townhouse masonry (high desat keeps brick relief texture without red-orange tint)
                                skin = GetSkinMat("tx-brick", Hex32(0xD8, 0xA8, 0x4E), 0.90f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3E, 0x6E, 0x8C), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0x82, 0x76), 0.06f, Hex32(0xB8, 0x3E, 0x4B), -1f, 0.05f);
                                }
                            }
                            else if (bid == "Q")
                            {
                                // Sage-moss green townhouse masonry
                                skin = GetSkinMat("tx-brick", Hex32(0x7A, 0x9E, 0x76), 0.92f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3E, 0x6E, 0x8C), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0xA3, 0xC5), 0.06f, Hex32(0xD6, 0x9E, 0x2E), -1f, 0.05f);
                                }
                            }
                            else
                            {
                                // Warm honey-sandstone townhouse masonry (R)
                                skin = GetSkinMat("tx-brick", Hex32(0xD4, 0xB8, 0x82), 0.90f);
                                if (m.go != null && k == "bkw")
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3E, 0x6E, 0x8C), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x76, 0xBA, 0xA1), 0.06f, Hex32(0x39, 0x74, 0xB2), -1f, 0.05f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            // Cool slate-teal shingle roofs + pale limestone chimney on Q (replacing terracotta roofs & salmon chimney)
                            skin = GetSkinMat("tx-stone", Hex32(0x47, 0x62, 0x75), 0.95f, 0.54f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.12f, Hex32(0x58, 0x7A, 0x8E), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.12f, Hex32(0x39, 0x52, 0x64), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x88, 0x75), 0.08f, Hex32(0xCF, 0xC6, 0xB4), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x7F, 0x83, 0x8B), 0.08f, Hex32(0x54, 0x62, 0x70), -1f, 0.04f);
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
                                // U-206: Bell pavilion B lower curved skirt roof, dark timber railing & bronze bell
                                skin = GetSkinMat("tx-wood", Hex32(0x74, 0x47, 0x29), 0.58f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x9A, 0xA9), 0.06f, Hex32(0x7E, 0x26, 0x20), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0x7D, 0x73), 0.06f, Hex32(0xA6, 0x34, 0x2C), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x6C, 0x63), 0.06f, Hex32(0x84, 0x29, 0x22), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x7D), 0.06f, Hex32(0xD8, 0xA9, 0x3E), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xAD, 0x78), 0.06f, Hex32(0x8C, 0x6A, 0x30), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xCC, 0x87), 0.06f, Hex32(0xD2, 0xA2, 0x3C), -1f, 0.18f);
                                }
                            }
                            else
                            {
                                // U-206: Shrine hall H lower curved skirt roof & dark timber balcony railing
                                skin = GetSkinMat("tx-wood", Hex32(0x74, 0x47, 0x29), 0.58f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x9A, 0xA9), 0.06f, Hex32(0x7E, 0x26, 0x20), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD3, 0x7D, 0x73), 0.06f, Hex32(0xA6, 0x34, 0x2C), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x6C, 0x63), 0.06f, Hex32(0x84, 0x29, 0x22), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x7D), 0.06f, Hex32(0xD8, 0xA9, 0x3E), -1f, 0.16f);
                                }
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "P")
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xC0, 0x66, 0x4A), 0.78f)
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
                                // U-206: Shrine hall H — vermilion-lacquer pagoda columns (bk) & smooth warm cream plaster walls (bkw) matching central pagoda P
                                skin = k == "bk"
                                    ? GetSkinMat("tx-stone", Hex32(0xB4, 0x3B, 0x30), 0.90f)
                                    : GetSkinMat("tx-stone", Hex32(0xEA, 0xE2, 0xD0), 0.90f);
                                if (m.go != null)
                                {
                                    if (k == "bk")
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x76, 0x69), 0.06f, Hex32(0xB6, 0x3A, 0x30), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xBE, 0xB6, 0xA8), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    }
                                    else
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x9B, 0x72), 0.06f, Hex32(0x8C, 0x53, 0x2B), -1f, 0.05f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x71, 0x66), 0.06f, Hex32(0x3A, 0x2A, 0x22), -1f, 0.03f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xBE, 0xB6, 0xA8), -1f, 0.04f);
                                    }
                                }
                            }
                            else
                            {
                                // U-206: Bell pavilion B — vermilion-lacquer pavilion columns (bk) & warm cream upper plaster walls (bkw) matching central pagoda P
                                skin = k == "bk"
                                    ? GetSkinMat("tx-stone", Hex32(0xB4, 0x3B, 0x30), 0.90f)
                                    : GetSkinMat("tx-stone", Hex32(0xE8, 0xDF, 0xCC), 0.90f);
                                if (m.go != null)
                                {
                                    if (k == "bk")
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x76, 0x69), 0.06f, Hex32(0xB6, 0x3A, 0x30), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xBE, 0xB6, 0xA8), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                    }
                                    else
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x83, 0x66), 0.06f, Hex32(0x5C, 0x3A, 0x22), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x9B, 0x72), 0.06f, Hex32(0x8C, 0x53, 0x2B), -1f, 0.05f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDB, 0xD3), 0.06f, Hex32(0xBE, 0xB6, 0xA8), -1f, 0.04f);
                                    }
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
                            if (bid == "A") skin = GetSkinMat("tx-brick", Hex32(0xC4, 0x76, 0x4B), 0.82f);
                            else if (bid == "B") skin = GetSkinMat("tx-brick", Hex32(0xD4, 0x95, 0x58), 0.84f);
                            else skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x58, 0x3D), 0.80f);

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
                    else if (isDomeOpera) // L14 Dome Opera (U-43, U-83, U-127c, HARD): distinct warm bronze-ochre brick piers (V) + 4 distinct surrounding houses (K blue, N red brick, E green, W cream)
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
                            else if (bid == "K")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xE0, 0xE8), 0.94f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0xB8, 0xC4, 0xD0), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEA, 0xEE, 0xF2), -1f, 0.04f);
                                }
                            }
                            else if (bid == "W")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xEE, 0xE6, 0xD4), 0.94f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0xC6, 0xC2, 0xBA), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xF5, 0xEF, 0xE0), -1f, 0.04f);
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
                                    // U-127c: warm weathered bronze-ochre masonry for V pier clusters (distinct from K blue, N red brick, E green, W cream, and V cream upper body)
                                    skin = GetSkinMat("tx-brick", Hex32(0xB2, 0x92, 0x66), 0.92f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xC2, 0xA3), 0.06f, Hex32(0x9A, 0x7A, 0x4E), -1f, 0.04f);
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
                            else if (bid == "K") // U-127c: Blue house (JSON tw #3F7396 / tp #2F5876; crisp architectural slate-blue masonry)
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-stone", Hex32(0x50, 0x78, 0x98), 0.95f)
                                    : GetSkinMat("tx-stone", Hex32(0x64, 0x8E, 0xAE), 0.95f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3B, 0x5A, 0x72), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEE, 0xF2, 0xF6), -1f, 0.04f);
                                }
                            }
                            else if (bid == "N") // U-127c: Red brick house (JSON tw #B84E38 / tp #9A3F2D)
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-brick", Hex32(0xAC, 0x64, 0x52), 0.88f)
                                    : GetSkinMat("tx-brick", Hex32(0xC8, 0x7D, 0x6B), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3B, 0x5A, 0x72), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xF2, 0xEC, 0xE0), -1f, 0.04f);
                                }
                            }
                            else if (bid == "E") // U-127c: Sage-forest green house (JSON tw #5E8F6A / tp #4A7355 + crimson awning)
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-stone", Hex32(0x5E, 0x88, 0x6A), 0.95f)
                                    : GetSkinMat("tx-stone", Hex32(0x74, 0x9E, 0x7E), 0.95f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3B, 0x5A, 0x72), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xF2, 0xEE, 0xE4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE4, 0x87, 0x78), 0.06f, Hex32(0xC8, 0x44, 0x34), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF8, 0xF3), 0.04f, Hex32(0xF8, 0xF4, 0xEC), -1f, 0.04f);
                                }
                            }
                            else if (bid == "W") // U-127c: Warm cream low house (JSON tw #F0DDB0 / tp #D8BE88)
                            {
                                skin = k == "bk"
                                    ? GetSkinMat("tx-stone", Hex32(0xE2, 0xD2, 0xB2), 0.96f)
                                    : GetSkinMat("tx-stone", Hex32(0xF0, 0xE4, 0xCA), 0.96f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3E, 0x62, 0x7C), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xF8, 0xF4, 0xEA), -1f, 0.04f);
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
                            if (bid == "E")
                            {
                                // U-127c: Warm chestnut-brown pitched roof for green house E (JSON rc #7A4A32 / rcD #653C28)
                                skin = GetSkinMat("tx-stone", Hex32(0x7C, 0x56, 0x42), 0.94f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x64, 0x40, 0x2E), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB8, 0x93, 0x7A), 0.07f, Hex32(0x8C, 0x62, 0x4A), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0x46, 0x54, 0x66), 0.95f, 0.54f, 0.03f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.07f, Hex32(0x4A, 0x58, 0x6A), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x34, 0x40, 0x50), -1f, 0.04f);
                                }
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
                                    skin = GetSkinMat("tx-brick", Hex32(0xA8, 0x44, 0x36), 0.80f);
                                    if (m.go != null)
                                    {
                                        RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE7, 0xDA), 0.04f, Hex32(0xD8, 0xCC, 0xB2), -1f, 0.04f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xEC), 0.04f, Hex32(0xF0, 0xE7, 0xD4), -1f, 0.04f);
                                    }
                                }
                                else
                                {
                                    skin = GetSkinMat("tx-brick", Hex32(0xB8, 0x4E, 0x3E), 0.80f);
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
                                    ? GetSkinMat("tx-brick", Hex32(0xC6, 0x68, 0x4C), 0.80f)
                                    : GetSkinMat("tx-brick", Hex32(0xB2, 0x56, 0x3E), 0.80f);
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
                            // U-346: matte dark slate roofs separating crisply from red-terracotta firehouse walls
                            skin = GetSkinMat("tx-stone", Hex32(0x4A, 0x58, 0x68), 0.92f, 0.56f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x9D, 0x7D), 0.07f, Hex32(0x52, 0x62, 0x74), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x38, 0x45, 0x54), -1f, 0.04f);
                            }
                        }
                    }
                    else if (isTerminusHotel) // L16 Terminus Hotel (U-43, U-83, Rotate intro): Victorian red brick hotel (T) + warm terracotta station hall w/ slate roof (S) + sunlit sandstone-brick waiting hall w/ tile roof (B)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xDF, 0xD5, 0xC0), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = bid == "T"
                                ? GetSkinMat("tx-stone", Hex32(0xEA, 0xE1, 0xCF), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xE2, 0xD8, 0xC6), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "T")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB8, 0x50, 0x3E), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xC2, 0x56, 0x42), -1f, 0.04f, "tx-brick", 0.82f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x5A, 0x42, 0x34), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xE2, 0xD8, 0xC4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                                }
                            }
                            else if (bid == "S")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xC6, 0x6A, 0x4E), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x4A, 0x74, 0x94), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xCE, 0x84, 0x56), 0.82f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x4A, 0x74, 0x94), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEF, 0xE7, 0xD6), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            if (bid == "S")
                            {
                                // Station hall: matte slate-blue railway roof distinct from Waiting Hall terracotta tile
                                skin = GetSkinMat("tx-stone", Hex32(0x4A, 0x5D, 0x72), 0.95f, 0.54f, 0.03f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.07f, Hex32(0x52, 0x68, 0x7E), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x38, 0x49, 0x5B), -1f, 0.03f);
                                }
                            }
                            else
                            {
                                // Waiting hall B: warm terracotta roof tile (chimney #CC8875/#7F838B/#EDE9E2 untouched at tol 0.07)
                                skin = GetSkinMat("tx-stone", Hex32(0xBC, 0x54, 0x34), 0.95f, 0.54f, 0.02f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.07f, Hex32(0xC6, 0x5B, 0x38), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x8E, 0x3C, 0x24), -1f, 0.03f);
                                }
                            }
                        }
                    }
                    else if (isBreweryYard) // L17 Brewery Yard (U-43, U-83 concept 2, U17/2-ART.md): deep red-brown brick brewhouse (T, 30 m) w/ matte aged copper patina roof & vent cupola + warm malt kilns (M1/M2) w/ timber roofs; blue keep (K) untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCC, 0xB4), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xE2, 0xD0, 0xA8), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = bid == "T"
                                ? GetSkinMat("tx-stone", Hex32(0xE8, 0xD6, 0xAE), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xE0, 0xD4, 0xBE), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEC, 0xDC, 0xB6), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "T")
                            {
                                // U-346: Tall brewhouse tower T: warm Victorian brown-terracotta brick (desat 0.82, zero neon red) + cream-gold quoins & slate lancet glass
                                skin = GetSkinMat("tx-brick", Hex32(0xA6, 0x4B, 0x38), 0.82f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEC, 0xDC, 0xB6), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xB2, 0x52, 0x3C), -1f, 0.04f, "tx-brick", 0.82f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x5A, 0x3E, 0x2E), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xE2, 0xD0, 0xA8), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEC, 0xDC, 0xB6), -1f, 0.04f);
                                }
                            }
                            else if (bid == "M1")
                            {
                                // U-346: Right malt kiln M1: sunlit warm terracotta brick (desat 0.80, no neon red)
                                skin = GetSkinMat("tx-brick", Hex32(0xC6, 0x66, 0x48), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x46, 0x6E, 0x8B), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEC, 0xE0, 0xC6), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                // U-346: Rear malt kiln M2: deeper kiln terracotta brick (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xB2, 0x55, 0x3C), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x46, 0x6E, 0x8B), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEC, 0xE0, 0xC6), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            if (bid == "T")
                            {
                                // Brewhouse tower T (30 m): cohesive matte aged copper patina roof (#3E826C) + oxidized verdigris cupola & dark bronze-patina fascia (distinct from sky-blue keep K)
                                skin = GetSkinMat("tx-stone", Hex32(0x3E, 0x82, 0x6C), 0.94f, 0.56f, 0.06f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0xC2, 0xB5), 0.06f, Hex32(0x38, 0x78, 0x63), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xCE, 0xC2), 0.06f, Hex32(0x4E, 0x94, 0x7E), -1f, 0.08f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x87, 0xB2, 0xA7), 0.06f, Hex32(0x30, 0x6A, 0x57), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x2B, 0x54, 0x46), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x88, 0x75), 0.06f, Hex32(0x9E, 0x44, 0x32), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                // U-346: Malt kiln M1/M2 weathered dark timber-slate roofs (#5D4638) clearly separated from terracotta walls + forged-iron conical kiln vent hood (#424C58, fixes paper-beige cone)
                                skin = GetSkinMat("tx-wood", Hex32(0x5D, 0x46, 0x38), 0.68f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x93, 0x83), 0.06f, Hex32(0x68, 0x4F, 0x3F), -1f, 0.04f, "tx-wood", 0.68f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x45, 0x33, 0x28), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x8F, 0x81, 0x6E), 0.06f, Hex32(0x42, 0x4C, 0x58), 0.64f, 0.18f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xCE, 0xC2), 0.06f, Hex32(0x4A, 0x8A, 0x76), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0xC2, 0xB5), 0.06f, Hex32(0x3E, 0x7E, 0x6A), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x88, 0x75), 0.06f, Hex32(0xA8, 0x4E, 0x38), -1f, 0.04f, "tx-brick", 0.80f);
                                }
                            }
                        }
                    }
                    else if (isGateKeep) // L18 Gate Keep (U-43, U-83, U18/2-ART.md): reinforced dark ashlar stone layer7 piers (#7A7468) + warm medieval stone keep (T) + twin terracotta-roofed brick guardhouses (G1/G2)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = bid == "T"
                                ? GetSkinMat("tx-stone", Hex32(0xA4, 0x9C, 0x8E), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xCF, 0xC6, 0xB6), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xA8, 0xA0, 0x92), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = bid == "T"
                                ? GetSkinMat("tx-stone", Hex32(0xB4, 0xAC, 0x9C), 0.92f)
                                : GetSkinMat("tx-stone", Hex32(0xD8, 0xCF, 0xBF), 0.92f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xB8, 0xB0, 0xA0), -1f, 0.04f);
                        }
                        else if (k == "g7uGkPier")
                        {
                            // Heavy reinforced layer7 ground piers: darker ashlar stone (#7A7468) so players immediately read reinforced toughness vs #9B9385 upper shaft
                            skin = GetSkinMat("tx-stone", Hex32(0x78, 0x72, 0x67), 0.92f, 0.58f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0x7A, 0x74, 0x68), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0x8E, 0x87, 0x7A), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xB8, 0xB0, 0xA0), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x33, 0x3C, 0x48), -1f, 0.06f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3A, 0x5B, 0x74), -1f, 0.15f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (bid == "G1")
                            {
                                // U-346: Left brick guardhouse G1: muted medieval kiln brick (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x54, 0x3E), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x46, 0x6E, 0x8B), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDF, 0xD7, 0xC6), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                // U-346: Right brick guardhouse G2: sunlit kiln terracotta (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xC4, 0x63, 0x48), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x46, 0x6E, 0x8B), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE4, 0xDC, 0xCB), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            // U-346: darker burnt slate-brown roofs clearly separating from brick walls
                            skin = GetSkinMat("tx-stone", Hex32(0x6A, 0x3A, 0x2B), 0.92f, 0.56f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x93, 0x83), 0.06f, Hex32(0x7A, 0x43, 0x32), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x4E, 0x29, 0x1E), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x88, 0x75), 0.06f, Hex32(0xA8, 0x4A, 0x34), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDD, 0xD5, 0xC4), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x7F, 0x83, 0x8B), 0.05f, Hex32(0x44, 0x4C, 0x56), -1f, 0.05f);
                            }
                        }
                    }
                    else if (isGranaryWharf) // L19 Granary Wharf (U-43, U-83, Safety Net intro, U19/2-ART.md): 19th-century harbor red-brown brick granary tower (T) + twin terracotta brick wharf warehouses (W1/W2) w/ timber-tile roofs; blue hospital (K) untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xD6, 0xCB, 0xB6), 0.90f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xDA, 0xD0, 0xBA), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = bid == "T"
                                ? GetSkinMat("tx-stone", Hex32(0xE4, 0xDA, 0xC6), 0.90f)
                                : GetSkinMat("tx-stone", Hex32(0xDC, 0xD1, 0xBC), 0.90f);
                            if (m.go != null && bid == "T")
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEA, 0xE0, 0xCC), -1f, 0.04f);
                        }
                        else if (k == "bk")
                        {
                            // U-346: Granary tower T ground-floor piers: muted harbor terracotta (desat 0.80)
                            skin = GetSkinMat("tx-brick", Hex32(0xA6, 0x4B, 0x38), 0.80f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xA2, 0x87), 0.06f, Hex32(0xA6, 0x4B, 0x38), -1f, 0.04f, "tx-brick", 0.80f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x87, 0x94, 0xA0), 0.06f, Hex32(0x3E, 0x60, 0x7A), -1f, 0.15f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x5E, 0x3A, 0x24), -1f, 0.05f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xDE, 0xD2, 0xBA), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xE8, 0xDE, 0xC8), -1f, 0.04f);
                            }
                        }
                        else if (k == "g7uGwPier" || k == "g7uGwWall")
                        {
                            if (bid == "W1")
                            {
                                // U-346: Wharf warehouse W1: sunlit terracotta brick (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xC2, 0x62, 0x46), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE8, 0xDE, 0xC6), -1f, 0.04f);
                                }
                            }
                            else
                            {
                                // U-346: Wharf warehouse W2: deeper kiln terracotta (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xB0, 0x54, 0x3C), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.06f, Hex32(0x42, 0x68, 0x82), -1f, 0.15f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE2, 0xD8, 0xC0), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            // Twin warehouse warm timber-terracotta pitched roofs (U19/2-ART.md #7A5034 / concept art warm tile, removing pale tan stepped blocks)
                            skin = GetSkinMat("tx-stone", Hex32(0x88, 0x4E, 0x32), 0.94f, 0.54f, 0.02f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xA2, 0x93, 0x83), 0.06f, Hex32(0x9E, 0x5B, 0x3A), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x6B, 0x3A, 0x24), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCC, 0x88, 0x75), 0.06f, Hex32(0xB4, 0x54, 0x3C), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE4, 0xDA, 0xC4), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x7F, 0x83, 0x8B), 0.05f, Hex32(0x42, 0x49, 0x52), -1f, 0.05f);
                            }
                        }
                    }
                    else if (isTwinSpireMinster) // L20 Twin Spire Minster BOSS (U-43, U-83, U20/2-ART.md): Gothic cream limestone twin towers (W1/W2) + antique terracotta nave (N) w/ cream flying buttresses & matte dark slate roof; blue keep school (K) untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        bool isTower = bid == "W1" || bid == "W2";
                        if (k == "base")
                        {
                            skin = isTower
                                ? GetSkinMat("tx-stone", Hex32(0xD4, 0xC8, 0xB2), 0.90f)
                                : GetSkinMat("tx-stone", Hex32(0xD6, 0xCA, 0xB6), 0.90f);
                            if (m.go != null && isTower)
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xE4, 0xD7), 0.05f, Hex32(0xDA, 0xCE, 0xB8), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = isTower
                                ? GetSkinMat("tx-stone", Hex32(0xE0, 0xD6, 0xC0), 0.90f)
                                : GetSkinMat("tx-stone", Hex32(0xDB, 0xCF, 0xBA), 0.90f);
                            if (m.go != null && isTower)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.05f, Hex32(0xEA, 0xE1, 0xCE), -1f, 0.04f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            if (isTower)
                            {
                                // Carved Gothic limestone ground piers (#D4C8B0, slightly deeper than upper shaft so TNT placement zones read cleanly without red-brick clash)
                                skin = GetSkinMat("tx-stone", Hex32(0xD2, 0xC6, 0xAE), 0.84f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEE, 0xE4), 0.04f, Hex32(0xE5, 0xDB, 0xC6), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEA, 0xE4, 0xD7), 0.04f, Hex32(0xD6, 0xCA, 0xB2), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xE9), 0.04f, Hex32(0xEE, 0xE6, 0xD4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x83, 0x7A), 0.06f, Hex32(0x5B, 0x4B, 0x42), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x83, 0x7D, 0x78), 0.05f, Hex32(0x4E, 0x44, 0x3E), -1f, 0.05f);
                                }
                            }
                            else
                            {
                                // U-346: Cathedral nave N: muted antique terracotta brick (desat 0.80)
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x5A, 0x44), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.04f, Hex32(0xE4, 0xDA, 0xC6), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEA, 0xE4, 0xD7), 0.04f, Hex32(0xD8, 0xCC, 0xB4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEE, 0xE4), 0.04f, Hex32(0xE8, 0xDF, 0xCC), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.05f, Hex32(0x46, 0x54, 0x66), -1f, 0.04f);
                                }
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            // Nave N pitched Gothic slate roof (#4A586A matte slate + deep ridge #354150, removing pale grey concrete steps)
                            skin = GetSkinMat("tx-stone", Hex32(0x4A, 0x58, 0x6A), 0.92f, 0.56f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0x93, 0x9F, 0xAD), 0.06f, Hex32(0x46, 0x54, 0x66), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x35, 0x41, 0x50), -1f, 0.03f);
                            }
                        }
                    }
                    else if (isPilotisTower) // L21 Pilotis Tower (U-43, U-83, Concrete intro, U21/2-ART.md): mid-century architectural concrete pilotis tower (P, 60 m) + warm terracotta brick market hall (M, 15 m) w/ timber-tile roof
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = bid == "P"
                                ? GetSkinMat("tx-concrete", Hex32(0xB8, 0xB3, 0xA9), 0.86f)
                                : GetSkinMat("tx-stone", Hex32(0xD6, 0xCC, 0xBA), 0.90f);
                            if (m.go != null && bid == "P")
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0xAE, 0xA9, 0x9F), -1f, 0.04f);
                        }
                        else if (k == "concrete")
                        {
                            // 6 exposed ground-floor pilotis columns: raw cast concrete one stop deeper (#A7A39A) w/ capital (#BDB8AE) & plinth (#8C877E) so TNT targets pop cleanly at 393 px
                            skin = GetSkinMat("tx-concrete", Hex32(0xA7, 0xA3, 0x9A), 0.86f, 0.58f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.05f, Hex32(0xBD, 0xB8, 0xAE), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0x8C, 0x87, 0x7E), -1f, 0.04f);
                            }
                        }
                        else if (k == "a1mdC")
                        {
                            // Transfer slab between pilotis and 16-floor brise-soleil shaft
                            skin = GetSkinMat("tx-concrete", Hex32(0xC2, 0xBD, 0xB4), 0.86f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.05f, Hex32(0xE2, 0xDC, 0xD1), -1f, 0.04f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xE2, 0xD9, 0xC6), 0.90f);
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            // U-346: Market hall M: muted terracotta brick (desat 0.80) contrasting cleanly against textured concrete tower P
                            skin = GetSkinMat("tx-brick", Hex32(0xBE, 0x5E, 0x44), 0.80f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEA, 0xE1, 0xCE), -1f, 0.04f);
                        }
                        else if (k == "g7uShin")
                        {
                            // Market hall M warm timber-terracotta roof (replaces pale stepped beige #C59775/#966A58)
                            skin = GetSkinMat("tx-wood", Hex32(0x8E, 0x4F, 0x2D), 0.45f, 0.54f, 0.03f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x97, 0x75), 0.07f, Hex32(0x9E, 0x5A, 0x34), -1f, 0.03f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.07f, Hex32(0x6E, 0x44, 0x28), -1f, 0.03f);
                            }
                        }
                    }
                    else if (isShellHall) // L22 Shell Hall (U-43, U-83, U22/2-ART.md): waterfront hotel tower (T, 60 m) + 3-sail white shell concert hall (S, 20 m) + warm terracotta ferry terminal w/ slate sawtooth roof (F, 16 m)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "T")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB8, 0xB3, 0xA9), 0.86f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBD), 0.05f, Hex32(0xAC, 0xA7, 0x9D), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA6, 0xA2, 0x9A), 0.86f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.05f, Hex32(0xBE, 0xB9, 0xAE), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBD), 0.05f, Hex32(0x8E, 0x89, 0x80), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC4, 0xBF, 0xB6), 0.86f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.05f, Hex32(0xE6, 0xE0, 0xD5), -1f, 0.04f);
                            }
                        }
                        else if (bid == "S")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xCF, 0xC6, 0xB4), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0xCE, 0xC1), 0.05f, Hex32(0xC7, 0xBC, 0xA6), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCE, 0xBA), 0.90f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xDF, 0xD3), 0.05f, Hex32(0xE0, 0xD7, 0xC5), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0xCE, 0xC1), 0.05f, Hex32(0xC5, 0xB9, 0xA2), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0xA2, 0xB3), 0.05f, Hex32(0x3B, 0x5C, 0x73), -1f, 0.16f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE0, 0xD8, 0xC6), 0.90f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF0, 0xEB), 0.04f, Hex32(0xEC, 0xE6, 0xD8), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xFA, 0xF6), 0.04f, Hex32(0xF6, 0xF3, 0xEC), -1f, 0.05f);
                                }
                            }
                        }
                        else // bid == "F": Ferry Terminal (2nd cluster, warm brick + slate sawtooth roof + concrete piers)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD4, 0xCB, 0xB8), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0xCE, 0xC1), 0.05f, Hex32(0xC9, 0xBE, 0xA8), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x9E, 0xA5, 0xAE), 0.86f, 0.58f, 0.04f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x92, 0x99, 0xA3), -1f, 0.04f);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB8, 0xBF, 0xC7), 0.86f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0xAB, 0xB3, 0xBC), -1f, 0.04f);
                            }
                            else if (k == "bk" || k == "bkw")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xBE, 0x62, 0x4A), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAF, 0xD1, 0xE2), 0.05f, Hex32(0x52, 0x84, 0xA2), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0xE4, 0xDF, 0xD4), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                // Folded sawtooth slate-blue roof (#5E6E7D) + clerestory skylight glass
                                skin = GetSkinMat("tx-stone", Hex32(0x5E, 0x6E, 0x7D), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x94, 0xA0, 0xAA), 0.04f, Hex32(0x54, 0x64, 0x74), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xAF, 0xBA), 0.04f, Hex32(0x68, 0x7B, 0x8C), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x4A, 0x59, 0x68), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAF, 0xD1, 0xE2), 0.05f, Hex32(0x56, 0x8A, 0xA8), -1f, 0.16f);
                                }
                            }
                        }
                    }
                    else if (isTealCurtain) // L23 Teal Curtain (U-43, U-83, U23/2-ART.md): 64 m slanted-crown teal glass tower (G) on 4 bright concrete piers over dark lobby + twin warm cream-and-terracotta retail podiums (A/B)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "G")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB4, 0xB9, 0xC0), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.05f, Hex32(0xAA, 0xB0, 0xB8), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // Crisp bright architectural concrete columns popping cleanly against deep teal-slate lobby recess
                                skin = GetSkinMat("tx-concrete", Hex32(0xC2, 0xC7, 0xCE), 0.88f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.05f, Hex32(0xA4, 0xAB, 0xB4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE7, 0xEC, 0xF1), 0.05f, Hex32(0xDC, 0xE3, 0xEB), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC4, 0xCC, 0xD4), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x76, 0x93, 0x9D), 0.05f, Hex32(0x2A, 0x46, 0x52), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.04f, Hex32(0xB8, 0xC0, 0xC8), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE7, 0xEC, 0xF1), 0.04f, Hex32(0xDD, 0xE4, 0xEC), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xE8, 0xEE, 0xF4), -1f, 0.05f);
                                }
                            }
                        }
                        else // bid == "A" or "B": Retail podiums (warm cream limestone pilasters + terracotta brick walls + reflective shop windows + lively awnings)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD6, 0xCE, 0xBC), 0.90f);
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xEC, 0xE4, 0xD0), 0.90f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF0, 0xE5), 0.04f, Hex32(0xEF, 0xE7, 0xD4), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0xCF, 0xC7, 0xB6), -1f, 0.04f);
                                }
                            }
                            else if (k == "g7uGwPier")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE6, 0xDE, 0xC8), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEF, 0xE7, 0xD4), -1f, 0.04f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = bid == "A"
                                    ? GetSkinMat("tx-brick", Hex32(0xC6, 0x6A, 0x4E), 0.80f)
                                    : GetSkinMat("tx-brick", Hex32(0xB4, 0x5A, 0x42), 0.80f);
                                if (m.go != null)
                                {
                                    if (bid == "A") RetintKdMatches(m.go, m.mr, Hex32(0x73, 0xC3, 0xC2), 0.05f, Hex32(0x2D, 0xA8, 0x9E), -1f, 0.05f);
                                    else RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xAB, 0x93), 0.05f, Hex32(0xE6, 0x6B, 0x42), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x42, 0x64, 0x78), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.04f, Hex32(0xE8, 0xDF, 0xCB), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF8, 0xF3), 0.04f, Hex32(0xF7, 0xF1, 0xE4), -1f, 0.04f);
                                }
                            }
                        }
                    }
                    else if (isCivicSteps) // L24 Civic Steps (HARD, U-43, U24/2-ART.md): architectural concrete tower (C) w/ dark rear lobby recess & bright -x pilotis + dressed limestone civic steps & brushed flagpoles (g7uStep) + cooler rear office wings (O1/O2)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "C")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAE, 0xB3, 0xBA), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x9E, 0xA4, 0xAC), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // Crisp bright concrete pilotis columns & ground walls so exposed -x columns pop cleanly against dark lobby (#2B3542) when rotated
                                skin = GetSkinMat("tx-concrete", Hex32(0xB4, 0xB9, 0xC0), 0.88f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x8B, 0x92, 0x9B), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD1, 0xD4, 0xD7), 0.04f, Hex32(0xB2, 0xB8, 0xC0), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0xDC, 0xE0), 0.04f, Hex32(0xCB, 0xD0, 0xD6), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE0, 0xE2, 0xE4), 0.04f, Hex32(0xC2, 0xC6, 0xCC), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC2, 0xC6, 0xCC), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x7E, 0x8B), 0.05f, Hex32(0x2B, 0x35, 0x42), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x8E, 0x96, 0xA0), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xEE, 0xF0), 0.04f, Hex32(0xD6, 0xD9, 0xDD), -1f, 0.04f);
                                }
                            }
                            else if (k == "g7uStep")
                            {
                                // Dressed limestone grand civic stairs & cheek walls (#B8B2A6 / #E6E2DA) + metallic brushed-silver empty flagpoles
                                skin = GetSkinMat("tx-stone", Hex32(0xB8, 0xB2, 0xA6), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0xD8, 0xD3), 0.04f, Hex32(0xCF, 0xCA, 0xC0), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEB, 0xE8), 0.04f, Hex32(0xE6, 0xE2, 0xDA), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.04f, Hex32(0xDC, 0xE4, 0xEC), -1f, 0.22f);
                                }
                            }
                        }
                        else // bid == "O1" or "O2": Rear office wings (slightly cooler architectural concrete to separate depth from tower C)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA4, 0xB0, 0xBC), 0.86f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0x96, 0xA3, 0xB0), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA6, 0xB2, 0xBE), 0.86f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.04f, Hex32(0x88, 0x95, 0xA2), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.04f, Hex32(0xC0, 0xCB, 0xD6), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB4, 0xC0, 0xCC), 0.86f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.05f, Hex32(0x27, 0x34, 0x42), -1f, 0.14f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.04f, Hex32(0xCF, 0xD8, 0xE0), -1f, 0.04f);
                                }
                            }
                        }
                    }
                    else if (isTramDepot) // L25 Tram Depot (Barrels intro, U-43, U25/2-ART.md): neutral concrete clock-water tower (D) so red barrels pop + historic terracotta brick tram yard (Y) w/ glass sawtooth roof + brick rail shed (R); tank barrels untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "D")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB0, 0xB3, 0xB8), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x9C, 0xA1, 0xA8), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // Neutral mid-warm stone piers behind the 4 bright #FF3B30 explosive barrels for instant 393 px readability below terracotta brick tower D
                                skin = GetSkinMat("tx-stone", Hex32(0x8C, 0x88, 0x82), 0.90f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x74, 0x70, 0x6A), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0xDD, 0xE1), 0.04f, Hex32(0xD8, 0xCE, 0xBC), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD4, 0xC8, 0xB4), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF0, 0xEE, 0xE9), 0.04f, Hex32(0xE0, 0xD5, 0xC0), -1f, 0.04f);
                            }
                        }
                        else if (bid == "Y") // Tram Yard: historic terracotta brick + dark red-tile sawtooth roof + reflective glass skylights
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD4, 0xCA, 0xB8), 0.90f);
                            }
                            else if (k == "g7uGwPier")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x58, 0x40), 0.80f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEA, 0xE1, 0xCE), -1f, 0.04f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xBC, 0x5E, 0x44), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x42, 0x68, 0x82), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x72, 0x78), 0.05f, Hex32(0x36, 0x3E, 0x48), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEA, 0xE1, 0xCE), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xEA, 0xE3), 0.05f, Hex32(0xE6, 0xDC, 0xC6), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                // Sawtooth roof slab & dark terracotta-red pitches + reflective glass skylights (#4A82A6 -> WindowGlass largeCurtain)
                                skin = GetSkinMat("tx-stone", Hex32(0x8C, 0x34, 0x24), 0.92f, 0.54f, 0.03f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBA, 0xEB, 0xFE), 0.05f, Hex32(0x4A, 0x82, 0xA6), -1f, 0.22f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB8, 0x76, 0x63), 0.05f, Hex32(0x8C, 0x34, 0x24), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x7D, 0x69), 0.05f, Hex32(0x9E, 0x3F, 0x2C), -1f, 0.03f);
                                }
                            }
                        }
                        else // bid == "R": Rail Shed (earthy historic brick so the 2 foreground #FF3B30 red barrels pop sharply)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD2, 0xC8, 0xB6), 0.90f);
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD2, 0xBE), 0.90f);
                            }
                            else if (k == "bk" || k == "bkw")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xAE, 0x54, 0x3E), 0.80f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x42, 0x68, 0x82), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE6, 0xDC, 0xC8), -1f, 0.04f);
                                }
                            }
                            else if (k == "g7uShin")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0x82, 0x38, 0x28), 0.92f, 0.54f, 0.03f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x7D, 0x69), 0.06f, Hex32(0x8E, 0x3D, 0x2C), -1f, 0.03f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.06f, Hex32(0x54, 0x28, 0x1E), -1f, 0.03f);
                                }
                            }
                        }
                    }
                    else if (isHarbourControl) // L26 Harbour Control (Normal + Keep, U-43, U26/2-ART.md): architectural concrete control tower (H) + industrial concrete port warehouses (K1/K2) w/ vibrant maritime shipping containers; protected blue clinic (B) untouched
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "H")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAC, 0xB6, 0xC2), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0x94, 0xA0, 0xAE), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // U-346: crisp white-grey structural concrete piers matching ivory-white tower H
                                skin = GetSkinMat("tx-concrete", Hex32(0xBC, 0xC6, 0xD0), 0.90f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0x90, 0x9C, 0xAA), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.05f, Hex32(0xE8, 0xEE, 0xF4), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xDC, 0xE2, 0xE8), 0.92f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.05f, Hex32(0xF0, 0xF4, 0xF8), -1f, 0.05f);
                            }
                        }
                        else if (bid == "K1") // Port Container Warehouse 1: cool industrial concrete + vibrant red/cobalt/amber/teal shipping containers
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAE, 0xB7, 0xC2), 0.90f);
                            }
                            else if (k == "g7uGwPier")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB8, 0xC3, 0xCF), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDC, 0xE3, 0xEB), -1f, 0.04f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC9, 0xD3, 0xDE), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x3A, 0x5E, 0x78), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE2, 0xE8, 0xF0), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x98, 0xA3, 0xB0), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEA, 0xE4), 0.05f, Hex32(0xDC, 0xE3, 0xEB), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x62, 0x70, 0x80), 0.05f, Hex32(0x33, 0x41, 0x55), -1f, 0.20f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0x90, 0x83), 0.05f, Hex32(0xDC, 0x3B, 0x32), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0xBA, 0xDB), 0.05f, Hex32(0x25, 0x63, 0xEB), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF1, 0xD5, 0x83), 0.05f, Hex32(0xF0, 0xA5, 0x1A), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x88, 0xCC, 0xAD), 0.05f, Hex32(0x0D, 0x94, 0x88), -1f, 0.18f);
                                }
                            }
                        }
                        else if (bid == "K2") // Port Container Warehouse 2: warm-grey concrete to separate cleanly from K1 + vibrant cobalt/orange/amber shipping containers
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB8, 0xB4, 0xAC), 0.90f);
                            }
                            else if (k == "bk")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC4, 0xBF, 0xB7), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE6, 0xE2, 0xDA), -1f, 0.04f);
                            }
                            else if (k == "bkw")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xD4, 0xCF, 0xC7), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x3A, 0x5E, 0x78), -1f, 0.16f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xEB, 0xE7, 0xE0), -1f, 0.04f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x9E, 0xA4, 0xAC), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEA, 0xE4), 0.05f, Hex32(0xE4, 0xE1, 0xDA), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x62, 0x70, 0x80), 0.05f, Hex32(0x33, 0x41, 0x55), -1f, 0.20f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0xBA, 0xDB), 0.05f, Hex32(0x25, 0x63, 0xEB), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xB3, 0x83), 0.05f, Hex32(0xEA, 0x6A, 0x20), -1f, 0.18f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF1, 0xD5, 0x83), 0.05f, Hex32(0xF0, 0xA5, 0x1A), -1f, 0.18f);
                                }
                            }
                        }
                    }
                    else if (isCrownExchange) // L27 Crown Exchange (Normal, U-43, U27/2-ART.md): cantilevered exchange tower (X) + luminous azure glass hall (G) + cool civic concrete annex (A)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "X")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAE, 0xB6, 0xC0), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x8E, 0x98, 0xA4), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // U-346: dark charcoal-steel ground target piers matching dark steel tower X
                                skin = GetSkinMat("tx-steel", Hex32(0x47, 0x54, 0x64), 0.82f, 0.62f, 0.16f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x32, 0x3D, 0x4B), 0.60f, 0.18f, "tx-steel", 0.82f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.05f, Hex32(0xB8, 0xC2, 0xCE), 0.66f, 0.16f, "tx-steel", 0.84f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-steel", Hex32(0x3E, 0x4A, 0x58), 0.82f, 0.64f, 0.18f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF3, 0xF1), 0.05f, Hex32(0xC8, 0xD1, 0xDC), 0.68f, 0.18f, "tx-steel", 0.84f);
                            }
                        }
                        else if (bid == "G") // Wide flat Glass Hall directly under the +5 m crown overhang: pale concrete/aluminum frame + radiant azure WindowGlass curtain panels
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB6, 0xC0, 0xCA), 0.90f);
                            }
                            else if (k == "g7uGwPier")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC8, 0xD2, 0xDC), 0.88f, 0.60f, 0.06f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB2, 0xC0, 0xCE), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBA, 0xEB, 0xFE), 0.05f, Hex32(0x2C, 0x9A, 0xD4), -1f, 0.24f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE7, 0xEC, 0xF1), 0.05f, Hex32(0xE2, 0xE8, 0xF0), -1f, 0.12f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x16, 0xBE, 0xE5), 0.05f, Hex32(0x4B, 0x70, 0x8A), -1f, 0.16f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xCE, 0xD6, 0xE0), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE7, 0xEC, 0xF1), 0.05f, Hex32(0xE4, 0xEA, 0xF0), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x98, 0xA4, 0xB3), -1f, 0.14f);
                                }
                            }
                        }
                        else if (bid == "A") // Cool civic concrete annex (16 m) separated cleanly from warm-limestone tower X
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA8, 0xB3, 0xBF), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0x8C, 0x97, 0xA4), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x98, 0xA6, 0xB4), 0.88f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0x7C, 0x8A, 0x98), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.05f, Hex32(0xCD, 0xD6, 0xDF), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB0, 0xBC, 0xC8), 0.88f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.05f, Hex32(0xDD, 0xE4, 0xEC), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.05f, Hex32(0x3A, 0x4C, 0x60), -1f, 0.14f);
                                }
                            }
                        }
                    }
                    else if (isTankFarm) // L28 Tank Farm (Hard, U-43, U28/2-ART.md): industrial concrete process tower piers (P), weathered terracotta brick pump house (W) & brick water tower w/ wood-toned barrel & steel cap (WT), circular tank pads (T1/T2)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "P")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA8, 0xB2, 0xBC), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x85, 0x91, 0x9E), -1f, 0.05f);
                            }
                            else if (k == "concrete")
                            {
                                // U-346: warm golden-sandstone structural piers matching limestone tower P
                                skin = GetSkinMat("tx-stone", Hex32(0xB8, 0x96, 0x5E), 0.88f, 0.60f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x8E, 0x72, 0x46), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.05f, Hex32(0xDC, 0xC4, 0x96), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xC8, 0xA8, 0x70), 0.88f, 0.62f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xEF, 0xF0), 0.05f, Hex32(0xE6, 0xCF, 0xA0), -1f, 0.05f);
                            }
                        }
                        else if (bid == "T1" || bid == "T2")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB4, 0xBE, 0xC8), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x8E, 0x9A, 0xA8), -1f, 0.05f);
                            }
                        }
                        else if (bid == "W" || bid == "WT")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB2, 0xB9, 0xC0), 0.88f, 0.56f, 0.05f);
                            }
                            else if (k == "bk")
                            {
                                // U-346: muted earthy terracotta brick (desat 0.80, red barrels pop cleanly)
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x58, 0x40), 0.80f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xCF, 0xC2, 0xB0), -1f, 0.05f);
                            }
                            else if (k == "bkw")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xC0, 0x62, 0x48), 0.80f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xCF, 0xC2, 0xB0), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x7A, 0x4A, 0x3A), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB9, 0x75, 0x4B), 0.05f, Hex32(0x8A, 0x52, 0x3E), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x94, 0xA3, 0xB8), -1f, 0.22f);
                                    if (bid == "WT")
                                    {
                                        // Rooftop water tower steel trestle + conical slate-steel roof (#475569) & weathered timber tank drum (#A45A3F)
                                        RetintKdMatches(m.go, m.mr, Hex32(0x90, 0x9C, 0xAC), 0.05f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                                        RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCC, 0xD3), 0.05f, Hex32(0xB2, 0x6C, 0x4C), 0.56f, 0.05f, "tx-wood", 0.35f);
                                    }
                                }
                            }
                        }
                    }
                    else if (isCarParkTower) // L29 Car Park Tower (Rest, U-43, U29/2-ART.md): 70s ribbon-window office tower (O) + 6-level open concrete car park w/ spiral ramp & glossy miniature cars (C) + clean modern concrete ticket kiosk (V)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "O")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAA, 0xB4, 0xBF), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x88, 0x94, 0xA2), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // Load-bearing ground piers separating clearly below the #DCE2E9 ribbon-window tower shaft
                                skin = GetSkinMat("tx-concrete", Hex32(0x98, 0xA4, 0xB2), 0.88f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x76, 0x83, 0x91), -1f, 0.04f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.05f, Hex32(0xC6, 0xCF, 0xD9), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB8, 0xC3, 0xCE), 0.88f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.05f, Hex32(0xE2, 0xE8, 0xF0), -1f, 0.05f);
                            }
                        }
                        else if (bid == "C") // 6-level open concrete car park + helical spiral ramp + 38 colorful glossy miniature cars
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA6, 0xB1, 0xBE), 0.90f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x84, 0x90, 0x9E), -1f, 0.04f);
                            }
                            else if (k == "concrete")
                            {
                                // 60 round cylindrical concrete garage columns clearly distinct from bright deck fascias
                                skin = GetSkinMat("tx-concrete", Hex32(0x9D, 0xA9, 0xB7), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.05f, Hex32(0x9D, 0xA9, 0xB7), 0.56f, 0.05f, "tx-concrete", 0.88f);
                            }
                            else if (k == "a1mdC")
                            {
                                // Poured parking-deck concrete (#BEC8D4) contrasting against crisp precast fascias (#E4EAF0), helical ramp steps (#B4C0CD), bright lane markings (#F8FAFC), & vibrant glossy cars
                                skin = GetSkinMat("tx-concrete", Hex32(0xBE, 0xC8, 0xD4), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xDA, 0xE2), 0.04f, Hex32(0xBE, 0xC8, 0xD4), 0.56f, 0.04f, "tx-concrete", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.03f, Hex32(0xE4, 0xEA, 0xF0), 0.58f, 0.05f, "tx-concrete", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xE2, 0xE9), 0.04f, Hex32(0xB4, 0xC0, 0xCD), 0.56f, 0.04f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.04f, Hex32(0xA6, 0xB2, 0xC0), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFC, 0xFD, 0xFE), 0.025f, Hex32(0xF8, 0xFA, 0xFC), -1f, 0.06f);
                                    // Vibrant glossy miniature cars (U29/2-ART.md palette) + tinted automotive windshields
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0x8D, 0x8D), 0.05f, Hex32(0xEF, 0x44, 0x44), 0.62f, 0.34f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xCE, 0x3B), 0.05f, Hex32(0xF5, 0x9E, 0x0B), 0.62f, 0.34f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0xBD, 0xFB), 0.05f, Hex32(0x25, 0x63, 0xEB), 0.62f, 0.34f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x47, 0xDD, 0xBD), 0.05f, Hex32(0x10, 0xB9, 0x81), 0.62f, 0.34f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0x91, 0xCB), 0.05f, Hex32(0xEC, 0x48, 0x99), 0.62f, 0.34f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.05f, Hex32(0x24, 0x38, 0x4C), 0.60f, 0.42f);
                                }
                            }
                        }
                        else if (bid == "V") // Clean modern concrete ticket kiosk (replaces raw red brick to match U29/2-ART.md: body #D4D7DC, slate canopy #64748B, sky-blue booth glass #3898CE)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xAB, 0xB5, 0xC0), 0.90f);
                            }
                            else if (k == "bk")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xC8, 0xCE, 0xD4), 0.88f, 0.58f, 0.04f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDC, 0xE2, 0xE8), -1f, 0.05f);
                            }
                            else if (k == "bkw")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xD4, 0xD7, 0xDC), 0.88f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE6, 0xEB, 0xF0), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x38, 0x98, 0xCE), -1f, 0.24f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x64, 0x74, 0x8B), 0.86f, 0.56f, 0.08f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0xB4, 0xC3), 0.05f, Hex32(0x52, 0x62, 0x76), -1f, 0.12f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x9A, 0xA6, 0xB4), -1f, 0.14f);
                                }
                            }
                        }
                    }
                    else if (isLiftBridge) // L30 Lift Bridge (Boss, U-43, U30/2-ART.md): twin harbour lift towers (T1 open piers + T2 rugged ashlar stone armor), high connecting beam (S), cool concrete quay warehouse (Q), weathered terracotta brick harbour workshop w/ dark slate pitched roof & skylights (Y)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (bid == "T1" || bid == "T2")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA8, 0xB2, 0xBC), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x85, 0x91, 0x9E), -1f, 0.05f);
                            }
                            else if (k == "concrete")
                            {
                                // Structural ground piers (#94A3B8) matching U30/2-ART.md
                                skin = GetSkinMat("tx-concrete", Hex32(0x94, 0xA3, 0xB8), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0x64, 0x74, 0x8B), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.05f, Hex32(0xB8, 0xC4, 0xD0), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xB4, 0xC0, 0xCC), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xF5, 0xF8), 0.05f, Hex32(0xDC, 0xE4, 0xEC), -1f, 0.05f);
                            }
                            else if (k == "g7uLbStone")
                            {
                                // Rugged ashlar harbour stone cladding (#A8A29E) w/ dark stone joints (#78716C) replacing raw pale beige on T2 armored base
                                skin = GetSkinMat("tx-stone", Hex32(0xA8, 0xA2, 0x9E), 0.80f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xB6, 0xB2, 0xAE), 0.05f, Hex32(0x78, 0x71, 0x6C), 0.56f, 0.05f, "tx-stone", 0.80f);
                            }
                        }
                        else if (bid == "S" && k == "g7uLbStone")
                        {
                            // High top connecting girder beam between T1 & T2 matching the twin concrete towers
                            skin = GetSkinMat("tx-concrete", Hex32(0x98, 0xA7, 0xB8), 0.88f, 0.56f, 0.05f);
                            if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xB6, 0xB2, 0xAE), 0.05f, Hex32(0x64, 0x74, 0x8B), 0.56f, 0.22f, "tx-steel", 0.80f);
                        }
                        else if (bid == "Q")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA6, 0xB1, 0xBC), 0.88f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0x84, 0x90, 0x9E), -1f, 0.05f);
                            }
                            else if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x8F, 0x9E, 0xAE), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0x6B, 0x7B, 0x8C), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE3, 0xE7, 0xEB), 0.05f, Hex32(0xB8, 0xC4, 0xD0), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA8, 0xB4, 0xC2), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.05f, Hex32(0xD4, 0xDD, 0xE6), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.05f, Hex32(0x47, 0x55, 0x69), -1f, 0.22f);
                                }
                            }
                        }
                        else if (bid == "Y")
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xAE, 0x9F, 0x92), 0.80f, 0.56f, 0.05f);
                            }
                            else if (k == "g7uGwPier")
                            {
                                // U-212 art: weathered harbour kiln-brick (desat 0.82 -> earthy terracotta near #B65C44) so nearby #FF3B30 red barrels pop cleanly
                                skin = GetSkinMat("tx-brick", Hex32(0xB6, 0x5C, 0x44), 0.82f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDF, 0xD4, 0xC2), 0.56f, 0.05f, "tx-stone", 0.90f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xC4, 0x68, 0x4E), 0.82f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xDF, 0xD4, 0xC2), 0.56f, 0.05f, "tx-stone", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x72, 0x78), 0.05f, Hex32(0x4E, 0x5A, 0x68), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0x52, 0x5D, 0x6B), 0.80f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x7D, 0x69), 0.05f, Hex32(0x5E, 0x54, 0x50), 0.56f, 0.05f, "tx-stone", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB8, 0x76, 0x63), 0.05f, Hex32(0x4E, 0x46, 0x43), 0.56f, 0.05f, "tx-stone", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBA, 0xEB, 0xFE), 0.05f, Hex32(0x4A, 0x82, 0xA6), -1f, 0.22f);
                                }
                            }
                        }
                        else if (bid == "P") // U-212: front-left harbour brick shop balancing Y — earthy terracotta brick + sandstone gable roof (clear contrast vs T2 grey ashlar stone) + maritime awning
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xAE, 0x9F, 0x92), 0.80f, 0.56f, 0.05f);
                            }
                            else if (k == "bk")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x5E, 0x46), 0.82f, 0.56f, 0.05f);
                                if (m.go != null) RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE4, 0xDA, 0xC9), 0.56f, 0.05f, "tx-stone", 0.90f);
                            }
                            else if (k == "bkw")
                            {
                                skin = GetSkinMat("tx-brick", Hex32(0xC2, 0x6A, 0x50), 0.82f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, Hex32(0xE4, 0xDA, 0xC9), 0.56f, 0.05f, "tx-stone", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.05f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0xA3, 0xC5), 0.05f, Hex32(0x3E, 0x76, 0x94), -1f, 0.06f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF8, 0xF3), 0.05f, Hex32(0xF5, 0xEF, 0xE4), -1f, 0.05f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD2, 0xC8, 0xB8), 0.88f, 0.56f, 0.05f);
                            }
                            else if (k == "g7uShin")
                            {
                                // Warm coastal sandstone shingle roof preserving high contrast in front of T2's dark ashlar base
                                skin = GetSkinMat("tx-stone", Hex32(0xC6, 0xB0, 0x8E), 0.86f, 0.54f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0x6A, 0x58), 0.05f, Hex32(0x5E, 0x47, 0x3C), 0.56f, 0.05f, "tx-stone", 0.84f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xB5, 0x91), 0.05f, Hex32(0xD8, 0xC7, 0xAB), 0.56f, 0.05f, "tx-stone", 0.88f);
                                }
                            }
                        }
                        else if (bid == "E1" || bid == "E2") // U-347: twin concrete harbour winch houses matching T1/T2 — harbour concrete cores/cladding (#98A7B8/#CBD5E1, eliminates terracotta brick core/debris flash), deep crimson pitched roofs (#991B1B/#7F1D1D w/ tx-stone), cast-iron sheaves & shutters (#475569 tx-steel), steel hubs (#94A3B8), brass accents (#EAB308), reflective harbour windows (#34516A)
                        {
                            if (k == "base")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA8, 0xB2, 0xBC), 0.88f, 0.56f, 0.05f);
                            }
                            else if (k == "g7uGwPier" || k == "bk")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x98, 0xA7, 0xB8), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xB9, 0xC5), 0.04f, Hex32(0x98, 0xA7, 0xB8), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x88, 0x96), 0.04f, Hex32(0x72, 0x80, 0x8E), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                }
                            }
                            else if (k == "g7uGwWall" || k == "bkw")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xCB, 0xD5, 0xE1), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD5, 0xDE), 0.04f, Hex32(0xCB, 0xD5, 0xE1), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xB9, 0xC5), 0.04f, Hex32(0x98, 0xA7, 0xB8), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x49, 0x56, 0x66), 0.04f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xA5, 0x2A), 0.04f, Hex32(0xEA, 0xB3, 0x08), -1f, 0.22f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x40, 0x60, 0x79), 0.04f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xCB, 0xD5, 0xE1), 0.88f, 0.56f, 0.05f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD5, 0xDE), 0.04f, Hex32(0xCB, 0xD5, 0xE1), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA8, 0x32, 0x26), 0.04f, Hex32(0x99, 0x1B, 0x1B), 0.56f, 0.05f, "tx-stone", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7E, 0x22, 0x1C), 0.04f, Hex32(0x7F, 0x1D, 0x1D), -1f, 0.05f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x49, 0x56, 0x66), 0.04f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xA5, 0x2A), 0.04f, Hex32(0xEA, 0xB3, 0x08), -1f, 0.22f);
                                    var wheelHubMat = GetSkinMat("tx-steel", Hex32(0x94, 0xA3, 0xB8), 0.80f, 0.56f, 0.22f, true);
                                    var corniceMat = GetSkinMat("tx-concrete", Hex32(0xE5, 0xEC, 0xF2), 0.88f, 0.56f, 0.05f, true);
                                    m.go.GetComponentsInChildren(true, tmpSkinRends);
                                    for (int r = 0; r < tmpSkinRends.Count; r++)
                                    {
                                        var kr = tmpSkinRends[r];
                                        if (kr == null || kr == m.mr || kr.sharedMaterial == null) continue;
                                        Color c = kr.sharedMaterial.color;
                                        float dTrim = Mathf.Abs(c.r - 0xE6 / 255f) + Mathf.Abs(c.g - 0xEB / 255f) + Mathf.Abs(c.b - 0xF0 / 255f);
                                        if (dTrim <= 0.04f)
                                            kr.sharedMaterial = kr.gameObject.name == "kd cyl" ? wheelHubMat : corniceMat;
                                    }
                                }
                            }
                        }
                        else if (bid == "U" && k == "base") // U-347: harbour courtyard paving slab (textured stone pavers, crisp grout bed, painted quay border)
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0x9C, 0x96, 0x8C), 0.88f, 0.56f, 0.05f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xA4, 0x9D, 0x90), 0.04f, Hex32(0x94, 0x8E, 0x84), 0.56f, 0.05f, "tx-concrete", 0.88f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xC9, 0xC3, 0xB6), 0.04f, Hex32(0xC6, 0xBE, 0xAE), 0.56f, 0.04f, "tx-stone", 0.88f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xD6, 0xD1, 0xC5), 0.04f, Hex32(0xD5, 0xCE, 0xC0), 0.56f, 0.04f, "tx-stone", 0.90f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xE9, 0xB9, 0x3D), 0.04f, Hex32(0xE2, 0xB2, 0x32), 0.56f, 0.06f, "tx-concrete", 0.82f);
                            }
                        }
                    }
                    else if (isStarDome) // U-342: L31 Star Dome — heritage Siena brick rotunda A, honey-cedar wings B/C, warm russet towers D/E, limestone outer towers F/G & textured slate roofs (0 neon #FF3000, 0 colliders)
                    {
                        SkinStarDome31Block(m, k, ref skin);
                    }
                    else if (isTheBullet) // U-342: L32 The Bullet — limestone observatory A + brushed silver-titanium dome (no blown-out white), heritage brick cottages B/C + terracotta tile roofs, oiled oak hall S + slate roof
                    {
                        SkinTheBullet32Block(m, k, ref skin);
                    }
                    else if (isShellHall33) // U-192: L33 Shell Hall textured concrete/gravel roof deck, parapet trim & rooftop HVAC/duct props (0 colliders)
                    {
                        SkinShellHall33Block(m, k, ref skin);
                    }
                    else if (isRivetDepot) // U-342: L34 Rivet Depot — riveted gunmetal-steel/concrete tower A, kiln-terracotta brick rail depots B/C/S (clearly distinct from red barrels), sage doors & corrugated zinc-slate roofs
                    {
                        SkinRivetDepot34Block(m, k, ref skin);
                    }
                    else if (isGrandStage) // U-342: L35 Grand Stage — warm Venetian terracotta colonnade F, Beaux-Arts limestone fly tower/wings A/R/D, textured slate roofs & patinated bronze finials (keep blue untouched)
                    {
                        SkinGrandStage35Block(m, k, ref skin);
                    }
                    else if (isHarbourCrane) // U-342: L36 Harbour Crane — gunmetal gantry truss + ochre cab A, weathered hull barge S, heritage brick warehouses B/C, warm terracotta apartments D/E, coastal limestone F/G & slate roofs
                    {
                        SkinHarbourCrane36Block(m, k, ref skin);
                    }
                    else if (isOfficeRow) // L37 Office Row ground floors (U-43, U37/2-ART.md PA1 + U-211): T slate-concrete target piers vs deep teal lobby glass; O1-O3 matching shopfronts
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xD0, 0xC2), 0.92f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0xC8, 0xC2, 0xB6), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0xC8, 0xC2, 0xB6), -1f, 0.04f);
                            }
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // Structural target piers (+x 3+3 TNT) in medium slate-concrete so they read immediately against light tower fins and dark glass lobby
                                skin = GetSkinMat("tx-concrete", Hex32(0x78, 0x87, 0x96), 0.86f, 0.56f, 0.04f);
                                if (m.go != null)
                                    RetintOfficeRowGround(m.go, m.mr, bid);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xE6, 0xEA, 0xEF), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.04f, Hex32(0xEE, 0xF2, 0xF6), 0.56f, 0.04f, "tx-concrete", 0.92f);
                            }
                        }
                        else
                        {
                            if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0x7D, 0x8B, 0x99), 0.86f, 0.56f, 0.04f);
                                if (m.go != null)
                                    RetintOfficeRowGround(m.go, m.mr, bid);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xE4, 0xE8, 0xEE), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.04f, Hex32(0xEE, 0xF2, 0xF6), 0.56f, 0.04f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.04f, Hex32(0x3A, 0x4D, 0x5E), 0.56f, 0.06f, "tx-concrete", 0.86f);
                                }
                            }
                        }
                    }
                    else if (isBracedTower) // L38 Braced Tower ground floors (U-43, U38/2-ART.md PA1): T dark gunmetal steel vs 1 bright formwork concrete target pier; H stone-bronze shopfront; K cream-stone hotel plinth
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xD6, 0xCF, 0xC2), 0.92f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0xC8, 0xC2, 0xB6), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0xC8, 0xC2, 0xB6), -1f, 0.04f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBD), 0.05f, Hex32(0xC8, 0xC2, 0xB6), -1f, 0.04f);
                            }
                        }
                        else if (bid == "T")
                        {
                            if (k == "steel")
                            {
                                skin = GetSkinMat("tx-steel", Hex32(0x3A, 0x49, 0x5B), 0.82f, 0.56f, 0.22f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xA3, 0xAD, 0xBA), 0.04f, Hex32(0x47, 0x55, 0x69), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x8F, 0x98, 0xA3), 0.04f, Hex32(0x2E, 0x3B, 0x4E), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xCB, 0xD7), 0.04f, Hex32(0x64, 0x74, 0x8B), 0.56f, 0.22f, "tx-steel", 0.80f);
                                }
                            }
                            else if (k == "concrete")
                            {
                                // Bright warm formwork concrete pier (+x target): maximum contrast against dark charcoal steel & marine glass
                                skin = GetSkinMat("tx-concrete", Hex32(0xED, 0xE8, 0xDC), 0.88f, 0.58f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.04f, Hex32(0xD4, 0xCE, 0xC0), 0.56f, 0.04f, "tx-concrete", 0.88f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.04f, Hex32(0xF2, 0xED, 0xE2), 0.58f, 0.04f, "tx-concrete", 0.88f);
                                }
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-steel", Hex32(0x47, 0x55, 0x69), 0.82f, 0.56f, 0.20f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0x6C, 0x7A, 0x88), 0.04f, Hex32(0x26, 0x3B, 0x4F), -1f, 0.22f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x8F, 0x98, 0xA3), 0.04f, Hex32(0x33, 0x41, 0x55), 0.56f, 0.22f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEF, 0xF2, 0xF5), 0.04f, Hex32(0x6B, 0x7B, 0x8E), 0.56f, 0.18f, "tx-steel", 0.80f);
                                }
                            }
                        }
                        else if (bid == "H")
                        {
                            if (k == "concrete" || k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCC, 0xB8), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xD8, 0xDE), 0.04f, Hex32(0xDF, 0xD3, 0xBF), 0.56f, 0.04f, "tx-stone", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.04f, Hex32(0x9A, 0x7B, 0x56), 0.56f, 0.14f, "tx-stone", 0.86f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.04f, Hex32(0xEF, 0xE7, 0xD8), 0.56f, 0.04f, "tx-stone", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.04f, Hex32(0x2E, 0x47, 0x5C), -1f, 0.22f);
                                }
                            }
                        }
                        else if (bid == "K")
                        {
                            if (k == "concrete" || k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xE5, 0xD8, 0xC5), 0.90f, 0.56f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xDF, 0xDD, 0xD7), 0.04f, Hex32(0xEC, 0xE2, 0xD2), 0.56f, 0.04f, "tx-stone", 0.90f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0xC2, 0xBD), 0.04f, Hex32(0x5A, 0x4B, 0x41), 0.56f, 0.14f, "tx-stone", 0.86f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.04f, Hex32(0xF1, 0xE9, 0xDC), 0.56f, 0.04f, "tx-stone", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x93, 0xAD, 0xBD), 0.04f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                }
                            }
                        }
                    }
                    else if (isBlockParty) // L39 Block Party (U-43, U39/2-ART.md PA1): 9 distinct weekend-market heritage brick tones (0 neon red clipping) + limestone quoins + reflective windows + vibrant striped awnings
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCE, 0xBC), 0.92f);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xEA, 0xE2, 0xD2), 0.92f, 0.56f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF0, 0xE5), 0.04f, Hex32(0xEE, 0xE6, 0xD6), 0.56f, 0.04f, "tx-stone", 0.92f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.04f, Hex32(0x8E, 0x9B, 0xAA), 0.56f, 0.16f, "tx-steel", 0.82f);
                            }
                        }
                        else if (k == "bk" || k == "bkw")
                        {
                            Color wallCol;
                            float desat = 0.86f;
                            switch (bid)
                            {
                                case "A1": wallCol = Hex32(0xC6, 0x61, 0x42); desat = 0.82f; break; // warm terracotta
                                case "A2": wallCol = Hex32(0xD6, 0x9C, 0x45); desat = 0.88f; break; // mustard ochre
                                case "A3": wallCol = Hex32(0x7B, 0x9A, 0x74); desat = 0.88f; break; // sage olive brick
                                case "B1": wallCol = Hex32(0xCD, 0x6D, 0x60); desat = 0.84f; break; // dusty coral brick
                                case "B2": wallCol = Hex32(0x5E, 0x89, 0x9E); desat = 0.88f; break; // coastal slate-blue
                                case "B3": wallCol = Hex32(0xD4, 0xAE, 0x74); desat = 0.88f; break; // warm sandstone
                                case "C1": wallCol = Hex32(0xB8, 0x5A, 0x3F); desat = 0.80f; break; // kiln heritage brick
                                case "C2": wallCol = Hex32(0x94, 0x63, 0x74); desat = 0.86f; break; // muted plum-berry
                                default:   wallCol = Hex32(0xDE, 0xC5, 0x8A); desat = 0.88f; break; // C3 butter-cream
                            }
                            skin = GetSkinMat("tx-brick", wallCol, desat, 0.56f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.04f, Hex32(0xF1, 0xEB, 0xDF), 0.56f, 0.04f, "tx-stone", 0.92f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xAE, 0xCA, 0xD7), 0.04f, Hex32(0x34, 0x51, 0x6A), -1f, 0.22f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x73, 0xC3, 0xC2), 0.05f, Hex32(0x2A, 0x9D, 0x9B), -1f, 0.06f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xE5, 0xAB, 0x93), 0.05f, Hex32(0xD8, 0x6E, 0x4E), -1f, 0.06f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x7D), 0.05f, Hex32(0xE2, 0xB1, 0x36), -1f, 0.06f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xDE, 0x7D, 0x73), 0.05f, Hex32(0xC9, 0x4E, 0x47), -1f, 0.06f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF8, 0xF3), 0.04f, Hex32(0xFB, 0xF7, 0xEE), -1f, 0.05f);
                            }
                        }
                    }

                    else if (isTwinStage) // L40 Twin Stage ground floors (U-237 UX 30/12): crisp bright ivory-cream travertine podium separated by bright bronze collar from moss-teal glass shaft
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-concrete", Hex32(0xE8, 0xDF, 0xCE), 0.92f, 0.74f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC0, 0xBB), 0.05f, Hex32(0xD2, 0xB0, 0x72), 0.74f, 0.16f, "tx-steel", 0.84f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0xC0, 0xC7), 0.05f, Hex32(0xD2, 0xB0, 0x72), 0.74f, 0.16f, "tx-steel", 0.84f);
                            }
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // 4 target ground piers (4+4 TNT): crisp bright cream-ivory podium piers clearly separated from moss-teal shaft
                                skin = GetSkinMat("tx-concrete", Hex32(0xFC, 0xF7, 0xEC), 0.92f, 0.78f, 0.04f);
                                if (m.go != null)
                                    RetintTwinStageGround(m.go, m.mr, true);
                            }
                            else if (k == "a1mdC")
                            {
                                // Bright champagne-bronze podium cornice clearly dividing cream lobby base from moss-teal curtain shaft
                                skin = GetSkinMat("tx-steel", Hex32(0xD8, 0xB2, 0x6A), 0.80f, 0.76f, 0.28f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF4, 0xF1, 0xED), 0.05f, Hex32(0xD8, 0xB2, 0x6A), 0.76f, 0.28f, "tx-steel", 0.80f);
                            }
                        }
                        else if (bid == "S")
                        {
                            if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xF9, 0xF2, 0xE4), 0.92f, 0.76f, 0.04f);
                                if (m.go != null)
                                    RetintTwinStageGround(m.go, m.mr, false);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-steel", Hex32(0xD4, 0xAE, 0x68), 0.80f, 0.76f, 0.26f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF9, 0xFB), 0.05f, Hex32(0xD4, 0xAE, 0x68), 0.76f, 0.26f, "tx-steel", 0.82f);
                            }
                        }
                    }
                    else if (isHarbourHall) // L41 Harbour Hall (U-237, U41/2-ART.md PA1): T limestone piers + timber-glass lobby; H muted heritage brick piers + cream arches + 4 verdigris patina copper vaults
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xE6, 0xDC, 0xCA), 0.92f, 0.66f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x8D, 0x7D), 0.05f, Hex32(0xB8, 0x8B, 0x72), 0.66f, 0.04f, "tx-stone", 0.90f);
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // 4 target ground piers (2+2 TNT on +X): bright honed limestone piers with terracotta kerb & timber-glass shopfront
                                skin = GetSkinMat("tx-concrete", Hex32(0xF5, 0xEE, 0xDF), 0.90f, 0.68f, 0.04f);
                                if (m.go != null)
                                    RetintHarbourHallGround(m.go, m.mr);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xF6, 0xEF, 0xE2), 0.92f, 0.68f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF8, 0xF4, 0xED), 0.05f, Hex32(0xF6, 0xEF, 0xE2), 0.68f, 0.04f, "tx-stone", 0.92f);
                            }
                        }
                        else if (bid == "H")
                        {
                            if (k == "bk")
                            {
                                // Warm muted heritage harbour brick piers (desat 0.90 removes harsh neon orange) + sunlit cream limestone arches
                                skin = GetSkinMat("tx-brick", Hex32(0xB4, 0x62, 0x4A), 0.90f, 0.66f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF6, 0xF1), 0.04f, Hex32(0xF8, 0xF2, 0xE6), 0.68f, 0.04f, "tx-stone", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDD), 0.04f, Hex32(0xEF, 0xE6, 0xD6), 0.68f, 0.04f, "tx-stone", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xEA), 0.04f, Hex32(0xF4, 0xEC, 0xDC), 0.68f, 0.04f, "tx-stone", 0.92f);
                                }
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", Hex32(0xEC, 0xE4, 0xD4), 0.92f, 0.68f, 0.04f);
                            }
                            else if (k == "g7uRoofK")
                            {
                                skin = GetSkinMat("tx-steel", Hex32(0x3B, 0x6D, 0x64), 0.80f, 0.66f, 0.22f);
                                if (m.go != null)
                                    SkinHarbourHallVaultBay(m);
                            }
                        }
                    }
                    else if (isBackCourt) // L42 Back Court (U-237 UX 30/12): lifted silver-granite front (+22-25%) vs bright sunlit ivory rear & W1/W2
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            Color bCol = (bid == "W1" || bid == "W2") ? Hex32(0xF9, 0xF1, 0xDF)
                                : bid == "F" ? Hex32(0xA4, 0xAB, 0xB6)
                                : Hex32(0xCC, 0xD0, 0xD5);
                            skin = GetSkinMat("tx-concrete", bCol, 0.92f, (bid == "W1" || bid == "W2") ? 0.90f : 0.74f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xB0, 0xB3, 0xB6), 0.05f, bid == "F" ? Hex32(0x98, 0xA0, 0xAB) : Hex32(0xB6, 0xBC, 0xC4), 0.74f, 0.04f, "tx-concrete", 0.92f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xC5, 0xB5), 0.05f, Hex32(0xF5, 0xEA, 0xD4), 0.90f, 0.04f, "tx-concrete", 0.92f);
                            }
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // Rear courtyard target piers (Unity z > 0) in luminous sunlit ivory (#FFF9EE, hemi 0.94) vs lifted cool silver granite front piers (#A2A9B4)
                                bool isRearPier = m.spawn.z > 0f;
                                skin = isRearPier
                                    ? GetSkinMat("tx-concrete", Hex32(0xFF, 0xF9, 0xEE), 0.94f, 0.94f, 0.04f)
                                    : GetSkinMat("tx-concrete", Hex32(0xA2, 0xA9, 0xB4), 0.92f, 0.74f, 0.06f);
                                if (m.go != null)
                                    RetintBackCourtTowerGround(m, isRearPier);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xD6, 0xD4, 0xCE), 0.92f, 0.76f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEC, 0xDD), 0.05f, Hex32(0xEA, 0xE2, 0xD2), 0.84f, 0.04f, "tx-concrete", 0.92f);
                                    BuildBackCourtAmberAtrium(m);
                                }
                            }
                        }
                        else if (bid == "F")
                        {
                            if (k == "concrete" || k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xA0, 0xA7, 0xB2), 0.92f, 0.74f, 0.06f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xB0, 0xB3, 0xB6), 0.05f, Hex32(0x98, 0x9F, 0xAA), 0.74f, 0.06f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xC3, 0xC0), 0.05f, Hex32(0xB6, 0xBD, 0xC6), 0.74f, 0.06f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xCA, 0xD0), 0.05f, Hex32(0xAC, 0xB3, 0xBC), 0.74f, 0.06f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xE2, 0xDC, 0xD1), 0.05f, Hex32(0xCE, 0xD3, 0xDA), 0.76f, 0.05f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xEC, 0xEF, 0xF2), 0.05f, Hex32(0xD4, 0xD9, 0xE0), 0.76f, 0.05f, "tx-concrete", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0x7C, 0x8A, 0x9C), 0.05f, Hex32(0x2A, 0x66, 0x5E), -1f, 0.24f);
                                }
                            }
                        }
                        else if (bid == "W1" || bid == "W2")
                        {
                            if (k == "concrete" || k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xFF, 0xF8, 0xEB), 0.94f, 0.92f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xC5, 0xB5), 0.05f, Hex32(0xF6, 0xEC, 0xD8), 0.90f, 0.04f, "tx-concrete", 0.94f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xEC, 0xDD), 0.05f, Hex32(0xFF, 0xF9, 0xEC), 0.92f, 0.04f, "tx-concrete", 0.94f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF6, 0xF1), 0.05f, Hex32(0xFF, 0xFB, 0xF2), 0.94f, 0.04f, "tx-concrete", 0.94f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xAD, 0xA0, 0x8D), 0.05f, Hex32(0x2D, 0x63, 0x5C), -1f, 0.24f);
                                }
                            }
                        }
                    }
                    else if (isFuelYard) // L43 Fuel Yard (U-237, U43/2-ART.md PA1): cool concrete + gunmetal steel lobby base + dark reflective glass + +X hazard landing apron so 11 red fuel tanks pop at maximum contrast (0 red/orange clutter)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-concrete", Hex32(0xC6, 0xCF, 0xD8), 0.92f, 0.72f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0x9C, 0xA7, 0xB1), 0.05f, Hex32(0xB8, 0xC2, 0xCC), 0.72f, 0.04f, "tx-concrete", 0.92f);
                                if (bid == "T2")
                                    BuildFuelYardLandingApron(m);
                            }
                        }
                        else if (k == "concrete")
                        {
                            // Medium gunmetal steel corner piers & cool concrete lobby trim + crystal-clear translucent showroom glass revealing the 11 red fuel tanks inside
                            skin = GetSkinMat("tx-steel", Hex32(0x5E, 0x6D, 0x7C), 0.80f, 0.78f, 0.18f);
                            if (m.go != null)
                                RetintFuelYardGround(m.go, m.mr);
                        }
                        else if (k == "a1mdC")
                        {
                            // Crisp gunmetal steel transfer collar cleanly anchoring the lobby podium to the cool precast tower shaft
                            skin = GetSkinMat("tx-steel", Hex32(0x56, 0x65, 0x75), 0.80f, 0.78f, 0.20f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xF3, 0xDA, 0x83), 0.06f, Hex32(0x56, 0x65, 0x75), 0.78f, 0.20f, "tx-steel", 0.80f);
                        }
                    }
                    else if (isArcadeFront) // L44 Arcade Front (U-237, U44/2-ART.md PA1): warm golden-limestone 2-story arcade A w/ forest-green awnings & slate roof vs cream-bronze Art Deco tower T (0 red brick, 0 keep blue)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", bid == "A" ? Hex32(0xDC, 0xCD, 0xB2) : Hex32(0xDF, 0xD3, 0xBC), 0.92f, 0.78f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0xAD, 0x87), 0.05f, Hex32(0xC8, 0xB6, 0x98), 0.78f, 0.04f, "tx-stone", 0.92f);
                                if (bid == "A")
                                    BuildArcadeFrontStreetApron(m);
                            }
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // Art Deco ivory-cream limestone ground lobby piers (revealed cleanly after Wave 1 clears arcade A)
                                skin = GetSkinMat("tx-stone", Hex32(0xEC, 0xE2, 0xCF), 0.92f, 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintArcadeFrontTowerGround(m.go, m.mr);
                            }
                            else if (k == "a1mdC")
                            {
                                // Antique bronze transfer belt cleanly crowning the 10 m arched lobby of T
                                skin = GetSkinMat("tx-steel", Hex32(0xB3, 0x87, 0x4C), 0.80f, 0.78f, 0.24f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF8, 0xF3), 0.05f, Hex32(0xED, 0xE4, 0xD3), 0.82f, 0.04f, "tx-stone", 0.92f);
                            }
                        }
                        else if (bid == "A")
                        {
                            if (k == "bk")
                            {
                                // Warm honey-limestone arcade piers (slightly richer than wall panels so Wave-1 TNT targets read clearly, 0 red brick)
                                skin = GetSkinMat("tx-stone", Hex32(0xD6, 0xBA, 0x8A), 0.92f, 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF6, 0xF2, 0xEA), 0.05f, Hex32(0xEF, 0xE5, 0xD1), 0.84f, 0.04f, "tx-stone", 0.92f);
                            }
                            else if (k == "bkw")
                            {
                                // Warm straw-gold heritage limestone arcade wall panels (#DFC697) + forest-green awnings (#2F6E56) + deep teal-slate arched glass (#2B4D60)
                                skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xC6, 0x97), 0.92f, 0.84f, 0.04f);
                                if (m.go != null)
                                    RetintArcadeFrontShopWall(m.go, m.mr);
                            }
                            else if (k == "a1mdB")
                            {
                                // Carved ochre-limestone cornice slabs separating Floor 1 & Floor 2 of arcade A
                                skin = GetSkinMat("tx-stone", Hex32(0xC6, 0xAC, 0x7E), 0.92f, 0.82f, 0.04f);
                            }
                        }
                    }
                    else if (isGlassKeep) // L45 Glass Keep (U-237, U45/2-ART.md PA1): silver-seafoam glass tower G w/ platinum frame & warm concrete piers + cream limestone office A + honey-sandstone corner B (0 keep blue, 0 raw red brick)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            Color bCol = bid == "A" ? Hex32(0xDD, 0xD4, 0xC3)
                                : bid == "B" ? Hex32(0xD3, 0xC5, 0xAE)
                                : Hex32(0xDD, 0xD6, 0xCA);
                            skin = GetSkinMat("tx-stone", bCol, 0.92f, 0.80f, 0.04f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.05f, Hex32(0xC6, 0xCF, 0xD8), 0.80f, 0.14f, "tx-steel", 0.78f);
                        }
                        else if (bid == "G")
                        {
                            if (k == "concrete")
                            {
                                // Warm light architectural concrete ground piers clearly readable inside the breakable glass shell
                                skin = GetSkinMat("tx-concrete", Hex32(0xD6, 0xCF, 0xC5), 0.88f, 0.80f, 0.05f);
                                if (m.go != null)
                                    RetintGlassKeepGround(m.go, m.mr, false);
                            }
                            else if (k == "a1mdC")
                            {
                                // Satin platinum transfer slab & recessed deep-teal lobby core glass
                                skin = GetSkinMat("tx-steel", Hex32(0xCF, 0xD8, 0xE2), 0.78f, 0.80f, 0.18f);
                                if (m.go != null)
                                    RetintGlassKeepGround(m.go, m.mr, true);
                            }
                        }
                        else if (bid == "A" || bid == "B")
                        {
                            bool isB = bid == "B";
                            if (k == "g7uGwPier")
                            {
                                // A: warm cream limestone piers; B: warmer sandstone piers (differentiated cleanly from A & G)
                                skin = GetSkinMat("tx-stone", isB ? Hex32(0xD0, 0xBE, 0x9F) : Hex32(0xE2, 0xD9, 0xC7), 0.92f, isB ? 0.80f : 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, isB ? Hex32(0xDE, 0xCD, 0xB2) : Hex32(0xEC, 0xE4, 0xD4), 0.82f, 0.04f, "tx-stone", 0.92f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-stone", isB ? Hex32(0xDE, 0xCD, 0xB2) : Hex32(0xEC, 0xE4, 0xD4), 0.92f, isB ? 0.82f : 0.84f, 0.04f);
                                if (m.go != null)
                                    RetintGlassKeepAnnexWall(m.go, m.mr, isB);
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", isB ? Hex32(0xC2, 0xAE, 0x8E) : Hex32(0xD5, 0xCB, 0xB8), 0.92f, 0.80f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x9A, 0xA6, 0xB2), 0.78f, 0.16f, "tx-steel", 0.80f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF5, 0xF0), 0.05f, isB ? Hex32(0xE8, 0xDC, 0xC6) : Hex32(0xF2, 0xEC, 0xDF), 0.84f, 0.04f, "tx-stone", 0.92f);
                                }
                            }
                        }
                    }
                    else if (isNightMarket) // L46 Night Market (U-237 + U-298(2)): >=50% warm cream plaster walls (5/7 stalls C0/B2/L2/B3/L3) + desaturated muted terracotta (B1/L1) + +28% brighter & half-thick honey-oak timber bands so 26 red TNT bundles pop clearly
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        bool isBrickStall = bid == "B1" || bid == "L1";
                        bool isSoftSand = bid == "B3" || bid == "L3";
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDF, 0xD5, 0xC3), 0.92f, 0.82f, 0.04f);
                            if (bid == "C0" && m.go != null)
                                BuildNightMarketPlaza(m);
                        }
                        else if (k == "bk")
                        {
                            // U-298(2): +28% brighter warm honey-oak corner timber (#A68262 vs old #6E4932) + corner bands thinned to 50% height (0 collider change)
                            skin = GetSkinMat("tx-wood", Hex32(0xA6, 0x82, 0x62), 0.78f, 0.80f, 0.04f);
                            if (m.go != null)
                            {
                                Color bandCol = isBrickStall ? Hex32(0xAE, 0x8B, 0x6E) : Hex32(0x9A, 0x76, 0x58);
                                var bandMat = GetSkinMat("tx-wood", bandCol, 0.78f, 0.78f, 0.04f);
                                var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                                for (int ri = 0; ri < mrs.Length; ri++)
                                {
                                    var r = mrs[ri];
                                    if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                                    if (ColorDiff(r.sharedMaterial.color, Hex32(0xED, 0xE9, 0xE2)) <= 0.05f)
                                    {
                                        r.sharedMaterial = bandMat;
                                        Vector3 ls = r.transform.localScale;
                                        r.transform.localScale = new Vector3(ls.x, ls.y * 0.5f, ls.z);
                                    }
                                }
                            }
                        }
                        else if (k == "bkw")
                        {
                            if (isBrickStall)
                                skin = GetSkinMat("tx-brick", Hex32(0xB8, 0x84, 0x74), 0.86f, 0.80f, 0.04f); // U-298(2): desaturated ~25-35% dusty terracotta so red TNT stands out
                            else if (isSoftSand)
                                skin = GetSkinMat("tx-stone", Hex32(0xEF, 0xE3, 0xC8), 0.92f, 0.85f, 0.04f); // U-298(2): warm sand-cream plaster (lifts cream wall area to >70%)
                            else
                                skin = GetSkinMat("tx-stone", Hex32(0xF3, 0xEA, 0xDC), 0.92f, 0.86f, 0.04f); // warm ivory cream plaster
                            if (m.go != null)
                                RetintNightMarketWall(m, bid);
                        }
                        else if (k == "a1mdB")
                        {
                            // U-298(2): +28% brighter honey-oak floor belt, visually thinned to 55% height on child mesh (physics BoxCollider untouched)
                            Color beltCol = isBrickStall ? Hex32(0xB0, 0x8A, 0x6C)
                                : isSoftSand ? Hex32(0xB8, 0x97, 0x70)
                                : Hex32(0xAD, 0x89, 0x68);
                            skin = GetSkinMat("tx-wood", beltCol, 0.78f, 0.80f, 0.04f);
                            if (m.mr != null)
                            {
                                Vector3 ms = m.mr.transform.localScale;
                                m.mr.transform.localScale = new Vector3(ms.x, ms.y * 0.55f, ms.z);
                            }
                        }
                        else if (k == "g7uShin")
                        {
                            // Deep charcoal-slate pitched roof tiles (#565E6D) + under-eave amber night-market lanterns
                            skin = GetSkinMat("tx-stone", Hex32(0x56, 0x5E, 0x6D), 0.90f, 0.76f, 0.08f);
                            if (m.go != null)
                                SkinNightMarketRoof(m, bid);
                        }
                    }
                    else if (isCrownTower) // L47 Crown Tower (U-237, U47/2-ART.md PA1): bright ivory piers & bronze-trimmed lobby for tower T + 3 stepped warm sandstone galleries D1-D3 (#D7C8B2) w/ deep slate-teal glass & bronze awning on D3 (0 raw red brick, 0 keep blue)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            Color bCol = bid == "T" ? Hex32(0xDD, 0xD6, 0xC9) : Hex32(0xD5, 0xC8, 0xB3);
                            skin = GetSkinMat("tx-stone", bCol, 0.92f, 0.80f, 0.04f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xBD, 0xB2), 0.05f, Hex32(0xC9, 0xC1, 0xB3), 0.78f, 0.04f, "tx-stone", 0.92f);
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                // Bright load-bearing ivory piers (#F0ECE4) clearly separated from recessed warm-stone lobby (#A89E90) & bronze-framed glass
                                skin = GetSkinMat("tx-pier", Hex32(0xF0, 0xEC, 0xE4), 0.86f, 0.86f, 0.05f);
                                if (m.go != null)
                                    RetintCrownTowerGroundPier(m.go, m.mr);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xE8, 0xE3, 0xDA), 0.88f, 0.84f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF8, 0xF5), 0.05f, Hex32(0xF2, 0xEE, 0xE6), 0.86f, 0.04f, "tx-concrete", 0.90f);
                            }
                        }
                        else if (bid == "D1" || bid == "D2" || bid == "D3")
                        {
                            Color wallCol = bid == "D1" ? Hex32(0xDA, 0xCC, 0xB6) : bid == "D2" ? Hex32(0xD5, 0xC5, 0xAE) : Hex32(0xCF, 0xBE, 0xA4);
                            Color pierCol = bid == "D1" ? Hex32(0xCF, 0xC0, 0xA8) : bid == "D2" ? Hex32(0xC9, 0xB8, 0x9E) : Hex32(0xC3, 0xB0, 0x94);
                            Color slabCol = bid == "D1" ? Hex32(0xC6, 0xB6, 0x9C) : bid == "D2" ? Hex32(0xC0, 0xAF, 0x95) : Hex32(0xB9, 0xA6, 0x8B);
                            Color trimCol = bid == "D1" ? Hex32(0xEA, 0xE0, 0xCE) : bid == "D2" ? Hex32(0xE6, 0xDB, 0xC7) : Hex32(0xE2, 0xD5, 0xBF);

                            if (k == "g7uGwPier")
                            {
                                skin = GetSkinMat("tx-stone", pierCol, 0.92f, 0.80f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, trimCol, 0.84f, 0.04f, "tx-stone", 0.92f);
                            }
                            else if (k == "g7uGwWall")
                            {
                                skin = GetSkinMat("tx-stone", wallCol, 0.92f, 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintCrownTowerGalleryWall(m.go, m.mr, trimCol);
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", slabCol, 0.92f, 0.80f, 0.04f);
                                if (m.go != null)
                                {
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF7, 0xF4, 0xED), 0.05f, trimCol, 0.84f, 0.04f, "tx-stone", 0.92f);
                                    RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0xD1, 0xD8), 0.05f, Hex32(0x8B, 0x80, 0x74), 0.76f, 0.14f, "tx-steel", 0.80f);
                                }
                            }
                        }
                    }
                    else if (isSpiralRow) // L49 Spiral Row (U-237, U49/2-ART.md PA1): 5-building warm-to-light spiral gradient W1 terracotta #CE7E5E -> S1 light honey #E8C98A -> W2 honey gold #E3B463 -> S2 sandstone #EAD8B7 -> T limestone #F2EDE2 + verdigris lantern #499488 (0 keep blue, 0 barrel red, 0 colliders)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        if (k == "base")
                        {
                            Color bCol = bid == "T" ? Hex32(0xDC, 0xD4, 0xC6) : Hex32(0xD8, 0xCC, 0xB8);
                            skin = GetSkinMat("tx-stone", bCol, 0.92f, 0.80f, 0.04f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xCF, 0xC5), 0.05f, Hex32(0xC8, 0xBF, 0xB0), 0.80f, 0.04f, "tx-stone", 0.92f);
                        }
                        else if (bid == "T")
                        {
                            if (k == "concrete")
                            {
                                skin = GetSkinMat("tx-pier", Hex32(0xF0, 0xEA, 0xE0), 0.88f, 0.86f, 0.05f);
                                if (m.go != null)
                                    RetintSpiralRowGroundPier(m.go, m.mr);
                            }
                            else if (k == "a1mdC")
                            {
                                skin = GetSkinMat("tx-concrete", Hex32(0xEA, 0xE4, 0xD8), 0.90f, 0.84f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xFD, 0xFB, 0xF8), 0.05f, Hex32(0xF4, 0xEF, 0xE6), 0.86f, 0.04f, "tx-concrete", 0.90f);
                            }
                        }
                        else if (bid == "W1" || bid == "W2" || bid == "S1" || bid == "S2")
                        {
                            bool isW1 = bid == "W1";
                            bool isW2 = bid == "W2";
                            bool isS1 = bid == "S1";
                            string wallTex = isW1 ? "tx-brick" : "tx-stone";
                            float wallDesat = isW1 ? 0.70f : isW2 ? 0.82f : isS1 ? 0.84f : 0.88f;
                            float pierDesat = isW1 ? 0.74f : isW2 ? 0.84f : isS1 ? 0.86f : 0.90f;
                            Color wallCol = isW1 ? Hex32(0xCE, 0x7E, 0x5E) : isW2 ? Hex32(0xE3, 0xB4, 0x63) : isS1 ? Hex32(0xE8, 0xC9, 0x8A) : Hex32(0xEA, 0xD8, 0xB7);
                            Color pierCol = isW1 ? Hex32(0xBF, 0x6E, 0x4F) : isW2 ? Hex32(0xD3, 0xA3, 0x52) : isS1 ? Hex32(0xDA, 0xB9, 0x78) : Hex32(0xDD, 0xD0, 0xB4);
                            Color slabCol = isW1 ? Hex32(0xE2, 0xD3, 0xBE) : isW2 ? Hex32(0xE9, 0xDC, 0xC4) : isS1 ? Hex32(0xEC, 0xE2, 0xCE) : Hex32(0xEF, 0xE7, 0xD8);
                            Color trimCol = isW1 ? Hex32(0xEF, 0xE6, 0xD8) : isW2 ? Hex32(0xF2, 0xE8, 0xD6) : isS1 ? Hex32(0xF3, 0xEB, 0xDC) : Hex32(0xF5, 0xEF, 0xE4);
                            Color awnCol = (isW1 || isW2) ? Hex32(0xB8, 0x5C, 0x3A) : Hex32(0x5E, 0x7F, 0x6E);

                            if (k == "bk")
                            {
                                skin = GetSkinMat(wallTex, pierCol, pierDesat, 0.80f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE9, 0xE2), 0.05f, trimCol, 0.84f, 0.04f, "tx-stone", 0.92f);
                            }
                            else if (k == "bkw")
                            {
                                skin = GetSkinMat(wallTex, wallCol, wallDesat, 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintSpiralRowHouseWall(m.go, m.mr, trimCol, awnCol);
                            }
                            else if (k == "a1mdB")
                            {
                                skin = GetSkinMat("tx-stone", slabCol, 0.90f, 0.82f, 0.04f);
                                if (m.go != null)
                                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF7, 0xF2), 0.05f, trimCol, 0.84f, 0.04f, "tx-stone", 0.92f);
                            }
                        }
                    }
                    else if (isLanternStreet) // L51 Lantern Street (U-301, U51/1-GD-SPEC.md §3/§8): European half-timbered old town — heritage brick ground shops (#BD5B42/#C6674B), 6 warm pastel stucco facades matching each townhouse half, reflective WindowGlass upper panes, glowing amber street lanterns, alternating terracotta & blue-slate pitched roofs, cobblestone street & low stone flowerbeds (0 colliders, 0 keep blue, 0 barrel red)
                    {
                        string bid = m.d != null ? (m.d.bid ?? "") : "";
                        LanternStreetHousePalette(bid, m.spawn.x, out Color stuccoCol, out Color roofCol, out _);
                        if (k == "base")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xDB, 0xD0, 0xBC), 0.92f, 0.82f, 0.04f);
                            if (m.go != null)
                            {
                                RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0xD2, 0xBC), 0.05f, Hex32(0xE6, 0xD9, 0xBD), 0.86f, 0.04f, "tx-stone", 0.92f);
                                RetintKdMatches(m.go, m.mr, Hex32(0xB3, 0xA7, 0x91), 0.05f, Hex32(0xB8, 0xAC, 0x96), 0.82f, 0.05f, "tx-stone", 0.90f);
                                RetintKdMatches(m.go, m.mr, Hex32(0x9C, 0x90, 0x7C), 0.05f, Hex32(0x98, 0x8C, 0x78), 0.78f, 0.04f, "tx-stone", 0.92f);
                                if (bid == "A2" || bid == "B2")
                                    BuildLanternStreetPlanters(m, bid == "A2" ? -3.2f : 3.2f);
                            }
                        }
                        else if (k == "bk")
                        {
                            // U-346: kiln terracotta ground brick (desat 0.84, default hemi eliminates plastic red clipping)
                            skin = GetSkinMat("tx-brick", Hex32(0xAE, 0x50, 0x3A), 0.84f, -1f, 0.04f);
                            if (m.go != null)
                                RetintLanternStreetGround(m.go, m.mr);
                        }
                        else if (k == "bkw")
                        {
                            skin = GetSkinMat("tx-brick", Hex32(0xB6, 0x58, 0x40), 0.84f, -1f, 0.04f);
                            if (m.go != null)
                                RetintLanternStreetGround(m.go, m.mr);
                        }
                        else if (k == "a1mdB")
                        {
                            skin = GetSkinMat("tx-stone", Hex32(0xE2, 0xD6, 0xBE), 0.90f, 0.84f, 0.04f);
                        }
                        else if (k == "wpost")
                        {
                            skin = GetSkinMat("tx-wood", Hex32(0x6D, 0x4A, 0x34), 0.65f, 0.78f, 0.05f);
                            if (m.go != null)
                                RetintKdMatches(m.go, m.mr, Hex32(0x42, 0x2A, 0x1C), 0.05f, Hex32(0x52, 0x36, 0x24), 0.74f, 0.05f, "tx-wood", 0.66f);
                        }
                        else if (k == "mdW")
                        {
                            skin = GetSkinMat("tx-wood", Hex32(0x78, 0x53, 0x3A), 0.68f, 0.78f, 0.05f);
                        }
                        else if (k == "wwall")
                        {
                            skin = GetSkinMat("tx-stone", stuccoCol, 0.92f, 0.85f, 0.04f);
                            if (m.go != null)
                                RetintLanternStreetUpper(m.go, m.mr);
                        }
                        else if (k == "g7uL51Roof")
                        {
                            bool isRedRoof = roofCol.r > roofCol.b + 0.10f;
                            skin = isRedRoof
                                ? GetSkinMat("tx-brick", roofCol, 0.86f, -1f, 0.05f)
                                : GetSkinMat("tx-stone", roofCol, 0.86f, 0.80f, 0.06f);
                            if (m.go != null)
                                RetintLanternStreetRoof(m.go, m.mr);
                        }
                    }

                    if (skin != null)
                        m.mr.sharedMaterial = skin;
                }
                else if (!m.keep && !m.prop && !m.def.glass
                      && !((slot >= 1 && slot <= 30) || isStarDome || isTheBullet || isShellHall33 || isRivetDepot || isGrandStage || isHarbourCrane || isOfficeRow || isBracedTower || isBlockParty || isTwinStage || isHarbourHall || isBackCourt || isFuelYard || isArcadeFront || isGlassKeep || isNightMarket || isCrownTower || isSpiralRow || isLanternStreet))
                {
                    // U-346: Generic future-proof kiln brick & red-roof taming for L55/L61/L69 and all future levels (L52+)
                    SkinGenericNewLevelBlock(m, k);
                }

                // U-43 visual fix: stand upright horizontal protruding "kd cyl" arch discs on wall panels (all slots, visual-only)
                if (!m.keep && !m.prop && !m.def.glass && !m.def.hide && m.go != null && m.d != null && (k == "wwall" || k == "bkw" || k == "g7uGwWall"))
                    FixWallArchDiscs(m);

                // Always remember each block's final rendered material so its fragments keep the exact same texture/skin
                if (m.d != null && m.mr.sharedMaterial != null)
                {
                    blockMatByData[m.d] = m.mr.sharedMaterial;
                    // U-180: Register architectural fragment facade spec (L28 verified first, then L20, L26, L27, L29)
                    if (!m.keep && !m.prop && !m.def.glass)
                    {
                        string bid = m.d.bid ?? "";
                        if (isTankFarm)
                        {
                            if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L28_P", style = 1, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x32, 0x4E, 0x6A), ledgeCol = Hex32(0xE6, 0xCF, 0xA0), accentCol = Hex32(0x43, 0x50, 0x5E) };
                            else if (k == "g7uTkCoreL" || k == "g7uTkCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L28_TK", style = 3, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x47, 0x55, 0x69), ledgeCol = Hex32(0xE6, 0xEC, 0xF2), accentCol = Hex32(0x52, 0x61, 0x73) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L28_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x47, 0x55, 0x69), ledgeCol = Hex32(0xDC, 0xC4, 0x96), accentCol = Hex32(0x5A, 0x66, 0x74) };
                        }
                        else if (isHarbourControl)
                        {
                            if (k == "g7uPtCore" && m.d.p.y >= 46f)
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L26_CAB", style = 1, winScale = 0.92f, ledgeScale = 1.15f, accent = 2.0f, winCol = Hex32(0x28, 0x8E, 0xC8), ledgeCol = Hex32(0xF4, 0xF7, 0xFA), accentCol = Hex32(0x38, 0x4B, 0x5E) };
                            else if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L26_H", style = 1, winScale = 0.95f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x36, 0x68, 0x8C), ledgeCol = Hex32(0xF4, 0xF7, 0xFA), accentCol = Hex32(0x38, 0x4B, 0x5E) };
                            else if (k == "g7uGwWall" || (bid == "K1" || bid == "K2") && (k == "bkw" || k == "a1mdB"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L26_K", style = 1, winScale = 1.35f, ledgeScale = 1.20f, accent = 0f, winCol = Hex32(0x3E, 0x62, 0x7D), ledgeCol = Hex32(0xEA, 0xE6, 0xDC), accentCol = Hex32(0x58, 0x66, 0x74) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L26_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x36, 0x62, 0x80), ledgeCol = Hex32(0xEC, 0xF0, 0xF5), accentCol = Hex32(0x38, 0x4B, 0x5E) };
                        }
                        else if (isCrownExchange)
                        {
                            if (k == "g7uXcCrown")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L27_CRN", style = 4, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x26, 0x3E, 0x56), ledgeCol = Hex32(0xC8, 0xD1, 0xDC), accentCol = Hex32(0x25, 0x2F, 0x3B) };
                            else if (k == "g7uPtCore" && bid == "A")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L27_A", style = 1, winScale = 0.96f, ledgeScale = 0.96f, accent = 0f, winCol = Hex32(0x38, 0x5B, 0x78), ledgeCol = Hex32(0xD8, 0xE0, 0xE8), accentCol = Hex32(0x5A, 0x69, 0x7B) };
                            else if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L27_X", style = 1, winScale = 0.96f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x38, 0x62, 0x7E), ledgeCol = Hex32(0xC8, 0xD1, 0xDC), accentCol = Hex32(0x2E, 0x38, 0x46) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L27_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x34, 0x51, 0x6A), ledgeCol = Hex32(0xB8, 0xC2, 0xCE), accentCol = Hex32(0x30, 0x3B, 0x48) };
                        }
                        else if (isCarParkTower)
                        {
                            if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L29_O", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2C, 0x4A, 0x64), ledgeCol = Hex32(0xEE, 0xF2, 0xF6), accentCol = Hex32(0x5B, 0x69, 0x78) };
                            else if (k == "a1mdC" || k == "concrete" || k == "a1mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L29_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2E, 0x47, 0x5C), ledgeCol = Hex32(0xE8, 0xEC, 0xF2), accentCol = Hex32(0x64, 0x72, 0x82) };
                        }
                        else if (isTwinSpireMinster)
                        {
                            if (k == "g7uCsCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L20_W", style = 5, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2B, 0x54, 0x82), ledgeCol = Hex32(0xF0, 0xE8, 0xD6), accentCol = Hex32(0x4A, 0x47, 0x43) };
                            else if (k == "g7uCsHead")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L20_H", style = 5, winScale = 0.92f, ledgeScale = 0.95f, accent = 1.0f, winCol = Hex32(0x4A, 0x47, 0x43), ledgeCol = Hex32(0xEE, 0xE6, 0xD4), accentCol = Hex32(0x46, 0x54, 0x66) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L20_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2B, 0x50, 0x7A), ledgeCol = Hex32(0xE8, 0xDF, 0xCB), accentCol = Hex32(0x52, 0x4E, 0x46) };
                        }
                        else if (isOfficeRow)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L37_T", style = 1, winScale = 0.96f, ledgeScale = 1.05f, accent = 1.0f, winCol = Hex32(0x36, 0x62, 0x80), ledgeCol = Hex32(0xF1, 0xF5, 0xF9), accentCol = Hex32(0xB8, 0x91, 0x6E) };
                            else if (k == "g7uPtCore" && bid == "O1")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L37_O1", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x34, 0x51, 0x6A), ledgeCol = Hex32(0xF0, 0xF4, 0xF8), accentCol = Hex32(0xB8, 0x91, 0x6E) };
                            else if (k == "g7uPtCore" && bid == "O2")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L37_O2", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x36, 0x62, 0x80), ledgeCol = Hex32(0xF0, 0xF4, 0xF8), accentCol = Hex32(0x63, 0x85, 0x91) };
                            else if (k == "g7uPtCore" && bid == "O3")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L37_O3", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x34, 0x51, 0x6A), ledgeCol = Hex32(0xF0, 0xF4, 0xF8), accentCol = Hex32(0xB4, 0x94, 0x72) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L37_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2E, 0x47, 0x5C), ledgeCol = Hex32(0xE6, 0xEA, 0xEF), accentCol = Hex32(0x5A, 0x67, 0x74) };
                        }
                        else if (isBracedTower)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L38_T", style = 1, winScale = 0.95f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x2E, 0x47, 0x5C), ledgeCol = Hex32(0x7A, 0x8A, 0x9C), accentCol = Hex32(0x47, 0x55, 0x69) };
                            else if (k == "g7uPtCore" && bid == "H")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L38_H", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2E, 0x47, 0x5C), ledgeCol = Hex32(0xEF, 0xE7, 0xD8), accentCol = Hex32(0x9A, 0x7B, 0x56) };
                            else if (k == "g7uPtCore" && bid == "K")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L38_K", style = 1, winScale = 1.0f, ledgeScale = 1.1f, accent = 0f, winCol = Hex32(0x34, 0x51, 0x6A), ledgeCol = Hex32(0xF1, 0xE9, 0xDC), accentCol = Hex32(0x4A, 0x3F, 0x38) };
                            else if (k == "a1mdC" || k == "concrete" || k == "steel")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L38_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2E, 0x47, 0x5C), ledgeCol = Hex32(0xE8, 0xE2, 0xD6), accentCol = Hex32(0x47, 0x55, 0x69) };
                        }
                        else if (isTwinStage)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L40_T", style = 7, winScale = 0.96f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x23, 0x60, 0x5A), ledgeCol = Hex32(0xF0, 0xEB, 0xDF), accentCol = Hex32(0x46, 0x5D, 0x58) };
                            else if (k == "g7uPtCore" && bid == "S")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L40_S", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x23, 0x60, 0x5A), ledgeCol = Hex32(0xFA, 0xF4, 0xE6), accentCol = Hex32(0xC4, 0xA2, 0x62) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L40_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x23, 0x60, 0x5A), ledgeCol = Hex32(0xF6, 0xEE, 0xDF), accentCol = Hex32(0xD8, 0xB2, 0x6A) };
                        }
                        else if (isHarbourHall)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L41_T", style = 2, winScale = 1.0f, ledgeScale = 1.04f, accent = 1.0f, winCol = Hex32(0x2E, 0x4A, 0x52), ledgeCol = Hex32(0xEF, 0xE7, 0xD8), accentCol = Hex32(0x4A, 0x8C, 0x7D) };
                            else if (k == "a1mdC" || k == "concrete" || k == "bk" || k == "a1mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L41_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2E, 0x4A, 0x52), ledgeCol = Hex32(0xEF, 0xE7, 0xD8), accentCol = Hex32(0xB8, 0x60, 0x44) };
                        }
                        else if (isBackCourt)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L42_T", style = 1, winScale = 0.96f, ledgeScale = 1.02f, accent = 0f, winCol = Hex32(0x2A, 0x66, 0x5E), ledgeCol = Hex32(0xEA, 0xEC, 0xEF), accentCol = Hex32(0xA6, 0xAD, 0xB8) };
                            else if (k == "g7uPtCore" && (bid == "W1" || bid == "W2"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L42_W", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2D, 0x63, 0x5C), ledgeCol = Hex32(0xFF, 0xF8, 0xEB), accentCol = Hex32(0xE2, 0xD2, 0xB4) };
                            else if (k == "g7uPtCore" && bid == "F")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L42_F", style = 1, winScale = 0.95f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2A, 0x66, 0x5E), ledgeCol = Hex32(0xD0, 0xD6, 0xDE), accentCol = Hex32(0x9E, 0xA5, 0xB0) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L42_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2A, 0x66, 0x5E), ledgeCol = Hex32(0xF5, 0xED, 0xDE), accentCol = Hex32(0xA6, 0xAD, 0xB8) };
                        }
                        else if (isFuelYard)
                        {
                            if (k == "g7uPtCore" && bid == "T1")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L43_T1", style = 1, winScale = 0.96f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x50, 0x74, 0x92), ledgeCol = Hex32(0xD8, 0xDF, 0xE6), accentCol = Hex32(0x64, 0x74, 0x85) };
                            else if (k == "g7uPtCore" && bid == "T2")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L43_T2", style = 1, winScale = 0.96f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x46, 0x6A, 0x88), ledgeCol = Hex32(0xE0, 0xE7, 0xEE), accentCol = Hex32(0x64, 0x74, 0x85) };
                            else if (k == "a1mdC" || k == "concrete")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L43_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x46, 0x6A, 0x88), ledgeCol = Hex32(0xC8, 0xD1, 0xDA), accentCol = Hex32(0x5E, 0x6D, 0x7C) };
                        }
                        else if (isArcadeFront)
                        {
                            if (k == "g7uPtCore" && bid == "T")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L44_T", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 1.0f, winCol = Hex32(0x2B, 0x4D, 0x60), ledgeCol = Hex32(0xF0, 0xE8, 0xD8), accentCol = Hex32(0xB3, 0x87, 0x4C) };
                            else if (bid == "T" && (k == "a1mdC" || k == "concrete"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L44_TC", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2B, 0x4D, 0x60), ledgeCol = Hex32(0xED, 0xE4, 0xD3), accentCol = Hex32(0xB3, 0x87, 0x4C) };
                            else if (bid == "A" && (k == "bk" || k == "bkw" || k == "a1mdB"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L44_A", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2B, 0x4D, 0x60), ledgeCol = Hex32(0xDF, 0xC6, 0x97), accentCol = Hex32(0xBF, 0xA3, 0x73) };
                            else if (bid == "A" && k == "g7uRoofK")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L44_R", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x46, 0x4F, 0x5A), ledgeCol = Hex32(0x5A, 0x63, 0x6E), accentCol = Hex32(0x46, 0x4F, 0x5A) };
                        }
                        else if (isGlassKeep)
                        {
                            if (k == "g7uPtCore" && bid == "G")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L45_G", style = 7, winScale = 0.96f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x52, 0x6E, 0x6F), ledgeCol = Hex32(0xC0, 0xCA, 0xD2), accentCol = Hex32(0x6C, 0x7E, 0x84) };
                            else if (bid == "G" && (k == "a1mdC" || k == "concrete"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L45_GC", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x46, 0x62, 0x68), ledgeCol = Hex32(0xD6, 0xCF, 0xC5), accentCol = Hex32(0xCF, 0xD8, 0xE2) };
                            else if (bid == "A" && (k == "g7uGwPier" || k == "g7uGwWall" || k == "a1mdB"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L45_A", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3C, 0x56, 0x62), ledgeCol = Hex32(0xEC, 0xE4, 0xD4), accentCol = Hex32(0xD5, 0xCB, 0xB8) };
                            else if (bid == "B" && (k == "g7uGwPier" || k == "g7uGwWall" || k == "a1mdB"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L45_B", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3C, 0x56, 0x62), ledgeCol = Hex32(0xDE, 0xCD, 0xB2), accentCol = Hex32(0xC2, 0xAE, 0x8E) };
                        }
                        else if (isNightMarket)
                        {
                            if (k == "g7uShin")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L46_RF", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x42, 0x48, 0x55), ledgeCol = Hex32(0x56, 0x5E, 0x6D), accentCol = Hex32(0x42, 0x48, 0x55) };
                            else if (k == "bk" || k == "a1mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L46_BK", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x9A, 0x76, 0x58), ledgeCol = Hex32(0xA6, 0x82, 0x62), accentCol = Hex32(0x9A, 0x76, 0x58) };
                            else if (k == "bkw")
                            {
                                bool isBrickStall = bid == "B1" || bid == "L1";
                                bool isSoftSand = bid == "B3" || bid == "L3";
                                if (isBrickStall)
                                    blockFragSpec[m.d] = new FragFacadeSpec { key = "L46_BR", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x5A, 0x4A, 0x40), ledgeCol = Hex32(0xB8, 0x84, 0x74), accentCol = Hex32(0xA6, 0x82, 0x62) };
                                else if (isSoftSand)
                                    blockFragSpec[m.d] = new FragFacadeSpec { key = "L46_OC", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x5A, 0x4A, 0x40), ledgeCol = Hex32(0xEF, 0xE3, 0xC8), accentCol = Hex32(0xA6, 0x82, 0x62) };
                                else
                                    blockFragSpec[m.d] = new FragFacadeSpec { key = "L46_CR", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x5A, 0x4A, 0x40), ledgeCol = Hex32(0xF3, 0xEA, 0xDC), accentCol = Hex32(0xA6, 0x82, 0x62) };
                            }
                        }
                        else if (isCrownTower)
                        {
                            if (k == "g7uXcCrown")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L47_CRN", style = 4, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2C, 0x47, 0x59), ledgeCol = Hex32(0xD4, 0xA3, 0x4A), accentCol = Hex32(0x46, 0x34, 0x29) };
                            else if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L47_T", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2C, 0x47, 0x59), ledgeCol = Hex32(0xF3, 0xF0, 0xE9), accentCol = Hex32(0xD6, 0xD0, 0xC4) };
                            else if (bid == "T" && (k == "concrete" || k == "a1mdC"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L47_TC", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2C, 0x47, 0x59), ledgeCol = Hex32(0xF0, 0xEC, 0xE4), accentCol = Hex32(0xB5, 0xAC, 0x9E) };
                            else if ((bid == "D1" || bid == "D2" || bid == "D3") && (k == "g7uGwPier" || k == "g7uGwWall" || k == "a1mdB"))
                            {
                                Color dCol = bid == "D1" ? Hex32(0xDA, 0xCC, 0xB6) : bid == "D2" ? Hex32(0xD5, 0xC5, 0xAE) : Hex32(0xCF, 0xBE, 0xA4);
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L47_" + bid, style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x2C, 0x47, 0x59), ledgeCol = dCol, accentCol = Hex32(0xC0, 0xAF, 0x95) };
                            }
                        }
                        else if (isSpiralRow)
                        {
                            if (k == "g7uPtCore")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L49_T", style = 2, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x31, 0x46, 0x54), ledgeCol = Hex32(0xF2, 0xED, 0xE2), accentCol = Hex32(0xDB, 0xD3, 0xC4) };
                            else if (bid == "T" && (k == "concrete" || k == "a1mdC"))
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L49_TC", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x31, 0x46, 0x54), ledgeCol = Hex32(0xF0, 0xEA, 0xE0), accentCol = Hex32(0xB8, 0xAF, 0xA0) };
                            else if ((bid == "W1" || bid == "W2" || bid == "S1" || bid == "S2") && (k == "bk" || k == "bkw" || k == "a1mdB"))
                            {
                                Color wCol = bid == "W1" ? Hex32(0xCE, 0x7E, 0x5E) : bid == "W2" ? Hex32(0xE3, 0xB4, 0x63) : bid == "S1" ? Hex32(0xE8, 0xC9, 0x8A) : Hex32(0xEA, 0xD8, 0xB7);
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L49_" + bid, style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x31, 0x46, 0x54), ledgeCol = wCol, accentCol = Hex32(0xEF, 0xE6, 0xD8) };
                            }
                        }
                        else if (isLanternStreet)
                        {
                            LanternStreetHousePalette(bid, m.spawn.x, out Color stuccoCol, out Color roofCol, out string hTag);
                            if (k == "bk" || k == "bkw")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L51_BK", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3B, 0x5D, 0x54), ledgeCol = Hex32(0xB2, 0x54, 0x3D), accentCol = Hex32(0xE6, 0xD9, 0xBD) };
                            else if (k == "wwall")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L51_WW_" + hTag, style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x32, 0x4F, 0x5E), ledgeCol = stuccoCol, accentCol = Hex32(0x64, 0x42, 0x2E) };
                            else if (k == "g7uL51Roof")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L51_RF_" + hTag, style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x64, 0x42, 0x2E), ledgeCol = roofCol, accentCol = Hex32(0xE6, 0xD9, 0xBD) };
                        }
                        else if (isStarDome)
                        {
                            if (k == "bk" || k == "bkw" || k == "mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = bid == "A" ? "L31_ROT" : "L31_BK", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x38, 0x55, 0x66), ledgeCol = bid == "A" ? Hex32(0xBE, 0x62, 0x48) : Hex32(0xC6, 0x6F, 0x52), accentCol = Hex32(0xEE, 0xE6, 0xD6) };
                            else if (k == "wwall" || k == "wpost" || k == "mdW")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L31_W", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x38, 0x55, 0x66), ledgeCol = Hex32(0xC8, 0x99, 0x63), accentCol = Hex32(0xEF, 0xE6, 0xD4) };
                            else if (k == "concrete" || k == "cpan" || k == "mdC")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L31_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3A, 0x53, 0x64), ledgeCol = Hex32(0xE2, 0xDB, 0xCC), accentCol = Hex32(0xF0, 0xE8, 0xD8) };
                        }
                        else if (isTheBullet)
                        {
                            if (k == "bk" || k == "bkw" || k == "mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L32_BK", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x38, 0x52, 0x62), ledgeCol = Hex32(0xBE, 0x62, 0x49), accentCol = Hex32(0xE8, 0xDF, 0xCD) };
                            else if (k == "wwall" || k == "wpost" || k == "mdW")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L32_W", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x38, 0x52, 0x62), ledgeCol = Hex32(0xC2, 0x8F, 0x58), accentCol = Hex32(0x8B, 0x5E, 0x3C) };
                            else if (k == "concrete" || k == "mdC")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L32_A", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x4C, 0x59, 0x68), ledgeCol = Hex32(0xDC, 0xD5, 0xC7), accentCol = Hex32(0xC4, 0xCF, 0xD9) };
                        }
                        else if (isRivetDepot)
                        {
                            if (k == "bk" || k == "bkw" || k == "mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L34_BK", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x54, 0x72, 0x64), ledgeCol = Hex32(0xB2, 0x62, 0x4A), accentCol = Hex32(0xE8, 0xDF, 0xCE) };
                            else if (k == "concrete" || k == "mdC")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L34_A", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x4A, 0x58, 0x68), ledgeCol = Hex32(0xD4, 0xCC, 0xBE), accentCol = Hex32(0x6E, 0x7B, 0x88) };
                        }
                        else if (isGrandStage)
                        {
                            if (k == "bk" || k == "bkw")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L35_F", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3B, 0x56, 0x68), ledgeCol = Hex32(0xBE, 0x62, 0x4C), accentCol = Hex32(0xEF, 0xE8, 0xDA) };
                            else if (k == "concrete" || k == "cpan" || k == "a1mdC" || k == "mdeck")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L35_LM", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3B, 0x56, 0x68), ledgeCol = Hex32(0xE5, 0xDD, 0xCD), accentCol = Hex32(0xEF, 0xE8, 0xDA) };
                            else if (k == "a1lite")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L35_RF", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x5B, 0x80, 0x78), ledgeCol = Hex32(0x54, 0x62, 0x70), accentCol = Hex32(0xEF, 0xE8, 0xDA) };
                        }
                        else if (isHarbourCrane)
                        {
                            if (k == "bk" || k == "bkw" || k == "mdB")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = (bid == "B" || bid == "C") ? "L36_WH" : "L36_AP", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x55, 0x73, 0x66), ledgeCol = (bid == "B" || bid == "C") ? Hex32(0xBA, 0x62, 0x4A) : Hex32(0xCC, 0x77, 0x56), accentCol = Hex32(0xEF, 0xE7, 0xD8) };
                            else if (k == "steel" || k == "mdS")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L36_ST", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x4F, 0x5E, 0x6E), ledgeCol = Hex32(0x58, 0x69, 0x7B), accentCol = Hex32(0xD1, 0x94, 0x42) };
                            else if (k == "wwall" || k == "wpost" || k == "mdW")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = bid == "A" ? "L36_CAB" : "L36_BG", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x4F, 0x5E, 0x6E), ledgeCol = bid == "A" ? Hex32(0xCA, 0x8E, 0x40) : Hex32(0xAE, 0x76, 0x46), accentCol = Hex32(0xEF, 0xE7, 0xD8) };
                            else if (k == "concrete" || k == "cpan" || k == "mdC")
                                blockFragSpec[m.d] = new FragFacadeSpec { key = "L36_C", style = 6, winScale = 1.0f, ledgeScale = 1.0f, accent = 0f, winCol = Hex32(0x3B, 0x55, 0x66), ledgeCol = Hex32(0xE2, 0xDB, 0xCE), accentCol = Hex32(0xF0, 0xE8, 0xD8) };
                        }
                    }
                }
            }

            // U-346: Attach purely visual non-colliding ground-floor timber entrance doors on auxiliary brick houses (L04/06/09/11/15/16/17/18/19/21/39)
            AttachGroundBrickDoors(sim, slot);

            // U-95: Upgrade framed window panes on main buildings to reflective architectural glass & register window blocks with Fx
            UpgradeWindowGlass(sim);

            // U-317: Partition shared multi-block hidden-core kd shells (e.g. L08 round towers, L06/L14/L20 drums) across peer quadrants
            PartitionSharedHiddenShells(sim);

            // U-105: Quantize & merge near-duplicate HybridCasualToy materials across level blocks/decor to slash SetPass calls (< 100 on L19/L20)
            ConsolidateLevelMaterials(sim);

            // U-289: Map each block's fragment & debris material to its dominant visible non-glass exterior shell wall across L1-L44
            ResolveVisibleShellMaterials(sim);

            // U-317: Capture lightweight per-block shell blueprints & hook Sim.onFail for true shell-sliced fragments & smooth dissolve
            CaptureBlockShellSnapshots(sim);

            // U-356: Watch large shared kd roof/dome/sail decors across every level so Sim.CheckSharedDecor triggers realistic fractured falling pieces
            RegisterSharedDecorWatchers(sim);
        }

        // U-105: Reduce SetPass/DrawCalls on complex buildings (L19/L20 < 100 SP):
        // - Decor renderers (kr != m.mr): share 1 GPU-instanced Material per (texture, surface params) and pass exact original RGB via MaterialPropertyBlock (_Color) -> 0% color loss.
        // - Main block renderers (kr == m.mr): merge perceptual buckets (<= 6/255 diff) while keeping sharedMaterial.color intact for Sim.cs damage tint & frag sync.
        // Strictly excludes WindowGlass, keep blue buildings, explosive red barrels, and glass blocks.
        void ConsolidateLevelMaterials(Sim sim)
        {
            if (sim == null || sim.blocks == null) return;
            if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.go == null || m.keep || (m.def != null && (m.def.key == "tank" || m.def.glass))) continue;

                tmpSkinRends.Clear();
                m.go.GetComponentsInChildren(true, tmpSkinRends);
                for (int r = 0; r < tmpSkinRends.Count; r++)
                {
                    var kr = tmpSkinRends[r];
                    if (kr == null) continue;
                    var mat = kr.sharedMaterial;
                    if (mat == null || mat.shader == null || mat.shader.name != "CityBlast/HybridCasualToy") continue;
                    // U-317: Already GPU-instanced via vertColorFragMatCache (mesh.colors32 + baked UVs + _FragHalf MPB)
                    if (mat.HasProperty(PropUseVertColor) && mat.GetFloat(PropUseVertColor) > 0.5f) continue;

                    Color c = RendererBaseColor(kr);
                    // Never quantize or re-pool special keep/barrel color keys recognized by HybridCasualToy.shader
                    if ((Mathf.Abs(c.r - 0.694f) + Mathf.Abs(c.g - 0.830f) + Mathf.Abs(c.b - 1.000f) < 0.08f) ||
                        (Mathf.Abs(c.r - 1.000f) + Mathf.Abs(c.g - 0.739f) + Mathf.Abs(c.b - 0.724f) < 0.08f))
                        continue;

                    int qDesat = mat.HasProperty("_TexDesat") ? Mathf.RoundToInt(mat.GetFloat("_TexDesat") * 10f) : 0;
                    int qHemi  = mat.HasProperty("_HemiStrength") ? Mathf.RoundToInt(mat.GetFloat("_HemiStrength") * 20f) : 13;
                    int qSpec  = mat.HasProperty("_SpecStrength") ? Mathf.RoundToInt(mat.GetFloat("_SpecStrength") * 20f) : 2;
                    int qWuv   = (mat.HasProperty(PropUseWorldUV) && mat.GetFloat(PropUseWorldUV) > 0.5f) ? 1 : 0;
                    string texId = mat.mainTexture != null ? mat.mainTexture.name : "plain";

                    if (kr != m.mr)
                    {
                        // Decor renderer: 1 shared instanced material per texture/surface preset, exact RGB in MaterialPropertyBlock
                        string dKey = "d_" + texId + "_" + qDesat + "_" + qHemi + "_" + qSpec + "_" + qWuv;
                        if (!consolidatedMatCache.TryGetValue(dKey, out var dPooled) || dPooled == null)
                        {
                            dPooled = new Material(mat) { color = Color.white, enableInstancing = true };
                            consolidatedMatCache[dKey] = dPooled;
                        }
                        instancedDecorColor[kr] = c;
                        kr.sharedMaterial = dPooled;
                        kr.GetPropertyBlock(crackMpb);
                        crackMpb.SetColor("_Color", c);
                        kr.SetPropertyBlock(crackMpb);
                        continue;
                    }

                    int qr = Mathf.Clamp(Mathf.RoundToInt(c.r * 255f / 12f) * 12, 0, 255);
                    int qg = Mathf.Clamp(Mathf.RoundToInt(c.g * 255f / 12f) * 12, 0, 255);
                    int qb = Mathf.Clamp(Mathf.RoundToInt(c.b * 255f / 12f) * 12, 0, 255);
                    string key = texId + "_" + qr + "_" + qg + "_" + qb + "_" + qDesat + "_" + qHemi + "_" + qSpec;

                    if (!consolidatedMatCache.TryGetValue(key, out var pooled) || pooled == null)
                    {
                        pooled = new Material(mat) { enableInstancing = true };
                        consolidatedMatCache[key] = pooled;
                    }
                    kr.sharedMaterial = pooled;
                    if (m.d != null)
                        blockMatByData[m.d] = pooled;
                }
            }
        }

        struct ShellColorBucket
        {
            public float area;
            public Color bestCol;
            public Material bestMat;
            public float bestSingleArea;
            public bool bestNoUv;
        }

        // U-289: Exact UV(0,0) sRGB pixel of every UI/tx-*.png texture (used when procedural kd meshes have uvCount == 0 so Unity samples (0,0) as a flat multiplier)
        static readonly Dictionary<string, Color> TexUvZero = new Dictionary<string, Color>
        {
            { "tx-brick",      new Color(0.9137f, 0.8431f, 0.7412f, 1f) },
            { "tx-concrete",   new Color(0.7725f, 0.7490f, 0.7020f, 1f) },
            { "tx-dirt",       new Color(0.9529f, 0.8353f, 0.6039f, 1f) },
            { "tx-glass",      new Color(0.7255f, 0.7961f, 0.8510f, 1f) },
            { "tx-grass",      new Color(0.5294f, 0.7647f, 0.2314f, 1f) },
            { "tx-pier",       new Color(0.2157f, 0.2431f, 0.2863f, 1f) },
            { "tx-road",       new Color(0.2510f, 0.2863f, 0.3529f, 1f) },
            { "tx-steel",      new Color(0.2902f, 0.3529f, 0.4196f, 1f) },
            { "tx-stone",      new Color(0.3216f, 0.3608f, 0.4078f, 1f) },
            { "tx-target-win", new Color(0.8118f, 0.7922f, 0.7451f, 1f) },
            { "tx-wood",       new Color(0.5804f, 0.3490f, 0.1608f, 1f) },
        };

        static Color EvalUvZeroAlbedo(Material mat, Color tint)
        {
            if (mat == null || mat.mainTexture == null) return tint;
            if (!TexUvZero.TryGetValue(mat.mainTexture.name, out var p00)) return tint;
            float rawTexLum = p00.r * 0.299f + p00.g * 0.587f + p00.b * 0.114f;
            float normGrain = Mathf.Clamp01((rawTexLum - 0.30f) * 1.05f + 0.58f);
            float desat = mat.HasProperty("_TexDesat") ? mat.GetFloat("_TexDesat") : 0f;
            float tr = Mathf.Lerp(p00.r, normGrain, desat);
            float tg = Mathf.Lerp(p00.g, normGrain, desat);
            float tb = Mathf.Lerp(p00.b, normGrain, desat);
            return new Color(Mathf.Clamp01(tint.r * tr), Mathf.Clamp01(tint.g * tg), Mathf.Clamp01(tint.b * tb), tint.a);
        }

        // U-289: Resolve each block's true visible wall color/material from its non-glass exterior shell (kd) so fragments and debris
        // match what the player saw on the intact building (fixes hidden-core, clad-block & uv-less kd texture/color jumps across L1-L44, esp. L40/L41).
        void ResolveVisibleShellMaterials(Sim sim)
        {
            blockShellColorByData.Clear();
            if (sim == null || sim.blocks == null) return;
            var buckets = new Dictionary<int, ShellColorBucket>(8);

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.d == null || m.go == null) continue;
                if (m.keep || m.prop || m.anchor || (m.def != null && (m.def.key == "tank" || m.def.glass))) continue;

                Material fallbackMat = blockMatByData.TryGetValue(m.d, out var bm) ? bm : (m.mr != null ? m.mr.sharedMaterial : null);
                if (fallbackMat == null) continue;

                Vector3 h = m.d.h;
                float coreArea = 8f * (h.x * h.y + h.y * h.z + h.x * h.z);
                bool coreHidden = (m.def != null && m.def.hide) || m.mr == null || !m.mr.enabled;

                tmpSkinRends.Clear();
                m.go.GetComponentsInChildren(false, tmpSkinRends);
                buckets.Clear();

                for (int r = 0; r < tmpSkinRends.Count; r++)
                {
                    var kr = tmpSkinRends[r];
                    if (kr == null || kr == m.mr || !kr.enabled) continue;
                    var mat = kr.sharedMaterial;
                    if (mat == null || mat.shader == null) continue;
                    if (mat.shader.name == "CityBlast/WindowGlass") continue;
                    if (mat.shader.name != "CityBlast/HybridCasualToy") continue;

                    Color c = RendererBaseColor(kr);
                    if (IsWindowGlassColor(c)) continue;
                    if ((Mathf.Abs(c.r - 0.694f) + Mathf.Abs(c.g - 0.830f) + Mathf.Abs(c.b - 1.000f) < 0.08f) ||
                        (Mathf.Abs(c.r - 1.000f) + Mathf.Abs(c.g - 0.739f) + Mathf.Abs(c.b - 0.724f) < 0.08f))
                        continue;

                    Vector3 ms = Vector3.one;
                    bool noUv = false;
                    var mf = kr.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                    {
                        ms = mf.sharedMesh.bounds.size;
                        var uvs = mf.sharedMesh.uv;
                        bool hasWorldUv = mat.HasProperty(PropUseWorldUV) && mat.GetFloat(PropUseWorldUV) > 0.5f;
                        noUv = (uvs == null || uvs.Length == 0) && !hasWorldUv;
                    }
                    Vector3 ls = kr.transform.lossyScale;
                    float sx = Mathf.Abs(ms.x * ls.x), sy = Mathf.Abs(ms.y * ls.y), sz = Mathf.Abs(ms.z * ls.z);
                    float area = 2f * (sx * sy + sy * sz + sx * sz);
                    if (area < 0.05f) continue;

                    // When kd mesh has no UVs, HybridCasualToy samples UV(0,0) as a flat color multiplier — compute exact rendered albedo
                    Color effCol = noUv ? EvalUvZeroAlbedo(mat, c) : c;

                    int qr = Mathf.Clamp(Mathf.RoundToInt(effCol.r * 255f / 16f), 0, 15);
                    int qg = Mathf.Clamp(Mathf.RoundToInt(effCol.g * 255f / 16f), 0, 15);
                    int qb = Mathf.Clamp(Mathf.RoundToInt(effCol.b * 255f / 16f), 0, 15);
                    int bKey = (qr << 8) | (qg << 4) | qb;

                    if (!buckets.TryGetValue(bKey, out var bk))
                    {
                        bk = new ShellColorBucket { area = area, bestCol = effCol, bestMat = mat, bestSingleArea = area, bestNoUv = noUv };
                    }
                    else
                    {
                        bk.area += area;
                        if (area > bk.bestSingleArea)
                        {
                            bk.bestSingleArea = area;
                            bk.bestCol = effCol;
                            bk.bestMat = mat;
                            bk.bestNoUv = noUv;
                        }
                    }
                    buckets[bKey] = bk;
                }

                if (buckets.Count > 0)
                {
                    ShellColorBucket win = default;
                    foreach (var kv in buckets)
                        if (kv.Value.area > win.area) win = kv.Value;

                    // U-304: Full curtain-wall glass towers (L45_G) have >85% WindowGlass exterior skipped above; keep their curated silver-sage glass fracture material instead of thin dark mullion/slab scraps.
                    bool keepCuratedGlass = coreHidden && blockFragSpec.TryGetValue(m.d, out var glassSpec) && glassSpec.key == "L45_G";
                    // Hidden cores always adopt their dominant exterior wall; visible cores adopt cladding only when one wall color truly wraps the block (>= 80% of core surface, so window frames/trims never override walls)
                    if (!keepCuratedGlass && win.bestMat != null && (coreHidden || win.area >= coreArea * 0.80f))
                    {
                        Material shellMat = GetCachedShellMat(win.bestMat, win.bestCol, win.bestNoUv);
                        blockMatByData[m.d] = shellMat;
                        blockShellColorByData[m.d] = win.bestCol;
                        continue;
                    }
                }

                blockShellColorByData[m.d] = m.mr != null ? RendererBaseColor(m.mr) : fallbackMat.color;
            }
        }

        Material GetCachedShellMat(Material templateMat, Color col, bool stripTex = false)
        {
            int qr = Mathf.Clamp(Mathf.RoundToInt(col.r * 255f / 4f) * 4, 0, 255);
            int qg = Mathf.Clamp(Mathf.RoundToInt(col.g * 255f / 4f) * 4, 0, 255);
            int qb = Mathf.Clamp(Mathf.RoundToInt(col.b * 255f / 4f) * 4, 0, 255);
            int qDesat = stripTex ? 0 : (templateMat.HasProperty("_TexDesat") ? Mathf.RoundToInt(templateMat.GetFloat("_TexDesat") * 10f) : 0);
            int qHemi  = templateMat.HasProperty("_HemiStrength") ? Mathf.RoundToInt(templateMat.GetFloat("_HemiStrength") * 20f) : 13;
            int qSpec  = templateMat.HasProperty("_SpecStrength") ? Mathf.RoundToInt(templateMat.GetFloat("_SpecStrength") * 20f) : 2;
            string texId = stripTex ? "flat" : (templateMat.mainTexture != null ? templateMat.mainTexture.name : "plain");
            string key = "sh_" + texId + "_" + qr + "_" + qg + "_" + qb + "_" + qDesat + "_" + qHemi + "_" + qSpec;
            if (shellFragMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = new Material(templateMat) { color = col, enableInstancing = true };
            if (stripTex)
            {
                m.mainTexture = null;
                if (m.HasProperty("_TexDesat")) m.SetFloat("_TexDesat", 0f);
            }
            shellFragMatCache[key] = m;
            return m;
        }

        // Exact verified window-pane color table across L01-L36 (raw JSON window colors + U-43 architectural window retints; 0 collisions at L1 <= 0.012)
        static readonly Color[] GlassWindowPalette =
        {
            new Color32(0xA3, 0xB9, 0xC4, 255), new Color32(0xAE, 0xCA, 0xD7, 255), new Color32(0xAF, 0xCA, 0xD7, 255),
            new Color32(0xBB, 0xD3, 0xDD, 255), new Color32(0xB5, 0xD2, 0xE2, 255), new Color32(0x87, 0x94, 0xA0, 255),
            new Color32(0x84, 0x9A, 0xAA, 255), new Color32(0x73, 0x81, 0x8F, 255), new Color32(0xA8, 0xCD, 0xE0, 255),
            new Color32(0x9C, 0xC5, 0xDA, 255), new Color32(0x8F, 0xB8, 0xCC, 255),
            new Color32(0x52, 0x7E, 0x9B, 255), new Color32(0x46, 0x6E, 0x8B, 255), new Color32(0x4A, 0x74, 0x94, 255),
            new Color32(0x58, 0x86, 0xA4, 255), new Color32(0x4A, 0x70, 0x8D, 255), new Color32(0x56, 0x84, 0xA2, 255),
            new Color32(0x54, 0x7F, 0x9C, 255), new Color32(0x3B, 0x58, 0x6E, 255), new Color32(0x3A, 0x5B, 0x74, 255),
            new Color32(0x3E, 0x60, 0x7A, 255), new Color32(0x42, 0x68, 0x82, 255), new Color32(0x38, 0x56, 0x6E, 255),
            new Color32(0x74, 0xA8, 0xC8, 255), new Color32(0x45, 0x6E, 0x8D, 255),
            new Color32(0x4A, 0x6B, 0x82, 255), new Color32(0x3B, 0x5C, 0x73, 255), new Color32(0x52, 0x84, 0xA2, 255),
            new Color32(0x56, 0x8A, 0xA8, 255), new Color32(0x24, 0x8A, 0x88, 255), new Color32(0x42, 0x64, 0x78, 255),
            new Color32(0x3F, 0x55, 0x6B, 255), new Color32(0x38, 0x50, 0x68, 255), new Color32(0x3E, 0x62, 0x7A, 255),
            new Color32(0x4A, 0x82, 0xA6, 255), new Color32(0x36, 0x62, 0x80, 255), new Color32(0x3A, 0x5E, 0x78, 255),
            new Color32(0x28, 0x8E, 0xC8, 255), new Color32(0x34, 0x51, 0x6A, 255), new Color32(0x26, 0x3B, 0x4F, 255),
            new Color32(0x2C, 0x9A, 0xD4, 255), new Color32(0x3E, 0x59, 0x70, 255),
            new Color32(0x2E, 0x47, 0x5C, 255), new Color32(0x38, 0x98, 0xCE, 255),
            new Color32(0x2D, 0x5A, 0x68, 255), new Color32(0x28, 0x50, 0x5C, 255),
            new Color32(0x2E, 0x4A, 0x52, 255), new Color32(0x36, 0x42, 0x4E, 255),
            new Color32(0x23, 0x60, 0x5A, 255), new Color32(0x2A, 0x66, 0x5E, 255),
            new Color32(0x2D, 0x63, 0x5C, 255)
        };

        static bool IsWindowGlassColor(Color c)
        {
            for (int i = 0; i < GlassWindowPalette.Length; i++)
            {
                Color p = GlassWindowPalette[i];
                if (Mathf.Abs(c.r - p.r) + Mathf.Abs(c.g - p.g) + Mathf.Abs(c.b - p.b) <= 0.012f)
                    return true;
            }
            return false;
        }

        Material GetWindowGlassMat(Color srcCol, bool largeCurtain = false, bool noSheen = false)
        {
            // Deepen overly pale opaque window stickers slightly so sky reflection & diagonal sheen read crisply at 393 px
            // Preserve emerald/moss-teal glass hues (L40/L42) instead of pulling them toward blue
            bool isMossTeal = srcCol.g >= srcCol.b * 0.90f && srcCol.g > srcCol.r * 1.4f;
            float luma = srcCol.r * 0.299f + srcCol.g * 0.587f + srcCol.b * 0.114f;
            Color tint = isMossTeal
                ? new Color(Mathf.Min(1f, srcCol.r * 1.04f), Mathf.Min(1f, srcCol.g * 1.06f), Mathf.Min(1f, srcCol.b * 1.04f), 1f)
                : luma > 0.62f
                    ? Color.Lerp(srcCol, new Color(0.24f, 0.45f, 0.62f, 1f), 0.44f)
                    : Color.Lerp(srcCol, new Color(0.28f, 0.50f, 0.68f, 1f), largeCurtain ? 0.12f : 0.18f);
            tint.a = 1f;

            string key = (noSheen ? "wgns_" : largeCurtain ? "wgc_" : "wg_") + ColorUtility.ToHtmlStringRGB(tint);
            if (glassMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            if (windowGlassShader == null)
            {
                windowGlassShader = Shader.Find("CityBlast/WindowGlass");
                if (windowGlassShader == null) windowGlassShader = Resources.Load<Shader>("Shaders/WindowGlass");
            }
            if (windowGlassShader == null) return GetSkinMat(null, tint, 0f, -1f, 0.18f);
            var mat = new Material(windowGlassShader) { color = tint, enableInstancing = true };
            mat.SetFloat("_UseUV", 0f);
            mat.SetFloat("_SheenStrength", noSheen ? 0f : (largeCurtain ? 0.16f : 0.44f));
            mat.SetFloat("_FresnelStrength", noSheen ? 0.56f : (largeCurtain ? 0.64f : 0.54f));
            mat.SetFloat("_SpecStrength", noSheen ? 0.62f : (largeCurtain ? 0.65f : 0.78f));
            glassMatCache[key] = mat;
            return mat;
        }

        // U-346: Add 1 purely visual (0 colliders) recessed dark-timber entrance door on the ground-floor opening facade of each auxiliary brick house (L04/06/09/11/15/16/17/18/19/21/39)
        void AttachGroundBrickDoors(Sim sim, int slot)
        {
            if (sim == null || sim.blocks == null) return;
            bool eligibleSlot = slot == 4 || slot == 6 || slot == 9 || slot == 11 || slot == 15
                || slot == 16 || slot == 17 || slot == 18 || slot == 19 || slot == 21 || slot == 39;
            if (!eligibleSlot) return;

            var bidCentroids = new Dictionary<string, Vector3>(8);
            var bidCounts = new Dictionary<string, int>(8);
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.d == null || m.def == null || m.keep || m.prop || m.anchor) continue;
                string bid = m.d.bid ?? "";
                if (string.IsNullOrEmpty(bid)) continue;
                if (!bidCentroids.ContainsKey(bid)) { bidCentroids[bid] = Vector3.zero; bidCounts[bid] = 0; }
                bidCentroids[bid] += m.spawn;
                bidCounts[bid]++;
            }

            var bestWall = new Dictionary<string, Member>(8);
            var bestScore = new Dictionary<string, float>(8);
            var bestNormal = new Dictionary<string, Vector3>(8);
            Vector3 frontDir = new Vector3(0.74f, 0f, -0.67f);

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.d == null || m.def == null || m.go == null) continue;
                if (m.keep || m.prop || m.anchor || m.def.hide || m.def.glass) continue;
                if (m.d.floor != 0 || (m.spawn.y - m.half.y) > 0.85f) continue;
                string k = m.def.key ?? "";
                if (k != "bkw" && k != "g7uGwWall") continue;
                string bid = m.d.bid ?? "";
                if (string.IsNullOrEmpty(bid) || !bidCounts.TryGetValue(bid, out int cnt) || cnt < 4) continue;
                // Skip main monumental towers that already have custom entrances (e.g. L15 Fire Hall T, L19 Granary T, L11 Clock C)
                if ((slot == 15 && bid == "T") || (slot == 19 && bid == "T") || (slot == 11 && bid == "C") || (slot == 9 && bid == "W")) continue;

                float hx = m.half.x, hy = m.half.y, hz = m.half.z;
                if (hy * 2f < 2.4f) continue;
                Vector3 c = bidCentroids[bid] / cnt;
                Vector3 nrm;
                float span;
                if (hx < hz * 0.65f)
                {
                    nrm = new Vector3(m.spawn.x >= c.x ? 1f : -1f, 0f, 0f);
                    span = hz * 2f;
                }
                else if (hz < hx * 0.65f)
                {
                    nrm = new Vector3(0f, 0f, m.spawn.z >= c.z ? 1f : -1f);
                    span = hx * 2f;
                }
                else continue;
                if (span < 1.9f) continue;

                float sc = Vector3.Dot(nrm, frontDir) + (span * 0.04f);
                if (!bestScore.TryGetValue(bid, out float cur) || sc > cur)
                {
                    bestScore[bid] = sc;
                    bestWall[bid] = m;
                    bestNormal[bid] = nrm;
                }
            }

            if (bestWall.Count == 0) return;

            var matDoorWood = GetSkinMat("tx-wood", Hex32(0x5A, 0x3A, 0x28), 0.72f, 0.72f, 0.05f);
            var matDoorPanel = GetSkinMat("tx-wood", Hex32(0x46, 0x2C, 0x1E), 0.74f, 0.68f, 0.04f);
            var matFrame = GetSkinMat("tx-stone", Hex32(0xE8, 0xDE, 0xC8), 0.92f, 0.80f, 0.04f);
            var matStep = GetSkinMat("tx-stone", Hex32(0xC6, 0xBA, 0xA6), 0.92f, 0.76f, 0.04f);
            var matBrass = GetSkinMat("tx-steel", Hex32(0xDC, 0xB4, 0x4A), 0.65f, 0.88f, 0.28f);

            foreach (var kv in bestWall)
            {
                var m = kv.Value;
                if (m.go.transform.Find("u346_door") != null) continue;
                Vector3 nrm = bestNormal[kv.Key];
                bool faceX = Mathf.Abs(nrm.x) > 0.5f;
                float s = faceX ? nrm.x : nrm.z;
                float halfT = faceX ? m.half.x : m.half.z;
                float wallH = m.half.y * 2f;
                float wallSpan = faceX ? m.half.z * 2f : m.half.x * 2f;
                float doorW = Mathf.Clamp(wallSpan * 0.34f, 1.05f, 1.28f);
                float doorH = Mathf.Clamp(wallH * 0.58f, 1.85f, 2.24f);
                float yBot = -m.half.y;
                float yCenter = yBot + doorH * 0.5f + 0.06f;

                // Hide any existing low center window/frame kd pane on this exact outward face so the door sits cleanly without z-fighting
                var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                for (int r = 0; r < mrs.Length; r++)
                {
                    var kr = mrs[r];
                    if (kr == null || kr == m.mr || !kr.enabled) continue;
                    Vector3 lp = kr.transform.localPosition;
                    Vector3 ls = kr.transform.localScale;
                    float alongN = faceX ? lp.x * s : lp.z * s;
                    float alongS = faceX ? Mathf.Abs(lp.z) : Mathf.Abs(lp.x);
                    // Only suppress low center window/trim panes (keep high awnings above yBot + doorH + 0.35f)
                    if (alongN > halfT - 0.15f && alongS < doorW * 0.72f && (lp.y - ls.y * 0.5f) < (yBot + doorH + 0.18f) && (lp.y + ls.y * 0.5f) < (yBot + doorH + 0.65f))
                        kr.enabled = false;
                }

                var root = new GameObject("u346_door");
                var rt = root.transform;
                rt.SetParent(m.go.transform, false);
                float outD = halfT + 0.045f;

                Vector3 Pos(float offN, float offY, float offS) => faceX
                    ? new Vector3(s * (outD + offN), offY, offS)
                    : new Vector3(offS, offY, s * (outD + offN));
                Vector3 Sz(float thickN, float h, float w) => faceX
                    ? new Vector3(thickN, h, w)
                    : new Vector3(w, h, thickN);

                // Stone surround, lintel & doorstep
                AddRoofBox(rt, "door_frame",  Pos(0.015f, yCenter + 0.04f, 0f), Sz(0.09f, doorH + 0.18f, doorW + 0.24f), matFrame, false);
                AddRoofBox(rt, "door_lintel", Pos(0.045f, yBot + doorH + 0.16f, 0f), Sz(0.16f, 0.18f, doorW + 0.38f), matFrame, false);
                AddRoofBox(rt, "door_step",   Pos(0.14f,  yBot + 0.07f, 0f), Sz(0.36f, 0.14f, doorW + 0.42f), matStep, false);
                // Recessed timber leaf + inner relief panel + brass knob
                AddRoofBox(rt, "door_leaf",   Pos(0.042f, yCenter, 0f), Sz(0.06f, doorH, doorW), matDoorWood, false);
                AddRoofBox(rt, "door_inTop",  Pos(0.062f, yCenter + doorH * 0.21f, 0f), Sz(0.03f, doorH * 0.32f, doorW * 0.66f), matDoorPanel, false);
                AddRoofBox(rt, "door_inBot",  Pos(0.062f, yCenter - doorH * 0.23f, 0f), Sz(0.03f, doorH * 0.30f, doorW * 0.66f), matDoorPanel, false);
                AddRoofBox(rt, "door_knob",   Pos(0.082f, yCenter - 0.06f, doorW * 0.32f), Sz(0.06f, 0.11f, 0.09f), matBrass, false);
            }
        }

        void UpgradeWindowGlass(Sim sim)
        {
            LastWindowPaneCount = 0;
            LastWindowBlockCount = 0;
            if (Fx.I != null) Fx.I.ClearWindowBlocks();
            if (sim == null || sim.blocks == null) return;

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.go == null || m.keep || m.prop || m.anchor) continue;

                int panes = 0;
                var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                for (int r = 0; r < mrs.Length; r++)
                {
                    var kr = mrs[r];
                    if (kr == null || kr == m.mr || !kr.enabled || kr.sharedMaterial == null) continue;
                    if (kr.sharedMaterial.renderQueue >= 2900 || kr.sharedMaterial.color.a < 0.95f) continue;
                    string n = kr.gameObject.name;
                    if (n != "kd box" && n != "kd cyl" && n != "kd ibox") continue;

                    Vector3 ls = kr.transform.localScale;
                    float mn = Mathf.Min(ls.x, Mathf.Min(ls.y, ls.z));
                    float mx = Mathf.Max(ls.x, Mathf.Max(ls.y, ls.z));
                    Color c = kr.sharedMaterial.color;
                    bool isCabGlass = n == "kd box" && mn >= 3.0f && mn <= 5.2f && mx >= 10.0f
                        && (Mathf.Abs(c.r - 0x28 / 255f) + Mathf.Abs(c.g - 0x8E / 255f) + Mathf.Abs(c.b - 0xC8 / 255f)) <= 0.015f;
                    if (!isCabGlass && (mn > 0.165f || mx < 0.35f)) continue;

                    // Skip flat horizontal awnings (keep angled roof skylights such as L07 factory sawtooth windows)
                    bool isRotated = Quaternion.Angle(kr.transform.localRotation, Quaternion.identity) > 4f;
                    if (!isCabGlass && n == "kd box" && ls.y <= 0.145f && ls.x >= 0.55f && ls.z >= 0.55f && !isRotated) continue;

                    if (!isCabGlass && !IsWindowGlassColor(c)) continue;

                    float mid = ls.x + ls.y + ls.z - mn - mx;
                    bool isMossRibbon = (Mathf.Abs(c.r - 0x23 / 255f) + Mathf.Abs(c.g - 0x60 / 255f) + Mathf.Abs(c.b - 0x5A / 255f)) <= 0.015f
                        || (Mathf.Abs(c.r - 0x2A / 255f) + Mathf.Abs(c.g - 0x66 / 255f) + Mathf.Abs(c.b - 0x5E / 255f)) <= 0.015f
                        || (Mathf.Abs(c.r - 0x2D / 255f) + Mathf.Abs(c.g - 0x63 / 255f) + Mathf.Abs(c.b - 0x5C / 255f)) <= 0.015f;
                    bool isTallShaftRibbon = (mx >= 5.0f && mid >= 1.2f
                        && ((Mathf.Abs(c.r - 0x36 / 255f) + Mathf.Abs(c.g - 0x62 / 255f) + Mathf.Abs(c.b - 0x80 / 255f)) <= 0.015f
                            || (Mathf.Abs(c.r - 0x34 / 255f) + Mathf.Abs(c.g - 0x51 / 255f) + Mathf.Abs(c.b - 0x6A / 255f)) <= 0.015f
                            || (Mathf.Abs(c.r - 0x3E / 255f) + Mathf.Abs(c.g - 0x59 / 255f) + Mathf.Abs(c.b - 0x70 / 255f)) <= 0.015f
                            || (Mathf.Abs(c.r - 0x38 / 255f) + Mathf.Abs(c.g - 0x50 / 255f) + Mathf.Abs(c.b - 0x68 / 255f)) <= 0.015f))
                        || (mx >= 4.0f && mid >= 1.2f
                            && ((Mathf.Abs(c.r - 0x2E / 255f) + Mathf.Abs(c.g - 0x47 / 255f) + Mathf.Abs(c.b - 0x5C / 255f)) <= 0.015f
                                || (Mathf.Abs(c.r - 0x2D / 255f) + Mathf.Abs(c.g - 0x5A / 255f) + Mathf.Abs(c.b - 0x68 / 255f)) <= 0.015f
                                || (Mathf.Abs(c.r - 0x28 / 255f) + Mathf.Abs(c.g - 0x50 / 255f) + Mathf.Abs(c.b - 0x5C / 255f)) <= 0.015f
                                || (Mathf.Abs(c.r - 0x2E / 255f) + Mathf.Abs(c.g - 0x4A / 255f) + Mathf.Abs(c.b - 0x52 / 255f)) <= 0.015f
                                || isMossRibbon))
                        || (n == "kd ibox" && mx >= 4.0f);
                    bool largeCurtain = isCabGlass || isTallShaftRibbon || (mx >= 4.0f && mid >= 2.0f);
                    // U-237 UX 30/12: suppress diagonal glare streaks on narrow elongated moss-teal panes (L40/L42) while keeping sky-fresnel reflection
                    bool noSheen = isMossRibbon && mx >= 2.2f && mid > 0.1f && (mx / mid) >= 2.2f;
                    kr.sharedMaterial = GetWindowGlassMat(c, largeCurtain, noSheen);
                    panes += isCabGlass ? 4 : 1;
                }

                if (panes > 0)
                {
                    LastWindowPaneCount += panes;
                    LastWindowBlockCount++;
                    if (Fx.I != null) Fx.I.RegisterWindowBlock(m, panes);
                }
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
            // U-289: Keep exact fragment hue/tone; darken at most 5.5% (<= 8% budget, dE <= 3.5) with zero brown/grey shift
            var m = new Material(parentMat)
            {
                color = new Color(c.r * 0.945f, c.g * 0.945f, c.b * 0.945f, c.a),
                enableInstancing = true
            };
            fragMatCache[parentMat] = m;
            return m;
        }

        // U-180 / U-289: Cached GPU-instanced fragment material carrying procedural exterior facade details on 1-2 faces & same-tone fracture faces (<= 8% darker)
        Material GetArchFragMat(Material parentMat, FragFacadeSpec spec)
        {
            if (parentMat == null) return null;
            Color32 pc = parentMat.color;
            string texId = parentMat.mainTexture != null ? parentMat.mainTexture.name : "p";
            string cacheKey = spec.key + "_" + texId + "_" + pc.r + "_" + pc.g + "_" + pc.b;
            if (archFragMatCache.TryGetValue(cacheKey, out var cached) && cached != null) return cached;
            var m = new Material(parentMat) { enableInstancing = true };
            m.SetVector("_FragFacade", new Vector4(spec.style, spec.winScale, spec.ledgeScale, spec.accent));
            m.SetColor("_FragWinCol", spec.winCol);
            m.SetColor("_FragLedgeCol", spec.ledgeCol);
            m.SetColor("_FragAccentCol", spec.accentCol);
            archFragMatCache[cacheKey] = m;
            return m;
        }

        // Pick exterior vertical side faces deterministically; L40_T/L40_S keep their 2 outward vertical facade faces (moss-teal glass + cream trim) while inward/top fracture faces stay neutral grey concrete
        void ApplyFragFaceMask(Member fr, FragFacadeSpec spec)
        {
            if (fr == null || fr.mr == null || fr.d == null) return;
            Vector3 loc = Quaternion.Inverse(fr.d.q) * (fr.spawn - fr.d.p);
            int xBit = loc.x >= 0f ? 1 : 2;
            int zBit = loc.z >= 0f ? 4 : 8;
            int mask;
            // Thin chunks or ~30% interior slices keep 1 exterior wall face; corner chunks keep 2 adjacent exterior wall faces
            float wx = fr.half.x * 2f, wz = fr.half.z * 2f;
            int h = Mathf.Abs(Mathf.RoundToInt(fr.spawn.x * 37f + fr.spawn.y * 17f + fr.spawn.z * 53f)) % 10;
            if (spec.key == "L40_T" || spec.key == "L40_S")
                mask = xBit | zBit;
            else if (wx < 1.15f && wz >= 1.15f) mask = xBit;
            else if (wz < 1.15f && wx >= 1.15f) mask = zBit;
            else if (h < 2) mask = (wx >= wz) ? zBit : xBit;
            else mask = xBit | zBit;
            if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
            fr.mr.GetPropertyBlock(crackMpb);
            crackMpb.SetFloat("_FragFace", mask);
            fr.mr.SetPropertyBlock(crackMpb);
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

        void RetintOfficeRowCore(GameObject blockGo, MeshRenderer mainMr, string bid)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            bool isTower = bid == "T";
            Color wallCol = bid == "O1" ? Hex32(0xE3, 0xDD, 0xD1)
                : bid == "O2" ? Hex32(0xD6, 0xDD, 0xE5)
                : bid == "O3" ? Hex32(0xD8, 0xDF, 0xD6)
                : Hex32(0xE2, 0xE6, 0xEC);
            Color spandrelCol = bid == "O2" ? Hex32(0x63, 0x85, 0x91)
                : bid == "O3" ? Hex32(0xB4, 0x94, 0x72)
                : Hex32(0xB8, 0x91, 0x6E);
            Color glassCol = (isTower || bid == "O2") ? Hex32(0x36, 0x62, 0x80) : Hex32(0x34, 0x51, 0x6A);
            Color parapetCol = bid == "O1" ? Hex32(0xC5, 0xBF, 0xB3)
                : bid == "O2" ? Hex32(0xB4, 0xC0, 0xCC)
                : Hex32(0xB8, 0xC2, 0xB5);

            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                Vector3 ls = r.transform.localScale;
                float mx = Mathf.Max(ls.x, Mathf.Max(ls.y, ls.z));
                float mn = Mathf.Min(ls.x, Mathf.Min(ls.y, ls.z));
                string n = r.gameObject.name;

                if (isTower)
                {
                    if (ColorDiff(c, Hex32(0x8E, 0xAF, 0xC4)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, glassCol, 0f, -1f, 0.22f);
                    else if (ColorDiff(c, Hex32(0xE9, 0xE7, 0xE2)) <= 0.04f)
                    {
                        bool isSpandrel = ls.y <= 0.50f && mx >= 4.0f;
                        r.sharedMaterial = isSpandrel
                            ? GetSkinMat("tx-concrete", spandrelCol, 0.90f, 0.56f, 0.05f)
                            : GetSkinMat("tx-concrete", wallCol, 0.90f, 0.56f, 0.04f);
                    }
                    else if (ColorDiff(c, Hex32(0xF4, 0xF1, 0xED)) <= 0.04f)
                    {
                        if (n == "kd cyl")
                            r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xD4, 0xDE, 0xE8), 0.88f, 0.56f, 0.10f);
                        else if (n == "kd ibox" || mn <= 0.16f)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x64, 0x74, 0x8B), 0.82f, 0.56f, 0.18f);
                        else
                            r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xF1, 0xF5, 0xF9), 0.92f, 0.56f, 0.04f);
                    }
                    else if (ColorDiff(c, Hex32(0xDF, 0xDD, 0xD7)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xCB, 0xD5, 0xE1), 0.88f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xC5, 0xC2, 0xBC)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x64, 0x74, 0x8B), 0.82f, 0.56f, 0.16f);
                }
                else
                {
                    if (ColorDiff(c, Hex32(0x90, 0x9C, 0xAC)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, glassCol, 0f, -1f, 0.22f);
                    else if (ColorDiff(c, Hex32(0xDE, 0xE3, 0xE8)) <= 0.04f)
                    {
                        bool isSpandrel = ls.y <= 0.50f && mx >= 4.0f;
                        r.sharedMaterial = isSpandrel
                            ? GetSkinMat("tx-concrete", spandrelCol, 0.90f, 0.56f, 0.05f)
                            : GetSkinMat("tx-concrete", wallCol, 0.88f, 0.56f, 0.04f);
                    }
                    else if (ColorDiff(c, Hex32(0xEC, 0xEF, 0xF2)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xF0, 0xF4, 0xF8), 0.92f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xCC, 0xD2, 0xD9)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", parapetCol, 0.88f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xC4, 0xCA, 0xD0)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x98, 0xA3, 0xAF), 0.88f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xE3, 0xE7, 0xEB)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", wallCol, 0.88f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xA8, 0xB4, 0xC3)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x64, 0x74, 0x8B), 0.82f, 0.56f, 0.16f);
                }
            }
        }

        void RetintOfficeRowGround(GameObject blockGo, MeshRenderer mainMr, string bid)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            bool isTower = bid == "T";
            Color wallCol = bid == "O1" ? Hex32(0xE3, 0xDD, 0xD1)
                : bid == "O2" ? Hex32(0xD6, 0xDD, 0xE5)
                : bid == "O3" ? Hex32(0xD8, 0xDF, 0xD6)
                : Hex32(0xD4, 0xD9, 0xE0);
            Color baseTrim = isTower ? Hex32(0x5A, 0x67, 0x74) : Hex32(0x5D, 0x6B, 0x78);

            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (isTower)
                {
                    if (ColorDiff(c, Hex32(0x8E, 0xAF, 0xC4)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x2E, 0x47, 0x5C), 0f, -1f, 0.22f);
                    else if (ColorDiff(c, Hex32(0xC4, 0xC0, 0xBB)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", baseTrim, 0.86f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xDF, 0xDD, 0xD7)) <= 0.04f)
                    {
                        r.sharedMaterial = n == "kd ibox"
                            ? GetSkinMat("tx-steel", Hex32(0x52, 0x62, 0x73), 0.82f, 0.56f, 0.18f)
                            : GetSkinMat("tx-concrete", wallCol, 0.88f, 0.56f, 0.04f);
                    }
                }
                else
                {
                    if (ColorDiff(c, Hex32(0x90, 0x9C, 0xAC)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x2E, 0x47, 0x5C), 0f, -1f, 0.22f);
                    else if (ColorDiff(c, Hex32(0xC4, 0xCA, 0xD0)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", baseTrim, 0.86f, 0.56f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xE3, 0xE7, 0xEB)) <= 0.04f)
                    {
                        r.sharedMaterial = n == "kd ibox"
                            ? GetSkinMat("tx-steel", Hex32(0x52, 0x62, 0x73), 0.82f, 0.56f, 0.18f)
                            : GetSkinMat("tx-concrete", wallCol, 0.88f, 0.56f, 0.04f);
                    }
                }
            }
        }

        // U-237 UX 30/12: L40 Twin Stage — crisp 3-tier hierarchy: bright ivory-cream podium -> moss-teal glass curtain shaft (0 diagonal glare) -> bright burnished bronze crown
        void RetintTwinStageCore(Member m, string bid)
        {
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            bool isTower = bid == "T";
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;
                Vector3 ls = r.transform.localScale;
                float wy = r.transform.position.y;

                if (isTower)
                {
                    bool isCrown = wy > 61.2f || n == "kd cyl" || n == "kd ibox";
                    bool isMidAccentBelt = wy > 34.0f && wy < 39.5f && ls.y <= 1.0f;

                    if (ColorDiff(c, Hex32(0x8E, 0xAF, 0xC4)) <= 0.04f)
                    {
                        // Rich moss-teal curtain glass (upgraded w/ noSheen=true -> 0 diagonal glare streaks, 0 blue clash w/ keep K)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x23, 0x60, 0x5A), 0f, -1f, 0.24f);
                    }
                    else if (ColorDiff(c, Hex32(0xE9, 0xE7, 0xE2)) <= 0.04f)
                    {
                        if (isCrown)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xE6, 0xBE, 0x6E), 0.80f, 0.76f, 0.30f);
                        else if (ls.y > 2.0f)
                            r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xDF, 0xE4, 0xDE), 0.92f, 0.74f, 0.04f); // sleek light sage-silver mullions letting moss-teal glass read clearly
                        else if (isMidAccentBelt)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xDF, 0xBA, 0x72), 0.80f, 0.76f, 0.30f); // single bright bronze mid-tower belt
                        else
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x46, 0x5D, 0x58), 0.84f, 0.66f, 0.18f); // clean moss-slate spandrel (eliminates monotonous brown stripes)
                    }
                    else if (ColorDiff(c, Hex32(0xF4, 0xF1, 0xED)) <= 0.04f)
                    {
                        if (n == "kd cyl" || wy > 63.4f)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xE2, 0xB7, 0x64), 0.80f, 0.76f, 0.30f); // bright burnished gold-bronze penthouse drum
                        else if (isCrown)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xF0, 0xCE, 0x82), 0.80f, 0.76f, 0.30f); // bright champagne-bronze parapet rail & crown fascia
                        else if (isMidAccentBelt)
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xDF, 0xBA, 0x72), 0.80f, 0.76f, 0.30f);
                        else
                            r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x3D, 0x56, 0x52), 0.84f, 0.66f, 0.18f);
                    }
                    else if (ColorDiff(c, Hex32(0xDF, 0xDD, 0xD7)) <= 0.04f)
                        r.sharedMaterial = isCrown
                            ? GetSkinMat("tx-steel", Hex32(0xE0, 0xB6, 0x66), 0.80f, 0.76f, 0.30f)
                            : GetSkinMat("tx-concrete", Hex32(0xEC, 0xE6, 0xDA), 0.92f, 0.74f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xC5, 0xC2, 0xBC)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xDA, 0xB0, 0x62), 0.80f, 0.76f, 0.30f);
                }
                else
                {
                    bool isHallCrown = wy > 28.5f || n == "kd cyl";
                    if (ColorDiff(c, Hex32(0x7C, 0x8A, 0x9C)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x23, 0x60, 0x5A), 0f, -1f, 0.24f);
                    else if (ColorDiff(c, Hex32(0xF2, 0xF5, 0xF8)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xFA, 0xF4, 0xE6), 0.94f, 0.76f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xF7, 0xF9, 0xFB)) <= 0.04f)
                        r.sharedMaterial = isHallCrown
                            ? GetSkinMat("tx-steel", Hex32(0xE8, 0xC4, 0x76), 0.82f, 0.78f, 0.30f)
                            : (n == "kd ibox"
                                ? GetSkinMat("tx-steel", Hex32(0xD8, 0xB4, 0x6E), 0.84f, 0.74f, 0.22f)
                                : GetSkinMat("tx-concrete", Hex32(0xFC, 0xF7, 0xEC), 0.94f, 0.76f, 0.04f));
                    else if (ColorDiff(c, Hex32(0xC8, 0xD1, 0xDD)) <= 0.04f || ColorDiff(c, Hex32(0xA8, 0xB4, 0xC3)) <= 0.04f || ColorDiff(c, Hex32(0xBB, 0xC0, 0xC7)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xDC, 0xB2, 0x66), 0.80f, 0.76f, 0.30f); // bright burnished bronze roof crown on hall S
                }
            }
        }

        void RetintTwinStageGround(GameObject blockGo, MeshRenderer mainMr, bool isTower)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (isTower)
                {
                    if (ColorDiff(c, Hex32(0x8E, 0xAF, 0xC4)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x23, 0x60, 0x5A), 0f, -1f, 0.24f);
                    else if (ColorDiff(c, Hex32(0xC4, 0xC0, 0xBB)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xCC, 0xA6, 0x62), 0.82f, 0.74f, 0.24f);
                    else if (ColorDiff(c, Hex32(0xDF, 0xDD, 0xD7)) <= 0.04f)
                    {
                        r.sharedMaterial = n == "kd ibox"
                            ? GetSkinMat("tx-steel", Hex32(0xBA, 0x94, 0x54), 0.82f, 0.72f, 0.24f)
                            : GetSkinMat("tx-concrete", Hex32(0xFA, 0xF3, 0xE4), 0.92f, 0.78f, 0.04f);
                    }
                }
                else
                {
                    if (ColorDiff(c, Hex32(0x7C, 0x8A, 0x9C)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x23, 0x60, 0x5A), 0f, -1f, 0.24f);
                    else if (ColorDiff(c, Hex32(0xBB, 0xC0, 0xC7)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0xC8, 0xA2, 0x60), 0.82f, 0.74f, 0.22f);
                    else if (ColorDiff(c, Hex32(0xD4, 0xD8, 0xDE)) <= 0.04f)
                    {
                        r.sharedMaterial = n == "kd ibox"
                            ? GetSkinMat("tx-steel", Hex32(0xB8, 0x92, 0x52), 0.82f, 0.72f, 0.22f)
                            : GetSkinMat("tx-concrete", Hex32(0xF9, 0xF2, 0xE4), 0.92f, 0.76f, 0.04f);
                    }
                }
            }
        }

        // U-237: L41 Harbour Hall tower shaft & ground floor (PA1 muted heritage terracotta brick + sunlit limestone belts + sea-slate glass + verdigris crown)
        void RetintHarbourHallCore(Member m)
        {
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (ColorDiff(c, Hex32(0xE6, 0xB6, 0xA1)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xC2, 0x76, 0x5A), 0.90f, 0.68f, 0.04f);
                else if (ColorDiff(c, Hex32(0x77, 0x93, 0x9A)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat(null, Hex32(0x2E, 0x4A, 0x52), 0f, -1f, 0.24f);
                else if (ColorDiff(c, Hex32(0xF8, 0xF4, 0xED)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xF8, 0xF2, 0xE4), 0.94f, 0.70f, 0.04f);
                else if (ColorDiff(c, Hex32(0x93, 0xC4, 0xBA)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x4E, 0x92, 0x84), 0.80f, 0.68f, 0.24f);
                else if (ColorDiff(c, Hex32(0xD1, 0xA0, 0x8D)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x98, 0x6A, 0x4E), 0.82f, 0.66f, 0.22f);
                else if (ColorDiff(c, Hex32(0xBB, 0x8D, 0x7D)) <= 0.04f)
                    r.sharedMaterial = n == "kd icyl"
                        ? GetSkinMat("tx-stone", Hex32(0xD4, 0xC6, 0xB4), 0.90f, 0.68f, 0.06f)
                        : GetSkinMat("tx-brick", Hex32(0xB4, 0x66, 0x4C), 0.90f, 0.66f, 0.04f);
            }
        }

        void RetintHarbourHallGround(GameObject blockGo, MeshRenderer mainMr)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (ColorDiff(c, Hex32(0x77, 0x93, 0x9A)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat(null, Hex32(0x2E, 0x4A, 0x52), 0f, -1f, 0.24f);
                else if (ColorDiff(c, Hex32(0xBB, 0x8D, 0x7D)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-brick", Hex32(0xB4, 0x66, 0x4C), 0.90f, 0.66f, 0.04f);
                else if (ColorDiff(c, Hex32(0xF8, 0xF4, 0xED)) <= 0.04f)
                {
                    r.sharedMaterial = n == "kd ibox"
                        ? GetSkinMat("tx-wood", Hex32(0x88, 0x5A, 0x3D), 0.72f, 0.66f, 0.08f)
                        : GetSkinMat("tx-stone", Hex32(0xF7, 0xF0, 0xE2), 0.94f, 0.70f, 0.04f);
                }
            }
        }

        void SkinHarbourHallVaultBay(Member m)
        {
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;
                if (n == "kd cyl" || ColorDiff(c, Hex32(0x9A, 0xC5, 0xBD)) <= 0.05f)
                    r.sharedMaterial = GetSkinMat("tx-steel", Hex32(0x52, 0x96, 0x88), 0.80f, 0.68f, 0.24f);
                else if (ColorDiff(c, Hex32(0xED, 0xE8, 0xDD)) <= 0.05f)
                {
                    bool isSideRib = Mathf.Abs(r.transform.localPosition.x) > 1.5f;
                    r.sharedMaterial = isSideRib
                        ? GetSkinMat("tx-concrete", Hex32(0xF2, 0xEB, 0xDE), 0.92f, 0.70f, 0.04f)
                        : GetSkinMat("tx-stone", Hex32(0xF7, 0xF0, 0xE2), 0.94f, 0.70f, 0.04f);
                }
            }

            // Visual-only architectural vault details (0 colliders): dark bay crevice seams + limestone ridge spine
            if (m.go.transform.Find("u237_vault_trim") != null) return;
            var root = new GameObject("u237_vault_trim");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            var matCrevice = GetSkinMat("tx-steel", Hex32(0x21, 0x42, 0x3E), 0.84f, 0.56f, 0.14f);
            var matRidge = GetSkinMat("tx-concrete", Hex32(0xEE, 0xE6, 0xD8), 0.92f, 0.70f, 0.06f);
            AddRoofBox(rt, "seam_w", new Vector3(-2.345f, 1.62f, 0f), new Vector3(0.07f, 1.68f, 10.54f), matCrevice, false);
            AddRoofBox(rt, "seam_e", new Vector3( 2.345f, 1.62f, 0f), new Vector3(0.07f, 1.68f, 10.54f), matCrevice, false);
            AddRoofBox(rt, "ridge_spine", new Vector3(0f, 2.61f, 0f), new Vector3(0.24f, 0.12f, 10.34f), matRidge, false);
            AddRoofBox(rt, "ridge_cap_n", new Vector3(0f, 2.55f,  5.14f), new Vector3(0.46f, 0.24f, 0.14f), matRidge, false);
            AddRoofBox(rt, "ridge_cap_s", new Vector3(0f, 2.55f, -5.14f), new Vector3(0.46f, 0.24f, 0.14f), matRidge, false);
            // Note: g7uRoofK has hide=true (m.mr is disabled while intact), so parent m.go activation cleanly hides root on break
        }

        // U-237 UX 30/12: L42 Back Court — lifted silver-granite front (+22-25%) w/ moss-teal glass & scattered warm golden lit bays vs bright sunlit ivory-sandstone rear & wings W1/W2
        void RetintBackCourtCore(Member m, string bid)
        {
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (bid == "T")
                {
                    Vector3 wp = r.transform.position;
                    Vector3 ls = r.transform.localScale;
                    bool isFrontFace = wp.x > 4.2f || wp.z < -4.7f;
                    bool isRoofCrown = wp.y > 57.8f;

                    if (isRoofCrown)
                    {
                        if (n == "kd cyl" || ColorDiff(c, Hex32(0xC5, 0xC2, 0xBC)) <= 0.04f)
                            r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x9A, 0xA3, 0xAE), 0.92f, 0.74f, 0.08f);
                        else
                            r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xDA, 0xDF, 0xE6), 0.94f, 0.76f, 0.04f);
                    }
                    else if (ColorDiff(c, Hex32(0xEE, 0xCD, 0x8C)) <= 0.04f)
                    {
                        int fi = Mathf.RoundToInt(wp.y / 6.2f);
                        int bi = Mathf.RoundToInt(wp.x * 1.1f + wp.z * 1.7f);
                        int bayHash = Mathf.Abs(fi * 31 + bi * 17 + fi * bi * 7) & 15;
                        bool warmLit = bayHash == 2 || bayHash == 11;
                        if (isFrontFace)
                        {
                            // Crisp moss-teal glass bays contrasting sharply against lifted silver granite, with a few tasteful warm champagne-gold lit windows (no neon yellow)
                            r.sharedMaterial = warmLit
                                ? GetSkinMat(null, Hex32(0xE8, 0xCB, 0x92), 0f, 0.92f, 0.22f)
                                : GetSkinMat(null, Hex32(0x2A, 0x66, 0x5E), 0f, -1f, 0.24f);
                        }
                        else
                        {
                            // U-346: Rear faces also get real architectural dark blue-teal windows (auto-upgraded by WindowGlass) instead of blank cream walls!
                            r.sharedMaterial = warmLit
                                ? GetSkinMat(null, Hex32(0xE8, 0xCB, 0x92), 0f, 0.88f, 0.20f)
                                : GetSkinMat(null, Hex32(0x2D, 0x5A, 0x68), 0f, -1f, 0.24f);
                        }
                    }
                    else if (ColorDiff(c, Hex32(0xC4, 0xC3, 0xC0)) <= 0.04f)
                    {
                        if (isFrontFace)
                        {
                            r.sharedMaterial = ls.y > 2.0f
                                ? GetSkinMat("tx-concrete", Hex32(0xBE, 0xC4, 0xCD), 0.92f, 0.74f, 0.08f)
                                : GetSkinMat("tx-concrete", Hex32(0xA6, 0xAD, 0xB8), 0.92f, 0.72f, 0.06f);
                        }
                        else
                        {
                            // U-346: Refined warm sandstone rear piers/spandrels (lowered from blown-out #FFF7E8 to #CDBB98/#C2AF8E)
                            r.sharedMaterial = ls.y > 2.0f
                                ? GetSkinMat("tx-stone", Hex32(0xCD, 0xBB, 0x98), 0.92f, 0.80f, 0.04f)
                                : GetSkinMat("tx-stone", Hex32(0xC2, 0xAF, 0x8E), 0.92f, 0.78f, 0.04f);
                        }
                    }
                    else if (ColorDiff(c, Hex32(0xF3, 0xEC, 0xDD)) <= 0.04f || ColorDiff(c, Hex32(0xF4, 0xF1, 0xED)) <= 0.04f)
                    {
                        r.sharedMaterial = isFrontFace
                            ? GetSkinMat("tx-concrete", Hex32(0xD4, 0xD9, 0xE0), 0.94f, 0.76f, 0.04f)
                            : GetSkinMat("tx-stone", Hex32(0xDC, 0xCE, 0xB2), 0.92f, 0.82f, 0.04f);
                    }
                }
                else if (bid == "F")
                {
                    if (ColorDiff(c, Hex32(0x90, 0x9C, 0xAC)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x2A, 0x66, 0x5E), 0f, -1f, 0.24f);
                    else if (ColorDiff(c, Hex32(0xC4, 0xC3, 0xC0)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xB6, 0xBD, 0xC6), 0.92f, 0.74f, 0.06f);
                    else if (ColorDiff(c, Hex32(0xE2, 0xDC, 0xD1)) <= 0.04f || ColorDiff(c, Hex32(0xEC, 0xEF, 0xF2)) <= 0.04f || ColorDiff(c, Hex32(0xE3, 0xE7, 0xEB)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0xD0, 0xD6, 0xDE), 0.94f, 0.76f, 0.05f);
                    else
                        r.sharedMaterial = GetSkinMat("tx-concrete", Hex32(0x9E, 0xA5, 0xB0), 0.92f, 0.74f, 0.06f);
                }
                else if (bid == "W1" || bid == "W2")
                {
                    if (ColorDiff(c, Hex32(0xAD, 0xA0, 0x8D)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat(null, Hex32(0x2D, 0x63, 0x5C), 0f, -1f, 0.24f); // crisp moss-teal ribbon glass (replaces dark muddy brown)
                    else if (ColorDiff(c, Hex32(0xF3, 0xEC, 0xDD)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xE8, 0xDC, 0xC4), 0.92f, 0.82f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xF9, 0xF6, 0xF1)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xEE, 0xE4, 0xCF), 0.92f, 0.84f, 0.04f);
                    else if (ColorDiff(c, Hex32(0xE2, 0xDC, 0xD1)) <= 0.04f)
                        r.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xDC, 0xCE, 0xB4), 0.92f, 0.80f, 0.04f);
                    else
                        r.sharedMaterial = GetSkinMat("tx-stone", Hex32(0xCF, 0xBE, 0xA0), 0.92f, 0.78f, 0.06f);
                }
            }
        }

        void RetintBackCourtTowerGround(Member m, bool isRearPier)
        {
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                Vector3 wp = r.transform.position;
                bool isWallPanel = wp.x > 4.2f || wp.z < -4.7f;

                if (isWallPanel)
                {
                    // Lifted cool silver-granite front street walls (faces +X and -Z Unity)
                    r.sharedMaterial = ColorDiff(c, Hex32(0xB0, 0xB3, 0xB6)) <= 0.04f
                        ? GetSkinMat("tx-concrete", Hex32(0x98, 0x9F, 0xAA), 0.92f, 0.74f, 0.06f)
                        : GetSkinMat("tx-concrete", Hex32(0xB4, 0xBB, 0xC5), 0.92f, 0.74f, 0.06f);
                }
                else if (isRearPier)
                {
                    // Bright sunlit ivory base/capital collars on the 2 open rear target piers
                    r.sharedMaterial = ColorDiff(c, Hex32(0xB0, 0xB3, 0xB6)) <= 0.04f
                        ? GetSkinMat("tx-concrete", Hex32(0xF0, 0xE6, 0xD4), 0.94f, 0.90f, 0.04f)
                        : GetSkinMat("tx-concrete", Hex32(0xFF, 0xFA, 0xF0), 0.94f, 0.94f, 0.04f);
                }
                else
                {
                    r.sharedMaterial = ColorDiff(c, Hex32(0xB0, 0xB3, 0xB6)) <= 0.04f
                        ? GetSkinMat("tx-concrete", Hex32(0x9A, 0xA1, 0xAC), 0.92f, 0.74f, 0.06f)
                        : GetSkinMat("tx-concrete", Hex32(0xB6, 0xBD, 0xC6), 0.92f, 0.74f, 0.06f);
                }
            }
        }

        // Visual-only recessed warm amber glass atrium core framed by the 2 rear target piers (0 colliders, glows warmly on BOTH +Z and -X rear open sides, 100% hidden behind front granite gwall at q0)
        void BuildBackCourtAmberAtrium(Member m)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_amber_atrium") != null) return;
            var root = new GameObject("u237_amber_atrium");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            // a1mdC sits at Unity (0, 8.5, -1.5); rear piers sit at (+-4, 4, +1.5) (inner edges x=+-3.0); place recessed atrium cleanly inside x_world [-2.8..+2.8], z_world [-2.95..+1.25]
            rt.localPosition = new Vector3(0f, -4.40f, 0.65f);

            var matAmberGlass = GetSkinMat(null, Hex32(0xF4, 0xAD, 0x42), 0f, 0.94f, 0.30f);
            var matAmberGlow = GetSkinMat(null, Hex32(0xFF, 0xC9, 0x66), 0f, 0.98f, 0.24f);
            var matBronze = GetSkinMat("tx-steel", Hex32(0x6B, 0x44, 0x23), 0.80f, 0.66f, 0.22f);
            var matLintel = GetSkinMat("tx-stone", Hex32(0xFA, 0xF1, 0xDF), 0.94f, 0.80f, 0.04f);

            // Recessed glowing amber glass atrium core (5.6m x 7.6m x 4.2m — 0.2m clear of both rear piers and hidden inside front granite walls)
            AddRoofBox(rt, "atrium_core", Vector3.zero, new Vector3(5.60f, 7.60f, 4.20f), matAmberGlass, false);
            AddRoofBox(rt, "atrium_glow_z", new Vector3(0f, -0.05f, 1.98f), new Vector3(5.00f, 6.80f, 0.30f), matAmberGlow, false);
            AddRoofBox(rt, "atrium_glow_x", new Vector3(-2.68f, -0.05f, 0f), new Vector3(0.30f, 6.80f, 3.60f), matAmberGlow, false);

            // Bronze curtain mullions on +Z_unity rear courtyard face
            for (int mi = -2; mi <= 2; mi++)
                AddRoofBox(rt, "mul_zv" + mi, new Vector3(mi * 1.32f, 0f, 2.16f), new Vector3(0.15f, 7.72f, 0.14f), matBronze, false);
            AddRoofBox(rt, "mul_zh0", new Vector3(0f, -3.75f, 2.16f), new Vector3(5.72f, 0.26f, 0.18f), matBronze, false);
            AddRoofBox(rt, "mul_zh1", new Vector3(0f, -0.95f, 2.16f), new Vector3(5.72f, 0.16f, 0.16f), matBronze, false);
            AddRoofBox(rt, "mul_zh2", new Vector3(0f,  1.65f, 2.16f), new Vector3(5.72f, 0.16f, 0.16f), matBronze, false);
            AddRoofBox(rt, "mul_zh3", new Vector3(0f,  3.78f, 2.16f), new Vector3(5.72f, 0.26f, 0.18f), matBronze, false);

            // Bronze curtain mullions on -X open side face (clearly visible from q2!)
            for (int mi = -1; mi <= 1; mi++)
                AddRoofBox(rt, "mul_xv" + mi, new Vector3(-2.86f, 0f, mi * 1.32f), new Vector3(0.14f, 7.72f, 0.15f), matBronze, false);
            AddRoofBox(rt, "mul_xh0", new Vector3(-2.86f, -3.75f, 0f), new Vector3(0.18f, 0.26f, 4.32f), matBronze, false);
            AddRoofBox(rt, "mul_xh1", new Vector3(-2.86f, -0.95f, 0f), new Vector3(0.16f, 0.16f, 4.32f), matBronze, false);
            AddRoofBox(rt, "mul_xh2", new Vector3(-2.86f,  1.65f, 0f), new Vector3(0.16f, 0.16f, 4.32f), matBronze, false);
            AddRoofBox(rt, "mul_xh3", new Vector3(-2.86f,  3.78f, 0f), new Vector3(0.18f, 0.26f, 4.32f), matBronze, false);

            // Warm sunlit sandstone portico header lintel bridging the two rear piers just below a1mdC
            AddRoofBox(rt, "rear_lintel_z", new Vector3(0f, 3.85f, 3.15f), new Vector3(6.20f, 0.44f, 0.56f), matLintel, false);
            AddRoofBox(rt, "rear_lintel_x", new Vector3(-4.00f, 3.85f, -0.65f), new Vector3(0.56f, 0.44f, 4.00f), matLintel, false);

            syncedDecorVis.Add(new SyncedDecorVis { host = m.mr, detail = root });
        }

        // U-237: L43 Fuel Yard (U43/2-ART.md PA1) — cool industrial precast concrete + gunmetal steel corner frames/spandrels + bright safety-yellow catwalks + distinct T1 louver penthouse vs T2 twin silver roof tanks (0 colliders)
        void RetintFuelYardCore(Member m, string bid)
        {
            bool isT1 = bid == "T1";
            var matConcreteShaft = GetSkinMat("tx-concrete", isT1 ? Hex32(0xD8, 0xDF, 0xE6) : Hex32(0xE0, 0xE7, 0xEE), 0.92f, 0.84f, 0.04f);
            var matConcreteLedge = GetSkinMat("tx-concrete", isT1 ? Hex32(0xC8, 0xD1, 0xDA) : Hex32(0xD2, 0xDB, 0xE4), 0.92f, 0.82f, 0.04f);
            var matCornerSteel = GetSkinMat("tx-steel", Hex32(0x58, 0x67, 0x76), 0.80f, 0.78f, 0.22f);
            var matBeltSteel = GetSkinMat("tx-steel", Hex32(0x7C, 0x8A, 0x98), 0.82f, 0.80f, 0.16f);
            var matPipeSteel = GetSkinMat("tx-steel", Hex32(0x6D, 0x7C, 0x8C), 0.80f, 0.78f, 0.22f);
            var matDeckSteel = GetSkinMat("tx-steel", Hex32(0x5C, 0x6B, 0x7A), 0.80f, 0.76f, 0.18f);
            var matClampSilver = GetSkinMat("tx-steel", Hex32(0xB0, 0xBC, 0xC8), 0.80f, 0.82f, 0.24f);
            var matSafetyYellow = GetSkinMat(null, Hex32(0xFA, 0xC8, 0x36), 0f, 0.92f, 0.22f);
            var matRoofSlab = GetSkinMat("tx-concrete", Hex32(0xC4, 0xCE, 0xD8), 0.92f, 0.80f, 0.04f);
            var matRoofPlinth = GetSkinMat("tx-concrete", Hex32(0x82, 0x8E, 0x9C), 0.90f, 0.76f, 0.06f);
            var matWindowGlass = GetWindowGlassMat(isT1 ? Hex32(0x58, 0x82, 0xA4) : Hex32(0x4E, 0x76, 0x98), true, true);

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;
                Vector3 ls = r.transform.localScale;
                Vector3 wp = r.transform.position;

                if (ColorDiff(c, Hex32(0x90, 0x9C, 0xAC)) <= 0.04f)
                {
                    bool isTallBay = n == "kd box" && ls.y > 4.0f && Mathf.Min(ls.x, ls.z) <= 0.12f;
                    bool isPipe = n == "kd icyl";
                    r.sharedMaterial = isTallBay ? matWindowGlass : (isPipe ? matPipeSteel : matDeckSteel);
                }
                else if (ColorDiff(c, Hex32(0xE5, 0xE6, 0xE7)) <= 0.04f)
                {
                    if (ls.y > 2.0f)
                    {
                        bool isCornerCol = isT1
                            ? (Mathf.Abs(wp.x + 9.0f) >= 4.4f && Mathf.Abs(wp.z - 1.0f) >= 4.4f)
                            : (Mathf.Abs(wp.x - 2.5f) >= 3.9f && Mathf.Abs(wp.z - 2.0f) >= 3.4f);
                        r.sharedMaterial = isCornerCol ? matCornerSteel : matConcreteShaft;
                    }
                    else
                    {
                        r.sharedMaterial = matConcreteLedge;
                    }
                }
                else if (ColorDiff(c, Hex32(0xF3, 0xDA, 0x83)) <= 0.05f)
                {
                    // Clean medium architectural steel-concrete floor spandrels so safety-yellow catwalks pop cleanly without dark zebra banding
                    r.sharedMaterial = matBeltSteel;
                }
                else if (ColorDiff(c, Hex32(0xFB, 0xCE, 0x3B)) <= 0.05f)
                {
                    r.sharedMaterial = matSafetyYellow;
                }
                else if (ColorDiff(c, Hex32(0xBB, 0xC0, 0xC7)) <= 0.04f)
                {
                    r.sharedMaterial = matClampSilver;
                }
                else if (ColorDiff(c, Hex32(0xF4, 0xF1, 0xED)) <= 0.04f)
                {
                    if (n == "kd cyl")
                    {
                        Vector3 lp = r.transform.localPosition;
                        Quaternion lr = r.transform.localRotation;
                        var mf = r.GetComponent<MeshFilter>();
                        r.enabled = false;
                        if (isT1)
                            BuildFuelYardT1LouverRoof(m, lp);
                        else if (mf != null && mf.sharedMesh != null)
                            BuildFuelYardT2TwinTanks(m, mf.sharedMesh, lp, lr);
                    }
                    else if (ls.x >= 8.0f && ls.z >= 7.0f)
                    {
                        r.sharedMaterial = matRoofSlab;
                    }
                    else
                    {
                        r.sharedMaterial = matCornerSteel;
                    }
                }
                else if (ColorDiff(c, Hex32(0xDF, 0xDD, 0xD7)) <= 0.04f)
                {
                    if (!isT1)
                        r.enabled = false; // T2 twin horizontal roof tanks sit on gunmetal saddle cradles directly on the roof deck
                    else
                        r.sharedMaterial = matRoofPlinth;
                }
                else if (ColorDiff(c, Hex32(0xC5, 0xC2, 0xBC)) <= 0.04f)
                {
                    r.sharedMaterial = matBeltSteel;
                }
            }
        }

        Material GetClearShopGlassMat()
        {
            const string key = "shop_clear_l43";
            if (glassMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var sh = Shader.Find("Sprites/Default");
            var mat = new Material(sh)
            {
                mainTexture = Texture2D.whiteTexture,
                color = new Color(0.62f, 0.85f, 0.98f, 0.20f),
                renderQueue = 3000
            };
            glassMatCache[key] = mat;
            return mat;
        }

        void RetintFuelYardGround(GameObject blockGo, MeshRenderer mainMr)
        {
            var matShopGlass = GetClearShopGlassMat();
            var matWall = GetSkinMat("tx-concrete", Hex32(0xD6, 0xDC, 0xE2), 0.92f, 0.84f, 0.04f);
            var matMullion = GetSkinMat("tx-steel", Hex32(0x4F, 0x5D, 0x6B), 0.80f, 0.76f, 0.20f);
            var matTrim = GetSkinMat("tx-steel", Hex32(0x64, 0x73, 0x82), 0.80f, 0.78f, 0.18f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (ColorDiff(c, Hex32(0x90, 0x9C, 0xAC)) <= 0.04f)
                {
                    // Crystal-clear translucent lobby showroom glass so all 11 red fuel tanks inside T1 & T2 pop at 393 px (U-236/U-237)
                    r.sharedMaterial = matShopGlass;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
                else if (ColorDiff(c, Hex32(0xEB, 0xEE, 0xF1)) <= 0.04f)
                    r.sharedMaterial = n == "kd ibox" ? matMullion : matWall;
                else if (ColorDiff(c, Hex32(0x9C, 0xA7, 0xB1)) <= 0.04f)
                    r.sharedMaterial = matTrim;
            }
        }

        void BuildFuelYardT1LouverRoof(Member m, Vector3 localPos)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_t1_louver") != null) return;
            var root = new GameObject("u237_t1_louver");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            rt.localPosition = localPos;

            var matBody = GetSkinMat("tx-steel", Hex32(0x58, 0x67, 0x76), 0.80f, 0.78f, 0.22f);
            var matLouver = GetSkinMat("tx-steel", Hex32(0x36, 0x44, 0x54), 0.84f, 0.66f, 0.16f);
            var matCap = GetSkinMat("tx-steel", Hex32(0xAE, 0xBA, 0xC6), 0.80f, 0.82f, 0.26f);
            var matYellow = GetSkinMat(null, Hex32(0xFA, 0xC8, 0x36), 0f, 0.92f, 0.22f);

            // Boxy industrial louver penthouse strictly within the replaced kd cyl footprint & height (0 colliders)
            AddRoofBox(rt, "housing", new Vector3(0f, 0.05f, 0f), new Vector3(4.30f, 1.80f, 6.20f), matBody, true);
            AddRoofBox(rt, "cap", new Vector3(0f, 1.04f, 0f), new Vector3(4.60f, 0.20f, 6.50f), matCap, true);
            AddRoofBox(rt, "trim_y", new Vector3(0f, -0.78f, 0f), new Vector3(4.48f, 0.16f, 6.38f), matYellow, false);
            for (int li = 0; li < 4; li++)
            {
                float ly = -0.42f + li * 0.34f;
                AddRoofBox(rt, "louv_x" + li, new Vector3(0f, ly, 0f), new Vector3(4.40f, 0.14f, 5.40f), matLouver, false);
                AddRoofBox(rt, "louv_z" + li, new Vector3(0f, ly, 0f), new Vector3(3.60f, 0.14f, 6.30f), matLouver, false);
            }
        }

        void BuildFuelYardT2TwinTanks(Member m, Mesh cylMesh, Vector3 localPos, Quaternion localRot)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_t2_twintanks") != null) return;
            var root = new GameObject("u237_t2_twintanks");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            rt.localPosition = localPos;

            var matTank = GetSkinMat("tx-steel", Hex32(0xBC, 0xC8, 0xD4), 0.78f, 0.84f, 0.28f);
            var matCradle = GetSkinMat("tx-steel", Hex32(0x58, 0x67, 0x76), 0.80f, 0.78f, 0.22f);
            var matYellow = GetSkinMat(null, Hex32(0xFA, 0xC8, 0x36), 0f, 0.92f, 0.22f);
            var matDark = GetSkinMat("tx-steel", Hex32(0x42, 0x51, 0x62), 0.82f, 0.72f, 0.20f);

            // Twin brushed-silver horizontal fuel tanks w/ safety-yellow hazard bands & steel cradles (strictly inside replaced kd cyl bounds, 0 colliders)
            float[] xs = { -1.32f, 1.32f };
            for (int ti = 0; ti < xs.Length; ti++)
            {
                float tx = xs[ti];
                AddRoofCyl(rt, "tank_" + ti, cylMesh, new Vector3(tx, 0.02f, 0f), localRot, new Vector3(2.04f, 6.30f, 2.04f), matTank, true);
                AddRoofCyl(rt, "band_a_" + ti, cylMesh, new Vector3(tx, 0.02f, -1.75f), localRot, new Vector3(2.13f, 0.34f, 2.13f), matYellow, false);
                AddRoofCyl(rt, "band_b_" + ti, cylMesh, new Vector3(tx, 0.02f,  1.75f), localRot, new Vector3(2.13f, 0.34f, 2.13f), matYellow, false);
                AddRoofCyl(rt, "cap_a_" + ti, cylMesh, new Vector3(tx, 0.02f, -3.20f), localRot, new Vector3(1.68f, 0.14f, 1.68f), matDark, false);
                AddRoofCyl(rt, "cap_b_" + ti, cylMesh, new Vector3(tx, 0.02f,  3.20f), localRot, new Vector3(1.68f, 0.14f, 1.68f), matDark, false);
                AddRoofBox(rt, "cradle_a_" + ti, new Vector3(tx, -0.68f, -1.95f), new Vector3(1.66f, 0.64f, 0.34f), matCradle, true);
                AddRoofBox(rt, "cradle_b_" + ti, new Vector3(tx, -0.68f,  1.95f), new Vector3(1.66f, 0.64f, 0.34f), matCradle, true);
                AddRoofBox(rt, "hatch_" + ti, new Vector3(tx, 1.08f, 0f), new Vector3(0.50f, 0.16f, 0.50f), matDark, false);
            }
            AddRoofBox(rt, "tie_beam", new Vector3(0f, -0.84f, 0f), new Vector3(4.30f, 0.16f, 0.32f), matCradle, false);
        }

        void BuildFuelYardLandingApron(Member m)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_landing_apron") != null) return;
            var root = new GameObject("u237_landing_apron");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            // T2 base is anchor=true at Unity (+2.5, -0.25, +2.0); apron spans x_world [+7.7..+15.9], z_world [-2.4..+6.4] -> max corner r=17.14 m < 19 m pad, 0 colliders, ignored by CameraRig framing
            rt.localPosition = new Vector3(9.30f, 0.32f, 0f);

            var matApron = GetSkinMat("tx-concrete", Hex32(0xCE, 0xD6, 0xDF), 0.92f, 0.80f, 0.04f);
            var matJoint = GetSkinMat("tx-concrete", Hex32(0x96, 0xA1, 0xAE), 0.92f, 0.74f, 0.04f);
            var matYellow = GetSkinMat(null, Hex32(0xFA, 0xC8, 0x36), 0f, 0.90f, 0.16f);
            var matDark = GetSkinMat("tx-steel", Hex32(0x4A, 0x56, 0x64), 0.82f, 0.70f, 0.18f);
            var matPipe = GetSkinMat("tx-steel", Hex32(0x6E, 0x7E, 0x90), 0.80f, 0.78f, 0.24f);

            AddRoofBox(rt, "slab", Vector3.zero, new Vector3(8.20f, 0.14f, 8.80f), matApron, false);
            AddRoofBox(rt, "joint_x", new Vector3(0f, 0.075f, 0f), new Vector3(8.00f, 0.02f, 0.08f), matJoint, false);
            AddRoofBox(rt, "joint_z", new Vector3(0f, 0.075f, 0f), new Vector3(0.08f, 0.02f, 8.60f), matJoint, false);

            // Safety-yellow & charcoal hazard edge strips marking the +X landing runway (PA1 concept)
            for (int si = 0; si < 7; si++)
            {
                float sz = -3.60f + si * 1.20f;
                AddRoofBox(rt, "hz_e_" + si, new Vector3(3.92f, 0.08f, sz), new Vector3(0.28f, 0.02f, 0.64f), (si & 1) == 0 ? matYellow : matDark, false);
            }
            for (int si = 0; si < 6; si++)
            {
                float sx = -3.00f + si * 1.20f;
                var smat = (si & 1) == 0 ? matYellow : matDark;
                AddRoofBox(rt, "hz_s_" + si, new Vector3(sx, 0.08f, -4.22f), new Vector3(0.64f, 0.02f, 0.28f), smat, false);
                AddRoofBox(rt, "hz_n_" + si, new Vector3(sx, 0.08f,  4.22f), new Vector3(0.64f, 0.02f, 0.28f), smat, false);
            }

            // Two low industrial ground conduits along rear +Z edge (height <= 0.45 m, 0 colliders)
            AddRoofBox(rt, "pipe_1", new Vector3(-0.60f, 0.24f, 3.68f), new Vector3(6.80f, 0.22f, 0.22f), matPipe, true);
            AddRoofBox(rt, "pipe_2", new Vector3(-0.80f, 0.24f, 3.30f), new Vector3(6.20f, 0.22f, 0.22f), matPipe, true);
            AddRoofBox(rt, "pipe_clamp_a", new Vector3(-2.60f, 0.20f, 3.49f), new Vector3(0.22f, 0.30f, 0.72f), matDark, false);
            AddRoofBox(rt, "pipe_clamp_b", new Vector3( 1.20f, 0.20f, 3.49f), new Vector3(0.22f, 0.30f, 0.72f), matDark, false);
        }

        // U-237: L44 Arcade Front (U44/2-ART.md PA1) — Art Deco cream-limestone & antique bronze department tower T + 2-tier stepped lantern crown (0 colliders)
        void RetintArcadeFrontCore(Member m)
        {
            var matPierCream = GetSkinMat("tx-stone", Hex32(0xF0, 0xE8, 0xD8), 0.92f, 0.84f, 0.04f);
            var matSpandrel = GetSkinMat("tx-concrete", Hex32(0xE8, 0xDD, 0xC8), 0.92f, 0.82f, 0.04f);
            var matCornice = GetSkinMat("tx-stone", Hex32(0xF2, 0xEA, 0xDA), 0.92f, 0.84f, 0.04f);
            var matBronze = GetSkinMat("tx-steel", Hex32(0xB3, 0x87, 0x4C), 0.80f, 0.78f, 0.24f);
            var matGlass = GetWindowGlassMat(Hex32(0x2B, 0x4D, 0x60), true, true);

            bool hasCrownHost = false;
            Vector3 crownCenterLocal = Vector3.zero;

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;
                Vector3 ls = r.transform.localScale;
                Vector3 lp = r.transform.localPosition;

                if (ColorDiff(c, Hex32(0xA8, 0xB4, 0xC3)) <= 0.04f)
                {
                    // Replace generic grey rooftop box on floor 7 with PA1 2-tier stepped Art Deco crown + bronze lantern
                    hasCrownHost = true;
                    crownCenterLocal = new Vector3(lp.x, lp.y - 1.50f, lp.z);
                    r.enabled = false;
                }
                else if (ColorDiff(c, Hex32(0xF4, 0xEF, 0xE5)) <= 0.04f && lp.y > 4.0f)
                {
                    r.enabled = false;
                }
                else if (ColorDiff(c, Hex32(0xC4, 0xAD, 0x87)) <= 0.04f && n == "kd icyl")
                {
                    r.enabled = false;
                }
                else if (ColorDiff(c, Hex32(0xDA, 0xC0, 0x94)) <= 0.05f)
                {
                    if (lp.y > 4.0f)
                        r.enabled = false; // replaced by stepped Art Deco crown windows
                    else
                        r.sharedMaterial = matGlass;
                }
                else if (ColorDiff(c, Hex32(0xF8, 0xF5, 0xED)) <= 0.04f)
                {
                    r.sharedMaterial = ls.y > 3.0f ? matPierCream : matSpandrel;
                }
                else if (ColorDiff(c, Hex32(0xFB, 0xF8, 0xF3)) <= 0.04f)
                {
                    if (ls.x > 8.0f && ls.z > 8.0f)
                        r.sharedMaterial = matCornice;
                    else
                        r.sharedMaterial = matBronze;
                }
            }

            // Visual-only vertical Art Deco limestone pilasters & antique bronze fluted ribs on each quadrant block (0 colliders, falls cleanly with each floor)
            if (m.go.transform.Find("u237_t_ribs") == null)
            {
                var ribRoot = new GameObject("u237_t_ribs");
                var rt = ribRoot.transform;
                rt.SetParent(m.go.transform, false);
                float sx = m.spawn.x > -7.0f ? 1f : -1f;
                float sz = m.spawn.z > 6.5f ? 1f : -1f;

                // X-facing intermediate Art Deco pilaster + bronze fluted fin + corner bronze rib
                AddRoofBox(rt, "pil_x", new Vector3(sx * 2.13f, 0f, -sz * 0.42f), new Vector3(0.24f, 6.96f, 0.56f), matPierCream, false);
                AddRoofBox(rt, "flute_x", new Vector3(sx * 2.25f, 0f, -sz * 0.42f), new Vector3(0.08f, 6.96f, 0.16f), matBronze, false);
                AddRoofBox(rt, "fin_xc", new Vector3(sx * 2.24f, 0f, sz * 1.46f), new Vector3(0.10f, 6.96f, 0.20f), matBronze, false);

                // Z-facing intermediate Art Deco pilaster + bronze fluted fin + corner bronze rib
                AddRoofBox(rt, "pil_z", new Vector3(-sx * 0.42f, 0f, sz * 2.13f), new Vector3(0.56f, 6.96f, 0.24f), matPierCream, false);
                AddRoofBox(rt, "flute_z", new Vector3(-sx * 0.42f, 0f, sz * 2.25f), new Vector3(0.16f, 6.96f, 0.08f), matBronze, false);
                AddRoofBox(rt, "fin_zc", new Vector3(sx * 1.46f, 0f, sz * 2.24f), new Vector3(0.20f, 6.96f, 0.10f), matBronze, false);

                // Floor 7 bronze Art Deco pier crests crowning the vertical ribs
                if (m.d != null && m.d.floor == 7)
                {
                    AddRoofBox(rt, "crest_x", new Vector3(sx * 2.14f, 4.02f, -sz * 0.42f), new Vector3(0.26f, 0.64f, 0.58f), matBronze, false);
                    AddRoofBox(rt, "crest_z", new Vector3(-sx * 0.42f, 4.02f, sz * 2.14f), new Vector3(0.58f, 0.64f, 0.26f), matBronze, false);
                }
            }

            if (hasCrownHost)
                BuildArcadeFrontTowerCrown(m, crownCenterLocal, matPierCream, matBronze, matGlass);
        }

        void BuildArcadeFrontTowerCrown(Member m, Vector3 baseLocalPos, Material matCream, Material matBronze, Material matGlass)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_t_crown") != null) return;
            var root = new GameObject("u237_t_crown");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            rt.localPosition = baseLocalPos;

            var matLanternGlow = GetSkinMat(null, Hex32(0xEB, 0xCF, 0x88), 0f, 0.94f, 0.26f);
            var matBronzeDark = GetSkinMat("tx-steel", Hex32(0x8C, 0x67, 0x36), 0.80f, 0.72f, 0.26f);

            // Tier 1 stepped Art Deco drum (6.2 x 2.8 x 6.2 m, resting cleanly on cornice slab y = 0)
            AddRoofBox(rt, "t1_body", new Vector3(0f, 1.40f, 0f), new Vector3(6.20f, 2.80f, 6.20f), matCream, true);
            AddRoofBox(rt, "t1_win_x", new Vector3(0f, 1.35f, 0f), new Vector3(6.28f, 1.75f, 4.00f), matGlass, false);
            AddRoofBox(rt, "t1_win_z", new Vector3(0f, 1.35f, 0f), new Vector3(4.00f, 1.75f, 6.28f), matGlass, false);
            for (int ri = -1; ri <= 1; ri++)
            {
                float off = ri * 1.45f;
                AddRoofBox(rt, "t1_rib_x" + ri, new Vector3(0f, 1.44f, off), new Vector3(6.38f, 2.66f, 0.22f), matBronze, false);
                AddRoofBox(rt, "t1_rib_z" + ri, new Vector3(off, 1.44f, 0f), new Vector3(0.22f, 2.66f, 6.38f), matBronze, false);
            }
            AddRoofBox(rt, "t1_cap", new Vector3(0f, 2.88f, 0f), new Vector3(6.48f, 0.24f, 6.48f), matBronze, true);

            // Tier 2 stepped Art Deco crown (4.3 x 1.9 x 4.3 m)
            AddRoofBox(rt, "t2_body", new Vector3(0f, 3.92f, 0f), new Vector3(4.30f, 1.88f, 4.30f), matCream, true);
            AddRoofBox(rt, "t2_win_x", new Vector3(0f, 3.88f, 0f), new Vector3(4.38f, 1.15f, 2.50f), matGlass, false);
            AddRoofBox(rt, "t2_win_z", new Vector3(0f, 3.88f, 0f), new Vector3(2.50f, 1.15f, 4.38f), matGlass, false);
            AddRoofBox(rt, "t2_rib_x", new Vector3(0f, 3.92f, 0f), new Vector3(4.46f, 1.84f, 0.22f), matBronze, false);
            AddRoofBox(rt, "t2_rib_z", new Vector3(0f, 3.92f, 0f), new Vector3(0.22f, 1.84f, 4.46f), matBronze, false);
            AddRoofBox(rt, "t2_cap", new Vector3(0f, 4.94f, 0f), new Vector3(4.56f, 0.22f, 4.56f), matBronze, true);

            // Stepped bronze-and-glass lantern cupola + finial (top at +7.35 m local -> worldY 66.65 m matching original antenna height)
            AddRoofBox(rt, "lant_base", new Vector3(0f, 5.20f, 0f), new Vector3(2.80f, 0.34f, 2.80f), matBronzeDark, true);
            AddRoofBox(rt, "lant_glow", new Vector3(0f, 6.08f, 0f), new Vector3(1.88f, 1.46f, 1.88f), matLanternGlow, false);
            for (int cx = -1; cx <= 1; cx += 2)
                for (int cz = -1; cz <= 1; cz += 2)
                    AddRoofBox(rt, "lant_post_" + cx + "_" + cz, new Vector3(cx * 0.94f, 6.08f, cz * 0.94f), new Vector3(0.22f, 1.56f, 0.22f), matBronze, false);
            AddRoofBox(rt, "lant_cap", new Vector3(0f, 6.94f, 0f), new Vector3(2.30f, 0.24f, 2.30f), matBronze, true);
            AddRoofBox(rt, "lant_dome", new Vector3(0f, 7.18f, 0f), new Vector3(1.36f, 0.28f, 1.36f), matBronzeDark, false);
            AddRoofBox(rt, "lant_spire", new Vector3(0f, 7.56f, 0f), new Vector3(0.18f, 0.62f, 0.18f), matBronze, false);
        }

        void RetintArcadeFrontTowerGround(GameObject blockGo, MeshRenderer mainMr)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x2B, 0x4D, 0x60), true, true);
            var matWall = GetSkinMat("tx-stone", Hex32(0xF0, 0xE8, 0xD8), 0.92f, 0.84f, 0.04f);
            var matBronze = GetSkinMat("tx-steel", Hex32(0xB3, 0x87, 0x4C), 0.80f, 0.78f, 0.24f);
            var matPlinth = GetSkinMat("tx-stone", Hex32(0xD2, 0xC2, 0xA6), 0.92f, 0.78f, 0.04f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                string n = r.gameObject.name;

                if (ColorDiff(c, Hex32(0x72, 0x95, 0xA5)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xF8, 0xF5, 0xED)) <= 0.04f)
                    r.sharedMaterial = n == "kd ibox" ? matBronze : matWall;
                else if (ColorDiff(c, Hex32(0xC4, 0xAD, 0x87)) <= 0.04f)
                    r.sharedMaterial = r.transform.localPosition.y > 0f ? matBronze : matPlinth;
            }
        }

        void RetintArcadeFrontShopWall(GameObject blockGo, MeshRenderer mainMr)
        {
            var matAwnDark = GetSkinMat("tx-wood", Hex32(0x2F, 0x6E, 0x56), 0.72f, 0.82f, 0.06f);
            var matAwnDeep = GetSkinMat("tx-wood", Hex32(0x21, 0x57, 0x43), 0.72f, 0.78f, 0.06f);
            var matGlass = GetWindowGlassMat(Hex32(0x2B, 0x4D, 0x60), false, true);
            var matKeystone = GetSkinMat("tx-stone", Hex32(0xF3, 0xEA, 0xD8), 0.92f, 0.84f, 0.04f);
            var matBelt = GetSkinMat("tx-stone", Hex32(0xBF, 0xA3, 0x73), 0.92f, 0.80f, 0.04f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x77, 0xAF, 0x9D)) <= 0.05f)
                    r.sharedMaterial = matAwnDark;
                else if (ColorDiff(c, Hex32(0x85, 0xBC, 0xAB)) <= 0.05f)
                    r.sharedMaterial = matAwnDeep;
                else if (ColorDiff(c, Hex32(0x93, 0x83, 0x7A)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xF6, 0xF2, 0xEA)) <= 0.04f)
                    r.sharedMaterial = matKeystone;
                else if (ColorDiff(c, Hex32(0xD4, 0x9C, 0x86)) <= 0.05f)
                    r.sharedMaterial = matBelt;
            }
        }

        void SkinArcadeFrontRoof(Member m)
        {
            var matSlate = GetSkinMat("tx-stone", Hex32(0x5A, 0x63, 0x6E), 0.92f, 0.78f, 0.08f);
            var matCornice = GetSkinMat("tx-stone", Hex32(0xE8, 0xD8, 0xB8), 0.92f, 0.84f, 0.04f);
            var matRidge = GetSkinMat("tx-steel", Hex32(0x46, 0x4F, 0x5A), 0.82f, 0.72f, 0.16f);
            var matGable = GetSkinMat("tx-stone", Hex32(0xDF, 0xC6, 0x97), 0.92f, 0.84f, 0.04f);

            bool hasSlopes = false;
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xA0, 0xA7, 0xAF)) <= 0.05f)
                {
                    r.sharedMaterial = matSlate;
                    hasSlopes = true;
                }
                else if (ColorDiff(c, Hex32(0x96, 0x6A, 0x58)) <= 0.05f)
                {
                    r.sharedMaterial = m.spawn.y > 17.0f ? matRidge : matCornice;
                }
            }

            // Heritage limestone gable-end parapets at the two ends of arcade A's pitched roof (0 colliders, strictly inside roof footprint)
            if (hasSlopes && m.go.transform.Find("u237_a_gables") == null)
            {
                var root = new GameObject("u237_a_gables");
                var rt = root.transform;
                rt.SetParent(m.go.transform, false);
                float[] ends = { -12.66f, 12.66f };
                for (int ei = 0; ei < ends.Length; ei++)
                {
                    float ex = ends[ei];
                    AddRoofBox(rt, "gable_base_" + ei, new Vector3(ex, -0.30f, 0f), new Vector3(0.28f, 1.05f, 6.20f), matGable, true);
                    AddRoofBox(rt, "gable_mid_" + ei, new Vector3(ex, 0.56f, 0f), new Vector3(0.28f, 0.90f, 3.60f), matGable, true);
                    AddRoofBox(rt, "gable_cap_" + ei, new Vector3(ex, 1.24f, 0f), new Vector3(0.36f, 0.46f, 1.36f), matCornice, true);
                }
            }
        }

        void BuildArcadeFrontStreetApron(Member m)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_arcade_street") != null) return;
            var root = new GameObject("u237_arcade_street");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            // A base is anchor=true at Unity (+0.5, -0.25, -3.5); promenade sits in front toward -Z_unity (web +Z): x_world [-10.5..+11.5], z_world [-12.6..-7.2] -> max r = 17.06 m < 17.7 m pad, 0 colliders, ignored by CameraRig framing
            rt.localPosition = new Vector3(0f, 0.30f, -6.40f);

            var matPave = GetSkinMat("tx-stone", Hex32(0xE8, 0xDB, 0xC2), 0.92f, 0.84f, 0.04f);
            var matJoint = GetSkinMat("tx-stone", Hex32(0xC8, 0xB8, 0x9C), 0.92f, 0.78f, 0.04f);
            var matCurb = GetSkinMat("tx-stone", Hex32(0xDC, 0xCC, 0xB0), 0.92f, 0.82f, 0.04f);
            var matBollard = GetSkinMat("tx-steel", Hex32(0x7A, 0x62, 0x42), 0.80f, 0.76f, 0.22f);

            AddRoofBox(rt, "promenade", Vector3.zero, new Vector3(22.0f, 0.14f, 5.40f), matPave, false);
            AddRoofBox(rt, "curb_front", new Vector3(0f, 0.06f, -2.58f), new Vector3(22.2f, 0.18f, 0.28f), matCurb, false);
            for (int ji = -4; ji <= 4; ji++)
                AddRoofBox(rt, "joint_" + ji, new Vector3(ji * 2.40f, 0.075f, 0f), new Vector3(0.08f, 0.02f, 5.10f), matJoint, false);
            AddRoofBox(rt, "joint_mid", new Vector3(0f, 0.075f, 0f), new Vector3(21.6f, 0.02f, 0.08f), matJoint, false);

            // Low heritage stone benches/planters (<= 0.45 m) & 4 slender bronze street bollards (<= 0.85 m < 1.0 m spec) matching PA1 concept
            AddRoofBox(rt, "planter_l", new Vector3(-7.60f, 0.26f, 1.95f), new Vector3(3.20f, 0.42f, 0.68f), matCurb, true);
            AddRoofBox(rt, "planter_r", new Vector3( 7.60f, 0.26f, 1.95f), new Vector3(3.20f, 0.42f, 0.68f), matCurb, true);
            float[] bx = { -8.60f, -2.80f, 2.80f, 8.60f };
            for (int bi = 0; bi < bx.Length; bi++)
            {
                AddRoofBox(rt, "bollard_" + bi, new Vector3(bx[bi], 0.46f, -1.95f), new Vector3(0.24f, 0.78f, 0.24f), matBollard, true);
                AddRoofBox(rt, "bollard_cap_" + bi, new Vector3(bx[bi], 0.88f, -1.95f), new Vector3(0.30f, 0.10f, 0.30f), matCurb, false);
            }
        }

        // U-237 / U-346: L45 Glass Keep — crisp steel-blue-grey architectural glass tower G + dark anodized steel mullions & lobby entrance portal (0 colliders, 0 keep blue)
        void RetintGlassKeepCore(Member m)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x74, 0x8E, 0x9E), true, true);
            var matCrownGlass = GetWindowGlassMat(Hex32(0x92, 0xAC, 0xBC), true, true);
            var matMullion = GetSkinMat("tx-steel", Hex32(0x52, 0x63, 0x70), 0.78f, 0.76f, 0.22f);
            var matPlatinum = GetSkinMat("tx-steel", Hex32(0xC6, 0xD1, 0xDA), 0.76f, 0.84f, 0.20f);
            var matTruss = GetSkinMat("tx-steel", Hex32(0x88, 0x98, 0xA6), 0.78f, 0.78f, 0.22f);
            var matLit = GetSkinMat(null, Hex32(0xFF, 0xF5, 0xCC), 0f, 0.96f, 0.24f);

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                Vector3 lp = r.transform.localPosition;
                Vector3 ls = r.transform.localScale;

                if (ColorDiff(c, Hex32(0x73, 0xC3, 0xC2)) <= 0.05f)
                {
                    bool isCrownSlope = m.d != null && m.d.floor == 7 && lp.y > 3.6f && ls.y < 3.0f;
                    r.sharedMaterial = isCrownSlope ? matCrownGlass : matGlass;
                }
                else if (ColorDiff(c, Hex32(0xBA, 0xEB, 0xE7)) <= 0.05f)
                {
                    r.sharedMaterial = matMullion;
                }
                else if (ColorDiff(c, Hex32(0xF2, 0xF5, 0xF8)) <= 0.05f)
                {
                    bool isRoofTruss = lp.y > 6.0f;
                    r.sharedMaterial = isRoofTruss ? matTruss : matPlatinum;
                }
                else if (ColorDiff(c, Hex32(0xFF, 0xF2, 0xD1)) <= 0.05f)
                {
                    r.sharedMaterial = matLit;
                }
            }
        }

        void RetintGlassKeepGround(GameObject blockGo, MeshRenderer mainMr, bool isSlab)
        {
            var matLobbyGlass = GetWindowGlassMat(Hex32(0x2E, 0x4E, 0x56), true, true);
            var matPlatinum = GetSkinMat("tx-steel", Hex32(0xDC, 0xE4, 0xEB), 0.74f, 0.84f, 0.22f);
            var matBrushed = GetSkinMat("tx-steel", Hex32(0xB8, 0xC6, 0xD4), 0.78f, 0.78f, 0.20f);
            var matConcrete = GetSkinMat("tx-concrete", Hex32(0xCE, 0xC7, 0xBC), 0.90f, 0.78f, 0.05f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x73, 0xC3, 0xC2)) <= 0.05f || ColorDiff(c, Hex32(0x76, 0x93, 0x9D)) <= 0.05f)
                    r.sharedMaterial = matLobbyGlass;
                else if (ColorDiff(c, Hex32(0xE7, 0xEC, 0xF1)) <= 0.05f || ColorDiff(c, Hex32(0xF2, 0xF5, 0xF8)) <= 0.05f)
                    r.sharedMaterial = matPlatinum;
                else if (ColorDiff(c, Hex32(0xCE, 0xD1, 0xD4)) <= 0.05f)
                    r.sharedMaterial = isSlab ? matBrushed : matConcrete;
            }
        }

        // U-346: Visual-only architectural lobby entrance portal + cantilevered glass-steel canopy on outer +X glass panel of L45 Glass Keep (0 colliders)
        void BuildGlassKeepEntrance(Member m)
        {
            if (m == null || m.go == null || m.go.transform.Find("u346_gk_entrance") != null) return;
            // Skip procedural portal if U-347 JSON already embeds lobby entrance kd (#3d4b56 / #224049) on g7uGcov
            var existingMrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < existingMrs.Length; i++)
            {
                var er = existingMrs[i];
                if (er == null || er == m.mr || er.sharedMaterial == null) continue;
                Color ec = er.sharedMaterial.color;
                if (ColorDiff(ec, Hex32(0x3D, 0x4B, 0x56)) < 0.04f || ColorDiff(ec, Hex32(0x22, 0x40, 0x49)) < 0.04f)
                    return;
            }
            var root = new GameObject("u346_gk_entrance");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            var matSteel = GetSkinMat("tx-steel", Hex32(0x34, 0x42, 0x4E), 0.80f, 0.72f, 0.22f);
            var matDoorGlass = GetWindowGlassMat(Hex32(0x22, 0x35, 0x42), false, true);
            var matVisor = GetSkinMat("tx-steel", Hex32(0xC4, 0xCF, 0xD8), 0.78f, 0.84f, 0.22f);
            var matHandle = GetSkinMat("tx-steel", Hex32(0xE4, 0xC8, 0x7A), 0.65f, 0.90f, 0.28f);

            float yFloor = m.d != null ? -m.d.h.y : -5.0f;
            float px = (m.d != null ? m.d.h.x : 0.1f) + 0.08f;

            // Flush architectural double lobby doors + steel frame + brass pulls + cantilevered canopy visor on outer +X face
            AddRoofBox(rt, "ent_frame", new Vector3(px, yFloor + 1.80f, 0f), new Vector3(0.20f, 3.60f, 3.16f), matSteel, false);
            AddRoofBox(rt, "ent_doorL", new Vector3(px + 0.05f, yFloor + 1.64f, -0.70f), new Vector3(0.14f, 3.16f, 1.30f), matDoorGlass, false);
            AddRoofBox(rt, "ent_doorR", new Vector3(px + 0.05f, yFloor + 1.64f,  0.70f), new Vector3(0.14f, 3.16f, 1.30f), matDoorGlass, false);
            AddRoofBox(rt, "ent_barL",  new Vector3(px + 0.13f, yFloor + 1.48f, -0.16f), new Vector3(0.06f, 0.86f, 0.06f), matHandle, false);
            AddRoofBox(rt, "ent_barR",  new Vector3(px + 0.13f, yFloor + 1.48f,  0.16f), new Vector3(0.06f, 0.86f, 0.06f), matHandle, false);
            AddRoofBox(rt, "ent_visor", new Vector3(px + 0.58f, yFloor + 3.74f, 0f), new Vector3(1.30f, 0.20f, 3.50f), matVisor, false);

            syncedDecorVis.Add(new SyncedDecorVis { host = m.mr, detail = root });
        }

        void RetintGlassKeepAnnexWall(GameObject blockGo, MeshRenderer mainMr, bool isCornerB)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x3C, 0x56, 0x62), false, true);
            var matTrim = GetSkinMat("tx-stone", isCornerB ? Hex32(0xED, 0xE3, 0xD2) : Hex32(0xF4, 0xEF, 0xE4), 0.92f, 0.84f, 0.04f);
            var matCanopyDark = GetSkinMat("tx-steel", Hex32(0x4C, 0x58, 0x66), 0.80f, 0.74f, 0.16f);
            var matCanopyLight = GetSkinMat("tx-steel", Hex32(0xDC, 0xE2, 0xE8), 0.78f, 0.82f, 0.18f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xAE, 0xCA, 0xD7)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xCD, 0xC5, 0xB5)) <= 0.05f || ColorDiff(c, Hex32(0xAD, 0xA0, 0x8D)) <= 0.05f)
                    r.sharedMaterial = matCanopyDark;
                else if (ColorDiff(c, Hex32(0xFB, 0xF8, 0xF3)) <= 0.04f)
                    r.sharedMaterial = matCanopyLight;
                else if (ColorDiff(c, Hex32(0xED, 0xE9, 0xE2)) <= 0.05f)
                    r.sharedMaterial = matTrim;
            }
        }

        // U-237 / U-298(2): L46 Night Market — brighter (+28%) warm honey-oak frames, soft muted awnings & hanging amber lanterns (0 colliders)
        void RetintNightMarketWall(Member m, string bid)
        {
            var matTimber = GetSkinMat("tx-wood", Hex32(0x9A, 0x76, 0x58), 0.78f, 0.78f, 0.04f);
            var matGlassDark = GetWindowGlassMat(Hex32(0x4A, 0x4C, 0x56), false, true);
            var matGlassWarm = GetSkinMat(null, Hex32(0xEE, 0xC6, 0x74), 0f, 0.96f, 0.22f);
            var matAwnCream = GetSkinMat("tx-stone", Hex32(0xF6, 0xEE, 0xDE), 0.92f, 0.86f, 0.04f);

            Color awnCol;
            if (bid == "C0") awnCol = Hex32(0x52, 0x82, 0x6E);
            else if (bid == "B1" || bid == "L1") awnCol = Hex32(0xC2, 0x86, 0x58);
            else if (bid == "B2" || bid == "L2") awnCol = Hex32(0xA8, 0x6E, 0x66);
            else awnCol = Hex32(0x5C, 0x84, 0x70);
            var matAwnMain = GetSkinMat("tx-wood", awnCol, 0.74f, 0.82f, 0.05f);

            int fl = m.d != null ? m.d.floor : 0;
            bool warmPane = fl == 0 || ((fl + Mathf.Abs(Mathf.RoundToInt(m.spawn.x * 2f + m.spawn.z * 2f))) % 3 == 0);

            Vector3 awnSum = Vector3.zero;
            int awnCnt = 0;

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xAE, 0xCA, 0xD7)) <= 0.05f)
                {
                    r.sharedMaterial = warmPane ? matGlassWarm : matGlassDark;
                }
                else if (ColorDiff(c, Hex32(0xED, 0xE9, 0xE2)) <= 0.05f)
                {
                    r.sharedMaterial = matTimber;
                }
                else if (ColorDiff(c, Hex32(0xFB, 0xDD, 0x86)) <= 0.05f || ColorDiff(c, Hex32(0xAF, 0x92, 0x7A)) <= 0.05f)
                {
                    r.sharedMaterial = matAwnMain;
                    awnSum += r.transform.localPosition;
                    awnCnt++;
                }
                else if (ColorDiff(c, Hex32(0xFB, 0xF8, 0xF3)) <= 0.04f)
                {
                    r.sharedMaterial = matAwnCream;
                    awnSum += r.transform.localPosition;
                    awnCnt++;
                }
            }

            // Hang 2 glowing amber lanterns neatly underneath each ground-floor shop awning (well above corner piers [0], 0 colliders)
            if (fl == 0 && awnCnt > 0 && m.go.transform.Find("u237_nm_awn_lanterns") == null)
            {
                Vector3 avg = awnSum / awnCnt;
                bool xFacing = Mathf.Abs(avg.x) > Mathf.Abs(avg.z);
                var root = new GameObject("u237_nm_awn_lanterns");
                var rt = root.transform;
                rt.SetParent(m.go.transform, false);

                var matLantern = GetSkinMat(null, Hex32(0xFA, 0xC8, 0x44), 0f, 0.98f, 0.26f);
                var matCap = GetSkinMat("tx-wood", Hex32(0x3B, 0x26, 0x1A), 0.78f, 0.68f, 0.08f);

                float[] offs = { -0.24f, 0.24f };
                for (int li = 0; li < offs.Length; li++)
                {
                    Vector3 lp = xFacing
                        ? new Vector3(avg.x * 1.24f, avg.y - 0.22f, avg.z + offs[li])
                        : new Vector3(avg.x + offs[li], avg.y - 0.22f, avg.z * 1.24f);
                    AddRoofBox(rt, "lan_" + li, lp, new Vector3(0.20f, 0.24f, 0.20f), matLantern, false);
                    AddRoofBox(rt, "cap_t_" + li, lp + new Vector3(0f, 0.13f, 0f), new Vector3(0.14f, 0.05f, 0.14f), matCap, false);
                    AddRoofBox(rt, "cap_b_" + li, lp + new Vector3(0f, -0.13f, 0f), new Vector3(0.12f, 0.04f, 0.12f), matCap, false);
                }
            }
        }

        // U-237: L46 Night Market pitched charcoal-slate roofs + courtyard-facing under-eave amber lantern row (0 colliders)
        void SkinNightMarketRoof(Member m, string bid)
        {
            var matSlateTile = GetSkinMat("tx-brick", Hex32(0x4E, 0x56, 0x66), 0.86f, 0.72f, 0.08f);
            var matFascia = GetSkinMat("tx-wood", Hex32(0x38, 0x3E, 0x4A), 0.78f, 0.68f, 0.08f);

            bool hasEaveBeams = false;
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x96, 0x9C, 0xA7)) <= 0.05f)
                {
                    r.sharedMaterial = matSlateTile;
                }
                else if (ColorDiff(c, Hex32(0x96, 0x6A, 0x58)) <= 0.05f)
                {
                    r.sharedMaterial = matFascia;
                    if (r.transform.localPosition.y < 0f) hasEaveBeams = true;
                }
            }

            if (hasEaveBeams && m.d != null && m.go.transform.Find("u237_nm_roof_lanterns") == null)
            {
                var root = new GameObject("u237_nm_roof_lanterns");
                var rt = root.transform;
                rt.SetParent(m.go.transform, false);

                var matLantern = GetSkinMat(null, Hex32(0xF9, 0xC4, 0x3E), 0f, 0.98f, 0.26f);
                var matCap = GetSkinMat("tx-wood", Hex32(0x3B, 0x26, 0x1A), 0.78f, 0.68f, 0.08f);
                var matCord = GetSkinMat("tx-wood", Hex32(0x36, 0x28, 0x20), 0.78f, 0.66f, 0.04f);

                bool faceZ = bid == "C0" || bid == "B1" || bid == "B2" || bid == "B3";
                bool faceX = bid == "C0" || bid == "L1" || bid == "L2" || bid == "L3";
                float ly = -0.60f;
                float hx = m.d.h.x, hz = m.d.h.z;

                if (faceZ)
                {
                    float zOut = -(hz + 0.14f);
                    AddRoofBox(rt, "cord_z", new Vector3(0f, ly + 0.18f, zOut), new Vector3(hx * 1.85f, 0.05f, 0.05f), matCord, false);
                    for (int li = 0; li < 4; li++)
                    {
                        float lx = Mathf.Lerp(-hx * 0.78f, hx * 0.78f, li / 3f);
                        AddRoofBox(rt, "lz_" + li, new Vector3(lx, ly, zOut), new Vector3(0.28f, 0.30f, 0.28f), matLantern, false);
                        AddRoofBox(rt, "lzc_" + li, new Vector3(lx, ly + 0.16f, zOut), new Vector3(0.18f, 0.06f, 0.18f), matCap, false);
                    }
                }
                if (faceX)
                {
                    float xOut = hx + 0.14f;
                    AddRoofBox(rt, "cord_x", new Vector3(xOut, ly + 0.18f, 0f), new Vector3(0.05f, 0.05f, hz * 1.85f), matCord, false);
                    for (int li = 0; li < 4; li++)
                    {
                        float lz = Mathf.Lerp(-hz * 0.78f, hz * 0.78f, li / 3f);
                        AddRoofBox(rt, "lx_" + li, new Vector3(xOut, ly, lz), new Vector3(0.28f, 0.30f, 0.28f), matLantern, false);
                        AddRoofBox(rt, "lxc_" + li, new Vector3(xOut, ly + 0.16f, lz), new Vector3(0.18f, 0.06f, 0.18f), matCap, false);
                    }
                }
            }
        }

        // U-237: L46 Night Market open stone-paved courtyard + low stone fountain & wooden market carts (<= 0.95 m, 0 colliders, strictly inside pad & clear of all 7 stalls)
        void BuildNightMarketPlaza(Member m)
        {
            if (m == null || m.go == null || m.go.transform.Find("u237_nm_plaza") != null) return;
            var root = new GameObject("u237_nm_plaza");
            var rt = root.transform;
            rt.SetParent(m.go.transform, false);
            // C0 base is anchor=true at Unity (-9.2, -0.2, +9.2); plaza center at Unity (+2.0, +0.05, -2.0) -> local (+11.2, +0.25, -11.2)
            // Plaza extents x[-5.0..+9.0], z[-9.0..+5.0]: >= 0.6 m clear of all 7 stalls, farthest corner r = 12.73 m << 17.7 m pad
            rt.localPosition = new Vector3(11.2f, 0.25f, -11.2f);

            var matPave = GetSkinMat("tx-stone", Hex32(0xE4, 0xD8, 0xC2), 0.92f, 0.84f, 0.04f);
            var matJoint = GetSkinMat("tx-stone", Hex32(0xC6, 0xB7, 0x9C), 0.92f, 0.78f, 0.04f);
            var matRim = GetSkinMat("tx-stone", Hex32(0xD8, 0xCC, 0xB8), 0.92f, 0.82f, 0.05f);
            var matWater = GetWindowGlassMat(Hex32(0x74, 0xBA, 0xC2), false, true);
            var matWood = GetSkinMat("tx-wood", Hex32(0x8C, 0x5E, 0x3C), 0.78f, 0.76f, 0.05f);
            var matWheel = GetSkinMat("tx-wood", Hex32(0x4E, 0x34, 0x22), 0.78f, 0.70f, 0.06f);

            AddRoofBox(rt, "plaza_slab", Vector3.zero, new Vector3(14.0f, 0.12f, 14.0f), matPave, false);
            for (int ji = -2; ji <= 2; ji++)
            {
                AddRoofBox(rt, "jx_" + ji, new Vector3(ji * 2.80f, 0.065f, 0f), new Vector3(0.08f, 0.02f, 13.6f), matJoint, false);
                AddRoofBox(rt, "jz_" + ji, new Vector3(0f, 0.065f, ji * 2.80f), new Vector3(13.6f, 0.02f, 0.08f), matJoint, false);
            }

            // Low circular market fountain at plaza (+3.2, 0, -3.2) -> world (+5.2, 0, -5.2), height 0.88 m <= 1.5 m spec (PrimitiveType.Cylinder height = 2 -> scale.y = h * 0.5)
            var ftn = new GameObject("fountain");
            ftn.transform.SetParent(rt, false);
            ftn.transform.localPosition = new Vector3(3.2f, 0.06f, -3.2f);
            AddRoofCyl(ftn.transform, "basin_rim", cylMesh, new Vector3(0f, 0.24f, 0f), Quaternion.identity, new Vector3(3.10f, 0.24f, 3.10f), matRim, true);
            AddRoofCyl(ftn.transform, "water", cylMesh, new Vector3(0f, 0.44f, 0f), Quaternion.identity, new Vector3(2.48f, 0.08f, 2.48f), matWater, false);
            AddRoofCyl(ftn.transform, "pedestal", cylMesh, new Vector3(0f, 0.54f, 0f), Quaternion.identity, new Vector3(0.72f, 0.28f, 0.72f), matRim, true);
            AddRoofCyl(ftn.transform, "bowl", cylMesh, new Vector3(0f, 0.82f, 0f), Quaternion.identity, new Vector3(1.16f, 0.08f, 1.16f), matRim, true);

            // Two small wooden night-market handcarts near front plaza edge (<= 0.92 m, 0 colliders)
            Vector3[] cartPos = { new Vector3(-2.4f, 0.06f, -4.4f), new Vector3(0.2f, 0.06f, -4.8f) };
            for (int ci = 0; ci < cartPos.Length; ci++)
            {
                var c = new GameObject("cart_" + ci);
                c.transform.SetParent(rt, false);
                c.transform.localPosition = cartPos[ci];
                c.transform.localEulerAngles = new Vector3(0f, ci == 0 ? 18f : -12f, 0f);
                AddRoofBox(c.transform, "bed", new Vector3(0f, 0.54f, 0f), new Vector3(1.38f, 0.38f, 0.86f), matWood, true);
                AddRoofBox(c.transform, "handle_l", new Vector3(-0.92f, 0.52f, -0.34f), new Vector3(0.56f, 0.08f, 0.08f), matWheel, false);
                AddRoofBox(c.transform, "handle_r", new Vector3(-0.92f, 0.52f,  0.34f), new Vector3(0.56f, 0.08f, 0.08f), matWheel, false);
                AddRoofCyl(c.transform, "wh_l", cylMesh, new Vector3(0.15f, 0.28f, -0.46f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.52f, 0.04f, 0.52f), matWheel, true);
                AddRoofCyl(c.transform, "wh_r", cylMesh, new Vector3(0.15f, 0.28f,  0.46f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.52f, 0.04f, 0.52f), matWheel, true);
            }
        }

        // U-237: L47 Crown Tower (U47/2-ART.md PA1) — cantilevered dark bronze-brown observation box (#5C4638) + burnished gold cornices & cantilever truss (#D4A34A) + reflective slate-teal glass (#2C4759) + ivory core penthouse (0 colliders, 0 keep blue, 0 barrel red)
        void RetintCrownTowerCrown(Member m)
        {
            var matBronze = GetSkinMat("tx-steel", Hex32(0x5C, 0x46, 0x38), 0.72f, 0.74f, 0.20f);
            var matBronzeDark = GetSkinMat("tx-steel", Hex32(0x46, 0x34, 0x29), 0.76f, 0.66f, 0.16f);
            var matGold = GetSkinMat("tx-steel", Hex32(0xD4, 0xA3, 0x4A), 0.64f, 0.84f, 0.28f);
            var matPentIvory = GetSkinMat("tx-concrete", Hex32(0xE6, 0xE1, 0xD7), 0.88f, 0.84f, 0.04f);
            var matGlass = GetWindowGlassMat(Hex32(0x2C, 0x47, 0x59), true, true);
            var matBeacon = GetSkinMat(null, Hex32(0xF5, 0xC4, 0x51), 0f, 0.96f, 0.26f);

            var diagMids = new List<Vector3>(3);
            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                Vector3 lp = r.transform.localPosition;

                if (ColorDiff(c, Hex32(0x73, 0x90, 0x9F)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xEB, 0xD1, 0x93)) <= 0.05f)
                    r.sharedMaterial = matGold;
                else if (ColorDiff(c, Hex32(0xF8, 0x8D, 0x8D)) <= 0.05f)
                    r.sharedMaterial = matBeacon;
                else if (ColorDiff(c, Hex32(0x87, 0x76, 0x69)) <= 0.05f)
                    r.sharedMaterial = matBronzeDark;
                else if (ColorDiff(c, Hex32(0xA2, 0x8F, 0x81)) <= 0.05f)
                {
                    if (lp.y > 5.0f)
                        r.sharedMaterial = matPentIvory;
                    else if (lp.y < -5.0f)
                    {
                        r.sharedMaterial = matGold;
                        if (lp.y < -6.2f) diagMids.Add(lp);
                    }
                    else if (lp.y < -4.2f)
                        r.sharedMaterial = matBronzeDark;
                    else
                        r.sharedMaterial = matBronze;
                }
            }

            if (m.go.transform.Find("u237_ct_crown_trim") == null)
            {
                var trim = new GameObject("u237_ct_crown_trim");
                var tt = trim.transform;
                tt.SetParent(m.go.transform, false);
                // Crisp lower burnished-gold cornice framing the dark bronze observation deck symmetrically with the upper cornice
                AddRoofBox(tt, "bot_gold_rim", new Vector3(0f, -4.82f, 0f), new Vector3(11.64f, 0.32f, 9.14f), matGold, true);
                // Secondary gold V-web struts inside the 3 existing cantilever bays (0 colliders, derived from live strut centers)
                for (int bi = 0; bi < diagMids.Count; bi++)
                {
                    Vector3 mid = diagMids[bi];
                    Vector3 corner = new Vector3(2.15f, -5.30f, mid.z);
                    Vector3 d = mid - corner;
                    float len = d.magnitude;
                    if (len > 0.5f)
                    {
                        var wb = AddRoofBox(tt, "vbrace_" + bi, (corner + mid) * 0.5f, new Vector3(len, 0.34f, 0.34f), matGold, true);
                        wb.transform.localRotation = Quaternion.FromToRotation(Vector3.right, d / len);
                    }
                }
            }
        }

        // U-237: L47 Crown Tower ivory concrete shaft T (#EAE6DE pilasters + #F3F0E9 floor ledges + #2C4759 reflective ribbon glass)
        void RetintCrownTowerShaft(Member m)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x2C, 0x47, 0x59), true, true);
            var matIvory = GetSkinMat("tx-concrete", Hex32(0xEA, 0xE6, 0xDE), 0.88f, 0.84f, 0.04f);
            var matLedge = GetSkinMat("tx-concrete", Hex32(0xF3, 0xF0, 0xE9), 0.90f, 0.86f, 0.04f);

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x93, 0xA8, 0xB1)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xF9, 0xF8, 0xF5)) <= 0.04f)
                    r.sharedMaterial = matLedge;
                else if (ColorDiff(c, Hex32(0xF6, 0xF4, 0xF0)) <= 0.04f)
                    r.sharedMaterial = matIvory;
            }
        }

        // U-237: L47 Crown Tower ground piers & recessed stone/glass lobby (bright #F0ECE4 piers contrasting #A89E90 recessed lobby walls & bronze mullions)
        void RetintCrownTowerGroundPier(GameObject blockGo, MeshRenderer mainMr)
        {
            var matLobbyGlass = GetWindowGlassMat(Hex32(0x2C, 0x47, 0x59), true, true);
            var matLobbyStone = GetSkinMat("tx-stone", Hex32(0xA8, 0x9E, 0x90), 0.90f, 0.76f, 0.04f);
            var matPierCap = GetSkinMat("tx-concrete", Hex32(0xF3, 0xEF, 0xE8), 0.88f, 0.86f, 0.04f);
            var matPlinth = GetSkinMat("tx-stone", Hex32(0xB5, 0xAC, 0x9E), 0.90f, 0.76f, 0.04f);
            var matMullion = GetSkinMat("tx-steel", Hex32(0x4E, 0x3D, 0x31), 0.74f, 0.74f, 0.22f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                Vector3 ls = r.transform.localScale;

                if (ColorDiff(c, Hex32(0x93, 0xA8, 0xB1)) <= 0.05f)
                    r.sharedMaterial = matLobbyGlass;
                else if (ColorDiff(c, Hex32(0xC2, 0xBD, 0xB2)) <= 0.05f)
                    r.sharedMaterial = matPlinth;
                else if (ColorDiff(c, Hex32(0xF3, 0xF0, 0xEA)) <= 0.05f)
                {
                    if (ls.y > 3.0f && ls.x < 0.14f && ls.z < 0.14f)
                        r.sharedMaterial = matMullion;
                    else if (ls.y > 4.0f)
                        r.sharedMaterial = matLobbyStone;
                    else
                        r.sharedMaterial = matPierCap;
                }
            }
        }

        // U-237: L47 Crown Tower 3 stepped sandstone galleries D1-D3 (#D7C8B2 sandstone, #2C4759 tall glass, #5C4638 bronze ground awning on D3)
        void RetintCrownTowerGalleryWall(GameObject blockGo, MeshRenderer mainMr, Color trimCol)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x2C, 0x47, 0x59), false, true);
            var matTrim = GetSkinMat("tx-stone", trimCol, 0.92f, 0.84f, 0.04f);
            var matAwningDark = GetSkinMat("tx-steel", Hex32(0x5C, 0x46, 0x38), 0.74f, 0.74f, 0.20f);
            var matAwningMid = GetSkinMat("tx-steel", Hex32(0x7A, 0x5E, 0x4A), 0.72f, 0.76f, 0.20f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xAE, 0xCA, 0xD7)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xC2, 0xAD, 0x93)) <= 0.05f)
                    r.sharedMaterial = matAwningDark;
                else if (ColorDiff(c, Hex32(0xFB, 0xF8, 0xF3)) <= 0.04f)
                    r.sharedMaterial = matAwningMid;
                else if (ColorDiff(c, Hex32(0xED, 0xE9, 0xE2)) <= 0.05f)
                    r.sharedMaterial = matTrim;
            }
        }

        // U-237: L49 Spiral Row central lantern tower T (#F2EDE2 limestone shaft + #DBD3C4 bands + #314654 slate ribbon glass + #499488 patinated verdigris copper lantern)
        void RetintSpiralRowTower(Member m)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x31, 0x46, 0x54), true, true);
            var matLimestone = GetSkinMat("tx-concrete", Hex32(0xF2, 0xED, 0xE2), 0.90f, 0.86f, 0.04f, true);
            var matBand = GetSkinMat("tx-stone", Hex32(0xDB, 0xD3, 0xC4), 0.92f, 0.84f, 0.04f, true);
            var matVerdigris = GetSkinMat("tx-steel", Hex32(0x49, 0x94, 0x88), 0.45f, 0.80f, 0.16f, true);
            var matVerdigrisBase = GetSkinMat("tx-steel", Hex32(0x3B, 0x7D, 0x72), 0.48f, 0.76f, 0.14f, true);

            var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x93, 0xA0, 0xA5)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0x92, 0xC8, 0xC1)) <= 0.05f)
                    r.sharedMaterial = matVerdigris;
                else if (ColorDiff(c, Hex32(0x77, 0xAD, 0xA6)) <= 0.05f)
                    r.sharedMaterial = matVerdigrisBase;
                else if (ColorDiff(c, Hex32(0xFD, 0xFB, 0xF8)) <= 0.04f)
                    r.sharedMaterial = matBand;
                else if (ColorDiff(c, Hex32(0xF9, 0xF7, 0xF2)) <= 0.04f)
                    r.sharedMaterial = matLimestone;
            }
        }

        // U-237: L49 Spiral Row ground piers & dark arched glass lobby for tower T
        void RetintSpiralRowGroundPier(GameObject blockGo, MeshRenderer mainMr)
        {
            var matLobbyGlass = GetWindowGlassMat(Hex32(0x31, 0x46, 0x54), true, true);
            var matLobbyStone = GetSkinMat("tx-stone", Hex32(0xB8, 0xAF, 0xA0), 0.90f, 0.78f, 0.04f, true);
            var matTrim = GetSkinMat("tx-concrete", Hex32(0xF6, 0xF2, 0xEA), 0.90f, 0.88f, 0.04f, true);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x93, 0xA0, 0xA5)) <= 0.05f)
                    r.sharedMaterial = matLobbyGlass;
                else if (ColorDiff(c, Hex32(0xD4, 0xCF, 0xC5)) <= 0.05f)
                    r.sharedMaterial = matLobbyStone;
                else if (ColorDiff(c, Hex32(0xF4, 0xF1, 0xEB)) <= 0.05f)
                    r.sharedMaterial = matTrim;
            }
        }

        // U-237: L49 Spiral Row stepped townhouse walls (W1/W2/S1/S2): warm stone/terracotta trim, deep slate glass & sienna/sage ground awnings
        void RetintSpiralRowHouseWall(GameObject blockGo, MeshRenderer mainMr, Color trimCol, Color awnCol)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x31, 0x46, 0x54), false, true);
            var matTrim = GetSkinMat("tx-stone", trimCol, 0.92f, 0.84f, 0.04f, true);
            var matAwn = GetSkinMat("tx-wood", awnCol, 0.65f, 0.80f, 0.06f, true);
            var matAwnCream = GetSkinMat("tx-stone", Hex32(0xF4, 0xEC, 0xDD), 0.90f, 0.86f, 0.04f, true);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xAE, 0xCA, 0xD7)) <= 0.05f)
                    r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0xED, 0xE9, 0xE2)) <= 0.05f || ColorDiff(c, Hex32(0xF9, 0xF7, 0xF2)) <= 0.04f)
                    r.sharedMaterial = matTrim;
                else if (ColorDiff(c, Hex32(0xFB, 0xF8, 0xF3)) <= 0.04f)
                    r.sharedMaterial = matAwnCream;
                else if (ColorDiff(c, Hex32(0xFB, 0xDD, 0x86)) <= 0.06f
                      || ColorDiff(c, Hex32(0xE1, 0x98, 0x95)) <= 0.06f
                      || ColorDiff(c, Hex32(0x92, 0xC8, 0xC1)) <= 0.06f)
                    r.sharedMaterial = matAwn;
            }
        }

        // U-301: L51 Lantern Street per-house stucco & roof palette matching U51/1-GD-SPEC.md §3
        static void LanternStreetHousePalette(string bid, float spawnX, out Color stucco, out Color roof, out string tag)
        {
            Color cCream = Hex32(0xF2, 0xE3, 0xC6);
            Color cHoney = Hex32(0xF0, 0xD4, 0x8A);
            Color cApricot = Hex32(0xE6, 0xB5, 0x96);
            Color cClay = Hex32(0xD9, 0x8C, 0x5F);
            Color cSage = Hex32(0xC9, 0xD2, 0xB4);
            Color cSand = Hex32(0xE9, 0xC9, 0xA0);
            Color rRed = Hex32(0x8A, 0x42, 0x31);
            Color rSlate = Hex32(0x52, 0x60, 0x6F);

            if (bid == "A1")
            {
                bool left = spawnX < -9.5f;
                stucco = left ? cCream : cClay;
                roof = left ? rRed : rSlate;
                tag = left ? "A1L" : "A1R";
            }
            else if (bid == "A2") { stucco = cHoney; roof = rRed; tag = "A2"; }
            else if (bid == "A3")
            {
                bool left = spawnX < 9.5f;
                stucco = left ? cSage : cCream;
                roof = left ? rSlate : rRed;
                tag = left ? "A3L" : "A3R";
            }
            else if (bid == "B1")
            {
                bool left = spawnX < -9.5f;
                stucco = left ? cSand : cSage;
                roof = left ? rSlate : rRed;
                tag = left ? "B1L" : "B1R";
            }
            else if (bid == "B2") { stucco = cApricot; roof = rSlate; tag = "B2"; }
            else
            {
                bool left = spawnX < 9.5f;
                stucco = left ? cClay : cHoney;
                roof = left ? rRed : rSlate;
                tag = left ? "B3L" : "B3R";
            }
        }

        // U-301: L51 Lantern Street ground shopfront decor (stone plinths, pine-moss doors, timber frames, iron lantern brackets & warm amber lanterns)
        void RetintLanternStreetGround(GameObject blockGo, MeshRenderer mainMr)
        {
            var matStone = GetSkinMat("tx-stone", Hex32(0xE6, 0xD9, 0xBD), 0.92f, 0.86f, 0.04f, true);
            var matDoor = GetSkinMat("tx-wood", Hex32(0x3B, 0x5D, 0x54), 0.60f, 0.78f, 0.08f, true);
            var matTimber = GetSkinMat("tx-wood", Hex32(0x6A, 0x46, 0x31), 0.66f, 0.76f, 0.05f, true);
            var matIron = GetSkinMat("tx-steel", Hex32(0x3B, 0x31, 0x2B), 0.74f, 0.68f, 0.16f, true);
            var matShopLit = GetSkinMat(null, Hex32(0xFC, 0xD2, 0x74), 0f, 0.98f, 0.24f);
            var matLantern = GetSkinMat(null, Hex32(0xFF, 0xA8, 0x44), 0f, 0.99f, 0.28f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0xDD, 0xD2, 0xBC)) <= 0.05f) r.sharedMaterial = matStone;
                else if (ColorDiff(c, Hex32(0x40, 0x5F, 0x56)) <= 0.05f) r.sharedMaterial = matDoor;
                else if (ColorDiff(c, Hex32(0x5C, 0x3B, 0x2A)) <= 0.05f) r.sharedMaterial = matTimber;
                else if (ColorDiff(c, Hex32(0x3B, 0x2A, 0x22)) <= 0.05f) r.sharedMaterial = matIron;
                else if (ColorDiff(c, Hex32(0xFF, 0xC4, 0x5F)) <= 0.06f) r.sharedMaterial = matShopLit;
                else if (ColorDiff(c, Hex32(0xFF, 0x9A, 0x3D)) <= 0.06f) r.sharedMaterial = matLantern;
            }
        }

        // U-301: L51 Lantern Street upper half-timbered facades (reflective WindowGlass, dark oak timber frames & 6 textured warm stucco plasters)
        void RetintLanternStreetUpper(GameObject blockGo, MeshRenderer mainMr)
        {
            var matGlass = GetWindowGlassMat(Hex32(0x32, 0x4F, 0x5E), false, true);
            var matTimber = GetSkinMat("tx-wood", Hex32(0x64, 0x42, 0x2E), 0.66f, 0.76f, 0.05f, true);
            var matTrim = GetSkinMat("tx-stone", Hex32(0xF0, 0xE6, 0xD2), 0.92f, 0.86f, 0.04f, true);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x5F, 0x7F, 0x8C)) <= 0.05f) r.sharedMaterial = matGlass;
                else if (ColorDiff(c, Hex32(0x5C, 0x3B, 0x2A)) <= 0.05f) r.sharedMaterial = matTimber;
                else if (ColorDiff(c, Hex32(0xEF, 0xE4, 0xCC)) <= 0.05f) r.sharedMaterial = matTrim;
                else if (ColorDiff(c, Hex32(0xF2, 0xE3, 0xC6)) <= 0.04f
                      || ColorDiff(c, Hex32(0xF0, 0xD4, 0x8A)) <= 0.04f
                      || ColorDiff(c, Hex32(0xE6, 0xB5, 0x96)) <= 0.04f
                      || ColorDiff(c, Hex32(0xD9, 0x8C, 0x5F)) <= 0.04f
                      || ColorDiff(c, Hex32(0xC9, 0xD2, 0xB4)) <= 0.04f
                      || ColorDiff(c, Hex32(0xE9, 0xC9, 0xA0)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-stone", c, 0.92f, 0.85f, 0.04f, true);
            }
        }

        // U-301: L51 Lantern Street pitched roofs (terracotta & slate tile texture, brick chimneys with stone caps, gable stucco & lit attic windows)
        void RetintLanternStreetRoof(GameObject blockGo, MeshRenderer mainMr)
        {
            var matRedRoof = GetSkinMat("tx-brick", Hex32(0x8C, 0x43, 0x32), 0.86f, -1f, 0.05f, true);
            var matSlateRoof = GetSkinMat("tx-stone", Hex32(0x52, 0x60, 0x70), 0.84f, 0.78f, 0.09f, true);
            var matChimney = GetSkinMat("tx-brick", Hex32(0x98, 0x48, 0x36), 0.84f, -1f, 0.04f, true);
            var matCap = GetSkinMat("tx-stone", Hex32(0xE6, 0xD9, 0xBD), 0.92f, 0.86f, 0.04f, true);
            var matTimber = GetSkinMat("tx-wood", Hex32(0x64, 0x42, 0x2E), 0.66f, 0.76f, 0.05f, true);
            var matTrim = GetSkinMat("tx-stone", Hex32(0xF0, 0xE6, 0xD2), 0.92f, 0.86f, 0.04f, true);
            var matAtticLit = GetSkinMat(null, Hex32(0xFC, 0xD2, 0x74), 0f, 0.98f, 0.24f);

            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;

                if (ColorDiff(c, Hex32(0x8E, 0x47, 0x35)) <= 0.05f) r.sharedMaterial = matRedRoof;
                else if (ColorDiff(c, Hex32(0x55, 0x60, 0x6E)) <= 0.05f) r.sharedMaterial = matSlateRoof;
                else if (ColorDiff(c, Hex32(0x7F, 0x3D, 0x2A)) <= 0.05f) r.sharedMaterial = matChimney;
                else if (ColorDiff(c, Hex32(0xDD, 0xD2, 0xBC)) <= 0.05f) r.sharedMaterial = matCap;
                else if (ColorDiff(c, Hex32(0x5C, 0x3B, 0x2A)) <= 0.05f) r.sharedMaterial = matTimber;
                else if (ColorDiff(c, Hex32(0xEF, 0xE4, 0xCC)) <= 0.05f) r.sharedMaterial = matTrim;
                else if (ColorDiff(c, Hex32(0xFF, 0xC4, 0x5F)) <= 0.06f) r.sharedMaterial = matAtticLit;
                else if (ColorDiff(c, Hex32(0xF2, 0xE3, 0xC6)) <= 0.04f
                      || ColorDiff(c, Hex32(0xF0, 0xD4, 0x8A)) <= 0.04f
                      || ColorDiff(c, Hex32(0xE6, 0xB5, 0x96)) <= 0.04f
                      || ColorDiff(c, Hex32(0xD9, 0x8C, 0x5F)) <= 0.04f
                      || ColorDiff(c, Hex32(0xC9, 0xD2, 0xB4)) <= 0.04f
                      || ColorDiff(c, Hex32(0xE9, 0xC9, 0xA0)) <= 0.04f)
                    r.sharedMaterial = GetSkinMat("tx-stone", c, 0.92f, 0.85f, 0.04f, true);
            }
        }

        // U-301: L51 Lantern Street low stone street-end flowerbeds (<= 0.62 m tall, 0 colliders, strictly outside building footprints & well inside 19 m pad)
        void BuildLanternStreetPlanters(Member baseMem, float localZ)
        {
            if (baseMem == null || baseMem.go == null || baseMem.go.transform.Find("u301_l51_planters") != null) return;
            var root = new GameObject("u301_l51_planters");
            var rt = root.transform;
            rt.SetParent(baseMem.go.transform, false);

            var matCurb = GetSkinMat("tx-stone", Hex32(0xDE, 0xD2, 0xBC), 0.92f, 0.84f, 0.04f);
            var matLeaf = GetSkinMat(null, Hex32(0x4E, 0x8E, 0x4A), 0f, 0.80f, 0.05f);
            var matBloomA = GetSkinMat(null, Hex32(0xF2, 0xA8, 0x44), 0f, 0.90f, 0.12f);
            var matBloomB = GetSkinMat(null, Hex32(0xE6, 0x6A, 0x52), 0f, 0.88f, 0.10f);

            float[] xs = { -14.5f, 14.5f };
            for (int pi = 0; pi < xs.Length; pi++)
            {
                var p = new GameObject("planter_" + pi);
                p.transform.SetParent(rt, false);
                p.transform.localPosition = new Vector3(xs[pi], 0.25f, localZ);
                AddRoofBox(p.transform, "box", new Vector3(0f, 0.20f, 0f), new Vector3(1.15f, 0.40f, 0.85f), matCurb, true);
                AddRoofBox(p.transform, "hedge", new Vector3(0f, 0.46f, 0f), new Vector3(0.95f, 0.24f, 0.68f), matLeaf, false);
                AddRoofBox(p.transform, "fl_l", new Vector3(-0.24f, 0.59f, 0.10f), new Vector3(0.22f, 0.12f, 0.22f), pi == 0 ? matBloomA : matBloomB, false);
                AddRoofBox(p.transform, "fl_r", new Vector3( 0.22f, 0.59f, -0.08f), new Vector3(0.22f, 0.12f, 0.22f), pi == 0 ? matBloomB : matBloomA, false);
            }
        }

        // U-342: L31 Star Dome — cohesive architectural skin eliminating neon #FF3000 brick & flat grey roofs (0 colliders, 0 keep blue)
        void SkinStarDome31Block(Member m, string k, ref Material skin)
        {
            string bid = m.d != null ? (m.d.bid ?? "") : "";
            if (k == "base")
            {
                skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCE, 0xBC), 0.92f, 0.82f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xD4, 0xCE, 0xC4), 0.05f, Hex32(0xE2, 0xD8, 0xC5), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xED, 0xE8, 0xDB), 0.05f, Hex32(0xEE, 0xE6, 0xD6), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "bk" || k == "bkw" || k == "mdB")
            {
                bool rotunda = bid == "A";
                Color c = k == "bk"
                    ? (rotunda ? Hex32(0xB6, 0x5A, 0x42) : Hex32(0xBA, 0x63, 0x47))
                    : k == "bkw"
                        ? (rotunda ? Hex32(0xC2, 0x66, 0x4C) : Hex32(0xC8, 0x71, 0x53))
                        : (rotunda ? Hex32(0xAC, 0x54, 0x3E) : Hex32(0xB5, 0x5E, 0x43));
                skin = GetSkinMat("tx-brick", c, 0.74f, 0.82f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xEF, 0xF2, 0xF4), 0.05f, Hex32(0xEE, 0xE6, 0xD6), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xD7, 0xDC, 0xE0), 0.05f, Hex32(0xE0, 0xD6, 0xC4), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xE9, 0xDF), 0.05f, Hex32(0xED, 0xE4, 0xD3), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xF0, 0xE8, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF4, 0xE7), 0.05f, Hex32(0xEC, 0xE2, 0xD0), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x87, 0x72), 0.06f, Hex32(0xAC, 0x58, 0x42), 0.80f, 0.04f, "tx-brick", 0.74f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0x9B, 0x83), 0.06f, Hex32(0xC2, 0x6B, 0x50), 0.82f, 0.04f, "tx-brick", 0.74f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xE6, 0xB2, 0x96), 0.06f, Hex32(0xD2, 0x86, 0x68), 0.82f, 0.04f, "tx-brick", 0.76f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x77, 0x7F), 0.06f, Hex32(0x49, 0x54, 0x62), 0.76f, 0.14f, "tx-steel", 0.80f);
                }
            }
            else if (k == "wpost" || k == "wwall" || k == "mdW")
            {
                Color c = k == "wpost" ? Hex32(0xA8, 0x72, 0x46) : k == "wwall" ? Hex32(0xCF, 0xA1, 0x6B) : Hex32(0x9C, 0x68, 0x3E);
                skin = GetSkinMat("tx-wood", c, 0.72f, 0.82f, 0.05f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xDC, 0xBB), 0.06f, Hex32(0xE8, 0xD2, 0xAF), 0.84f, 0.04f, "tx-wood", 0.76f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xA0, 0x7C), 0.06f, Hex32(0x9A, 0x6E, 0x46), 0.80f, 0.05f, "tx-wood", 0.70f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF4, 0xE7), 0.05f, Hex32(0xEF, 0xE6, 0xD4), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "concrete" || k == "cpan" || k == "mdC")
            {
                Color c = k == "cpan" ? Hex32(0xE8, 0xE1, 0xD3) : k == "concrete" ? Hex32(0xDC, 0xD4, 0xC5) : Hex32(0xD4, 0xCB, 0xBB);
                skin = GetSkinMat("tx-stone", c, 0.90f, 0.84f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0xD6, 0xD8), 0.05f, Hex32(0xD8, 0xD0, 0xC2), 0.84f, 0.04f, "tx-stone", 0.90f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xF0, 0xE8, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "g7roofL")
            {
                Color roofBase = (bid == "F" || bid == "G") ? Hex32(0x5B, 0x68, 0x76) : Hex32(0x50, 0x60, 0x70);
                skin = GetSkinMat("tx-stone", roofBase, 0.84f, 0.78f, 0.08f, true);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x8D, 0x98), 0.06f, roofBase, 0.78f, 0.08f, "tx-stone", 0.84f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA0, 0xAB), 0.06f, Hex32(0x62, 0x72, 0x82), 0.80f, 0.08f, "tx-stone", 0.84f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF4, 0xE7), 0.05f, Hex32(0xED, 0xE5, 0xD4), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEE, 0xE6, 0xD6), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xB0, 0xB3, 0xB6), 0.06f, Hex32(0x78, 0x82, 0x8C), 0.80f, 0.12f, "tx-steel", 0.82f);
                }
            }
        }

        // U-342: L32 The Bullet — brushed metallic observatory dome, heritage brick cottages with terracotta roofs & warm oiled-oak front hall
        void SkinTheBullet32Block(Member m, string k, ref Material skin)
        {
            string bid = m.d != null ? (m.d.bid ?? "") : "";
            if (k == "base")
            {
                skin = GetSkinMat("tx-stone", Hex32(0xD8, 0xCE, 0xBC), 0.92f, 0.82f, 0.04f);
            }
            else if (k == "concrete" || k == "mdC")
            {
                skin = GetSkinMat("tx-concrete", k == "concrete" ? Hex32(0xDE, 0xD7, 0xC9) : Hex32(0xD6, 0xCE, 0xC0), 0.88f, 0.84f, 0.05f);
                if (m.go != null)
                {
                    // Observatory dome (#cfe3ec outer / #afcad7 inner) -> burnished silver-titanium dome + visual brushed-steel vertical meridian ribs (U-346, 0 colliders)
                    RetintKdMatches(m.go, m.mr, Hex32(0xCF, 0xE3, 0xEC), 0.05f, Hex32(0xBC, 0xC8, 0xD4), 0.84f, 0.26f, "tx-steel", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xAF, 0xCA, 0xD7), 0.05f, Hex32(0x88, 0x98, 0xA8), 0.80f, 0.24f, "tx-steel", 0.80f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x77, 0x93, 0xAF), 0.06f, Hex32(0x4C, 0x59, 0x68), 0.78f, 0.16f, "tx-steel", 0.80f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.05f, Hex32(0xCC, 0xC5, 0xB8), 0.84f, 0.04f, "tx-concrete", 0.88f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEE, 0xE6, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                    if (k == "mdC" && m.go.transform.Find("u346_dome_ribs") == null)
                    {
                        Transform domeTf = null;
                        var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                        for (int i = 0; i < mrs.Length; i++)
                        {
                            if (mrs[i] != null && mrs[i].gameObject.name.IndexOf("dome", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                if (domeTf == null || mrs[i].transform.localScale.x > domeTf.localScale.x)
                                    domeTf = mrs[i].transform;
                            }
                        }
                        if (domeTf != null)
                        {
                            var ribs = new GameObject("u346_dome_ribs");
                            ribs.transform.SetParent(m.go.transform, false);
                            ribs.transform.localPosition = domeTf.localPosition;
                            var matRib = GetSkinMat("tx-steel", Hex32(0x52, 0x60, 0x6E), 0.80f, 0.76f, 0.24f);
                            float rx = domeTf.localScale.x * 0.50f;
                            float ry = domeTf.localScale.y * 0.50f;
                            // Flush observatory dome crown cap + vertical telescope shutter band + antenna finial (0 sticking-out edges)
                            AddRoofBox(ribs.transform, "dome_cap", new Vector3(0f, ry * 0.96f, 0f), new Vector3(rx * 0.42f, 0.18f, rx * 0.42f), matRib, false);
                            AddRoofBox(ribs.transform, "dome_finial", new Vector3(0f, ry * 1.10f, 0f), new Vector3(0.14f, 0.90f, 0.14f), matRib, false);
                            syncedDecorVis.Add(new SyncedDecorVis { host = m.mr, detail = ribs });
                        }
                    }
                }
            }
            else if (k == "bk" || k == "bkw" || k == "mdB")
            {
                Color c = k == "bk" ? Hex32(0xB6, 0x5A, 0x42) : k == "bkw" ? Hex32(0xC2, 0x65, 0x4B) : Hex32(0xAE, 0x54, 0x3E);
                skin = GetSkinMat("tx-brick", c, 0.74f, 0.82f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xF2, 0xEF, 0xE7), 0.05f, Hex32(0xE8, 0xDF, 0xCD), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xAF, 0x7C, 0x69), 0.06f, Hex32(0xA4, 0x54, 0x3E), 0.80f, 0.04f, "tx-brick", 0.74f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x77, 0x7F), 0.06f, Hex32(0x4C, 0x57, 0x63), 0.76f, 0.08f, "tx-wood", 0.70f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEF, 0xE7, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "wpost" || k == "wwall" || k == "mdW")
            {
                Color c = k == "wpost" ? Hex32(0xA5, 0x6E, 0x42) : k == "wwall" ? Hex32(0xC7, 0x93, 0x5B) : Hex32(0x9A, 0x65, 0x3C);
                skin = GetSkinMat("tx-wood", c, 0.68f, 0.82f, 0.05f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xA0, 0x7C), 0.06f, Hex32(0x8B, 0x5E, 0x3C), 0.78f, 0.05f, "tx-wood", 0.68f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x8C, 0x77), 0.06f, Hex32(0xB8, 0x6A, 0x4A), 0.80f, 0.05f, "tx-wood", 0.70f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEF, 0xE6, 0xD6), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "g7roofL")
            {
                bool brickRoof = bid == "B" || bid == "C";
                skin = brickRoof
                    ? GetSkinMat("tx-brick", Hex32(0xA8, 0x58, 0x3E), 0.72f, 0.80f, 0.06f, true)
                    : GetSkinMat("tx-stone", Hex32(0x52, 0x60, 0x6F), 0.84f, 0.78f, 0.08f, true);
                if (m.go != null)
                {
                    if (brickRoof)
                    {
                        // U-346: Unify sunlit & shaded roof slopes into one cohesive terracotta tile tone
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x87, 0x75), 0.06f, Hex32(0xB6, 0x5C, 0x42), 0.80f, 0.05f, "tx-brick", 0.78f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xD8, 0x98, 0x83), 0.06f, Hex32(0xB8, 0x5E, 0x43), 0.80f, 0.05f, "tx-brick", 0.78f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xC5, 0x8D, 0x78), 0.06f, Hex32(0xBA, 0x60, 0x45), 0.80f, 0.04f, "tx-brick", 0.78f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xAF, 0x7C, 0x69), 0.06f, Hex32(0x98, 0x4A, 0x36), 0.78f, 0.04f, "tx-brick", 0.78f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xCD, 0x93, 0x7C), 0.06f, Hex32(0xE4, 0xDA, 0xC8), 0.84f, 0.04f, "tx-stone", 0.92f);
                    }
                    else
                    {
                        RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x8D, 0x98), 0.06f, Hex32(0x52, 0x60, 0x6F), 0.78f, 0.08f, "tx-stone", 0.84f);
                        RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA0, 0xAB), 0.06f, Hex32(0x63, 0x72, 0x82), 0.80f, 0.08f, "tx-stone", 0.84f);
                        RetintKdMatches(m.go, m.mr, Hex32(0xE4, 0xC3, 0x9C), 0.06f, Hex32(0xC4, 0x8F, 0x58), 0.82f, 0.05f, "tx-wood", 0.70f);
                    }
                }
            }
        }

        // U-342: L34 Rivet Depot — industrial steel/concrete central tower, kiln-brown heritage brick depots (high contrast vs red explosive barrels) & corrugated zinc-slate roofs
        void SkinRivetDepot34Block(Member m, string k, ref Material skin)
        {
            if (k == "tank" || k == "rail" || k == "awn2") return;
            if (k == "base")
            {
                skin = GetSkinMat("tx-stone", Hex32(0xD2, 0xCA, 0xBC), 0.92f, 0.82f, 0.04f);
            }
            else if (k == "concrete" || k == "mdC")
            {
                skin = GetSkinMat(k == "concrete" ? "tx-pier" : "tx-concrete", k == "concrete" ? Hex32(0xD6, 0xCE, 0xC0) : Hex32(0xC4, 0xC0, 0xB8), 0.88f, 0.82f, 0.05f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x89, 0x91), 0.06f, Hex32(0x4A, 0x58, 0x68), 0.76f, 0.20f, "tx-steel", 0.78f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xCE, 0xD1, 0xD4), 0.05f, Hex32(0x6E, 0x7B, 0x88), 0.80f, 0.16f, "tx-steel", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xDC, 0xDC, 0xD8), 0.84f, 0.06f, "tx-concrete", 0.88f);
                    // U-346: Retint unmatched peach/coral floor slabs (#DD8C77/#FFA093) on tower A mdC so broken pieces never flash flat peach/orange
                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x8C, 0x77), 0.06f, Hex32(0x6A, 0x76, 0x84), 0.78f, 0.16f, "tx-steel", 0.80f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xA0, 0x93), 0.06f, Hex32(0xD4, 0xCC, 0xBC), 0.84f, 0.05f, "tx-concrete", 0.88f);
                }
            }
            else if (k == "bk" || k == "bkw" || k == "mdB")
            {
                Color c = k == "bk" ? Hex32(0xA8, 0x59, 0x42) : k == "bkw" ? Hex32(0xB6, 0x65, 0x4C) : Hex32(0x9E, 0x52, 0x3D);
                skin = GetSkinMat("tx-brick", c, 0.78f, 0.80f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x87, 0x72), 0.06f, Hex32(0xA4, 0x56, 0x40), 0.78f, 0.04f, "tx-brick", 0.78f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x88, 0xB0, 0x9C), 0.06f, Hex32(0x54, 0x72, 0x64), 0.78f, 0.06f, "tx-wood", 0.66f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xC2, 0xA0, 0x7C), 0.06f, Hex32(0x8E, 0x63, 0x40), 0.78f, 0.05f, "tx-wood", 0.68f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xC2, 0x93), 0.06f, Hex32(0xCF, 0xC6, 0xB6), 0.82f, 0.05f, "tx-concrete", 0.88f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF4, 0xE7), 0.05f, Hex32(0xE8, 0xDF, 0xCE), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEC, 0xE4, 0xD4), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x72, 0x77, 0x7F), 0.06f, Hex32(0x4A, 0x56, 0x64), 0.76f, 0.14f, "tx-steel", 0.80f);
                }
            }
            else if (k == "g7roofL")
            {
                skin = GetSkinMat("tx-steel", Hex32(0x55, 0x62, 0x70), 0.82f, 0.78f, 0.14f, true);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x8D, 0x98), 0.06f, Hex32(0x55, 0x62, 0x70), 0.78f, 0.14f, "tx-steel", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA0, 0xAB), 0.06f, Hex32(0x66, 0x74, 0x82), 0.80f, 0.14f, "tx-steel", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0x9B, 0x83), 0.06f, Hex32(0xB6, 0x65, 0x4C), 0.80f, 0.04f, "tx-brick", 0.70f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xE4, 0xC3, 0x9C), 0.06f, Hex32(0xDF, 0xD5, 0xC2), 0.84f, 0.04f, "tx-stone", 0.90f);
                }
            }
        }

        // U-342: L35 Grand Stage — Venetian terracotta front opera facade, warm Beaux-Arts limestone fly tower/wings & textured slate/bronze roofs (keep buildings untouched)
        void SkinGrandStage35Block(Member m, string k, ref Material skin)
        {
            if (k == "base")
            {
                skin = GetSkinMat("tx-stone", Hex32(0xDC, 0xD3, 0xC2), 0.92f, 0.84f, 0.04f);
            }
            else if (k == "bk" || k == "bkw")
            {
                skin = GetSkinMat("tx-brick", k == "bk" ? Hex32(0xB6, 0x5A, 0x44) : Hex32(0xC2, 0x66, 0x4E), 0.74f, 0.82f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFC, 0xF6), 0.04f, Hex32(0xEF, 0xE8, 0xDA), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xE4, 0xCE), 0.05f, Hex32(0xE5, 0xDC, 0xC9), 0.84f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "concrete" || k == "cpan" || k == "a1mdC" || k == "mdeck")
            {
                Color c = k == "cpan" ? Hex32(0xEA, 0xE2, 0xD2) : k == "concrete" ? Hex32(0xE0, 0xD8, 0xC8) : Hex32(0xD6, 0xCE, 0xBF);
                skin = GetSkinMat(k == "cpan" ? "tx-stone" : "tx-concrete", c, 0.90f, 0.84f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFC, 0xF6), 0.04f, Hex32(0xEF, 0xE8, 0xDA), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xEE, 0xE4, 0xCE), 0.05f, Hex32(0xE6, 0xDD, 0xCB), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x7A, 0x83), 0.06f, Hex32(0xA8, 0x4E, 0x58), 0.80f, 0.06f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xBB, 0x62, 0x6E), 0.06f, Hex32(0x8C, 0x3E, 0x47), 0.78f, 0.06f);
                }
            }
            else if (k == "rc")
            {
                skin = GetSkinMat("tx-stone", Hex32(0x8A, 0x83, 0x7A), 0.88f, 0.80f, 0.05f);
                if (m.go != null)
                    RetintKdMatches(m.go, m.mr, Hex32(0xFF, 0xFC, 0xF6), 0.04f, Hex32(0xEF, 0xE8, 0xDA), 0.86f, 0.04f, "tx-stone", 0.92f);
            }
            else if (k == "a1lite")
            {
                // Replace raw #ff8f5e slab core with slate/limestone so roof slabs & broken fragments never flash orange
                bool hasSlate = false;
                if (m.go != null)
                {
                    var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                    var matSlate = GetSkinMat("tx-stone", Hex32(0x52, 0x60, 0x6E), 0.82f, 0.78f, 0.10f, true);
                    var matSlateDark = GetSkinMat("tx-stone", Hex32(0x43, 0x50, 0x5D), 0.82f, 0.76f, 0.12f, true);
                    var matCopper = GetSkinMat("tx-steel", Hex32(0x5B, 0x80, 0x78), 0.76f, 0.82f, 0.22f, true);
                    var matLimestone = GetSkinMat("tx-stone", Hex32(0xEF, 0xE8, 0xDA), 0.92f, 0.86f, 0.04f, true);
                    var matGable = GetSkinMat("tx-stone", Hex32(0xE8, 0xDF, 0xCE), 0.90f, 0.84f, 0.04f, true);
                    var matBrass = GetSkinMat("tx-steel", Hex32(0xD8, 0xB2, 0x54), 0.70f, 0.88f, 0.26f, true);
                    for (int i = 0; i < mrs.Length; i++)
                    {
                        var r = mrs[i];
                        if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                        Color c = r.sharedMaterial.color;
                        bool isDome = r.gameObject.name.IndexOf("dome", System.StringComparison.OrdinalIgnoreCase) >= 0;
                        if (ColorDiff(c, Hex32(0xA3, 0xAD, 0xB8)) <= 0.06f) { r.sharedMaterial = isDome ? matCopper : matSlate; hasSlate = true; }
                        else if (ColorDiff(c, Hex32(0x90, 0x99, 0xA3)) <= 0.06f) { r.sharedMaterial = matSlateDark; hasSlate = true; }
                        else if (ColorDiff(c, Hex32(0xFF, 0xFC, 0xF6)) <= 0.04f) r.sharedMaterial = matLimestone;
                        else if (ColorDiff(c, Hex32(0xF9, 0xF2, 0xE1)) <= 0.05f) r.sharedMaterial = matGable;
                        else if (ColorDiff(c, Hex32(0xF5, 0xDA, 0x83)) <= 0.06f) r.sharedMaterial = matBrass;
                    }
                }
                skin = GetSkinMat("tx-stone", hasSlate ? Hex32(0x54, 0x62, 0x70) : Hex32(0xE5, 0xDD, 0xCC), 0.88f, 0.82f, 0.06f);
            }
        }

        // U-342: L36 Harbour Crane — gunmetal gantry steel & ochre cab A, weathered hull barge S, heritage brick warehouses B/C, warm terracotta apartments D/E & limestone towers F/G
        void SkinHarbourCrane36Block(Member m, string k, ref Material skin)
        {
            string bid = m.d != null ? (m.d.bid ?? "") : "";
            if (k == "base")
            {
                skin = GetSkinMat("tx-stone", Hex32(0xD4, 0xCC, 0xBC), 0.92f, 0.82f, 0.04f);
            }
            else if (k == "steel" || k == "mdS")
            {
                skin = GetSkinMat("tx-steel", Hex32(0x4F, 0x5E, 0x6E), 0.78f, 0.78f, 0.20f);
                if (m.go != null)
                    RetintKdMatches(m.go, m.mr, Hex32(0x80, 0xAE, 0xC0), 0.06f, Hex32(0x58, 0x69, 0x7B), 0.78f, 0.20f, "tx-steel", 0.78f);
            }
            else if (k == "wpost" || k == "wwall" || k == "mdW")
            {
                bool isCab = bid == "A";
                Color c = isCab
                    ? (k == "wpost" ? Hex32(0xB8, 0x78, 0x36) : k == "wwall" ? Hex32(0xD1, 0x94, 0x42) : Hex32(0xA6, 0x6A, 0x2E))
                    : (k == "wpost" ? Hex32(0x8C, 0x5E, 0x3C) : k == "wwall" ? Hex32(0xB5, 0x7C, 0x4A) : Hex32(0x9C, 0x6A, 0x3E));
                skin = GetSkinMat(isCab ? "tx-steel" : "tx-wood", c, isCab ? 0.72f : 0.68f, 0.82f, isCab ? 0.14f : 0.05f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0x96, 0xC5, 0xD8), 0.06f, Hex32(0x5B, 0x6D, 0x7E), 0.80f, 0.16f, "tx-steel", 0.80f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x80, 0xAE, 0xC0), 0.06f, Hex32(0x58, 0x69, 0x7B), 0.78f, 0.18f, "tx-steel", 0.78f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x88, 0xB0, 0x9C), 0.06f, Hex32(0x58, 0x78, 0x6A), 0.80f, 0.08f, "tx-steel", 0.76f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDD, 0x8C, 0x77), 0.06f, Hex32(0xC0, 0x64, 0x4A), 0.80f, 0.08f, "tx-steel", 0.76f);
                }
            }
            else if (k == "bk" || k == "bkw" || k == "mdB")
            {
                bool isWh = bid == "B" || bid == "C";
                Color c = k == "bk"
                    ? (isWh ? Hex32(0xB2, 0x59, 0x43) : Hex32(0xC4, 0x6E, 0x4E))
                    : k == "bkw"
                        ? (isWh ? Hex32(0xBE, 0x65, 0x4D) : Hex32(0xD0, 0x7B, 0x59))
                        : (isWh ? Hex32(0xA8, 0x52, 0x3D) : Hex32(0xBA, 0x65, 0x46));
                skin = GetSkinMat("tx-brick", c, isWh ? 0.72f : 0.74f, 0.82f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xC4, 0x87, 0x72), 0.06f, isWh ? Hex32(0xA8, 0x56, 0x42) : Hex32(0xBA, 0x67, 0x4A), 0.80f, 0.04f, "tx-brick", 0.74f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x88, 0xB0, 0x9C), 0.06f, Hex32(0x55, 0x73, 0x66), 0.78f, 0.06f, "tx-wood", 0.66f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xF9, 0xF4, 0xE7), 0.05f, Hex32(0xEC, 0xE3, 0xD2), 0.84f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEF, 0xE7, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "concrete" || k == "cpan" || k == "mdC")
            {
                bool isCranePier = bid == "A";
                Color c = isCranePier
                    ? (k == "concrete" ? Hex32(0xCF, 0xC9, 0xBE) : Hex32(0xC4, 0xBE, 0xB3))
                    : (k == "cpan" ? Hex32(0xE8, 0xE1, 0xD4) : k == "concrete" ? Hex32(0xDD, 0xD6, 0xC8) : Hex32(0xD5, 0xCE, 0xBF));
                skin = GetSkinMat(isCranePier ? "tx-concrete" : "tx-stone", c, 0.88f, 0.84f, 0.04f);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0xD5, 0xD6, 0xD8), 0.05f, Hex32(0xD8, 0xD1, 0xC4), 0.84f, 0.04f, "tx-stone", 0.90f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEF, 0xE7, 0xD8), 0.86f, 0.04f, "tx-stone", 0.92f);
                }
            }
            else if (k == "g7roofL")
            {
                bool isWh = bid == "B" || bid == "C";
                Color roofBase = (bid == "F" || bid == "G") ? Hex32(0x5A, 0x67, 0x75) : Hex32(0x52, 0x60, 0x6F);
                skin = GetSkinMat(isWh ? "tx-steel" : "tx-stone", roofBase, 0.82f, 0.78f, isWh ? 0.14f : 0.08f, true);
                if (m.go != null)
                {
                    RetintKdMatches(m.go, m.mr, Hex32(0x84, 0x8D, 0x98), 0.06f, roofBase, 0.78f, isWh ? 0.14f : 0.08f, isWh ? "tx-steel" : "tx-stone", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0x97, 0xA0, 0xAB), 0.06f, Hex32(0x63, 0x72, 0x81), 0.80f, isWh ? 0.14f : 0.08f, isWh ? "tx-steel" : "tx-stone", 0.82f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xDB, 0x9B, 0x83), 0.06f, Hex32(0xBE, 0x65, 0x4D), 0.80f, 0.04f, "tx-brick", 0.72f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xFB, 0xF9, 0xF6), 0.05f, Hex32(0xEE, 0xE6, 0xD6), 0.86f, 0.04f, "tx-stone", 0.92f);
                    RetintKdMatches(m.go, m.mr, Hex32(0xB0, 0xB3, 0xB6), 0.06f, Hex32(0x78, 0x82, 0x8C), 0.80f, 0.12f, "tx-steel", 0.82f);
                }
            }
        }

        GameObject AddRoofCyl(Transform parent, string name, Mesh mesh, Vector3 pos, Quaternion rot, Vector3 scale, Material mat, bool castShadow = true)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = rot;
            g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            return g;
        }

        static float ColorDiff(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
        }

        void RetintKdMatches(GameObject blockGo, MeshRenderer mainMr, Color fromCol, float tol, Color toCol, float hemiOverride = -1f, float specOverride = -1f, string texName = null, float texDesat = 0f)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            bool useWorldUv = !string.IsNullOrEmpty(texName);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Color c = r.sharedMaterial.color;
                float diff = Mathf.Abs(c.r - fromCol.r) + Mathf.Abs(c.g - fromCol.g) + Mathf.Abs(c.b - fromCol.b);
                if (diff <= tol)
                    r.sharedMaterial = GetSkinMat(texName, toCol, texDesat, hemiOverride, specOverride, useWorldUv);
            }
        }

        // U-324: Retint large flat hidden plates / backing discs (e.g. ceiling slabs, dome bases, 4.3 m clock backing discs)
        // to the tower's own cornice/wall tone before general gold finial retints run, so collapsed undersides never flash foreign yellow/orange.
        void RetintKdFlatPlateMatches(GameObject blockGo, MeshRenderer mainMr, Color fromCol, float tol, Color toCol, float minSpan = 3.5f, float maxThick = 0.35f, float hemiOverride = -1f, float specOverride = 0.04f, string texName = null, float texDesat = 0f)
        {
            var mrs = blockGo.GetComponentsInChildren<MeshRenderer>(true);
            bool useWorldUv = !string.IsNullOrEmpty(texName);
            for (int i = 0; i < mrs.Length; i++)
            {
                var r = mrs[i];
                if (r == null || r == mainMr || r.sharedMaterial == null) continue;
                Vector3 ls = r.transform.localScale;
                float ax = Mathf.Abs(ls.x), ay = Mathf.Abs(ls.y), az = Mathf.Abs(ls.z);
                float maxD = Mathf.Max(ax, Mathf.Max(ay, az));
                float minD = Mathf.Min(ax, Mathf.Min(ay, az));
                if (maxD < minSpan || minD > maxThick) continue;
                Color c = r.sharedMaterial.color;
                float diff = Mathf.Abs(c.r - fromCol.r) + Mathf.Abs(c.g - fromCol.g) + Mathf.Abs(c.b - fromCol.b);
                if (diff <= tol)
                    r.sharedMaterial = GetSkinMat(texName, toCol, texDesat, hemiOverride, specOverride, useWorldUv);
            }
        }

        // U-346: Generic kiln-brick & red-roof taming for L55/L61/L69 and every future level loaded after L51 (leaves L01-L49 & custom-skinned slots untouched)
        static bool IsPlasticRedHue(Color c)
        {
            float mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
            float mn = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
            float d = mx - mn;
            if (mx < 0.48f || d < 0.14f) return false;
            float s = d / mx;
            if (s < 0.34f) return false;
            if (c.r <= c.g + 0.13f) return false;
            float rb = Mathf.Max(0.001f, c.r - c.b);
            float gb = (c.g - c.b) / rb;
            // True brick / terracotta / red roof (excludes rose-pink gb < -0.04 and warm wood/amber/gold gb > 0.35)
            return gb >= -0.04f && gb <= 0.35f;
        }

        static Color TameKilnRedColor(Color c, bool isRoof)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            float sNew = Mathf.Min(s, 0.56f + Mathf.Max(0f, s - 0.56f) * 0.25f);
            float vCap = isRoof ? 0.58f : 0.67f;
            float vNew = Mathf.Min(v, vCap + Mathf.Max(0f, v - vCap) * 0.20f);
            if (isRoof) vNew *= 0.90f;
            Color outCol = Color.HSVToRGB(h, sNew, vNew);
            outCol.a = c.a;
            return outCol;
        }

        void SkinGenericNewLevelBlock(Member m, string k)
        {
            if (m == null || m.mr == null) return;
            bool isRoofKind = k == "g7uRoof" || k == "g7uRoofH" || k == "g7uShin" || k == "g7uShinH";
            bool isBrickKind = k == "bk" || k == "bkw" || k == "mdB" || k == "a1mdB";
            Color baseCol = m.mr.sharedMaterial != null ? m.mr.sharedMaterial.color : (m.d != null ? m.d.color : Color.white);

            if (!m.def.hide)
            {
                if (k == "base")
                {
                    m.mr.sharedMaterial = GetSkinMat("tx-stone", baseCol, 0.92f, 0.82f, 0.04f);
                }
                else if (isBrickKind || IsPlasticRedHue(baseCol))
                {
                    Color kiln = IsPlasticRedHue(baseCol) ? TameKilnRedColor(baseCol, isRoofKind) : baseCol;
                    float desat = isRoofKind ? 0.85f : 0.82f;
                    m.mr.sharedMaterial = GetSkinMat("tx-brick", kiln, desat, -1f, isRoofKind ? 0.05f : 0.04f);
                }
                else if (k == "concrete" || k == "a1mdC" || k == "mdC" || k == "cpan")
                {
                    m.mr.sharedMaterial = GetSkinMat("tx-concrete", baseCol, 0.90f, 0.82f, 0.04f);
                }
                else if (k == "steel" || k == "mdS")
                {
                    m.mr.sharedMaterial = GetSkinMat("tx-steel", baseCol, 0.88f, 0.76f, 0.14f);
                }
            }
            else if (IsPlasticRedHue(baseCol))
            {
                // Hidden core in future levels: keep kiln terracotta core color so fracture debris matches exterior shell
                Color kiln = TameKilnRedColor(baseCol, false);
                m.mr.sharedMaterial = GetSkinMat("tx-brick", kiln, 0.82f, -1f, 0.04f);
            }

            if (m.go != null)
            {
                var mrs = m.go.GetComponentsInChildren<MeshRenderer>(true);
                for (int i = 0; i < mrs.Length; i++)
                {
                    var r = mrs[i];
                    if (r == null || r == m.mr || r.sharedMaterial == null) continue;
                    if (r.sharedMaterial.renderQueue >= 2800) continue;
                    Color c = r.sharedMaterial.color;
                    if (c.a < 0.95f) continue;
                    if (!IsPlasticRedHue(c)) continue;

                    Color.RGBToHSV(c, out _, out float s, out float v);
                    Color kiln = TameKilnRedColor(c, isRoofKind);
                    bool useBrickTex = isRoofKind || (s >= 0.42f && v <= 0.88f);
                    r.sharedMaterial = useBrickTex
                        ? GetSkinMat("tx-brick", kiln, isRoofKind ? 0.85f : 0.82f, -1f, 0.04f, true)
                        : GetSkinMat("tx-stone", kiln, 0.92f, -1f, 0.04f, true);
                }
            }
        }

        Material GetSkinMat(string texName, Color col, float texDesat, float hemiOverride = -1f, float specOverride = -1f, bool useWorldUv = false)
        {
            string key = (texName ?? "plain") + "_" + ColorUtility.ToHtmlStringRGBA(col) + "_" + Mathf.RoundToInt(texDesat * 100f)
                + "_" + Mathf.RoundToInt(hemiOverride * 100f) + "_" + Mathf.RoundToInt(specOverride * 100f) + (useWorldUv ? "_wuv" : "");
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
            if (m.HasProperty(PropUseWorldUV)) m.SetFloat(PropUseWorldUV, (useWorldUv && !string.IsNullOrEmpty(texName)) ? 1f : 0f);
            if (hemiOverride >= 0f && m.HasProperty("_HemiStrength")) m.SetFloat("_HemiStrength", hemiOverride);
            if (specOverride >= 0f && m.HasProperty("_SpecStrength")) m.SetFloat("_SpecStrength", specOverride);
            skinMatCache[key] = m;
            return m;
        }

        static Color Hex32(byte r, byte g, byte b) { return new Color32(r, g, b, 255); }

        Mesh GrabMesh(PrimitiveType t)
        {
            return PrimMesh.Get(t);   // U-300(5): the built-in mesh, no CreatePrimitive (its collider class is stripped on phones)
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

        Mesh BuildRoadNetworkMesh(Vector3 right, Vector3 fwd, float vRoad, float vRoadSide, float roadW, float roadLen, float tileLen)
        {
            var verts = new List<Vector3>(32);
            var norms = new List<Vector3>(32);
            var uvs = new List<Vector2>(32);
            var tris = new List<int>(48);
            float halfLen = roadLen * 0.5f;
            float halfW = roadW * 0.5f;
            float invTile = 1f / Mathf.Max(1f, tileLen);

            void AddStrip(Vector3 dirLong, Vector3 dirAcross, float a0, float a1, float crossCenter)
            {
                float len = a1 - a0;
                if (len < 0.25f) return;
                float repV = len * invTile;
                Vector3 c0 = dirLong * a0 + dirAcross * (crossCenter - halfW);
                Vector3 c1 = dirLong * a1 + dirAcross * (crossCenter - halfW);
                Vector3 c2 = dirLong * a0 + dirAcross * (crossCenter + halfW);
                Vector3 c3 = dirLong * a1 + dirAcross * (crossCenter + halfW);
                int b = verts.Count;
                verts.Add(c0); verts.Add(c1); verts.Add(c2); verts.Add(c3);
                norms.Add(Vector3.up); norms.Add(Vector3.up); norms.Add(Vector3.up); norms.Add(Vector3.up);
                // tx-road.png has yellow lines along U=0/1 and white dashes along V
                uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(0f, repV));
                uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(1f, repV));
                // Ensure upward-facing winding regardless of axis handedness
                if (Vector3.Dot(Vector3.Cross(c2 - c0, c1 - c0), Vector3.up) >= 0f)
                {
                    tris.Add(b); tris.Add(b + 2); tris.Add(b + 1);
                    tris.Add(b + 1); tris.Add(b + 2); tris.Add(b + 3);
                }
                else
                {
                    tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
                    tris.Add(b + 1); tris.Add(b + 3); tris.Add(b + 2);
                }
            }

            // 1) Original back avenue (+fwd) and rear avenue (-fwd), unbroken across the full span
            AddStrip(right, fwd, -halfLen, halfLen,  vRoad);
            AddStrip(right, fwd, -halfLen, halfLen, -vRoadSide);

            // 2) Left & right cross-avenues (+/-right), neatly segmented around the 2 horizontal roads (zero z-fighting)
            float[] segA = { -halfLen, -vRoadSide + halfW, vRoad + halfW };
            float[] segB = { -vRoadSide - halfW, vRoad - halfW, halfLen };
            for (int i = 0; i < 3; i++)
            {
                AddStrip(fwd, -right, segA[i], segB[i],  vRoadSide);
                AddStrip(fwd, -right, segA[i], segB[i], -vRoadSide);
            }

            var m = new Mesh { name = "AsphaltRoadNetwork360" };
            m.SetVertices(verts);
            m.SetNormals(norms);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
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
            // U-117e: Keep backdrop materials on exact pre-U-117a shading (exclude hero-only rim/chroma boost, zero depth haze/desat)
            if (m.HasProperty("_BackdropMode")) m.SetFloat("_BackdropMode", 1f);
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

        // ------------------------------------------------------------------ U-192: L33 Shell Hall roof detail (visual-only, 0 colliders)
        void ClearLevelRoofVisuals()
        {
            syncedDecorVis.Clear();
            watchedSharedDecors.Clear();
            sharedDecorFallsSpawned = 0;
            sharedDecorMatCache.Clear();
            for (int i = 0; i < ownedLevelMeshes.Count; i++)
                if (ownedLevelMeshes[i] != null) Destroy(ownedLevelMeshes[i]);
            ownedLevelMeshes.Clear();
            for (int i = 0; i < ownedLevelMats.Count; i++)
                if (ownedLevelMats[i] != null) Destroy(ownedLevelMats[i]);
            ownedLevelMats.Clear();
        }

        // U-356: Register every large kd roof/sail/dome/cone/ring decor that Sim.FindSharedDecor can hide on movement
        void RegisterSharedDecorWatchers(Sim sim)
        {
            watchedSharedDecors.Clear();
            sharedDecorFallsSpawned = 0;
            if (sim == null || sim.blocks == null) return;

            var bidSum = new Dictionary<string, Vector3>();
            var bidCnt = new Dictionary<string, int>();
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.anchor || m.prop || m.d == null || string.IsNullOrEmpty(m.d.bid)) continue;
                bidSum[m.d.bid] = (bidSum.TryGetValue(m.d.bid, out var s) ? s : Vector3.zero) + m.spawn;
                bidCnt[m.d.bid] = (bidCnt.TryGetValue(m.d.bid, out var c) ? c : 0) + 1;
            }

            var mrs = new List<MeshRenderer>(16);
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.anchor || m.prop || m.keep || m.d == null || m.def == null || m.def.isVolatile || m.go == null) continue;
                float hostArea = 4f * m.half.x * m.half.z;
                Vector3 bldCenter = (!string.IsNullOrEmpty(m.d.bid) && bidCnt.TryGetValue(m.d.bid, out var cnt) && cnt > 0)
                    ? (bidSum[m.d.bid] / cnt) : m.spawn;

                mrs.Clear();
                m.go.GetComponentsInChildren(false, mrs);
                for (int r = 0; r < mrs.Count; r++)
                {
                    var kr = mrs[r];
                    if (kr == null || kr == m.mr || !kr.enabled || kr.sharedMaterial == null) continue;
                    string kn = kr.gameObject.name;
                    if (!kn.StartsWith("kd ")) continue;
                    var b = kr.bounds;
                    float area = b.size.x * b.size.z;
                    if (area < 16f || area < 1.5f * hostArea) continue;
                    // Skip flat thin deck-seam covers (e.g. L33 tdeck podium/slab seam boxes) directly atop physical slab/podium blocks
                    if (kn == "kd box" && b.size.y <= 0.65f && area >= 120f) continue;

                    var mf = kr.GetComponent<MeshFilter>();
                    if (mf == null || mf.sharedMesh == null) continue;
                    var tf = kr.transform;
                    watchedSharedDecors.Add(new WatchedSharedDecor
                    {
                        host = m,
                        r = kr,
                        mf = mf,
                        lastPos = tf.position,
                        lastRot = tf.rotation,
                        lastScale = tf.lossyScale,
                        lastVel = Vector3.zero,
                        bldCenter = bldCenter,
                        detached = false
                    });
                }
            }
        }

        Material ResolveSharedDecorDropMat(MeshRenderer srcMr)
        {
            if (srcMr == null || srcMr.sharedMaterial == null) return null;
            var baseMat = srcMr.sharedMaterial;
            Color col = RendererBaseColor(srcMr);
            Color32 c32 = col;
            long key = ((long)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(baseMat) << 32) ^ ((uint)c32.r << 24) ^ ((uint)c32.g << 16) ^ ((uint)c32.b << 8) ^ c32.a;
            if (sharedDecorMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var mat = new Material(baseMat);
            mat.name = baseMat.name + "_u356drop";
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", col);
            else mat.color = col;
            ownedLevelMats.Add(mat);
            sharedDecorMatCache[key] = mat;
            return mat;
        }

        struct ClipVert { public Vector3 p, n; public Vector2 uv; public Color32 c; }

        static ClipVert LerpClipVert(ClipVert a, ClipVert b, float t)
        {
            Vector3 n = Vector3.Lerp(a.n, b.n, t);
            return new ClipVert
            {
                p = Vector3.Lerp(a.p, b.p, t),
                n = n.sqrMagnitude > 1e-6f ? n.normalized : a.n,
                uv = Vector2.Lerp(a.uv, b.uv, t),
                c = Color32.Lerp(a.c, b.c, t)
            };
        }

        static void ClipPolyHalfSpace(List<ClipVert> inp, List<ClipVert> outp, int axis, float planeVal, bool keepGreater)
        {
            outp.Clear();
            int n = inp.Count;
            if (n < 3) return;
            for (int i = 0; i < n; i++)
            {
                var a = inp[i];
                var b = inp[(i + 1) % n];
                float va = axis == 0 ? a.p.x : (axis == 1 ? a.p.y : a.p.z);
                float vb = axis == 0 ? b.p.x : (axis == 1 ? b.p.y : b.p.z);
                float da = keepGreater ? (va - planeVal) : (planeVal - va);
                float db = keepGreater ? (vb - planeVal) : (planeVal - vb);
                bool ia = da >= -1e-5f, ib = db >= -1e-5f;
                if (ia)
                {
                    outp.Add(a);
                    if (!ib)
                    {
                        float t = da / Mathf.Max(1e-6f, da - db);
                        outp.Add(LerpClipVert(a, b, Mathf.Clamp01(t)));
                    }
                }
                else if (ib)
                {
                    float t = da / Mathf.Max(1e-6f, da - db);
                    outp.Add(LerpClipVert(a, b, Mathf.Clamp01(t)));
                }
            }
        }

        Mesh BuildSlicedSharedDecorPiece(Mesh src, Vector3 worldPos, Quaternion worldRot, Vector3 lossyScale,
            int axisA, float minA, float maxA, bool sliceA,
            int axisB, float minB, float maxB, bool sliceB,
            out Vector3 worldCenter, out Vector3 halfExt)
        {
            worldCenter = worldPos;
            halfExt = new Vector3(0.5f, 0.5f, 0.5f);
            var srcV = src.vertices;
            int vc = srcV.Length;
            if (vc == 0) return null;
            var srcN = src.normals;
            var srcUv = src.uv;
            var srcC = src.colors32;
            bool hasN = srcN != null && srcN.Length == vc;
            bool hasUv = srcUv != null && srcUv.Length == vc;
            bool hasC = srcC != null && srcC.Length == vc;

            Vector3 invS = new Vector3(
                Mathf.Abs(lossyScale.x) > 1e-4f ? 1f / lossyScale.x : 1f,
                Mathf.Abs(lossyScale.y) > 1e-4f ? 1f / lossyScale.y : 1f,
                Mathf.Abs(lossyScale.z) > 1e-4f ? 1f / lossyScale.z : 1f);
            bool flipWinding = (lossyScale.x * lossyScale.y * lossyScale.z) < 0f;

            var scaled = new Vector3[vc];
            var norms = new Vector3[vc];
            for (int i = 0; i < vc; i++)
            {
                scaled[i] = Vector3.Scale(srcV[i], lossyScale);
                if (hasN)
                {
                    Vector3 nn = Vector3.Scale(srcN[i], invS);
                    norms[i] = nn.sqrMagnitude > 1e-6f ? nn.normalized : Vector3.up;
                }
                else norms[i] = Vector3.up;
            }

            if (!sliceA && !sliceB)
            {
                Vector3 mn = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                Vector3 mx = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                for (int i = 0; i < vc; i++)
                {
                    var v = scaled[i];
                    if (v.x < mn.x) mn.x = v.x; if (v.y < mn.y) mn.y = v.y; if (v.z < mn.z) mn.z = v.z;
                    if (v.x > mx.x) mx.x = v.x; if (v.y > mx.y) mx.y = v.y; if (v.z > mx.z) mx.z = v.z;
                }
                Vector3 mid = (mn + mx) * 0.5f;
                halfExt = Vector3.Max((mx - mn) * 0.5f, new Vector3(0.12f, 0.12f, 0.12f));
                for (int i = 0; i < vc; i++) scaled[i] -= mid;
                worldCenter = worldPos + worldRot * mid;

                var mesh = new Mesh { name = "u356_shared_decor" };
                if (vc > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.vertices = scaled;
                if (hasN) mesh.normals = norms;
                if (hasUv) mesh.uv = srcUv;
                if (hasC) mesh.colors32 = srcC;
                mesh.subMeshCount = src.subMeshCount;
                for (int s = 0; s < src.subMeshCount; s++)
                {
                    var tris = src.GetTriangles(s);
                    if (flipWinding)
                    {
                        for (int t = 0; t + 2 < tris.Length; t += 3) { int tmp = tris[t + 1]; tris[t + 1] = tris[t + 2]; tris[t + 2] = tmp; }
                    }
                    mesh.SetTriangles(tris, s);
                }
                if (!hasN) mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                ownedLevelMeshes.Add(mesh);
                return mesh;
            }

            // 2D clip triangles to [minA, maxA] x [minB, maxB] so large roofs/sails shatter into compact ~3m tumbling chunks
            var outP = new List<Vector3>(vc);
            var outN = new List<Vector3>(vc);
            var outUv = hasUv ? new List<Vector2>(vc) : null;
            var outC = hasC ? new List<Color32>(vc) : null;
            var subTriLists = new List<int>[src.subMeshCount];
            var polyA = new List<ClipVert>(10);
            var polyB = new List<ClipVert>(10);

            for (int s = 0; s < src.subMeshCount; s++)
            {
                var tris = src.GetTriangles(s);
                var st = new List<int>(tris.Length / 2);
                subTriLists[s] = st;
                for (int t = 0; t + 2 < tris.Length; t += 3)
                {
                    int i0 = tris[t], i1 = flipWinding ? tris[t + 2] : tris[t + 1], i2 = flipWinding ? tris[t + 1] : tris[t + 2];
                    polyA.Clear();
                    polyA.Add(new ClipVert { p = scaled[i0], n = norms[i0], uv = hasUv ? srcUv[i0] : Vector2.zero, c = hasC ? srcC[i0] : new Color32(255, 255, 255, 255) });
                    polyA.Add(new ClipVert { p = scaled[i1], n = norms[i1], uv = hasUv ? srcUv[i1] : Vector2.zero, c = hasC ? srcC[i1] : new Color32(255, 255, 255, 255) });
                    polyA.Add(new ClipVert { p = scaled[i2], n = norms[i2], uv = hasUv ? srcUv[i2] : Vector2.zero, c = hasC ? srcC[i2] : new Color32(255, 255, 255, 255) });
                    if (sliceA)
                    {
                        ClipPolyHalfSpace(polyA, polyB, axisA, minA, true);
                        if (polyB.Count < 3) continue;
                        ClipPolyHalfSpace(polyB, polyA, axisA, maxA, false);
                        if (polyA.Count < 3) continue;
                    }
                    if (sliceB)
                    {
                        ClipPolyHalfSpace(polyA, polyB, axisB, minB, true);
                        if (polyB.Count < 3) continue;
                        ClipPolyHalfSpace(polyB, polyA, axisB, maxB, false);
                        if (polyA.Count < 3) continue;
                    }
                    int baseIdx = outP.Count;
                    for (int k = 0; k < polyA.Count; k++)
                    {
                        outP.Add(polyA[k].p);
                        outN.Add(polyA[k].n);
                        if (hasUv) outUv.Add(polyA[k].uv);
                        if (hasC) outC.Add(polyA[k].c);
                    }
                    for (int k = 1; k + 1 < polyA.Count; k++)
                    {
                        st.Add(baseIdx); st.Add(baseIdx + k); st.Add(baseIdx + k + 1);
                    }
                }
            }
            if (outP.Count < 3) return null;

            Vector3 mn2 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 mx2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
            for (int i = 0; i < outP.Count; i++)
            {
                var v = outP[i];
                if (v.x < mn2.x) mn2.x = v.x; if (v.y < mn2.y) mn2.y = v.y; if (v.z < mn2.z) mn2.z = v.z;
                if (v.x > mx2.x) mx2.x = v.x; if (v.y > mx2.y) mx2.y = v.y; if (v.z > mx2.z) mx2.z = v.z;
            }
            Vector3 mid2 = (mn2 + mx2) * 0.5f;
            // Subtle 0.90x in-plane fracture inset opens crisp break lines between adjacent roof panels immediately on detachment
            const float fractureShrink = 0.90f;
            for (int i = 0; i < outP.Count; i++) outP[i] = (outP[i] - mid2) * fractureShrink;
            halfExt = Vector3.Max((mx2 - mn2) * (0.5f * fractureShrink), new Vector3(0.12f, 0.12f, 0.12f));
            worldCenter = worldPos + worldRot * mid2;

            var smesh = new Mesh { name = "u356_shared_decor_chunk" };
            if (outP.Count > 65535) smesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            smesh.SetVertices(outP);
            if (hasN) smesh.SetNormals(outN);
            if (hasUv) smesh.SetUVs(0, outUv);
            if (hasC) smesh.SetColors(outC);
            smesh.subMeshCount = subTriLists.Length;
            for (int s = 0; s < subTriLists.Length; s++) smesh.SetTriangles(subTriLists[s], s);
            if (!hasN) smesh.RecalculateNormals();
            smesh.RecalculateBounds();
            ownedLevelMeshes.Add(smesh);
            return smesh;
        }

        // U-356: Build a clean solid beveled roof plank mesh of exact meter dimensions (0 colliders, world-UV compatible)
        // for inside-out hollow roof prisms (L33 sails) so shattered roof debris looks like crisp wooden roof panels instead of jagged open triangles.
        Mesh BuildSolidRoofPlankMesh(Vector3 size)
        {
            var src = cubeMesh != null ? cubeMesh : GrabMesh(PrimitiveType.Cube);
            var srcV = src.vertices;
            var srcN = src.normals;
            var srcT = src.triangles;
            int vc = srcV.Length;
            var v = new Vector3[vc];
            var uv = new Vector2[vc];
            Vector3 h = size * 0.5f;
            for (int i = 0; i < vc; i++)
            {
                Vector3 p = Vector3.Scale(srcV[i], size);
                v[i] = p;
                Vector3 n = srcN[i];
                Vector3 an = new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z));
                uv[i] = (an.y >= an.x && an.y >= an.z) ? new Vector2((p.x + h.x) / 3.2f, (p.z + h.z) / 3.2f)
                      : (an.x >= an.z) ? new Vector2((p.z + h.z) / 3.2f, (p.y + h.y) / 3.2f)
                      : new Vector2((p.x + h.x) / 3.2f, (p.y + h.y) / 3.2f);
            }
            var mesh = new Mesh { name = "u356_roof_plank" };
            mesh.vertices = v;
            mesh.normals = srcN;
            mesh.uv = uv;
            mesh.triangles = srcT;
            mesh.RecalculateBounds();
            ownedLevelMeshes.Add(mesh);
            return mesh;
        }

        void SyncWatchedSharedDecors(Sim sim)
        {
            if (watchedSharedDecors.Count == 0) return;
            float dt = Mathf.Max(0.005f, Mathf.Min(Time.deltaTime, 0.05f));
            float groundY = sim != null && sim.L != null ? sim.L.groundY : 0f;

            for (int i = 0; i < watchedSharedDecors.Count; i++)
            {
                var w = watchedSharedDecors[i];
                if (w.detached) continue;

                bool stillVisible = w.r != null && w.r.enabled && w.r.gameObject.activeInHierarchy;
                if (stillVisible)
                {
                    var tf = w.r.transform;
                    Vector3 curPos = tf.position;
                    w.lastVel = (w.host != null && w.host.rb != null && !w.host.rb.isKinematic)
                        ? w.host.rb.linearVelocity
                        : (curPos - w.lastPos) / dt;
                    w.lastPos = curPos;
                    w.lastRot = tf.rotation;
                    w.lastScale = tf.lossyScale;
                    continue;
                }

                // Renderer just got disabled (Sim.CheckSharedDecor) or destroyed!
                w.detached = true;

                // Remove this renderer from U-317 BlockShellSnap so if host dies later we never spawn a duplicate copy
                if (w.host != null && w.host.d != null && blockShellSnaps.TryGetValue(w.host.d, out var snap) && snap != null)
                {
                    for (int pi = snap.pieces.Count - 1; pi >= 0; pi--)
                        if (snap.pieces[pi].sourceMr == w.r) snap.pieces.RemoveAt(pi);
                }

                if (w.mf == null || w.mf.sharedMesh == null || w.r == null) continue;
                var dropMat = ResolveSharedDecorDropMat(w.r);
                if (dropMat == null) continue;

                bool hostStillUp = w.host != null && !w.host.dead;
                string kn = w.r.gameObject.name;

                // Skip spawning a detached copy if an intact sibling of the exact same shape (e.g. L32 inner concentric dome) is still visible at the same spot on the live host
                if (hostStillUp && w.host.go != null)
                {
                    bool hasLiveTwin = false;
                    tmpSkinRends.Clear();
                    w.host.go.GetComponentsInChildren(false, tmpSkinRends);
                    for (int ti = 0; ti < tmpSkinRends.Count; ti++)
                    {
                        var sr = tmpSkinRends[ti];
                        if (sr == null || sr == w.r || sr == w.host.mr || !sr.enabled || sr.gameObject.name != kn) continue;
                        if ((sr.transform.position - w.lastPos).sqrMagnitude < 0.8f)
                        {
                            Vector3 ss = sr.transform.lossyScale;
                            float ratio = (Mathf.Abs(ss.x) * Mathf.Abs(ss.z)) / Mathf.Max(0.1f, Mathf.Abs(w.lastScale.x) * Mathf.Abs(w.lastScale.z));
                            if (ratio >= 0.75f) { hasLiveTwin = true; break; }
                        }
                    }
                    if (hasLiveTwin) continue;
                }

                // Special crisp solid-plank fracture for hollow roof sail prisms (L33 Shell Pier):
                // shatter the visible sloped deck surface (local y = -0.5) into compact solid ~2.4m wooden roof panels (zero hollow spiky shells).
                if (kn == "kd prism")
                {
                    float sx = Mathf.Abs(w.lastScale.x);
                    float sy = Mathf.Abs(w.lastScale.y);
                    float sz = Mathf.Abs(w.lastScale.z);
                    int nx = Mathf.Clamp(Mathf.RoundToInt(sx / 3.4f), 2, 5);
                    int nz = Mathf.Clamp(Mathf.RoundToInt(sz / 3.4f), 2, 4);
                    float cellX = sx / nx;
                    float cellZ = sz / nz;
                    float thick = Mathf.Clamp(sy * 0.08f, 0.22f, 0.34f);
                    float deckY = -0.5f * sy + thick * 0.5f;
                    int chunkIdx = 0;

                    for (int ix = 0; ix < nx; ix++)
                    {
                        for (int iz = 0; iz < nz; iz++)
                        {
                            chunkIdx++;
                            int hSeed = (i * 31 + ix * 13 + iz * 7) & 7;
                            float varX = 0.72f + (hSeed % 3) * 0.05f;
                            float varZ = 0.72f + ((hSeed + 1) % 3) * 0.05f;
                            float pw = Mathf.Min(2.10f, cellX * varX);
                            float pd = Mathf.Min(2.10f, cellZ * varZ);
                            Vector3 plankSize = new Vector3(pw, thick, pd);
                            Vector3 halfExt = plankSize * 0.5f;
                            var dropMesh = BuildSolidRoofPlankMesh(plankSize);

                            float lx = -0.5f * sx + (ix + 0.5f) * cellX;
                            float lz = -0.5f * sz + (iz + 0.5f) * cellZ;
                            Vector3 worldCenter = w.lastPos + w.lastRot * new Vector3(lx, deckY, lz);

                            Vector3 outDir = worldCenter - w.bldCenter;
                            outDir.y = 0f;
                            if (outDir.sqrMagnitude < 0.04f)
                                outDir = new Vector3(((i + chunkIdx) & 1) == 0 ? 1f : -1f, 0f, (((i + chunkIdx) & 2) == 0 ? 0.6f : -0.6f));
                            outDir.Normalize();

                            Vector3 vel = w.lastVel;
                            if (vel.sqrMagnitude > 100f) vel = vel.normalized * 10f;
                            float slidePush = (hostStillUp ? 3.2f : 1.8f) + (i % 4) * 0.55f + (hSeed % 4) * 0.42f;
                            vel += outDir * slidePush;
                            vel.y = Mathf.Min(vel.y, (hostStillUp ? -1.8f : -1.1f) - (i % 3) * 0.45f - (hSeed % 3) * 0.35f);

                            Vector3 tipAxis = Vector3.Cross(Vector3.up, outDir);
                            if (tipAxis.sqrMagnitude < 1e-4f) tipAxis = Vector3.right;
                            Vector3 angVel = tipAxis.normalized * (1.05f + (hSeed % 5) * 0.28f);

                            var mats = new Material[] { dropMat };
                            if (sharedDecorFallsSpawned < 84 && fallingRubblePieces.Count < MaxFallingRubblePieces)
                            {
                                sharedDecorFallsSpawned++;
                                var go = new GameObject("rubble_shared_decor");
                                go.transform.SetPositionAndRotation(worldCenter, w.lastRot);
                                go.AddComponent<MeshFilter>().sharedMesh = dropMesh;
                                var mr = go.AddComponent<MeshRenderer>();
                                mr.sharedMaterials = mats;
                                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                                if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                                crackMpb.Clear();
                                crackMpb.SetVector(PropFragHalf, new Vector4(halfExt.x, halfExt.y, halfExt.z, 1f));
                                crackMpb.SetFloat(PropDissolve, 0f);
                                mr.SetPropertyBlock(crackMpb);

                                fallingRubblePieces.Add(new FallingRubblePiece
                                {
                                    go = go, mr = mr, mesh = dropMesh, mats = mats,
                                    pos = worldCenter, rot = w.lastRot, vel = vel, angVel = angVel,
                                    halfExt = halfExt, groundY = groundY, gravScale = 2.6f,
                                    settleFlatThinAxis = true, fromSharedDecor = true,
                                    age = 0f, settleTimer = 0f, touchedGround = false
                                });
                            }
                            else
                            {
                                SpawnDissolveGhost(dropMesh, mats, worldCenter, w.lastRot, vel, angVel, true, 0.72f, halfExt, groundY);
                            }
                        }
                    }
                    continue;
                }

                // Fracture other large roofs/domes/cones/rings (L32, L78, L31, L14, etc.) into compact ~2.8 m chunks
                var srcMesh = w.mf.sharedMesh;
                var sb = srcMesh.bounds;
                Vector3 sMin = Vector3.Scale(sb.min, w.lastScale);
                Vector3 sMax = Vector3.Scale(sb.max, w.lastScale);
                Vector3 lo = Vector3.Min(sMin, sMax), hi = Vector3.Max(sMin, sMax);
                Vector3 span = hi - lo;
                float[] spArr = { span.x, span.y, span.z };
                float[] loArr = { lo.x, lo.y, lo.z };
                float[] hiArr = { hi.x, hi.y, hi.z };
                int[] ord = { 0, 1, 2 };
                if (spArr[ord[1]] > spArr[ord[0]]) { int t = ord[0]; ord[0] = ord[1]; ord[1] = t; }
                if (spArr[ord[2]] > spArr[ord[1]]) { int t = ord[1]; ord[1] = ord[2]; ord[2] = t; }
                if (spArr[ord[1]] > spArr[ord[0]]) { int t = ord[0]; ord[0] = ord[1]; ord[1] = t; }
                int axisA = ord[0], axisB = ord[1];
                int cntA = Mathf.Clamp(Mathf.RoundToInt(spArr[axisA] / 3.0f), 1, 4);
                int cntB = Mathf.Clamp(Mathf.RoundToInt(spArr[axisB] / 3.0f), 1, 4);
                bool isFlatSheet = spArr[ord[2]] < spArr[ord[0]] * 0.35f;

                int chunkIdx2 = 0;
                for (int ia = 0; ia < cntA; ia++)
                {
                    float a0 = Mathf.Lerp(loArr[axisA], hiArr[axisA], ia / (float)cntA);
                    float a1 = Mathf.Lerp(loArr[axisA], hiArr[axisA], (ia + 1) / (float)cntA);
                    for (int ib = 0; ib < cntB; ib++)
                    {
                        float b0 = Mathf.Lerp(loArr[axisB], hiArr[axisB], ib / (float)cntB);
                        float b1 = Mathf.Lerp(loArr[axisB], hiArr[axisB], (ib + 1) / (float)cntB);
                        var dropMesh = BuildSlicedSharedDecorPiece(srcMesh, w.lastPos, w.lastRot, w.lastScale,
                            axisA, a0, a1, cntA > 1, axisB, b0, b1, cntB > 1,
                            out Vector3 worldCenter, out Vector3 halfExt);
                        if (dropMesh == null) continue;
                        chunkIdx2++;

                        Vector3 outDir = worldCenter - w.bldCenter;
                        outDir.y = 0f;
                        if (outDir.sqrMagnitude < 0.04f)
                            outDir = new Vector3(((i + chunkIdx2) & 1) == 0 ? 1f : -1f, 0f, (((i + chunkIdx2) & 2) == 0 ? 0.6f : -0.6f));
                        outDir.Normalize();

                        Vector3 vel = w.lastVel;
                        if (vel.sqrMagnitude > 100f) vel = vel.normalized * 10f;
                        float slidePush = (hostStillUp ? 2.8f : 1.5f) + (i % 4) * 0.55f + ((ia * 3 + ib * 5) % 4) * 0.45f;
                        vel += outDir * slidePush;
                        vel.y = Mathf.Min(vel.y, (hostStillUp ? -1.8f : -1.0f) - (i % 3) * 0.45f - ((ia + ib) % 3) * 0.35f);

                        Vector3 tipAxis = Vector3.Cross(Vector3.up, outDir);
                        if (tipAxis.sqrMagnitude < 1e-4f) tipAxis = Vector3.right;
                        Vector3 angVel = tipAxis.normalized * (0.95f + ((i * 7 + chunkIdx2 * 3) % 5) * 0.28f);

                        var mats = new Material[Mathf.Max(1, dropMesh.subMeshCount)];
                        for (int s = 0; s < mats.Length; s++) mats[s] = dropMat;

                        if (sharedDecorFallsSpawned < 84 && fallingRubblePieces.Count < MaxFallingRubblePieces)
                        {
                            sharedDecorFallsSpawned++;
                            var go = new GameObject("rubble_shared_decor");
                            go.transform.SetPositionAndRotation(worldCenter, w.lastRot);
                            go.AddComponent<MeshFilter>().sharedMesh = dropMesh;
                            var mr = go.AddComponent<MeshRenderer>();
                            mr.sharedMaterials = mats;
                            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                            if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                            crackMpb.Clear();
                            crackMpb.SetVector(PropFragHalf, new Vector4(halfExt.x, halfExt.y, halfExt.z, 1f));
                            crackMpb.SetFloat(PropDissolve, 0f);
                            mr.SetPropertyBlock(crackMpb);

                            fallingRubblePieces.Add(new FallingRubblePiece
                            {
                                go = go, mr = mr, mesh = dropMesh, mats = mats,
                                pos = worldCenter, rot = w.lastRot, vel = vel, angVel = angVel,
                                halfExt = halfExt, groundY = groundY, gravScale = 2.4f,
                                settleFlatThinAxis = isFlatSheet, fromSharedDecor = true,
                                age = 0f, settleTimer = 0f, touchedGround = false
                            });
                        }
                        else
                        {
                            SpawnDissolveGhost(dropMesh, mats, worldCenter, w.lastRot, vel, angVel, true, 0.72f, halfExt, groundY);
                        }
                    }
                }
            }
        }

        void SyncLevelDecorVisibility()
        {
            for (int i = 0; i < syncedDecorVis.Count; i++)
            {
                var item = syncedDecorVis[i];
                if (item.detail == null) continue;
                bool on = item.host != null && item.host.enabled;
                if (item.detail.activeSelf != on) item.detail.SetActive(on);
            }
        }

        Texture2D GetRoofGravelTex()
        {
            if (roofGravelTex != null) return roofGravelTex;
            const int S = 256;
            var t = new Texture2D(S, S, TextureFormat.RGBA32, true)
            {
                name = "proc-roof-gravel",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var px = new Color[S * S];
            uint Hash(int x, int y, uint seed)
            {
                uint h = (uint)((x & 255) * 374761393 + (y & 255) * 668265263) ^ seed;
                h = (h ^ (h >> 13)) * 1274126177u;
                return h ^ (h >> 16);
            }
            float Noise(int x, int y, int step, uint seed)
            {
                int gx = (x / step) * step, gy = (y / step) * step;
                int nx = (gx + step) & 255, ny = (gy + step) & 255;
                float fx = (x - gx) / (float)step, fy = (y - gy) / (float)step;
                fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
                float a = (Hash(gx, gy, seed) & 1023) / 1023f;
                float b = (Hash(nx, gy, seed) & 1023) / 1023f;
                float c = (Hash(gx, ny, seed) & 1023) / 1023f;
                float d = (Hash(nx, ny, seed) & 1023) / 1023f;
                return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
            }
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    // Multi-scale concrete mottling + fine gravel aggregate + architectural expansion joints (2x2 tiles)
                    float macro = Noise(x, y, 32, 0x9E3779B9u);
                    float med   = Noise(x, y, 8,  0x85EBCA6Bu);
                    float fine  = (Hash(x, y, 0xC2B2AE35u) & 255) / 255f;
                    float speck = (Hash(x >> 1, y >> 1, 0x27D4EB2Fu) & 255) / 255f;
                    float v = 0.78f + (macro - 0.5f) * 0.16f + (med - 0.5f) * 0.14f + (fine - 0.5f) * 0.12f;
                    if (speck > 0.86f) v += 0.08f;
                    else if (speck < 0.13f) v -= 0.10f;

                    int mx = x & 127, my = y & 127;
                    if (mx <= 1 || my <= 1) v -= 0.22f;        // recessed expansion joint seam
                    else if (mx == 2 || my == 2) v += 0.07f;   // subtle bevel highlight

                    v = Mathf.Clamp(v, 0.38f, 0.98f);
                    // Tiny warm-cool mineral variation so the roof reads as real weathered concrete/gravel
                    px[y * S + x] = new Color(v * 0.99f, v * 0.985f, v * 0.97f, 1f);
                }
            }
            t.SetPixels(px);
            t.Apply(true, false);
            roofGravelTex = t;
            return roofGravelTex;
        }

        void PrepareL33RoofMaterials()
        {
            if (matBase == null) return;
            var rTex = GetRoofGravelTex();
            if (!skinTexCache.ContainsKey("proc-roof-gravel")) skinTexCache["proc-roof-gravel"] = rTex;
            matL33RoofDeck    = GetSkinMat("proc-roof-gravel", Hex32(0x7E, 0x87, 0x91), 0.00f, 0.48f, 0.03f);
            matL33RoofTrim    = GetSkinMat("tx-concrete",      Hex32(0x52, 0x5C, 0x68), 0.86f, 0.46f, 0.05f);
            matL33RoofCap     = GetSkinMat("tx-concrete",      Hex32(0x6B, 0x75, 0x82), 0.86f, 0.48f, 0.06f);
            matL33RoofDark    = GetSkinMat(null,               Hex32(0x2F, 0x38, 0x44), 0.00f, 0.40f, 0.08f);
            matL33RoofUnit    = GetSkinMat("tx-steel",         Hex32(0x8E, 0x9A, 0xA6), 0.85f, 0.50f, 0.16f);
            matL33RoofGlass   = GetSkinMat(null,               Hex32(0x3B, 0x62, 0x7D), 0.00f, 0.54f, 0.28f);
            matL33PodiumLight = GetSkinMat("tx-stone",         Hex32(0xDB, 0xCE, 0xAE), 0.78f, 0.50f, 0.04f);
            matL33PodiumDark  = GetSkinMat("tx-stone",         Hex32(0xC5, 0xB4, 0x90), 0.78f, 0.50f, 0.04f);
        }

        Mesh BuildWorldUVBoxMesh(Vector3 worldSize, float tile = 2.6f)
        {
            var src = cubeMesh != null ? cubeMesh : GrabMesh(PrimitiveType.Cube);
            var m = Instantiate(src);
            m.name = "U192_WorldUVBox";
            var verts = m.vertices;
            var norms = m.normals;
            var uvs = new Vector2[verts.Length];
            float sx = Mathf.Max(0.1f, worldSize.x), sy = Mathf.Max(0.1f, worldSize.y), sz = Mathf.Max(0.1f, worldSize.z);
            float invT = 1f / Mathf.Max(0.25f, tile);
            for (int i = 0; i < verts.Length; i++)
            {
                var v = verts[i];
                var n = norms[i];
                float vx = (v.x + 0.5f) * sx, vy = (v.y + 0.5f) * sy, vz = (v.z + 0.5f) * sz;
                if (Mathf.Abs(n.y) > 0.5f) uvs[i] = new Vector2(vx * invT, vz * invT);
                else if (Mathf.Abs(n.x) > 0.5f) uvs[i] = new Vector2(vz * invT, vy * invT);
                else uvs[i] = new Vector2(vx * invT, vy * invT);
            }
            m.uv = uvs;
            ownedLevelMeshes.Add(m);
            return m;
        }

        GameObject AddRoofBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool castShadow = true)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
            var mr = g.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            return g;
        }

        void SkinShellHall33Block(Member m, string k, ref Material skin)
        {
            if (m == null || m.go == null) return;
            if (k == "tdeck")
            {
                // Textured weathered concrete/gravel on every tdeck slab so broken floor/deck pieces never look flat white
                skin = matL33RoofDeck;
                tmpSkinRends.Clear();
                m.go.GetComponentsInChildren(true, tmpSkinRends);
                for (int r = 0; r < tmpSkinRends.Count; r++)
                {
                    var kr = tmpSkinRends[r];
                    if (kr == null || kr == m.mr || !kr.gameObject.name.StartsWith("kd box")) continue;
                    var lp = kr.transform.localPosition;
                    var ls = kr.transform.localScale;
                    var mf = kr.GetComponent<MeshFilter>();
                    if (lp.y > 4.0f && ls.x >= 10f && ls.z >= 8f)
                    {
                        // Huge L33 roof canopy (18.4 x 0.4 x 12.8 m): world-UV gravel concrete + parapet trim + rooftop HVAC/ducts
                        if (mf != null) mf.sharedMesh = BuildWorldUVBoxMesh(ls, 2.8f);
                        kr.sharedMaterial = matL33RoofDeck;
                        BuildL33RoofCanopyProps(m.go.transform, kr, lp, ls);
                    }
                    else if (ls.x >= 10f && ls.z >= 8f)
                    {
                        // Podium floor decks (22.6 x 16.6 & 21.6 x 15.6 m): warm architectural stone texture
                        if (mf != null) mf.sharedMesh = BuildWorldUVBoxMesh(ls, 3.2f);
                        kr.sharedMaterial = lp.y < 0.2f ? matL33PodiumDark : matL33PodiumLight;
                    }
                }
            }
            else if (k == "slab")
            {
                // Individual falling roof slab chunks (8 pieces, 4.6 x 0.36 x 6.07 m): same gravel concrete + edge coping + compact vents
                skin = matL33RoofDeck;
                tmpSkinRends.Clear();
                m.go.GetComponentsInChildren(true, tmpSkinRends);
                for (int r = 0; r < tmpSkinRends.Count; r++)
                {
                    var kr = tmpSkinRends[r];
                    if (kr == null || kr == m.mr) continue;
                    if (kr.gameObject.name.StartsWith("kd box"))
                    {
                        var lp = kr.transform.localPosition;
                        var ls = kr.transform.localScale;
                        var mf = kr.GetComponent<MeshFilter>();
                        if (mf != null) mf.sharedMesh = BuildWorldUVBoxMesh(ls, 2.5f);
                        kr.sharedMaterial = matL33RoofDeck;
                        BuildL33SlabProps(m, lp, ls);
                    }
                    else if (kr.gameObject.name.StartsWith("kd prism"))
                    {
                        // U-356: Warm architectural timber-grain panels calibrated to L33's warm tan-brown sails RGB(216,174,116)
                        // consistently whether intact, falling, or settled in world-space static rubble
                        kr.sharedMaterial = GetSkinMat("tx-wood", Hex32(0xAA, 0xA0, 0x94), 0.88f, 0.50f, 0.05f, true);
                    }
                }
            }
        }

        void BuildL33RoofCanopyProps(Transform host, MeshRenderer canopyMr, Vector3 localPos, Vector3 size)
        {
            if (host.Find("u192_roof_detail") != null) return;
            var rootGo = new GameObject("u192_roof_detail");
            var rt = rootGo.transform;
            rt.SetParent(host, false);
            rt.localPosition = localPos;

            float hx = size.x * 0.5f, hy = size.y * 0.5f, hz = size.z * 0.5f;
            float pW = 0.44f, pH = 0.22f;
            float topY = hy;

            // 1) Perimeter parapet coping walls + beveled stone top cap (N/S span x in [-9.2, +4.2] & E at x=+8.98 so 0 clipping with lowest tilted shell sail at x=+7.84, y=10.93)
            float nsLen = hx + 4.2f;
            float nsMidX = (-hx + 4.2f) * 0.5f;
            AddRoofBox(rt, "parapet_n", new Vector3(nsMidX, topY + pH * 0.5f,  hz - pW * 0.5f), new Vector3(nsLen, pH, pW), matL33RoofTrim);
            AddRoofBox(rt, "parapet_s", new Vector3(nsMidX, topY + pH * 0.5f, -hz + pW * 0.5f), new Vector3(nsLen, pH, pW), matL33RoofTrim);
            AddRoofBox(rt, "parapet_e", new Vector3( hx - pW * 0.5f, topY + pH * 0.5f, 0f), new Vector3(pW, pH, size.z), matL33RoofTrim);
            AddRoofBox(rt, "parapet_w", new Vector3(-hx + pW * 0.5f, topY + pH * 0.5f, 0f), new Vector3(pW, pH, size.z - pW * 2f), matL33RoofTrim);

            float capY = topY + pH + 0.035f, capW = pW + 0.08f;
            AddRoofBox(rt, "cap_n", new Vector3(nsMidX, capY,  hz - pW * 0.5f), new Vector3(nsLen + 0.08f, 0.07f, capW), matL33RoofCap, false);
            AddRoofBox(rt, "cap_s", new Vector3(nsMidX, capY, -hz + pW * 0.5f), new Vector3(nsLen + 0.08f, 0.07f, capW), matL33RoofCap, false);
            AddRoofBox(rt, "cap_e", new Vector3( hx - pW * 0.5f, capY, 0f), new Vector3(capW, 0.07f, size.z + 0.08f), matL33RoofCap, false);
            AddRoofBox(rt, "cap_w", new Vector3(-hx + pW * 0.5f, capY, 0f), new Vector3(capW, 0.07f, size.z - pW * 2f + 0.08f), matL33RoofCap, false);

            // Subtle side drip fascia band along the outer slab thickness so edge silhouette reads sharply
            AddRoofBox(rt, "fascia_n", new Vector3(0f, -hy + 0.06f,  hz + 0.03f), new Vector3(size.x + 0.08f, 0.12f, 0.06f), matL33RoofTrim, false);
            AddRoofBox(rt, "fascia_s", new Vector3(0f, -hy + 0.06f, -hz - 0.03f), new Vector3(size.x + 0.08f, 0.12f, 0.06f), matL33RoofTrim, false);
            AddRoofBox(rt, "fascia_e", new Vector3( hx + 0.03f, -hy + 0.06f, 0f), new Vector3(0.06f, 0.12f, size.z + 0.08f), matL33RoofTrim, false);
            AddRoofBox(rt, "fascia_w", new Vector3(-hx - 0.03f, -hy + 0.06f, 0f), new Vector3(0.06f, 0.12f, size.z + 0.08f), matL33RoofTrim, false);

            // 2) Architectural concrete expansion joint strips across the roof deck
            float seamY = topY + 0.015f;
            AddRoofBox(rt, "seam_x0", new Vector3(-hx * 0.34f, seamY, 0f), new Vector3(0.10f, 0.03f, size.z - pW * 2.2f), matL33RoofDark, false);
            AddRoofBox(rt, "seam_x1", new Vector3( hx * 0.34f, seamY, 0f), new Vector3(0.10f, 0.03f, size.z - pW * 2.2f), matL33RoofDark, false);
            AddRoofBox(rt, "seam_z0", new Vector3(0f, seamY, 0f), new Vector3(size.x - pW * 2.2f, 0.03f, 0.10f), matL33RoofDark, false);

            // 3) Rooftop HVAC / AC condenser units (2 dual-fan chillers on the open west half x in [-7.8, -5.4] where shell sail clears +2.4 m above roof)
            void EmitAcUnit(string tag, Vector3 basePos, float w, float h, float d)
            {
                AddRoofBox(rt, tag + "_curb", basePos + new Vector3(0f, 0.08f, 0f), new Vector3(w + 0.22f, 0.16f, d + 0.22f), matL33RoofTrim);
                AddRoofBox(rt, tag + "_body", basePos + new Vector3(0f, 0.16f + h * 0.5f, 0f), new Vector3(w, h, d), matL33RoofUnit);
                AddRoofBox(rt, tag + "_cap",  basePos + new Vector3(0f, 0.16f + h + 0.04f, 0f), new Vector3(w + 0.08f, 0.08f, d + 0.08f), matL33RoofCap, false);
                float fanY = basePos.y + 0.16f + h + 0.085f;
                float fw = Mathf.Min(w * 0.38f, d * 0.68f);
                AddRoofBox(rt, tag + "_fanL", new Vector3(basePos.x - w * 0.23f, fanY, basePos.z), new Vector3(fw, 0.04f, fw), matL33RoofDark, false);
                AddRoofBox(rt, tag + "_fanR", new Vector3(basePos.x + w * 0.23f, fanY, basePos.z), new Vector3(fw, 0.04f, fw), matL33RoofDark, false);
                AddRoofBox(rt, tag + "_lvr",  basePos + new Vector3(0f, 0.16f + h * 0.48f, d * 0.5f + 0.02f), new Vector3(w * 0.78f, h * 0.56f, 0.04f), matL33RoofDark, false);
            }

            EmitAcUnit("ac1", new Vector3(-hx + 2.4f, topY,  hz - 2.1f), 2.3f, 0.68f, 1.45f);
            EmitAcUnit("ac2", new Vector3(-hx + 2.6f, topY, -hz + 2.1f), 2.1f, 0.64f, 1.38f);

            // 4) Galvanized rooftop ventilation duct run + brackets + riser elbows (x in [-5.4, +0.8], >= 0.45 m below shell sail)
            float ductZ = -hz + 1.20f;
            AddRoofBox(rt, "duct_main", new Vector3(-2.3f, topY + 0.32f, ductZ), new Vector3(6.2f, 0.30f, 0.36f), matL33RoofUnit);
            AddRoofBox(rt, "duct_elbowL", new Vector3(-5.3f, topY + 0.18f, ductZ), new Vector3(0.40f, 0.36f, 0.40f), matL33RoofTrim);
            AddRoofBox(rt, "duct_elbowR", new Vector3( 0.7f, topY + 0.18f, ductZ), new Vector3(0.40f, 0.36f, 0.40f), matL33RoofTrim);
            for (int bi = 0; bi < 3; bi++)
                AddRoofBox(rt, "duct_brk" + bi, new Vector3(-4.1f + bi * 1.9f, topY + 0.09f, ductZ), new Vector3(0.14f, 0.18f, 0.50f), matL33RoofDark, false);

            // Secondary pipe run along front service lane (x in [-4.8, +1.2], >= 0.55 m below shell sail)
            AddRoofBox(rt, "pipe_front", new Vector3(-1.8f, topY + 0.20f, hz - 1.15f), new Vector3(6.0f, 0.22f, 0.22f), matL33RoofUnit, false);
            AddRoofBox(rt, "pipe_end",   new Vector3( 1.2f, topY + 0.13f, hz - 1.15f), new Vector3(0.30f, 0.26f, 0.30f), matL33RoofTrim, false);

            // 5) Service roof hatch / skylight (x = -2.2, >= 1.25 m below shell sail) & compact exhaust vent stack
            Vector3 hatchPos = new Vector3(-2.2f, topY, hz - 2.3f);
            AddRoofBox(rt, "hatch_curb",  hatchPos + new Vector3(0f, 0.14f, 0f), new Vector3(1.85f, 0.28f, 1.35f), matL33RoofTrim);
            AddRoofBox(rt, "hatch_glass", hatchPos + new Vector3(0f, 0.29f, 0f), new Vector3(1.52f, 0.05f, 1.02f), matL33RoofGlass, false);
            AddRoofBox(rt, "vent_nw", new Vector3(-hx + 1.5f, topY + 0.26f, 0.2f), new Vector3(0.54f, 0.52f, 0.54f), matL33RoofUnit);
            AddRoofBox(rt, "vent_nw_cap", new Vector3(-hx + 1.5f, topY + 0.55f, 0.2f), new Vector3(0.68f, 0.08f, 0.68f), matL33RoofDark, false);

            // Sync with U-194 Sim.CheckSharedDecor (when Sim disables canopyMr, hide detail root on the same frame -> 0 floating props)
            syncedDecorVis.Add(new SyncedDecorVis { host = canopyMr, detail = rootGo });
        }

        void BuildL33SlabProps(Member m, Vector3 localPos, Vector3 size)
        {
            if (m == null || m.go == null || m.go.transform.Find("u192_slab_trim") != null) return;
            var trimGo = new GameObject("u192_slab_trim");
            var tt = trimGo.transform;
            tt.SetParent(m.go.transform, false);
            tt.localPosition = localPos;

            float hx = size.x * 0.5f, hy = size.y * 0.5f, hz = size.z * 0.5f;
            float rH = 0.14f, rW = 0.28f;
            // Perimeter edge coping on whichever sides face outward so falling roof chunks clearly show framed roof edges
            if (m.spawn.x < -4.0f)
                AddRoofBox(tt, "edge_w", new Vector3(-hx + rW * 0.5f, hy + rH * 0.5f, 0f), new Vector3(rW, rH, size.z), matL33RoofTrim, false);
            else if (m.spawn.x > 4.0f)
                AddRoofBox(tt, "edge_e", new Vector3( hx - rW * 0.5f, hy + rH * 0.5f, 0f), new Vector3(rW, rH, size.z), matL33RoofTrim, false);
            if (m.spawn.z < 0f)
                AddRoofBox(tt, "edge_s", new Vector3(0f, hy + rH * 0.5f, -hz + rW * 0.5f), new Vector3(size.x, rH, rW), matL33RoofTrim, false);
            else
                AddRoofBox(tt, "edge_n", new Vector3(0f, hy + rH * 0.5f,  hz - rW * 0.5f), new Vector3(size.x, rH, rW), matL33RoofTrim, false);

            // Expansion joint groove across each slab piece
            AddRoofBox(tt, "seam", new Vector3(0f, hy + 0.015f, 0f), new Vector3(size.x - 0.4f, 0.03f, 0.08f), matL33RoofDark, false);

            // Compact low-profile mechanical roof curb/vent on outer slabs (tucked cleanly under canopy while intact, tumbles with roof when broken)
            if (Mathf.Abs(m.spawn.x) > 4.0f)
            {
                float vx = m.spawn.x < 0f ? -0.55f : 0.55f;
                float vz = m.spawn.z < 0f ? -0.90f : 0.90f;
                AddRoofBox(tt, "vent_box", new Vector3(vx, hy + 0.15f, vz), new Vector3(1.15f, 0.30f, 0.85f), matL33RoofUnit, false);
                AddRoofBox(tt, "vent_top", new Vector3(vx, hy + 0.31f, vz), new Vector3(0.82f, 0.03f, 0.56f), matL33RoofDark, false);
            }
        }

        #region U-317 Shell-Sliced Fragments

        struct ShellPieceSnap
        {
            public Mesh mesh;
            public Matrix4x4 localToBlock;
            public Vector3 lossyScale;
            public Material mat;
            public Color color;
            public bool isGlass;
            public bool isCurved;
            public bool hasBakedUv;
            public bool isVertColor;
            public bool isFlatSlab;
            public bool usesWorldUv;
            public MeshRenderer sourceMr;
        }

        class BlockShellSnap
        {
            public BlockData data;
            public Vector3 half;
            public bool isGlassBlock;
            public bool isKeepOrBarrel;
            public bool isHiddenRoofProxy;
            public bool coreVisible;
            public Material coreMat;
            public Color coreColor;
            public Material backingMat;
            public Color backingColor;
            public readonly List<ShellPieceSnap> pieces = new List<ShellPieceSnap>(8);
        }

        class FailedBlockRecord
        {
            public Member member;
            public BlockData data;
            public Vector3 pos;
            public Quaternion rot;
            public Vector3 vel;
            public Vector3 angVel;
            public float failTime;
            public int matchedFrags;
            public bool ghostSpawned;
        }

        struct SlicedCellResult
        {
            public Mesh mesh;
            public Material[] mats;
            public Vector3 boundsHalf;
            public bool valid;
        }

        class TrackedFragVis
        {
            public Member frag;
            public Vector3 lastPos;
            public Quaternion lastRot;
            public Vector3 lastVel;
            public Vector3 lastAngVel;
            public Mesh mesh;
            public Material[] mats;
            public Vector3 halfExt;
        }

        class StaticRubblePiece
        {
            public Mesh mesh;
            public Material[] mats;
            public Material[] resolvedMats;
            public Color32[] bakeCols;
            public bool[] needsUvBake;
            public Vector3 pos;
            public Quaternion rot;
            public Vector3 halfExt;
            public float groundY;
            public int gx, gz;
            public float topY;
        }

        class StaticRubbleBatch
        {
            public Material mat;
            public GameObject go;
            public MeshFilter mf;
            public MeshRenderer mr;
            public Mesh combinedMesh;
            public bool dirty;
        }

        class CachedRubbleMesh
        {
            public Vector3[] verts;
            public Vector3[] norms;
            public Vector2[] uvs;
            public Color32[] cols;
            public int[][] subTris;
        }

        class FallingRubblePiece
        {
            public GameObject go;
            public MeshRenderer mr;
            public Mesh mesh;
            public Material[] mats;
            public Vector3 pos;
            public Quaternion rot;
            public Vector3 vel;
            public Vector3 angVel;
            public Vector3 halfExt;
            public float groundY;
            public float gravScale;
            public bool settleFlatThinAxis;
            public bool fromSharedDecor;
            public float age;
            public float settleTimer;
            public bool touchedGround;
        }

        class DissolveGhost
        {
            public GameObject go;
            public MeshRenderer mr;
            public MaterialPropertyBlock mpb;
            public Vector3 pos;
            public Quaternion rot;
            public Vector3 vel;
            public Vector3 angVel;
            public float age;
            public float duration;
            public bool ballistic;
            public float groundY;
            public Vector3 halfExt;
        }

        struct SliceVert
        {
            public Vector3 p;
            public Vector3 n;
            public Vector2 uv;
        }

        struct SliceTri
        {
            public SliceVert a, b, c;
            public Color32 col;
            public bool isCap;
        }

        struct CutSeg
        {
            public Vector3 a, b;
        }

        internal void ClearFragmentVisuals()
        {
            if (hookedFailSim != null)
            {
                hookedFailSim.onFail -= OnSimBlockFail;
                hookedFailSim = null;
            }
            for (int i = 0; i < dissolveGhosts.Count; i++)
                if (dissolveGhosts[i] != null && dissolveGhosts[i].go != null) Destroy(dissolveGhosts[i].go);
            dissolveGhosts.Clear();
            for (int i = 0; i < fallingRubblePieces.Count; i++)
                if (fallingRubblePieces[i] != null && fallingRubblePieces[i].go != null) Destroy(fallingRubblePieces[i].go);
            fallingRubblePieces.Clear();
            foreach (var kv in staticRubbleBatches)
            {
                if (kv.Value == null) continue;
                if (kv.Value.combinedMesh != null) Destroy(kv.Value.combinedMesh);
                if (kv.Value.go != null) Destroy(kv.Value.go);
            }
            staticRubbleBatches.Clear();
            if (staticRubbleRoot != null) { Destroy(staticRubbleRoot); staticRubbleRoot = null; }
            staticRubblePieces.Clear();
            rubbleMeshCache.Clear();
            rubbleGridInit = false;
            for (int i = 0; i < partitionedKdObjects.Count; i++)
                if (partitionedKdObjects[i] != null) Destroy(partitionedKdObjects[i]);
            partitionedKdObjects.Clear();
            for (int i = 0; i < ownedFragMeshes.Count; i++)
                if (ownedFragMeshes[i] != null) Destroy(ownedFragMeshes[i]);
            ownedFragMeshes.Clear();
            blockShellSnaps.Clear();
            failedBlockQueue.Clear();
            slicedCellCache.Clear();
            wholeCellCache.Clear();
            skinnedFragSet.Clear();
            trackedFrags.Clear();
        }

        static Color32 ScaleRgb32(Color c, float factor, byte alpha = 255)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.r * factor * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.g * factor * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.b * factor * 255f), 0, 255),
                alpha);
        }

        static bool IsCurvedKdName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return name.IndexOf("cyl", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("cone", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("dome", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("sph", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void ComputeFragGrid(Vector3 half, bool isGlass, int fragCap, out int nx, out int ny, out int nz)
        {
            Vector3 ext = half * 2f;
            float piece = isGlass ? 0.8f : 1f;
            int n0 = Mathf.Max(1, Mathf.Min(fragCap > 4 ? 4 : 3, Mathf.RoundToInt(ext.x / piece)));
            int n1 = Mathf.Max(1, Mathf.Min(fragCap > 4 ? 4 : 3, Mathf.RoundToInt(ext.y / piece)));
            int n2 = Mathf.Max(1, Mathf.Min(fragCap > 4 ? 4 : 3, Mathf.RoundToInt(ext.z / piece)));
            int cap = Mathf.Max(2, fragCap);
            while (n0 * n1 * n2 > cap)
            {
                if (n0 >= n1 && n0 >= n2) n0--;
                else if (n1 >= n2) n1--;
                else n2--;
            }
            if (n0 * n1 * n2 == 1)
            {
                if (ext.x >= ext.y && ext.x >= ext.z) n0 = 2;
                else if (ext.y >= ext.z) n1 = 2;
                else n2 = 2;
            }
            nx = n0; ny = n1; nz = n2;
        }

        Material GetBakedUvWindowGlassMat(Material srcMat)
        {
            if (srcMat == null) return null;
            if (srcMat.HasProperty("_UseUV") && srcMat.GetFloat("_UseUV") > 0.5f) return srcMat;
            string key = "wg_uv_" + srcMat.GetEntityId();
            if (glassMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = new Material(srcMat) { enableInstancing = true };
            m.SetFloat("_UseUV", 1f);
            glassMatCache[key] = m;
            return m;
        }

        static Vector2 ComputeGlassPaneUv(Vector3 lv, Vector3 ln)
        {
            Vector3 an = new Vector3(Mathf.Abs(ln.x), Mathf.Abs(ln.y), Mathf.Abs(ln.z));
            Vector2 uv;
            if (an.z >= an.x && an.z >= an.y) uv = new Vector2(lv.x + 0.5f, lv.y + 0.5f);
            else if (an.x >= an.y)            uv = new Vector2(lv.z + 0.5f, lv.y + 0.5f);
            else                              uv = new Vector2(lv.x + 0.5f, lv.z + 0.5f);
            return new Vector2(Mathf.Clamp01(uv.x), Mathf.Clamp01(uv.y));
        }

        static bool IsFlatSlabScale(Vector3 lossyScale)
        {
            float hx = Mathf.Abs(lossyScale.x) * 0.5f;
            float hy = Mathf.Abs(lossyScale.y) * 0.5f;
            float hz = Mathf.Abs(lossyScale.z) * 0.5f;
            return Mathf.Max(hx, hz) >= 5.0f && hy <= 0.1201f;
        }

        Material GetVertColorFragMat(Material srcMat, bool forceFlatSlab = false)
        {
            if (srcMat == null) srcMat = matBase;
            if (srcMat == null) return null;
            if (srcMat.shader != null && srcMat.shader.name == "CityBlast/WindowGlass")
                return GetBakedUvWindowGlassMat(srcMat);
            if (!forceFlatSlab && srcMat.HasProperty(PropForceFlatSlab) && srcMat.GetFloat(PropForceFlatSlab) > 0.5f)
                forceFlatSlab = true;
            int qDesat = srcMat.HasProperty("_TexDesat") ? Mathf.RoundToInt(srcMat.GetFloat("_TexDesat") * 10f) : 0;
            int qHemi  = srcMat.HasProperty("_HemiStrength") ? Mathf.RoundToInt(srcMat.GetFloat("_HemiStrength") * 20f) : 13;
            int qSpec  = srcMat.HasProperty("_SpecStrength") ? Mathf.RoundToInt(srcMat.GetFloat("_SpecStrength") * 20f) : 2;
            string texId = srcMat.mainTexture != null ? srcMat.mainTexture.name : "plain";
            string key = "vc_" + texId + "_" + qDesat + "_" + qHemi + "_" + qSpec + (forceFlatSlab ? "_fs" : "");
            if (vertColorFragMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = new Material(matBase != null ? matBase : srcMat)
            {
                color = Color.white,
                enableInstancing = true
            };
            m.mainTexture = srcMat.mainTexture;
            if (m.HasProperty("_TexDesat") && srcMat.HasProperty("_TexDesat")) m.SetFloat("_TexDesat", srcMat.GetFloat("_TexDesat"));
            if (m.HasProperty("_HemiStrength") && srcMat.HasProperty("_HemiStrength")) m.SetFloat("_HemiStrength", srcMat.GetFloat("_HemiStrength"));
            if (m.HasProperty("_SpecStrength") && srcMat.HasProperty("_SpecStrength")) m.SetFloat("_SpecStrength", srcMat.GetFloat("_SpecStrength"));
            if (m.HasProperty(PropUseVertColor)) m.SetFloat(PropUseVertColor, 1f);
            if (m.HasProperty(PropUseWorldUV)) m.SetFloat(PropUseWorldUV, 0f);
            if (m.HasProperty(PropForceFlatSlab)) m.SetFloat(PropForceFlatSlab, forceFlatSlab ? 1f : 0f);
            vertColorFragMatCache[key] = m;
            return m;
        }

        static Vector2 ComputeMeterUv(Vector3 qMeter, Vector3 halfMeter, Vector3 localN, bool isCurved)
        {
            const float tile = 3.2f;
            Vector3 an = new Vector3(Mathf.Abs(localN.x), Mathf.Abs(localN.y), Mathf.Abs(localN.z));
            if (isCurved && an.y < 0.72f && Mathf.Max(an.x, an.z) < 0.96f)
            {
                float r = Mathf.Max(0.25f, Mathf.Max(halfMeter.x, halfMeter.z));
                float tiles = Mathf.Max(1f, Mathf.Round(6.2831853f * r / tile));
                float a = Mathf.Atan2(qMeter.x, qMeter.z);
                return new Vector2((a / 6.2831853f) * tiles, (qMeter.y + halfMeter.y) / tile);
            }
            if (an.y >= an.x && an.y >= an.z)
                return new Vector2((qMeter.x + halfMeter.x) / tile, (qMeter.z + halfMeter.z) / tile);
            if (an.x >= an.z)
                return new Vector2((qMeter.z + halfMeter.z) / tile, (qMeter.y + halfMeter.y) / tile);
            return new Vector2((qMeter.x + halfMeter.x) / tile, (qMeter.y + halfMeter.y) / tile);
        }

        static void ExtractTriangles(
            Mesh src, Matrix4x4 xform, Vector3 pieceScale, bool isCurved, bool hasBakedUv, bool hasVertCol,
            Color baseCol, List<SliceTri> dst, bool isGlassPane = false, bool preserveZeroUv = false)
        {
            if (src == null) return;
            var verts = src.vertices;
            var norms = src.normals;
            var tris = src.triangles;
            if (verts == null || tris == null || tris.Length < 3) return;
            var uvs = hasBakedUv ? src.uv : null;
            var cols = hasVertCol ? src.colors32 : null;
            bool flipWind = xform.determinant < 0f;
            Matrix4x4 nMat = xform.inverse.transpose;
            Vector3 absS = new Vector3(Mathf.Abs(pieceScale.x), Mathf.Abs(pieceScale.y), Mathf.Abs(pieceScale.z));
            Vector3 halfM = absS * 0.5f;
            Color32 c32 = ScaleRgb32(baseCol, 1f, 255);
            const float tile = 3.2f;
            float cylR = Mathf.Max(0.25f, Mathf.Max(halfM.x, halfM.z));
            float cylTiles = Mathf.Max(1f, Mathf.Round(6.2831853f * cylR / tile));

            for (int t = 0; t + 2 < tris.Length; t += 3)
            {
                int i0 = tris[t];
                int i1 = flipWind ? tris[t + 2] : tris[t + 1];
                int i2 = flipWind ? tris[t + 1] : tris[t + 2];

                Vector3 lv0 = verts[i0], lv1 = verts[i1], lv2 = verts[i2];
                Vector3 ln0 = (norms != null && norms.Length == verts.Length) ? norms[i0] : Vector3.up;
                Vector3 ln1 = (norms != null && norms.Length == verts.Length) ? norms[i1] : Vector3.up;
                Vector3 ln2 = (norms != null && norms.Length == verts.Length) ? norms[i2] : Vector3.up;

                Vector3 p0 = xform.MultiplyPoint3x4(lv0);
                Vector3 p1 = xform.MultiplyPoint3x4(lv1);
                Vector3 p2 = xform.MultiplyPoint3x4(lv2);

                Vector3 n0 = nMat.MultiplyVector(ln0).normalized;
                Vector3 n1 = nMat.MultiplyVector(ln1).normalized;
                Vector3 n2 = nMat.MultiplyVector(ln2).normalized;
                if (n0.sqrMagnitude < 0.01f) n0 = Vector3.Cross(p1 - p0, p2 - p0).normalized;
                if (n1.sqrMagnitude < 0.01f) n1 = n0;
                if (n2.sqrMagnitude < 0.01f) n2 = n0;

                Vector2 uv0, uv1, uv2;
                if (uvs != null && uvs.Length == verts.Length)
                {
                    uv0 = uvs[i0]; uv1 = uvs[i1]; uv2 = uvs[i2];
                }
                else if (isGlassPane)
                {
                    Vector3 fn = (ln0 + ln1 + ln2).normalized;
                    if (fn.sqrMagnitude < 0.01f) fn = Vector3.Cross(lv1 - lv0, lv2 - lv0).normalized;
                    uv0 = ComputeGlassPaneUv(lv0, fn);
                    uv1 = ComputeGlassPaneUv(lv1, fn);
                    uv2 = ComputeGlassPaneUv(lv2, fn);
                }
                else if (preserveZeroUv)
                {
                    // U-353: Intact UV-less textured kd slabs without _UseWorldUV sample UV (0,0); keep UV (0,0) on sliced pieces so luminance matches intact 100%
                    uv0 = Vector2.zero; uv1 = Vector2.zero; uv2 = Vector2.zero;
                }
                else
                {
                    Vector3 q0 = Vector3.Scale(lv0, absS), q1 = Vector3.Scale(lv1, absS), q2 = Vector3.Scale(lv2, absS);
                    Vector3 fn = (ln0 + ln1 + ln2).normalized;
                    if (fn.sqrMagnitude < 0.01f) fn = Vector3.Cross(q1 - q0, q2 - q0).normalized;
                    Vector3 afn = new Vector3(Mathf.Abs(fn.x), Mathf.Abs(fn.y), Mathf.Abs(fn.z));
                    if (isCurved && afn.y < 0.72f)
                    {
                        float a0 = Mathf.Atan2(q0.x, q0.z);
                        float a1 = Mathf.Atan2(q1.x, q1.z);
                        float a2 = Mathf.Atan2(q2.x, q2.z);
                        if (a1 - a0 > Mathf.PI) a1 -= 6.2831853f; else if (a1 - a0 < -Mathf.PI) a1 += 6.2831853f;
                        if (a2 - a0 > Mathf.PI) a2 -= 6.2831853f; else if (a2 - a0 < -Mathf.PI) a2 += 6.2831853f;
                        uv0 = new Vector2((a0 / 6.2831853f) * cylTiles, (q0.y + halfM.y) / tile);
                        uv1 = new Vector2((a1 / 6.2831853f) * cylTiles, (q1.y + halfM.y) / tile);
                        uv2 = new Vector2((a2 / 6.2831853f) * cylTiles, (q2.y + halfM.y) / tile);
                    }
                    else
                    {
                        uv0 = ComputeMeterUv(q0, halfM, fn, false);
                        uv1 = ComputeMeterUv(q1, halfM, fn, false);
                        uv2 = ComputeMeterUv(q2, halfM, fn, false);
                    }
                }

                Color32 tc = (cols != null && cols.Length == verts.Length) ? cols[i0] : c32;
                dst.Add(new SliceTri
                {
                    a = new SliceVert { p = p0, n = n0, uv = uv0 },
                    b = new SliceVert { p = p1, n = n1, uv = uv1 },
                    c = new SliceVert { p = p2, n = n2, uv = uv2 },
                    col = tc,
                    isCap = tc.a < 180
                });
            }
        }

        static SliceVert LerpSliceVert(SliceVert u, SliceVert v, float t)
        {
            Vector3 n = Vector3.Lerp(u.n, v.n, t);
            return new SliceVert
            {
                p = Vector3.Lerp(u.p, v.p, t),
                n = n.sqrMagnitude > 1e-6f ? n.normalized : u.n,
                uv = Vector2.Lerp(u.uv, v.uv, t)
            };
        }

        static readonly List<CutSeg> s_cutSegs = new List<CutSeg>(32);

        // Sutherland-Hodgman clip of triangle list against half-space dot(p, planeN) >= planeD, with optional solid convex cross-section cap.
        static void ClipTrianglesByPlane(
            List<SliceTri> src, List<SliceTri> dst, Vector3 planeN, float planeD, bool addCap, Color32 capCol)
        {
            dst.Clear();
            List<CutSeg> segs = null;
            if (addCap) { s_cutSegs.Clear(); segs = s_cutSegs; }
            const float eps = -1e-4f;

            for (int i = 0; i < src.Count; i++)
            {
                var tr = src[i];
                float da = Vector3.Dot(tr.a.p, planeN) - planeD;
                float db = Vector3.Dot(tr.b.p, planeN) - planeD;
                float dc = Vector3.Dot(tr.c.p, planeN) - planeD;
                bool ia = da >= eps, ib = db >= eps, ic = dc >= eps;
                int inside = (ia ? 1 : 0) + (ib ? 1 : 0) + (ic ? 1 : 0);
                if (inside == 0) continue;
                if (inside == 3) { dst.Add(tr); continue; }

                if (inside == 1)
                {
                    SliceVert v0, v1, v2;
                    float d0, d1, d2;
                    if (ia) { v0 = tr.a; v1 = tr.b; v2 = tr.c; d0 = da; d1 = db; d2 = dc; }
                    else if (ib) { v0 = tr.b; v1 = tr.c; v2 = tr.a; d0 = db; d1 = dc; d2 = da; }
                    else { v0 = tr.c; v1 = tr.a; v2 = tr.b; d0 = dc; d1 = da; d2 = db; }

                    float t1 = Mathf.Clamp01(d0 / (d0 - d1));
                    float t2 = Mathf.Clamp01(d0 / (d0 - d2));
                    SliceVert m1 = LerpSliceVert(v0, v1, t1);
                    SliceVert m2 = LerpSliceVert(v0, v2, t2);
                    dst.Add(new SliceTri { a = v0, b = m1, c = m2, col = tr.col, isCap = tr.isCap });
                    if (segs != null && (m2.p - m1.p).sqrMagnitude > 1e-6f)
                        segs.Add(new CutSeg { a = m1.p, b = m2.p });
                }
                else
                {
                    SliceVert v0, v1, v2;
                    float d0, d1, d2;
                    if (!ia) { v0 = tr.b; v1 = tr.c; v2 = tr.a; d0 = db; d1 = dc; d2 = da; }
                    else if (!ib) { v0 = tr.c; v1 = tr.a; v2 = tr.b; d0 = dc; d1 = da; d2 = db; }
                    else { v0 = tr.a; v1 = tr.b; v2 = tr.c; d0 = da; d1 = db; d2 = dc; }

                    float t02 = Mathf.Clamp01(d0 / (d0 - d2));
                    float t12 = Mathf.Clamp01(d1 / (d1 - d2));
                    SliceVert m0 = LerpSliceVert(v0, v2, t02);
                    SliceVert m1 = LerpSliceVert(v1, v2, t12);
                    dst.Add(new SliceTri { a = v0, b = v1, c = m1, col = tr.col, isCap = tr.isCap });
                    dst.Add(new SliceTri { a = v0, b = m1, c = m0, col = tr.col, isCap = tr.isCap });
                    if (segs != null && (m1.p - m0.p).sqrMagnitude > 1e-6f)
                        segs.Add(new CutSeg { a = m0.p, b = m1.p });
                }
            }

            if (segs != null && segs.Count >= 3)
            {
                Vector3 center = Vector3.zero;
                for (int i = 0; i < segs.Count; i++) center += (segs[i].a + segs[i].b) * 0.5f;
                center /= segs.Count;
                Vector3 capN = -planeN;
                Vector3 tangU = Mathf.Abs(capN.y) < 0.9f ? Vector3.Cross(Vector3.up, capN).normalized : Vector3.right;
                Vector3 tangV = Vector3.Cross(capN, tangU).normalized;
                const float tile = 3.2f;
                Vector2 cUv = new Vector2(Vector3.Dot(center, tangU) / tile, Vector3.Dot(center, tangV) / tile);
                SliceVert vc = new SliceVert { p = center, n = capN, uv = cUv };

                float totalArea = 0f;
                for (int i = 0; i < segs.Count; i++)
                    totalArea += Vector3.Cross(segs[i].a - center, segs[i].b - center).magnitude * 0.5f;
                if (totalArea >= 0.004f)
                {
                    for (int i = 0; i < segs.Count; i++)
                    {
                        Vector3 pa = segs[i].a, pb = segs[i].b;
                        Vector3 cr = Vector3.Cross(pa - center, pb - center);
                        if (cr.sqrMagnitude < 1e-8f) continue;
                        if (Vector3.Dot(cr, capN) < 0f) { var tmp = pa; pa = pb; pb = tmp; }
                        SliceVert va = new SliceVert { p = pa, n = capN, uv = new Vector2(Vector3.Dot(pa, tangU) / tile, Vector3.Dot(pa, tangV) / tile) };
                        SliceVert vb = new SliceVert { p = pb, n = capN, uv = new Vector2(Vector3.Dot(pb, tangU) / tile, Vector3.Dot(pb, tangV) / tile) };
                        dst.Add(new SliceTri { a = vc, b = va, c = vb, col = capCol, isCap = true });
                    }
                }
            }
        }

        // U-317: Partition shared multi-block hidden-core kd shells (e.g. L08 round towers, L06/L14/L20 drums) into exact peer Voronoi slices
        // so breaking one quadrant shatters ONLY that quadrant into curved brick/stone arc fragments while standing peers stay intact.
        void PartitionSharedHiddenShells(Sim sim)
        {
            if (sim == null || sim.blocks == null) return;
            var byBid = new Dictionary<string, List<Member>>(8);
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.d == null || m.def == null || !m.def.hide || m.keep || m.prop || m.anchor || m.go == null) continue;
                string bid = m.d.bid ?? "";
                if (string.IsNullOrEmpty(bid)) continue;
                if (!byBid.TryGetValue(bid, out var list)) { list = new List<Member>(16); byBid[bid] = list; }
                list.Add(m);
            }

            var bufA = new List<SliceTri>(128);
            var bufB = new List<SliceTri>(128);
            var peers = new List<Member>(8);
            var mrs = new List<MeshRenderer>(16);

            foreach (var kv in byBid)
            {
                var grp = kv.Value;
                if (grp.Count < 2) continue;
                for (int oi = 0; oi < grp.Count; oi++)
                {
                    var owner = grp[oi];
                    mrs.Clear();
                    owner.go.GetComponentsInChildren(false, mrs);
                    float ownerFoot = 4f * owner.half.x * owner.half.z;

                    for (int ri = 0; ri < mrs.Count; ri++)
                    {
                        var kr = mrs[ri];
                        if (kr == null || kr == owner.mr || !kr.enabled) continue;
                        if (kr.gameObject.name == "kd slice") continue;
                        var mf = kr.GetComponent<MeshFilter>();
                        if (mf == null || mf.sharedMesh == null || kr.sharedMaterial == null) continue;
                        Bounds kb = kr.bounds;
                        float kdFoot = kb.size.x * kb.size.z;
                        if (kdFoot < ownerFoot * 1.35f) continue;

                        peers.Clear();
                        for (int pi = 0; pi < grp.Count; pi++)
                        {
                            var p = grp[pi];
                            float yLo = Mathf.Max(kb.min.y, p.spawn.y - p.half.y);
                            float yHi = Mathf.Min(kb.max.y, p.spawn.y + p.half.y);
                            float minH = Mathf.Min(kb.size.y, p.half.y * 2f);
                            if (yHi - yLo < minH * 0.25f) continue;
                            if (p.spawn.x + p.half.x + 0.15f < kb.min.x || p.spawn.x - p.half.x - 0.15f > kb.max.x) continue;
                            if (p.spawn.z + p.half.z + 0.15f < kb.min.z || p.spawn.z - p.half.z - 0.15f > kb.max.z) continue;
                            peers.Add(p);
                        }
                        if (peers.Count < 2) continue;

                        Color baseCol = RendererBaseColor(kr);
                        bool isGlass = kr.sharedMaterial.shader != null && kr.sharedMaterial.shader.name == "CityBlast/WindowGlass";
                        bool isCurved = IsCurvedKdName(kr.gameObject.name);
                        var srcMesh = mf.sharedMesh;
                        bool hasUv = srcMesh.uv != null && srcMesh.uv.Length == srcMesh.vertexCount;
                        bool krFlatSlab = IsFlatSlabScale(kr.transform.lossyScale);
                        bool krWorldUv = kr.sharedMaterial.HasProperty(PropUseWorldUV) && kr.sharedMaterial.GetFloat(PropUseWorldUV) > 0.5f;
                        bool krZeroUv = !hasUv && !isGlass && !krWorldUv && kr.sharedMaterial.mainTexture != null;
                        Material sliceMat = isGlass ? GetBakedUvWindowGlassMat(kr.sharedMaterial) : GetVertColorFragMat(kr.sharedMaterial, krFlatSlab);
                        Color32 capCol = ScaleRgb32(baseCol, 0.935f, 128);

                        var baseTris = new List<SliceTri>(srcMesh.triangles.Length / 3 + 8);
                        ExtractTriangles(srcMesh, kr.transform.localToWorldMatrix, kr.transform.lossyScale, isCurved, hasUv, false, baseCol, baseTris, isGlass, krZeroUv);
                        if (baseTris.Count == 0) continue;

                        bool anyPlaced = false;
                        for (int pi = 0; pi < peers.Count; pi++)
                        {
                            var peer = peers[pi];
                            bufA.Clear();
                            bufA.AddRange(baseTris);

                            for (int oj = 0; oj < peers.Count; oj++)
                            {
                                if (oj == pi || bufA.Count == 0) continue;
                                var other = peers[oj];
                                Vector3 delta = peer.spawn - other.spawn;
                                if (Mathf.Abs(delta.y) < 0.45f) delta.y = 0f;
                                if (delta.sqrMagnitude < 1e-4f) continue;
                                Vector3 pN = delta.normalized;
                                Vector3 mid = (peer.spawn + other.spawn) * 0.5f;
                                float pD = Vector3.Dot(mid, pN);
                                ClipTrianglesByPlane(bufA, bufB, pN, pD, !isGlass, capCol);
                                var swap = bufA; bufA = bufB; bufB = swap;
                            }

                            if (bufA.Count == 0) continue;
                            Mesh peerMesh = BuildSingleSubmeshFromWorldTris(bufA, peer.go.transform.worldToLocalMatrix);
                            if (peerMesh == null) continue;
                            ownedFragMeshes.Add(peerMesh);

                            var sliceGo = new GameObject("kd slice");
                            sliceGo.transform.SetParent(peer.go.transform, false);
                            sliceGo.AddComponent<MeshFilter>().sharedMesh = peerMesh;
                            var smr = sliceGo.AddComponent<MeshRenderer>();
                            smr.sharedMaterial = sliceMat;
                            smr.shadowCastingMode = kr.shadowCastingMode;
                            smr.receiveShadows = kr.receiveShadows;
                            if (!isGlass)
                            {
                                instancedDecorColor[smr] = baseCol;
                                if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                                crackMpb.Clear();
                                Vector3 eh = peerMesh.bounds.extents;
                                crackMpb.SetVector(PropFragHalf, new Vector4(eh.x, eh.y, eh.z, 1f));
                                smr.SetPropertyBlock(crackMpb);
                            }
                            partitionedKdObjects.Add(sliceGo);
                            anyPlaced = true;
                        }

                        if (anyPlaced) kr.enabled = false;
                    }
                }
            }
        }

        static Mesh BuildSingleSubmeshFromWorldTris(List<SliceTri> tris, Matrix4x4 worldToLocal)
        {
            if (tris == null || tris.Count == 0) return null;
            int vc = tris.Count * 3;
            var verts = new Vector3[vc];
            var norms = new Vector3[vc];
            var uvs = new Vector2[vc];
            var cols = new Color32[vc];
            var idx = new int[vc];
            Matrix4x4 nMat = worldToLocal.inverse.transpose;
            bool flip = worldToLocal.determinant < 0f;

            for (int i = 0; i < tris.Count; i++)
            {
                var t = tris[i];
                int b = i * 3;
                verts[b]     = worldToLocal.MultiplyPoint3x4(t.a.p);
                verts[b + 1] = worldToLocal.MultiplyPoint3x4(flip ? t.c.p : t.b.p);
                verts[b + 2] = worldToLocal.MultiplyPoint3x4(flip ? t.b.p : t.c.p);
                norms[b]     = nMat.MultiplyVector(t.a.n).normalized;
                norms[b + 1] = nMat.MultiplyVector(flip ? t.c.n : t.b.n).normalized;
                norms[b + 2] = nMat.MultiplyVector(flip ? t.b.n : t.c.n).normalized;
                uvs[b]       = t.a.uv;
                uvs[b + 1]   = flip ? t.c.uv : t.b.uv;
                uvs[b + 2]   = flip ? t.b.uv : t.c.uv;
                cols[b]      = t.col;
                cols[b + 1]  = t.col;
                cols[b + 2]  = t.col;
                idx[b] = b; idx[b + 1] = b + 1; idx[b + 2] = b + 2;
            }

            var mesh = new Mesh { name = "kd_slice" };
            if (vc > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.colors32 = cols;
            mesh.triangles = idx;
            mesh.RecalculateBounds();
            return mesh;
        }

        void CaptureBlockShellSnapshots(Sim sim)
        {
            blockShellSnaps.Clear();
            if (sim == null || sim.blocks == null) return;
            var mrs = new List<MeshRenderer>(16);

            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var m = sim.blocks[i];
                if (m == null || m.d == null || m.def == null || m.go == null) continue;
                if (m.anchor || m.prop || m.def.isVolatile) continue;

                var snap = new BlockShellSnap
                {
                    data = m.d,
                    half = m.half,
                    isGlassBlock = m.def.glass,
                    isKeepOrBarrel = m.keep || m.def.key == "tank",
                    isHiddenRoofProxy = m.def.hide && m.def.key != null && m.def.key.StartsWith("g7uRoof", System.StringComparison.OrdinalIgnoreCase),
                    coreVisible = !m.def.hide && m.mr != null && m.mr.enabled,
                    coreMat = m.mr != null ? m.mr.sharedMaterial : null,
                    coreColor = m.mr != null ? RendererBaseColor(m.mr) : m.color,
                    backingMat = blockMatByData.TryGetValue(m.d, out var bm) && bm != null ? bm : (m.mr != null ? m.mr.sharedMaterial : null),
                    backingColor = blockShellColorByData.TryGetValue(m.d, out var bc) ? bc : (m.mr != null ? RendererBaseColor(m.mr) : m.color)
                };

                Matrix4x4 w2b = m.go.transform.worldToLocalMatrix;
                mrs.Clear();
                m.go.GetComponentsInChildren(false, mrs);
                for (int r = 0; r < mrs.Count; r++)
                {
                    var kr = mrs[r];
                    if (kr == null || kr == m.mr || !kr.enabled || kr.sharedMaterial == null) continue;
                    var mf = kr.GetComponent<MeshFilter>();
                    if (mf == null || mf.sharedMesh == null) continue;
                    var sm = mf.sharedMesh;
                    bool isGlass = kr.sharedMaterial.shader != null && kr.sharedMaterial.shader.name == "CityBlast/WindowGlass";
                    bool isVc = kr.sharedMaterial.HasProperty(PropUseVertColor) && kr.sharedMaterial.GetFloat(PropUseVertColor) > 0.5f;
                    bool isWuv = kr.sharedMaterial.HasProperty(PropUseWorldUV) && kr.sharedMaterial.GetFloat(PropUseWorldUV) > 0.5f;
                    Color krCol = RendererBaseColor(kr);
                    snap.pieces.Add(new ShellPieceSnap
                    {
                        mesh = sm,
                        localToBlock = w2b * kr.transform.localToWorldMatrix,
                        lossyScale = kr.transform.lossyScale,
                        mat = kr.sharedMaterial,
                        color = krCol,
                        isGlass = isGlass,
                        isCurved = IsCurvedKdName(kr.gameObject.name),
                        hasBakedUv = sm.uv != null && sm.uv.Length == sm.vertexCount,
                        isVertColor = isVc && sm.colors32 != null && sm.colors32.Length == sm.vertexCount,
                        isFlatSlab = IsFlatSlabScale(kr.transform.lossyScale),
                        usesWorldUv = isWuv,
                        sourceMr = kr
                    });
                }

                blockShellSnaps[m.d] = snap;
            }

            if (hookedFailSim != null) hookedFailSim.onFail -= OnSimBlockFail;
            sim.onFail += OnSimBlockFail;
            hookedFailSim = sim;
        }

        void OnSimBlockFail(Member b, string cause)
        {
            if (b == null || b.d == null || b.def == null || b.def.isVolatile) return;
            var rec = new FailedBlockRecord
            {
                member = b,
                data = b.d,
                pos = b.P,
                rot = b.Q,
                vel = b.rb != null ? b.rb.linearVelocity : Vector3.zero,
                angVel = b.rb != null ? b.rb.angularVelocity : Vector3.zero,
                failTime = Time.time,
                matchedFrags = 0,
                ghostSpawned = false
            };
            if (!failedBlockQueue.TryGetValue(b.d, out var list))
            {
                list = new List<FailedBlockRecord>(1);
                failedBlockQueue[b.d] = list;
            }
            list.Add(rec);
        }

        void SyncShellSlicedFragments(Sim sim)
        {
            int sliceBuildsThisFrame = 0;

            // 1. Skin newly spawned fragments in sim.frags with their exact sliced shell meshes (frame-budgeted to prevent collapse hitches — F073)
            if (sim.frags != null && sim.frags.Count > 0)
            {
                int fragCap = sim.fragCap;
                for (int i = 0; i < sim.frags.Count; i++)
                {
                    var fr = sim.frags[i];
                    if (fr == null || fr.go == null || fr.d == null || skinnedFragSet.Contains(fr)) continue;

                    if (!blockShellSnaps.TryGetValue(fr.d, out var snap) || snap == null || snap.isKeepOrBarrel)
                    {
                        skinnedFragSet.Add(fr);
                        if (fr.mr != null && blockMatByData.TryGetValue(fr.d, out var fallbackParent) && fallbackParent != null)
                        {
                            var fMat = GetFragMat(fallbackParent);
                            fr.mr.sharedMaterial = fMat;
                            var fMf = fr.go.GetComponent<MeshFilter>();
                            if (fMf != null && fMf.sharedMesh != null)
                            {
                                trackedFrags.Add(new TrackedFragVis
                                {
                                    frag = fr,
                                    lastPos = fr.P,
                                    lastRot = fr.Q,
                                    mesh = fMf.sharedMesh,
                                    mats = new[] { fMat },
                                    halfExt = fr.half
                                });
                            }
                        }
                        continue;
                    }

                    ComputeFragGrid(snap.half, snap.isGlassBlock, fragCap, out int nx, out int ny, out int nz);
                    int cellCount = nx * ny * nz;
                    if (!slicedCellCache.TryGetValue(fr.d, out var cells) || cells == null || cells.Length != cellCount)
                    {
                        if (sliceBuildsThisFrame >= MaxSliceBuildsPerFrame)
                        {
                            // Apply matching fallback material on frame 0 and defer heavy CSG slicing to next frame
                            if (snap.isHiddenRoofProxy)
                            {
                                if (fr.mr != null) fr.mr.enabled = false;
                            }
                            else if (fr.mr != null && blockMatByData.TryGetValue(fr.d, out var deferMat) && deferMat != null)
                                fr.mr.sharedMaterial = GetFragMat(deferMat);
                            continue;
                        }
                        cells = BuildSlicedCellMeshes(snap, nx, ny, nz);
                        slicedCellCache[fr.d] = cells;
                        sliceBuildsThisFrame++;
                    }
                    skinnedFragSet.Add(fr);

                    FailedBlockRecord rec = null;
                    if (failedBlockQueue.TryGetValue(fr.d, out var rlist) && rlist != null && rlist.Count > 0)
                        rec = rlist[rlist.Count - 1];

                    int cellIdx = 0;
                    if (rec != null)
                    {
                        Vector3 loc = Quaternion.Inverse(rec.rot) * (fr.spawn - rec.pos);
                        Vector3 ch = new Vector3(snap.half.x / nx, snap.half.y / ny, snap.half.z / nz);
                        int cx = Mathf.Clamp(Mathf.FloorToInt((loc.x + snap.half.x) / Mathf.Max(1e-4f, 2f * ch.x)), 0, nx - 1);
                        int cy = Mathf.Clamp(Mathf.FloorToInt((loc.y + snap.half.y) / Mathf.Max(1e-4f, 2f * ch.y)), 0, ny - 1);
                        int cz = Mathf.Clamp(Mathf.FloorToInt((loc.z + snap.half.z) / Mathf.Max(1e-4f, 2f * ch.z)), 0, nz - 1);
                        cellIdx = (cx * ny + cy) * nz + cz;
                        rec.matchedFrags++;
                    }
                    else
                    {
                        // Deterministic fallback: match closest cell to spawn offset
                        cellIdx = Mathf.Abs(i) % cellCount;
                    }

                    var cell = cells[cellIdx];
                    if (cell.valid && cell.mesh != null && cell.mats != null && cell.mats.Length > 0)
                    {
                        if (fr.mr != null) fr.mr.enabled = false;
                        var shellGo = new GameObject("frag_shell");
                        shellGo.transform.SetParent(fr.go.transform, false);
                        shellGo.AddComponent<MeshFilter>().sharedMesh = cell.mesh;
                        var smr = shellGo.AddComponent<MeshRenderer>();
                        smr.sharedMaterials = cell.mats;
                        if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                        crackMpb.Clear();
                        crackMpb.SetVector(PropFragHalf, new Vector4(cell.boundsHalf.x, cell.boundsHalf.y, cell.boundsHalf.z, 1f));
                        smr.SetPropertyBlock(crackMpb);

                        trackedFrags.Add(new TrackedFragVis
                        {
                            frag = fr,
                            lastPos = fr.P,
                            lastRot = fr.Q,
                            mesh = cell.mesh,
                            mats = cell.mats,
                            halfExt = cell.boundsHalf
                        });
                    }
                    else if (snap.isHiddenRoofProxy)
                    {
                        // U-353: Hidden pitched-roof proxies (g7uRoofK) must never show a fallback solid box for empty cells
                        if (fr.mr != null) fr.mr.enabled = false;
                    }
                    else if (fr.mr != null && blockMatByData.TryGetValue(fr.d, out var pMat) && pMat != null)
                    {
                        var fMat = GetFragMat(pMat);
                        fr.mr.sharedMaterial = fMat;
                        var fMf = fr.go.GetComponent<MeshFilter>();
                        if (fMf != null && fMf.sharedMesh != null)
                        {
                            trackedFrags.Add(new TrackedFragVis
                            {
                                frag = fr,
                                lastPos = fr.P,
                                lastRot = fr.Q,
                                mesh = fMf.sharedMesh,
                                mats = new[] { fMat },
                                halfExt = fr.half
                            });
                        }
                    }
                }
            }

            // 2. Detect evicted fragments (removed by Sim.FreeFragSlots -> RemoveFrag):
            //    U-329: keep grounded rubble in batched static pool (cap 250), let airborne fall to ground, dissolve if resting on live dynamic support
            float groundYNow = sim.L != null ? sim.L.groundY : 0f;
            for (int i = trackedFrags.Count - 1; i >= 0; i--)
            {
                var tf = trackedFrags[i];
                if (tf.frag == null || tf.frag.go == null || tf.frag.rb == null)
                {
                    HandleEvictedVisual(sim, tf.mesh, tf.mats, tf.lastPos, tf.lastRot, tf.lastVel, tf.lastAngVel, tf.halfExt, groundYNow);
                    trackedFrags.RemoveAt(i);
                }
                else
                {
                    tf.lastPos = tf.frag.P;
                    tf.lastRot = tf.frag.Q;
                    tf.lastVel = tf.frag.rb.linearVelocity;
                    tf.lastAngVel = tf.frag.rb.angularVelocity;
                }
            }

            // 3. Detect blocks removed over maxFrag (0 fragments spawned) and route through U-329 persistent rubble / ballistic landing
            if (failedBlockQueue.Count > 0)
            {
                liveFragDataScratch.Clear();
                if (sim.frags != null)
                {
                    for (int i = 0; i < sim.frags.Count; i++)
                    {
                        var f = sim.frags[i];
                        if (f != null && f.go != null && f.d != null) liveFragDataScratch.Add(f.d);
                    }
                }
                float now = Time.time;
                float gY = groundYNow;
                List<BlockData> toPrune = null;
                foreach (var kv in failedBlockQueue)
                {
                    var list = kv.Value;
                    for (int r = list.Count - 1; r >= 0; r--)
                    {
                        var rec = list[r];
                        if (rec.matchedFrags > 0 || rec.ghostSpawned)
                        {
                            if (now - rec.failTime > 0.5f) list.RemoveAt(r);
                            continue;
                        }
                        // U-353: Do not misclassify blocks whose fragments are still live in sim.frags (waiting on MaxSliceBuildsPerFrame deferral) as over-maxFrag ghosts
                        if (liveFragDataScratch.Contains(rec.data))
                            continue;
                        if (rec.member != null && rec.member.go == null && !rec.member.rubble)
                        {
                            rec.ghostSpawned = true;
                            if (blockShellSnaps.TryGetValue(rec.data, out var snap) && snap != null && !snap.isKeepOrBarrel)
                            {
                                SlicedCellResult wholeCell;
                                if (!wholeCellCache.TryGetValue(rec.data, out wholeCell))
                                {
                                    if (sliceBuildsThisFrame < MaxSliceBuildsPerFrame + 4)
                                    {
                                        var whole = BuildSlicedCellMeshes(snap, 1, 1, 1);
                                        if (whole != null && whole.Length > 0 && whole[0].valid)
                                        {
                                            wholeCell = whole[0];
                                            wholeCellCache[rec.data] = wholeCell;
                                        }
                                        sliceBuildsThisFrame++;
                                    }
                                }
                                if (wholeCell.valid && wholeCell.mesh != null)
                                    HandleEvictedVisual(sim, wholeCell.mesh, wholeCell.mats, rec.pos, rec.rot, rec.vel, rec.angVel, wholeCell.boundsHalf, gY);
                            }
                            list.RemoveAt(r);
                        }
                        else if (now - rec.failTime > 0.5f)
                        {
                            list.RemoveAt(r);
                        }
                    }
                    if (list.Count == 0) (toPrune ?? (toPrune = new List<BlockData>())).Add(kv.Key);
                }
                if (toPrune != null)
                    for (int p = 0; p < toPrune.Count; p++) failedBlockQueue.Remove(toPrune[p]);
            }

            // 4. Advance falling rubble, flush dirty static rubble batches & advance active dissolve ghosts
            if (fallingRubblePieces.Count > 0) UpdateFallingRubblePieces(sim);
            FlushDirtyStaticRubbleBatches(false);
            if (dissolveGhosts.Count > 0) UpdateDissolveGhosts();
        }

        // U-329: Persistent batched static rubble pool (visual-only, zero physics/colliders)
        static float WorldHalfY(Quaternion rot, Vector3 halfExt)
        {
            Vector3 ax = rot * Vector3.right;
            Vector3 ay = rot * Vector3.up;
            Vector3 az = rot * Vector3.forward;
            return Mathf.Abs(ax.y) * halfExt.x + Mathf.Abs(ay.y) * halfExt.y + Mathf.Abs(az.y) * halfExt.z;
        }

        void EnsureRubbleGrid(float groundY)
        {
            if (rubbleGridInit && Mathf.Abs(rubbleGridGroundY - groundY) < 0.01f) return;
            rubbleGridGroundY = groundY;
            rubbleGridInit = true;
            for (int i = 0; i < rubbleHeightGrid.Length; i++) rubbleHeightGrid[i] = groundY;
        }

        static int RubbleGridCoord(float w)
        {
            return Mathf.Clamp(Mathf.FloorToInt(w + RubbleGridHalf), 0, RubbleGridN - 1);
        }

        float GetStaticRubbleFloorY(float x, float z, float groundY)
        {
            EnsureRubbleGrid(groundY);
            int gx = RubbleGridCoord(x), gz = RubbleGridCoord(z);
            return Mathf.Clamp(rubbleHeightGrid[gz * RubbleGridN + gx], groundY, groundY + MaxRubblePileHeight);
        }

        void RecomputeRubbleHeightCell(int gx, int gz, float groundY)
        {
            float maxY = groundY;
            for (int i = 0; i < staticRubblePieces.Count; i++)
            {
                var p = staticRubblePieces[i];
                if (p.gx == gx && p.gz == gz && p.topY > maxY) maxY = p.topY;
            }
            rubbleHeightGrid[gz * RubbleGridN + gx] = Mathf.Clamp(maxY, groundY, groundY + MaxRubblePileHeight);
        }

        bool HasLiveDynamicSupportBelow(Sim sim, Vector3 pos, float bottomY, Vector3 halfExt, float groundY)
        {
            if (sim == null) return false;
            float rX = Mathf.Max(0.25f, halfExt.x * 0.72f);
            float rZ = Mathf.Max(0.25f, halfExt.z * 0.72f);
            if (sim.blocks != null)
            {
                for (int i = 0; i < sim.blocks.Count; i++)
                {
                    var b = sim.blocks[i];
                    if (b == null || b.go == null || b.dead || b.prop) continue;
                    float bHalfY = WorldHalfY(b.Q, b.half);
                    float bTop = b.P.y + bHalfY;
                    float bBot = b.P.y - bHalfY;
                    if (bTop < bottomY - 0.55f || bBot > bottomY + 0.45f) continue;
                    // Only treat non-rubble standing/structural blocks or high/moving rubble as dynamic support
                    bool isDynamicSupport = !b.rubble || bTop > groundY + 0.65f || (b.rb != null && b.rb.linearVelocity.sqrMagnitude > 0.25f);
                    if (!isDynamicSupport) continue;
                    float bRad = Mathf.Max(b.half.x, b.half.z) + 0.20f;
                    if (Mathf.Abs(pos.x - b.P.x) <= rX + bRad && Mathf.Abs(pos.z - b.P.z) <= rZ + bRad)
                        return true;
                }
            }
            if (sim.frags != null)
            {
                for (int i = 0; i < sim.frags.Count; i++)
                {
                    var f = sim.frags[i];
                    if (f == null || f.go == null || f.rb == null) continue;
                    float fHalfY = WorldHalfY(f.Q, f.half);
                    float fTop = f.P.y + fHalfY;
                    if (fTop <= groundY + 0.65f && f.rb.linearVelocity.sqrMagnitude <= 0.25f) continue;
                    if (fTop < bottomY - 0.45f || f.P.y - fHalfY > bottomY + 0.35f) continue;
                    float fRad = Mathf.Max(f.half.x, f.half.z) + 0.15f;
                    if (Mathf.Abs(pos.x - f.P.x) <= rX + fRad && Mathf.Abs(pos.z - f.P.z) <= rZ + fRad)
                        return true;
                }
            }
            return false;
        }

        bool IsInsideLiveStandingBlock(Sim sim, Vector3 pos, Vector3 halfExt)
        {
            if (sim == null || sim.blocks == null) return false;
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var b = sim.blocks[i];
                if (b == null || b.go == null || b.dead || b.rubble || b.prop || b.keep) continue;
                Vector3 loc = Quaternion.Inverse(b.Q) * (pos - b.P);
                if (Mathf.Abs(loc.x) < b.half.x + 0.08f && Mathf.Abs(loc.y) < b.half.y + 0.08f && Mathf.Abs(loc.z) < b.half.z + 0.08f)
                    return true;
            }
            return false;
        }

        // U-356: Full OBB footprint overlap check for detached roof/sail panels so wide chunks never bake piercing through standing pillars, upright detached columns, walls, or blue keep buildings
        bool OverlapsLiveStandingBlock(Sim sim, Vector3 pos, Quaternion rot, Vector3 halfExt, float groundY)
        {
            if (sim == null || sim.blocks == null) return false;
            for (int i = 0; i < sim.blocks.Count; i++)
            {
                var b = sim.blocks[i];
                if (b == null || b.go == null || b.dead || b.prop) continue;
                if (b.rubble && (b.P.y + WorldHalfY(b.Q, b.half)) < groundY + 1.8f) continue;
                Quaternion invBq = Quaternion.Inverse(b.Q);
                Vector3 loc = invBq * (pos - b.P);
                Quaternion relQ = invBq * rot;
                Vector3 ax = relQ * Vector3.right;
                Vector3 ay = relQ * Vector3.up;
                Vector3 az = relQ * Vector3.forward;
                float px = (Mathf.Abs(ax.x) * halfExt.x + Mathf.Abs(ay.x) * halfExt.y + Mathf.Abs(az.x) * halfExt.z) * 1.05f;
                float py = (Mathf.Abs(ax.y) * halfExt.x + Mathf.Abs(ay.y) * halfExt.y + Mathf.Abs(az.y) * halfExt.z) * 1.05f;
                float pz = (Mathf.Abs(ax.z) * halfExt.x + Mathf.Abs(ay.z) * halfExt.y + Mathf.Abs(az.z) * halfExt.z) * 1.05f;
                if (Mathf.Abs(loc.x) < b.half.x + px + 0.18f && Mathf.Abs(loc.y) < b.half.y + py + 0.18f && Mathf.Abs(loc.z) < b.half.z + pz + 0.18f)
                    return true;
            }
            return false;
        }

        Material ResolveStaticRubbleMaterial(Material srcMat, out Color32 bakeCol, out bool needsUvBake)
        {
            bakeCol = new Color32(255, 255, 255, 255);
            needsUvBake = false;
            if (srcMat == null) srcMat = matBase;
            if (srcMat == null) return null;
            if (srcMat.shader != null && srcMat.shader.name == "CityBlast/WindowGlass")
                return GetBakedUvWindowGlassMat(srcMat);
            bool hasVc = srcMat.HasProperty(PropUseVertColor) && srcMat.GetFloat(PropUseVertColor) > 0.5f;
            bool hasWorldUv = srcMat.HasProperty(PropUseWorldUV) && srcMat.GetFloat(PropUseWorldUV) > 0.5f;
            if (hasVc && !hasWorldUv) return srcMat;
            Color c = srcMat.HasProperty("_Color") ? srcMat.color : Color.white;
            bakeCol = ScaleRgb32(c, 1f, 255);
            needsUvBake = hasWorldUv;
            return GetVertColorFragMat(srcMat);
        }

        void HandleEvictedVisual(Sim sim, Mesh mesh, Material[] mats, Vector3 pos, Quaternion rot, Vector3 vel, Vector3 angVel, Vector3 halfExt, float groundY)
        {
            if (mesh == null || mats == null || mats.Length == 0) return;
            // U-329 follow-up: dissolve pieces flung outside the +-32 m height grid instead of baking at clamped edge height
            if (Mathf.Abs(pos.x) >= RubbleGridHalf || Mathf.Abs(pos.z) >= RubbleGridHalf)
            {
                SpawnDissolveGhost(mesh, mats, pos, rot, vel, angVel, vel.sqrMagnitude >= 1.5f, 0.48f, halfExt, groundY);
                return;
            }
            EnsureRubbleGrid(groundY);
            float halfY = WorldHalfY(rot, halfExt);
            float bottomY = pos.y - halfY;
            float staticFloor = GetStaticRubbleFloorY(pos.x, pos.z, groundY);
            float speedSq = vel.sqrMagnitude;

            // Case 1: Resting on ground directly (not inside an intact standing block)
            if (bottomY <= groundY + 0.40f && speedSq < 1.5f)
            {
                if (!IsInsideLiveStandingBlock(sim, pos, halfExt))
                {
                    if (bottomY < groundY - 0.12f) pos.y = groundY + halfY - 0.02f;
                    AddStaticRubblePiece(mesh, mats, pos, rot, halfExt, groundY);
                    return;
                }
                SpawnDissolveGhost(mesh, mats, pos, rot, Vector3.zero, Vector3.zero, false, 0.48f, halfExt, groundY);
                return;
            }

            // Case 2: Resting on already-baked static rubble heap with no live dynamic support beneath
            bool liveSupport = HasLiveDynamicSupportBelow(sim, pos, bottomY, halfExt, groundY);
            if (!liveSupport && bottomY <= staticFloor + 0.35f && speedSq < 1.5f)
            {
                if (!IsInsideLiveStandingBlock(sim, pos, halfExt))
                {
                    AddStaticRubblePiece(mesh, mats, pos, rot, halfExt, groundY);
                    return;
                }
                SpawnDissolveGhost(mesh, mats, pos, rot, Vector3.zero, Vector3.zero, false, 0.48f, halfExt, groundY);
                return;
            }

            // Case 3: Resting on a live dynamic/standing block -> dissolve smoothly so it can NEVER float later
            if (liveSupport && speedSq < 1.5f)
            {
                SpawnDissolveGhost(mesh, mats, pos, rot, Vector3.zero, Vector3.zero, false, 0.48f, halfExt, groundY);
                return;
            }

            // Case 4: Airborne / moving -> visual-only ballistic drop onto ground/rubble mound, then bake static
            if (fallingRubblePieces.Count < MaxFallingRubblePieces && bottomY > groundY - 0.6f && pos.y < groundY + 60f)
            {
                Vector3 clampedVel = vel;
                clampedVel.x *= 0.65f;
                clampedVel.z *= 0.65f;
                Vector2 hVel = new Vector2(clampedVel.x, clampedVel.z);
                if (hVel.magnitude > 5.5f) { hVel = hVel.normalized * 5.5f; clampedVel.x = hVel.x; clampedVel.z = hVel.y; }
                if (clampedVel.y > 3.2f) clampedVel.y = 3.2f;

                var go = new GameObject("rubble_fall");
                go.transform.SetPositionAndRotation(pos, rot);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterials = mats;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (crackMpb == null) crackMpb = new MaterialPropertyBlock();
                crackMpb.Clear();
                crackMpb.SetVector(PropFragHalf, new Vector4(halfExt.x, halfExt.y, halfExt.z, 1f));
                crackMpb.SetFloat(PropDissolve, 0f);
                mr.SetPropertyBlock(crackMpb);

                fallingRubblePieces.Add(new FallingRubblePiece
                {
                    go = go, mr = mr, mesh = mesh, mats = mats,
                    pos = pos, rot = rot, vel = clampedVel, angVel = angVel,
                    halfExt = halfExt, groundY = groundY, age = 0f, settleTimer = 0f, touchedGround = false
                });
                return;
            }

            SpawnDissolveGhost(mesh, mats, pos, rot, vel, angVel, true, 0.48f, halfExt, groundY);
        }

        void UpdateFallingRubblePieces(Sim sim)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            for (int i = fallingRubblePieces.Count - 1; i >= 0; i--)
            {
                var p = fallingRubblePieces[i];
                if (p == null || p.go == null) { fallingRubblePieces.RemoveAt(i); continue; }
                p.age += dt;
                if (p.age > 5.5f)
                {
                    Destroy(p.go);
                    fallingRubblePieces.RemoveAt(i);
                    continue;
                }

                p.vel.y -= 9.81f * (p.gravScale > 0f ? p.gravScale : 1f) * dt;
                p.pos += p.vel * dt;
                if (p.angVel.sqrMagnitude > 1e-4f)
                    p.rot = Quaternion.AngleAxis(p.angVel.magnitude * Mathf.Rad2Deg * dt, p.angVel.normalized) * p.rot;

                float halfY = WorldHalfY(p.rot, p.halfExt);
                float floorY = GetStaticRubbleFloorY(p.pos.x, p.pos.z, p.groundY);
                if (p.fromSharedDecor) floorY = Mathf.Min(floorY, p.groundY + 0.42f);
                float targetCenterY = floorY + halfY - 0.02f;

                if (p.pos.y <= targetCenterY)
                {
                    p.pos.y = targetCenterY;
                    p.touchedGround = true;
                    p.vel.x *= Mathf.Pow(0.06f, dt);
                    p.vel.z *= Mathf.Pow(0.06f, dt);
                    p.vel.y = 0f;
                    p.angVel *= Mathf.Pow(0.03f, dt);
                    // Gently flatten resting orientation toward nearest upright face so pieces never balance on sharp tips;
                    // for thin roof/slab sheets (U-356), settle flat on thinnest axis so roof panels lie naturally on rubble instead of standing like walls.
                    Vector3 upLoc = Quaternion.Inverse(p.rot) * Vector3.up;
                    Vector3 snapLoc;
                    if (p.settleFlatThinAxis)
                    {
                        if (p.halfExt.x <= p.halfExt.y && p.halfExt.x <= p.halfExt.z)
                            snapLoc = new Vector3(upLoc.x >= 0f ? 1f : -1f, 0f, 0f);
                        else if (p.halfExt.y <= p.halfExt.x && p.halfExt.y <= p.halfExt.z)
                            snapLoc = new Vector3(0f, upLoc.y >= 0f ? 1f : -1f, 0f);
                        else
                            snapLoc = new Vector3(0f, 0f, upLoc.z >= 0f ? 1f : -1f);
                    }
                    else
                    {
                        snapLoc = Mathf.Abs(upLoc.y) >= Mathf.Abs(upLoc.x) && Mathf.Abs(upLoc.y) >= Mathf.Abs(upLoc.z)
                            ? new Vector3(0f, upLoc.y >= 0f ? 1f : -1f, 0f)
                            : (Mathf.Abs(upLoc.x) >= Mathf.Abs(upLoc.z) ? new Vector3(upLoc.x >= 0f ? 1f : -1f, 0f, 0f) : new Vector3(0f, 0f, upLoc.z >= 0f ? 1f : -1f));
                    }
                    Quaternion flatRot = Quaternion.FromToRotation(p.rot * snapLoc, Vector3.up) * p.rot;
                    p.rot = Quaternion.Slerp(p.rot, flatRot, Mathf.Clamp01(dt * (p.settleFlatThinAxis ? 14f : 10f)));
                    p.pos.y = floorY + WorldHalfY(p.rot, p.halfExt) - 0.02f;
                    p.settleTimer += dt;
                }

                p.go.transform.SetPositionAndRotation(p.pos, p.rot);

                if (p.touchedGround && p.fromSharedDecor && sim != null && OverlapsLiveStandingBlock(sim, p.pos, p.rot, p.halfExt, p.groundY))
                {
                    Destroy(p.go);
                    fallingRubblePieces.RemoveAt(i);
                    SpawnDissolveGhost(p.mesh, p.mats, p.pos, p.rot, Vector3.zero, Vector3.zero, false, 0.30f, p.halfExt, p.groundY);
                    continue;
                }

                if (p.touchedGround && (p.settleTimer >= 0.24f || (p.vel.sqrMagnitude < 0.05f && p.settleTimer >= 0.10f)))
                {
                    Destroy(p.go);
                    fallingRubblePieces.RemoveAt(i);
                    bool outOfGrid = Mathf.Abs(p.pos.x) >= RubbleGridHalf || Mathf.Abs(p.pos.z) >= RubbleGridHalf;
                    bool hitsStanding = sim != null && (p.fromSharedDecor
                        ? OverlapsLiveStandingBlock(sim, p.pos, p.rot, p.halfExt, p.groundY)
                        : IsInsideLiveStandingBlock(sim, p.pos, p.halfExt));
                    if (outOfGrid || hitsStanding)
                        SpawnDissolveGhost(p.mesh, p.mats, p.pos, p.rot, Vector3.zero, Vector3.zero, false, 0.42f, p.halfExt, p.groundY);
                    else
                        AddStaticRubblePiece(p.mesh, p.mats, p.pos, p.rot, p.halfExt, p.groundY);
                }
            }
        }

        void AddStaticRubblePiece(Mesh mesh, Material[] mats, Vector3 pos, Quaternion rot, Vector3 halfExt, float groundY)
        {
            if (mesh == null || mats == null || mats.Length == 0) return;
            if (Mathf.Abs(pos.x) >= RubbleGridHalf || Mathf.Abs(pos.z) >= RubbleGridHalf)
            {
                SpawnDissolveGhost(mesh, mats, pos, rot, Vector3.zero, Vector3.zero, false, 0.45f, halfExt, groundY);
                return;
            }
            EnsureRubbleGrid(groundY);

            // FIFO eviction at cap (250): dissolve oldest piece smoothly
            if (staticRubblePieces.Count >= MaxStaticRubblePieces)
            {
                var old = staticRubblePieces[0];
                staticRubblePieces.RemoveAt(0);
                if (old.resolvedMats != null)
                {
                    for (int m = 0; m < old.resolvedMats.Length; m++)
                        if (old.resolvedMats[m] != null && staticRubbleBatches.TryGetValue(old.resolvedMats[m], out var ob))
                            ob.dirty = true;
                }
                RecomputeRubbleHeightCell(old.gx, old.gz, old.groundY);
                SpawnDissolveGhost(old.mesh, old.mats, old.pos, old.rot, Vector3.zero, Vector3.zero, false, 0.45f, old.halfExt, old.groundY);
            }

            int subCount = Mathf.Min(mesh.subMeshCount, mats.Length);
            var resMats = new Material[subCount];
            var bakeCols = new Color32[subCount];
            var needsUv = new bool[subCount];
            for (int s = 0; s < subCount; s++)
            {
                resMats[s] = ResolveStaticRubbleMaterial(mats[s], out bakeCols[s], out needsUv[s]);
                if (resMats[s] == null) continue;
                if (!staticRubbleBatches.TryGetValue(resMats[s], out var batch))
                {
                    batch = new StaticRubbleBatch { mat = resMats[s], dirty = true };
                    staticRubbleBatches[resMats[s]] = batch;
                }
                batch.dirty = true;
            }

            float halfY = WorldHalfY(rot, halfExt);
            int gx = RubbleGridCoord(pos.x), gz = RubbleGridCoord(pos.z);
            float topY = Mathf.Min(groundY + MaxRubblePileHeight, pos.y + halfY * 0.55f);
            int cellIdx = gz * RubbleGridN + gx;
            if (topY > rubbleHeightGrid[cellIdx]) rubbleHeightGrid[cellIdx] = topY;

            staticRubblePieces.Add(new StaticRubblePiece
            {
                mesh = mesh, mats = mats, resolvedMats = resMats, bakeCols = bakeCols, needsUvBake = needsUv,
                pos = pos, rot = rot, halfExt = halfExt, groundY = groundY, gx = gx, gz = gz, topY = topY
            });
        }

        void FlushDirtyStaticRubbleBatches(bool force)
        {
            if (staticRubbleBatches.Count == 0) return;
            bool anyDirty = false;
            foreach (var kv in staticRubbleBatches) if (kv.Value != null && kv.Value.dirty) { anyDirty = true; break; }
            if (!anyDirty) return;
            float now = Time.time;
            if (!force && now - lastRubbleRebuildTime < 0.14f) return;
            lastRubbleRebuildTime = now;

            if (staticRubbleRoot == null) staticRubbleRoot = new GameObject("StaticRubbleBatches");

            foreach (var kv in staticRubbleBatches)
            {
                var batch = kv.Value;
                if (batch == null || !batch.dirty) continue;
                batch.dirty = false;

                rubbleBuildPos.Clear();
                rubbleBuildNrm.Clear();
                rubbleBuildUv.Clear();
                rubbleBuildCol.Clear();
                rubbleBuildTri.Clear();

                for (int pi = 0; pi < staticRubblePieces.Count; pi++)
                {
                    var p = staticRubblePieces[pi];
                    if (p == null || p.mesh == null || p.resolvedMats == null) continue;
                    bool usesMat = false;
                    for (int s = 0; s < p.resolvedMats.Length; s++) if (p.resolvedMats[s] == batch.mat) { usesMat = true; break; }
                    if (!usesMat) continue;

                    if (!rubbleMeshCache.TryGetValue(p.mesh, out var cm))
                    {
                        int smc = p.mesh.subMeshCount;
                        cm = new CachedRubbleMesh
                        {
                            verts = p.mesh.vertices,
                            norms = p.mesh.normals,
                            uvs = p.mesh.uv,
                            cols = p.mesh.colors32,
                            subTris = new int[smc][]
                        };
                        for (int s = 0; s < smc; s++) cm.subTris[s] = p.mesh.GetTriangles(s);
                        rubbleMeshCache[p.mesh] = cm;
                    }
                    var srcV = cm.verts;
                    var srcN = cm.norms;
                    var srcUv = cm.uvs;
                    var srcC = cm.cols;
                    bool hasN = srcN != null && srcN.Length == srcV.Length;
                    bool hasUv = srcUv != null && srcUv.Length == srcV.Length;
                    bool hasC = srcC != null && srcC.Length == srcV.Length;

                    if (p.resolvedMats.Length == 1 && cm.subTris.Length >= 1 && p.resolvedMats[0] == batch.mat)
                    {
                        // Fast indexed path (zero vertex duplication): copy piece vertices once, append offset indices
                        var tris = cm.subTris[0];
                        if (tris == null || tris.Length == 0) continue;
                        int baseV = rubbleBuildPos.Count;
                        Color32 bCol = p.bakeCols[0];
                        bool tintC = bCol.r != 255 || bCol.g != 255 || bCol.b != 255;
                        bool bakeWorldUv = p.needsUvBake[0] || !hasUv;
                        for (int vi = 0; vi < srcV.Length; vi++)
                        {
                            Vector3 lv = srcV[vi];
                            Vector3 ln = hasN ? srcN[vi] : Vector3.up;
                            rubbleBuildPos.Add(p.pos + p.rot * lv);
                            rubbleBuildNrm.Add(p.rot * ln);
                            if (!bakeWorldUv)
                            {
                                rubbleBuildUv.Add(srcUv[vi]);
                            }
                            else
                            {
                                Vector3 an = new Vector3(Mathf.Abs(ln.x), Mathf.Abs(ln.y), Mathf.Abs(ln.z));
                                rubbleBuildUv.Add((an.y >= an.x && an.y >= an.z) ? new Vector2((lv.x + p.halfExt.x) / 3.2f, (lv.z + p.halfExt.z) / 3.2f)
                                   : (an.x >= an.z) ? new Vector2((lv.z + p.halfExt.z) / 3.2f, (lv.y + p.halfExt.y) / 3.2f)
                                   : new Vector2((lv.x + p.halfExt.x) / 3.2f, (lv.y + p.halfExt.y) / 3.2f));
                            }
                            Color32 vc = hasC ? srcC[vi] : bCol;
                            if (hasC && tintC)
                                vc = new Color32((byte)((vc.r * bCol.r) / 255), (byte)((vc.g * bCol.g) / 255), (byte)((vc.b * bCol.b) / 255), vc.a);
                            rubbleBuildCol.Add(vc);
                        }
                        for (int ti = 0; ti < tris.Length; ti++) rubbleBuildTri.Add(baseV + tris[ti]);
                        continue;
                    }

                    for (int s = 0; s < p.resolvedMats.Length && s < cm.subTris.Length; s++)
                    {
                        if (p.resolvedMats[s] != batch.mat) continue;
                        var tris = cm.subTris[s];
                        if (tris == null || tris.Length == 0) continue;

                        Color32 bCol = p.bakeCols[s];
                        bool tintC = bCol.r != 255 || bCol.g != 255 || bCol.b != 255;
                        bool bakeWorldUv = p.needsUvBake[s] || !hasUv;
                        for (int ti = 0; ti < tris.Length; ti++)
                        {
                            int vi = tris[ti];
                            Vector3 lv = srcV[vi];
                            Vector3 ln = hasN ? srcN[vi] : Vector3.up;
                            Vector3 wv = p.pos + p.rot * lv;
                            Vector3 wn = p.rot * ln;
                            Vector2 uv;
                            if (!bakeWorldUv)
                            {
                                uv = srcUv[vi];
                            }
                            else
                            {
                                Vector3 an = new Vector3(Mathf.Abs(ln.x), Mathf.Abs(ln.y), Mathf.Abs(ln.z));
                                uv = (an.y >= an.x && an.y >= an.z) ? new Vector2((lv.x + p.halfExt.x) / 3.2f, (lv.z + p.halfExt.z) / 3.2f)
                                   : (an.x >= an.z) ? new Vector2((lv.z + p.halfExt.z) / 3.2f, (lv.y + p.halfExt.y) / 3.2f)
                                   : new Vector2((lv.x + p.halfExt.x) / 3.2f, (lv.y + p.halfExt.y) / 3.2f);
                            }
                            Color32 vc = hasC ? srcC[vi] : bCol;
                            if (hasC && tintC)
                                vc = new Color32((byte)((vc.r * bCol.r) / 255), (byte)((vc.g * bCol.g) / 255), (byte)((vc.b * bCol.b) / 255), vc.a);

                            rubbleBuildTri.Add(rubbleBuildPos.Count);
                            rubbleBuildPos.Add(wv);
                            rubbleBuildNrm.Add(wn);
                            rubbleBuildUv.Add(uv);
                            rubbleBuildCol.Add(vc);
                        }
                    }
                }

                if (rubbleBuildTri.Count == 0)
                {
                    if (batch.mr != null) batch.mr.enabled = false;
                    continue;
                }

                if (batch.go == null)
                {
                    batch.go = new GameObject("rubble_batch");
                    batch.go.transform.SetParent(staticRubbleRoot.transform, false);
                    batch.mf = batch.go.AddComponent<MeshFilter>();
                    batch.mr = batch.go.AddComponent<MeshRenderer>();
                    batch.mr.sharedMaterial = batch.mat;
                    batch.mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    batch.mr.receiveShadows = true;
                    var mpb = new MaterialPropertyBlock();
                    // U-329: Large _FragHalf keeps blockMask=1 & ground AO intact while suppressing world-space edgeCrease artifacts
                    mpb.SetVector(PropFragHalf, new Vector4(30f, 30f, 30f, 1f));
                    mpb.SetFloat(PropDissolve, 0f);
                    batch.mr.SetPropertyBlock(mpb);
                }
                if (batch.combinedMesh == null)
                {
                    batch.combinedMesh = new Mesh { name = "rubble_batch_mesh" };
                    batch.combinedMesh.MarkDynamic();
                }
                batch.combinedMesh.Clear();
                batch.combinedMesh.indexFormat = rubbleBuildPos.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                batch.combinedMesh.SetVertices(rubbleBuildPos);
                batch.combinedMesh.SetNormals(rubbleBuildNrm);
                batch.combinedMesh.SetUVs(0, rubbleBuildUv);
                batch.combinedMesh.SetColors(rubbleBuildCol);
                batch.combinedMesh.SetTriangles(rubbleBuildTri, 0, true);
                batch.mf.sharedMesh = batch.combinedMesh;
                batch.mr.enabled = true;
            }
        }

        void SpawnDissolveGhost(Mesh mesh, Material[] mats, Vector3 pos, Quaternion rot, Vector3 vel, Vector3 angVel, bool ballistic, float duration, Vector3 halfExt, float groundY)
        {
            if (mesh == null || mats == null || mats.Length == 0 || dissolveGhosts.Count >= MaxDissolveGhosts) return;
            var go = new GameObject("frag_dissolve");
            go.transform.SetPositionAndRotation(pos, rot);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = mats;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var mpb = new MaterialPropertyBlock();
            mpb.SetVector(PropFragHalf, new Vector4(halfExt.x, halfExt.y, halfExt.z, 1f));
            mpb.SetFloat(PropDissolve, 0f);
            mr.SetPropertyBlock(mpb);
            dissolveGhosts.Add(new DissolveGhost
            {
                go = go, mr = mr, mpb = mpb,
                pos = pos, rot = rot, vel = vel, angVel = angVel,
                age = 0f, duration = Mathf.Max(0.42f, duration),
                ballistic = ballistic, groundY = groundY, halfExt = halfExt
            });
        }

        void UpdateDissolveGhosts()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            for (int i = dissolveGhosts.Count - 1; i >= 0; i--)
            {
                var g = dissolveGhosts[i];
                g.age += dt;
                if (g.go == null || g.mr == null || g.age >= g.duration)
                {
                    if (g.go != null) Destroy(g.go);
                    dissolveGhosts.RemoveAt(i);
                    continue;
                }
                float t = Mathf.Clamp01(g.age / g.duration);
                if (g.ballistic)
                {
                    g.vel.y -= 9.81f * dt;
                    g.pos += g.vel * dt;
                    float floorY = g.groundY + Mathf.Min(g.halfExt.y, 0.35f);
                    if (g.pos.y < floorY) { g.pos.y = floorY; g.vel *= 0.45f; g.vel.y = 0f; g.angVel *= 0.6f; }
                    if (g.angVel.sqrMagnitude > 1e-4f)
                        g.rot = Quaternion.AngleAxis(g.angVel.magnitude * Mathf.Rad2Deg * dt, g.angVel.normalized) * g.rot;
                    g.go.transform.SetPositionAndRotation(g.pos, g.rot);
                }
                else
                {
                    g.pos.y -= dt * 0.12f;
                    g.go.transform.position = g.pos;
                }
                float sc = t > 0.65f ? Mathf.Lerp(1f, 0.86f, (t - 0.65f) / 0.35f) : 1f;
                g.go.transform.localScale = new Vector3(sc, sc, sc);
                g.mpb.SetFloat(PropDissolve, t * t);
                g.mr.SetPropertyBlock(g.mpb);
            }
        }

        // Emit one oriented quad as 2 triangles with exact parent-space 3.2 m UVs (or normalized [0..1] pane UVs for WindowGlass)
        static void EmitBoxFace(
            List<SliceTri> dst, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            Vector3 normal, Vector3 parentHalf, Color32 col, bool isCap, bool normalizedPaneUv = false)
        {
            const float tile = 3.2f;
            Vector3 an = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
            Vector2 UvOf(Vector3 p)
            {
                if (normalizedPaneUv)
                {
                    float sx = Mathf.Max(1e-4f, parentHalf.x * 2f);
                    float sy = Mathf.Max(1e-4f, parentHalf.y * 2f);
                    float sz = Mathf.Max(1e-4f, parentHalf.z * 2f);
                    if (an.y >= an.x && an.y >= an.z) return new Vector2(Mathf.Clamp01((p.x + parentHalf.x) / sx), Mathf.Clamp01((p.z + parentHalf.z) / sz));
                    if (an.x >= an.z) return new Vector2(Mathf.Clamp01((p.z + parentHalf.z) / sz), Mathf.Clamp01((p.y + parentHalf.y) / sy));
                    return new Vector2(Mathf.Clamp01((p.x + parentHalf.x) / sx), Mathf.Clamp01((p.y + parentHalf.y) / sy));
                }
                if (an.y >= an.x && an.y >= an.z) return new Vector2((p.x + parentHalf.x) / tile, (p.z + parentHalf.z) / tile);
                if (an.x >= an.z) return new Vector2((p.z + parentHalf.z) / tile, (p.y + parentHalf.y) / tile);
                return new Vector2((p.x + parentHalf.x) / tile, (p.y + parentHalf.y) / tile);
            }
            var v0 = new SliceVert { p = p0, n = normal, uv = UvOf(p0) };
            var v1 = new SliceVert { p = p1, n = normal, uv = UvOf(p1) };
            var v2 = new SliceVert { p = p2, n = normal, uv = UvOf(p2) };
            var v3 = new SliceVert { p = p3, n = normal, uv = UvOf(p3) };
            // Ensure Unity clockwise front-face winding matches outward normal
            if (Vector3.Dot(Vector3.Cross(p1 - p0, p2 - p0), normal) >= 0f)
            {
                dst.Add(new SliceTri { a = v0, b = v1, c = v2, col = col, isCap = isCap });
                dst.Add(new SliceTri { a = v0, b = v2, c = v3, col = col, isCap = isCap });
            }
            else
            {
                dst.Add(new SliceTri { a = v0, b = v2, c = v1, col = col, isCap = isCap });
                dst.Add(new SliceTri { a = v0, b = v3, c = v2, col = col, isCap = isCap });
            }
        }

        // Build full-cell visual box (with stepped brick-course teeth along internal vertical cuts when brick-textured)
        static void EmitCellCoreBox(
            List<SliceTri> dst, Vector3 bMin, Vector3 bMax, Vector3 parentHalf,
            bool cutNX, bool cutPX, bool cutNY, bool cutPY, bool cutNZ, bool cutPZ,
            Color32 extCol, Color32 capCol, bool brickTeeth, bool normalizedPaneUv = false)
        {
            float sx = bMax.x - bMin.x, sy = bMax.y - bMin.y, sz = bMax.z - bMin.z;
            if (sx < 1e-3f || sy < 1e-3f || sz < 1e-3f) return;

            bool stepX = brickTeeth && (cutNX || cutPX) && sy >= 0.65f && sx >= 0.35f;
            bool stepZ = brickTeeth && !stepX && (cutNZ || cutPZ) && sy >= 0.65f && sz >= 0.35f;
            int courses = (stepX || stepZ) ? Mathf.Clamp(Mathf.RoundToInt(sy / 0.40f), 2, 6) : 1;
            float toothX = stepX ? Mathf.Min(0.065f, sx * 0.12f) : 0f;
            float toothZ = stepZ ? Mathf.Min(0.065f, sz * 0.12f) : 0f;

            for (int r = 0; r < courses; r++)
            {
                float y0 = Mathf.Lerp(bMin.y, bMax.y, r / (float)courses);
                float y1 = Mathf.Lerp(bMin.y, bMax.y, (r + 1) / (float)courses);
                float odd = (r & 1) == 1 ? 1f : -1f;
                float x0 = bMin.x + (cutNX ? odd * toothX : 0f);
                float x1 = bMax.x + (cutPX ? odd * toothX : 0f);
                float z0 = bMin.z + (cutNZ ? odd * toothZ : 0f);
                float z1 = bMax.z + (cutPZ ? odd * toothZ : 0f);

                Vector3 p000 = new Vector3(x0, y0, z0), p100 = new Vector3(x1, y0, z0);
                Vector3 p110 = new Vector3(x1, y1, z0), p010 = new Vector3(x0, y1, z0);
                Vector3 p001 = new Vector3(x0, y0, z1), p101 = new Vector3(x1, y0, z1);
                Vector3 p111 = new Vector3(x1, y1, z1), p011 = new Vector3(x0, y1, z1);

                EmitBoxFace(dst, p000, p010, p110, p100, Vector3.back,    parentHalf, cutNZ ? capCol : extCol, cutNZ, normalizedPaneUv);
                EmitBoxFace(dst, p101, p111, p011, p001, Vector3.forward, parentHalf, cutPZ ? capCol : extCol, cutPZ, normalizedPaneUv);
                EmitBoxFace(dst, p001, p011, p010, p000, Vector3.left,    parentHalf, cutNX ? capCol : extCol, cutNX, normalizedPaneUv);
                EmitBoxFace(dst, p100, p110, p111, p101, Vector3.right,   parentHalf, cutPX ? capCol : extCol, cutPX, normalizedPaneUv);

                if (r == 0)
                    EmitBoxFace(dst, p001, p000, p100, p101, Vector3.down, parentHalf, cutNY ? capCol : extCol, cutNY, normalizedPaneUv);
                else if (stepX || stepZ)
                {
                    // Cap horizontal brick step ledge between courses
                    EmitBoxFace(dst, p001, p000, p100, p101, Vector3.down, parentHalf, capCol, true, normalizedPaneUv);
                }
                if (r == courses - 1)
                    EmitBoxFace(dst, p010, p011, p111, p110, Vector3.up, parentHalf, cutPY ? capCol : extCol, cutPY, normalizedPaneUv);
                else if (stepX || stepZ)
                {
                    EmitBoxFace(dst, p010, p011, p111, p110, Vector3.up, parentHalf, capCol, true, normalizedPaneUv);
                }
            }
        }

        SlicedCellResult[] BuildSlicedCellMeshes(BlockShellSnap snap, int nx, int ny, int nz)
        {
            int total = nx * ny * nz;
            var results = new SlicedCellResult[total];
            Vector3 H = snap.half;
            Vector3 ch = new Vector3(H.x / nx, H.y / ny, H.z / nz);
            float fullCellVol = Mathf.Max(1e-4f, 8f * ch.x * ch.y * ch.z);

            // Pre-extract all enabled kd pieces once in parent-block space + compute per-piece bounds for outer-envelope clipping
            var pieceTrisList = new List<List<SliceTri>>(snap.pieces.Count);
            var pieceMats = new List<Material>(snap.pieces.Count);
            var pieceCapCols = new List<Color32>(snap.pieces.Count);
            var pieceIsGlass = new List<bool>(snap.pieces.Count);
            var pieceIsCurved = new List<bool>(snap.pieces.Count);
            var pieceSkinnyPole = new List<bool>(snap.pieces.Count);
            var pieceMins = new List<Vector3>(snap.pieces.Count);
            var pieceMaxs = new List<Vector3>(snap.pieces.Count);

            for (int p = 0; p < snap.pieces.Count; p++)
            {
                var sp = snap.pieces[p];
                if (sp.mesh == null || sp.mat == null) continue;
                // Skip decor hidden before failure (e.g., U-194 Sim.CheckSharedDecor)
                if (sp.sourceMr != null && !sp.sourceMr.enabled) continue;
                var list = new List<SliceTri>(sp.mesh.triangles.Length / 3 + 4);
                bool preserveZeroUv = !sp.hasBakedUv && !sp.isGlass && !sp.usesWorldUv && sp.mat.mainTexture != null;
                ExtractTriangles(sp.mesh, sp.localToBlock, sp.lossyScale, sp.isCurved, sp.hasBakedUv, sp.isVertColor, sp.color, list, sp.isGlass, preserveZeroUv);
                if (list.Count == 0) continue;
                Vector3 pMin = new Vector3(1e9f, 1e9f, 1e9f), pMax = new Vector3(-1e9f, -1e9f, -1e9f);
                for (int t = 0; t < list.Count; t++)
                {
                    var tr = list[t];
                    pMin = Vector3.Min(pMin, Vector3.Min(tr.a.p, Vector3.Min(tr.b.p, tr.c.p)));
                    pMax = Vector3.Max(pMax, Vector3.Max(tr.a.p, Vector3.Max(tr.b.p, tr.c.p)));
                }
                Vector3 pSz = pMax - pMin;
                bool isSkinnyPole = Mathf.Min(pSz.x, pSz.z) < 1.15f && pSz.y > H.y * 2.4f;
                pieceTrisList.Add(list);
                pieceMats.Add(sp.isGlass ? GetBakedUvWindowGlassMat(sp.mat) : GetVertColorFragMat(sp.mat, sp.isFlatSlab));
                pieceCapCols.Add(ScaleRgb32(sp.color, 0.935f, 128));
                pieceIsGlass.Add(sp.isGlass);
                pieceIsCurved.Add(sp.isCurved);
                pieceSkinnyPole.Add(isSkinnyPole);
                pieceMins.Add(pMin);
                pieceMaxs.Add(pMax);
            }

            // U-353: Hidden pitched-roof proxies (g7uRoofK in L10/L44) carry diagonal roof slopes extending ~1.9 m below H.y across stacked roof layers
            float outerPadX = snap.isHiddenRoofProxy ? Mathf.Clamp(H.x * 0.75f, 0.60f, 2.20f) : Mathf.Clamp(H.x * 0.55f, 0.45f, 1.85f);
            float outerPadZ = snap.isHiddenRoofProxy ? Mathf.Clamp(H.z * 0.75f, 0.60f, 2.20f) : Mathf.Clamp(H.z * 0.55f, 0.45f, 1.85f);
            float outerPadYMin = snap.isHiddenRoofProxy ? Mathf.Min(3.5f, Mathf.Max(2.2f, H.y * 3.8f)) : Mathf.Clamp(H.y * 0.35f, 0.30f, 1.00f);
            float outerPadYMaxRoof = Mathf.Min(5.0f, Mathf.Max(1.60f, H.y * 1.50f));

            var bufA = new List<SliceTri>(64);
            var bufB = new List<SliceTri>(64);
            var buckets = new Dictionary<Material, List<SliceTri>>(4);
            var planes = new List<KeyValuePair<Vector3, float>>(8);

            bool coreIsGlass = snap.coreMat != null && snap.coreMat.shader != null && snap.coreMat.shader.name == "CityBlast/WindowGlass";
            Material coreVcMat = snap.coreMat != null ? GetVertColorFragMat(snap.coreMat) : null;
            bool coreBrick = snap.coreMat != null && snap.coreMat.mainTexture != null && snap.coreMat.mainTexture.name == "tx-brick";
            Color32 coreExtCol = ScaleRgb32(snap.coreColor, 1f, 255);
            Color32 coreCapCol = ScaleRgb32(snap.coreColor, 0.935f, 128);

            bool backIsGlass = snap.backingMat != null && snap.backingMat.shader != null && snap.backingMat.shader.name == "CityBlast/WindowGlass";
            Material backVcMat = snap.backingMat != null ? GetVertColorFragMat(snap.backingMat) : coreVcMat;
            bool backBrick = snap.backingMat != null && snap.backingMat.mainTexture != null && snap.backingMat.mainTexture.name == "tx-brick";
            Color32 backCapCol = ScaleRgb32(snap.backingColor, 0.940f, 128);

            for (int cx = 0; cx < nx; cx++)
            for (int cy = 0; cy < ny; cy++)
            for (int cz = 0; cz < nz; cz++)
            {
                int idx = (cx * ny + cy) * nz + cz;
                Vector3 cellO = new Vector3(
                    -H.x + ch.x * (2 * cx + 1),
                    -H.y + ch.y * (2 * cy + 1),
                    -H.z + ch.z * (2 * cz + 1));

                bool cutNX = cx > 0, cutPX = cx < nx - 1;
                bool cutNY = cy > 0, cutPY = cy < ny - 1;
                bool cutNZ = cz > 0, cutPZ = cz < nz - 1;

                planes.Clear();
                if (cutNX) planes.Add(new KeyValuePair<Vector3, float>(Vector3.right,   cellO.x - ch.x));
                if (cutPX) planes.Add(new KeyValuePair<Vector3, float>(Vector3.left,   -(cellO.x + ch.x)));
                if (cutNY) planes.Add(new KeyValuePair<Vector3, float>(Vector3.up,      cellO.y - ch.y));
                if (cutPY) planes.Add(new KeyValuePair<Vector3, float>(Vector3.down,   -(cellO.y + ch.y)));
                if (cutNZ) planes.Add(new KeyValuePair<Vector3, float>(Vector3.forward, cellO.z - ch.z));
                if (cutPZ) planes.Add(new KeyValuePair<Vector3, float>(Vector3.back,   -(cellO.z + ch.z)));

                buckets.Clear();

                // (1) Visible core box at full visual cell size (>= 0.95 of cell, exact outer faces at +-H)
                if (snap.coreVisible && coreVcMat != null)
                {
                    float ix = H.x < 0.13f ? 0f : ch.x * 0.025f;
                    float iy = H.y < 0.13f ? 0f : ch.y * 0.025f;
                    float iz = H.z < 0.13f ? 0f : ch.z * 0.025f;
                    Vector3 bMin = new Vector3(cellO.x - ch.x + (cutNX ? ix : 0f), cellO.y - ch.y + (cutNY ? iy : 0f), cellO.z - ch.z + (cutNZ ? iz : 0f));
                    Vector3 bMax = new Vector3(cellO.x + ch.x - (cutPX ? ix : 0f), cellO.y + ch.y - (cutPY ? iy : 0f), cellO.z + ch.z - (cutPZ ? iz : 0f));
                    if (!buckets.TryGetValue(coreVcMat, out var bl)) { bl = new List<SliceTri>(32); buckets[coreVcMat] = bl; }
                    EmitCellCoreBox(bl, bMin, bMax, H, cutNX, cutPX, cutNY, cutPY, cutNZ, cutPZ, coreExtCol, coreCapCol, coreBrick, coreIsGlass);
                }

                // (2) Slice every kd shell piece against internal split planes + generous outer envelope
                // (preserves curved walls/arches/windows/roof domes while cleanly clipping oversized multi-storey poles/beams/canopies like L05 29m chutes & L51 27m awnings)
                Vector3 kdMin = new Vector3(1e9f, 1e9f, 1e9f), kdMax = new Vector3(-1e9f, -1e9f, -1e9f);
                int kdTriTotal = 0;
                float kdPieceVolSum = 0f;
                bool hasVolumetricCurved = false;

                for (int p = 0; p < pieceTrisList.Count; p++)
                {
                    Vector3 pmMin = pieceMins[p], pmMax = pieceMaxs[p];
                    // Fast AABB reject: skip pieces completely outside this cell's internal split planes
                    if (cutNX && pmMax.x < cellO.x - ch.x) continue;
                    if (cutPX && pmMin.x > cellO.x + ch.x) continue;
                    if (cutNY && pmMax.y < cellO.y - ch.y) continue;
                    if (cutPY && pmMin.y > cellO.y + ch.y) continue;
                    if (cutNZ && pmMax.z < cellO.z - ch.z) continue;
                    if (cutPZ && pmMin.z > cellO.z + ch.z) continue;

                    bufA.Clear();
                    bufA.AddRange(pieceTrisList[p]);
                    bool isGlass = pieceIsGlass[p];
                    Color32 capC = pieceCapCols[p];
                    for (int pl = 0; pl < planes.Count && bufA.Count > 0; pl++)
                    {
                        ClipTrianglesByPlane(bufA, bufB, planes[pl].Key, planes[pl].Value, !isGlass, capC);
                        var sw = bufA; bufA = bufB; bufB = sw;
                    }
                    // Only clip outer faces when piece AABB actually exceeds the outer envelope (skips 95% of normal pieces at 0 cost)
                    float limX = H.x + outerPadX, limZ = H.z + outerPadZ, limYMin = H.y + outerPadYMin;
                    float limYMax = pieceSkinnyPole[p] ? (H.y + 0.35f) : (H.y + outerPadYMaxRoof);
                    if (!cutNX && pmMin.x < -limX && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.right, -limX, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (!cutPX && pmMax.x >  limX && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.left,  -limX, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (!cutNZ && pmMin.z < -limZ && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.forward, -limZ, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (!cutPZ && pmMax.z >  limZ && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.back,    -limZ, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (!cutNY && pmMin.y < -limYMin && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.up, -limYMin, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (!cutPY && pmMax.y >  limYMax && bufA.Count > 0) { ClipTrianglesByPlane(bufA, bufB, Vector3.down, -limYMax, !isGlass, capC); var sw = bufA; bufA = bufB; bufB = sw; }
                    if (bufA.Count == 0) continue;

                    var pm = pieceMats[p];
                    if (pm == null) continue;
                    if (!buckets.TryGetValue(pm, out var bl)) { bl = new List<SliceTri>(bufA.Count); buckets[pm] = bl; }
                    Vector3 pClipMin = new Vector3(1e9f, 1e9f, 1e9f), pClipMax = new Vector3(-1e9f, -1e9f, -1e9f);
                    for (int t = 0; t < bufA.Count; t++)
                    {
                        var tr = bufA[t];
                        bl.Add(tr);
                        Vector3 tMin = Vector3.Min(tr.a.p, Vector3.Min(tr.b.p, tr.c.p));
                        Vector3 tMax = Vector3.Max(tr.a.p, Vector3.Max(tr.b.p, tr.c.p));
                        pClipMin = Vector3.Min(pClipMin, tMin);
                        pClipMax = Vector3.Max(pClipMax, tMax);
                    }
                    kdMin = Vector3.Min(kdMin, pClipMin);
                    kdMax = Vector3.Max(kdMax, pClipMax);
                    Vector3 pClipSz = pClipMax - pClipMin;
                    float pVol = Mathf.Max(0f, pClipSz.x) * Mathf.Max(0f, pClipSz.y) * Mathf.Max(0f, pClipSz.z);
                    kdPieceVolSum += pVol;
                    if (pieceIsCurved[p] && pVol >= fullCellVol * 0.25f)
                        hasVolumetricCurved = true;
                    kdTriTotal += bufA.Count;
                }

                // (3) Hidden-core thin-cladding backing: if kd is only thin facade plates (e.g. L-shaped 2-wall corners on L23/L40/L42/L43/L45/L47), add recessed same-tone core (F077).
                // Volumetric curved shells (e.g. L08 round brick arcs) skip this via hasVolumetricCurved so they stay pure curved chunks.
                // U-353: Hidden roof proxies (g7uRoofK eave/ridge/slope layers in L10/L44) must NEVER fabricate solid attic boxes when shattered.
                if (!snap.coreVisible && !snap.isHiddenRoofProxy && backVcMat != null)
                {
                    bool needBacking = kdTriTotal == 0;
                    if (!needBacking)
                    {
                        Vector3 kdSz = kdMax - kdMin;
                        float kdVol = Mathf.Max(0f, kdSz.x) * Mathf.Max(0f, kdSz.y) * Mathf.Max(0f, kdSz.z);
                        float minKdAxis = Mathf.Min(kdSz.x, Mathf.Min(kdSz.y, kdSz.z));
                        float minCellAxis = Mathf.Min(ch.x, Mathf.Min(ch.y, ch.z)) * 2f;
                        float effVol = hasVolumetricCurved ? kdVol : Mathf.Min(kdVol, kdPieceVolSum);
                        if (effVol < fullCellVol * 0.28f || minKdAxis < minCellAxis * 0.32f)
                            needBacking = true;
                    }
                    if (needBacking)
                    {
                        Vector3 bMin = cellO - ch * 0.90f;
                        Vector3 bMax = cellO + ch * 0.90f;
                        if (!buckets.TryGetValue(backVcMat, out var bl)) { bl = new List<SliceTri>(24); buckets[backVcMat] = bl; }
                        EmitCellCoreBox(bl, bMin, bMax, H, true, true, true, true, true, true, backCapCol, backCapCol, backBrick, backIsGlass);
                    }
                }

                // (4) Assemble single multi-submesh Mesh centered at cellO
                int subCount = 0, totalTris = 0;
                foreach (var kv in buckets)
                {
                    if (kv.Value != null && kv.Value.Count > 0) { subCount++; totalTris += kv.Value.Count; }
                }
                if (subCount == 0 || totalTris == 0) continue;

                int vc = totalTris * 3;
                var verts = new Vector3[vc];
                var norms = new Vector3[vc];
                var uvs = new Vector2[vc];
                var cols = new Color32[vc];
                var mats = new Material[subCount];
                var mesh = new Mesh { name = "u317_frag" };
                if (vc > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.subMeshCount = subCount;

                int vOff = 0, sIdx = 0;
                var subIdxLists = new int[subCount][];
                foreach (var kv in buckets)
                {
                    var tl = kv.Value;
                    if (tl == null || tl.Count == 0) continue;
                    mats[sIdx] = kv.Key;
                    var sIdxArr = new int[tl.Count * 3];
                    for (int t = 0; t < tl.Count; t++)
                    {
                        var tr = tl[t];
                        int b = vOff;
                        verts[b]     = tr.a.p - cellO;
                        verts[b + 1] = tr.b.p - cellO;
                        verts[b + 2] = tr.c.p - cellO;
                        norms[b]     = tr.a.n;
                        norms[b + 1] = tr.b.n;
                        norms[b + 2] = tr.c.n;
                        uvs[b]       = tr.a.uv;
                        uvs[b + 1]   = tr.b.uv;
                        uvs[b + 2]   = tr.c.uv;
                        cols[b]      = tr.col;
                        cols[b + 1]  = tr.col;
                        cols[b + 2]  = tr.col;
                        int ti = t * 3;
                        sIdxArr[ti] = b; sIdxArr[ti + 1] = b + 1; sIdxArr[ti + 2] = b + 2;
                        vOff += 3;
                    }
                    subIdxLists[sIdx] = sIdxArr;
                    sIdx++;
                }

                mesh.vertices = verts;
                mesh.normals = norms;
                mesh.uv = uvs;
                mesh.colors32 = cols;
                for (int s = 0; s < subCount; s++) mesh.SetTriangles(subIdxLists[s], s);
                mesh.RecalculateBounds();
                ownedFragMeshes.Add(mesh);

                results[idx] = new SlicedCellResult
                {
                    mesh = mesh,
                    mats = mats,
                    boundsHalf = mesh.bounds.extents,
                    valid = true
                };
            }

            return results;
        }

        #endregion
    }
}
