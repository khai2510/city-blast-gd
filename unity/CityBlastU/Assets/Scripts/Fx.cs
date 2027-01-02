// Pooled hybrid-casual realistic 3D VFX for CityBlast (Built-in Render Pipeline, U-34 + U-73 + U-75 + U-79):
//   - 4-frame procedural flipbook fireball + incandescent ignition flash + impact starburst
//   - Crisp camera-facing & ground pressure shockwave rings (BlastShockwave shader, no additive grass tint)
//   - Sunlit volumetric billowy smoke & material-specific dust clouds (red brick dust, grey concrete dust, warm sawdust)
//   - Floating/swirling glowing embers (2.0-3.4 s) rising from blasts and fuel tanks
//   - Pooled 3D visual-only ballistic debris in 5 procedural shapes (broken wood planks, curved roof tiles,
//     chipped brick/concrete/stone chunks, sparkling glass shards, bent steel plates) rendered in <= 5 GPU instanced
//     draw calls (DebrisChunk.shader, zero shadows, zero GC), with multi-bounce sand scatter + auto-cleanup in 2-4 s
//   - Volume-aware block shatter on Break() + explicit U-78 OnBlockFracture() hook & intensity-scaled Blast() overload
//   - Mass-scaled ground impact dust plumes + dust wave + subtle camera thud when large assemblies hit the pad
//   - Full Reduce Motion compliance (PORT-NOTES §3: 0 light/shake, -50% particles/debris, no ambient motes)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep ResetStatics behaviour
    public class Fx : MonoBehaviour
    {
        public static Fx I;
        public static readonly List<Transform> LiveTntRoots = new List<Transform>();
        readonly List<GameObject> tmpSceneRoots = new List<GameObject>(48);
        Material tntXrayGhostMat;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; LiveTntRoots.Clear(); }

        public bool reduceMotion;

        enum MatClass { Concrete, Timber, RoofTile, Brick, Stone, Glass, Steel, Rc, Tank }
        enum DebrisShape { Plank = 0, Tile = 1, Chunk = 2, Shard = 3, Metal = 4 }

        const int MatCount = 9;
        const int ShapeCount = 5;

        struct MatProfile
        {
            public Color smoke, dust, debrisCol;
            public Vector3 debrisSize;
            public Vector3 altSize;
            public DebrisShape shape;
            public float rest, drag, spin;
            public float lifeMin, lifeMax;
            public float matStyle;   // packed in _Color.a for DebrisChunk.shader
        }

        static readonly MatProfile[] Profiles =
        {
            // 0: Concrete — jagged cool-grey chunks + dense grey concrete dust
            new MatProfile
            {
                smoke = new Color32(0xC8, 0xCC, 0xD2, 255),
                dust = new Color32(0xA8, 0xAE, 0xB6, 255),
                debrisCol = new Color32(0xB0, 0xB4, 0xBA, 255),
                debrisSize = new Vector3(0.50f, 0.34f, 0.46f),
                altSize = new Vector3(0.28f, 0.21f, 0.26f),
                shape = DebrisShape.Chunk,
                rest = 0.24f, drag = 0.10f, spin = 7.8f,
                lifeMin = 2.4f, lifeMax = 3.8f, matStyle = 0.10f
            },
            // 1: Timber — broken spinning wood planks & splinters + warm sawdust
            new MatProfile
            {
                smoke = new Color32(0xF2, 0xDC, 0xAF, 255),
                dust = new Color32(0xE8, 0xC4, 0x86, 255),
                debrisCol = new Color32(0xC8, 0x84, 0x40, 255),
                debrisSize = new Vector3(1.10f, 0.14f, 0.23f),
                altSize = new Vector3(0.64f, 0.11f, 0.15f),
                shape = DebrisShape.Plank,
                rest = 0.44f, drag = 0.42f, spin = 15.0f,
                lifeMin = 2.1f, lifeMax = 3.4f, matStyle = 0.34f
            },
            // 2: RoofTile — curved/beveled flipping roof tiles & shingles + tile dust
            new MatProfile
            {
                smoke = new Color32(0xE6, 0xA8, 0x92, 255),
                dust = new Color32(0xDA, 0x8B, 0x70, 255),
                debrisCol = new Color32(0xD4, 0x52, 0x36, 255),
                debrisSize = new Vector3(0.68f, 0.17f, 0.50f),
                altSize = new Vector3(0.42f, 0.14f, 0.32f),
                shape = DebrisShape.Tile,
                rest = 0.36f, drag = 0.32f, spin = 13.5f,
                lifeMin = 2.3f, lifeMax = 3.7f, matStyle = 0.36f
            },
            // 3: Brick — bouncy terracotta brick chunks + vivid red brick dust
            new MatProfile
            {
                smoke = new Color32(0xE6, 0x72, 0x52, 255),
                dust = new Color32(0xDC, 0x56, 0x36, 255),
                debrisCol = new Color32(0xCE, 0x4A, 0x2C, 255),
                debrisSize = new Vector3(0.53f, 0.28f, 0.32f),
                altSize = new Vector3(0.30f, 0.19f, 0.23f),
                shape = DebrisShape.Chunk,
                rest = 0.34f, drag = 0.12f, spin = 10.5f,
                lifeMin = 2.4f, lifeMax = 3.9f, matStyle = 0.12f
            },
            // 4: Stone — warm limestone chunks + cream masonry dust
            new MatProfile
            {
                smoke = new Color32(0xEE, 0xDA, 0xB2, 255),
                dust = new Color32(0xDF, 0xC6, 0x9C, 255),
                debrisCol = new Color32(0xCC, 0xBC, 0x9E, 255),
                debrisSize = new Vector3(0.44f, 0.32f, 0.38f),
                altSize = new Vector3(0.25f, 0.20f, 0.24f),
                shape = DebrisShape.Chunk,
                rest = 0.22f, drag = 0.10f, spin = 7.4f,
                lifeMin = 2.4f, lifeMax = 3.8f, matStyle = 0.10f
            },
            // 5: Glass — flat razor-sharp sparkling icy shards + frosty mist
            new MatProfile
            {
                smoke = new Color32(0xE2, 0xF5, 0xFC, 255),
                dust = new Color32(0xC0, 0xEC, 0xFA, 255),
                debrisCol = new Color32(0xA8, 0xEC, 0xFF, 255),
                debrisSize = new Vector3(0.64f, 0.54f, 0.07f),
                altSize = new Vector3(0.38f, 0.33f, 0.06f),
                shape = DebrisShape.Shard,
                rest = 0.38f, drag = 0.24f, spin = 17.5f,
                lifeMin = 2.0f, lifeMax = 3.2f, matStyle = 0.95f
            },
            // 6: Steel — bent gunmetal plates + welding sparks
            new MatProfile
            {
                smoke = new Color32(0xB4, 0xBE, 0xCA, 255),
                dust = new Color32(0x90, 0x9C, 0xAA, 255),
                debrisCol = new Color32(0x6E, 0x7F, 0x94, 255),
                debrisSize = new Vector3(0.64f, 0.17f, 0.39f),
                altSize = new Vector3(0.37f, 0.12f, 0.26f),
                shape = DebrisShape.Metal,
                rest = 0.40f, drag = 0.08f, spin = 12.0f,
                lifeMin = 2.3f, lifeMax = 3.6f, matStyle = 0.66f
            },
            // 7: Reinforced concrete — heavy dark-grey rubble + thick cool-grey dust
            new MatProfile
            {
                smoke = new Color32(0xB8, 0xBC, 0xC4, 255),
                dust = new Color32(0x98, 0x9E, 0xA8, 255),
                debrisCol = new Color32(0x92, 0x96, 0x9E, 255),
                debrisSize = new Vector3(0.48f, 0.32f, 0.44f),
                altSize = new Vector3(0.28f, 0.20f, 0.26f),
                shape = DebrisShape.Chunk,
                rest = 0.20f, drag = 0.08f, spin = 6.2f,
                lifeMin = 2.5f, lifeMax = 3.9f, matStyle = 0.10f
            },
            // 8: Fuel tank — crimson metal shrapnel + dark oil soot + hot embers
            new MatProfile
            {
                smoke = new Color32(0x4E, 0x4A, 0x54, 255),
                dust = new Color32(0x88, 0x6E, 0x58, 255),
                debrisCol = new Color32(0xD8, 0x34, 0x26, 255),
                debrisSize = new Vector3(0.52f, 0.14f, 0.34f),
                altSize = new Vector3(0.30f, 0.10f, 0.22f),
                shape = DebrisShape.Metal,
                rest = 0.38f, drag = 0.10f, spin = 12.5f,
                lifeMin = 2.2f, lifeMax = 3.5f, matStyle = 0.62f
            }
        };

        struct DebrisItem
        {
            public bool active;
            public byte shape;
            public byte matClass;
            public byte bounces;
            public Vector3 pos, vel, scale, axis;
            public float angle, spin, t, life, rest, drag, gy, glintCd;
            public Vector4 color;
        }

        const int MaxDebris = 420;
        const int MaxPerBucket = 160;
        readonly DebrisItem[] debris = new DebrisItem[MaxDebris];
        readonly Matrix4x4[][] bucketMatrices = new Matrix4x4[ShapeCount][];
        readonly Vector4[][] bucketColors = new Vector4[ShapeCount][];
        readonly int[] bucketCounts = new int[ShapeCount];
        readonly Mesh[] debrisMeshes = new Mesh[ShapeCount];
        int debrisCursor;
        int activeDebrisCount;
        Material debrisMat;
        readonly MaterialPropertyBlock[] bucketMpbs = new MaterialPropertyBlock[ShapeCount];

        ParticleSystem core, fire, ring, groundRing, smoke, dust, sparks, embers, glints, scorch, motes;
        Texture2D softTex, fireFlipTex, puffAtlasTex, ringTex, glintTex, emberTex, scorchTex;
        Light blastLight;
        float lightIntensity;
        int scorchN;

        Sim simRef;
        CameraRig rigRef;
        Game gameRef;

        // U-201 / U-223: Visual-only Wrecking Ball & Sky Strike trajectory / impact feedback (zero gameplay/physics edits)
        Transform trackedBall, trackedBallVis, trackedBallXray, trackedBallShackleXray, trackedSky;
        LineRenderer trackedChain;
        bool ballImpacted, ballRetracting;
        int ballHitBursts;
        float ballElapsed, ballTrailFade, ballSparkAcc, ballWorldRadius;
        Vector3 ballSwingFwd, ballPrevPos;
        // U-334 (Claude, size only): the ball against the U-223 one (4.36 m across); the chain's links at one size (m each, x BallSizeK)
        const float BallSizeK = Game.BallVisD / 4.36f, BallChainPitch = 0.95f; const int BallChainLinks = 200;
        const int MaxBallTrailPts = 36;
        readonly List<Vector3> ballTrailPts = new List<Vector3>(MaxBallTrailPts);
        GameObject ballTrailGo, ballChainGo, ballChainXrayGo, skyBeamGo;
        Mesh ballTrailMesh, ballChainMesh, skyBeamMesh;
        MeshRenderer ballTrailMr, ballChainMr, skyBeamMr;
        Texture2D ballDiscTex, ballTrailTex;
        Material boosterRibbonMat, boosterBeamMat, ballIronMat, ballSteelMat, ballGoldMat, skyBlueMat, skyGlowMat, ballXrayMat, ballChainMat, ballChainXrayMat, ballShackleXrayMat;
        readonly Vector3[] ballRibbonVerts = new Vector3[MaxBallTrailPts * 2];
        readonly Vector2[] ballRibbonUvs = new Vector2[MaxBallTrailPts * 2];
        readonly Color32[] ballRibbonCols = new Color32[MaxBallTrailPts * 2];
        readonly int[] ballRibbonTris = new int[(MaxBallTrailPts - 1) * 6];
        readonly Vector3[] skyBeamVerts = new Vector3[8];
        readonly Color32[] skyBeamCols = new Color32[8];
        static readonly int[] SkyBeamTris = { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7 };
        Vector3 skyTargetPos;
        bool skyActive, skyImpactTriggered;
        float skyElapsed, skyImpactFade, skySparkAcc;

        float landT, landThudT = -9f;
        int landN;
        float bouncePuffT, glassGlintT, breakWinT, windowGlassWinT;
        int bouncePuffN, glassGlintN, breakWinN, windowGlassWinN;
        readonly List<Vector2> landPts = new List<Vector2>(24);
        // U-95: blocks carrying framed glass windows (registered by CityBackdrop; zero physics/gameplay edits)
        readonly Dictionary<Member, int> windowBlocks = new Dictionary<Member, int>();
        public int WindowBlockCount => windowBlocks.Count;
        public void ClearWindowBlocks() { windowBlocks.Clear(); windowGlassWinN = 0; }
        public void RegisterWindowBlock(Member m, int paneCount) { if (m != null && paneCount > 0) windowBlocks[m] = paneCount; }

        // Scratch buffers for multi-material Blast inspection (zero GC)
        readonly float[] matWeights = new float[MatCount];
        readonly Color[] matColors = new Color[MatCount];
        readonly Vector3[] matCenters = new Vector3[MatCount];
        readonly int[] matColorN = new int[MatCount];
        readonly int[] matOrder = new int[MatCount];

        static readonly Color DustA = new Color32(0xEC, 0xD5, 0xAF, 255);
        static readonly Color DustB = new Color32(0xCC, 0xA6, 0x7E, 255);
        static readonly Color FireHot = new Color32(0xFF, 0xFA, 0xE2, 255);
        static readonly Color FireGold = new Color32(0xFF, 0xD0, 0x36, 255);
        static readonly Color FireOrange = new Color32(0xFD, 0x6C, 0x22, 255);
        static readonly Color EmberHot = new Color32(0xFF, 0xE8, 0x9C, 255);
        static readonly Color EmberDeep = new Color32(0xFF, 0x6A, 0x1A, 255);
        static readonly Color TankTint = new Color32(0xFF, 0x78, 0x48, 255);
        static readonly Color SmokeWarm = new Color32(0xFA, 0xF0, 0xDC, 255);
        static readonly Color SmokeChar = new Color32(0x4B, 0x48, 0x52, 255);
        static readonly Color ShockGold = new Color32(0xFF, 0xE9, 0xB8, 255);
        static readonly Color DustRingCol = new Color32(0xEF, 0xDF, 0xBF, 255);
        static readonly Color SteelSpark = new Color32(0xD4, 0xF4, 0xFF, 255);

        public int ActiveDebrisCount => activeDebrisCount;
        public int ActiveParticleCount
        {
            get
            {
                int total = 0;
                if (core != null) total += core.particleCount;
                if (fire != null) total += fire.particleCount;
                if (ring != null) total += ring.particleCount;
                if (groundRing != null) total += groundRing.particleCount;
                if (smoke != null) total += smoke.particleCount;
                if (dust != null) total += dust.particleCount;
                if (sparks != null) total += sparks.particleCount;
                if (embers != null) total += embers.particleCount;
                if (glints != null) total += glints.particleCount;
                if (scorch != null) total += scorch.particleCount;
                return total;
            }
        }

        void Awake()
        {
            I = this;

            softTex = MakeSoftTex(64);
            fireFlipTex = MakeFireFlipbook(256);
            puffAtlasTex = MakeVolumetricPuffAtlas(256);
            ringTex = MakeShockwaveTex(128);
            glintTex = MakeGlintTex(64);
            emberTex = MakeEmberTex(64);
            scorchTex = MakeScorchTex(128);

            var fireMat = MakeCustomMat("CityBlast/BlastFireball", "BlastFireball", fireFlipTex, additiveFallback: false);
            var smokeMat = MakeCustomMat("CityBlast/BlastSmoke", "BlastSmoke", puffAtlasTex, additiveFallback: false);
            var ringMat = MakeCustomMat("CityBlast/BlastShockwave", "BlastShockwave", ringTex, additiveFallback: false);
            var addSoftMat = ParticleMat(softTex, additive: true);
            addSoftMat.renderQueue = 3025;
            var addGlintMat = ParticleMat(glintTex, additive: true);
            addGlintMat.renderQueue = 3026;
            var emberMat = ParticleMat(emberTex, additive: false);
            emberMat.renderQueue = 3027;
            var scorchMat = ParticleMat(scorchTex, additive: false);
            scorchMat.renderQueue = 2995;

            core = Sys("core", addSoftMat, 0.18f, ParticleSystemRenderMode.Billboard, 36, shrinkToZero: true, expandRing: false, gravity: 0f);
            fire = Sys("fire", fireMat, 0.40f, ParticleSystemRenderMode.Billboard, 110, shrinkToZero: false, expandRing: false, gravity: -0.28f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: true);
            ring = Sys("ring", ringMat, 0.36f, ParticleSystemRenderMode.Billboard, 32, shrinkToZero: false, expandRing: true, gravity: 0f);
            groundRing = Sys("groundRing", ringMat, 0.44f, ParticleSystemRenderMode.HorizontalBillboard, 40, shrinkToZero: false, expandRing: true, gravity: 0f);
            sparks = Sys("sparks", addSoftMat, 0.50f, ParticleSystemRenderMode.Stretch, 240, shrinkToZero: true, expandRing: false, gravity: 1.55f);
            embers = BuildEmbers(emberMat);
            glints = Sys("glints", addGlintMat, 0.16f, ParticleSystemRenderMode.Billboard, 72, shrinkToZero: true, expandRing: false, gravity: 0f, spin: true);

            smoke = Sys("smoke", smokeMat, 1.15f, ParticleSystemRenderMode.Billboard, 190, shrinkToZero: false, expandRing: false, gravity: -0.15f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: false);
            dust = Sys("dust", smokeMat, 2.20f, ParticleSystemRenderMode.Billboard, 340, shrinkToZero: false, expandRing: false, gravity: -0.03f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: false);
            scorch = Sys("scorch", scorchMat, 9999f, ParticleSystemRenderMode.HorizontalBillboard, 28, shrinkToZero: false, expandRing: false, gravity: 0f);
            scorch.GetComponent<ParticleSystemRenderer>().sortingFudge = 50;

            motes = BuildAmbientMotes();
            InitDebrisPool();

            var lg = new GameObject("fx blastLight");
            lg.transform.SetParent(transform);
            blastLight = lg.AddComponent<Light>();
            blastLight.type = LightType.Point;
            blastLight.color = new Color32(0xFF, 0xA4, 0x42, 255);
            blastLight.range = 28f;
            blastLight.intensity = 0f;
            blastLight.shadows = LightShadows.None;
            blastLight.enabled = false;
        }

        void InitDebrisPool()
        {
            for (int s = 0; s < ShapeCount; s++)
            {
                bucketMatrices[s] = new Matrix4x4[MaxPerBucket];
                bucketColors[s] = new Vector4[MaxPerBucket];
                bucketMpbs[s] = new MaterialPropertyBlock();
            }
            debrisMeshes[(int)DebrisShape.Plank] = BuildPlankMesh();
            debrisMeshes[(int)DebrisShape.Tile] = BuildTileMesh();
            debrisMeshes[(int)DebrisShape.Chunk] = BuildChunkMesh();
            debrisMeshes[(int)DebrisShape.Shard] = BuildShardMesh();
            debrisMeshes[(int)DebrisShape.Metal] = BuildMetalMesh();

            var sh = FindShader("CityBlast/DebrisChunk", "DebrisChunk");
            if (sh == null) sh = FindShader("CityBlast/HybridCasualToy", "HybridCasualToy");
            if (sh == null) sh = Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            debrisMat = new Material(sh) { color = Color.white, enableInstancing = true };
        }

        // ------------------------------------------------------------------ procedural low-poly 3D debris meshes (outward winding guaranteed)
        static void AddTri(List<Vector3> verts, List<Vector3> norms, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 outwardHint)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-8f) return;
            n.Normalize();
            if (Vector3.Dot(n, outwardHint) < 0f)
            {
                var tmp = b; b = c; c = tmp;
                n = -n;
            }
            int idx = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            norms.Add(n); norms.Add(n); norms.Add(n);
            tris.Add(idx); tris.Add(idx + 1); tris.Add(idx + 2);
        }

        static void AddQuad(List<Vector3> verts, List<Vector3> norms, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outwardHint)
        {
            AddTri(verts, norms, tris, a, b, c, outwardHint);
            AddTri(verts, norms, tris, a, c, d, outwardHint);
        }

        static Mesh FinalizeMesh(string name, List<Vector3> verts, List<Vector3> norms, List<int> tris)
        {
            var m = new Mesh { name = name };
            m.SetVertices(verts);
            m.SetNormals(norms);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            return m;
        }

        static Mesh BuildExtrudedPoly(string name, Vector2[] poly, float halfY, bool inXY = false)
        {
            var verts = new List<Vector3>(poly.Length * 12);
            var norms = new List<Vector3>(poly.Length * 12);
            var tris = new List<int>(poly.Length * 12);
            int n = poly.Length;
            Vector3 cPos = inXY ? new Vector3(0f, 0f, halfY) : new Vector3(0f, halfY, 0f);
            Vector3 cNeg = -cPos;
            Vector3 posDir = inXY ? Vector3.forward : Vector3.up;
            Vector3 negDir = -posDir;

            for (int i = 0; i < n; i++)
            {
                var p0 = poly[i];
                var p1 = poly[(i + 1) % n];
                Vector3 a0 = inXY ? new Vector3(p0.x, p0.y, halfY) : new Vector3(p0.x, halfY, p0.y);
                Vector3 a1 = inXY ? new Vector3(p1.x, p1.y, halfY) : new Vector3(p1.x, halfY, p1.y);
                Vector3 b0 = inXY ? new Vector3(p0.x, p0.y, -halfY) : new Vector3(p0.x, -halfY, p0.y);
                Vector3 b1 = inXY ? new Vector3(p1.x, p1.y, -halfY) : new Vector3(p1.x, -halfY, p1.y);

                AddTri(verts, norms, tris, cPos, a0, a1, posDir);
                AddTri(verts, norms, tris, cNeg, b1, b0, negDir);

                Vector3 mid = (a0 + a1 + b0 + b1) * 0.25f;
                Vector3 sideOut = inXY ? new Vector3(mid.x, mid.y, 0f) : new Vector3(mid.x, 0f, mid.z);
                if (sideOut.sqrMagnitude < 1e-5f) sideOut = Vector3.right;
                AddQuad(verts, norms, tris, a0, b0, b1, a1, sideOut);
            }
            return FinalizeMesh(name, verts, norms, tris);
        }

        // Jagged snapped wooden plank / splinter (24 tris)
        static Mesh BuildPlankMesh()
        {
            Vector2[] poly =
            {
                new Vector2(-0.52f, -0.44f),
                new Vector2( 0.40f, -0.48f),
                new Vector2( 0.54f, -0.06f),
                new Vector2( 0.34f,  0.46f),
                new Vector2(-0.36f,  0.48f),
                new Vector2(-0.48f,  0.08f)
            };
            return BuildExtrudedPoly("DebrisPlank", poly, 0.5f, inXY: false);
        }

        // Curved/pitched bevel roof tile / shingle (24 tris)
        static Mesh BuildTileMesh()
        {
            var verts = new List<Vector3>(72);
            var norms = new List<Vector3>(72);
            var tris = new List<int>(72);
            const float x0 = -0.50f, x1 = 0.46f, xTip = 0.52f;
            const float zL = -0.50f, zM = 0.0f, zR = 0.50f;
            const float yEdge = -0.22f, yPeak = 0.26f, th = 0.42f;

            Vector3 tL0 = new Vector3(x0, yEdge + th, zL), tM0 = new Vector3(x0, yPeak + th, zM), tR0 = new Vector3(x0, yEdge + th, zR);
            Vector3 tL1 = new Vector3(x1, yEdge + th, zL), tM1 = new Vector3(xTip, yPeak + th, zM), tR1 = new Vector3(x1, yEdge + th, zR);

            Vector3 bL0 = new Vector3(x0, yEdge, zL), bM0 = new Vector3(x0, yPeak, zM), bR0 = new Vector3(x0, yEdge, zR);
            Vector3 bL1 = new Vector3(x1, yEdge, zL), bM1 = new Vector3(xTip, yPeak, zM), bR1 = new Vector3(x1, yEdge, zR);

            // Top arched faces
            AddQuad(verts, norms, tris, tL0, tL1, tM1, tM0, new Vector3(0f, 1f, -0.5f));
            AddQuad(verts, norms, tris, tM0, tM1, tR1, tR0, new Vector3(0f, 1f, 0.5f));
            // Underside faces
            AddQuad(verts, norms, tris, bL0, bM0, bM1, bL1, new Vector3(0f, -1f, 0.5f));
            AddQuad(verts, norms, tris, bM0, bR0, bR1, bM1, new Vector3(0f, -1f, -0.5f));
            // Outer rims
            AddQuad(verts, norms, tris, tL0, bL0, bL1, tL1, Vector3.back);
            AddQuad(verts, norms, tris, tR0, tR1, bR1, bR0, Vector3.forward);
            AddQuad(verts, norms, tris, tL0, tM0, bM0, bL0, Vector3.left);
            AddQuad(verts, norms, tris, tM0, tR0, bR0, bM0, Vector3.left);
            AddQuad(verts, norms, tris, tL1, bL1, bM1, tM1, Vector3.right);
            AddQuad(verts, norms, tris, tM1, bM1, bR1, tR1, Vector3.right);
            return FinalizeMesh("DebrisTile", verts, norms, tris);
        }

        // Irregular chipped angular brick / concrete / stone chunk (24 tris)
        static Mesh BuildChunkMesh()
        {
            var verts = new List<Vector3>(72);
            var norms = new List<Vector3>(72);
            var tris = new List<int>(72);
            // Irregular faceted boulder/brick prism around origin (star-convex -> outward = centroid direction)
            Vector3[] top =
            {
                new Vector3(-0.38f, 0.44f, -0.34f),
                new Vector3( 0.42f, 0.38f, -0.30f),
                new Vector3( 0.46f, 0.48f,  0.22f),
                new Vector3(-0.08f, 0.50f,  0.42f),
                new Vector3(-0.46f, 0.36f,  0.18f)
            };
            Vector3[] bot =
            {
                new Vector3(-0.46f, -0.44f, -0.40f),
                new Vector3( 0.48f, -0.48f, -0.34f),
                new Vector3( 0.40f, -0.36f,  0.38f),
                new Vector3(-0.18f, -0.46f,  0.46f),
                new Vector3(-0.50f, -0.38f,  0.08f)
            };
            Vector3 cTop = new Vector3(0.02f, 0.48f, 0.02f);
            Vector3 cBot = new Vector3(-0.02f, -0.46f, 0.02f);
            int n = top.Length;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                AddTri(verts, norms, tris, cTop, top[i], top[j], Vector3.up);
                AddTri(verts, norms, tris, cBot, bot[j], bot[i], Vector3.down);
                Vector3 outDir = (top[i] + top[j] + bot[i] + bot[j]) * 0.25f;
                AddQuad(verts, norms, tris, top[i], bot[i], bot[j], top[j], outDir);
            }
            return FinalizeMesh("DebrisChunk", verts, norms, tris);
        }

        // Sharp asymmetric diamond/dagger glass shard (20 tris)
        static Mesh BuildShardMesh()
        {
            Vector2[] poly =
            {
                new Vector2( 0.00f,  0.54f),
                new Vector2( 0.44f,  0.12f),
                new Vector2( 0.22f, -0.50f),
                new Vector2(-0.36f, -0.28f),
                new Vector2(-0.42f,  0.22f)
            };
            return BuildExtrudedPoly("DebrisShard", poly, 0.5f, inXY: true);
        }

        // Bent sheet-metal / steel shrapnel angle (20 tris)
        static Mesh BuildMetalMesh()
        {
            var verts = new List<Vector3>(72);
            var norms = new List<Vector3>(72);
            var tris = new List<int>(72);
            const float th = 0.36f;
            Vector3 a0 = new Vector3(-0.52f, -0.10f, -0.48f), a1 = new Vector3(-0.52f, -0.10f, 0.44f);
            Vector3 m0 = new Vector3( 0.00f, -0.22f, -0.50f), m1 = new Vector3( 0.00f, -0.22f, 0.50f);
            Vector3 b0 = new Vector3( 0.48f,  0.34f, -0.44f), b1 = new Vector3( 0.52f,  0.34f, 0.40f);

            Vector3 upA = new Vector3(-0.22f, 0.97f, 0f) * th;
            Vector3 upB = new Vector3(-0.74f, 0.67f, 0f) * th;
            Vector3 upM = (upA + upB) * 0.5f;

            Vector3 ta0 = a0 + upA, ta1 = a1 + upA;
            Vector3 tm0 = m0 + upM, tm1 = m1 + upM;
            Vector3 tb0 = b0 + upB, tb1 = b1 + upB;

            AddQuad(verts, norms, tris, ta0, ta1, tm1, tm0, upA);
            AddQuad(verts, norms, tris, tm0, tm1, tb1, tb0, upB);
            AddQuad(verts, norms, tris, a0, m0, m1, a1, -upA);
            AddQuad(verts, norms, tris, m0, b0, b1, m1, -upB);
            AddQuad(verts, norms, tris, ta0, a0, a1, ta1, Vector3.left);
            AddQuad(verts, norms, tris, tb0, tb1, b1, b0, Vector3.right);
            AddQuad(verts, norms, tris, ta0, tm0, m0, a0, Vector3.back);
            AddQuad(verts, norms, tris, tm0, tb0, b0, m0, Vector3.back);
            AddQuad(verts, norms, tris, ta1, a1, m1, tm1, Vector3.forward);
            AddQuad(verts, norms, tris, tm1, m1, b1, tb1, Vector3.forward);
            return FinalizeMesh("DebrisMetal", verts, norms, tris);
        }

        // ------------------------------------------------------------------ update & GPU-instanced render
        void Update()
        {
            if (lightIntensity > 0.01f && blastLight != null)
            {
                lightIntensity *= Mathf.Pow(0.0005f, Time.unscaledDeltaTime);
                blastLight.intensity = lightIntensity;
                if (lightIntensity <= 0.05f) { lightIntensity = 0f; blastLight.intensity = 0f; blastLight.enabled = false; }
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            float now = Time.time;
            if (now - bouncePuffT >= 0.25f) { bouncePuffT = now; bouncePuffN = 0; }
            if (now - glassGlintT >= 0.25f) { glassGlintT = now; glassGlintN = 0; }

            int alive = 0;
            for (int i = 0; i < MaxDebris; i++)
            {
                if (!debris[i].active) continue;
                ref var d = ref debris[i];
                d.t += dt;
                if (d.t >= d.life) { d.active = false; continue; }
                alive++;

                d.vel.y -= 19.5f * dt;
                if (d.drag > 0f)
                {
                    float damp = Mathf.Max(0f, 1f - d.drag * dt);
                    d.vel.x *= damp;
                    d.vel.z *= damp;
                }
                d.pos += d.vel * dt;
                d.angle += d.spin * dt;

                // Mid-air crystal glint flashes on tumbling glass shards
                if (d.matClass == (byte)MatClass.Glass && d.t < 1.45f && d.pos.y > 0.35f)
                {
                    d.glintCd -= dt;
                    if (d.glintCd <= 0f)
                    {
                        d.glintCd = Random.Range(0.28f, 0.56f);
                        if (glassGlintN < (reduceMotion ? 2 : 5))
                        {
                            glassGlintN++;
                            Emit(glints, d.pos, Vector3.zero, Random.Range(0.46f, 0.84f), 0.12f, Color.white);
                        }
                    }
                }

                // Multi-bounce scatter on the sandy demolition pad (up to 3 bounces + tiny sand puff on hard first bounce)
                if (d.pos.y <= d.gy)
                {
                    d.pos.y = d.gy;
                    float impactVy = Mathf.Abs(d.vel.y);
                    if (d.bounces < 3 && impactVy > 0.72f)
                    {
                        if (d.bounces == 0 && impactVy > 4.2f && bouncePuffN < (reduceMotion ? 2 : 4))
                        {
                            bouncePuffN++;
                            var pDust = Color.Lerp(Profiles[d.matClass].dust, DustA, 0.55f);
                            pDust.a = 0.54f;
                            Emit(dust, new Vector3(d.pos.x, 0.18f, d.pos.z),
                                new Vector3(d.vel.x * 0.18f, Random.Range(0.45f, 1.05f), d.vel.z * 0.18f),
                                Random.Range(0.75f, 1.25f), Random.Range(0.55f, 0.90f), pDust);
                        }

                        float decay = d.bounces == 0 ? 1.0f : (d.bounces == 1 ? 0.72f : 0.50f);
                        d.bounces++;
                        d.vel.y = impactVy * d.rest * decay;
                        d.vel.x = d.vel.x * 0.76f + Random.Range(-0.55f, 0.55f);
                        d.vel.z = d.vel.z * 0.76f + Random.Range(-0.55f, 0.55f);
                        d.spin = d.spin * 0.68f + Random.Range(-3.2f, 3.2f);
                        if (d.vel.y < 0.42f) d.vel.y = 0f;
                    }
                    else
                    {
                        d.vel.y = 0f;
                        float fr = Mathf.Max(0f, 1f - 9.5f * dt);
                        d.vel.x *= fr;
                        d.vel.z *= fr;
                        d.spin *= fr;
                    }
                }
            }
            activeDebrisCount = alive;
        }

        void LateUpdate()
        {
            UpdateBoosterVisuals();
            if (debrisMat == null || activeDebrisCount == 0) return;
            for (int s = 0; s < ShapeCount; s++) bucketCounts[s] = 0;

            for (int i = 0; i < MaxDebris; i++)
            {
                if (!debris[i].active) continue;
                ref var d = ref debris[i];
                float u = d.t / d.life;
                float scaleFade = u < 0.78f ? 1f : Mathf.SmoothStep(1f, 0f, (u - 0.78f) / 0.22f);
                if (scaleFade <= 0.015f) continue;

                int sh = d.shape;
                int c = bucketCounts[sh];
                if (c >= MaxPerBucket) continue;

                // Gently lower resting pieces as they shrink out over the final 22% of their 2-4 s lifetime
                Vector3 renderPos = d.pos;
                if (u > 0.78f && d.pos.y <= d.gy + 0.05f) renderPos.y = d.gy * scaleFade;

                bucketMatrices[sh][c] = Matrix4x4.TRS(renderPos, Quaternion.AngleAxis(d.angle * Mathf.Rad2Deg, d.axis), d.scale * scaleFade);
                bucketColors[sh][c] = d.color;
                bucketCounts[sh] = c + 1;
            }

            for (int s = 0; s < ShapeCount; s++)
            {
                int count = bucketCounts[s];
                if (count <= 0 || debrisMeshes[s] == null) continue;
                var mpb = bucketMpbs[s];
                mpb.SetVectorArray("_Color", bucketColors[s]);
                Graphics.DrawMeshInstanced(debrisMeshes[s], 0, debrisMat, bucketMatrices[s], count, mpb, ShadowCastingMode.Off, false);
            }
        }

        // ------------------------------------------------------------------ procedural textures
        static Texture2D MakeSoftTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01(1f - r);
                    px[y * n + x] = new Color(1f, 1f, 1f, a * a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // 2x2 flipbook (4 frames) for BlastFireball shader: R = blackbody heat, A = silhouette mask
        static Texture2D MakeFireFlipbook(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            int half = size / 2;
            for (int frame = 0; frame < 4; frame++)
            {
                int ox = (frame % 2) * half;
                int oy = (1 - frame / 2) * half;   // Unity flipbook reads top-left -> bottom-right
                for (int y = 0; y < half; y++)
                {
                    for (int x = 0; x < half; x++)
                    {
                        float u = (x + 0.5f) / half * 2f - 1f;
                        float v = (y + 0.5f) / half * 2f - 1f;
                        float r = Mathf.Sqrt(u * u + v * v);
                        float ang = Mathf.Atan2(v, u);
                        float heat = 0f, alpha = 0f;

                        if (frame == 0)
                        {
                            float spikes = 0.72f + 0.22f * Mathf.Abs(Mathf.Sin(ang * 4.5f + 0.4f)) + 0.10f * Mathf.Cos(ang * 9f);
                            float d = r / Mathf.Max(0.2f, spikes);
                            alpha = Mathf.Clamp01((1f - d) / 0.26f);
                            heat = Mathf.Clamp01(1.18f - d * 0.92f);
                        }
                        else if (frame == 1)
                        {
                            float lobes = 0.80f + 0.12f * Mathf.Sin(ang * 5f + 0.7f) + 0.08f * Mathf.Cos(ang * 8f - 0.5f);
                            float swirl = 0.08f * Mathf.Sin(u * 6f + v * 5f) * Mathf.Cos(v * 6f - u * 4f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            alpha = Mathf.Clamp01((1f - d) / 0.22f);
                            heat = Mathf.Clamp01(1.04f - d * 0.85f + swirl);
                        }
                        else if (frame == 2)
                        {
                            float lobes = 0.84f + 0.11f * Mathf.Sin(ang * 6f + 1.6f) + 0.09f * Mathf.Cos(ang * 9f + 0.3f);
                            float turb = 0.14f * Mathf.Sin(u * 7.5f - v * 4.5f) + 0.10f * Mathf.Cos(u * 4f + v * 8f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            float hole = Mathf.Clamp01((0.36f - r) * 1.4f) * 0.22f;
                            alpha = Mathf.Clamp01((1f - d + turb * 0.35f) / 0.28f);
                            heat = Mathf.Clamp01(0.84f - d * 0.74f + turb * 0.6f - hole);
                        }
                        else
                        {
                            float lobes = 0.82f + 0.14f * Mathf.Sin(ang * 5f + 2.5f) + 0.10f * Mathf.Cos(ang * 11f - 0.8f);
                            float wisps = 0.5f + 0.5f * Mathf.Sin(u * 8f + v * 6f + 1.2f) * Mathf.Cos(v * 7f - u * 5f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            alpha = Mathf.Clamp01((1f - d) / 0.32f) * Mathf.Lerp(0.45f, 1f, wisps) * 0.85f;
                            heat = Mathf.Clamp01((0.62f - d * 0.58f) * Mathf.Lerp(0.6f, 1.2f, wisps));
                        }
                        px[(oy + y) * size + (ox + x)] = new Color(heat, heat, heat, alpha);
                    }
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // 2x2 atlas of 4 distinct multi-lobe billowy clouds (RG = smooth sphere-union normal, B = thickness, A = crisp cloud mask)
        static Texture2D MakeVolumetricPuffAtlas(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            int half = size / 2;
            Vector3[][] clouds =
            {
                new[] { new Vector3(0.00f, 0.04f, 0.54f), new Vector3(-0.34f, -0.08f, 0.40f), new Vector3(0.34f, -0.04f, 0.42f), new Vector3(-0.14f, 0.32f, 0.38f), new Vector3(0.22f, 0.28f, 0.36f), new Vector3(0.02f, -0.28f, 0.38f) },
                new[] { new Vector3(0.02f, 0.02f, 0.52f), new Vector3(-0.36f, 0.08f, 0.38f), new Vector3(0.32f, 0.14f, 0.38f), new Vector3(-0.08f, 0.35f, 0.36f), new Vector3(0.26f, -0.22f, 0.39f), new Vector3(-0.24f, -0.24f, 0.36f) },
                new[] { new Vector3(-0.02f, 0.06f, 0.53f), new Vector3(-0.32f, -0.14f, 0.42f), new Vector3(0.36f, -0.10f, 0.40f), new Vector3(0.10f, 0.34f, 0.40f), new Vector3(-0.24f, 0.26f, 0.35f), new Vector3(0.06f, -0.30f, 0.36f) },
                new[] { new Vector3(0.00f, 0.00f, 0.55f), new Vector3(-0.35f, -0.02f, 0.40f), new Vector3(0.35f, 0.04f, 0.41f), new Vector3(-0.16f, 0.34f, 0.37f), new Vector3(0.18f, 0.30f, 0.37f), new Vector3(-0.10f, -0.28f, 0.38f), new Vector3(0.22f, -0.25f, 0.35f) }
            };

            for (int tile = 0; tile < 4; tile++)
            {
                int ox = (tile % 2) * half;
                int oy = (1 - tile / 2) * half;
                var lobes = clouds[tile];
                for (int y = 0; y < half; y++)
                {
                    for (int x = 0; x < half; x++)
                    {
                        float u = (x + 0.5f) / half * 2f - 1f;
                        float v = (y + 0.5f) / half * 2f - 1f;

                        float sumW = 1e-5f, nx = 0f, ny = 0f, maxH = 0f, accH = 0f;
                        for (int k = 0; k < lobes.Length; k++)
                        {
                            float dx = u - lobes[k].x, dy = v - lobes[k].y, rad = lobes[k].z;
                            float q = 1f - (dx * dx + dy * dy) / (rad * rad);
                            if (q <= 0f) continue;
                            float h = Mathf.Sqrt(q) * rad;
                            float w = h * h * h;
                            nx += (dx / rad) * w;
                            ny += (dy / rad) * w;
                            sumW += w;
                            if (h > maxH) maxH = h;
                            accH += h;
                        }
                        if (maxH <= 0.001f) { px[(oy + y) * size + (ox + x)] = new Color(0.5f, 0.5f, 0f, 0f); continue; }

                        nx = Mathf.Clamp(nx / sumW * 0.85f, -0.92f, 0.92f);
                        ny = Mathf.Clamp(ny / sumW * 0.85f, -0.92f, 0.92f);
                        float edgeFade = Mathf.Clamp01((maxH - 0.02f) / 0.16f);
                        float alpha = edgeFade * edgeFade * (3f - 2f * edgeFade);
                        float edgeBox = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                        alpha *= Mathf.Clamp01((0.96f - edgeBox) / 0.08f);
                        float thickness = Mathf.Clamp01(accH * 1.15f);
                        px[(oy + y) * size + (ox + x)] = new Color(nx * 0.5f + 0.5f, ny * 0.5f + 0.5f, thickness, alpha);
                    }
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Crisp pressure shockwave: R = sharp incandescent leading rim, G = soft trailing wake, A = combined mask
        static Texture2D MakeShockwaveTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float ang = Mathf.Atan2(v, u);
                    float ripple = 0.014f * Mathf.Sin(ang * 10f) + 0.009f * Mathf.Cos(ang * 17f + 0.9f);
                    float rr = r + ripple;
                    float rim = Mathf.Clamp01(1f - Mathf.Abs(rr - 0.85f) / 0.065f);
                    rim = rim * rim;
                    float wake = rr < 0.85f ? Mathf.Clamp01((rr - 0.52f) / 0.33f) : Mathf.Clamp01((0.94f - rr) / 0.09f);
                    wake = wake * wake * (0.78f + 0.22f * Mathf.Sin(ang * 14f + r * 20f));
                    float alpha = Mathf.Clamp01(Mathf.Max(rim * 0.95f, wake * 0.38f));
                    px[y * n + x] = new Color(rim, wake, 1f, alpha);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeGlintTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float starX = Mathf.Clamp01(1f - Mathf.Abs(v) * 6.5f) * Mathf.Clamp01(1f - Mathf.Abs(u));
                    float starY = Mathf.Clamp01(1f - Mathf.Abs(u) * 6.5f) * Mathf.Clamp01(1f - Mathf.Abs(v));
                    float core = Mathf.Clamp01(1f - r * 2.2f);
                    float a = Mathf.Clamp01(Mathf.Max(core * core, Mathf.Max(starX, starY)));
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Daylight-readable glowing ember sprite: white-hot core + rich orange-red halo (alpha-blended so it pops over sunlit sky/sand)
        static Texture2D MakeEmberTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float core = Mathf.Clamp01(1f - r / 0.42f);
                    float ring = Mathf.Clamp01(1f - r / 0.92f);
                    Color c = Color.Lerp(new Color(1.0f, 0.36f, 0.06f, 1f), new Color(1.0f, 0.96f, 0.78f, 1f), core * core);
                    float a = Mathf.Clamp01(core * 0.95f + ring * ring * 0.72f);
                    px[y * n + x] = new Color(c.r, c.g, c.b, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeScorchTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v), a = Mathf.Atan2(v, u);
                    float rays = 0.72f + 0.13f * Mathf.Sin(a * 6f + 0.5f) + 0.09f * Mathf.Sin(a * 13f + 1.4f) + 0.05f * Mathf.Cos(a * 21f);
                    float mask = Mathf.Clamp01((rays - r) / 0.32f);
                    float soot = Mathf.Lerp(0.55f, 1.0f, Mathf.Clamp01(1f - r * 1.15f));
                    px[y * n + x] = new Color(soot, soot * 0.94f, soot * 0.88f, mask * mask * 0.62f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Shader FindShader(string shaderName, string resourceName)
        {
            var sh = Shader.Find(shaderName);
            if (sh == null && !string.IsNullOrEmpty(resourceName)) sh = Resources.Load<Shader>("Shaders/" + resourceName);
            return sh;
        }

        static Material MakeCustomMat(string shaderName, string resourceName, Texture2D tex, bool additiveFallback)
        {
            var sh = FindShader(shaderName, resourceName);
            if (sh != null) return new Material(sh) { mainTexture = tex };
            return ParticleMat(tex, additiveFallback);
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
            return new Material(sh) { mainTexture = tex };
        }

        ParticleSystem BuildEmbers(Material addMat)
        {
            var g = new GameObject("fx embers");
            g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = 150;
            main.startLifetime = 2.6f;
            main.gravityModifier = -0.14f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[]
                {
                    new GradientColorKey(EmberHot, 0f),
                    new GradientColorKey(FireGold, 0.25f),
                    new GradientColorKey(EmberDeep, 0.68f),
                    new GradientColorKey(new Color32(0x98, 0x22, 0x0A, 255), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.95f, 0f),
                    new GradientAlphaKey(1.0f, 0.20f),
                    new GradientAlphaKey(0.75f, 0.65f),
                    new GradientAlphaKey(0f, 1f)
                });
            col.color = grad;

            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 1.0f), new Keyframe(0.55f, 0.72f), new Keyframe(1f, 0.05f)));

            var lim = ps.limitVelocityOverLifetime;
            lim.enabled = true;
            lim.dampen = 0.06f;
            lim.limit = 3.2f;

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 1.65f;
            noise.frequency = 0.85f;
            noise.scrollSpeed = 0.45f;
            noise.quality = ParticleSystemNoiseQuality.Low;

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = addMat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play();
            return ps;
        }

        ParticleSystem Sys(string name, Material mat, float life, ParticleSystemRenderMode renderMode, int max, bool shrinkToZero, bool expandRing, float gravity, bool spin = false, int tilesX = 1, int tilesY = 1, bool animateFlipbook = false)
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
            if (spin)
            {
                bool keepUpright = name == "smoke" || name == "dust";
                main.startRotation = keepUpright
                    ? new ParticleSystem.MinMaxCurve(-0.45f, 0.45f)
                    : new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            }

            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;

            if (tilesX > 1 || tilesY > 1)
            {
                var tsa = ps.textureSheetAnimation;
                tsa.enabled = true;
                tsa.mode = ParticleSystemAnimationMode.Grid;
                tsa.numTilesX = tilesX;
                tsa.numTilesY = tilesY;
                tsa.animation = ParticleSystemAnimationType.WholeSheet;
                if (animateFlipbook)
                {
                    tsa.frameOverTime = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.88f, 0.99f), new Keyframe(1f, 0.99f)));
                    tsa.cycleCount = 1;
                }
                else
                {
                    tsa.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
                    tsa.startFrame = new ParticleSystem.MinMaxCurve(0f, 0.999f);
                }
            }

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            if (name == "fire")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1.0f, 0f), new GradientAlphaKey(0.88f, 0.28f), new GradientAlphaKey(0.46f, 0.68f), new GradientAlphaKey(0f, 1f) });
            }
            else if (name == "smoke" || name == "dust")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.92f, 0.90f, 0.88f), 1f) },
                    new[] { new GradientAlphaKey(0.0f, 0f), new GradientAlphaKey(1.0f, 0.08f), new GradientAlphaKey(0.86f, 0.44f), new GradientAlphaKey(0f, 1f) });
            }
            else if (name == "ring" || name == "groundRing")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.70f, 0.40f), new GradientAlphaKey(0f, 1f) });
            }
            else
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, name == "core" ? 0.30f : 0.36f), new GradientAlphaKey(0f, 1f) });
            }
            col.color = grad;

            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            if (expandRing)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.22f), new Keyframe(0.42f, 0.86f), new Keyframe(1f, 1.05f)));
            else if (shrinkToZero)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.60f, 0.68f), new Keyframe(1f, 0f)));
            else if (name == "fire")
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.28f, 1.02f), new Keyframe(0.75f, 1.18f), new Keyframe(1f, 1.05f)));
            else if (name == "smoke" || name == "dust")
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.36f), new Keyframe(0.38f, 0.96f), new Keyframe(1f, 1.26f)));
            else
                sz.enabled = false;

            if (spin)
            {
                var rot = ps.rotationOverLifetime;
                rot.enabled = true;
                bool keepUpright = name == "smoke" || name == "dust";
                rot.z = keepUpright ? new ParticleSystem.MinMaxCurve(-0.35f, 0.35f) : new ParticleSystem.MinMaxCurve(-2.2f, 2.2f);
            }

            if (name == "smoke" || name == "dust")
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = name == "smoke" ? 0.08f : 0.07f;
                lim.limit = 1.8f;
            }
            else if (name == "sparks")
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = 0.09f;
                lim.limit = 28f;
            }

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = renderMode;
            if (renderMode == ParticleSystemRenderMode.Stretch)
            {
                r.velocityScale = 0.085f;
                r.lengthScale = 1.75f;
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
            r.sharedMaterial = ParticleMat(softTex, additive: false);
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        void RefreshSceneRefs()
        {
            if (simRef == null) simRef = FindAnyObjectByType<Sim>();
            if (rigRef == null) rigRef = FindAnyObjectByType<CameraRig>();
            if (gameRef == null) gameRef = FindAnyObjectByType<Game>();
        }

        // ------------------------------------------------------------------ U-201 / U-223: Booster trajectory, silhouette & impact polish (100% visual-only)
        static Texture2D MakeBallXrayTex(int sz)
        {
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[sz * sz];
            float half = (sz - 1) * 0.5f;
            float invR = 1f / (half * 0.92f);
            for (int y = 0; y < sz; y++)
            {
                float dy = (y - half) * invR;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - half) * invR;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1.0f - r) / 0.08f);
                    // U-335: Clean glossy black sphere highlight for occluded X-ray pass (no old equator band)
                    float hl = Mathf.Clamp01(1f - Mathf.Sqrt((dx + 0.30f) * (dx + 0.30f) + (dy - 0.32f) * (dy - 0.32f)) * 1.45f);
                    byte v = (byte)Mathf.Clamp(Mathf.RoundToInt((0.36f + hl * hl * 0.64f) * 255f), 0, 255);
                    px[y * sz + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return tex;
        }

        // U-335 (F090): Soft feathered silver-white air-swoop ribbon texture (smooth vertical edges & tail fade, no X-ray bleed)
        static Texture2D MakeBallTrailTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float edge = Mathf.Sin(v * Mathf.PI);
                float streak = Mathf.Pow(edge, 1.35f) * (0.72f + 0.28f * Mathf.Abs(Mathf.Cos(v * Mathf.PI * 3f)));
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float tailFade = Mathf.SmoothStep(0f, 0.35f, u);
                    float headFade = 1f - Mathf.SmoothStep(0.84f, 1.0f, u);
                    float a = Mathf.Clamp01(streak * tailFade * headFade);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return tex;
        }

        static Mesh BuildBallChainMesh(int linkCount)
        {
            // Single-draw-call procedural forged-iron chain spanning local Y in [0, 1] with alternating 90-deg interlocking links
            int boxes = linkCount * 4;
            var verts = new Vector3[boxes * 24];
            var norms = new Vector3[boxes * 24];
            var uvs = new Vector2[boxes * 24];
            var tris = new int[boxes * 36];
            int vi = 0, ti = 0;

            void AddBox(Vector3 c, Vector3 half)
            {
                Vector3[] nList = { Vector3.forward, Vector3.back, Vector3.right, Vector3.left, Vector3.up, Vector3.down };
                Vector3[] uAxis = { Vector3.right, Vector3.left, Vector3.back, Vector3.forward, Vector3.right, Vector3.right };
                Vector3[] vAxis = { Vector3.up, Vector3.up, Vector3.up, Vector3.up, Vector3.back, Vector3.forward };
                for (int f = 0; f < 6; f++)
                {
                    Vector3 n = nList[f], ua = uAxis[f], va = vAxis[f];
                    Vector3 fc = c + new Vector3(n.x * half.x, n.y * half.y, n.z * half.z);
                    Vector3 du = new Vector3(ua.x * half.x, ua.y * half.y, ua.z * half.z);
                    Vector3 dv = new Vector3(va.x * half.x, va.y * half.y, va.z * half.z);
                    int b = vi;
                    verts[vi] = fc - du - dv; norms[vi] = n; uvs[vi] = new Vector2(0f, 0f); vi++;
                    verts[vi] = fc + du - dv; norms[vi] = n; uvs[vi] = new Vector2(1f, 0f); vi++;
                    verts[vi] = fc + du + dv; norms[vi] = n; uvs[vi] = new Vector2(1f, 1f); vi++;
                    verts[vi] = fc - du + dv; norms[vi] = n; uvs[vi] = new Vector2(0f, 1f); vi++;
                    tris[ti++] = b; tris[ti++] = b + 2; tris[ti++] = b + 1;
                    tris[ti++] = b; tris[ti++] = b + 3; tris[ti++] = b + 2;
                }
            }

            float step = 1f / linkCount;
            float linkHalfH = step * 0.62f;
            float barThickY = step * 0.14f;
            float linkW = 0.24f;
            float barThickXZ = 0.085f;
            for (int i = 0; i < linkCount; i++)
            {
                float cy = (i + 0.5f) * step;
                bool rot90 = (i & 1) == 1;
                if (!rot90)
                {
                    // Link plane in XY
                    AddBox(new Vector3(-linkW, cy, 0f), new Vector3(barThickXZ, linkHalfH, barThickXZ));
                    AddBox(new Vector3(linkW, cy, 0f), new Vector3(barThickXZ, linkHalfH, barThickXZ));
                    AddBox(new Vector3(0f, cy - linkHalfH + barThickY, 0f), new Vector3(linkW + barThickXZ, barThickY, barThickXZ));
                    AddBox(new Vector3(0f, cy + linkHalfH - barThickY, 0f), new Vector3(linkW + barThickXZ, barThickY, barThickXZ));
                }
                else
                {
                    // Interlocking link plane in ZY
                    AddBox(new Vector3(0f, cy, -linkW), new Vector3(barThickXZ, linkHalfH, barThickXZ));
                    AddBox(new Vector3(0f, cy, linkW), new Vector3(barThickXZ, linkHalfH, barThickXZ));
                    AddBox(new Vector3(0f, cy - linkHalfH + barThickY, 0f), new Vector3(barThickXZ, barThickY, linkW + barThickXZ));
                    AddBox(new Vector3(0f, cy + linkHalfH - barThickY, 0f), new Vector3(barThickXZ, barThickY, linkW + barThickXZ));
                }
            }
            var mesh = new Mesh { name = "WreckingBallChain3D" };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        void EnsureBoosterVisualAssets()
        {
            if (ballDiscTex == null) ballDiscTex = MakeBallXrayTex(128);
            if (ballTrailTex == null) ballTrailTex = MakeBallTrailTex(64, 64);
            if (boosterRibbonMat == null)
            {
                var sprSh = Shader.Find("Sprites/Default");
                var xraySh = FindShader("CityBlast/TntXray", "TntXray");
                // U-335 (F090): Normal depth-tested feathered ribbon (NO TntXray pass) so BallTrail NEVER draws through the front of the 3D ball
                boosterRibbonMat = new Material(sprSh) { mainTexture = ballTrailTex != null ? ballTrailTex : Texture2D.whiteTexture, renderQueue = 3015 };
                if (xraySh != null)
                {
                    // U-335: Bright silver occluded chain X-ray guide (no orange/yellow streak inside open-air silver links)
                    ballChainMat = new Material(xraySh) { mainTexture = Texture2D.whiteTexture, renderQueue = 3047 };
                    ballChainMat.SetColor("_Color", Color.white);
                    ballChainMat.SetColor("_XrayColor", new Color(0.76f, 0.84f, 0.94f, 0.56f));
                    ballChainMat.SetColor("_XrayRimColor", new Color(1.0f, 1.0f, 1.0f, 0.88f));
                    ballChainMat.SetFloat("_DetailMix", 0f);
                    ballChainMat.SetFloat("_XrayStrength", 0.78f);
                    ballChainMat.SetFloat("_VisibleStrength", 0f);
                    ballChainMat.SetFloat("_IgnoreSuppress", 1f);

                    // U-335 (Lead 23:10) + U-353: True 3D glossy occluded sphere behind unbroken walls (ZTest Greater).
                    // Keep alpha at 0.46 with soft specular + crisp silver rim so unbroken walls clearly read IN FRONT of the ball (never looking like the ball slid in front of intact walls).
                    var ballShX = FindShader("CityBlast/WreckingBallMetal", "WreckingBallMetal");
                    if (ballShX != null)
                    {
                        ballXrayMat = new Material(ballShX) { color = new Color32(0x10, 0x16, 0x22, 255), renderQueue = 3052 };
                        ballXrayMat.SetFloat("_Metallic", 0.0f);
                        ballXrayMat.SetFloat("_SpecPower", 48f);
                        ballXrayMat.SetFloat("_SpecBoost", 0.78f);
                        ballXrayMat.SetFloat("_BroadSpec", 0.15f);
                        ballXrayMat.SetFloat("_RimPower", 2.4f);
                        ballXrayMat.SetFloat("_RimStrength", 0.78f);
                        ballXrayMat.SetFloat("_Alpha", 0.46f);
                        ballXrayMat.SetFloat("_ZTest", 6f);  // UnityEngine.Rendering.CompareFunction.Greater
                        ballXrayMat.SetFloat("_ZWrite", 0f);

                        // F110 (Lead 02/01 07:15) + U-353: High-contrast dark-silver 3D occluded chain behind walls (ZTest Greater) so every link reads crisply over cream/yellow/brick towers while visibly stepping behind intact facades
                        ballChainXrayMat = new Material(ballShX) { color = new Color32(0x74, 0x84, 0x98, 255), renderQueue = 3049 };
                        ballChainXrayMat.SetFloat("_Metallic", 0.90f);
                        ballChainXrayMat.SetFloat("_SpecPower", 46f);
                        ballChainXrayMat.SetFloat("_SpecBoost", 1.25f);
                        ballChainXrayMat.SetFloat("_BroadSpec", 0.22f);
                        ballChainXrayMat.SetFloat("_RimPower", 3.2f);
                        ballChainXrayMat.SetFloat("_RimStrength", 0.22f);
                        ballChainXrayMat.SetFloat("_Alpha", 0.72f);
                        ballChainXrayMat.SetFloat("_ZTest", 6f);
                        ballChainXrayMat.SetFloat("_ZWrite", 0f);

                        ballShackleXrayMat = new Material(ballChainXrayMat) { renderQueue = 3053 };
                        ballShackleXrayMat.SetFloat("_Alpha", 0.56f);
                    }
                    else
                    {
                        ballXrayMat = new Material(xraySh) { mainTexture = ballDiscTex != null ? ballDiscTex : softTex, renderQueue = 3052 };
                        ballXrayMat.SetColor("_Color", Color.white);
                        ballXrayMat.SetColor("_XrayColor", new Color(0.06f, 0.08f, 0.11f, 0.84f));
                        ballXrayMat.SetColor("_XrayRimColor", new Color(0.90f, 0.96f, 1.0f, 1.0f));
                        ballXrayMat.SetFloat("_XrayRimPx", 3.6f);
                        ballXrayMat.SetFloat("_DetailMix", 0.45f);
                        ballXrayMat.SetFloat("_XrayStrength", 1f);
                        ballXrayMat.SetFloat("_VisibleStrength", 0f);
                        ballXrayMat.SetFloat("_IgnoreSuppress", 1f);
                    }
                }
                boosterBeamMat = new Material(sprSh) { renderQueue = 3023 };
            }
            if (ballIronMat == null)
            {
                var sh = FindShader("CityBlast/HybridCasualToy", "HybridCasualToy");
                if (sh == null) sh = Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
                var ballSh = FindShader("CityBlast/WreckingBallMetal", "WreckingBallMetal") ?? sh;

                // U-335 (Khai 01/01 22:10): Glossy jet-black demolition sphere + bright polished silver chain & top cap matching G2 icon
                ballIronMat = new Material(ballSh) { color = new Color32(0x0D, 0x10, 0x16, 255) };
                if (ballIronMat.HasProperty("_Metallic")) ballIronMat.SetFloat("_Metallic", 0.0f);
                if (ballIronMat.HasProperty("_SpecPower")) ballIronMat.SetFloat("_SpecPower", 72f);
                if (ballIronMat.HasProperty("_SpecBoost")) ballIronMat.SetFloat("_SpecBoost", 1.48f);
                if (ballIronMat.HasProperty("_BroadSpec")) ballIronMat.SetFloat("_BroadSpec", 0.26f);
                if (ballIronMat.HasProperty("_RimStrength")) ballIronMat.SetFloat("_RimStrength", 0.56f);
                if (ballIronMat.HasProperty("_SpecStrength")) ballIronMat.SetFloat("_SpecStrength", 0.95f);

                ballSteelMat = new Material(ballSh) { color = new Color32(0xAE, 0xBC, 0xCC, 255) };
                if (ballSteelMat.HasProperty("_Metallic")) ballSteelMat.SetFloat("_Metallic", 0.94f);
                if (ballSteelMat.HasProperty("_SpecPower")) ballSteelMat.SetFloat("_SpecPower", 46f);
                if (ballSteelMat.HasProperty("_SpecBoost")) ballSteelMat.SetFloat("_SpecBoost", 1.32f);
                if (ballSteelMat.HasProperty("_BroadSpec")) ballSteelMat.SetFloat("_BroadSpec", 0.22f);
                if (ballSteelMat.HasProperty("_RimStrength")) ballSteelMat.SetFloat("_RimStrength", 0.24f);
                if (ballSteelMat.HasProperty("_SpecStrength")) ballSteelMat.SetFloat("_SpecStrength", 0.84f);

                ballGoldMat = new Material(sh) { color = new Color32(0xE8, 0xAE, 0x36, 255) };
                if (ballGoldMat.HasProperty("_SpecStrength")) ballGoldMat.SetFloat("_SpecStrength", 0.34f);
                if (ballGoldMat.HasProperty("_HemiStrength")) ballGoldMat.SetFloat("_HemiStrength", 0.56f);
                skyBlueMat = new Material(sh) { color = new Color32(0x24, 0x6E, 0xE6, 255) };
                var unlit = Shader.Find("Unlit/Color");
                skyGlowMat = new Material(unlit != null ? unlit : sh) { color = new Color32(0xFF, 0x9C, 0x24, 255) };
            }
            if (ballTrailGo == null)
            {
                ballTrailGo = new GameObject("u201_ball_trail");
                ballTrailGo.transform.SetParent(transform, false);
                var mf = ballTrailGo.AddComponent<MeshFilter>();
                ballTrailMesh = new Mesh { name = "BallSwingTrail" };
                ballTrailMesh.MarkDynamic();
                mf.sharedMesh = ballTrailMesh;
                ballTrailMr = ballTrailGo.AddComponent<MeshRenderer>();
                ballTrailMr.sharedMaterial = boosterRibbonMat;
                ballTrailMr.shadowCastingMode = ShadowCastingMode.Off;
                ballTrailMr.receiveShadows = false;
                ballTrailGo.SetActive(false);
            }
            if (ballChainGo == null)
            {
                ballChainGo = new GameObject("u223_ball_chain3d");
                ballChainGo.transform.SetParent(transform, false);
                var mf = ballChainGo.AddComponent<MeshFilter>();
                ballChainMesh = BuildBallChainMesh(BallChainLinks);
                mf.sharedMesh = ballChainMesh;
                ballChainMr = ballChainGo.AddComponent<MeshRenderer>();
                ballChainMr.sharedMaterial = ballSteelMat;
                ballChainMr.shadowCastingMode = ShadowCastingMode.Off;
                ballChainMr.receiveShadows = false;
                if (ballChainXrayMat != null)
                {
                    ballChainXrayGo = new GameObject("u223_ball_chain3d_xray");
                    ballChainXrayGo.transform.SetParent(ballChainGo.transform, false);
                    var xmf = ballChainXrayGo.AddComponent<MeshFilter>();
                    xmf.sharedMesh = ballChainMesh;
                    var xmr = ballChainXrayGo.AddComponent<MeshRenderer>();
                    xmr.sharedMaterial = ballChainXrayMat;
                    xmr.shadowCastingMode = ShadowCastingMode.Off;
                    xmr.receiveShadows = false;
                }
                ballChainGo.SetActive(false);
            }
            if (skyBeamGo == null)
            {
                skyBeamGo = new GameObject("u201_sky_beam");
                skyBeamGo.transform.SetParent(transform, false);
                var mf = skyBeamGo.AddComponent<MeshFilter>();
                skyBeamMesh = new Mesh { name = "SkyStrikeBeam" };
                skyBeamMesh.MarkDynamic();
                mf.sharedMesh = skyBeamMesh;
                skyBeamMr = skyBeamGo.AddComponent<MeshRenderer>();
                skyBeamMr.sharedMaterial = boosterBeamMat;
                skyBeamMr.shadowCastingMode = ShadowCastingMode.Off;
                skyBeamMr.receiveShadows = false;
                skyBeamGo.SetActive(false);
            }
        }

        static GameObject AddVisualPart(PrimitiveType kind, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat)
        {
            var go = PrimMesh.Make(kind);   // U-300(5): CreatePrimitive logged a collider error per part on phones (stripped collider class)
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
            return go;
        }

        void DecorateBallVisual(Transform ball, LineRenderer chain)
        {
            EnsureBoosterVisualAssets();
            if (ball != null && ball.Find("u201_ball_vis") == null)
            {
                var origMr = ball.GetComponent<MeshRenderer>();
                if (origMr != null) origMr.enabled = false;
                float parentSc = Mathf.Max(0.5f, ball.localScale.x);
                // U-223: match visual diameter (~4.36 m) to physics core BallRc = 2.2 m (+30% diameter / 2.2x volume over old 3.3 m)
                // U-334 (Claude, size only): the diameter is Game.BallVisD (6.0 m, core BallRc 3.0 m); shackle, X-ray disc, trail and chain follow it
                float shellD = Game.BallVisD / parentSc;
                ballWorldRadius = Game.BallVisD * 0.5f;
                var vis = new GameObject("u201_ball_vis").transform;
                vis.SetParent(ball, false);
                trackedBallVis = vis;

                // U-335 (Khai 01/01 22:10): Smooth glossy black sphere + polished silver top cap & shackle (matches G2 icon, zero rivets/band)
                AddVisualPart(PrimitiveType.Sphere, "ironShell", vis, Vector3.zero, Vector3.one * shellD, ballIronMat);
                // Polished silver shoulder cap + twin clevis shackle + silver pin & top ring (tilts dynamically along chain toward pivot)
                AddVisualPart(PrimitiveType.Cylinder, "collar", vis, new Vector3(0f, shellD * 0.455f, 0f), new Vector3(shellD * 0.42f, shellD * 0.085f, shellD * 0.42f), ballSteelMat);
                AddVisualPart(PrimitiveType.Cube, "clevisL", vis, new Vector3(-shellD * 0.115f, shellD * 0.575f, 0f), new Vector3(shellD * 0.082f, shellD * 0.21f, shellD * 0.14f), ballSteelMat);
                AddVisualPart(PrimitiveType.Cube, "clevisR", vis, new Vector3(shellD * 0.115f, shellD * 0.575f, 0f), new Vector3(shellD * 0.082f, shellD * 0.21f, shellD * 0.14f), ballSteelMat);
                var pin = AddVisualPart(PrimitiveType.Cylinder, "clevisPin", vis, new Vector3(0f, shellD * 0.615f, 0f), new Vector3(shellD * 0.080f, shellD * 0.175f, shellD * 0.080f), ballSteelMat);
                pin.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                AddVisualPart(PrimitiveType.Sphere, "topRing", vis, new Vector3(0f, shellD * 0.675f, 0f), new Vector3(shellD * 0.18f, shellD * 0.15f, shellD * 0.18f), ballSteelMat);

                // U-335: True 3D glossy black occluded sphere (keeps studio specular + silver rim while punching inside/behind buildings)
                if (ballXrayMat != null)
                {
                    var xGo = AddVisualPart(PrimitiveType.Sphere, "u201_ball_xray", vis, Vector3.zero, Vector3.one * shellD, ballXrayMat);
                    trackedBallXray = xGo.transform;
                }
                if (ballShackleXrayMat != null)
                {
                    var shX = new GameObject("u201_shackle_xray").transform;
                    shX.SetParent(vis, false);
                    AddVisualPart(PrimitiveType.Cylinder, "collarX", shX, new Vector3(0f, shellD * 0.455f, 0f), new Vector3(shellD * 0.42f, shellD * 0.085f, shellD * 0.42f), ballShackleXrayMat);
                    AddVisualPart(PrimitiveType.Cube, "clevisLX", shX, new Vector3(-shellD * 0.115f, shellD * 0.575f, 0f), new Vector3(shellD * 0.082f, shellD * 0.21f, shellD * 0.14f), ballShackleXrayMat);
                    AddVisualPart(PrimitiveType.Cube, "clevisRX", shX, new Vector3(shellD * 0.115f, shellD * 0.575f, 0f), new Vector3(shellD * 0.082f, shellD * 0.21f, shellD * 0.14f), ballShackleXrayMat);
                    var pinX = AddVisualPart(PrimitiveType.Cylinder, "clevisPinX", shX, new Vector3(0f, shellD * 0.615f, 0f), new Vector3(shellD * 0.080f, shellD * 0.175f, shellD * 0.080f), ballShackleXrayMat);
                    pinX.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    AddVisualPart(PrimitiveType.Sphere, "topRingX", shX, new Vector3(0f, shellD * 0.675f, 0f), new Vector3(shellD * 0.18f, shellD * 0.15f, shellD * 0.18f), ballShackleXrayMat);
                    trackedBallShackleXray = shX;
                }
            }
            if (chain != null)
            {
                if (ballChainXrayMat != null)
                {
                    // F110: 3D occluded silver chain replaces the thin 2 px LineRenderer thread (keep component/positions intact for GetPosition(0) & benches)
                    chain.enabled = false;
                }
                else
                {
                    // Fallback if WreckingBallMetal shader unavailable
                    if (ballChainMat != null) chain.sharedMaterial = ballChainMat;
                    chain.startWidth = 0.15f * BallSizeK;
                    chain.endWidth = 0.14f * BallSizeK;
                    chain.startColor = new Color32(0xD8, 0xE4, 0xF2, 255);
                    chain.endColor = new Color32(0xF4, 0xF8, 0xFF, 255);
                }
            }
        }

        void DecorateSkyVisual(Transform bomb)
        {
            EnsureBoosterVisualAssets();
            if (bomb == null || bomb.Find("u201_sky_vis") != null) return;
            var origMr = bomb.GetComponent<MeshRenderer>();
            if (origMr != null) origMr.enabled = false;
            var vis = new GameObject("u201_sky_vis").transform;
            vis.SetParent(bomb, false);
            // High-contrast oversized cobalt-gold comet/strike shell (0 collider, auto-destroyed with bomb)
            AddVisualPart(PrimitiveType.Capsule, "body", vis, Vector3.zero, new Vector3(2.6f, 2.2f, 2.6f), skyBlueMat);
            AddVisualPart(PrimitiveType.Cylinder, "stripe", vis, new Vector3(0f, 0.35f, 0f), new Vector3(2.72f, 0.38f, 2.72f), ballGoldMat);
            AddVisualPart(PrimitiveType.Sphere, "noseGlow", vis, new Vector3(0f, -1.85f, 0f), new Vector3(2.35f, 2.35f, 2.35f), skyGlowMat);
            AddVisualPart(PrimitiveType.Cube, "finX", vis, new Vector3(0f, 1.45f, 0f), new Vector3(4.2f, 1.4f, 0.35f), ballGoldMat);
            AddVisualPart(PrimitiveType.Cube, "finZ", vis, new Vector3(0f, 1.45f, 0f), new Vector3(0.35f, 1.4f, 4.2f), ballGoldMat);
        }

        bool FindOccludedFacadeFront(Vector3 camPos, Vector3 hit, out Vector3 facadeFront)
        {
            facadeFront = hit;
            if (simRef == null || simRef.blocks == null) return false;
            Vector3 seg = hit - camPos;
            float hitDist = seg.magnitude;
            if (hitDist < 4f) return false;
            Vector3 dir = seg / hitDist;
            Ray ray = new Ray(camPos, dir);
            float nearestT = hitDist;
            bool occluded = false;
            var blocks = simRef.blocks;
            for (int i = 0; i < blocks.Count; i++)
            {
                var b = blocks[i];
                if (b == null || b.dead) continue;
                Bounds bnd = (b.mr != null && b.mr.enabled)
                    ? b.mr.bounds
                    : new Bounds(b.P, b.half * 2.2f);
                bnd.Expand(0.8f);
                if (bnd.IntersectRay(ray, out float d) && d > 2f && d < hitDist - 2.0f && d < nearestT)
                {
                    nearestT = d;
                    occluded = true;
                }
            }
            if (!occluded) return false;
            facadeFront = camPos + dir * Mathf.Max(2f, nearestT - 3.6f);
            return true;
        }

        void EmitBallImpactVfx(Vector3 hit)
        {
            if (ballImpacted) return;
            ballImpacted = true;
            ballHitBursts = 1;
            RefreshSceneRefs();
            var cam = Camera.main;
            Vector3 camPos = cam != null ? cam.transform.position : hit + Vector3.back * 50f;
            Vector3 toCam = (camPos - hit).normalized;
            Vector3 front = hit + toCam * 1.8f + Vector3.up * 0.9f;
            Vector3 fwd = ballSwingFwd.sqrMagnitude > 0.01f ? ballSwingFwd : -toCam;

            // U-223: Heavy front-to-back breach impact — crisp flash, double shockwave, directional iron-smash sparks & dust plume
            Emit(core, front, Vector3.zero, 12.8f, 0.26f, FireHot);
            Emit(glints, front + Vector3.up * 0.6f, Vector3.zero, 14.5f, 0.24f, FireHot);
            Emit(fire, front, Vector3.up * 2.4f + fwd * 2.2f, 8.2f, 0.38f, Color.white);
            Emit(ring, front, Vector3.zero, 20.5f, 0.44f, new Color(FireHot.r, FireHot.g, FireHot.b, 0.96f));
            Emit(ring, front + Vector3.up * 1.2f, Vector3.zero, 26.5f, 0.52f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.86f));
            Emit(groundRing, new Vector3(hit.x, Mathf.Max(0.10f, hit.y * 0.2f), hit.z), Vector3.zero, 17.5f, 0.48f, new Color(DustRingCol.r, DustRingCol.g, DustRingCol.b, 0.84f));

            // If impact is behind a tall foreground facade (e.g. L20 twin stone towers), project a shock-transfer burst onto the front facade so impact force is unmistakable
            if (FindOccludedFacadeFront(camPos, hit, out Vector3 facadeP))
            {
                Vector3 fp = facadeP + Vector3.up * 0.8f;
                Emit(core, fp, Vector3.zero, 9.6f, 0.26f, FireHot);
                Emit(glints, fp + Vector3.up * 0.4f, Vector3.zero, 12.0f, 0.25f, FireHot);
                Emit(fire, fp, Vector3.up * 1.6f, 6.8f, 0.38f, Color.white);
                Emit(ring, fp, Vector3.zero, 20.5f, 0.46f, new Color(FireHot.r, FireHot.g, FireHot.b, 0.96f));
                Emit(ring, fp + Vector3.up * 0.8f, Vector3.zero, 27.5f, 0.54f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.86f));
                int fSp = N(20);
                for (int i = 0; i < fSp; i++)
                {
                    var d = Random.onUnitSphere;
                    d.y = Mathf.Abs(d.y) * 0.7f + 0.15f;
                    Emit(sparks, fp + Random.insideUnitSphere * 0.6f, (d.normalized + toCam * 0.45f).normalized * Random.Range(11f, 22f),
                        Random.Range(0.24f, 0.40f), Random.Range(0.32f, 0.56f), Color.Lerp(FireHot, FireOrange, Random.value));
                }
                int fDust = N(8);
                for (int i = 0; i < fDust; i++)
                {
                    var dc = Color.Lerp(SmokeWarm, DustA, Random.value * 0.6f); dc.a = 0.78f;
                    Emit(smoke, fp + Random.insideUnitSphere * 1.1f, new Vector3(Random.Range(-3.4f, 3.4f), Random.Range(2.0f, 5.2f), Random.Range(-3.4f, 3.4f)),
                        Random.Range(3.2f, 5.2f), Random.Range(0.70f, 1.15f), dc);
                }
            }

            int spN = N(32);
            for (int i = 0; i < spN; i++)
            {
                var d = Random.onUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.80f + 0.18f;
                Vector3 vdir = (i % 3 == 0 ? (d.normalized + fwd * 0.65f) : (d.normalized + toCam * 0.35f)).normalized;
                Emit(sparks, front + Random.insideUnitSphere * 0.9f, vdir * Random.Range(13f, 26f),
                    Random.Range(0.22f, 0.40f), Random.Range(0.32f, 0.60f), Color.Lerp(FireHot, FireOrange, Random.value));
            }
            // U-335: Sample nearest building block so dust & directional smash chunks match real building material color
            Member nearHit = FindNearestMember(hit, ballWorldRadius * 2.6f, false);
            MatClass hitMc = nearHit != null ? Classify(nearHit) : MatClass.Concrete;
            Color hitMatCol = nearHit != null ? EffectiveBlockColor(nearHit, DustA) : DustA;
            Color hitDustCol = Color.Lerp(hitMatCol, SmokeWarm, 0.24f);

            int dustN = N(14);
            for (int i = 0; i < dustN; i++)
            {
                var dc = Color.Lerp(hitDustCol, hitMatCol, Random.value * 0.55f); dc.a = 0.84f;
                Emit(smoke, front + Random.insideUnitSphere * 1.6f,
                    fwd * Random.Range(2.2f, 5.8f) + new Vector3(Random.Range(-3.8f, 3.8f), Random.Range(2.4f, 6.8f), Random.Range(-3.8f, 3.8f)),
                    Random.Range(3.6f, 6.2f), Random.Range(0.75f, 1.25f), dc);
            }
            // Directional chunky material debris launched along swing direction (visual-only pooled chunks, 0 physics)
            SpawnMaterialDebrisBurst(hit + fwd * 0.6f, hitMc, hitMatCol, N(16), 8f, 19f, 3.5f, 10.5f, 1.28f, 1.4f, fwd * 12f);
            if (!reduceMotion)
            {
                if (Hud.I != null) Hud.I.Flash(0.24f);
                if (rigRef != null) rigRef.SmallBoom(0.55f);
            }
        }

        void EmitBallPenetrateVfx(Vector3 hit)
        {
            // U-223: Secondary crunch bursts as the heavy ball smashes all the way through interior walls along its full arc
            ballHitBursts++;
            RefreshSceneRefs();
            var cam = Camera.main;
            Vector3 toCam = cam != null ? (cam.transform.position - hit).normalized : Vector3.back;
            Vector3 fwd = ballSwingFwd.sqrMagnitude > 0.01f ? ballSwingFwd : -toCam;
            Vector3 p = hit + toCam * 1.1f + Vector3.up * 0.5f;

            Emit(core, p, Vector3.zero, 7.6f, 0.18f, FireHot);
            Emit(ring, p, Vector3.zero, 12.8f, 0.34f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.82f));
            int spN = N(14);
            for (int i = 0; i < spN; i++)
            {
                var d = Random.onUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.72f + 0.12f;
                Emit(sparks, p + Random.insideUnitSphere * 0.8f, (d.normalized + fwd * 0.65f).normalized * Random.Range(10f, 21f),
                    Random.Range(0.20f, 0.34f), Random.Range(0.24f, 0.44f), Color.Lerp(FireHot, FireGold, Random.value));
            }
            Member nearPen = FindNearestMember(hit, ballWorldRadius * 2.4f, false);
            MatClass penMc = nearPen != null ? Classify(nearPen) : MatClass.Concrete;
            Color penMatCol = nearPen != null ? EffectiveBlockColor(nearPen, DustA) : DustA;
            Color penDustCol = Color.Lerp(penMatCol, SmokeWarm, 0.24f);
            int dustN = N(6);
            for (int i = 0; i < dustN; i++)
            {
                var dc = Color.Lerp(penDustCol, penMatCol, Random.value * 0.55f); dc.a = 0.78f;
                Emit(smoke, p + Random.insideUnitSphere * 1.1f,
                    fwd * Random.Range(2.4f, 5.4f) + new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(1.6f, 4.6f), Random.Range(-2.6f, 2.6f)),
                    Random.Range(2.9f, 4.8f), Random.Range(0.58f, 0.95f), dc);
            }
            SpawnMaterialDebrisBurst(hit + fwd * 0.5f, penMc, penMatCol, N(8), 7f, 16f, 2.5f, 8.5f, 1.18f, 1.2f, fwd * 10f);
            if (!reduceMotion && rigRef != null)
                rigRef.SmallBoom(0.20f);
        }

        void EmitSkyImpactVfx(Vector3 top)
        {
            if (skyImpactTriggered) return;
            skyImpactTriggered = true;
            skyImpactFade = 0.72f;
            skyTargetPos = top;
            EnsureBoosterVisualAssets();

            // Multi-tier towering fireball & shockwaves rising above roof/spires so Sky Strike is unmistakable on tall buildings (e.g. L20)
            Emit(core, top + Vector3.up * 3.8f, Vector3.zero, 17.5f, 0.34f, FireHot);
            Emit(glints, top + Vector3.up * 5.6f, Vector3.zero, 19.0f, 0.32f, FireHot);
            for (int k = 0; k < 4; k++)
            {
                float yOff = 2.0f + k * 3.5f;
                Emit(fire, top + Vector3.up * yOff, Vector3.up * (3.0f + k * 1.4f), 11.2f - k * 1.3f, 0.50f + k * 0.06f, Color.white);
            }
            Emit(ring, top + Vector3.up * 4.2f, Vector3.zero, 23.0f, 0.52f, new Color(FireHot.r, FireHot.g, FireHot.b, 0.96f));
            Emit(ring, top + Vector3.up * 7.2f, Vector3.zero, 30.0f, 0.58f, new Color(FireOrange.r, FireOrange.g, FireOrange.b, 0.88f));
            Emit(groundRing, top + Vector3.up * 0.8f, Vector3.zero, 22.0f, 0.52f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.84f));

            int spN = N(36);
            for (int i = 0; i < spN; i++)
            {
                var d = Random.onUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.9f + 0.52f;
                Emit(sparks, top + Vector3.up * Random.Range(1.0f, 7.5f) + Random.insideUnitSphere * 1.4f, d.normalized * Random.Range(15f, 30f),
                    Random.Range(0.26f, 0.44f), Random.Range(0.42f, 0.72f), Color.Lerp(FireHot, FireOrange, Random.value));
            }
            EmitEmbersBurst(top + Vector3.up * 4.5f, 5.2f, 1.6f, N(22));
        }

        void UpdateBallTrailMesh(float alphaMul)
        {
            if (ballTrailGo == null || ballTrailMesh == null) return;
            int n = ballTrailPts.Count;
            if (n < 2 || alphaMul <= 0.01f) { ballTrailGo.SetActive(false); return; }
            var cam = Camera.main;
            Vector3 camPos = cam != null ? cam.transform.position : Vector3.back * 50f;
            Vector3 camRight = cam != null ? cam.transform.right : Vector3.right;
            Vector3 prevSide = camRight;
            float rmAlpha = reduceMotion ? 0.65f : 1.0f;
            float rmWidth = reduceMotion ? 0.65f : 1.0f;
            int vi = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)(n - 1);
                Vector3 p = ballTrailPts[i];
                Vector3 tang = i == 0 ? (ballTrailPts[1] - p) : (i == n - 1 ? (p - ballTrailPts[i - 1]) : (ballTrailPts[i + 1] - ballTrailPts[i - 1]));
                if (tang.sqrMagnitude < 1e-6f) tang = Vector3.down;
                Vector3 tangN = tang.normalized;
                Vector3 toCam = (camPos - p).normalized;
                // U-223: Front-to-back swing can align tangent with view ray; blend toward camera right so the sweeping arc never pinches or twists
                Vector3 cross = Vector3.Cross(tangN, toCam);
                float crossMag = cross.magnitude;
                Vector3 side;
                if (crossMag < 0.05f) side = camRight;
                else
                {
                    Vector3 cn = cross / crossMag;
                    if (Vector3.Dot(cn, prevSide) < 0f) cn = -cn;
                    float w = Mathf.Clamp01((crossMag - 0.05f) / 0.40f);
                    side = Vector3.Lerp(camRight, cn, w).normalized;
                }
                if (Vector3.Dot(side, prevSide) < 0f) side = -side;
                prevSide = side;

                // U-335 (F090): Anchor ribbon cleanly behind trailing face of the 6.0 m sphere so wake never cuts into or across the glossy ball
                Vector3 rp = p - tangN * (ballWorldRadius * 0.88f * u);
                float halfW = Mathf.Lerp(0.32f, 1.72f, Mathf.Pow(u, 1.25f)) * rmWidth * BallSizeK;
                ballRibbonVerts[vi] = rp + side * halfW;
                ballRibbonVerts[vi + 1] = rp - side * halfW;
                ballRibbonUvs[vi] = new Vector2(u, 0f);
                ballRibbonUvs[vi + 1] = new Vector2(u, 1f);

                // Sleek cool silver-white motion swoop matching G2 icon
                Color c = Color.Lerp(new Color(0.76f, 0.86f, 0.98f, 1f), Color.white, Mathf.Pow(u, 1.15f));
                byte a = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Pow(u, 0.75f) * alphaMul * rmAlpha * 195f), 0, 255);
                var c32 = new Color32((byte)Mathf.RoundToInt(c.r * 255f), (byte)Mathf.RoundToInt(c.g * 255f), (byte)Mathf.RoundToInt(c.b * 255f), a);
                ballRibbonCols[vi] = c32;
                ballRibbonCols[vi + 1] = c32;
                vi += 2;
            }
            int ti = 0;
            for (int i = 0; i < n - 1; i++)
            {
                int b = i * 2;
                ballRibbonTris[ti++] = b; ballRibbonTris[ti++] = b + 2; ballRibbonTris[ti++] = b + 1;
                ballRibbonTris[ti++] = b + 1; ballRibbonTris[ti++] = b + 2; ballRibbonTris[ti++] = b + 3;
            }
            ballTrailMesh.Clear();
            ballTrailMesh.SetVertices(ballRibbonVerts, 0, vi);
            ballTrailMesh.SetUVs(0, ballRibbonUvs, 0, vi);
            ballTrailMesh.SetColors(ballRibbonCols, 0, vi);
            ballTrailMesh.SetTriangles(ballRibbonTris, 0, ti, 0);
            ballTrailMesh.RecalculateBounds();
            ballTrailGo.SetActive(true);
        }

        void UpdateSkyBeamMesh(Vector3 botPos, float topHeight, float innerHalfW, float outerHalfW, float alpha)
        {
            if (skyBeamGo == null || skyBeamMesh == null) return;
            if (alpha <= 0.01f) { skyBeamGo.SetActive(false); return; }
            var cam = Camera.main;
            Vector3 toCam = cam != null ? (cam.transform.position - botPos) : Vector3.back;
            toCam.y = 0f;
            if (toCam.sqrMagnitude < 1e-5f) toCam = Vector3.back;
            Vector3 right = Vector3.Cross(Vector3.up, toCam.normalized).normalized;
            Vector3 topPos = botPos + Vector3.up * topHeight;

            // Outer blazing orange plasma column (verts 0..3)
            skyBeamVerts[0] = botPos - right * outerHalfW;
            skyBeamVerts[1] = botPos + right * outerHalfW;
            skyBeamVerts[2] = topPos + right * (outerHalfW * 0.55f);
            skyBeamVerts[3] = topPos - right * (outerHalfW * 0.55f);
            byte aOutBot = (byte)Mathf.Clamp(Mathf.RoundToInt(alpha * 215f), 0, 255);
            // F076: Feather top of Sky Strike column to 0 alpha so it dissolves cleanly into sky instead of cutting behind the top progress bar
            byte aOutTop = 0;
            skyBeamCols[0] = skyBeamCols[1] = new Color32(255, 130, 32, aOutBot);
            skyBeamCols[2] = skyBeamCols[3] = new Color32(255, 198, 70, aOutTop);

            // Inner white-gold incandescent core (verts 4..7)
            Vector3 fOff = toCam.normalized * 0.12f;
            skyBeamVerts[4] = botPos + fOff - right * innerHalfW;
            skyBeamVerts[5] = botPos + fOff + right * innerHalfW;
            skyBeamVerts[6] = topPos + fOff + right * (innerHalfW * 0.45f);
            skyBeamVerts[7] = topPos + fOff - right * (innerHalfW * 0.45f);
            byte aInBot = (byte)Mathf.Clamp(Mathf.RoundToInt(alpha * 250f), 0, 255);
            byte aInTop = 0;
            skyBeamCols[4] = skyBeamCols[5] = new Color32(255, 252, 224, aInBot);
            skyBeamCols[6] = skyBeamCols[7] = new Color32(255, 232, 148, aInTop);

            skyBeamMesh.Clear();
            skyBeamMesh.SetVertices(skyBeamVerts);
            skyBeamMesh.SetColors(skyBeamCols);
            skyBeamMesh.SetTriangles(SkyBeamTris, 0);
            skyBeamMesh.RecalculateBounds();
            skyBeamGo.SetActive(true);
        }

        void UpdateBoosterVisuals()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (gameRef == null) gameRef = FindAnyObjectByType<Game>();
            bool inBooster = gameRef != null && gameRef.phase == Game.Phase.Booster;

            if (inBooster && (trackedBall == null || trackedSky == null))
            {
                var gt = gameRef.transform;
                int cc = gt.childCount;
                Transform foundChain = null, foundBall = null, foundSky = null;
                for (int i = cc - 1; i >= 0; i--)
                {
                    var ch = gt.GetChild(i);
                    if (ch == null) continue;
                    string nm = ch.name;
                    if (nm == "BallChain") foundChain = ch;
                    else if (nm == "Sphere" && ch.localScale.x >= 1.4f && ch.localScale.x <= 3.5f) foundBall = ch;
                    else if (nm == "Capsule" && Mathf.Abs(ch.localScale.x - 0.8f) < 0.15f && Mathf.Abs(ch.localScale.y - 1.2f) < 0.2f) foundSky = ch;
                }
                if (foundBall != null && foundBall != trackedBall)
                {
                    trackedBall = foundBall;
                    trackedBallVis = null;
                    trackedBallXray = null;
                    trackedBallShackleXray = null;
                    trackedChain = foundChain != null ? foundChain.GetComponent<LineRenderer>() : null;
                    ballImpacted = false;
                    ballRetracting = false;
                    ballHitBursts = 0;
                    ballElapsed = 0f;
                    ballTrailFade = 0f;
                    ballSparkAcc = 0f;
                    ballPrevPos = foundBall.position;
                    var mc = Camera.main;
                    ballSwingFwd = mc != null ? mc.transform.forward : Vector3.forward;
                    ballSwingFwd.y = 0f;
                    if (ballSwingFwd.sqrMagnitude > 1e-4f) ballSwingFwd.Normalize(); else ballSwingFwd = Vector3.forward;
                    ballTrailPts.Clear();
                    if (foundBall.position.sqrMagnitude > 0.01f) ballTrailPts.Add(foundBall.position);
                    DecorateBallVisual(trackedBall, trackedChain);
                }
                if (foundSky != null && foundSky != trackedSky)
                {
                    trackedSky = foundSky;
                    skyActive = true;
                    skyImpactTriggered = false;
                    skyElapsed = 0f;
                    skyImpactFade = 0f;
                    skySparkAcc = 0f;
                    skyTargetPos = foundSky.position - Vector3.up * 28f;
                    DecorateSkyVisual(trackedSky);
                    Emit(groundRing, skyTargetPos + Vector3.up * 0.4f, Vector3.zero, 11.0f, 0.42f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.85f));
                }
            }

            // 1) Update Wrecking Ball 3D chain, pendulum tilt, full-arc trail, occluded X-ray & impact/penetration tracking
            if (trackedBall != null)
            {
                ballElapsed += dt;
                Vector3 bp = trackedBall.position;
                Vector3 delta = bp - ballPrevPos;

                // Orient 3D forged-iron ball shackle & 3D interlocking chain links directly toward the crane pivot every frame
                if (trackedChain != null && trackedChain.positionCount >= 2)
                {
                    Vector3 pivot = trackedChain.GetPosition(0);
                    Vector3 toPivot = pivot - bp;
                    float dist = toPivot.magnitude;
                    if (dist > 0.25f)
                    {
                        Vector3 upDir = toPivot / dist;
                        if (trackedBallVis != null)
                            trackedBallVis.rotation = Quaternion.FromToRotation(Vector3.up, upDir);
                        if (ballChainGo != null)
                        {
                            // U-334 (Claude, size only): the chain's top is now off the top of the screen (Game.ChainTopH), tens of m
                            // away: the links keep one size (BallChainPitch, scaled with the ball) instead of 12 links stretched over
                            // the whole length; the chain runs from the shackle past its top (the part beyond is off-screen)
                            float startOff = Mathf.Min(dist * 0.45f, ballWorldRadius * 1.24f);
                            float runLen = Mathf.Max(BallChainLinks * BallChainPitch * BallSizeK, dist - startOff);
                            ballChainGo.transform.position = bp + upDir * startOff;
                            ballChainGo.transform.rotation = Quaternion.FromToRotation(Vector3.up, upDir);
                            ballChainGo.transform.localScale = new Vector3(1.12f * BallSizeK, runLen, 1.12f * BallSizeK);
                            if (ballChainXrayGo != null)
                            {
                                var camChain = Camera.main;
                                Vector3 camBias = camChain != null ? -camChain.transform.forward * 0.05f : Vector3.zero;
                                ballChainXrayGo.transform.position = ballChainGo.transform.position + camBias;
                            }
                            ballChainGo.SetActive(true);
                        }
                    }
                    else if (ballChainGo != null) ballChainGo.SetActive(false);
                }
                else if (ballChainGo != null) ballChainGo.SetActive(false);

                if (trackedBallXray != null && Camera.main != null)
                {
                    var camT = Camera.main.transform;
                    if (ballXrayMat != null && ballXrayMat.HasProperty("_ZTest"))
                    {
                        // F110: Tiny 8 cm camera bias avoids ZTest Greater self-z-fighting on the 3D sphere in open air without perspective drift behind towers
                        trackedBallXray.position = bp - camT.forward * 0.08f;
                        trackedBallXray.rotation = trackedBallVis != null ? trackedBallVis.rotation : Quaternion.identity;
                    }
                    else
                    {
                        trackedBallXray.position = bp - camT.forward * (ballWorldRadius + 0.28f);
                        trackedBallXray.rotation = camT.rotation;
                    }
                }
                if (trackedBallShackleXray != null && Camera.main != null)
                    trackedBallShackleXray.position = bp - Camera.main.transform.forward * 0.06f;

                if (!ballRetracting)
                {
                    // Full-arc U-223 swing advances monotonically along +ballSwingFwd until th = +70 deg, then retracts backward along -ballSwingFwd
                    if (ballElapsed >= 0.45f && Vector3.Dot(delta, ballSwingFwd) < -0.04f)
                    {
                        ballRetracting = true;
                        ballTrailFade = 0.58f;
                    }
                    else if (ballElapsed >= 1.45f)
                    {
                        ballRetracting = true;
                        ballTrailFade = 0.58f;
                    }
                }

                if (!ballRetracting)
                {
                    if (bp.sqrMagnitude > 0.01f && (ballTrailPts.Count == 0 || (bp - ballTrailPts[ballTrailPts.Count - 1]).sqrMagnitude > 0.14f))
                    {
                        if (ballTrailPts.Count >= MaxBallTrailPts) ballTrailPts.RemoveAt(0);
                        ballTrailPts.Add(bp);
                    }
                    ballSparkAcc += dt;
                    float sparkPeriod = ballImpacted ? 0.018f : 0.028f;
                    if (ballSparkAcc >= sparkPeriod && bp.sqrMagnitude > 0.01f)
                    {
                        ballSparkAcc = 0f;
                        Vector3 spVel = (ballImpacted ? ballSwingFwd * 4.5f : Vector3.zero) + Vector3.up * Random.Range(1.2f, 3.6f) + Random.insideUnitSphere * 3.0f;
                        Emit(sparks, bp + Random.insideUnitSphere * (ballWorldRadius * 0.42f), spVel,
                            Random.Range(0.20f, 0.34f), Random.Range(0.22f, 0.40f), Color.Lerp(FireHot, FireGold, Random.value));
                    }
                    UpdateBallTrailMesh(0.96f);
                }
                else
                {
                    ballTrailFade = Mathf.Max(0f, ballTrailFade - dt);
                    UpdateBallTrailMesh(ballTrailFade / 0.58f);
                }
                ballPrevPos = bp;
            }
            else
            {
                if (ballChainGo != null && ballChainGo.activeSelf) ballChainGo.SetActive(false);
                if (ballTrailFade > 0f)
                {
                    ballTrailFade = Mathf.Max(0f, ballTrailFade - dt);
                    UpdateBallTrailMesh(ballTrailFade / 0.58f);
                    if (ballTrailFade <= 0f) ballTrailPts.Clear();
                }
                else if (ballTrailGo != null && ballTrailGo.activeSelf)
                {
                    ballTrailGo.SetActive(false);
                    ballTrailPts.Clear();
                }
            }

            // 2) Update Sky Strike lock-on beam, blazing comet descent & lingering vertical impact column
            if (skyActive)
            {
                if (trackedSky != null)
                {
                    skyElapsed += dt;
                    Vector3 sp = trackedSky.position;
                    bool dropping = sp.y < skyTargetPos.y + 27.6f;
                    float rmH = reduceMotion ? 0.65f : 1.0f;
                    if (!dropping)
                    {
                        float pulse = reduceMotion ? 0.52f : (0.42f + 0.22f * Mathf.Sin(skyElapsed * 28f));
                        UpdateSkyBeamMesh(skyTargetPos, 34f * rmH, 0.55f, 1.55f, pulse);
                    }
                    else
                    {
                        UpdateSkyBeamMesh(sp, 32f * rmH, 1.35f, 3.2f, 0.92f);
                        skySparkAcc += dt;
                        if (skySparkAcc >= 0.022f)
                        {
                            skySparkAcc = 0f;
                            Emit(fire, sp + Vector3.up * 1.8f, Vector3.up * 4.5f, Random.Range(2.8f, 4.4f), 0.28f, Color.white);
                            Emit(sparks, sp + Random.insideUnitSphere * 0.8f, Vector3.up * Random.Range(5f, 11f) + Random.insideUnitSphere * 3f,
                                Random.Range(0.20f, 0.36f), Random.Range(0.25f, 0.45f), Color.Lerp(FireHot, FireOrange, Random.value));
                        }
                    }
                }
                else
                {
                    if (!skyImpactTriggered) EmitSkyImpactVfx(skyTargetPos);
                    skyImpactFade = Mathf.Max(0f, skyImpactFade - dt);
                    float u = skyImpactFade / 0.72f;
                    float ease = Mathf.Pow(u, 0.75f);
                    float rmH = reduceMotion ? 0.65f : 1.0f;
                    UpdateSkyBeamMesh(skyTargetPos, 36f * rmH, Mathf.Lerp(0.45f, 3.0f, ease), Mathf.Lerp(1.1f, 7.4f, ease), Mathf.Pow(u, 0.65f));
                    if (skyImpactFade <= 0f) { skyActive = false; if (skyBeamGo != null) skyBeamGo.SetActive(false); }
                }
            }
        }

        // Complete 36-level material classifier (U-79: separates RoofTile from Timber & maps all 45 L01-L36 keys)
        MatClass Classify(Member m)
        {
            if (m == null) return MatClass.Concrete;
            if (m.def != null)
            {
                string dk = m.def.key ?? "";
                if (dk == "g7uBkCore" || dk == "g7uCsCore" || dk == "g7uGwPier" || dk == "g7uGwWall" || dk == "bk" || dk == "bkw" || dk == "a1mdB" || dk == "g7uPtCore" || dk == "g7uXcCrown")
                {
                    if (simRef == null) RefreshSceneRefs();
                    if (simRef != null && simRef.L != null && simRef.L.name != null)
                    {
                        if (dk == "g7uPtCore" && simRef.L.slot == 41
                            && simRef.L.name.IndexOf("Harbour Hall", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            return MatClass.Brick;
                        if (dk == "g7uBkCore" && simRef.L.slot == 8
                            && simRef.L.name.IndexOf("Star", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            return MatClass.Brick;
                        if (dk == "g7uCsCore" && ((simRef.L.slot == 18
                            && simRef.L.name.IndexOf("Gate", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            || (simRef.L.slot == 20
                            && simRef.L.name.IndexOf("Minster", System.StringComparison.OrdinalIgnoreCase) >= 0)))
                            return MatClass.Stone;
                        if (simRef.L.slot == 11
                            && simRef.L.name.IndexOf("Clock", System.StringComparison.OrdinalIgnoreCase) >= 0
                            && (dk == "g7uCsCore" || dk == "bk" || dk == "bkw" || dk == "a1mdB"))
                            return MatClass.Stone;
                        if (simRef.L.slot == 44
                            && simRef.L.name.IndexOf("Arcade Front", System.StringComparison.OrdinalIgnoreCase) >= 0
                            && (dk == "bk" || dk == "bkw" || dk == "a1mdB"))
                            return MatClass.Stone;
                        if (simRef.L.slot == 47
                            && simRef.L.name.IndexOf("Crown Tower", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            if (dk == "g7uXcCrown") return MatClass.Steel;
                            if (dk == "g7uGwPier" || dk == "g7uGwWall" || dk == "a1mdB") return MatClass.Stone;
                        }
                        if (((simRef.L.slot == 26
                            && simRef.L.name.IndexOf("Harbour", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            || (simRef.L.slot == 27
                            && simRef.L.name.IndexOf("Crown", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            || (simRef.L.slot == 29
                            && simRef.L.name.IndexOf("Car Park", System.StringComparison.OrdinalIgnoreCase) >= 0))
                            && (dk == "g7uGwPier" || dk == "g7uGwWall" || dk == "bk" || dk == "bkw" || dk == "a1mdB"))
                            return MatClass.Concrete;
                    }
                }
            }
            return Classify(m.def);
        }

        static MatClass Classify(MatDef def)
        {
            if (def == null) return MatClass.Concrete;
            var k = def.key ?? "";
            if (k == "tank") return MatClass.Tank;
            if (def.glass || k == "glass" || k == "mglass" || k == "aqua") return MatClass.Glass;
            switch (k)
            {
                case "g7roofL": case "g7roofD": case "g7tile": case "g7uRoof": case "g7uRoofH": case "g7uRoofM": case "g7uRoofK": case "g7uPgRoof":
                case "g7uDoHead": case "g7uShin": case "g7uShinH": case "g7uShinPg": case "awn2": case "kroof": case "kroofN": case "kroofW":
                    return MatClass.RoofTile;
                case "brick": case "gate": case "bbrick": case "terra": case "bk": case "bkw":
                case "g7bk": case "g7bkw": case "a1mdB": case "mdB": case "g7uChCore": case "g7uWgCore": case "g7uTwCore": case "g7uCsCore":
                case "g7uDcCore": case "g7uDcCoreL": case "g7uFhCore": case "g7uGwPier": case "g7uGwWall":
                    return MatClass.Brick;
                case "stone": case "entab": case "ashlar": case "sand": case "lime": case "colm": case "plinth": case "slate":
                case "g7uBkCore": case "g7uWgHead": case "g7uCsHead": case "g7uPgCore": case "g7uDcLedge": case "g7uDoCore": case "g7uFhHead": case "g7uGkPier": case "g7uShCore": case "g7uStep":
                    return MatClass.Stone;
                case "timber": case "post": case "crate": case "bwood": case "bboard": case "rtank": case "screen": case "hedge":
                case "wpost": case "wfloor": case "wwall": case "wPod": case "g7post": case "mdW": case "tdeck":
                    return MatClass.Timber;
                case "steel": case "truss": case "iron": case "gun": case "strut": case "bronze": case "deck": case "disc": case "drum":
                case "bpipe": case "rail": case "bcont": case "bcont2": case "sdeck": case "mdS": case "hard7i": case "mdeck":
                    return MatClass.Steel;
                case "core": case "rc": case "rcs": case "hrc": case "a1mdC": case "g7uPtCore":
                    return MatClass.Rc;
                case "concrete": case "cpan": case "mdC": case "slab": case "ledge": case "a1lite": case "base":
                    return MatClass.Concrete;
            }
            var kl = k.ToLowerInvariant();
            if (kl.Contains("roof") || kl.Contains("tile") || kl.Contains("shin")) return MatClass.RoofTile;
            if (def.bond == "masonry" || kl.Contains("brick")) return MatClass.Brick;
            if (def.bond == "steel" || kl.Contains("steel")) return MatClass.Steel;
            if (kl.StartsWith("w") || kl.Contains("wood") || kl.Contains("timber")) return MatClass.Timber;
            if (kl.Contains("stone")) return MatClass.Stone;
            return MatClass.Concrete;
        }

        // U-75 / U-289: read the block's resolved visible exterior shell color so debris matches the exact intact building color
        static Color EffectiveBlockColor(Member b, Color fallback)
        {
            if (b != null && b.d != null && CityBackdrop.I != null && CityBackdrop.I.TryGetBlockShellColor(b.d, out var shellCol))
                return shellCol;
            if (b != null && b.mr != null && b.mr.sharedMaterial != null)
            {
                Color mc = b.mr.sharedMaterial.color;
                float desat = b.mr.sharedMaterial.HasProperty("_TexDesat") ? b.mr.sharedMaterial.GetFloat("_TexDesat") : 0f;
                if (desat >= 0.35f) return mc;
                if (mc.r + mc.g + mc.b < 2.65f) return mc;
            }
            return b != null ? b.color : fallback;
        }

        static Color ResolveDebrisColor(MatClass mc, Color? blockCol)
        {
            var prof = Profiles[(int)mc];
            if (!blockCol.HasValue) return prof.debrisCol;
            // U-289: Small debris particles preserve the parent block's visible shell color (no brick/concrete preset shift)
            if (mc == MatClass.Glass)
                return Color.Lerp(blockCol.Value, prof.debrisCol, 0.10f);
            return blockCol.Value;
        }

        Member FindNearestMember(Vector3 p, float maxDist, bool preferLanded)
        {
            RefreshSceneRefs();
            if (simRef == null) return null;
            Member best = null;
            float bestD = maxDist * maxDist;
            var list = simRef.blocks;
            for (int i = 0; i < list.Count; i++)
            {
                var m = list[i];
                if (m == null || m.anchor) continue;
                float d2 = (m.P - p).sqrMagnitude;
                if (preferLanded && m.landed) d2 *= 0.5f;
                if (d2 < bestD) { bestD = d2; best = m; }
            }
            return best;
        }

        float PoolThrottle()
        {
            float fill = activeDebrisCount / (float)MaxDebris;
            if (fill > 0.76f) return 0.48f;
            if (fill > 0.52f) return 0.74f;
            return 1.0f;
        }

        void SpawnDebris(Vector3 pos, Vector3 vel, Vector3 size, Color col, MatClass mc, float lifeMul)
        {
            int idx = debrisCursor;
            for (int k = 0; k < MaxDebris; k++)
            {
                int j = (debrisCursor + k) % MaxDebris;
                if (!debris[j].active) { idx = j; break; }
            }
            debrisCursor = (idx + 1) % MaxDebris;
            if (!debris[idx].active) activeDebrisCount++;

            var prof = Profiles[(int)mc];
            float shade = Random.Range(0.84f, 1.15f);
            Vector3 sc = size * Random.Range(0.80f, 1.24f);
            float gy = Mathf.Max(0.055f, Mathf.Min(sc.x, Mathf.Min(sc.y, sc.z)) * 0.48f);
            float life = Mathf.Clamp(Random.Range(prof.lifeMin, prof.lifeMax) * lifeMul, 2.0f, 4.0f);

            debris[idx] = new DebrisItem
            {
                active = true,
                shape = (byte)prof.shape,
                matClass = (byte)mc,
                bounces = 0,
                pos = pos,
                vel = vel,
                scale = sc,
                axis = Random.onUnitSphere,
                angle = Random.Range(0f, Mathf.PI * 2f),
                spin = Random.Range(0.65f, 1.35f) * prof.spin * (Random.value < 0.5f ? -1f : 1f),
                t = 0f,
                life = life,
                rest = prof.rest,
                drag = prof.drag,
                gy = gy,
                glintCd = Random.Range(0.06f, 0.28f),
                color = new Vector4(Mathf.Clamp01(col.r * shade), Mathf.Clamp01(col.g * shade), Mathf.Clamp01(col.b * shade), prof.matStyle)
            };
        }

        void SpawnMaterialDebrisBurst(Vector3 o, MatClass mc, Color? overrideCol, int count, float spMin, float spMax, float upMin, float upMax, float sizeScale, float jitterR, Vector3 inheritVel)
        {
            var prof = Profiles[(int)mc];
            Color baseCol = ResolveDebrisColor(mc, overrideCol);
            for (int i = 0; i < count; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float sp = Random.Range(spMin, spMax);
                float up = Random.Range(upMin, upMax);
                var vel = inheritVel + new Vector3(Mathf.Cos(ang) * sp, up, Mathf.Sin(ang) * sp);
                var p = o + Random.insideUnitSphere * jitterR;
                if (p.y < 0.14f) p.y = 0.14f;
                // Natural mix of primary planks/bricks/tiles and smaller splinters/chips
                Vector3 sz = (i % 3 == 2) ? prof.altSize : prof.debrisSize;
                SpawnDebris(p, vel, sz * sizeScale, baseCol, mc, 1f);
            }
        }

        void EmitMaterialDust(Vector3 center, MatClass mc, float power, int count, float spreadR, Color? blockCol = null)
        {
            var prof = Profiles[(int)mc];
            for (int i = 0; i < count; i++)
            {
                Color c;
                if (mc == MatClass.Brick)
                {
                    // U-347: Concrete-skinned brick blocks (e.g. L30 E1/E2 winch houses) emit matching cool concrete dust rather than red brick clouds
                    if (blockCol.HasValue && (blockCol.Value.r - blockCol.Value.b) < 0.14f)
                    {
                        var cp = Profiles[(int)MatClass.Concrete];
                        c = Color.Lerp(Color.Lerp(cp.dust, blockCol.Value, 0.35f), cp.smoke, Random.Range(0.20f, 0.65f));
                    }
                    else
                    {
                        c = Color.Lerp(prof.dust, prof.smoke, Random.Range(0.15f, 0.65f));
                    }
                    c.a = Random.Range(0.76f, 0.92f);
                }
                else if (mc == MatClass.Concrete || mc == MatClass.Rc)
                {
                    c = Color.Lerp(prof.dust, prof.smoke, Random.Range(0.20f, 0.70f));
                    c.a = Random.Range(0.72f, 0.88f);
                }
                else if (mc == MatClass.RoofTile && blockCol.HasValue)
                {
                    c = Color.Lerp(blockCol.Value, prof.dust, 0.52f);
                    c.a = Random.Range(0.66f, 0.82f);
                }
                else if (mc == MatClass.Glass)
                {
                    c = Color.Lerp(prof.dust, Color.white, 0.35f);
                    c.a = Random.Range(0.42f, 0.58f);
                }
                else
                {
                    c = Color.Lerp(prof.dust, SmokeWarm, Random.Range(0.20f, 0.45f));
                    c.a = Random.Range(0.62f, 0.78f);
                }

                var d = Random.onUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.55f + 0.18f;
                var pos = center + Random.insideUnitSphere * spreadR;
                if (pos.y < 0.25f) pos.y = 0.25f;
                Emit(dust, pos, d.normalized * Random.Range(1.8f, 4.4f) * power,
                    Random.Range(1.75f, 3.15f) * Mathf.Lerp(0.85f, 1.35f, Mathf.Clamp01((power - 0.7f) / 1.5f)),
                    Random.Range(1.55f, 2.55f), c);
            }
        }

        void EmitEmbersBurst(Vector3 o, float R, float power, int count)
        {
            if (embers == null || count <= 0) return;
            for (int i = 0; i < count; i++)
            {
                var d = Random.onUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.75f + 0.35f;
                float spd = Random.Range(2.4f, 7.2f) * Mathf.Lerp(0.85f, 1.30f, Mathf.Clamp01((power - 0.7f) / 1.5f));
                Color c = Color.Lerp(EmberHot, EmberDeep, Random.value * 0.65f);
                float life = reduceMotion ? Random.Range(1.3f, 2.0f) : Random.Range(2.0f, 3.4f);
                Emit(embers, o + Random.insideUnitSphere * (R * 0.35f), d.normalized * spd,
                    Random.Range(0.28f, 0.50f) * Mathf.Lerp(0.9f, 1.25f, Mathf.Clamp01((power - 0.7f) / 1.5f)),
                    life, c);
            }
        }

        public void SetAmbientBounds(Vector3 center, float radius)
        {
            RefreshSceneRefs();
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
            Emit(ring, pos, Vector3.zero, radius * 1.15f, 0.34f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.72f));
            Emit(groundRing, new Vector3(pos.x, Mathf.Max(0.06f, pos.y - 0.1f), pos.z), Vector3.zero, radius * 1.85f, 0.40f, new Color(FireOrange.r, FireOrange.g, FireOrange.b, 0.52f));
            for (int i = 0; i < N(6); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) + 0.3f;
                Emit(sparks, pos, d.normalized * Random.Range(3f, 6.5f), Random.Range(0.12f, 0.2f), Random.Range(0.22f, 0.34f), FireGold);
            }
            SyncTntXrayGhosts();
        }

        // U-181(2): Upgrade Game.cs placeholder TNT ghost quads ("TNT/art/ghost") to CityBlast/TntXray (soft red fill + crisp thin white outline) and track live TNT roots for Hud occlusion badges
        public void SyncTntXrayGhosts()
        {
            if (tntXrayGhostMat == null)
            {
                var sh = FindShader("CityBlast/TntXray", "TntXray");
                var tex = Resources.Load<Texture2D>("Charges/tnt");
                if (sh != null && tex != null)
                {
                    tntXrayGhostMat = new Material(sh) { mainTexture = tex, renderQueue = 3049 };
                    tntXrayGhostMat.SetFloat("_XrayStrength", 1f);
                    tntXrayGhostMat.SetFloat("_VisibleStrength", 0f);
                }
            }
            LiveTntRoots.Clear();
            var sc = SceneManager.GetActiveScene();
            if (!sc.IsValid()) return;
            tmpSceneRoots.Clear();
            sc.GetRootGameObjects(tmpSceneRoots);
            for (int i = 0; i < tmpSceneRoots.Count; i++)
            {
                var go = tmpSceneRoots[i];
                if (go == null || !go.activeInHierarchy) continue;
                if (go.name != "TNT") continue;
                LiveTntRoots.Add(go.transform);
                var art = go.transform.Find("art");
                if (art != null)
                {
                    // U-305 Batch 3: Crisp 0.14 s drop & squash-bounce when a new TNT bundle lands on the building (RM-safe, self-disabling)
                    if (art.GetComponent<TntDropBounce>() == null)
                        art.gameObject.AddComponent<TntDropBounce>();
                    if (tntXrayGhostMat != null)
                    {
                        var ghost = art.Find("ghost");
                        if (ghost != null)
                        {
                            var gr = ghost.GetComponent<MeshRenderer>();
                            if (gr != null && gr.sharedMaterial != tntXrayGhostMat)
                                gr.sharedMaterial = tntXrayGhostMat;
                        }
                    }
                }
            }
        }

        public void Blast(Vector3 o, float R, int waveN, Color smokeTint)
        {
            Blast(o, R, waveN, smokeTint, 1f);
        }

        public void Blast(Vector3 o, float R, int waveN, Color smokeTint, float intensity)
        {
            RefreshSceneRefs();
            if (skyActive && !skyImpactTriggered && Vector3.Distance(o, skyTargetPos) < 6f)
                EmitSkyImpactVfx(o);
            float power = Mathf.Clamp(R / 3.8f, 0.72f, 2.2f) * Mathf.Clamp(intensity, 0.5f, 2.4f);
            float sizeScale = Mathf.Lerp(0.88f, 1.38f, Mathf.Clamp01((power - 0.72f) / 1.48f));
            float speedScale = Mathf.Lerp(0.88f, 1.32f, Mathf.Clamp01((power - 0.72f) / 1.48f));
            // Keep sustained 16-22 TNT volleys (U-70) punchy while smoothly respecting GPU/pool budget
            float volleyScale = Mathf.Lerp(1.0f, 0.66f, Mathf.Clamp01((waveN - 3f) / 18f));
            float poolScale = PoolThrottle();
            float wk = volleyScale * poolScale;

            // 1) Inspect ALL nearby structural materials in blast radius (reach = 1.05 R captures walls, floors & roofs)
            for (int i = 0; i < MatCount; i++)
            {
                matWeights[i] = 0f;
                matColors[i] = Color.clear;
                matCenters[i] = Vector3.zero;
                matColorN[i] = 0;
                matOrder[i] = i;
            }
            bool hitTank = false;
            int glassCount = 0;
            int hitWindowPanes = 0;
            Vector3 hitWindowCenter = Vector3.zero;
            bool hitSteel = false;
            float totalWeight = 0f;

            if (simRef != null)
            {
                float reach = R * 1.05f;
                var list = simRef.blocks;
                for (int i = 0; i < list.Count; i++)
                {
                    var b = list[i];
                    if (b == null || b.anchor || b.keep || (b.prop && (b.def == null || b.def.key != "crate"))) continue;
                    float hm = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
                    float dist = (b.P - o).magnitude - hm;
                    if (dist > reach) continue;

                    var mc = Classify(b);
                    int mi = (int)mc;
                    if (mc == MatClass.Tank) hitTank = true;
                    if (mc == MatClass.Glass) glassCount++;
                    if (mc == MatClass.Steel) hitSteel = true;
                    if (mc != MatClass.Glass && windowBlocks.TryGetValue(b, out int bPanes) && bPanes > 0)
                    {
                        hitWindowPanes += bPanes;
                        hitWindowCenter += b.P * bPanes;
                    }

                    float prox = Mathf.Clamp01(1f - Mathf.Max(0f, dist) / Mathf.Max(0.5f, reach));
                    float volW = Mathf.Clamp(hm * 0.85f, 0.6f, 2.4f);
                    float w = (0.45f + prox * 1.55f) * volW;
                    matWeights[mi] += w;
                    totalWeight += w;

                    var bc = EffectiveBlockColor(b, b.color);
                    matColors[mi] += bc;
                    matCenters[mi] += b.P;
                    matColorN[mi]++;
                }
            }

            // Insertion-sort matOrder by descending weight (9 elements, zero GC)
            for (int i = 1; i < MatCount; i++)
            {
                int key = matOrder[i];
                float kw = matWeights[key];
                int j = i - 1;
                while (j >= 0 && matWeights[matOrder[j]] < kw)
                {
                    matOrder[j + 1] = matOrder[j];
                    j--;
                }
                matOrder[j + 1] = key;
            }

            int domIdx = matWeights[matOrder[0]] > 0f ? matOrder[0] : -1;
            MatClass domMat = domIdx >= 0 ? (MatClass)domIdx : MatClass.Timber;
            var domProf = Profiles[(int)domMat];
            Color matSmoke = domIdx >= 0 ? domProf.smoke : smokeTint;
            Color matDust = domIdx >= 0 ? Color.Lerp(domProf.dust, DustA, 0.25f) : DustA;

            // 2) Keep unused dynamic point light off (HybridCasualToy/SoftSandPad have no ForwardAdd pass — U-75)
            if (blastLight != null && blastLight.enabled)
            {
                lightIntensity = 0f;
                blastLight.intensity = 0f;
                blastLight.enabled = false;
            }

            // 3) Incandescent ignition flash core + impact starburst + 4-frame flipbook fireball crown
            Color fireTint = hitTank ? TankTint : Color.white;
            Emit(core, o, Vector3.zero, (hitTank ? 2.85f : 2.38f) * R, 0.17f, FireHot);
            Emit(glints, o + Vector3.up * 0.25f, Vector3.zero, (hitTank ? 2.20f : 1.80f) * R, 0.14f, FireHot);
            Emit(fire, o, Vector3.up * 0.85f, (hitTank ? 2.50f : 2.12f) * R, 0.37f, fireTint);
            int fireLobes = N((hitTank ? 6f : 4f) * volleyScale);
            for (int i = 0; i < fireLobes; i++)
            {
                var dir = Random.onUnitSphere;
                dir.y = dir.y * 0.7f + 0.35f;
                Emit(fire, o + dir * (R * 0.26f), dir.normalized * Random.Range(1.8f, 4.2f) * speedScale + Vector3.up * 1.1f,
                    R * Random.Range(1.05f, 1.62f), Random.Range(0.30f, 0.44f), fireTint);
            }

            // 4) Crisp pressure shockwave rings (spherical camera-facing + ground wave)
            Emit(ring, o, Vector3.zero, 3.55f * R, 0.34f, new Color(ShockGold.r, ShockGold.g, ShockGold.b, 0.90f));
            if (o.y < 12f)
                Emit(groundRing, new Vector3(o.x, 0.08f, o.z), Vector3.zero, 4.25f * R, 0.42f, new Color(DustRingCol.r, DustRingCol.g, DustRingCol.b, 0.72f));

            // 5) Two-stage sunlit volumetric smoke (strongly tinted per material so brick red / concrete grey / wood tan / tank soot read apart)
            int smokeN = N((hitTank ? 12f : 8f) * volleyScale);
            for (int i = 0; i < smokeN; i++)
            {
                Color c = hitTank
                    ? Color.Lerp(SmokeChar, matSmoke, Random.Range(0.15f, 0.40f))
                    : (domMat == MatClass.Brick || domMat == MatClass.Concrete || domMat == MatClass.Rc)
                        ? Color.Lerp(SmokeWarm, matSmoke, Random.Range(0.72f, 1.00f))
                        : Color.Lerp(SmokeWarm, matSmoke, Random.Range(0.50f, 0.94f));
                c.a = Random.Range(0.76f, 0.92f);
                var vel = new Vector3(Random.Range(-1.9f, 1.9f), Random.Range(1.5f, 3.6f), Random.Range(-1.9f, 1.9f)) * speedScale;
                Emit(smoke, o + Random.insideUnitSphere * (R * 0.36f), vel, R * Random.Range(0.80f, 1.34f), Random.Range(0.78f, 1.18f), c);
            }

            // 6) Fast streaking sparks + rising/swirling glowing embers (2.0-3.4 s)
            int sparkN = N((hitSteel || hitTank ? 28f : 18f) * volleyScale);
            for (int i = 0; i < sparkN; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.15f;
                Color spCol = (hitSteel && (i % 2 == 0))
                    ? Color.Lerp(SteelSpark, FireGold, Random.value * 0.55f)
                    : Color.Lerp(FireHot, FireOrange, Random.value);
                float spSpd = (hitSteel ? Random.Range(13f, 25f) : Random.Range(10f, 22f)) * speedScale;
                Emit(sparks, o + Random.insideUnitSphere * 0.40f, d.normalized * spSpd,
                    Random.Range(0.14f, 0.26f), Random.Range(0.28f, 0.54f), spCol);
            }
            EmitEmbersBurst(o, R, power, N((hitTank ? 22f : 14f) * power * volleyScale));

            // 7) Multi-material 3D flying debris + material dust bursts (up to 4 distinct hit materials per blast!)
            if (domIdx < 0)
            {
                SpawnMaterialDebrisBurst(o, MatClass.Timber, null, N(16f * power * wk), 6.2f * speedScale, 13.5f * speedScale, 3.2f * speedScale, 8.6f * speedScale, sizeScale, R * 0.26f, Vector3.zero);
            }
            else
            {
                float totalDebrisBudget = Mathf.Clamp(24f * power * wk, 7f, 36f);
                int matsSpawned = 0;
                for (int k = 0; k < MatCount && matsSpawned < 4; k++)
                {
                    int mi = matOrder[k];
                    if (matWeights[mi] <= 0f) break;
                    var mc = (MatClass)mi;
                    float share = matWeights[mi] / Mathf.Max(0.01f, totalWeight);
                    int cnt = N(Mathf.Max(matsSpawned == 0 ? 10f : 4f, totalDebrisBudget * share));
                    Color avgCol = matColorN[mi] > 0 ? matColors[mi] / matColorN[mi] : Profiles[mi].debrisCol;
                    avgCol.a = 1f;
                    Vector3 matCenter = matColorN[mi] > 0 ? Vector3.Lerp(o, matCenters[mi] / matColorN[mi], 0.42f) : o;

                    SpawnMaterialDebrisBurst(matCenter, mc, avgCol, cnt,
                        6.0f * speedScale, 13.8f * speedScale, 3.2f * speedScale, 8.8f * speedScale,
                        sizeScale, R * 0.30f, Vector3.zero);

                    // Dedicated material dust cloud (vivid red brick dust, grey concrete dust, warm wood sawdust, tile dust)
                    int matDustN = matsSpawned == 0 ? N(6f * power * volleyScale) : N(3f * power * volleyScale);
                    if (mc == MatClass.Brick || mc == MatClass.Concrete || mc == MatClass.Rc) matDustN = Mathf.Max(matDustN, N(5f * volleyScale));
                    EmitMaterialDust(matCenter, mc, power * speedScale, matDustN, R * 0.35f, avgCol);
                    matsSpawned++;
                }
            }

            if (glassCount > 0)
            {
                for (int g = 0; g < N(Mathf.Min(8f, 3f + glassCount * 1.5f) * volleyScale); g++)
                    Emit(glints, o + Random.insideUnitSphere * (R * 0.55f), Vector3.zero, Random.Range(0.75f, 1.35f), 0.16f, Color.white);
            }
            if (hitWindowPanes > 0)
            {
                Vector3 wc = Vector3.Lerp(o, hitWindowCenter / hitWindowPanes, 0.55f);
                EmitWindowGlassShatter(wc, Vector3.one * (R * 0.42f), Quaternion.identity, Vector3.zero, hitWindowPanes, power, volleyScale, isBlast: true);
            }

            // 8) Radial ground-hugging blast dust wave
            float dustN = 12f * volleyScale * Mathf.Clamp(power, 0.85f, 1.45f);
            for (int i = 0; i < N(dustN); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.30f + 0.06f;
                var dc = Color.Lerp(matDust, DustB, Random.value * 0.55f); dc.a = 0.68f;
                var pos = new Vector3(o.x, Mathf.Max(0.28f, o.y * 0.55f), o.z) + Random.insideUnitSphere * (R * 0.28f);
                Emit(dust, pos, d.normalized * Random.Range(2.6f, 5.8f) * speedScale, R * Random.Range(0.76f, 1.28f), Random.Range(1.40f, 2.15f), dc);
            }

            // 9) Charred blast crater scorch decal (raised slightly to prevent sand/road z-fighting — U-75)
            if (scorchN < 28 && o.y < 14f)
            {
                scorchN++;
                float k = Mathf.Clamp(1.18f - o.y / 14f, 0.52f, 1.18f);
                Emit(scorch, new Vector3(o.x, 0.055f, o.z), Vector3.zero, R * Random.Range(1.10f, 1.42f) * k, 9999f, new Color(0.14f, 0.11f, 0.09f, 0.85f));
            }
        }

        public void Chips(Vector3 o, Color c, float wk)
        {
            if (trackedBall != null)
            {
                if (!ballImpacted) EmitBallImpactVfx(o);
                else if (!ballRetracting && ballHitBursts < 6) EmitBallPenetrateVfx(o);
            }
            var near = FindNearestMember(o, 2.2f, preferLanded: false);
            var mc = near != null ? Classify(near) : MatClass.Concrete;
            SpawnMaterialDebrisBurst(o, mc, c, N(12f * wk * PoolThrottle()), 5.2f, 10.2f, 2.8f, 7.0f, 1.0f, 0.35f, Vector3.zero);
        }

        // Explicit U-78 hook: called by gameplay when a large wall/plank/roof shatters or pre-fractures
        public void OnBlockFracture(Member b, Vector3 impactOrigin, float force, string cause)
        {
            if (b == null) return;
            EmitMemberShatter(b, b.P, impactOrigin, Mathf.Clamp(force, 0.6f, 2.2f), cause ?? "blast", b.color);
        }

        public void Break(Vector3 p, Color c, bool impact)
        {
            var near = FindNearestMember(p, 1.8f, preferLanded: false);
            if (near != null)
            {
                EmitMemberShatter(near, p, p, impact ? 0.88f : 1.08f, impact ? "impact" : "blast", c);
                return;
            }
            // Fallback when member was already removed
            var mc = MatClass.Timber;
            SpawnMaterialDebrisBurst(p, mc, c, N(6f * PoolThrottle()), 2.8f, 7.0f, 1.6f, 5.2f, 0.95f, 0.35f, Vector3.zero);
            EmitMaterialDust(p, mc, 0.9f, N(2f), 0.30f, c);
        }

        void EmitMemberShatter(Member b, Vector3 center, Vector3 impactOrigin, float force, string cause, Color fallbackCol)
        {
            float now = Time.time;
            if (now - breakWinT >= 0.10f) { breakWinT = now; breakWinN = 0; }
            breakWinN++;
            // Smooth density throttle if 20+ blocks shatter on the exact same physics tick
            float burstThrottle = breakWinN > 16 ? 0.38f : (breakWinN > 8 ? 0.65f : 1.0f);
            float poolScale = PoolThrottle() * burstThrottle;

            var mc = Classify(b);
            var prof = Profiles[(int)mc];
            Color effCol = EffectiveBlockColor(b, fallbackCol);
            Color baseCol = ResolveDebrisColor(mc, effCol);

            Vector3 half = b.half;
            float maxExt = Mathf.Max(half.x, Mathf.Max(half.y, half.z)) * 2f;
            float panelFactor = Mathf.Clamp(maxExt / 1.9f, 0.80f, 2.25f);
            float sizeScale = Mathf.Lerp(0.88f, 1.25f, Mathf.Clamp01((maxExt - 0.8f) / 4.5f)) * Mathf.Lerp(0.92f, 1.18f, Mathf.Clamp01((force - 0.6f) / 1.4f));

            bool isImpact = cause == "impact";
            int rawCount = Mathf.RoundToInt((isImpact ? 5.5f : 8.5f) * panelFactor * Mathf.Lerp(0.85f, 1.30f, (force - 0.6f) / 1.6f) * poolScale);
            int count = N(Mathf.Clamp(rawCount, 2, 18));

            Vector3 inheritVel = b.rb != null ? b.rb.linearVelocity * 0.42f : Vector3.zero;
            Quaternion rot = b.Q;
            Vector3 awayFromImpact = center - impactOrigin;
            if (awayFromImpact.sqrMagnitude > 0.01f) awayFromImpact.Normalize();
            else awayFromImpact = Vector3.up * 0.4f;

            // Distribute flying planks/tiles/bricks/concrete across the actual oriented 3D surface of the broken panel
            for (int i = 0; i < count; i++)
            {
                Vector3 localOff = new Vector3(
                    Random.Range(-half.x * 0.88f, half.x * 0.88f),
                    Random.Range(-half.y * 0.88f, half.y * 0.88f),
                    Random.Range(-half.z * 0.88f, half.z * 0.88f));
                Vector3 worldP = center + rot * localOff;
                if (worldP.y < 0.14f) worldP.y = 0.14f;

                Vector3 outDir = (worldP - center);
                if (outDir.sqrMagnitude < 0.01f) outDir = Random.onUnitSphere;
                else outDir.Normalize();
                outDir = (outDir * 0.65f + awayFromImpact * 0.55f + Random.onUnitSphere * 0.35f).normalized;

                float spd = Random.Range(3.2f, 8.4f) * Mathf.Clamp(force, 0.75f, 1.55f);
                Vector3 vel = inheritVel + outDir * spd + Vector3.up * Random.Range(1.5f, 4.8f);
                Vector3 sz = (i % 3 == 2) ? prof.altSize : prof.debrisSize;
                SpawnDebris(worldP, vel, sz * sizeScale, baseCol, mc, 1f);
            }

            // Material dust clouds (rich red brick dust, grey concrete dust, warm wood sawdust, tile dust)
            if (breakWinN <= 14)
            {
                int puffN = mc == MatClass.Glass ? 1 : (mc == MatClass.Brick || mc == MatClass.Concrete || mc == MatClass.Rc ? 4 : 2);
                if (maxExt >= 3.0f && mc != MatClass.Glass) puffN++;
                EmitMaterialDust(center, mc, Mathf.Clamp(force, 0.75f, 1.45f), N(puffN * burstThrottle), Mathf.Clamp(maxExt * 0.25f, 0.25f, 1.4f), effCol);
            }

            if (mc == MatClass.Glass)
            {
                for (int g = 0; g < N(3f * burstThrottle); g++)
                    Emit(glints, center + rot * Vector3.Scale(Random.insideUnitSphere, half), Vector3.zero, Random.Range(0.55f, 1.05f), 0.14f, Color.white);
            }
            else if (windowBlocks.TryGetValue(b, out int winPanes) && winPanes > 0)
            {
                EmitWindowGlassShatter(center, half, rot, inheritVel, winPanes, force, burstThrottle, isBlast: false);
            }
            if (mc == MatClass.Steel || mc == MatClass.Tank || isImpact)
            {
                int spN = (mc == MatClass.Steel || mc == MatClass.Tank) ? N(6f * burstThrottle) : N(2f * burstThrottle);
                for (int i = 0; i < spN; i++)
                {
                    Color sc = mc == MatClass.Steel ? Color.Lerp(SteelSpark, FireGold, Random.value * 0.55f) : Color.Lerp(FireHot, FireGold, Random.value);
                    Emit(sparks, center, Random.onUnitSphere * Random.Range(4.8f, 9.2f) + Vector3.up * 2.4f, Random.Range(0.13f, 0.22f), Random.Range(0.22f, 0.36f), sc);
                }
                if (mc == MatClass.Tank) EmitEmbersBurst(center, 2.2f, 1.2f, N(8f * burstThrottle));
            }
        }

        // U-95: Sparkling glass shard burst + glints + density-throttled shatter SFX when a window-bearing block shatters or takes blast damage
        void EmitWindowGlassShatter(Vector3 center, Vector3 half, Quaternion rot, Vector3 inheritVel, int panes, float force, float throttle, bool isBlast)
        {
            float now = Time.time;
            if (now - windowGlassWinT >= 0.12f) { windowGlassWinT = now; windowGlassWinN = 0; }
            int winCap = reduceMotion ? 14 : 28;
            int rem = winCap - windowGlassWinN;
            if (rem <= 0) return;

            float raw = (isBlast ? (2.2f + Mathf.Min(panes, 12) * 0.85f) : (1.5f + Mathf.Min(panes, 8) * 0.70f))
                        * Mathf.Clamp(force, 0.75f, 1.45f) * throttle * PoolThrottle();
            int count = Mathf.Min(rem, N(Mathf.Clamp(raw, 2f, isBlast ? 14f : 8f)));
            if (count <= 0) return;
            windowGlassWinN += count;

            var prof = Profiles[(int)MatClass.Glass];
            Color shardBase = new Color32(0x9C, 0xEC, 0xFF, 255);
            for (int i = 0; i < count; i++)
            {
                Vector3 localOff = new Vector3(
                    Random.Range(-half.x * 0.90f, half.x * 0.90f),
                    Random.Range(-half.y * 0.90f, half.y * 0.90f),
                    Random.Range(-half.z * 0.90f, half.z * 0.90f));
                Vector3 wp = center + rot * localOff;
                if (wp.y < 0.14f) wp.y = 0.14f;
                Vector3 outDir = wp - center;
                if (outDir.sqrMagnitude < 0.01f) outDir = Random.onUnitSphere;
                else outDir.Normalize();
                outDir = (outDir * 0.62f + Random.onUnitSphere * 0.45f).normalized;

                float spd = Random.Range(isBlast ? 6.5f : 3.8f, isBlast ? 13.5f : 8.8f) * Mathf.Clamp(force, 0.8f, 1.45f);
                Vector3 vel = inheritVel + outDir * spd + Vector3.up * Random.Range(2.0f, 5.6f);
                Vector3 sz = (i % 3 == 2) ? prof.altSize : prof.debrisSize;
                Color sc = Color.Lerp(shardBase, Color.white, Random.Range(0.10f, 0.45f));
                SpawnDebris(wp, vel, sz * Random.Range(1.05f, 1.42f), sc, MatClass.Glass, 0.95f);
            }

            int glintN = Mathf.Min(isBlast ? 5 : 3, N(1.4f + panes * 0.28f));
            for (int g = 0; g < glintN; g++)
            {
                Vector3 gp = center + rot * Vector3.Scale(Random.insideUnitSphere, half);
                if (gp.y < 0.20f) gp.y = 0.20f;
                Emit(glints, gp, Vector3.zero, Random.Range(0.85f, 1.55f), 0.22f, Color.white);
            }

            if (isBlast || panes >= 2)
                EmitMaterialDust(center, MatClass.Glass, Mathf.Clamp(force, 0.8f, 1.3f), 1, Mathf.Max(0.35f, half.magnitude * 0.45f));

            if (AudioMan.I != null)
            {
                float vol = Mathf.Clamp(0.28f + panes * 0.03f, 0.28f, 0.52f) / 0.52f;   // U-291: the file is levelled, more panes = up to 1
                AudioMan.I.MatSfx("glass_shatter", "glass", vol, center);
            }
        }

        public void Landing(Vector3 p)
        {
            if (Time.time - landT > 0.09f) { landT = Time.time; landN = 0; }
            if (landN >= 7) return;
            landN++;
            if (landPts.Count < 24) landPts.Add(new Vector2(p.x, p.z));

            var m = FindNearestMember(p, 1.5f, preferLanded: true);
            float weight = 0.65f;
            MatClass mc = MatClass.Timber;
            Color matTint = DustA;
            if (m != null)
            {
                mc = Classify(m);
                float foot = Mathf.Max(m.half.x, m.half.z) * 2f;
                weight = Mathf.Clamp(Mathf.Max(m.mass / 1000f, foot / 2.2f), 0.45f, 2.2f);
                matTint = Color.Lerp(DustA, Profiles[(int)mc].dust, mc == MatClass.Brick || mc == MatClass.Concrete || mc == MatClass.Rc ? 0.55f : 0.38f);
            }

            var gp = new Vector3(p.x, 0.30f, p.z);
            int puffs = N(Mathf.Lerp(2.5f, 6.5f, (weight - 0.45f) / 1.75f));
            for (int i = 0; i < puffs; i++)
            {
                float ang = (i / (float)Mathf.Max(1, puffs)) * Mathf.PI * 2f + Random.Range(-0.4f, 0.4f);
                float sp = Random.Range(1.6f, 2.8f) * Mathf.Lerp(0.85f, 1.65f, weight * 0.5f);
                var vel = new Vector3(Mathf.Cos(ang) * sp, Random.Range(0.32f, 1.15f) * Mathf.Min(1.4f, weight), Mathf.Sin(ang) * sp);
                var dc = Color.Lerp(matTint, DustB, Random.value * 0.45f);
                dc.a = Mathf.Lerp(0.56f, 0.76f, Mathf.Clamp01(weight * 0.55f));
                Emit(dust, gp + new Vector3(Random.Range(-0.45f, 0.45f), 0f, Random.Range(-0.45f, 0.45f)), vel,
                    Random.Range(2.1f, 3.2f) * Mathf.Lerp(0.85f, 1.48f, weight * 0.5f), Random.Range(1.15f, 1.75f), dc);
            }

            Emit(groundRing, new Vector3(p.x, 0.06f, p.z), Vector3.zero, 2.6f + 1.85f * weight, 0.42f,
                new Color(DustRingCol.r, DustRingCol.g, DustRingCol.b, Mathf.Lerp(0.38f, 0.62f, weight * 0.5f)));

            if (weight >= 0.85f)
            {
                SpawnMaterialDebrisBurst(new Vector3(p.x, 0.22f, p.z), mc, m != null ? (Color?)EffectiveBlockColor(m, m.color) : null,
                    N((2.5f + weight * 1.6f) * PoolThrottle()), 2.4f, 5.8f, 2.0f, 4.8f, 0.92f, 0.55f, Vector3.zero);

                if (!reduceMotion && rigRef != null && Time.unscaledTime - landThudT >= 0.18f)
                {
                    landThudT = Time.unscaledTime;
                    rigRef.SmallBoom(Mathf.Min(0.18f, 0.065f * weight));
                }
            }
        }

        public void SettleCloud(Vector3 c, float r)
        {
            int count = N(7);
            for (int i = 0; i < count; i++)
            {
                Vector3 pos;
                if (landPts.Count >= 3)
                {
                    var lp = landPts[Random.Range(0, landPts.Count)];
                    pos = new Vector3(lp.x + Random.Range(-0.9f, 0.9f), Random.Range(0.55f, 1.15f), lp.y + Random.Range(-0.9f, 0.9f));
                }
                else
                {
                    pos = c + new Vector3(Random.Range(-r, r), 0.6f, Random.Range(-r, r));
                }
                var col = Color.Lerp(SmokeWarm, DustA, Random.Range(0.35f, 0.85f));
                col.a = 0.56f;
                Emit(dust, pos, new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.25f, 0.55f), Random.Range(-0.4f, 0.4f)),
                    Random.Range(3.2f, 4.6f), Random.Range(1.5f, 2.0f), col);
            }
            landPts.Clear();
        }

        public void SmokeColumn(Vector3 c)
        {
            int count = N(24);
            for (int i = 0; i < count; i++)
            {
                var col = Color.Lerp(SmokeWarm, DustA, Random.Range(0.45f, 0.95f));
                col.a = 0.48f;
                Emit(dust, c + new Vector3(Random.Range(-1.4f, 1.4f), 0.5f + i * 0.16f, Random.Range(-1.4f, 1.4f)),
                    new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(3.0f, 4.6f), Random.Range(-0.45f, 0.45f)),
                    Random.Range(4.4f, 6.4f), 2.1f, col);
            }
        }

        public void Fuse(Vector3 p)
        {
            for (int i = 0; i < N(3); i++)
                Emit(sparks, p, Random.onUnitSphere * 2.8f + Vector3.up * 1.8f, Random.Range(0.11f, 0.18f), Random.Range(0.22f, 0.36f), Color.Lerp(FireHot, FireGold, Random.value));
        }

        public void Clear()
        {
            foreach (var ps in new[] { core, fire, ring, groundRing, smoke, dust, sparks, embers, glints, scorch })
                if (ps != null) ps.Clear();
            for (int i = 0; i < MaxDebris; i++) debris[i].active = false;
            debrisCursor = 0;
            activeDebrisCount = 0;
            scorchN = 0;
            bouncePuffN = 0;
            glassGlintN = 0;
            breakWinN = 0;
            windowGlassWinN = 0;
            windowBlocks.Clear();
            LiveTntRoots.Clear();
            landPts.Clear();
            landThudT = -9f;
            lightIntensity = 0f;
            if (blastLight != null) { blastLight.intensity = 0f; blastLight.enabled = false; }
            simRef = null;
            rigRef = null;
            gameRef = null;
            trackedBall = null;
            trackedBallVis = null;
            trackedBallXray = null;
            trackedBallShackleXray = null;
            trackedChain = null;
            trackedSky = null;
            ballImpacted = false;
            ballRetracting = false;
            ballHitBursts = 0;
            ballElapsed = 0f;
            ballTrailFade = 0f;
            ballTrailPts.Clear();
            skyActive = false;
            skyImpactTriggered = false;
            skyImpactFade = 0f;
            if (ballTrailGo != null) ballTrailGo.SetActive(false);
            if (ballChainGo != null) ballChainGo.SetActive(false);
            if (skyBeamGo != null) skyBeamGo.SetActive(false);
            RefreshSceneRefs();
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            foreach (var tex in new[] { softTex, fireFlipTex, puffAtlasTex, ringTex, glintTex, emberTex, scorchTex, ballDiscTex, ballTrailTex })
                if (tex != null) Destroy(tex);
            for (int s = 0; s < ShapeCount; s++)
                if (debrisMeshes[s] != null) Destroy(debrisMeshes[s]);
            if (debrisMat != null) Destroy(debrisMat);
            if (tntXrayGhostMat != null) { Destroy(tntXrayGhostMat); tntXrayGhostMat = null; }
            if (ballTrailMesh != null) Destroy(ballTrailMesh);
            if (ballChainMesh != null) Destroy(ballChainMesh);
            if (skyBeamMesh != null) Destroy(skyBeamMesh);
            foreach (var m in new[] { boosterRibbonMat, boosterBeamMat, ballIronMat, ballSteelMat, ballGoldMat, skyBlueMat, skyGlowMat, ballXrayMat, ballChainMat, ballChainXrayMat, ballShackleXrayMat })
                if (m != null) Destroy(m);
            LiveTntRoots.Clear();
        }
    }

    // U-305 Batch 3: Self-disabling 0.14 s drop-and-bounce micro-animation for placed TNT bundles (visual-only on "art" child; RM-safe)
    internal sealed class TntDropBounce : MonoBehaviour
    {
        Vector3 restPos, restScale;
        float t;
        bool init;

        void Start()
        {
            restPos = transform.localPosition;
            restScale = transform.localScale;
            init = true;
            if (Save.D != null && Save.D.rm) { enabled = false; return; }
            transform.localPosition = restPos + Vector3.up * 0.42f;
            transform.localScale = new Vector3(restScale.x * 0.88f, restScale.y * 1.16f, restScale.z * 0.88f);
        }

        void Update()
        {
            if (!init) return;
            if (Save.D != null && Save.D.rm)
            {
                transform.localPosition = restPos;
                transform.localScale = restScale;
                enabled = false;
                return;
            }
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / Motion.TntDropDur);
            if (u < 0.58f)
            {
                float d = u / 0.58f;
                float drop = Motion.InQuad(d);
                transform.localPosition = restPos + Vector3.up * (0.42f * (1f - drop));
                float sx = Mathf.Lerp(0.88f, 1.16f, drop);
                float sy = Mathf.Lerp(1.16f, 0.82f, drop);
                transform.localScale = new Vector3(restScale.x * sx, restScale.y * sy, restScale.z * sx);
            }
            else
            {
                float r = (u - 0.58f) / 0.42f;
                float e = Motion.OutBack(r);
                transform.localPosition = restPos;
                float sx = Mathf.Lerp(1.16f, 1f, e);
                float sy = Mathf.Lerp(0.82f, 1f, e);
                transform.localScale = new Vector3(restScale.x * sx, restScale.y * sy, restScale.z * sx);
            }
            if (u >= 1f)
            {
                transform.localPosition = restPos;
                transform.localScale = restScale;
                enabled = false;
            }
        }
    }
}
