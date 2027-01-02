// One level, as the web plays it (spec: unity/PORT-NOTES.md). Built by App on Play, destroyed on Home.
//   build (opening camera) -> plan: a tap places a TNT (stock = level TNT + Starting TNT upgrade); BLAST button on every
//   level (U-77b, Khai 18/12), only BLAST fires (U-360: no double tap; a tap on a TNT stacks one more on it) -> count 3-2-1 ->
//   charges fire in Volley's rhythm (they ride their block; a lost block sets its TNT off) -> the world settles -> wave end: >= 85 % = win (stamp, coins, Home);
//   TNT left = next wave; else the lose card (+1 TNT for 150 coins, Try Again, Skip for Now on a beaten level).
//   TIMBER: once per level when the building comes down: slow-mo 0.35 x for 0.8 + 0.1 x Slow-mo s, caption, voice, roll.
//   PASS crossing: flash 0.12, 0.4 x for 0.5 s; CLEARED! when the meter has stayed over PASS for 0.5 s; the rest of the
//   fall then plays 3 x fast.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class Game : MonoBehaviour
    {
        public enum Phase { Build, Plan, Count, Boom, Settle, Done, Booster }

        class Charge { public Member host; public Vector3 local, world; public GameObject go; public bool fired; public float fallV; public Transform art, tip;
            public Charge lead; public int n = 1, tag = -1; public Vector2 scr; public float depth;   // U-135(6): whose picture stands for this one (itself when shown), how many it stands for
            public Charge stack;   // U-203: the first TNT of the stack this one was put on (same block, same spot); null = it is the first
            public Vector3 nrmL; }   // U-360: the face it was put on (normal, in its block's space): PlaceOnTnt stacks on that face

        // U-61c: the TNT is the web's Figma picture (FD_IMG "tnt", Resources/Charges/tnt.png made by unity/tools/u61c_tnt.py with
        // main/look.js's white rim baked in) on a camera-facing quad, sized like web fdChargeModel: area = 1.5 x the front box of
        // chargeGeoOf std x 1.2 (0.792 x 0.744 m), aspect 387/595 -> 0.758 x 1.166 m, x RIM_S 1.14 (rim) = TNT_W x TNT_H.
        // Visual only: the charge point (blast centre, ring, bench) does not move. Never smaller than 34 px on screen, x 2.2 at
        // most (web chargeFace). Depth tested like web main/occlude.js: drawn pulled toward the camera by TNT_PULL x its height
        // (same screen spot and size), so the face it sits on never cuts it but a building in front still hides it.
        const float TNT_W = 0.864f, TNT_H = 1.329f, TNT_MINPX = 34f, TNT_PULL = 0.6f;
        static readonly Vector2 TNT_FUSE = new Vector2(0.045f, 0.42f);   // the top of the wire loop, in quad units (centre 0,0)

        public Sim sim;
        [System.NonSerialized] public LevelData L;
        public int levelIdx;
        CameraRig rig;
        Camera cam;
        public Phase phase;
        public static BondMode bondMode = BondMode.Spring;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { bondMode = BondMode.Spring; chargeMat = tntMat = tntGhostMat = null; FakePts.Clear(); }   // bench: J switches Spring <-> Rigid joints (reloads the level)
        int stock, wave;
        float pct, lastBlastT, firstBlastT = -1f, stableT, coll, slowLeft, slowRamp, hitStop, passT = -1f, ffT = -1f, slowPassLeft, buildT, timberT = -1f;
        bool keepWarned;   // U-109
        bool planLive; float planLiveT0, planTgtT = -1f, loseWaitT = -1f;   // U-186: a wave ended while things may still be coming down
        bool dudChecked, timberDone, timberDue, groanDone, stamped, rescued, paused, passCrossed, ffOn;
        // U-300(1): rescSeq0 = Store.RescueDeliverySeq when the Lose card opened (changed at Play On = the rescue came from a pack);
        // rescBack = this try started with the TNT of a rescue left unused last time (one toast when Plan opens)
        int rescSeq0, rescBack;
        readonly List<Charge> charges = new List<Charge>();
        readonly Dictionary<GameObject, Member> byGo = new Dictionary<GameObject, Member>();
        readonly Dictionary<Member, Vector3> waveStart = new Dictionary<Member, Vector3>();
        static Material chargeMat, tntMat, tntGhostMat;   // U-103: made once, shared by every level (they never change)
        float fuseTickT;
        RectTransform pauseR, clearR;
        Overlays.LoseCard lose;
        public bool LoseOpen { get { return lose != null && lose.r != null; } }
        public bool CardOpen { get { return LoseOpen || clearR != null || pauseR != null; } }   // U-240(1)
        public void Back() { Pause(); }   // U-300(2): Android Back in a level with no card up (Pause keeps its own guards)
        int coinsShown; float lastCoinT;
        public static bool DebrisCoins = false;   // U-303(5): no coin flies to the wallet when a part lands (OnLand)
        // pointer
        Vector2 downPos; float downT; bool dragging; int downId = int.MinValue; bool pinching; Phase downPhase;
        float lastTapT = -9f; Vector2 lastTapPos;
        // tutorial
        Tutor tutor, seeRing; int lessonStep; bool lesson1;
        // U-361 (Khai 02/01/2027: "dùng tất cả tutorial vào trong một level"): the L1 lesson on the two small pagodas, the big one
        // left to the player. lessonStep 0 "Tap to place TNT!" (the ring on small pagoda 1's post, plan 0), 1 "Tap again for x2!"
        // (the ring on that TNT), 2 "Swipe to Turn" (the swipe pill, no ring: small pagoda 2 stands behind the big one in the
        // opening view), 3 "One more TNT!" (the ring on small pagoda 2's corner post, plan 2, on its face turned to the camera),
        // 4 "Tap BLAST!". Until that BLAST a TNT goes only on the ring's spot (the level was measured with these three) and BLAST
        // stays grey; turning and zoom stay free. The BLAST ends it (saved: "t2l1"); back in Plan "Your turn!" over the TNT count
        // once, then no more words on L1. lessonLocB / lessonLocC0 / lessonLocC1: the spots in their post's frame at the level's
        // pose (plan 0; plan 2 and the post's other outer face), lessonLocC the one the ring takes now.
        Moment lessonSwipe, turnPill; bool turnDue, turnTouch, lessonHasC1; float lessonSeeT, turnPillT;
        Vector3 lessonLocB, lessonLocC0, lessonLocC1, lessonLocC;
        // bench: "Your turn!" stays this long (or until a touch); the swipe step ends when a face of the post is turned this much
        // to the camera (the dot of its normal and the way to the camera) with no finger down for LessonSeeT s
        public static float YourTurnT = 1.6f, LessonSeeDot = 0.2f, LessonSeeT = 0.3f;
        // U-310 (Khai 01/01/2027: "chỉ cho người chơi có thể blast nhiều lần chứ không phải đặt hết bomb rồi mới blast"): L2 teaches
        // blasting again (Again*). againStep: 0 not started, 1 the wave ended (waiting for calm), 2 "N TNT left. Blast again!" over
        // the dock, 3 the hand on the spots ("Hit what's left!"), 4 the hand on BLAST ("Tap BLAST!"), 5 the second BLAST went off,
        // 6 over. againResume: back from a booster in the middle of it (no second pill). againRound: 1 = the round after blast 1,
        // 2 = the round after blast 2 (U-310 (b), Lead 01/01 16:50), 0 = not started.
        bool lessonAgain, againTap, againResume; int againStep, againPlaced0, againRound; float againT; Moment againPill;
        // againFadeT: >= 0 while the dock line fades out (the words wait for it); againSeeT / againCamP / againCamQ: the 0.5 s re-check
        // of the hand's spot, only while the view stands still
        float againFadeT = -1f, againSeeT; Vector3 againCamP; Quaternion againCamQ;
        readonly List<Member> againHost = new List<Member>();      // the part a finger taps for each spot
        readonly List<Vector3> againLocal = new List<Vector3>();   // each spot in its part's own frame (it follows the part)
        readonly List<Member> againPost = new List<Member>();      // the post each spot's TNT must break (the host, or a post behind / under it)
        readonly List<bool> againDone = new List<bool>();          // a tap in the hand's ring took the spot, wherever its TNT went
        readonly List<UnityEngine.EventSystems.RaycastResult> againUi = new List<UnityEngine.EventSystems.RaycastResult>();
        public string lastAgainPick = "";   // bench: how each spot was found ("B41", "B44>B47" a part beside it, "B44=B43" a stand-in post)
        // bench: at most AgainMax spots, never so many that fewer than AgainKeep TNT are left after them; a building counts as
        // standing with >= AgainStandK of its mass up; the dock line stays AgainPillT s; a TNT within AgainNear m covers a spot
        public static int AgainMax = 4, AgainKeep = 3;
        // U-310 OFF (build 01/01 13:1x, bench u310.cs): the hand stuck on a spot a tap cannot reach. After L2's first BLAST the
        // rubble of the right house D lies in front of B44 (a tap at its screen point lands on D105, 7.9 m away), so that spot
        // never counts as covered and the hand keeps pointing at it: 3 of 4 runs stacked 4 TNT there, C69 / C71 never came and
        // blast 2 made 68-71 %; the 4th run (B44 down at blast 1: spots B41, C69, C71) won at blast 2 with 5 TNT left.
        // PREP 319 fix (AgainReach / AgainStandIn / AgainSee, still off until u310.cs passes in Unity): every spot is one a finger
        // reaches (Aim at its screen point lands on a part whose TNT breaks the post), else another post of the same house that
        // still brings it down, else the house is left out; a tap in the hand's ring always moves the hand on; the hand's spot is
        // checked again every 0.5 s of a still view; the dock line is gone before "Hit what's left!" comes. The bench sets it on.
        // Off = L2 plays as before U-310 (then "Hit what still stands."; since U-361 no words at all).
        // ON (build 01/01 18:5x, U-310 (b) round 2): u310.cs 1080x1920 hand 13/13 won at blast 3 (93.8-99.7 %, 2 TNT left, once
        // 3), off:place1 / spray / idle, off2:place1 / idle, off:blast0, restart, rounds1, max:2 / 3 never stuck, won1 no lesson;
        // 1320x2868 hand 5/5 after the AgainTapAt fix (before it 1 run of 2 won only at blast 4).
        // OFF again (U-361, Khai 02/01/2027: "L2, L3 bỏ các bài cũ"): the new L1 lesson teaches it all. The code stays, asleep
        // (u310.cs was made for the old L2, its spots and its first-blast hand, which are gone).
        public static bool AgainOn = false;
        public static float AgainStandK = 0.35f, AgainPillT = 1.2f, AgainNear = 1.6f;
        // U-310 (b) (Lead 01/01 16:50, build 16:0x: hand 0/10 won at blast 2, 57.6-60.5 %: the right house D stood after blast 1 in
        // all 10 and hid the rear house B's post B44, so round 1 could only show C + D). AgainRounds = how many rounds of the hand
        // (2: one more after blast 2, when D is down and B's posts are in reach; 1 = as before, the "Blast again!" pill after
        // blast 2); AgainKeep2 = TNT round 2 keeps in stock (L2 on the hand: 10 - 2 - 4 - 2 = 2 left).
        public static int AgainRounds = 2, AgainKeep2 = 2;
        public int lastAgainSpots = -1, lastAgainSpots2 = -1;   // bench: spots the hand showed this try in round 1 / 2 (-1 = not shown)
        public int AgainStep { get { return againStep; } }   // bench
        public int AgainRound { get { return againRound; } }   // bench
        public bool HoldPlaceHint { get { return (againStep == 1 || againStep == 2) && armed == null; } }   // U-310: Hud keeps "Tap to place TNT" off until the lesson's words come (also while the dock line fades)
        readonly HashSet<string> tutSent = new HashSet<string>();   // U-217: the tutorial_step names sent this try (each goes once)
        // U-23b (web intro.js 3): forced first use of a booster on its unlock level, after the Unlocked card
        string forceKey; float forceT; bool forcing; public int forceBlocked;
        // U-92: moment lessons (web intro.js inSwipe / inStep): "Swipe to turn" on plan, "Blast again!" after a wave that was not enough
        Moment moment; IntroDef momDef, swipeDef, stepDef; float momT, momWait, tntPulseT;
        bool momGlowB; float turnYaw0, turnCheckT = -1f;
        // boosters
        string armed;   // "wreck" | "sky" waiting for a tap
        bool netOn;     // Safety Net armed for the next BLAST (U-23a: its own flag, so a picked Ball and Net can both be armed)
        int ballSwings;
        // U-303(1) (web ballLeft, "Ball put away · 1 left this level"): swings left this try on the Ball already paid for. The Ball
        // is paid at its first swing; putting it away or arming Sky Strike keeps the 2nd swing, re-arming spends nothing, and the
        // chip still re-arms it at 0 stock (it was set back to 2 swings and the next swing paid a second Ball).
        int ballLeft;
        bool rvBoosterUsed;   // U-132 / U-147.7: at most one rewarded booster per try across all boosters (chip + GetMore)
        public bool RvBoosterUsed { get { return rvBoosterUsed; } }
        public void MarkRvBoosterUsed() { rvBoosterUsed = true; RefreshChips(); }
        // U-23a: boosters paid at the level start from the Hard / Boss pick (web PRE.paid): the booster's own use takes this
        // credit instead of a second use; a new attempt starts without it (an unused pick is spent, as on web)
        readonly Dictionary<string, int> paid = new Dictionary<string, int>();
        // debug overlay
        bool showDebug;
        float fpsAcc, fps, fpsT; int fpsN;
        Debris debris;   // U-78
        // U-61b: protected buildings (web buildShields groups) for the damage tags; the Ball reticle (web #bRet)
        class KeepGroup { public readonly List<Member> list = new List<Member>(); public Vector3 home; public int pct; }
        readonly List<KeepGroup> keepGroups = new List<KeepGroup>();
        float keepIntroT;   // U-135: small shield above each blue building roof for 1.5 s on level start
        Vector3? retW; Vector2? retAt; bool retBad, retShown, swinging; int hudFrame;

        // hold (U-94a): the level stands there but does not start (no input, no plan phase, no pause) until IntroDone(): the
        // Unlocked / "New:" cards of this level come up over it
        public void Begin(int idx, LevelData level, CameraRig r, bool retry, bool hold = false)
        {
            introHold = hold;
            levelIdx = idx; L = level; rig = r; cam = r.cam;
            showDebug = false;   // press F1 to toggle debug overlay
            sim = gameObject.AddComponent<Sim>();
            sim.onFail = OnFail; sim.onLand = OnLand;
            debris = new Debris();   // U-78: visual chips, no physics
            sim.onBoom = (o, r) => { if (debris != null) debris.Spall(sim, o, r); };
            sim.onFuel = OnFuel;   // U-107: a fuel barrel cooked off
            sim.Build(L, bondMode);
            byGo.Clear(); foreach (var m in sim.blocks) if (m.go != null) byGo[m.go] = m;
            if (chargeMat == null) chargeMat = MakeChargeMat();   // U-103: only the first level makes these four
            if (tntMat == null) tntMat = MakeTntMat();
            if (tntGhostMat == null) tntGhostMat = MakeTntGhostMat();   // U-110
            if (!preCullOn) { Camera.onPreCull += PreCull; preCullOn = true; }   // U-61c
            stock = L.tnt;   // U-82: no Starting TNT upgrade
            // U-300(1): a rescue paid on this level whose TNT never went off (the app was closed, the player left) comes back once
            // per try on top of the level's TNT; the hold stays in the save until those TNT go off or the level is won / lost
            var rh = Save.D.resc; rescBack = rh != null && rh.tnt > 0 && rh.slot == L.slot ? rh.tnt : 0;
            stock += rescBack;
            wave = 1; phase = Phase.Build; buildT = 0;
            Services.Haptics.Reset();   // U-109: web hg("level") -> Haptics.reset()
            // U-133: check streak BEFORE building HUD (closing app on Lose breaks it here)
            int prevStreak = Streak.Shown(Save.D.shop.streak);
            Streak.Begin(ref Save.D.shop.streak, idx + 1, idx >= Save.D.level);
            if (prevStreak > 0 && Streak.Shown(Save.D.shop.streak) == 0)
            {
                Save.Write();
                if (Services.Analytics != null) Services.Analytics.Event("streak_end", new Dictionary<string, object> { { "n", prevStreak } });
            }
            HudUp();
            // U-61b: the Hard / Boss banner on every start of such a level (web startLevel), the protected-building chip by
            // the meter on Hard / Boss levels with something to protect (web Q8), the per-building damage tags
            if (L.hard || L.boss) { Hud.I.HardBanner(true); Services.Haptics.Play("hard_intro"); }   // U-109: web hg("play", "hard_intro")
            BuildKeepGroups();
            retW = null; retAt = null; retBad = false; retShown = false; swinging = false; hudFrame = 0;
            rig.reduceMotion = Save.D.rm;
            rig.topInsetPx = Hud.I.TopInsetCss * UI.Scale; rig.botInsetPx = Hud.I.BotInsetCss * UI.Scale;
            rig.Frame(sim, !retry);
            Fx.I.Clear();
            Fx.I.SetAmbientBounds(new Vector3(L.padX, Mathf.Max(5f, sim.buildingH * 0.45f), L.padZ), Mathf.Max(12f, L.padR));
            AudioMan.I.Music("play");
            if (L.hard || L.boss) AudioMan.I.Sting("hard");
            // U-361: the L1 lesson is for a player who has never won L1 and never got to its BLAST ("t2l1"); Settings "Restart
            // from Level 1" clears both. L2 / L3 have no lesson of their own any more (the old L2 hand "t2l2" is gone).
            lesson1 = idx == 0 && Save.D.level == 0 && Save.D.Intro("t2l1").f == 0;
            lessonStep = 0; lessonSeeT = 0f; turnDue = false; turnTouch = false; turnPillT = 0f; lessonSwipe = null; turnPill = null;
            lessonAgain = AgainOn && idx == 1 && Save.D.Intro("t2again").f == 0;   // U-310: until the second BLAST of a try on L2 (off: AgainOn)
            againStep = 0; againRound = 0; againT = 0f; againTap = false; againResume = false; againPill = null; lastAgainSpots = lastAgainSpots2 = -1;
            againHost.Clear(); againLocal.Clear(); againPost.Clear(); againDone.Clear(); againFadeT = -1f; againSeeT = 0f; lastAgainPick = "";
            tutSent.Clear();
            forceT = 0; forcing = false; forceBlocked = 0; missN = 0; rvBoosterUsed = false;
            planLive = false; loseWaitT = -1f;   // U-186
            FindForced();
            swipeDef = Intros.MomentDue(idx + 1, L.hard || L.boss, "swipe"); stepDef = null; momDef = null; momWait = 0; turnCheckT = -1f;
            Services.Analytics.Event("level_start", new Dictionary<string, object> { { "level", idx + 1 }, { "slot", L.slot }, { "retry", retry } });
        }

        void HudUp()
        {
            Hud.I.Build(L, levelIdx);
            Hud.I.onBlast = Blast; Hud.I.onPause = Pause; Hud.I.onChip = Chip;
            Hud.I.SetTnt(stock); Hud.I.Meter(0, false); Hud.I.Coins(Save.D.coins, false);
            Hud.I.ShowBlast(true, false);   // U-77b (Khai 18/12): BLAST from L1
            RefreshChips();
            // U-292(2): the L1-L3 top tip tells the answer, so it stays hidden until the player has lost that level once
            Hud.I.Tip(levelIdx <= 1 && !string.IsNullOrEmpty(L.ftip) && Save.D.IntroDone("tipL" + (levelIdx + 1)) ? L.ftip : null);
            Hud.I.KeepRules(sim.keepCount > 0);   // U-135: show blue shield beside % bar on EVERY level with blue buildings
            Hud.I.StreakChip(Streak.Shown(Save.D.shop.streak));   // U-133
        }

        // U-23b: the card was claimed (c) but the first use is not done (f): the forced use waits for the plan phase
        void FindForced()
        {
            forceKey = null;
            foreach (var b in Boosters.All)
            {
                if (b.unlockAt != levelIdx + 1 || !Boosters.Unlocked(b.key)) continue;
                var mk = Save.D.Intro(b.key);
                if (mk.c != 0 && mk.f == 0) { forceKey = b.key; break; }
            }
        }

        // U-94a: the cards are closed. A booster claimed just now has no chip yet (Hud.Build leaves out the locked ones) and the
        // forced first use points at that chip, so the HUD is built again.
        bool introHold;
        public void IntroDone(bool unlocked)
        {
            if (!introHold) return;
            introHold = false;
            if (unlocked) { HudUp(); FindForced(); }
        }

        void LateUpdate()
        {
            if (debris != null) debris.Draw();   // U-78: every frame, also while paused (chips hold still)
            GroupTnt();
        }

        // U-61c: face / size / pull the TNT pictures after the camera rig has moved this frame (its LateUpdate order vs ours is
        // not fixed), so they never lag a frame behind a turning camera
        bool preCullOn;
        void PreCull(Camera c)
        {
            if (c == null || c != cam) return;
            foreach (var ch in charges) if (!ch.fired && ch.go != null) FitArt(ch);
        }

        void OnDestroy()
        {
            if (preCullOn) { Camera.onPreCull -= PreCull; preCullOn = false; }
            foreach (var c in charges) if (c.go != null) Destroy(c.go);
            if (tutor != null) Destroy(tutor.gameObject);
            if (seeRing != null) Destroy(seeRing.gameObject);   // U-256
            if (boostTutor != null) Destroy(boostTutor.gameObject);   // U-323
            if (moment != null) Destroy(moment.gameObject);   // U-92: leaving the level while it shows: not saved, shows again
            if (againPill != null) Destroy(againPill.gameObject);   // U-310: same (the lesson is set only at the second BLAST)
            if (lessonSwipe != null) Destroy(lessonSwipe.gameObject);   // U-361: left before the lesson's BLAST: not saved, the lesson comes again
            if (turnPill != null) Destroy(turnPill.gameObject);
            if (pauseR != null) Destroy(pauseR.gameObject);
            if (clearR != null) Destroy(clearR.gameObject);
            if (lose != null && lose.r != null) Destroy(lose.r.gameObject);
            if (sim != null) sim.Clear();
            if (debris != null) debris.Clear();
            foreach (var m in ballMats) if (m != null) Destroy(m);   // U-103
            ballMats.Clear();
            Time.timeScale = 1f;
            if (AudioMan.I != null) AudioMan.I.SlowMo(1f);   // never leave the menus muffled after a level quit in slow-mo
        }

        // ------------------------------------------------------------------ frame
        void Update()
        {
            if (L == null) return;
            float udt = Time.unscaledDeltaTime;
            fpsAcc += udt; fpsN++; fpsT += udt; if (fpsT >= 0.5f) { fps = fpsN / fpsAcc; fpsAcc = 0; fpsN = 0; fpsT = 0; }
            if (Pointer.Key("f1")) showDebug = !showDebug;
            if (rig != null && Hud.I != null) { rig.topInsetPx = Hud.I.TopInsetCss * UI.Scale; rig.botInsetPx = Hud.I.BotInsetCss * UI.Scale; }
            if (paused || introHold) return;
            if (phase == Phase.Build) { buildT += udt; if (!rig.Opening || buildT > 2.5f) EnterPlan(); }
            // time: hit-stop, slow-mo (TIMBER / PASS crossing), fast-forward after the stamp
            float ts = 1f;
            if (slowLeft > 0) { slowLeft -= udt; ts = 0.35f; if (slowLeft <= 0) { slowRamp = 0.25f; Services.Haptics.Play("timber_catch"); Hud.I.Vignette(false); } }
            else if (slowRamp > 0) { slowRamp -= udt; ts = Mathf.Lerp(1f, 0.35f, slowRamp / 0.25f); }
            if (slowPassLeft > 0) { slowPassLeft -= udt; ts = Mathf.Min(ts, 0.4f); }
            AudioMan.I.SlowMo(ts);
            AudioMan.I.quietTime = phase == Phase.Count || phase == Phase.Boom || slowLeft > 0;
            int maxSteps = 2;
            // fast-forward after the stamp starts only once the TIMBER slow-mo (and its ramp) is over (web winStep: slowLeft <= 0),
            // then multiplies the time scale like web's ts*(ffwd ? 3 : 1)
            if (!ffOn && ffT >= 0 && Time.unscaledTime > ffT && slowLeft <= 0 && slowRamp <= 0) { ffOn = true; Hud.I.FastBadge(true); }   // U-61a
            if (ffOn) { ts *= 3f; maxSteps = 6; }
            if (hitStop > 0) { hitStop -= udt; ts = 0; }
            Time.timeScale = Mathf.Clamp(ts, 0f, 1f);
            sim.maxSteps = maxSteps;
            sim.Tick(udt * ts);
            if (debris != null) { Debris.reduceMotion = rig != null && rig.reduceMotion; debris.Tick(udt * ts); }
            fuseTickT += udt;
            bool emitLiveSpark = fuseTickT >= 0.16f && (phase == Phase.Plan || phase == Phase.Count);
            if (emitLiveSpark) fuseTickT = 0f;
            float pulse = 1f + 0.045f * Mathf.Sin(Time.unscaledTime * 7.5f);
            foreach (var c in charges)
                if (!c.fired && c.host.go != null && c.go != null)
                {
                    c.world = c.host.go.transform.TransformPoint(c.local);
                    c.go.transform.position = c.world;
                    if (c.go.transform.localScale.x > 0.92f) c.go.transform.localScale = Vector3.one * pulse;
                    FitArt(c);
                    if (emitLiveSpark && Fx.I != null && Shown(c)) Fx.I.Fuse(FuseAt(c));
                }   // bombs ride their block and sparkle while live
                else if (!c.fired && c.host.go == null && c.go != null && phase == Phase.Done)
                {   // U-142: orphan bomb in Done is hidden (never explodes, intact bombs stay for Rescue)
                    c.go.SetActive(false);
                }
                else if (!c.fired && c.host.go == null && c.go != null && Volleying)
                {   // U-124: its block is gone: the picture drops until its turn. c.world (the blast point) stays, as before
                    float dt = Time.deltaTime; c.fallV += 9.8f * dt; var fp = c.go.transform.position;
                    c.go.transform.position = new Vector3(fp.x, Mathf.Max(Mathf.Min(fp.y, 0.4f), fp.y - c.fallV * dt), fp.z);
                    FitArt(c);
                }
            if (phase == Phase.Boom || phase == Phase.Settle || phase == Phase.Booster)
            {
                pct = sim.Score(); coll = sim.Collateral();
                // U-109 (web glue live): the protected pill turning red (> half the allowance), once per wave, while it comes down
                if (!keepWarned && phase != Phase.Booster && sim.keepCount > 0 && coll > L.keepMax * 0.5f) { keepWarned = true; Services.Haptics.Play("protected_warn"); }
                Hud.I.Meter(pct, true);
                rig.standingH = sim.StandingH();
                CheckTimber(); CheckPass();
            }
            // U-77d: not while the wrecking ball swings (before its hit lastBlastT is the old wave's, so WaveDone ended the wave and
            // toasted "Hit what still stands." mid-swing); Ball resets stableT when it is back up
            LostCharges();   // U-124
            if ((phase == Phase.Settle || phase == Phase.Booster) && !swinging && !Volleying && WaveDone()) WaveEnd();
            if (phase == Phase.Plan && planLive && !swinging && !Volleying) PlanLive();
            if (phase == Phase.Plan) { Lessons(udt); ForcedUse(udt); }
            Again(udt);   // U-310
            BoostStep(udt);   // U-323
            Moments(udt);
            TurnPill(udt);   // U-361
            KeepHud();
            HandleInput();
            RetStep();
        }

        // ------------------------------------------------------------------ U-61b: protected buildings on the HUD
        // web buildShields: one group per protected building. The web groups by kid / side of x; here keep members whose
        // footprints touch (0.5 m slack) are one building.
        void BuildKeepGroups()
        {
            keepGroups.Clear();
            var ks = sim.blocks.FindAll(b => b.keep && !b.anchor);
            if (ks.Count == 0) return;
            var p = new int[ks.Count];
            for (int i = 0; i < p.Length; i++) p[i] = i;
            for (int i = 0; i < ks.Count; i++)
                for (int j = i + 1; j < ks.Count; j++)
                {
                    var a = ks[i]; var b = ks[j];
                    float ra = Mathf.Max(a.half.x, a.half.z), rb = Mathf.Max(b.half.x, b.half.z);
                    if (Mathf.Abs(a.spawn.x - b.spawn.x) > ra + rb + 0.5f || Mathf.Abs(a.spawn.z - b.spawn.z) > ra + rb + 0.5f) continue;
                    int fa = Root(p, i), fb = Root(p, j);
                    if (fa != fb) p[fb] = fa;
                }
            var by = new Dictionary<int, KeepGroup>();
            for (int i = 0; i < ks.Count; i++)
            {
                int r = Root(p, i); KeepGroup g;
                if (!by.TryGetValue(r, out g)) { g = new KeepGroup(); by[r] = g; keepGroups.Add(g); }
                g.list.Add(ks[i]);
            }
            foreach (var g in keepGroups)
            {
                Vector3 c = Vector3.zero; float top = 0f;
                foreach (var o in g.list) { c += o.spawn; top = Mathf.Max(top, o.spawn.y + o.half.y); }
                c /= g.list.Count;
                g.home = new Vector3(c.x, top + 1.1f, c.z);
            }
        }
        static int Root(int[] p, int i) { while (p[i] != i) { p[i] = p[p[i]]; i = p[i]; } return i; }

        // every frame: each hit building's tag follows what still stands of it (web stepShields; the text every 6th frame,
        // the share hurt = dead or moved > 0.9 m, as Sim.Collateral); the chip by the meter (web updateLiveHUD -> q8Rules)
        void KeepHud()
        {
            if (sim.keepCount == 0 || cam == null || Hud.I == null) return;
            bool txt = (hudFrame++ % 6) == 0;
            if (txt) Hud.I.KeepLive(sim.Collateral(), L.keepMax);
            if (keepIntroT > 0f && phase != Phase.Build) keepIntroT = Mathf.Max(0f, keepIntroT - Time.unscaledDeltaTime);
            bool vis = phase != Phase.Build;
            bool introShield = keepIntroT > 0f && vis;
            for (int i = 0; i < keepGroups.Count; i++)
            {
                var g = keepGroups[i];
                if (txt)
                {
                    int h = 0;
                    foreach (var o in g.list) if (sim.KeepHurt(o)) h++;   // U-185: small rubble alone does not count
                    g.pct = Mathf.RoundToInt(100f * h / Mathf.Max(1, g.list.Count));
                }
                bool on = vis && (g.pct > 0 || introShield);
                Vector2 sp = Vector2.zero;
                if (on)
                {
                    Vector3 c = Vector3.zero; float top = 0f; int n = 0;
                    foreach (var o in g.list) if (!o.dead && o.go != null) { var q = o.P; c += q; top = Mathf.Max(top, q.y + o.half.y); n++; }
                    var w = n > 0 ? new Vector3(c.x / n, top + 1.1f, c.z / n) : g.home;
                    var s = cam.WorldToScreenPoint(w);
                    on = s.z > 0f; sp = new Vector2(s.x, s.y);
                }
                Hud.I.KeepTag(i, on, sp, g.pct);
            }
        }

        // ------------------------------------------------------------------ U-61b: the Ball reticle (web ballRet)
        // On while the Ball is aimed in the plan phase: at the target's front face (web: focus, y = max(1.4, 0.3 H), the
        // footprint's front), or where a refused tap landed (red, shaking) until the next swing. Hidden during the swing.
        void RetStep()
        {
            bool on = phase == Phase.Plan && armed == "wreck" && ballSwings > 0 && !paused && !swinging;   // hidden for the whole swing (WaveDone can drop back to Plan mid-swing, U-77d)
            if (!on)
            {
                if (retShown && Hud.I != null) Hud.I.Reticle(false, Vector2.zero, false, 0);
                retShown = false; retW = null; retAt = null; retBad = false;
                return;
            }
            if (!retW.HasValue) retW = RetDefault();
            Vector2 p;
            if (retAt.HasValue) p = retAt.Value;
            else { var s = cam.WorldToScreenPoint(retW.Value); p = new Vector2(s.x, s.y); }
            Hud.I.Reticle(true, p, retBad, ballSwings);
            retShown = true;
        }

        // U-161: the default reticle sits on the main building (the tallest one; a near tie goes to the one with more parts the
        // Ball can break), at 0.4 of its height on the face toward the camera, on a part the Ball breaks (not steel) that the
        // camera actually sees there. Before, it took the front of the whole level's box at 0.3 H, which on L14 is the steel
        // deck of a low wing (4.7 % for two swings against 56 % on the dome).
        // U-303(4) (vòng tester bản 107): RetAimH = the aim's height above the main building's lowest part (share of its height),
        // RetAimSide = toward a front corner (-1 left .. 1 right across the view, 0 = the middle of the face); when no part the
        // Ball breaks is in sight there, the U-161 aim at 0.4 H. Statics so tools/bench/u303.cs can sweep them without a compile.
        // Measured in Unity (build 01/01, 1080x1920, 2 swings at the default reticle, score 6 s after each): 0.4 H in the middle:
        // L9 64.4 / 62.5 / 58.7 % at swing 1 (94.1 / 99.1 % = won at swing 2), L20 69.6 / 33.3 / 37.1 % at swing 1 (two won by the
        // late fall), L26 0 -> 77.9 / 70.3, L45 0 -> 79.1 (swing 1 dents the 1040 hp core, swing 2 breaks it); the foot (0.1 H):
        // L9 1.2 % once and 63.3 % once at swing 1, L20 0 -> 46.0, L26 3.3 -> 5.2, L45 0.2 -> 2.3; corners split (L9 right 67.1,
        // left 4.1). So the default stays 0.4 H in the middle. The tester's 1 % on L9 (107-r1/m51.jpg) was a swing at the ground
        // floor (its glass broke, the face under the reticle did not): the Ball goes where the finger taps.
        public static float RetAimH = 0.4f, RetAimSide = 0f;
        Vector3 RetDefault()
        {
            var f = cam.transform.forward; f.y = 0f;
            if (f.sqrMagnitude < 1e-4f) f = Vector3.forward;
            f.Normalize();
            var tops = new Dictionary<string, float>(); var brk = new Dictionary<string, int>();
            foreach (var b in sim.blocks)
            {
                if (!RetPart(b)) continue;
                string id = b.d != null && b.d.bid != null ? b.d.bid : "";
                float t = b.P.y + b.half.y, t0;
                tops[id] = tops.TryGetValue(id, out t0) ? Mathf.Max(t0, t) : t;
                int n0; brk.TryGetValue(id, out n0); brk[id] = n0 + (Sim.Breakable(b) ? 1 : 0);
            }
            if (tops.Count == 0) return new Vector3(L.padX, 1.4f, L.padZ);
            string main = null; float mTop = 0f; int mBrk = 0;
            foreach (var kv in tops)
            {
                int nb = brk[kv.Key];
                bool better = main == null || kv.Value > mTop + 1f || (kv.Value > mTop - 1f && nb > mBrk);
                if (better) { main = kv.Key; mTop = kv.Value; mBrk = nb; }
            }
            var c = Vector3.zero; int n = 0;
            foreach (var b in sim.blocks) if (RetPart(b) && RetBid(b) == main) { c += b.P; n++; }
            c /= n;
            float front = 0f;   // how far the nearest part of the main building stands in front of its centre, toward the camera
            foreach (var b in sim.blocks) if (RetPart(b) && RetBid(b) == main) front = Mathf.Max(front, Vector3.Dot(c - b.P, f));
            // U-303(4): its lowest point and how far it reaches right / left of its centre across the view (r = the camera's right)
            var r = new Vector3(f.z, 0f, -f.x);
            float baseY = float.MaxValue, sideR = 0f, sideL = 0f;
            foreach (var b in sim.blocks)
            {
                if (!RetPart(b) || RetBid(b) != main) continue;
                baseY = Mathf.Min(baseY, b.P.y - RetDepth(b, Vector3.up));
                float o = Vector3.Dot(b.P - c, r), e = RetDepth(b, r);
                sideR = Mathf.Max(sideR, o + e); sideL = Mathf.Max(sideL, e - o);
            }
            baseY = Mathf.Clamp(baseY, 0f, mTop);
            // breakable parts of the main building, nearest the aim point first; the first one the camera sees at its front face wins
            var cand = new List<Member>();
            foreach (var b in sim.blocks) if (RetPart(b) && RetBid(b) == main && Sim.Breakable(b)) cand.Add(b);
            var aim = Vector3.zero;
            for (int pass = 0; pass < 2; pass++)
            {
                // pass 0: the foot (or corner) of U-303(4); pass 1: the U-161 aim, 0.4 H in the middle of the face
                float h = pass == 0 ? RetAimH : 0.4f, sd = pass == 0 ? RetAimSide : 0f;
                if (pass == 1 && Mathf.Abs(RetAimH - 0.4f) < 1e-3f && RetAimSide == 0f) break;   // pass 0 was that aim already
                aim = new Vector3(c.x, Mathf.Max(1.4f, baseY + (mTop - baseY) * h), c.z) + r * ((sd >= 0f ? sideR : sideL) * sd) - f * front;
                var a = aim;
                cand.Sort((x, y) => (x.P - a).sqrMagnitude.CompareTo((y.P - a).sqrMagnitude));
                for (int i = 0; i < cand.Count && i < 16; i++)
                {
                    var b = cand[i];
                    var p = b.P - f * (RetDepth(b, f) * 0.9f);
                    var sp = cam.WorldToScreenPoint(p);
                    if (sp.z <= 0f) continue;
                    Member m; Vector3 pt, nm;
                    if (PickAt(new Vector2(sp.x, sp.y), out m, out pt, out nm) && m != null && !m.keep && !m.anchor && Sim.Breakable(m) && RetBid(m) == main) return pt;
                }
            }
            return aim;
        }

        static bool RetPart(Member b) { return !b.keep && !b.anchor && !b.prop && !b.dead && b.rb != null; }
        static string RetBid(Member b) { return b.d != null && b.d.bid != null ? b.d.bid : ""; }
        // half the depth of a part's box along f (its camera-facing face is this far in front of its centre)
        static float RetDepth(Member b, Vector3 f)
        {
            var q = b.Q;
            return Mathf.Abs(Vector3.Dot(q * Vector3.right, f)) * b.half.x + Mathf.Abs(Vector3.Dot(q * Vector3.up, f)) * b.half.y + Mathf.Abs(Vector3.Dot(q * Vector3.forward, f)) * b.half.z;
        }

        // U-189: BLAST clears the toast on screen (UIKit's own pill, a direct child of UI.root named "toast"; UIKit is art's file,
        // so it is hidden from here). Its fade coroutine runs on and only turns it off again; the next UI.Toast shows it as usual.
        static void HideToast()
        {
            if (UI.root == null) return;
            var t = UI.root.Find("toast");
            if (t != null) t.gameObject.SetActive(false);
        }

        // web bstTap: a miss (or a refused hit) moves the reticle there, red, with a shake; a miss also says so
        void RetRefuse(Vector2 screen, bool miss)
        {
            retAt = screen; retBad = true;
            if (Hud.I != null) Hud.I.RetShake();
            if (miss) { AudioMan.I.Sfx("tap"); UI.Toast("Tap the building"); }
        }

        void EnterPlan()
        {
            phase = Phase.Plan;
            if (rescBack > 0) { UI.Toast("+" + rescBack + " TNT from your rescue"); rescBack = 0; }   // U-300(1): the one line
            if (keepGroups.Count > 0) keepIntroT = 1.5f;   // U-135: small shield over blue building roofs for 1.5 s
            if (lesson1) LessonStart();   // U-361
        }

        static Vector3 OnHost(Member h, Vector3 local) { return h.P + h.Q * local; }

        // U-361: the L1 lesson needs L1's plan as the workshop made it (L01.json e1473f1a): plan 0 and 1 the two TNT on small
        // pagoda 1's post (block 98, its z+ face), plan 2 the one on small pagoda 2's corner post (block 125, its z- face); the
        // rest is the big pagoda's answer. The lesson wave was measured in Unity with exactly these spots (24 / 24 runs: both small
        // pagodas down, the big one untouched, 18.7-20.4 %, do-unity/0102-144518-c). Spots are kept in the post's own frame at
        // the level's pose (as BotBench / play.cs place a plan entry), so they ride the post.
        void LessonStart()
        {
            var b = PlanHost(0); var c = PlanHost(2);
            if (b == null || c == null || c == b || L.plan[1].Key != L.plan[0].Key || b.d == null || c.d == null)
            {
                Debug.LogWarning("U-361: L1 has no lesson spots in its plan (0 + 1 on one post, 2 on another): no lesson");
                lesson1 = false; return;
            }
            lessonLocB = Quaternion.Inverse(b.d.q) * (L.plan[0].Value - b.d.p);
            lessonLocC0 = Quaternion.Inverse(c.d.q) * (L.plan[2].Value - c.d.p);
            lessonHasC1 = OtherFace(c, lessonLocC0, out lessonLocC1);
            lessonLocC = lessonLocC0; lessonStep = 0; lessonSeeT = 0f;
            tutor = Tutor.Make("Tap to place TNT!", true);
            tutor.target = LessonRing;
            Tut("l1_place", false);
        }

        // U-361: a spot on its part now and the face it is on, as BotBench / play.cs place a plan entry (point = P + Q x spot,
        // normal = from the part's middle to the point, flat)
        static void LessonSpot(Member h, Vector3 local, out Vector3 p, out Vector3 n)
        {
            p = h.P + h.Q * local; n = p - h.P; n.y = 0f;
            n = n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward;
        }

        // U-361: the corner post's other outer face: the plan's point is on one side face (x or z in the post's own frame); the
        // same height, the middle of the side face beside it that looks away from the middle of the house (its ground storey,
        // Group.d.c). L1: post 125 of small pagoda 2, plan face z- (web -4.10, 1.75, -15.48), this one x- (web -4.48, 1.75,
        // -15.10); the lesson wave was measured on both, 12 runs each. False = no such face (a post in the middle of a side).
        static bool OtherFace(Member h, Vector3 lp, out Vector3 alt)
        {
            alt = lp;
            if (h.d == null || h.baseG == null || h.baseG.d == null) return false;
            var mid = new Vector3(h.baseG.d.c.x, h.d.p.y, h.baseG.d.c.y);
            var o = Quaternion.Inverse(h.d.q) * (h.d.p - mid);   // from the house's middle to the post, in the post's frame
            bool onZ = Mathf.Abs(lp.z) / Mathf.Max(0.01f, h.half.z) >= Mathf.Abs(lp.x) / Mathf.Max(0.01f, h.half.x);
            if (onZ) { if (Mathf.Abs(o.x) < 0.3f) return false; alt = new Vector3(Mathf.Sign(o.x) * h.half.x, lp.y, 0f); }
            else { if (Mathf.Abs(o.z) < 0.3f) return false; alt = new Vector3(0f, lp.y, Mathf.Sign(o.z) * h.half.z); }
            return true;
        }

        // U-361: of the two faces of small pagoda 2's post, the one turned more to the camera takes the ring (lessonLocC; a tie
        // keeps the plan's face). Returns how much it is turned (its normal . the way to the camera): about -0.7 in the opening
        // view, where the big pagoda hides that house, about +0.7 a quarter turn away either way (Unity yaw 45 deg poses).
        float LessonFaceC()
        {
            var h = PlanHost(2);
            lessonLocC = lessonLocC0;
            if (h == null || h.dead || h.go == null || cam == null) return -1f;
            Vector3 cp = cam.transform.position, p, n;
            LessonSpot(h, lessonLocC0, out p, out n);
            float d0 = Vector3.Dot(n, (cp - p).normalized);
            if (!lessonHasC1) return d0;
            LessonSpot(h, lessonLocC1, out p, out n);
            float d1 = Vector3.Dot(n, (cp - p).normalized);
            if (d1 > d0 + 0.02f) { lessonLocC = lessonLocC1; return d1; }
            return d0;
        }

        // U-361: the live TNT on a part; the first TNT of small pagoda 1's stack (the ring of step 1 is on its picture)
        int LiveOn(Member m) { int n = 0; if (m != null) foreach (var c in charges) if (!c.fired && c.host == m) n++; return n; }
        Charge LessonHead() { var b = PlanHost(0); return b == null ? null : charges.Find(c => !c.fired && c.host == b && c.stack == null); }

        // U-361: where the ring is (the Tutor's target): steps 0 and 3 the spot, step 1 the TNT picture, else nowhere
        Vector2? LessonRing()
        {
            if (!lesson1 || cam == null) return null;
            if (lessonStep == 1)
            {
                var t = LessonHead();
                if (t == null || t.go == null) return null;
                return ScreenOf(t.art != null ? t.art.position : t.world);
            }
            if (lessonStep != 0 && lessonStep != 3) return null;
            var h = PlanHost(lessonStep == 0 ? 0 : 2);
            if (h == null || h.dead || h.go == null) return null;
            Vector3 p, n; LessonSpot(h, lessonStep == 0 ? lessonLocB : lessonLocC, out p, out n);
            return ScreenOf(p);
        }

        // U-361: the step's words and ring. 2 = the swipe pill alone (the Tutor stays, drawn nowhere: still one lesson at a time)
        void LessonTo(int s)
        {
            lessonStep = s; lessonSeeT = 0f;
            if (s != 2) LessonSwipeOff();
            if (s == 1) { tutor.dim = true; tutor.SetText("Tap again for ×2!"); Tut("l1_x2", false); }
            else if (s == 2) { if (lessonSwipe == null) { lessonSwipe = Moment.Make("Swipe to turn", true); AudioMan.I.Sfx("tap"); } Tut("l1_swipe", false); }
            else if (s == 3) { tutor.dim = true; tutor.SetText("One more TNT!"); Tut("l1_more", false); }
            else if (s == 4)
            {
                tutor.dim = false; tutor.SetText("Tap BLAST!"); tutor.target = BlastScreen;
                Hud.I.ShowBlast(true, true); Hud.I.GlowBlast(); Tut("l1_blast", false);
            }
        }

        void LessonSwipeOff() { if (lessonSwipe != null) { lessonSwipe.Out(); lessonSwipe = null; } }

        // U-361: "Your turn!" over the TNT count once, back in Plan after the lesson's BLAST (the pill of U-310's "Blast again!",
        // it takes no taps); gone after YourTurnT s, at the first touch, or when Plan ends
        void YourTurn()
        {
            TurnPillOut();
            turnPill = Moment.Make("Your turn!", false); turnPill.above = TntTop;
            turnPillT = 0f; turnTouch = false;
            AudioMan.I.Sfx("tap"); Hud.I.CallTnt();
            Tut("l1_turn", true);
        }

        void TurnPill(float udt)
        {
            if (turnPill == null) return;
            turnPillT += udt;
            if (turnTouch || turnPillT > YourTurnT || phase != Phase.Plan) TurnPillOut();
        }

        void TurnPillOut() { if (turnPill != null) { turnPill.Out(); turnPill = null; } turnTouch = false; }

        Member PlanHost(int k) { return k < L.plan.Count && L.plan[k].Key >= 0 && L.plan[k].Key < sim.blocks.Count ? sim.blocks[L.plan[k].Key] : null; }
        Vector2 ScreenOf(Vector3 w) { return cam.WorldToScreenPoint(w); }

        // ------------------------------------------------------------------ U-361: the L1 lesson (Khai 02/01/2027)
        // Steps move on from what is on the posts (a bench that places by Game.Place goes through them too): 0 -> 1 the first
        // TNT is on small pagoda 1's post, 1 -> 2 the second on it (-> 3 at once when the view is already turned), 2 -> 3 a face
        // of small pagoda 2's post is turned to the camera with no finger down for LessonSeeT s (a quarter turn either way; the
        // camera has settled), 3 -> 2 turned back away, 2 / 3 -> 4 a TNT is on that post. U-360: no double-tap lesson (only BLAST
        // fires); U-361: L2 and L3 have no lesson of their own any more ("Swipe to turn", the L2 hand, U-310 "Blast again" off)
        // and L1 has no idle hint after its lesson.
        void Lessons(float udt)
        {
            if (!lesson1 || tutor == null) return;
            var b = PlanHost(0); var c = PlanHost(2);
            int nb = LiveOn(b);
            if (lessonStep == 0 && nb >= 1) LessonTo(1);
            if (lessonStep == 1 && nb >= 2) LessonTo(LessonFaceC() > LessonSeeDot ? 3 : 2);
            if (lessonStep != 2 && lessonStep != 3) return;
            if (LiveOn(c) >= 1) { LessonTo(4); return; }
            float dot = LessonFaceC();
            bool flip = lessonStep == 2 ? dot > LessonSeeDot : dot < -LessonSeeDot;
            bool still = downId == int.MinValue && !pinching;   // no finger on the town (a drag still turning the view)
            lessonSeeT = flip && still ? lessonSeeT + udt : 0f;
            if (lessonSeeT >= LessonSeeT) LessonTo(lessonStep == 2 ? 3 : 2);
        }

        // ------------------------------------------------------------------ U-310: L2 "blast again" (Khai 01/01/2027)
        // After an L2 TNT wave that was not enough, with TNT left (the L2 lesson's first BLAST drops the tower A and the right
        // house D: 42 %, 107-r1/m6.jpg): (a) once the world is still, "8 TNT left. Blast again!" over the dock, the count bounces
        // and glows (Hud.CallTnt), for AgainPillT s or until a touch; (b) the hand on the plan spots of the buildings still really
        // standing, the most standing mass first (L2: the rear house B 41 + 44, then the left house C 69 + 71), "Hit what's left!";
        // (c) the hand on BLAST, "Tap BLAST!", TNT still in stock; (d) U-310 (b): that BLAST not enough with TNT left: round 2,
        // (b) + (c) again on what a finger reaches now, no second dock line (L2 on the hand: blast 2 drops C and D, D no longer
        // hides B44, the hand shows B41 + B44, blast 3 wins with 2 TNT left); (e) the BLAST of the last round not enough: the
        // "Blast again!" pill once (IntroDef steps), nothing more. Sim.BaseRule drops a house when two of its posts are gone and
        // L2's posts stand 6.3-8.3 m apart (TNT reach 3.8 m), so each house takes its two plan TNT. Nothing is locked: TNT
        // elsewhere and BLAST work at every step. Marked ("t2again" and "steps") at the second BLAST (the end of
        // round 1: the player has blasted again); the meter reaching the target in Plan (a late fall) ends it (unmarked before
        // that BLAST), as a first wave that won never starts it.
        static IntroDef IntroById(string id) { foreach (var d in Intros.All) if (d.id == id) return d; return null; }

        // WaveEnd back in Plan: true = the lesson has this moment (no "Hit what still stands." toast)
        bool AgainWaveEnd()
        {
            if (!lessonAgain) return false;
            if (againStep == 5)
            {
                // U-310 (b): the BLAST of round 1 was not enough, TNT left: round 2 (spots at once, no dock line)
                if (againRound < AgainRounds && stock > 0)
                {
                    againRound++; againStep = 1; againT = 0f; againResume = true;
                    stepDef = null;
                    return true;
                }
                // the BLAST of the last round was not enough: the U-92 "Blast again!" pill once (over the count; BLAST glows once
                // a TNT is in)
                againStep = 6;
                if (stock <= 0 && !charges.Exists(c => !c.fired)) return false;
                stepDef = IntroById("steps"); momWait = 0;
                return stepDef != null;
            }
            if (againStep >= 1 && againStep <= 4)
            {   // a booster wave in the middle of it: again from the still world, without a second dock line
                AgainUiOff(); againStep = 1; againT = 0f; againResume = true;
                return true;
            }
            if (againStep != 0 || stock <= 0 || !charges.Exists(c => c.fired)) return false;
            againStep = 1; againRound = 1; againT = 0f; againResume = false;
            stepDef = null;
            swipeDef = null;   // a "Swipe to turn" not shown yet waits for L3 (unsaved): one lesson at a time
            return true;
        }

        void Again(float udt)
        {
            if (!lessonAgain || againStep < 1 || againStep > 4) return;
            if (phase != Phase.Plan || armed != null)
            {   // a booster armed or swinging: the lesson steps aside and comes back (spots, no dock line) when Plan is clear again
                if (againStep >= 2) { AgainUiOff(); againStep = 1; againT = 0f; againResume = true; }
                return;
            }
            if (pct >= L.target) { AgainUiOff(); againStep = 6; return; }   // a late fall reached it: PlanLive judges the win
            againT += udt;
            if (againStep == 1)
            {   // "Mọi thứ đứng yên": the settle dust has started and the bodies are calm (1.5 s at most)
                bool calm = sim.calmSteps * L.dt >= 0.3f;
                if (againT < 0.35f || (!calm && againT < 1.5f)) return;
                if (againResume) StartAgainSpots(); else ShowAgainPill();
                return;
            }
            if (againStep == 2)
            {   // the dock line for AgainPillT s (a touch skips it), then it fades out WHOLE before "Hit what's left!" comes (Lead
                // 01/01 13:1x: one line on screen at a time; Moment.Out fades 0.25 s, then the pill is gone)
                if (againFadeT < 0f)
                {
                    if (!againTap && againT < AgainPillT) return;
                    if (againPill != null) againPill.Out();
                    againFadeT = 0f;
                    return;
                }
                againFadeT += udt;
                if (againPill == null || againFadeT >= 0.4f) StartAgainSpots();
                return;
            }
            if (againStep == 3)
            {   // every spot taken (or gone), no TNT left, or more TNT placed than spots (the player's own way): on to BLAST
                AgainSee(udt);
                if (AgainNext() < 0 || stock <= 0 || charges.Count - againPlaced0 > againHost.Count) AgainBlastStep();
                return;
            }
            // 4: BLAST is locked with no TNT in, so the hand comes with the first one; then it stays until the player fires
            if (tutor == null && charges.Exists(c => !c.fired)) AgainBlastStep();
        }

        void ShowAgainPill()
        {
            againStep = 2; againT = 0f; againTap = false; againFadeT = -1f;
            if (moment != null) { var mo = moment; EndMoment(false); if (mo != null) Destroy(mo.gameObject); }   // one hint at a time
            againPill = Moment.Make(stock + " TNT left. Blast again!", false);
            againPill.above = TntTop;
            Hud.I.CallTnt();
            AudioMan.I.Sfx("tap");
            Tut("again_pill", false);
        }

        void StartAgainSpots()
        {
            if (againPill != null) { againPill.Out(); againPill = null; }
            againStep = 3; againT = 0f; againTap = false; againResume = false; againFadeT = -1f;
            againSeeT = 0f; if (cam != null) { againCamP = cam.transform.position; againCamQ = cam.transform.rotation; }
            againPlaced0 = charges.Count;
            AgainPick();
            if (againRound >= 2) lastAgainSpots2 = againHost.Count; else lastAgainSpots = againHost.Count;
            if (AgainNext() < 0)
            {
                // round 2 with no spot a finger reaches: as after the lesson, the "Blast again!" pill once (no hand waiting on
                // a TNT that may never come)
                if (againRound >= 2) { EndTutor(); againStep = 6; stepDef = IntroById("steps"); momWait = 0; return; }
                AgainBlastStep(); return;
            }
            EndTutor();
            tutor = Tutor.Make("Hit what's left!", false); lessonStep = 0;
            tutor.target = AgainTarget;
            Tut(againRound >= 2 ? "again2_spots" : "again_spots", false);
        }

        void AgainBlastStep()
        {
            againStep = 4; againT = 0f;
            if (!charges.Exists(c => !c.fired)) { EndTutor(); return; }
            if (tutor == null) tutor = Tutor.Make("", false);
            tutor.dim = false; tutor.labelBelow = false; tutor.SetText("Tap BLAST!");
            tutor.target = BlastScreen;
            Hud.I.GlowBlast();
            Tut(againRound >= 2 ? "again2_blast" : "again_blast", false);
        }

        // Blast() at steps 1-4: the player blasted again (on the hand or not). Round 2's BLAST saves the same marks again.
        void AgainFired()
        {
            AgainUiOff();
            againStep = 5;
            Save.D.Intro("t2again").f = 1;
            Save.D.Intro("steps").f = 1;   // learned here: the L10-14 "Blast again!" reminder is not needed
            Save.Write();
            Tut(againRound >= 2 ? "again2_done" : "again_done", true);
        }

        void AgainUiOff()
        {
            if (againPill != null) { againPill.Out(); againPill = null; }
            againFadeT = -1f;
            if (againStep == 3 || againStep == 4) EndTutor();
        }

        void AgainQuit() { AgainUiOff(); lessonAgain = false; againStep = 0; againRound = 0; }   // bench (PlacePlan): no lesson, nothing saved

        // the first spot (in order) still to take: no tap in its ring yet, its post still up, its part there (a part in front of /
        // beside the post may have come down since: the spot stays until AgainSee finds it again from the post, instead of being
        // dropped at once while its post stands), and no live TNT on the post, within AgainNear m of the spot, or near enough to
        // break the post (AgainKills)
        int AgainNext()
        {
            for (int k = 0; k < againHost.Count; k++)
            {
                if (againDone[k]) continue;
                var p = againPost[k];
                if (p.dead || !StandPart(p)) continue;
                var h = againHost[k];
                if (!RetPart(h)) continue;
                var w = OnHost(h, againLocal[k]);
                bool covered = false;
                foreach (var c in charges) if (!c.fired && (c.host == p || Vector3.Distance(c.world, w) < AgainNear || AgainKills(p, c.world))) { covered = true; break; }
                if (!covered) return k;
            }
            return -1;
        }

        Vector2? AgainTarget()
        {
            int k = AgainNext();
            if (k < 0 || cam == null) return null;
            var s = cam.WorldToScreenPoint(OnHost(againHost[k], againLocal[k]));
            if (s.z <= 0f) return null;
            return new Vector2(s.x, s.y);
        }

        // The spots: buildings (bid) with >= AgainStandK of their mass standing (StandPart, as the score counts it), the most
        // standing mass first (ties: plan order); each one's L.plan posts still there and standing, in plan order, moved with
        // their part since the level start (refP / refQ). Each post gets a point a finger reaches (AgainReach: on the post, else
        // on a part beside it whose TNT still breaks it); a post no finger reaches from here gets a stand-in post of the same
        // house that still drops it with the others (AgainStandIn); a house with a post that has neither, or whose posts would
        // not drop it (AgainDrops, Sim.BaseRule), is left out for the next one. A building that does not fit whole in what is
        // left of the cap is skipped for a smaller one that does (one TNT on a two-post house drops nothing); a first one bigger
        // than the cap is cut. Cap = AgainMax and stock - AgainKeep (1 at least while TNT is in stock). Round 2 (U-310 (b)): stock
        // - AgainKeep2, but never under 2 while 2 TNT are in stock: the hand is there to win now, and an L2 house needs both its
        // posts (with 3 left it shows 2, not 1 that drops nothing).
        int againAims;   // Aim calls left for this pick (the world is still, so one pick at most ~40 ms on L2)
        void AgainPick()
        {
            againHost.Clear(); againLocal.Clear(); againPost.Clear(); againDone.Clear();
            if (againRound >= 2) lastAgainPick += (lastAgainPick.Length > 0 ? " " : "") + "r2:"; else lastAgainPick = "";   // bench: round 1's pick stays
            againAims = 120;
            var tot = new Dictionary<string, float>();
            var up = new Dictionary<string, float>();
            foreach (var m in sim.blocks)
            {
                if (m.anchor || m.keep || m.prop) continue;
                string id = RetBid(m); if (id.Length == 0) continue;
                float t; tot.TryGetValue(id, out t); tot[id] = t + m.mass;
                if (!StandPart(m)) continue;
                float u; up.TryGetValue(id, out u); up[id] = u + m.mass;
            }
            var order = new Dictionary<string, int>();
            for (int k = 0; k < L.plan.Count; k++) { var h = PlanHost(k); if (h != null && !order.ContainsKey(RetBid(h))) order[RetBid(h)] = k; }
            var bids = new List<string>();
            foreach (var kv in up) if (order.ContainsKey(kv.Key) && kv.Value >= AgainStandK * tot[kv.Key]) bids.Add(kv.Key);
            bids.Sort((x, y) => { int cmp = up[y].CompareTo(up[x]); return cmp != 0 ? cmp : order[x].CompareTo(order[y]); });
            int cap = Mathf.Min(AgainMax, stock - (againRound >= 2 ? AgainKeep2 : AgainKeep));
            if (againRound >= 2) cap = Mathf.Max(cap, Mathf.Min(AgainMax, Mathf.Min(stock, 2)));
            if (cap < 1) cap = stock > 0 ? 1 : 0;
            var ks = new List<int>();
            var posts = new List<Member>(); var hosts = new List<Member>(); var pts = new List<Vector3>(); var tags = new List<string>();
            foreach (var id in bids)
            {
                if (againHost.Count >= cap) break;
                ks.Clear();
                for (int k = 0; k < L.plan.Count; k++)
                {
                    var h = PlanHost(k);
                    if (h == null || RetBid(h) != id || !RetPart(h) || !StandPart(h) || againPost.Contains(h)) continue;
                    bool dup = false; foreach (int j in ks) if (PlanHost(j) == h) dup = true;
                    if (!dup) ks.Add(k);
                }
                if (ks.Count == 0 || (againHost.Count > 0 && againHost.Count + ks.Count > cap)) continue;
                posts.Clear(); hosts.Clear(); pts.Clear(); tags.Clear();
                bool ok = true, cut = false;
                for (int i = 0; i < ks.Count; i++)
                {
                    if (againHost.Count + posts.Count >= cap) { cut = true; break; }
                    var h = PlanHost(ks[i]);
                    Member host, alt; Vector3 w;
                    if (AgainReach(h, h.P + h.Q * (Quaternion.Inverse(h.refQ) * (L.plan[ks[i]].Value - h.refP)), out host, out w))
                    {
                        posts.Add(h); hosts.Add(host); pts.Add(w); tags.Add(AgainTag(h) + (host != h ? ">" + AgainTag(host) : ""));
                        continue;
                    }
                    // the house's posts taken so far and still to take: a stand-in must drop the house with one of them
                    var rest = new List<Member>(posts);
                    for (int j = i + 1; j < ks.Count; j++) rest.Add(PlanHost(ks[j]));
                    if (AgainStandIn(h, rest, out alt, out host, out w))
                    {
                        posts.Add(alt); hosts.Add(host); pts.Add(w);
                        tags.Add(AgainTag(h) + "=" + AgainTag(alt) + (host != alt ? ">" + AgainTag(host) : ""));
                        continue;
                    }
                    ok = false; tags.Add(AgainTag(h) + "!");
                    break;
                }
                if (!ok || posts.Count == 0 || (!cut && !AgainDrops(posts)))
                {   // a finger cannot bring this house down from here: the next house
                    lastAgainPick += (lastAgainPick.Length > 0 ? " " : "") + "skip(" + string.Join(",", tags.ToArray()) + ")";
                    continue;
                }
                for (int i = 0; i < posts.Count; i++)
                {
                    againPost.Add(posts[i]); againHost.Add(hosts[i]); againDone.Add(false);
                    againLocal.Add(Quaternion.Inverse(hosts[i].Q) * (pts[i] - hosts[i].P));
                    lastAgainPick += (lastAgainPick.Length > 0 ? " " : "") + tags[i];
                }
            }
        }

        static string AgainTag(Member m) { return m == null ? "-" : RetBid(m) + m.i; }
        static float XzDist(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }

        // the point of o's box nearest to p (Sim.NearestPoint: the blast measures its damage to this point)
        static Vector3 BoxPoint(Member o, Vector3 p)
        {
            var lp = Quaternion.Inverse(o.Q) * (p - o.P);
            lp.x = Mathf.Clamp(lp.x, -o.half.x, o.half.x); lp.y = Mathf.Clamp(lp.y, -o.half.y, o.half.y); lp.z = Mathf.Clamp(lp.z, -o.half.z, o.half.z);
            return o.Q * lp + o.P;
        }

        // the farthest one TNT may sit from the post's box and still break it (Sim.Boom: tntDmg x (1 - d/R)^1.1 x the material's
        // dmg, less its armour, against the post's hp now, with a 1.3x margin); 0 = one TNT off the post never breaks it
        // (L2 wood posts, hp 30 vs 260: 3.1 m)
        float AgainKillR(Member post)
        {
            if (post == null || post.def == null || L.tntRadius <= 0f) return 0f;
            float per = L.tntDmg * post.def.dmg * (post.def.armor > 0f ? 1f - post.def.armor : 1f);
            if (per <= 0f) return 0f;
            float need = Mathf.Max(0f, post.hp) * 1.3f / per;   // (1 - d/R)^1.1 must reach this
            if (need >= 1f) return 0f;
            return L.tntRadius * (1f - Mathf.Pow(need, 1f / 1.1f));
        }
        bool AgainKills(Member post, Vector3 w) { float r = AgainKillR(post); return r > 0f && Vector3.Distance(BoxPoint(post, w), w) <= r; }

        // the posts' TNT drop their house (Sim.BaseRule: a broken pier with another broken pier of its group within reach x gap;
        // a post that is no pier, a group already down or a one-post rule cannot be judged here and passes)
        static bool AgainDrops(List<Member> posts)
        {
            foreach (var p in posts)
            {
                var G = p.baseG;
                if (G == null || G.d == null || G.done || G.d.n <= 1 || G.d.rule == "keep" || G.d.rule == "none") return true;
                float lim = G.d.reach * G.d.gap;
                foreach (var q in G.piers)
                    if (q != p && (q.dead || posts.Contains(q)) && XzDist(q.spawn, p.spawn) <= lim) return true;
            }
            return false;
        }

        // a screen point a finger can use: inside the view (4 % margins) and on no HUD / card graphic (the same UI raycast that
        // keeps such a touch off the town: EventSystem.IsPointerOverGameObject in HandleInput)
        bool AgainOnScreen(Vector2 s)
        {
            if (cam == null) return false;
            float W = cam.pixelWidth, H = cam.pixelHeight;
            if (s.x < W * 0.04f || s.x > W * 0.96f || s.y < H * 0.04f || s.y > H * 0.96f) return false;
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es == null) return true;
            var pe = new UnityEngine.EventSystems.PointerEventData(es);
            pe.position = s;
            againUi.Clear(); es.RaycastAll(pe, againUi);
            return againUi.Count == 0;
        }

        // a finger at the screen point of `world` (Aim, as Tap does): true when it lands on a part that takes a TNT and that TNT
        // (Place: the hit point + 0.18 m along the face) breaks the post; m / hp = that part and the point. A part other than the
        // post must be standing (build 01/01 18:4x, u310.cs at 1320x2868: the tap at B41 landed on A34, a piece of the fallen
        // spire lying in front of it; AgainNext then skipped that spot, its part being down, so the hand went straight to B44,
        // house B got one TNT and blast 3 made 63 %)
        bool AgainTapAt(Member post, Vector3 world, out Member m, out Vector3 hp)
        {
            m = null; hp = world;
            if (cam == null || againAims <= 0) return false;
            var s = cam.WorldToScreenPoint(world);
            if (s.z <= 0f) return false;
            var sp = new Vector2(s.x, s.y);
            if (!AgainOnScreen(sp)) return false;
            againAims--;
            Vector3 hn; bool touched;
            if (!Aim(sp, out m, out hp, out hn, out touched) || m == null || !RetPart(m)) { m = null; return false; }
            if (m != post && (!StandPart(m) || !AgainKills(post, hp + hn * 0.18f))) { m = null; return false; }
            return true;
        }

        // U-310 (build 01/01 13:1x: after L2's first BLAST the tap at B44 landed on D105 in front of it): the point nearest to w0
        // that a finger reaches and whose TNT breaks the post. (a) On the post: 7 heights from 0.4 m over its foot to 0.4 m under
        // its top, at w0's face offset, the nearest to w0's height first. (b) On a part beside it: for each standing part within
        // AgainKillR of the post, its point nearest the post's axis, the nearest part first (at most 10).
        bool AgainReach(Member post, Vector3 w0, out Member host, out Vector3 w)
        {
            host = null; w = w0;
            if (cam == null || post == null || post.dead) return false;
            Vector3 upAx = post.Q * Vector3.up;
            float h0 = Vector3.Dot(w0 - post.P, upAx), lo = 0.4f - post.half.y, hi = post.half.y - 0.4f;
            if (hi < lo) { lo = 0f; hi = 0f; }
            Vector3 off = w0 - post.P - upAx * h0;   // the plan point's face offset, kept at every height
            var hs = new List<float>();
            for (int i = 0; i < 7; i++) hs.Add(Mathf.Lerp(lo, hi, i / 6f));
            hs.Sort((a, b) => Mathf.Abs(a - h0).CompareTo(Mathf.Abs(b - h0)));
            Member m; Vector3 hp;
            foreach (float y in hs)
                if (AgainTapAt(post, post.P + off + upAx * y, out m, out hp)) { host = m; w = hp; return true; }
            float reach = AgainKillR(post);
            if (reach <= 0f) return false;
            var near = new List<Member>(); var nearW = new List<Vector3>(); var nearD = new List<float>();
            foreach (var q in sim.blocks)
            {
                if (q == post || !RetPart(q) || !StandPart(q)) continue;
                float bd = float.MaxValue; Vector3 bw = q.P;
                for (int i = 0; i < 3; i++)
                {
                    var cp = BoxPoint(q, post.P + upAx * Mathf.Lerp(lo, hi, i / 2f));
                    float d = Vector3.Distance(BoxPoint(post, cp), cp);
                    if (d < bd) { bd = d; bw = cp; }
                }
                if (bd > reach * 0.8f) continue;   // room for the TNT's 0.18 m off the face
                near.Add(q); nearW.Add(bw); nearD.Add(bd);
            }
            var idx = new List<int>();
            for (int i = 0; i < near.Count; i++) idx.Add(i);
            idx.Sort((a, b) => nearD[a].CompareTo(nearD[b]));
            for (int n = 0; n < idx.Count && n < 10; n++)
                if (AgainTapAt(post, nearW[idx[n]], out m, out hp)) { host = m; w = hp; return true; }
            return false;
        }

        // a post no finger reaches: the nearest other standing pier of its group (AgainReach) that still drops the house with
        // one of `rest` (the house's other posts to take) or with a pier already broken (Sim.BaseRule reach x gap)
        bool AgainStandIn(Member post, List<Member> rest, out Member alt, out Member host, out Vector3 w)
        {
            alt = null; host = null; w = Vector3.zero;
            var G = post != null ? post.baseG : null;
            if (G == null || G.d == null) return false;
            float lim = G.d.reach * G.d.gap;
            var cand = new List<Member>();
            foreach (var q in G.piers)
            {
                if (q == post || rest.Contains(q) || againPost.Contains(q) || !RetPart(q) || !StandPart(q)) continue;
                bool pairs = G.d.n <= 1;
                foreach (var o in G.piers) if (!pairs && o != q && (o.dead || rest.Contains(o)) && XzDist(o.spawn, q.spawn) <= lim) pairs = true;
                if (pairs) cand.Add(q);
            }
            cand.Sort((a, b) => XzDist(a.spawn, post.spawn).CompareTo(XzDist(b.spawn, post.spawn)));
            for (int n = 0; n < cand.Count && n < 4; n++)
                if (AgainReach(cand[n], cand[n].P, out host, out w)) { alt = cand[n]; return true; }
            host = null;
            return false;
        }

        // U-310: every 0.5 s of a still view (no finger down, the camera not moving) the hand's spot is tapped in thought: rubble
        // that slid in front of it, or a turned view -> the same post from another point, else a stand-in post; neither: the spot
        // is dropped and the hand moves on (it never waits on a spot no finger can take)
        void AgainSee(float udt)
        {
            if (cam == null) return;
            var ct = cam.transform;
            bool still = (ct.position - againCamP).sqrMagnitude < 1e-4f && Quaternion.Angle(ct.rotation, againCamQ) < 0.05f;
            againCamP = ct.position; againCamQ = ct.rotation;
            if (!still || downId != int.MinValue || pinching) { againSeeT = 0f; return; }
            againSeeT += udt;
            if (againSeeT < 0.5f) return;
            againSeeT = 0f;
            int k = AgainNext();
            if (k < 0) return;
            var post = againPost[k];
            Member m, host, alt; Vector3 hp, w;
            againAims = 60;
            if (AgainTapAt(post, OnHost(againHost[k], againLocal[k]), out m, out hp)) return;
            var rest = new List<Member>();
            for (int j = 0; j < againPost.Count; j++) if (j != k) rest.Add(againPost[j]);
            string was = AgainTag(post);
            if (AgainReach(post, post.P, out host, out w)) alt = post;
            else if (!AgainStandIn(post, rest, out alt, out host, out w)) { againDone[k] = true; lastAgainPick += " drop(" + was + ")"; return; }
            againPost[k] = alt; againHost[k] = host; againLocal[k] = Quaternion.Inverse(host.Q) * (w - host.P);
            lastAgainPick += " see(" + was + (alt != post ? "=" + AgainTag(alt) : "") + (host != alt ? ">" + AgainTag(host) : "") + ")";
        }

        // ------------------------------------------------------------------ U-92: moment lessons (web intro.js inSwipe / inStep)
        // Swipe to turn: on plan (0.8 s in, nothing else on screen), levels 16-19 until done; done the first time the PLAYER turns
        // the view in plan on any level (a drag that ends a quarter turn away, not a game camera move); 12 s or leaving plan hides
        // it unsaved (shows again on the next level of the window). Blast again!: after a TNT wave that was not enough with TNT
        // left, levels 10-14: the pill over the TNT count, the count pulses, once a TNT is placed BLAST glows; done (saved) at
        // the next BLAST or after 10 s; leaving the level hides it unsaved. Neither takes taps, names a spot or blocks input.
        float CamYaw() { return cam != null ? cam.transform.eulerAngles.y : 0f; }

        void Turned()
        {
            foreach (var d in Intros.All)
                if (d.how == "moment" && d.mode == "swipe" && !Save.D.IntroDone(d.id)) Intros.MomentDone(d.id);
            if (moment != null && momDef != null && momDef.mode == "swipe") { Tut("m_" + momDef.id + "_done", true); AudioMan.I.Sfx("tap"); EndMoment(false); }
        }

        void ShowMoment(IntroDef d)
        {
            momDef = d; momT = 0; momGlowB = false; tntPulseT = 1.6f;
            moment = Moment.Make(d.title, d.mode == "swipe");
            if (d.mode != "swipe") moment.above = TntTop;
            AudioMan.I.Sfx("tap");
            Tut("m_" + d.id, false);
        }

        void EndMoment(bool save)
        {
            if (save && momDef != null) { Tut("m_" + momDef.id + "_done", true); Intros.MomentDone(momDef.id); }
            if (moment != null) moment.Out();
            moment = null; momDef = null;
        }

        Vector2? TntTop()
        {
            var r = Hud.I != null ? Hud.I.TntRect : null;
            if (r == null || !r.gameObject.activeInHierarchy) return null;
            return RectTransformUtility.WorldToScreenPoint(null, r.TransformPoint(new Vector3(r.rect.center.x, r.rect.yMax, 0f)));
        }

        void Moments(float udt)
        {
            // the turn check runs for 1.2 s after a drag in plan: the camera eases to the new quarter (a short drag springs back)
            if (turnCheckT >= 0f)
            {
                turnCheckT += udt;
                if (phase != Phase.Plan) turnCheckT = -1f;
                else if (Mathf.Abs(Mathf.DeltaAngle(turnYaw0, CamYaw())) > 30f) { turnCheckT = -1f; Turned(); }
                else if (turnCheckT > 1.2f) turnCheckT = -1f;
            }
            if (moment != null)
            {
                momT += udt;
                if (momDef.mode == "swipe")
                {
                    float maxT = levelIdx == 1 ? 6f : 10f;   // U-138: L2 moves on after 6 s (unsaved -> reminds at L3)
                    if (phase != Phase.Plan || momT > maxT) EndMoment(false);
                    return;
                }
                if (phase != Phase.Plan || momT > 10f) { EndMoment(true); return; }
                if (!momGlowB && charges.Exists(c => !c.fired)) { momGlowB = true; Hud.I.GlowBlast(); }
                if (!momGlowB)
                {
                    tntPulseT += udt;
                    var tr = Hud.I.TntRect;
                    if (tntPulseT >= 1.6f && tr != null && !Save.D.rm) { tntPulseT = 0; UI.Bump(tr, 1.1f, 0.3f); }
                }
                return;
            }
            if (phase != Phase.Plan || tutor != null || forcing || armed != null || (againStep >= 1 && againStep <= 4) || boostWait) { momWait = 0; return; }   // U-310 / U-323: one lesson at a time
            momWait += udt;
            if (swipeDef != null && momWait > 0.8f)
            {
                var d = swipeDef; swipeDef = null;
                if (!Save.D.IntroDone(d.id)) ShowMoment(d);
                return;
            }
            if (stepDef != null && momWait > 0.3f) { var d = stepDef; stepDef = null; ShowMoment(d); }
        }

        Vector2? BlastScreen()
        {
            var r = Hud.I != null ? Hud.I.BlastRect : null;
            if (r == null || !r.gameObject.activeInHierarchy) return null;
            return RectTransformUtility.WorldToScreenPoint(null, r.TransformPoint(r.rect.center));
        }

        void EndTutor() { if (tutor != null) Destroy(tutor.gameObject); tutor = null; forcing = false; }

        // ------------------------------------------------------------------ U-23b: forced first use (web intro.js inForcedWait)
        // Plan + 0.6 s: the screen dims except the new booster's chip, the hand points at it, every other tap is swallowed
        // (a clear full-screen catcher over the HUD, so no TNT, no drag, no BLAST, no pause). The tap on the chip is the use:
        // the chip's own flow takes over (Ball armed: the dock line "Tap building to swing!"), then input is released and the mark is saved (f).
        // Nothing to point at (chip missing / no use left) for 4 s: skipped and marked, never trap the player. A level left
        // or blasted by key before the tap is not marked: the forced use shows again next time on this level.
        void ForcedUse(float udt)
        {
            if (forceKey == null || forcing || paused) return;
            if (tutor != null || armed != null) { forceT = 0; return; }
            forceT += udt;
            if (forceT < 0.6f) return;
            string k = forceKey;
            if (!ChipScreen(k).HasValue || Have(k) <= 0)
            {
                if (forceT > 4.6f) { var mk = Save.D.Intro(k); mk.f = 1; Save.Write(); forceKey = null; Tut("force_" + k + "_skip", true); }
                return;
            }
            forcing = true; forceBlocked = 0;
            Tut("force_" + k, false);
            tutor = Tutor.Make("", true); tutor.radius = 30f;
            tutor.target = () => ChipScreen(k);
            var catcher = UI.Rect("swallow", tutor.transform, new Color(0, 0, 0, 0));
            UI.Stretch(catcher.rectTransform); catcher.raycastTarget = true; catcher.transform.SetAsFirstSibling();
            catcher.gameObject.AddComponent<TapCatch>().onTap = pos => ForcedTap(k, pos);
        }

        void ForcedTap(string k, Vector2 screen)
        {
            if (!forcing || tutor == null) return;
            var sp = ChipScreen(k);
            if (sp.HasValue && Vector2.Distance(screen, sp.Value) > (30f + 6f) * UI.Scale) { forceBlocked++; return; }
            EndTutor(); forceKey = null;
            Tut("force_" + k + "_done", true);
            if (sp.HasValue && phase == Phase.Plan) Chip(k);   // the use; Chip saves the mark
            var mk = Save.D.Intro(k); if (mk.f == 0) { mk.f = 1; Save.Write(); }
        }

        Vector2? ChipScreen(string k)
        {
            UnityEngine.UI.Button b;
            if (Hud.I == null || !Hud.I.chips.TryGetValue(k, out b) || b == null || !b.gameObject.activeInHierarchy) return null;
            var r = (RectTransform)b.transform;
            return RectTransformUtility.WorldToScreenPoint(null, r.TransformPoint(r.rect.center));
        }

        // ------------------------------------------------------------------ placing and firing
        bool Place(Member m, Vector3 point, Vector3 normal) { return PlaceTnt(m, point, normal, null); }

        // U-360 (Khai 02/01/2027: "chồng TNT x2 x3 bị lệch"): a re-tap on a TNT stacked only when the finger's point on the
        // block fell within 0.6 m of it. The picture is 0.86 x 1.33 m (up to 2.2 x that, TNT_MINPX) and drawn over what is in
        // front of it, so a tap on its top or side took a point past 0.6 m, or the part in front: a second TNT beside the first,
        // or on another building. A tap on the picture (TntUnder) now puts one more TNT on that stack, as a tap right on the
        // stack's own point and face would: the same block, the same U-203 offsets (0.18 off the face, 0.22 up per TNT below
        // it in 0.6 m), so N tapped on a TNT make the blast a plan with N TNT on one point makes (BotBench.Place).
        bool PlaceOnTnt(Charge t)
        {
            var h = t.stack ?? t;
            if (h.fired || h.host == null || h.host.go == null) return false;
            var n = h.host.go.transform.TransformDirection(h.nrmL);
            n = n.sqrMagnitude > 0.01f ? n.normalized : Vector3.forward;
            return PlaceTnt(h.host, h.world - n * 0.18f, n, h);
        }

        // onto = the first TNT of the stack this one goes on (PlaceOnTnt); null = the stack found within 0.6 m, if any
        bool PlaceTnt(Member m, Vector3 point, Vector3 normal, Charge onto)
        {
            if (stock <= 0 || m.dead || m.anchor || m.go == null) return false;
            if (m.keep) { UI.Toast("Protected! Hands off."); AudioMan.I.Sfx("protected"); Services.Haptics.Play("protected_tap"); return false; }   // U-109: web snd("protected_hit") -> protected_tap
            int stacked = 0; Charge head = onto;
            foreach (var c in charges) if (!c.fired && c.host == m && Vector3.Distance(c.world, point) < 0.6f) { stacked++; if (head == null) head = c.stack ?? c; }
            stock--;
            Transform art, tip;
            var g = CreateTntBundle(out art, out tip);
            var w = point + normal * 0.18f + Vector3.up * 0.22f * stacked;
            g.transform.position = w;
            g.transform.rotation = Quaternion.LookRotation(normal.sqrMagnitude > 0.01f ? normal : Vector3.forward, Vector3.up);
            g.transform.localScale = Vector3.one * 0.35f;
            UI.Run(UI.Tween(0.18f, x => { if (g != null) g.transform.localScale = Vector3.one * UI.PopIn(x); }));
            // U-203: the place pulse of a stack is at its first TNT, sized for the stack's blast (Sim.StackR). U-340 (Khai 01/01
            // 21:2x: "bỏ cái vòng trắng ở phía dưới đứt đoạn khi mà đặt vô"): the dashed white ring that stayed on the ground
            // under a placed TNT is gone (its quad, its dashed material and the charge's ring field); blast radius and damage unchanged
            int sn = 1; if (head != null) foreach (var c in charges) if (!c.fired && (c == head || c.stack == head)) sn++;
            float blastR = L.tntRadius * Sim.StackR(sn);
            var ch = new Charge { host = m, local = m.go.transform.InverseTransformPoint(w), world = w, go = g, art = art, tip = tip, stack = head,
                nrmL = m.go.transform.InverseTransformDirection(normal) };
            charges.Add(ch);
            FitArt(ch);
            if (Fx.I != null) Fx.I.PlaceRing(head != null ? head.world : w, blastR);
            Hud.I.SetTnt(stock); Hud.I.Tip(null);
            // U-109 (web glue place) + U-203: the 2nd TNT of one stack is a stack, the 3rd+ a stack3; two TNT on two spots are two
            AudioMan.I.Sfx(sn >= 2 ? "place_stack" : "place"); Services.Haptics.Play(sn >= 3 ? "place_stack3" : sn == 2 ? "place_stack" : "place_tnt");
            Hud.I.ShowBlast(true, !lesson1 || lessonStep >= 4);   // U-361: grey until the L1 lesson's "Tap BLAST!" (LessonTo(4) lights it)
            return true;
        }

        static Material MakeChargeMat()
        {
            var red = C.Hex("#E83B28");
            var sh = Shader.Find("CityBlast/HybridCasualToy") ?? Resources.Load<Shader>("Shaders/HybridCasualToy"); // U-233
            if (sh != null) return new Material(sh) { enableInstancing = true, color = red };
            var toy = Resources.Load<Material>("Toy");
            return toy != null ? new Material(toy) { color = red } : new Material(Shader.Find("Standard")) { color = red };
        }

        // U-61c: the web's TNT picture (sprite, unlit, no fog, soft alpha; depth tested, writes no depth). Sprites/Default is always
        // included (the Wrecking Ball's chain uses it too). Clear texels of tnt.png are white, so mip / bilinear edges fade to the rim.
        static Material MakeTntMat()
        {
            var tex = Resources.Load<Texture2D>("Charges/tnt");
            var m = new Material(Shader.Find("Sprites/Default"));
            if (tex != null) { tex.wrapMode = TextureWrapMode.Clamp; m.mainTexture = tex; }
            else m.color = C.Hex("#E83B28");   // the picture is missing: a red card rather than nothing
            m.renderQueue = 3050;   // like web renderOrder 6 (it was drawn after the U-340 ground ring, 3000)
            return m;
        }

        // U-110 (Khai 20/12 TestFlight L14 "đặt xong vẫn bị che"): the same picture, light red, half see-through, drawn with no
        // depth test just BEFORE the real picture (queue 3049 < 3050). Where the TNT is in plain view the real picture paints
        // over it (same quad, same shape), so nothing changes; where a block hides the TNT only the ghost is left: the player
        // always sees the bombs placed. No raycast needed. UI/Default reads unity_GUIZTestMode (8 = Always); the HUD is a
        // screen-space overlay canvas, drawn after the camera, so the ghost never covers it. Placeholder look: Gemini's U-111
        // swaps this material (shader / colour), the logic stays here.
        static Material MakeTntGhostMat()
        {
            var sh = Shader.Find("UI/Default");
            if (sh == null || tntMat == null || tntMat.mainTexture == null) return null;   // no ghost rather than a ghost that hides the real picture
            var m = new Material(sh) { mainTexture = tntMat.mainTexture, color = new Color(1f, 0.42f, 0.36f, 0.5f) };
            m.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
            m.renderQueue = 3049;
            return m;
        }

        // root = the charge point (pop-in / pulse scale); "art" = the picture quad, turned to the camera and pulled toward it by
        // FitArt every frame; tip = the top of the wire loop (the live sparks).
        GameObject CreateTntBundle(out Transform artT, out Transform tipT)
        {
            var root = new GameObject("TNT");
            var q = PrimMesh.Make(PrimitiveType.Quad);   // U-300(5)
            q.name = "art";
            var art = q.transform;
            art.SetParent(root.transform, false);
            art.localScale = new Vector3(TNT_W, TNT_H, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = tntMat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            if (tntGhostMat != null)   // U-110: the see-through ghost, a child of the picture so FitArt moves / turns / sizes both
            {
                var gq = PrimMesh.Make(PrimitiveType.Quad);   // U-300(5)
                gq.name = "ghost";
                gq.transform.SetParent(art, false);
                var gr = gq.GetComponent<MeshRenderer>();
                gr.sharedMaterial = tntGhostMat;
                gr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                gr.receiveShadows = false;
                gr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                gr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            }
            var tip = new GameObject("fuse").transform;
            tip.SetParent(art, false);
            tip.localPosition = new Vector3(TNT_FUSE.x, TNT_FUSE.y, 0f);
            artT = art; tipT = tip;
            return root;
        }

        // U-61c (web chargeFace + fdChargeModel + main/occlude.js): the quad faces the camera like a THREE.Sprite; its height is
        // TNT_H x k, k = 1 or up to 2.2 so it is >= 34 css px on screen (at rest size, so the pop-in / pulse still read); then
        // it is moved toward the camera by TNT_PULL x its world height and shrunk by the same ratio: same screen spot and size,
        // only its depth changes (web pulls gl_Position.z the same way).
        void FitArt(Charge c)
        {
            if (c.art == null || cam == null || c.go == null) return;
            var ct = cam.transform;
            Vector3 p = c.go.transform.position, cp = ct.position;
            float k = 1f;
            float d = Mathf.Max(1f, Vector3.Distance(cp, p));
            float pxm = cam.pixelHeight / (2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * d);
            float hp = TNT_H * pxm, want = TNT_MINPX * UI.Scale;
            if (hp > 1e-3f && hp < want) k = Mathf.Min(2.2f, want / hp);
            float s = c.go.transform.localScale.y;   // the root's pop-in / pulse (uniform)
            float dist = Vector3.Distance(cp, p);
            float f = dist > 1e-3f ? Mathf.Max(0.02f, (dist - TNT_PULL * TNT_H * k * s) / dist) : 1f;
            c.art.rotation = ct.rotation;
            c.art.position = cp + (p - cp) * f;
            c.art.localScale = new Vector3(TNT_W * k * f, TNT_H * k * f, 1f);
        }

        // U-135(6) -> U-203 (Khai 22/12): ONE picture with "xN" only for a real stack (TNT tapped on the same spot of the same
        // block, Charge.stack): its first TNT stands for the others. Two TNT on two spots always show two pictures, even when
        // the view lines them up (the old rule joined any two under 24 pt apart on screen and counted them x2). Picture only:
        // stock, charge points and the volley read Charge.stack themselves.
        readonly List<Charge> grpOrder = new List<Charge>();
        int tagNext;
        static bool Shown(Charge c) { return c.lead == null || c.lead == c; }

        static bool Live(Charge c) { return !c.fired && c.go != null && c.art != null && c.go.activeSelf; }

        // U-360: the stack whose picture is under the finger: the first TNT of a stack (the picture that is drawn), its quad as
        // FitArt last put it (it faces the camera, so its corners give its rect on screen) + TntTapPad pt around it, or within
        // TntTapR pt of the picture's middle (QUEUE U-360: "trong tầm ngón tay", from 22 pt: a fingertip is ~44 pt across; far
        // out the picture is only ~17 x 26 pt, k <= 2.2, and the finger's miss is up to ~20 pt); the one whose middle is nearest
        // the finger. null = the finger is on no TNT (Aim as before). Statics for tools/bench/u360.cs (set there, then measured).
        public static float TntTapPad = 6f, TntTapR = 22f;
        Charge TntUnder(Vector2 screen)
        {
            if (cam == null) return null;
            Charge best = null; float bd = float.MaxValue, pad = TntTapPad * UI.Scale, rr = TntTapR * UI.Scale;
            foreach (var c in charges)
            {
                if (c.stack != null || !Live(c) || c.host == null || c.host.go == null) continue;
                Vector3 a = cam.WorldToScreenPoint(c.art.TransformPoint(-0.5f, -0.5f, 0f)), b = cam.WorldToScreenPoint(c.art.TransformPoint(0.5f, 0.5f, 0f));
                if (a.z <= 0f || b.z <= 0f) continue;
                float d = Vector2.Distance(screen, new Vector2((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f));
                bool onPic = screen.x >= Mathf.Min(a.x, b.x) - pad && screen.x <= Mathf.Max(a.x, b.x) + pad && screen.y >= Mathf.Min(a.y, b.y) - pad && screen.y <= Mathf.Max(a.y, b.y) + pad;
                if (!onPic && d > rr) continue;
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        void GroupTnt()
        {
            if (cam == null || Hud.I == null || charges.Count == 0) return;
            grpOrder.Clear();
            foreach (var c in charges) c.n = 1;
            foreach (var c in charges)   // placing order: a stack's first TNT comes before the ones put on it
            {
                if (!Live(c))
                {
                    if (c.tag >= 0) Hud.I.TntCount(c.tag, false, Vector2.zero, 0);
                    continue;
                }
                var s = cam.WorldToScreenPoint(c.go.transform.position);
                c.scr = new Vector2(s.x, s.y); c.depth = s.z;
                var h = c.stack;
                if (h != null && h != c && Live(h) && h.lead == h) { c.lead = h; h.n++; }
                else c.lead = c;
                grpOrder.Add(c);
            }
            foreach (var c in grpOrder)
            {
                bool show = c.lead == c, lab = show && c.n > 1 && phase != Phase.Done;
                if (c.art.gameObject.activeSelf != show) c.art.gameObject.SetActive(show);
                if (!lab) { if (c.tag >= 0) Hud.I.TntCount(c.tag, false, Vector2.zero, 0); continue; }
                if (c.tag < 0) c.tag = tagNext++;
                Hud.I.TntCount(c.tag, true, ScreenOf(c.art.TransformPoint(0.42f, 0.34f, 0f)), c.n);   // the picture's top right corner
            }
        }

        // the live spark at the top of the picture's wire loop (old: the charge point + 0.36 m up)
        Vector3 FuseAt(Charge c)
        {
            if (c.tip == null) return c.world + Vector3.up * 0.36f;
            return c.tip.position;
        }

        void Blast()
        {
            if (phase != Phase.Plan) return;
            var wv = charges.FindAll(c => !c.fired);
            if (wv.Count == 0) { UI.Toast("Tap a building"); Services.Haptics.Play("invalid"); return; }   // U-109: web snd("ui_tap", gain .4) -> invalid
            TrySpent();   // U-133 + U-307(a)
            // U-300(1): the rescue's TNT count as the last ones used: what is left of the hold is at most the TNT still in stock
            var rh = Save.D.resc;
            if (rh != null && rh.tnt > 0 && rh.slot == L.slot && stock < rh.tnt)
            {
                rh.tnt = Mathf.Max(0, stock); if (rh.tnt == 0) rh.src = "";
                Save.Write();
            }
            // U-361: the L1 lesson is learned at its BLAST (a try left after it plays L1 free from the start); "Your turn!" comes
            // when this wave is over and Plan is back
            if (lesson1) { Save.D.Intro("t2l1").f = 1; Save.Write(); lesson1 = false; turnDue = true; LessonSwipeOff(); Tut("l1_done", true); }
            TurnPillOut();
            if (lessonAgain && againStep >= 1 && againStep <= 4) AgainFired();   // U-310: blasted again (hand or not): learned
            EndTutor();
            stepDef = null;   // U-92: a "Blast again!" not shown yet is dropped (the player found it alone)
            Hud.I.ShowBlast(true, false);
            NetDown();   // U-182: last BLAST's dome lasts until this BLAST
            if (netOn) NetUp();
            StartCoroutine(Fire(wv));
        }

        IEnumerator Fire(List<Charge> wv)
        {
            phase = Phase.Count; stableT = 0; dudChecked = false;
            HideToast();   // U-189: a toast left from Plan (e.g. "Protected! Hands off.") would cover the 3-2-1 digit
            AudioMan.I.Sfx("press"); Services.Haptics.Play("blast_press");
            keepWarned = false;
            // U-109 (web glue wave): new wave for the per-wave caps. U-203: a stack (Charge.stack) goes off as one blast
            Services.Haptics.NewWave();
            var st = Stacks(wv);
            Hud.I.Meter(pct, true); Hud.I.Coins(Save.D.coins, true);
            rig.collapseMode = true;
            // 3-2-1 (150 ms apart) with the fuse sparkling; U-61a: the digit shows (web startCountdown: cd.textContent = 3 - i)
            for (int i = 0; i < 3; i++) { Hud.I.CountDigit(3 - i); AudioMan.I.Sfx("tick", 1f, i == 2 ? 1f : 0.667f); foreach (var c in wv) if (Shown(c)) Fx.I.Fuse(FuseAt(c)); yield return new WaitForSecondsRealtime(0.15f); }
            HideToast();   // U-189: nor one that came up during the count
            Hud.I.CountDigit(0);   // timing kept as before (the web adds a 50 ms gap here; not ported, bench timing unchanged)
            waveStart.Clear(); foreach (var m in sim.blocks) if (m.rb != null && !m.anchor) waveStart[m] = m.P;
            sim.WakeTarget();
            phase = Phase.Boom; sim.wave = wave;   // U-19 layer7: damage of this volley counts against this wave
            AudioMan.I.Duck(2f);
            if (firstBlastT < 0) firstBlastT = sim.gameT;
            StartVolley(st);
        }

        // U-203: the charges of one volley by stack, in placing order of each stack's first TNT. A stack whose first TNT is not in
        // `wv` (never the case: a stack shares one block and fires whole) is a stack of its own.
        static List<List<Charge>> Stacks(List<Charge> wv)
        {
            var all = new List<List<Charge>>(); var of = new Dictionary<Charge, List<Charge>>();
            foreach (var c in wv)
            {
                var h = Volley.stack ? (c.stack ?? c) : c; List<Charge> s;
                if (!of.TryGetValue(h, out s)) { s = new List<Charge>(); of[h] = s; all.Add(s); }
                s.Add(c);
            }
            return all;
        }

        static Vector3 StackAt(List<Charge> s)
        {
            var p = Vector3.zero; foreach (var c in s) p += c.world; return p / s.Count;
        }

        // U-124 / U-126: the TNT of one BLAST go off in Volley's rhythm (Volley.cs; BotBench plays the same one). In a long volley
        // (4+) the freeze, the flash and the strongest shake / sound / rumble come on the LAST one, and nothing slows time before it.
        // U-203: one volley shot = one stack (1 TNT or N on one spot): one blast, Sim.Blast(at, N) bigger and stronger.
        Volley volley;
        bool Volleying { get { return volley != null && !volley.Done; } }

        void StartVolley(List<List<Charge>> st)
        {
            int n = st.Count, k = 0; float lastHap = -9f; bool big = n > 3 && Volley.plan != '0';
            volley = new Volley(sim, n, i => st[i][0].host.go == null, i =>
            {
                var s = st[i]; int sn = s.Count; bool first = k == 0, last = big && volley.Done;
                var at = StackAt(s);
                foreach (var c in s)
                {
                    c.fired = true;
                    if (c.go != null) Destroy(c.go);
                }
                lastBlastT = sim.gameT;
                sim.Blast(at, sn);
                float kr = Sim.StackR(sn);
                Fx.I.Blast(at, L.tntRadius * kr, n, C.Hex("#E8CFA6"));   // Fx sizes by R
                rig.Boom((last ? Mathf.Sqrt(n) : 1f) * kr, n);   // Boom divides by sqrt(n): the last one shakes like a single TNT (a stack a bit more)
                if (big ? last : first) hitStop = Mathf.Max(hitStop, 0.06f);   // U-75b: one freeze per volley, not one per TNT
                // U-109 (web glue boom): the 1st boom is the signature (+25 ms, the SFX inhale; stack head when it is a stack),
                // each other stack a stack boom, the rest followers (M, L from the 4th). U-126: in a long volley
                // the hits after the first are at least 90 ms apart (a fast run is felt as one roll), the last one is a full hit.
                bool stack = sn > 1, head = stack;
                float now = Time.unscaledTime;
                // U-293: the delay follows the file's hit: sx2_boom_first is -3 dB of its peak at 26 ms, sx2_boom_stack at 2 ms
                if (first) { Services.Haptics.Play(stack ? "boom_stack_head" : "boom_first", null, stack ? 0f : 25f); lastHap = now; }
                else if (last) Services.Haptics.Play("boom_stack_head");
                else if (!big || now - lastHap >= 0.09f)
                {
                    lastHap = now;
                    if (head) Services.Haptics.Play("boom_stack"); else Services.Haptics.Play("boom_follow", k >= 3 ? "L" : "M", 0f);
                }
                if (first) Hud.I.Flash(0.35f); else AudioMan.I.Duck(1.5f);
                if (last) Hud.I.Flash(0.25f);
                // U-291: a stack -> boom_stack, the 1st (and a long volley's last) -> boom_first, the rest -> boom_follow; each file
                // is levelled, so only a long volley's density (0.55 kr) is left as a volume
                string bn = stack ? "boom_stack" : first || last ? "boom_first" : "boom_follow";
                if (!big) AudioMan.I.Sfx(bn, 1f, at, false);
                else AudioMan.I.Boom(bn, at, first || last ? 1f : Mathf.Min(1f, 0.55f * kr), last ? 0.94f : 1f + Mathf.Min(0.2f, 0.015f * k));   // the run climbs a little, the last one is deep
                k++;
            },
            () => sim.Later(0.5f, () => { if (phase == Phase.Boom) { phase = Phase.Settle; stableT = 0; } }));
        }

        // U-124: a booster (or what it brings down) took the block of a TNT that waits for the next BLAST: the TNT goes off now, where
        // it was, and the wave ends the booster's way (Phase.Booster)
        void LostCharges()
        {
            if (!Volley.chain || Volleying || (phase != Phase.Plan && phase != Phase.Booster)) return;
            var wv = charges.FindAll(c => !c.fired && c.host.go == null);
            if (wv.Count == 0) return;
            if (phase == Phase.Plan) { phase = Phase.Booster; stableT = 0; dudChecked = true; }
            sim.wave = wave; if (firstBlastT < 0) firstBlastT = sim.gameT;
            lastBlastT = sim.gameT;
            StartVolley(Stacks(wv));   // U-203: a stack on the lost block still goes off as one (its TNT share that block)
        }

        // ------------------------------------------------------------------ feel
        void CheckTimber()
        {
            if (timberDone || firstBlastT < 0) return;
            float since = sim.gameT - firstBlastT;
            if (since <= 0.05f) return;
            float fast = sim.FastCount(), standH = sim.StandingH();
            // metal groan: the frame starts to give, just before the topple (web: from 0.05 s, its own test, before TIMBER's)
            if (!groanDone && (fast >= 3 || standH < 0.93f * sim.buildingH)) { groanDone = true; AudioMan.I.Sfx("groan"); Services.Haptics.Play("groan"); }
            if (since < 0.12f) return;
            if (fast >= Mathf.Max(6, 0.18f * sim.targetCount) || standH < 0.8f * sim.buildingH) timberDue = true;
            // U-126: seen during a volley, played right after its last TNT (the slow-mo used to stretch the volley itself)
            if (timberDue && !(Volleying && Volley.plan != '0'))
            {
                timberDone = true; timberT = sim.gameT;
                slowLeft = Economy.SlowDur; Hud.I.Vignette(!Save.D.rm);
                Hud.I.Caption("TIMBER!"); AudioMan.I.TimberVoice(); AudioMan.I.Sfx("timber"); AudioMan.I.Duck(slowLeft + 0.5f);
                Services.Haptics.Play("timber"); rig.Timber(slowLeft);
                var c = Vector3.zero; int cnt = 0; foreach (var b in sim.blocks) if (!b.anchor && !b.keep && b.rb != null) { c += b.P; cnt++; }
                if (cnt > 0) StartCoroutine(SmokeLater(c / cnt));
            }
        }
        IEnumerator SmokeLater(Vector3 c) { yield return new WaitForSeconds(1.5f); Fx.I.SmokeColumn(new Vector3(c.x, 0, c.z)); }

        void CheckPass()
        {
            if (Volleying && Volley.plan != '0') return;   // U-126: no slow-mo before the last TNT
            if (!passCrossed && pct >= L.target) { passCrossed = true; Hud.I.Flash(0.12f); slowPassLeft = 0.5f; Services.Haptics.Play("pass_cross"); passT = Time.unscaledTime; AudioMan.I.Sfx("pass"); AudioMan.I.Sfx("chime"); }   // U-291: pass + chime A, together <= -16
            if (passCrossed && !stamped && pct >= L.target && Time.unscaledTime - passT > 0.5f) { stamped = true; ffT = Time.unscaledTime + 0.5f; }
        }

        // U-107: web blast() opt.cause "fuel": smaller, red with black smoke, light rumble, no freeze, no screen flash.
        // U-291: the red barrel has the stack boom (levels.csv boom_stack "Nổ bom chồng, thùng đỏ").
        void OnFuel(Vector3 o, float R)
        {
            if (debris != null) debris.Spall(sim, o, R);
            if (Fx.I != null) Fx.I.Blast(o, R * 0.55f, 1, C.Hex("#3A3433"), 0.6f);
            if (rig != null) rig.SmallBoom(0.22f);
            if (AudioMan.I != null) AudioMan.I.Sfx("boom_stack", 1f, o, true);
            Services.Haptics.Play("fuel_cookoff");   // U-109: web snd("fuel_cookoff") -> fuel_cookoff
        }

        void OnFail(Member b, string cause)
        {
            if (b.frag || Fx.I == null) return;
            if (debris != null)
            {   // U-78: burst away from the nearest TNT fired this level (within 2 R), else from the member's centre
                Vector3 from = Vector3.zero; bool has = false; float bd = L.tntRadius * 2f; var p = b.P;
                foreach (var c in sim.firedAt) { float d = Vector3.Distance(c, p); if (d < bd) { bd = d; from = c; has = true; } }
                debris.Shatter(b, cause, SndOf(b.def), from, has);
            }
            Fx.I.Break(b.P, b.color, cause == "impact");
            BreakSound(b, cause);
        }

        // U-13: the web's break sound (failMember + mfxBreakSnd + audPancake, index.html; buckets in AudioMan.Take).
        // Props are silent; a crushed member gives the pancake thump instead of its break sound.
        void BreakSound(Member b, string cause)
        {
            var A = AudioMan.I; if (A == null || b.prop) return;
            var at = b.P;
            BreakHaptic(b, cause);
            if (cause == "crush") { if (A.Take("pancake")) A.Sfx("pancake", 1f, at); else A.limited++; return; }
            if (b.def.glass) { A.MatSfx("glass_shatter", "glass", 1f, at); return; }
            string s = SndOf(b.def);
            // U-291: brick -> brick (a pier, taller than wide: brick_break) + rubble; concrete -> concrete; timber -> wood
            if (s == "wood") A.MatSfx("beam_snap", "wood", 1f, at);
            else if (s == "metal") A.MatSfx("steel_clang", "steel", 1f, at);
            else if (s == "grit") { A.MatSfx("concrete_crack", IsPier(b) ? "brick_break" : "brick", 1f, at); if (A.Take("gravel")) A.Sfx("rubble", 1f, at); }
            else if (s == "thud" && IsBeam(b)) { if (A.Take("concrete") && A.Take("all")) A.Sfx("concrete", 1f, at); else A.limited++; }
            else A.MatSfx(s == null && IsBeam(b) ? "beam_snap" : "concrete_crack", s == null && IsBeam(b) ? "wood" : "concrete", 1f, at);
        }

        // U-109 (web glue snd / mat / pancake, only while it comes down): the break sound's haptic (beam_snap -> mat_wood,
        // steel_clang -> mat_steel, concrete_crack -> mat_brick, glass_shatter -> mat_glass; a crushed member -> pancake,
        // H on floor 0-1). The heavy-landing mat_concrete of the web (debris mass >= 1.5) has no Unity sound hook: not ported.
        void BreakHaptic(Member b, string cause)
        {
            if (phase != Phase.Boom && phase != Phase.Settle && phase != Phase.Booster) return;
            if (cause == "crush") { Services.Haptics.Play("pancake", b.spawn.y < 6f ? "H" : "M", 0f); return; }   // web b.floor <= 1; Unity has no floor index: built below 6 m
            if (b.def.glass) { Services.Haptics.Play("mat_glass"); return; }
            string s = SndOf(b.def);
            if (s == "wood" || (s == null && IsBeam(b))) Services.Haptics.Play("mat_wood");
            else if (s == "metal") Services.Haptics.Play("mat_steel");
            else if (s == "thud" && IsBeam(b)) { }
            else Services.Haptics.Play("mat_brick");
        }

        // U-291: a brick pier / column (taller than wide, or a column key): its own snap sound
        static bool IsPier(Member b)
        {
            var k = b.def.key;
            return k == "colm" || (k != null && k.Contains("pier")) || b.half.y > Mathf.Max(b.half.x, b.half.z);
        }

        // web isBeam: a slab / truss / steel key, or a member thinner in y than in x and z
        static bool IsBeam(Member b)
        {
            var k = b.def.key;
            return k == "slab" || k == "truss" || k == "steel" || (b.half.y < b.half.x && b.half.y < b.half.z);
        }

        // web mfxClassOf(key) -> MATFX[class].snd: "wood" | "metal" | "grit" | "thud" | null (no class: tank / base).
        // The web picks the class from the key list of MATFX, else from the shared material (MATS aliases: wpost/wfloor/wwall
        // and g7roofL/g7roofD/g7tile/g7post = timber, bk/bkw/g7bk/g7bkw = brick), else glass / steel bond / concrete.
        // So the steel-type deck cassettes (mdW, mdB, mdC, mdS, a1md*) clang like the web, whatever their colour.
        static string SndOf(MatDef d)
        {
            switch (d.key)
            {
                case "tank": case "base": case "kbase": return null;
                case "glass": case "aqua": return "glass";
                case "brick": case "gate": case "bbrick": case "terra": case "bk": case "bkw": case "g7bk": case "g7bkw":
                case "stone": case "entab": case "ashlar": case "sand": case "lime": case "colm": case "plinth": case "slate":
                    return "grit";
                case "timber": case "post": case "crate": case "bwood": case "bboard": case "rtank": case "screen": case "hedge":
                case "wpost": case "wfloor": case "wwall": case "g7roofL": case "g7roofD": case "g7tile": case "g7post":
                    return "wood";
                case "steel": case "truss": case "iron": case "gun": case "strut": case "bronze": case "deck": case "disc": case "drum":
                case "bpipe": case "rail": case "bcont": case "bcont2": case "sdeck":
                    return "metal";
            }
            if (d.glass) return "glass";
            if (d.bond == "steel") return "metal";
            return "thud";
        }

        void OnLand(Member b)
        {
            Fx.I.Landing(b.P);
            if (debris != null) debris.Knock(b, SndOf(b.def));   // U-78
            if (!b.prop && AudioMan.I != null && SndOf(b.def) == "wood") AudioMan.I.MatSfx("wood_knock", "wood_knock", 1f, b.P);   // U-291
            // debris coins: visual only (the wallet changes by the level reward), at most 12 per attempt, one per 250 ms.
            // U-303(5) (tester 01/01, 107-r2/x204.jpg: a lone coin over the L20 tower at 61 %): the coin flew into the wallet and the
            // number did not change (web polish B1, PORT-NOTES D13), so it read as a stray reward. Off; DebrisCoins = true brings it back.
            if (DebrisCoins && coinsShown < 12 && Time.unscaledTime - lastCoinT > 0.25f && !b.keep)
            {
                coinsShown++; lastCoinT = Time.unscaledTime;
                Hud.I.FlyCoin(ScreenOf(b.P), Hud.I.CoinPill, () => { AudioMan.I.Sfx("coin"); Hud.I.CoinBump(); Services.Haptics.Play("coin_tick"); });
            }
        }

        // ------------------------------------------------------------------ wave end
        bool Budged()
        {
            foreach (var kv in waveStart) { var m = kv.Key; if (m.rb == null || m.keep || m.prop) continue; if (Vector3.Distance(m.P, kv.Value) > 0.3f) return true; }
            return false;
        }

        // U-323 (tester vòng 1 bản 108, 3/3): the last TNT gone with a Wrecking Ball (or a Sky Strike) left, 17-22 s of a still
        // screen went by (WaveDone's caps, the U-186 wait, a slow device) before Continue?, and nothing said the booster could
        // still be used (Chip takes taps only in Plan). Now, out of TNT (not of waves) with a Ball / Strike that can go: the wave
        // ends once the world has been nearly still (< 3 fast bodies) for BoostStill s of game time, the level goes back to Plan
        // as after any wave (PlanLive keeps scoring: a slow lean that comes down still counts, a win is a win) and the booster is
        // shown: its chip wiggles every 1.6 s, a ring and hand (no dim, off the badge, nothing swallowed) point at it and the dock
        // line says the booster's own line. Not used within BoostWait s (the clock starts again when a booster is armed and when
        // a card a chip opened is closed; it waits while a finger is down, a lesson points, a card or an ad is up or the game is
        // paused) -> once the world is calm (0.5 s; at most BoostCalmMax s more, the U-186 wait) the Lose card as before (a booster
        // still armed is put down on Play On). No new words, the same Lose / win rules, no booster spent. Statics for
        // tools/bench/u323.cs.
        public static float BoostStill = 1f, BoostWait = 6f, BoostCalmMax = 3f;
        bool boostWait, boostArmed; float boostT, boostWiggleT, boostLowT = -1f; string boostKey; Tutor boostTutor;
        public bool BoostWaiting { get { return boostWait; } }
        public string BoostKey { get { return boostWait ? boostKey : null; } }
        public float lastBoostLowT = -1f, lastBoostNudgeT = -1f;   // bench: sim.gameT the still hold began / the booster was shown

        // U-323: a Ball / Strike that can bring something down now (unlocked, a use in stock or paid at the start, or a Ball swing
        // still owed, its chip on screen). The Net only guards.
        bool Usable(string k)
        {
            if (k == "net" || k == Boosters.Tnt3.key || !Boosters.Unlocked(k)) return false;
            if (Have(k) <= 0 && !(k == "wreck" && ballLeft > 0)) return false;
            return ChipScreen(k).HasValue;
        }
        string UsableBooster() { foreach (var b in Boosters.All) if (Usable(b.key)) return b.key; return null; }
        bool OutOfTnt() { return stock == 0 && !charges.Exists(c => !c.fired); }

        bool WaveDone()
        {
            float t = sim.gameT - lastBlastT;
            int moving = sim.MovingCount();
            // U-323 (build 01/01 19:0x, u323.cs): out of TNT with a Ball / Strike left, no "Try another spot." (no TNT to try with):
            // the booster's own line says what to do, and a toast keeps the dock line off (Hud.RefreshPlaceHint, one line at a time)
            if (!dudChecked && t > 1f && moving < 3)
            {
                dudChecked = true;
                if (!Budged())
                {
                    if (!(OutOfTnt() && wave < L.maxWaves && UsableBooster() != null)) UI.Toast("Didn't budge. Try another spot.");
                    return true;
                }
            }
            // stableT in physics steps (web fixedStep: settled() ? stableT + DT : 0), so it runs at the world's rate under FF / slow-mo
            int k = sim.stepsThisFrame;
            if (k > 0) stableT = sim.calmSteps >= k ? stableT + k * L.dt : sim.calmSteps * L.dt;
            if (stableT > 0.5f && t > 1f) return true;
            // U-323: out of TNT with a Ball / Strike left: nearly still for BoostStill s -> the wave ends (the booster is shown)
            if (t > 1f && moving < 3 && OutOfTnt() && wave < L.maxWaves && UsableBooster() != null)
            {
                if (boostLowT < 0f || boostLowT < lastBlastT) boostLowT = sim.gameT;
                if (sim.gameT - boostLowT >= BoostStill) { lastBoostLowT = boostLowT; return true; }
            }
            else boostLowT = -1f;
            // the main collapse has run 2.5 s and the world is nearly still (web waveDone: l6Since(l6TimberT) > 150 steps)
            if (timberT >= 0 && sim.gameT - timberT > 2.5f && moving < 3) return true;
            return (t > 4f && moving < 3) || t > 10f;
        }

        void WaveEnd()
        {
            pct = sim.Score(); coll = sim.Collateral();
            bool ok = pct >= L.target && coll <= L.keepMax;
            ffT = -1f; ffOn = false; Hud.I.FastBadge(false);   // U-61a
            if (ok) { Win(); return; }
            // U-124: out of TNT = none in stock AND none still on the building (a booster used after placing the last one lost the level)
            bool outOf = (stock == 0 && !charges.Exists(c => !c.fired)) || wave >= L.maxWaves;
            // U-323: out of TNT (waves left) with a Ball / Strike that can go: back to Plan with it shown, no Lose yet, no U-186
            // wait (PlanLive goes on scoring in Plan)
            bool boost = outOf && OutOfTnt() && wave < L.maxWaves && coll <= L.keepMax && UsableBooster() != null;
            // U-186: out of TNT / waves while something is still coming down (WaveDone lets a slow lean or the t > 10 s cap
            // through): wait until the world is calm, at most 3 s after the first such call, then judge again (stays Settle)
            if (outOf && !boost && coll <= L.keepMax && sim.calmSteps * L.dt < 0.5f)
            {
                if (loseWaitT < lastBlastT) loseWaitT = sim.gameT;   // a stamp from before the last blast is stale
                if (sim.gameT - loseWaitT < 3f) return;
            }
            if (coll > L.keepMax || (outOf && !boost)) { Lose(coll > L.keepMax ? "OOPS!" : null); return; }
            planLive = true; planLiveT0 = sim.gameT; planTgtT = -1f;   // U-186: keep scoring all through Plan
            wave++; phase = Phase.Plan; rig.collapseMode = false;
            Fx.I.SettleCloud(new Vector3(L.padX, 0, L.padZ), 4f);
            AudioMan.I.Sfx("dust"); Services.Haptics.Play("wave_ready");   // U-109: web hg("play", "wave_ready")
            Hud.I.ShowBlast(true, charges.Exists(c => !c.fired));
            if (boost) { stepDef = null; momWait = 0; BoostStart(); return; }   // U-323: its words replace "Hit what still stands."
            if (turnDue) { turnDue = false; stepDef = null; momWait = 0; YourTurn(); return; }   // U-361: the L1 lesson's wave
            // U-92 (web inStepDue): a TNT blast that was not enough, TNT left -> "Blast again!" (its pill replaces the toast)
            stepDef = charges.Exists(c => c.fired) && (stock > 0 || charges.Exists(c => !c.fired)) ? Intros.MomentDue(levelIdx + 1, L.hard || L.boss, "wave") : null;
            momWait = 0;
            if (AgainWaveEnd()) return;   // U-310: the L2 lesson has this moment (its words replace the toast)
            // F089 / U-333(i) (Khai 01/01 22:35: after L3 no line in a level but warnings) toasted "Hit what still stands." here on
            // L1-L3. U-361 (Khai 02/01/2027): L1's lesson ends with "Your turn!" and no more words, L2 / L3 have no lesson words:
            // gone. The one-time "Blast again!" moment of L10-14 above (stepDef, IntroDef "steps") is kept.
        }

        // U-186 (Khai 22/12): a building that comes down after the wave ended (back in Plan) still counts: the meter runs on
        // for the whole Plan (a slow lean can come down late), a late fall onto a protected building over the allowance is
        // OOPS at once, and reaching the target wins without another wave once it has held 1 s or the world is calm
        // (0.5 s calm, 3 s with fewer than 3 fast bodies, or 10 s: the caps of WaveDone). Gemini FAIL 16:44: L10 at 89 % in
        // Plan for 8 s without a win.
        void PlanLive()
        {
            pct = sim.Score(); coll = sim.Collateral();
            Hud.I.Meter(pct, true);
            rig.standingH = sim.StandingH();
            if (coll > L.keepMax) { planLive = false; Lose("OOPS!"); return; }
            if (pct < L.target) { planTgtT = -1f; return; }
            if (planTgtT < 0) planTgtT = sim.gameT;
            float tl = sim.gameT - planLiveT0;
            bool calm = sim.calmSteps * L.dt >= 0.5f || (tl > 3f && sim.MovingCount() < 3) || tl > 10f;
            if (!calm && sim.gameT - planTgtT < 1f) return;
            if (tutor != null) return;   // a lesson card is up: judge when it is gone
            planLive = false;
            Win();
        }

        // ------------------------------------------------------------------ U-323: out of TNT, a booster left (see WaveDone)
        void BoostStart()
        {
            boostWait = true; boostT = 0f; boostWiggleT = 0f; boostKey = UsableBooster(); boostArmed = armed != null;
            lastBoostNudgeT = sim.gameT;
        }

        // the ring and hand on the chip as the forced first use places them (above it, off its badge), no dim; the words are the
        // booster's own line in the dock line (Hud.RefreshPlaceHint reads BoostKey: "Smash a whole chunk." / "Drop it from the
        // sky."). A Tutor of its own, not `tutor` (PlanLive must still judge a win while it is up; taps and the other lessons do
        // not see it), and not named "tutor" (that name hides the dock line)
        void BoostUi()
        {
            if (boostTutor != null || boostKey == null || !Usable(boostKey)) return;
            string k = boostKey;
            boostTutor = Tutor.Make("", false); boostTutor.radius = 30f; boostTutor.chipSpot = true;
            boostTutor.gameObject.name = "boostRing";
            boostTutor.target = () => ChipScreen(k);
        }

        void BoostUiOff() { if (boostTutor != null) Destroy(boostTutor.gameObject); boostTutor = null; }

        // the level ends while the booster is shown (a late fall won or was an OOPS, or the wait ran out): the wave WaveEnd opened
        // for the booster was never played, so level_end and the Lose card see the last one played (review of U-323: a late win
        // during the wait reported one wave too many)
        void BoostOver() { BoostUiOff(); if (boostWait) wave--; boostWait = false; }

        // (review of U-323) a card a chip opened while the booster is shown (Get More, the coin shortage, a purchase sheet, a
        // sandbox ad) or an ad / a purchase on its way: the clock waits, and starts again once it is closed (the Lose card came
        // over the Get More card, or while the ad played)
        static readonly string[] BoostHoldCards = { "getmore", "coinShortage", "iapMockModal", "mockAdModal" };
        static bool CardOver()
        {
            if (MockAds.RewardedBusy || Store.AnyWaiting) return true;
            if (UI.root == null) return false;
            for (int i = 0; i < BoostHoldCards.Length; i++) { var t = UI.root.Find(BoostHoldCards[i]); if (t != null && t.gameObject.activeInHierarchy) return true; }
            return false;
        }

        void BoostStep(float udt)
        {
            if (!boostWait) return;
            if (phase != Phase.Plan) { BoostUiOff(); boostWait = false; return; }   // the booster went off (or the level is over)
            if (boostKey == null || !Usable(boostKey)) boostKey = UsableBooster();   // e.g. the Ball's second swing is used up
            bool card = CardOver();
            if (card) boostT = 0f;
            bool other = forcing || tutor != null || card;   // a lesson points somewhere / a card is up: it goes first, the clock waits
            if (armed != null) { if (!boostArmed) { boostArmed = true; boostT = 0f; } BoostUiOff(); }   // the dock line says what to tap
            else { boostArmed = false; if (other) BoostUiOff(); else BoostUi(); }
            if (other) return;
            if (armed == null && boostKey != null)
            {
                boostWiggleT -= udt;
                if (boostWiggleT <= 0f) { boostWiggleT = 1.6f; foreach (var b in Boosters.All) if (Usable(b.key)) Hud.I.Wiggle(b.key); }
            }
            boostT += udt;
            if (boostT < BoostWait || downId != int.MinValue || pinching || pct >= L.target) return;   // a win is PlanLive's to call
            // not while anything is still coming down (a slow lean under 1 m/s too); a world that never calms waits BoostCalmMax s
            if (sim.calmSteps * L.dt < 0.5f && boostT < BoostWait + BoostCalmMax) return;
            planLive = false;
            Lose(null);   // BoostOver takes back the wave WaveEnd opened for the booster
        }

        void HideOrphanCharges()
        {
            foreach (var c in charges)
                if (!c.fired && c.host.go == null)
                {
                    if (c.go != null) c.go.SetActive(false);
                }
        }

        void RefreshChips()
        {
            if (Hud.I == null) return;
            foreach (var b in Boosters.All)
            {
                int have = ChipN(b.key);
                bool rv = OfferTiming.RvBooster(levelIdx + 1, Boosters.Unlocked(b.key), have, MockAds.RewardedAvailable(), rvBoosterUsed);
                Hud.I.ChipState(b.key, have, armed == b.key || (b.key == "net" && netOn), rv);
            }
        }

        // ------------------------------------------------------------------ U-217: this try for the analytics (Analytics.cs)
        // level, slot, res (none on level_quit), pct, waves, tnt_used = TNT fired, tnt_left = TNT not used (dock + placed unfired)
        Dictionary<string, object> TryInfo(string res)
        {
            int used = 0, placed = 0;
            foreach (var c in charges) if (c.fired) used++; else placed++;
            var p = new Dictionary<string, object> { { "level", levelIdx + 1 }, { "slot", L.slot } };
            if (res != null) p["res"] = res;
            p["pct"] = pct; p["waves"] = wave; p["tnt_used"] = used; p["tnt_left"] = stock + placed;
            return p;
        }

        // a lesson step came up (done = that lesson is over: learned or skipped); each step name once a try
        void Tut(string step, bool done)
        {
            if (Services.Analytics == null || !tutSent.Add(step)) return;
            Services.Analytics.Event("tutorial_step", new Dictionary<string, object> { { "level", levelIdx + 1 }, { "slot", L.slot }, { "step", step }, { "done", done } });
        }

        void Win()
        {
            phase = Phase.Done;
            BoostOver();   // U-323: a slow lean that came down while the booster was shown
            HideOrphanCharges();
            GameClock.Read();
            App.I.NoteResult(levelIdx, true);   // U-23a
            int basePay = Economy.WinCoins(App.I.Info(levelIdx));
            Save.D.coins += basePay;   // U-82: no coins for leftover TNT
            Economy.TrackCoins(basePay, "level_win", levelIdx + 1);
            // U-15 (Khai 17/12): the level chest only counts the FIRST win of a new level (idx == save level before
            // this win). Replaying an old level: no chest progress, no +100; the card says so and shows the current level.
            // U-125b: the card gets the level before and after, and shows the opened chest itself (no toast).
            bool firstWin = levelIdx >= Save.D.level;
            int piggyBefore = Save.D.shop.pk != null && Save.D.shop.pk.Count > 0 ? Save.D.shop.pk[0] : 0;
            int chestFrom, chestTo; Economy.ChestStep(Save.D.level, levelIdx, out chestFrom, out chestTo);
            Save.D.level = Mathf.Max(Save.D.level, levelIdx + 1);
            if (firstWin) LevelLoop.NoteWin(levelIdx, L.slot);   // U-343: a position past the last level goes into the loop's record (saved below)
            OfferTiming.NoteWin(ref Save.D.shop.offer, levelIdx + 1);   // U-261: ends the near-loss row (saved below)
            if (firstWin && (levelIdx + 1) % 10 == 0 && Screens.I != null) Screens.I.areaPending = (levelIdx + 1) / 10;   // U-225
            int piggyAfter = Screens.SyncPiggyBank(false);   // U-147.10: Game.Win writes once below
            int piggyAdd = OfferTiming.PiggyLine(levelIdx + 1, firstWin, piggyBefore, piggyAfter);
            if (chestTo >= Economy.ChestEvery) { Save.D.coins += Economy.ChestCoins; Economy.TrackCoins(Economy.ChestCoins, "level_chest", levelIdx + 1); }
            // U-133: first-try win streak 3 / 5 / 7 (saved in the same Save.Write() as level win)
            var stGift = Streak.Win(ref Save.D.shop.streak, levelIdx + 1, firstWin, GameClock.Day);
            if (stGift.Any)
            {
                Save.D.coins += stGift.coins;
                Economy.TrackCoins(stGift.coins, "streak_chest", levelIdx + 1);
                if (Services.Analytics != null) Services.Analytics.Event("streak_chest", new Dictionary<string, object> { { "step", stGift.step }, { "coins", stGift.coins } });
            }
            if (firstWin && Streak.Shown(Save.D.shop.streak) > 0 && Services.Analytics != null)
                Services.Analytics.Event("streak_win", new Dictionary<string, object> { { "n", Save.D.shop.streak.count } });
            string bk = L.slot.ToString(); int best = SaveData.Get(Save.D.bp, bk); SaveData.Set(Save.D.bp, bk, Mathf.Max(best, Mathf.RoundToInt(pct * 1000)));   // U-258: per slot
            DropRescueHold();   // U-300(1): the level is won
            Lives.Won(ref Save.D.lives);   // U-319: a won try costs no life (also after a Play On)
            Save.Write();
            AudioMan.I.Sting("win");
            Services.Analytics.Event("level_end", TryInfo("win"));   // U-217: + tnt_used, tnt_left (Analytics.cs adds sec, try_n)
            Hud.I.Coins(Save.D.coins, true);
            int nextIdx = levelIdx + 1;
            // U-261 (PLAN-1.1 Bán hàng): the first win of L10 / L20 / L30 sends Next through Home once, where "AREA N COMPLETE!"
            // and the pack of that step (Starter / Builder / Master, OfferTiming.OnHome) come up; every other Next plays on
            bool nextViaHome = firstWin && OfferConfig.NextViaHome(levelIdx + 1);
            clearR = Overlays.Cleared(levelIdx + 1, pct, basePay, chestFrom, chestTo,
                () => { if (nextViaHome) App.I.GoHome(0, false); else App.I.Play(nextIdx, "next"); },   // U-319: App.Play asks for a life
                () => App.I.GoHome(0, false), piggyAdd, stGift.step, stGift.coins);
        }

        void Lose(string reason)
        {
            phase = Phase.Done;
            BoostOver();   // U-323 (an OOPS while the booster was shown, or its time ran out)
            HideOrphanCharges();
            App.I.NoteResult(levelIdx, false);   // U-23a
            if (levelIdx <= 2) { Save.D.Intro("tipL" + (levelIdx + 1)).c = 1; Save.Write(); }   // U-292(2): the top tip shows from the next try
            // U-217: why, as WaveEnd judged it: OOPS, no TNT left in the dock or on the building, or the level's waves used up
            var endEv = TryInfo("lose");
            endEv["fail_reason"] = reason != null ? "oops" : (stock == 0 && !charges.Exists(c => !c.fired)) ? "out_of_tnt" : "waves";
            Services.Analytics.Event("level_end", endEv);
            bool placeable = sim.blocks.Exists(b => !b.dead && !b.anchor && !b.keep && b.rb != null);
            bool canRescue = !rescued && reason == null && placeable;   // U-132: rescue offered every time TNT runs out (no 15% cap)
            if (UI.PctInt(pct) < Economy.RescueMinPct) canRescue = false;   // U-307(c): a deep loss goes straight to Try Again
            bool beaten = levelIdx < Save.D.level;
            int idx = levelIdx;
            // U-261: N3 near-loss row, packs only on a near loss with caps (U-273: no free rescue)
            GameClock.Read();
            DropRescueHold(); rescSeq0 = Store.RescueDeliverySeq;   // U-300(1): the level is lost (a Play On on this card holds anew)
            OfferTiming.NoteLoss(ref Save.D.shop.offer, idx + 1, pct, reason != null);
            string[] rescuePacks = Store.SellableOnly(OfferTiming.Rescue(ref Save.D.shop.offer, idx + 1, pct, reason != null, canRescue, Store.CanSell, Boosters.Unlocked("wreck"), Save.D.shop.sess, GameClock.Day, L.slot));   // U-228: no pack the store can't sell
            Save.Write();
            string streakLine = Streak.LoseLine(Save.D.shop.streak, idx + 1, !beaten);
            System.Action onGiveUp = () =>
            {
                int prev = Streak.Shown(Save.D.shop.streak);
                Streak.GiveUp(ref Save.D.shop.streak, idx + 1, !beaten);
                Save.Write();
                if (prev > 0 && Services.Analytics != null) Services.Analytics.Event("streak_end", new Dictionary<string, object> { { "n", prev } });
            };
            // U-256: not an OOPS and one building still mostly up -> the card says so, Hold to See rings that building
            Bounds standB = new Bounds(); int nBuildings = 0, nStand = 0; string standBid = null;
            if (reason == null) standBid = StillStanding(out standB, out nBuildings, out nStand);
            // build 01:xx: L2 with 3 houses up said "One building ..." -> count them; the ring stays on the biggest one
            string standLine = standBid == null ? null
                : nStand > 1 ? nStand + " buildings are still standing."
                : nBuildings > 1 ? "One building is still standing." : "The building is still standing.";
            System.Action onSeeDown = null, onSeeUp = null;
            if (standBid != null)
            {
                var sb = standB;
                onSeeDown = () => ShowStandRing(sb);
                onSeeUp = HideStandRing;
            }
            // U-319: Try Again / Next Level / Use Safety Net need a life (App.Play: out of lives = the More Lives card over this
            // one); the try's own life goes when this card is left (App.EndLevel), so the Play On offer above always comes first
            lose = Overlays.Lose(idx + 1, pct, reason, L.ftip, canRescue, beaten, Rescue,
                () => { onGiveUp(); App.I.Play(idx, "retry", true); },
                () => { onGiveUp(); App.I.Play(idx + 1, "skip"); },
                () => { onGiveUp(); App.I.GoHome(0, true); },
                () => { onGiveUp(); App.I.Play(idx, "retry", true, false, true); },
                onGiveUp, streakLine, rescuePacks, RescueAd, standLine, onSeeDown, onSeeUp,
                streakN: streakLine != null ? Save.D.shop.streak.count : 0);   // U-262(2): the real count for the give-up warning
        }

        // U-256: the target building (bid) with the most standing mass, if at least half of its mass still stands
        // (Sim.Standing and not brought down to the ground, as Sim.Score counts it). bb = box around its standing parts.
        string StillStanding(out Bounds bb, out int nBuildings, out int nStand)
        {
            bb = new Bounds(); nBuildings = 0; nStand = 0;
            var tot = new Dictionary<string, float>();
            var up = new Dictionary<string, float>();
            foreach (var b in sim.blocks)
            {
                if (b.anchor || b.keep || b.prop) continue;
                string id = RetBid(b); if (id.Length == 0) continue;
                float t; tot.TryGetValue(id, out t); tot[id] = t + b.mass;
                if (!StandPart(b)) continue;
                float u; up.TryGetValue(id, out u); up[id] = u + b.mass;
            }
            nBuildings = tot.Count;
            string best = null; float bestM = 0f;
            foreach (var kv in up)
            {
                if (kv.Value < 0.5f * tot[kv.Key]) continue;
                nStand++;
                if (kv.Value > bestM) { best = kv.Key; bestM = kv.Value; }
            }
            if (best == null) return null;
            bool any = false;
            foreach (var b in sim.blocks)
            {
                if (b.anchor || b.keep || b.prop || RetBid(b) != best || !StandPart(b)) continue;
                var bx = new Bounds(b.P, b.half * 2f);   // standing => tilt small, so the axis box is close enough
                if (!any) { bb = bx; any = true; } else bb.Encapsulate(bx);
            }
            return any ? best : null;
        }

        bool StandPart(Member b)
        {
            if (b.dead || !sim.Standing(b)) return false;
            return !(b.spawn.y - b.P.y > sim.L.standDrop && b.P.y < sim.L.groundY);
        }

        // U-256: placeholder ring (Tutor, no dim, no hand) round the standing building for 1.5 s while Hold to See is held
        void ShowStandRing(Bounds bb)
        {
            HideStandRing();
            if (cam == null) return;
            seeRing = Tutor.Make("", false);
            seeRing.noHand = true; seeRing.life = 1.5f;
            var c = cam; var box = bb;
            seeRing.target = () =>
            {
                if (c == null) return null;
                Vector2 lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue);
                for (int i = 0; i < 8; i++)
                {
                    var w = new Vector3((i & 1) == 0 ? box.min.x : box.max.x, (i & 2) == 0 ? box.min.y : box.max.y, (i & 4) == 0 ? box.min.z : box.max.z);
                    var s = c.WorldToScreenPoint(w);
                    if (s.z <= 0f) return null;
                    lo = Vector2.Min(lo, new Vector2(s.x, s.y)); hi = Vector2.Max(hi, new Vector2(s.x, s.y));
                }
                var half = (hi - lo) * 0.5f;
                if (seeRing != null) seeRing.radius = Mathf.Clamp(Mathf.Max(half.x, half.y) / Mathf.Max(0.01f, UI.Scale) / 1.1f, 40f, 260f);
                return (lo + hi) * 0.5f;
            };
        }

        void HideStandRing()
        {
            if (seeRing != null) Destroy(seeRing.gameObject);
            seeRing = null;
        }

        // U-129a / U-142: a purchase arrived (approved late) while a level is open — redraw HUD and open LoseCard
        public void WalletChanged()
        {
            if (sim == null || Hud.I == null || Hud.I.root == null) return;
            Hud.I.Coins(Save.D.coins, true);
            RefreshChips();
            if (lose != null && lose.r != null && lose.refresh != null) lose.refresh();
        }

        void Rescue() { DoRescue(false); }
        void RescueAd() { DoRescue(true); }   // U-147.11: free rewarded rescue does not debit/log coin_delta -900

        // U-300(1): the level has a result (won / lost): a rescue held for it is over. Saved by the caller's Save.Write.
        void DropRescueHold()
        {
            var rh = Save.D.resc;
            if (rh != null && rh.tnt > 0 && rh.slot == L.slot) Save.D.resc = new RescueHold();
        }

        void DoRescue(bool viaAd)
        {
            if (phase != Phase.Done || lose == null) return;   // U-129a: one rescue per Lose card, whoever calls
            if (!viaAd && Save.D.coins < Economy.RescueCost) return;
            int add = Economy.RescueTnt(levelIdx + 1);   // U-82: +3 TNT from L3, +1 at L1-2
            // U-300(1): the TNT bought go into the save in the same write as the coins paid for them (a pack paid its coins in first)
            if (!viaAd) Save.D.coins -= Economy.RescueCost;
            Save.D.resc = new RescueHold { slot = L.slot, tnt = add, src = viaAd ? "ad" : Store.RescueDeliverySeq != rescSeq0 ? "pack" : "coins" };
            Save.Write();
            if (!viaAd) Economy.TrackCoins(-Economy.RescueCost, "rescue", levelIdx + 1);
            // U-217: via "iap" = the coins came from a pack bought on this Lose card (UA-PLAN §5.2: coin / ad / iap)
            string via = viaAd ? "ad" : Store.RescueDeliverySeq != rescSeq0 ? "iap" : "coins";
            Services.Analytics.Event("level_continue", new Dictionary<string, object> { { "level", levelIdx + 1 }, { "slot", L.slot }, { "wave", wave }, { "pct", pct }, { "via", via } });
            rescued = true; stock += add; Hud.I.SetTnt(stock); Hud.I.Coins(Save.D.coins, true);
            // (review of U-323) a Ball / Strike still armed when the level was lost (U-323's wait ran out with it armed) is put
            // down: "Tap the building" places the TNT just got; the chip arms it again, its paid use or owed swing kept
            if (armed != null) { armed = null; RefreshChips(); }
            if (lose != null && lose.r != null) Destroy(lose.r.gameObject);
            lose = null;
            rescTapT = Time.unscaledTime; rescIds.Clear();   // U-357(1): the rest of this tap's burst is not played on the town (HandleInput)
            wave++; phase = Phase.Plan; rig.collapseMode = false; Hud.I.ShowBlast(true, false);
            UI.Toast("+" + add + " TNT! Tap the building"); Services.Haptics.Play("rescue");   // U-109
        }

        // ------------------------------------------------------------------ pause
        void Pause()
        {
            if (paused || introHold || phase == Phase.Done) return;
            paused = true; Time.timeScale = 0f;
            if (retShown) { Hud.I.Reticle(false, Vector2.zero, false, 0); retShown = false; }   // U-61b: web body.paused #bRet
            int idx = levelIdx;
            // U-319: Restart needs a life for the new try (out of lives: More Lives over this card, its ✕ back here)
            pauseR = Overlays.Pause(Resume,
                () => LeaveTry(() => App.I.Gate("restart", () => { Resume(); Quit("restart"); App.I.PlayLevel(idx, true, true); })),
                () => LeaveTry(() => { Resume(); Quit("home"); LeaveStreak(); App.I.GoHome(0, true); }));
        }

        // U-325(2) (tester vòng 2 bản 108: Pause > Home took a 4-win streak with no word). Meant so: a try is spent by its first
        // BLAST / swing / strike and stays open until won (U-133), so leaving it ends the streak (LeaveStreak now, or Streak.Begin
        // at the Restart). When that would happen, the Lose card's own "Lose Your Streak?" comes first: Keep Playing goes back to
        // the pause card, Give Up Streak goes on. Nothing at stake (no streak shown, the try not spent, an old level): straight on.
        void LeaveTry(System.Action go)
        {
            var s = Save.D.shop.streak;
            if (pauseR == null || !Streak.LostByLeaving(s, levelIdx + 1, levelIdx >= Save.D.level)) { go(); return; }
            if (pauseR.Find("streakWarn") != null) return;   // already up (a second tap on the card behind it)
            Overlays.PauseStreakWarn(pauseR, s.count, go);
        }

        // U-217: the try was left without a result (Pause > Restart / Home); a Lose card left by its buttons already sent level_end
        void Quit(string how)
        {
            var p = TryInfo(null); p["how"] = how;
            if (Services.Analytics != null) Services.Analytics.Event("level_quit", p);
        }

        // U-300(3): Pause > Home after the try was spent (a BLAST or a booster) and not won: the next start of this level breaks
        // the streak anyway (Streak.Begin), so it goes now and Home shows the streak there really is. Rules unchanged.
        void LeaveStreak()
        {
            var was = Save.D.shop.streak; int prev = Streak.Shown(was);
            Streak.GiveUp(ref Save.D.shop.streak, levelIdx + 1, levelIdx >= Save.D.level);
            var now = Save.D.shop.streak;
            if (was.count == now.count && was.step == now.step && was.failed == now.failed) return;
            Save.Write();
            if (prev > 0 && Services.Analytics != null) Services.Analytics.Event("streak_end", new Dictionary<string, object> { { "n", prev } });
        }
        void Resume() { paused = false; if (pauseR != null) Destroy(pauseR.gameObject); pauseR = null; }

        // ------------------------------------------------------------------ boosters
        void Chip(string key)
        {
            var def = Boosters.Get(key);
            if (!Boosters.Unlocked(key)) { Hud.I.Wiggle(key); UI.Toast("Unlocks at Level " + def.unlockAt); return; }
            if (phase != Phase.Plan) return;
            if (Have(key) <= 0 && !(key == "wreck" && ballLeft > 0))   // U-303(1): a Ball swing still owed re-arms, no Get More
            {
                if (OfferTiming.RvBooster(levelIdx + 1, Boosters.Unlocked(key), Have(key), MockAds.RewardedAvailable(), rvBoosterUsed))
                {
                    MockAds.ShowRewarded("booster_chip", "+" + OfferConfig.RvBoosterN + " " + def.name, ok =>
                    {
                        if (!ok) { UI.Toast("Watch full ad for +" + OfferConfig.RvBoosterN + " " + def.name); return; }
                        Boosters.Add(key, OfferConfig.RvBoosterN);
                        MarkRvBoosterUsed();
                        UI.Toast("+" + OfferConfig.RvBoosterN + " " + def.name + "!");
                    });
                    return;
                }
                // U-303(2): a pack bought for coins here redraws the HUD wallet at once (it kept the old number until the next BLAST)
                Overlays.GetMore(def, WalletChanged);
                return;
            }
            // U-77h: mark the intro as used before the Net branch returns (it skipped the mark); badges show Have()
            // (stock + the credit paid at the level start), not the bare stock that reads "+" once PrePaid takes the last use
            var mark = Save.D.Intro(key); if (mark.f == 0) { mark.f = 1; Save.Write(); }
            if (key == "net")
            {
                netOn = !netOn;
                if (!netOn) UI.Toast("Safety Net off");   // U-135(7): one line at a time: armed is said by the line over the dock (Hud.RefreshPlaceHint)
                RefreshChips(); return;
            }
            Services.Haptics.Play("booster_arm");   // U-109: web selectBooster hg("play", "booster_arm")
            armed = armed == key ? null : key;
            RefreshChips();
            // U-135(7): the dock line says what to tap and goes with the tap; a toast outlived it.
            // U-303(1): a Ball already swung once this try comes back with the swing it has left, not 2 new ones
            if (armed == "wreck") ballSwings = ballLeft > 0 ? ballLeft : 2;
        }

        void NetUp()
        {
            netOn = false;
            if (sim.keepCount == 0) { UI.Toast("Nothing to protect on this level"); RefreshChips(); return; }
            Spend("net"); RefreshChips();
            AudioMan.I.Sfx("upgrade", 0.8f);   // U-293: the dome goes up (it had no sound)
            sim.SetKeepShield(true);   // U-182 (Khai 22/12): the dome guards every protected building, rubble and falling buildings alike
            // U-182: the 2.4 m fence no longer stands in the world (its collider is off); the "net" objects stay only as the
            // marker CityBackdrop draws until the dome look (U-187) replaces it. Old notes on where it stands:
            // a fence in front of each protected building, 2.4 m tall, 0.3 m thick (catches rubble, not buildings).
            // U-83 L19: one fence per building on the face that looks at the pad (was one per member: the far members' fences
            // stood inside the building at ground level and shoved its bottom storey)
            var box = new List<Bounds>(); var live = new List<bool>();
            foreach (var k in sim.blocks)
            {
                if (!k.keep) continue;
                var b = new Bounds(k.spawn, k.half * 2f);
                int hit = -1;
                for (int i = 0; i < box.Count; i++) { var e = box[i]; e.Expand(1f); if (e.Intersects(b)) { hit = i; break; } }
                if (hit < 0) { box.Add(b); live.Add(!k.anchor); continue; }
                var m = box[hit]; m.Encapsulate(b); box[hit] = m; if (!k.anchor) live[hit] = true;
            }
            for (bool again = true; again; )
            {
                again = false;
                for (int i = 0; i < box.Count && !again; i++)
                    for (int j = i + 1; j < box.Count; j++)
                    {
                        var e = box[i]; e.Expand(1f); if (!e.Intersects(box[j])) continue;
                        var m = box[i]; m.Encapsulate(box[j]); box[i] = m; live[i] = live[i] || live[j];
                        box.RemoveAt(j); live.RemoveAt(j); again = true; break;
                    }
            }
            for (int i = 0; i < box.Count; i++)
            {
                if (!live[i]) continue;
                Vector3 c = box[i].center, ex = box[i].extents;
                float dx = L.padX - c.x, dz = L.padZ - c.z;
                // the face the line to the pad leaves through (an elongated building shows its long face)
                bool zFace = Mathf.Abs(dz) * ex.x >= Mathf.Abs(dx) * ex.z;
                const float GAP = 0.75f;   // 0.6 m clear + half the fence
                Vector3 p, size;
                if (zFace) { p = new Vector3(c.x, 1.2f, c.z + (dz >= 0 ? 1f : -1f) * (ex.z + GAP)); size = new Vector3(ex.x * 2f + 1f, 2.4f, 0.3f); }
                else { p = new Vector3(c.x + (dx >= 0 ? 1f : -1f) * (ex.x + GAP), 1.2f, c.z); size = new Vector3(0.3f, 2.4f, ex.z * 2f + 1f); }
                var f = new GameObject("net"); f.transform.SetParent(sim.transform); f.transform.position = p;
                var bc = f.AddComponent<BoxCollider>(); bc.size = size; bc.enabled = false;   // U-182: look only (no physics, no taps)
            }
        }

        // U-182: drop the dome (and its marker) raised by the last BLAST's Net
        void NetDown()
        {
            if (sim == null || !sim.KeepShield) return;
            sim.SetKeepShield(false);
            var tr = sim.transform;
            for (int i = tr.childCount - 1; i >= 0; i--) { var ch = tr.GetChild(i); if (ch.name == "net") Destroy(ch.gameObject); }
        }

        // U-133 + U-307(a): the try is spent (the first BLAST, Ball swing or Sky Strike; each calls this): the streak counts the
        // try, and the boosters picked before the level are used up (no longer given back when the level is left).
        // U-319: from L20 on it also costs a life unless it is won (App.SettleTry takes it when the level is left)
        void TrySpent()
        {
            bool w = Streak.Used(ref Save.D.shop.streak, levelIdx + 1, levelIdx >= Save.D.level);
            if (Boosters.SpendPick(L.slot)) w = true;
            if (Lives.Active(Save.D.level)) { GameClock.Read(); if (Lives.Spend(ref Save.D.lives, levelIdx + 1, GameClock.Now)) w = true; }
            if (w) Save.Write();
        }

        // U-23a: owned uses + the credit paid at the level start; a use takes the credit first
        int Have(string k) { int c; paid.TryGetValue(k, out c); return Boosters.Stock(k) + c; }
        // U-303(1): the chip's number. A Ball with a swing still owed and no use left in stock shows that swing (not "+" or the
        // ad offer: a tap on it re-arms the Ball)
        int ChipN(string k) { int h = Have(k); return k == "wreck" && h <= 0 && ballLeft > 0 ? ballLeft : h; }
        void Spend(string k)
        {
            int c;
            if (paid.TryGetValue(k, out c) && c > 0) { paid[k] = c - 1; BoosterUse(k, "pick"); return; }
            Boosters.Add(k, -1);
            BoosterUse(k, "stock");
        }

        // U-217: a booster goes off (Ball: its first swing of the two, Sky Strike: the strike, Net: the dome at a BLAST / swing,
        // +3 TNT: at the level start). source = the use paid by the pre-level pick ("pick") or taken from the stock ("stock")
        void BoosterUse(string k, string source)
        {
            if (Services.Analytics != null)
                Services.Analytics.Event("booster_use", new Dictionary<string, object> { { "key", k }, { "level", levelIdx + 1 }, { "slot", L.slot }, { "source", source }, { "wave", wave } });
        }

        // U-135: arm Safety Net from OOPS retry toggle without spending stock yet (NetUp spends 1 at BLAST)
        public void ArmNet()
        {
            if (sim == null || sim.keepCount == 0 || !Boosters.Unlocked("net") || Boosters.Stock("net") <= 0 || netOn) return;
            netOn = true;
            RefreshChips();
        }

        // U-23a (web prelevel.js O3): each booster picked before a Hard / Boss level spends 1 use now, then is armed as from
        // the tray: Ball = aim (its 2 swings), Net = up on the next BLAST (not spent on a level with nothing to protect),
        // Sky Strike = waits for a building tap (not armed when the Ball takes the tap: its chip keeps the paid use).
        // U-307(a): fromPick = the player's pick on the pre-level card: each use paid is held (Boosters.HoldPick) and comes back if
        // the level is left before the try is spent (TrySpent). The L12 card's forced +3 TNT (App.PlayRun) is not held.
        public void PrePaid(List<string> picks, bool fromPick = false)
        {
            if (picks == null || sim == null) return;
            bool wreck = false;
            foreach (var k in picks)
            {
                if (!Boosters.Unlocked(k) || Boosters.Stock(k) <= 0) continue;
                if (k == "net" && sim.keepCount == 0) continue;
                if (fromPick) Boosters.HoldPick(L.slot, k);   // before the Add below: that write carries the hold too
                if (k == Boosters.Tnt3.key)
                {
                    // U-263: used up at the start (no credit in paid): the level's TNT goes up by PreTnt
                    Boosters.Add(k, -1);
                    stock += Economy.PreTnt; Hud.I.SetTnt(stock);
                    UI.Toast("+" + Economy.PreTnt + " TNT!");
                    BoosterUse(k, "pick");   // U-217
                    continue;
                }
                Boosters.Add(k, -1);
                int c; paid.TryGetValue(k, out c); paid[k] = c + 1;
                if (k == "wreck") { wreck = true; armed = "wreck"; ballSwings = 2; }
                else if (k == "net") netOn = true;
            }
            if (!wreck && paid.ContainsKey("sky")) armed = "sky";
            RefreshChips();   // U-77h / U-147.7
            Services.Analytics.Event("prelevel_pick", new Dictionary<string, object> { { "level", levelIdx + 1 }, { "slot", L.slot }, { "picks", string.Join("+", picks.ToArray()) } });
        }

        void UseBoosterAt(Member m, Vector3 point, Vector2 screen)
        {
            if (m.keep) { UI.Toast("Protected! Hands off."); Services.Haptics.Play("protected_tap"); if (armed == "wreck") RetRefuse(screen, false); return; }
            float s = Mathf.Clamp(L.tnt / 8f, 0.4f, 1f);
            // U-223 (FAIL test-20261223-1240): an armed Net goes up on a Ball swing / Sky Strike as on a BLAST (it was raised only
            // in Blast(), so the dome showed but did not guard). A dome already up (an earlier BLAST, or the Ball's first swing)
            // stays: only an armed Net replaces it, as Blast() does.
            if ((armed == "wreck" || armed == "sky") && netOn) { NetDown(); NetUp(); }
            if (armed == "wreck")
            {
                // U-303(1): one use = 2 swings for this try, paid at the first of them (the credit of a pre-level pick first)
                if (ballLeft <= 0) { Spend("wreck"); ballLeft = 2; }
                ballLeft--; ballSwings = ballLeft;
                StartCoroutine(Ball(point, s));
                if (ballSwings <= 0) armed = null;
                RefreshChips();
            }
            else if (armed == "sky")
            {
                Spend("sky"); armed = null; RefreshChips();
                StartCoroutine(Sky(m, s, point));
            }
        }

        readonly List<Material> ballMats = new List<Material>();   // U-103: of a swing still running (OnDestroy frees them)

        // U-223: ball size and strength. U-334 (Khai 01/01 21:0x: "cục cần phải to hơn xíu nữa, impact lớn hơn nữa… cái dây nó phải
        // kéo dài tới cái đỉnh của cái màn luôn"): 4.36 -> 6.0 m across (BallVisD; Fx.DecorateBallVisual draws it that size), the
        // core BallRc 2.2 -> 3.0 m and the reach BallR 3.4 -> 4.6 m with it, a harder hit (BallDmg 650 -> 1150: a 1040 hp concrete
        // part now breaks at the first swing), a harder shove (BallDrive), a bigger shake / stop / chip burst. Measured in build
        // 01/01 21:2x-21:4x (tools/bench/u334.cs, default reticle, 2 swings): before, the first swing broke nothing on the concrete
        // towers (L26 L29 L40 L45: 0 kills, 0 %) and the second (5-7 kills) brought the frame down (72-96 %); 1150 with no limit
        // won L20 / L40 / L45 with ONE swing, and with 2 heavy parts a swing still L26 / L40 / L45. So a swing breaks at most
        // BallHeavyMax = 1 part of full hp >= BallHeavyHp (concrete 1040; walls and glass <= 560 break freely) and leaves the other
        // heavy parts it strikes at 1 hp (Sim.SweepHit): a visible chunk of concrete every swing (L26 L40 L45: 1 broken + 8-11
        // dented, was 0), two swings L26 74 / L29 1 / L40 3 / L45 87 % (before 75 / 72-96 / 76-85 / 86-92). The arc stays the one
        // Khai approved 23/12 (BallLen 14 m about hit + 14 up, +-70 deg); only the chain runs on up, off the top of the screen.
        // Statics so tools/bench/u334.cs can sweep them without a compile. BallScale stays inside the 1.4..3.5 that Fx.cs uses to
        // find the ball (art, Gemini).
        const float BallScale = 2.9f, BallLen = 14f, BallRc = 3.0f, BallR = 4.6f;
        public const float BallVisD = 6.0f;
        public static float BallDmg = 1150f, BallDrive = 5500f, BallLoosenR = 8.5f, BallLoosenMul = 0.55f, BallHeavyHp = 700f;
        public static int BallMaxKills = 40, BallHeavyMax = 1;
        // U-348 (QUEUE: "Wrecking Ball ở tháp bê tông: cú đầu như không phá gì", L45 1.5 %, L40 1.6 %, L29 0 %, then swing 2 L45
        // 87 %; want swing 1 10-35 %, two swings < 60 % on the tall towers, swing 1 never drops a whole tower, a chunk of wall and
        // floor scooped out along the ball's path; arc, size, count and price kept): Sim.SweepHit's heavyDentK / spareColumns.
        // BallHeavyDentK >= 0: the heavy parts a swing may not break take that share of the hit (never below 1 hp), not the whole
        // hit down to 1 hp; BallSpareColumns: heavy columns never break in a swing, BallHeavyMax goes to slabs, beams, walls.
        // -1 / false = U-334 as measured. Statics: tools/bench/u334.cs "set" lines sweep them (with BallHeavyMax, BallDmg ...).
        public static float BallHeavyDentK = -1f; public static bool BallSpareColumns = false;
        public static float BallTopVy = 1.12f;   // the chain's top stays above this viewport y (the top edge = 1)
        public int lastBallKills; public float lastBallEnergy;   // read by the bench (unity/tools/bench/ball.cs)
        // U-334: where the swing is, for the bench (u334.cs): th in degrees along the arc (-70..70), 100..200 while it is pulled up,
        // -999 = no swing; ballTop = the chain's top this frame
        public float ballTh = -999f; public Vector3 ballTop;
        // U-303(4): the parts a swing dents without breaking throw chips where they were struck: those that lost >= BallDentFx of
        // their hp, at most BallDentFxMax a swing (statics for tools/bench/u303.cs). lastBallDents = how many did, for the bench.
        public static float BallDentFx = 0.1f; public static int BallDentFxMax = 8;
        public int lastBallDents;
        public int lastSkyKills; public float lastSkyDmg, lastSkyDepth, lastSkyRc;   // U-224: the last Sky Strike, for the bench
        // U-224: the hard-column strike (see Sky). Static so the bench (unity/tools/bench/u224.cs) can sweep them without a compile
        // (build 23/12: depth 0.35 x height; core = the larger of 1.5 x the roof block's half width and the top floor's reach, <= 6 m;
        // no burst: L24 top 15.6 %, L21 21, L28 41 (0 OOPS in 4), L37 35)
        public static float SkyDepthK = 0.35f, SkyRcK = 1.5f, SkyFloorK = 1f, SkyRcMax = 6f, SkyDmgK = 1.1f;
        public static int SkyHardBurst = 0;   // hard column: 2 = burst at the roof (web), 1 = at the bottom of the cut, 0 = none
        // U-357(3) (tester vòng 2 bản 110, L30 1/1: "Strike rơi vào trụ bê tông còn sót, không phá gì (82 % -> 82 %) mà vẫn trừ 1"):
        // Sky drops on the tapped part's CENTRE (x/z) and takes as the roof the highest live part within 2 m of it, of any
        // building. A tap on a wide or fallen part (a floor slab, a lying column, rubble) or on the base (the ground, whose centre
        // is the middle of the map) can put the strike metres from the finger, on a leftover pillar of another building.
        // SkyAtTap: a tap on the base drops the strike at the tap; a tap on a part more than SkyAwayMax (x/z) from its centre
        // (a floor slab, a lying column) drops it at the tap kept inside that part's box; taps on a column or a wall (centre
        // within SkyAwayMax) drop where they always did.
        // SkyRoofOwn: the roof is looked for among the tapped part's own building first, then any building as before.
        // Both off = the old strike. Statics so tools/bench/u357sky.cs measures old and new in one Play session ("knob:" jobs);
        // the default is set from those numbers.
        public static bool SkyAtTap = false, SkyRoofOwn = false; public static float SkyAwayMax = 2.5f;

        // U-357(3): where a Sky Strike on part m, tapped at world point tap, starts its cut: x/z (SkyAtTap) and the roof height
        // (SkyRoofOwn); roofB = the part the roof is the top of (m when none). Used by Sky and by tools/bench/u357sky.cs.
        public static Vector3 SkyTop(Sim sim, Member m, Vector3 tap, out Member roofB)
        {
            var c = m.P;
            if (SkyAtTap)
            {
                var d = tap - c; d.y = 0f;
                if (m.anchor) c = new Vector3(tap.x, c.y, tap.z);
                else if (d.magnitude > SkyAwayMax)
                {   // inside the part's box: a tap can land on its decor, a little outside it
                    var l = Quaternion.Inverse(m.Q) * (tap - c);
                    l.x = Mathf.Clamp(l.x, -m.half.x, m.half.x); l.y = Mathf.Clamp(l.y, -m.half.y, m.half.y); l.z = Mathf.Clamp(l.z, -m.half.z, m.half.z);
                    var p = c + m.Q * l; c = new Vector3(p.x, c.y, p.z);
                }
            }
            string own = SkyRoofOwn && !m.anchor && m.d != null && !string.IsNullOrEmpty(m.d.bid) ? m.d.bid : null;
            // the roof is the top of the target column (the protected building and props are not a roof to land on, U-224)
            float roof = 0; roofB = m;
            for (int pass = own != null ? 0 : 1; pass < 2 && roof <= 0; pass++)
                foreach (var b in sim.blocks)
                    if (!b.dead && !b.anchor && !b.keep && !b.prop && (pass == 1 || (b.d != null && b.d.bid == own))
                        && Mathf.Abs(b.P.x - c.x) < 2f && Mathf.Abs(b.P.z - c.z) < 2f && b.P.y + b.half.y > roof) { roof = b.P.y + b.half.y; roofB = b; }
            if (roof <= 0) roof = m.P.y + m.half.y;
            return new Vector3(c.x, roof, c.z);
        }

        IEnumerator Ball(Vector3 hit, float s)
        {
            TrySpent();   // U-133 + U-307(a)
            phase = Phase.Booster; sim.wave = wave; if (firstBlastT < 0) firstBlastT = sim.gameT; swinging = true;
            var camF = cam.transform.forward; camF.y = 0; camF.Normalize();
            var ball = PrimMesh.Make(PrimitiveType.Sphere); ball.transform.localScale = Vector3.one * BallScale;
            // U-103: child of the level, so leaving the level in mid-swing takes the ball with it; its two materials go in OnDestroy
            ball.transform.SetParent(transform, true);
            var ballMat = new Material(chargeMat) { color = C.Hex("#3A3D45") }; ballMats.Add(ballMat); ball.GetComponent<MeshRenderer>().sharedMaterial = ballMat;
            var pivot = hit + Vector3.up * BallLen;
            // U-77d: the chain from its top to the ball (a dark line, redrawn every frame of the swing; Fx hangs the 3D links on it).
            // U-334(b): its top was the arc's pivot (hit + 14 m), mid-screen; it is now straight above the aim point and off the top of
            // the screen in every frame (ChainTopH, worked out from the camera each frame: the view may turn, zoom or shake), so the
            // chain runs out of the picture like a crane's. The ball still swings on the 14 m arc about the pivot.
            var chainGo = new GameObject("BallChain"); chainGo.transform.SetParent(transform, false); var chain = chainGo.AddComponent<LineRenderer>();
            chain.positionCount = 2; chain.useWorldSpace = true; chain.startWidth = chain.endWidth = 0.22f;
            chain.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; chain.receiveShadows = false;
            var chainMat = new Material(Shader.Find("Sprites/Default")); ballMats.Add(chainMat); chain.sharedMaterial = chainMat; chain.startColor = chain.endColor = C.Hex("#2A2C31");
            float topH = BallLen + 4f;
            System.Action drawChain = () =>
            {
                if (chain == null || ball == null) return;
                // never under the ball (pulled up past it, the chain would hang down through the picture)
                var bp = ball.transform.position;
                topH = Mathf.Max(ChainTopH(hit, topH), bp.y - hit.y + 6f); ballTop = hit + Vector3.up * topH;
                // the line ends at the shackle, where Fx's 3D links start (it ran to the ball's centre: seen through the shell,
                // its x-ray pass drew a gold stripe down the top half of the ball)
                var toTop = ballTop - bp; float dl = toTop.magnitude;
                chain.SetPosition(0, ballTop); chain.SetPosition(1, dl > 1e-3f ? bp + toTop * (Mathf.Min(dl * 0.45f, BallVisD * 0.62f) / dl) : bp);
            };
            Services.Haptics.Play("ball_swing");   // U-109
            AudioMan.I.Sfx("press", 0.7f, 0.8f);    // U-293: the swing had no sound (low "pow" as the ball lets go; the hit is "ball")
            // U-223 (Khai 23/12): the ball comes from the player's side (camera side of the hit), swings through the bottom at the
            // aimed point and on up the far side: the whole arc, it is not stopped by the first block. Along the way every block
            // it meets is struck once (Sim.SweepHit); harder blocks take more of its energy and slow it, never below EMIN.
            const float TH0 = 70f * Mathf.Deg2Rad, TH1 = 70f * Mathf.Deg2Rad, EMIN = 0.3f;
            System.Func<float, Vector3> arc = th => pivot + (camF * Mathf.Sin(th) - Vector3.up * Mathf.Cos(th)) * BallLen;
            var done = new HashSet<Member>(); var near = new Dictionary<Member, float>(); int kills = 0; float energy = 1f; bool clang = false, contact = false; float chipT = 0f;
            var dents = new List<Sim.Dent>(); int dentFx = 0;   // U-303(4)
            var heavyLeft = new[] { BallHeavyMax };               // U-334
            float th = -TH0, wt = 0f; var prev = arc(th); ball.transform.position = prev; drawChain();
            while (th < TH1)
            {
                if (ball == null) yield break;
                float dt = hitStop > 0 ? 0f : Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
                float dth;
                if (th < 0f) { wt += dt; float x = Mathf.Clamp01(wt / 0.42f); float nth = -TH0 * (1f - x * x); dth = nth - th; }   // falls in, speeding up
                else dth = dt * (TH1 / 0.42f) * (0.35f + 0.65f * energy);                                                         // slowed by what it smashes
                th = Mathf.Min(TH1, th + dth); ballTh = th * Mathf.Rad2Deg;
                var pos = arc(th); var vdir = (pos - prev); float step = vdir.magnitude;
                if (step > 1e-4f)
                {
                    vdir /= step; float e0 = energy;
                    int n = sim.SweepHit(prev, pos, BallDmg, BallRc, BallR, near, done, ref kills, BallMaxKills, ref energy, EMIN, 14000f, ref clang, th >= TH1, dents, BallHeavyHp, heavyLeft,
                        BallHeavyDentK, BallSpareColumns);   // U-348 (off: -1 / false)
                    if (near.Count > 0) sim.Drive(pos, vdir + Vector3.up * 0.1f, BallDrive * e0 * (dth / TH1), BallR + 0.8f);
                    if (n > 0 && !contact)
                    {   // the first block: the feel of the old single hit (caption, sound, shake, chips). U-334(d): harder, as big as the ball
                        contact = true; sim.Loosen(pos, BallLoosenR, BallLoosenMul); sim.WakeTarget(); lastBlastT = sim.gameT;
                        hitStop = 0.11f; slowPassLeft = Mathf.Max(slowPassLeft, 0.36f);
                        Hud.I.Caption(clang ? "CLANG!" : "SMASH!"); AudioMan.I.Sfx("ball"); rig.Boom(1.15f, 1);
                        Services.Haptics.Play(clang ? "ball_impact_steel" : "ball_impact");   // U-109
                        if (Fx.I != null) { Fx.I.Chips(pos, C.Hex("#E8CFA6"), 2.2f); Fx.I.SettleCloud(pos, 3.4f); }
                        chipT = 0f;
                    }
                    else if (n > 0)
                    {
                        chipT += dt; lastBlastT = sim.gameT;
                        if (chipT > 0.12f && Fx.I != null) { chipT = 0f; Fx.I.Chips(pos, C.Hex("#E8CFA6"), 1.2f); }
                    }
                    // U-303(4) (vòng tester bản 107: "L45, L26 0 %, toà không nứt, không rung"): the crack overlay is off (CityBackdrop
                    // EnableCracks, U-108) and a dented part keeps its colour (U-290), so a swing into a hard core (concrete 1040 hp
                    // against 650) broke nothing and showed nothing on the building. Each part it dents now throws chips of its own
                    // colour where it was struck (after the first-contact burst above, so that one stays at the ball). Damage unchanged.
                    for (int di = 0; di < dents.Count; di++)
                    {
                        var dn = dents[di];
                        if (dn.frac < BallDentFx || dentFx >= BallDentFxMax || Fx.I == null || dn.m.dead) continue;
                        dentFx++; Fx.I.Chips(dn.at, dn.m.color.a > 0.05f ? dn.m.color : C.Hex("#E8CFA6"), 0.8f);
                    }
                    dents.Clear();
                }
                prev = pos; ball.transform.position = pos; drawChain();
                yield return null;
            }
            if (!contact) { sim.WakeTarget(); lastBlastT = sim.gameT; }
            lastBallKills = kills; lastBallEnergy = energy; lastBallDents = dentFx;
            // U-334(b): pulled up its chain and out of the top of the screen (it went to hit + 16 m and vanished mid-screen)
            var p0 = ball.transform.position; var p1 = ballTop + Vector3.up * 3f;   // the top as the pull starts: off the screen
            yield return UI.Tween(0.7f, x =>
            {
                if (ball == null) return;
                ballTh = 100f + 100f * x;
                ball.transform.position = Vector3.LerpUnclamped(p0, p1, x * x); drawChain();
            });
            ballTh = -999f;
            Destroy(ball); Destroy(chainGo); Destroy(ballMat); Destroy(chainMat); ballMats.Remove(ballMat); ballMats.Remove(chainMat); swinging = false;
            stableT = 0; dudChecked = true;
        }

        // U-334(b): the height above hit (at least h) at which the chain's top sits above the screen (viewport y >= BallTopVy)
        // for the camera as it is in this frame; a point behind the camera cannot be seen either. Never lower than h, so the top
        // only moves up within a swing.
        float ChainTopH(Vector3 hit, float h)
        {
            if (cam == null) return h;
            for (int i = 0; i < 48; i++)
            {
                var v = cam.WorldToViewportPoint(hit + Vector3.up * h);
                if (v.z <= 1f || v.y >= BallTopVy) return h;
                h += 5f;
            }
            return h;
        }

        IEnumerator Sky(Member m, float s, Vector3 tap)
        {
            TrySpent();   // U-133 + U-307(a)
            phase = Phase.Booster; sim.wave = wave; if (firstBlastT < 0) firstBlastT = sim.gameT; swinging = true;
            // U-224: the roof is the top of the target column; U-357(3): where it drops (SkyTop: both knobs off = as before)
            Member roofB; var top = SkyTop(sim, m, tap, out roofB); float roof = top.y;
            // U-224: the web strike (780 dmg, core 1.4 m, 7.5 m deep) was made for web-size blocks; on the concrete towers
            // (g7uPtCore 1040 hp, 4-5 m blocks, 52-66 m tall) it broke nothing. When the column holds a block harder than 780,
            // the strike scales to it: dmg 1.1 x that hp, core radius the larger of 1.5 x the roof block's half width and the
            // top floor's reach from the hit (1.4..6 m: a part-cut floor overhangs and tips sideways), depth 0.35 x the building's
            // height (Sky* statics). Softer columns (L1-20 masonry, L31-36) keep the web numbers.
            float depth = 7.5f * s, rc = 1.4f, R = 3.2f, dmg = 780f;
            float hard = sim.HardestNear(top, top - Vector3.up * depth, rc);
            if (hard > dmg)
            {
                string bid = m.d != null ? m.d.bid : null; float baseY = roof, floorHalf = 0f;
                foreach (var b in sim.blocks)
                    if (!b.dead && !b.anchor && !b.keep && !b.prop && b.d != null && !string.IsNullOrEmpty(bid) && b.d.bid == bid)
                    {
                        baseY = Mathf.Min(baseY, b.P.y - b.half.y);
                        if (b.P.y + b.half.y > roof - 1.5f)   // the top floor: how far it reaches from the strike point
                            floorHalf = Mathf.Max(floorHalf, Mathf.Max(Mathf.Abs(b.P.x - top.x) + b.half.x, Mathf.Abs(b.P.z - top.z) + b.half.z));
                    }
                if (baseY >= roof) baseY = Mathf.Min(roof, m.P.y - m.half.y);
                depth = Mathf.Max(depth, SkyDepthK * (roof - baseY));
                rc = Mathf.Clamp(Mathf.Max(SkyRcK * Mathf.Max(roofB.half.x, roofB.half.z), SkyFloorK * floorHalf), 1.4f, SkyRcMax); R = rc + 1.8f;
                dmg = SkyDmgK * Mathf.Max(hard, sim.HardestNear(top, top - Vector3.up * depth, rc));
            }
            var bomb = PrimMesh.Make(PrimitiveType.Capsule); bomb.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
            bomb.transform.SetParent(transform, true);   // U-103: goes with the level
            bomb.GetComponent<MeshRenderer>().sharedMaterial = chargeMat;
            bomb.transform.position = top + Vector3.up * 28f;
            Services.Haptics.Play("sky_marker");   // U-109: web skyStrike marker
            AudioMan.I.Sfx("tick", 1f, 0.75f);     // U-293: the strike locks on and falls (it had no sound until the impact "sky")
            yield return new WaitForSecondsRealtime(0.3f);
            yield return UI.Tween(0.45f, x => bomb.transform.position = top + Vector3.up * 28f * (1 - x * x));
            Destroy(bomb);
            bool clang;
            lastSkyKills = sim.CapsuleHit(top, top - Vector3.up * depth, dmg, rc, R, 1f, 80, 9000f, out clang);
            lastSkyDmg = dmg; lastSkyDepth = depth; lastSkyRc = rc;
            // the burst, on the TNT model (web: r 4.4, dmg 300, imp 9000). U-224: on a hard column it goes off at the bottom of the
            // cut (SkyHardBurst 1) or not at all (0): at the roof it threw the heavy core fragments sideways from 40+ m onto the
            // protected building (L28 OOPS in 4 of 8 runs)
            if (!(dmg > 780f) || SkyHardBurst == 2) sim.Blast(top);
            else if (SkyHardBurst == 1) sim.Blast(top - Vector3.up * depth);
            sim.Loosen(top, 7f, 0.55f); sim.Drive(top + Vector3.up, Vector3.down, 11000f, 7f);
            Fx.I.Blast(top, 4.4f, 1, C.Hex("#E8CFA6")); rig.Boom(1f, 1); Hud.I.Flash(0.35f);
            Hud.I.Caption("STRIKE!"); AudioMan.I.Sfx("sky"); Services.Haptics.Play("sky_impact");   // U-109
            sim.WakeTarget(); lastBlastT = sim.gameT;
            stableT = 0; dudChecked = true; swinging = false;
        }

        // ------------------------------------------------------------------ input
        // U-325(1) (tester vòng 2 bản 108: on L13 the view ran far out and stayed there, 3/3): two quick taps ~40 px apart overlap
        // for a frame or two, and a second finger started a pinch at once from that small distance (rig.PinchBegin(40 px)); the
        // few px a contact shifts as a finger lifts then read as a pinch-in and zoomT ran to its far end. A second finger now only
        // arms a pinch (pinchArmD = the fingers' distance when it came); the pinch starts once that distance has changed by more
        // than PinchSlop pt with the fingers at least PinchMinD pt apart, from the distance of that moment (the view does not
        // jump), and a distance under PinchMinD counts as PinchMinD. Until then each finger is a tap of its own: the first one goes
        // on as before (downId), the second (tap2Id) places its TNT when it lifts without slipping. A drag the first finger had
        // begun is dropped when the pinch starts: the view goes back to its quarter turn (before, it was left between two).
        // Statics for tools/bench/u325.cs; FakePts = frames of made-up fingers the bench feeds in, one list per frame, used
        // instead of the real ones while any is left.
        public static float PinchSlop = 12f, PinchMinD = 40f;
        public static readonly Queue<List<Pt>> FakePts = new Queue<List<Pt>>();
        bool pinchArm; float pinchArmD, tap2T; int tap2Id = int.MinValue, pinchA, pinchB; Vector2 tap2Pos; Phase tap2Phase;
        // U-357(1) (tester vòng 2-3 bản 110, L7 1/1: "Play On 900" tapped fast, a later tap of the burst put a TNT down; the app
        // closed then, the level came back with 2 of the 3 TNT bought). DoRescue closes the Lose card in the frame of the tap, so
        // the rest of a quick burst on the button landed on the town: one tap placed a TNT and the next one, a double tap on it,
        // fired it (Blast then cut the rescue hold to what was left of the stock, 2). From a rescue on, no touch is played on the
        // town (no tap, no drag, no pinch) until RescueTapGap s pass with no finger of the burst down: the burst = the touches
        // that begin while this lasts, so each quick tap holds it on. RescueTapGap is above every double-tap window out of the
        // lesson (Tap: 0.3 s, L1 0.4 s), so no burst can place a TNT and fire it. A finger already resting on the screen when
        // the rescue came is no burst finger and does not hold it on. Taps place TNT as before after that. Statics for
        // tools/bench/u357.cs.
        public static float RescueTapGap = 0.45f;
        float rescTapT = -1f;   // < 0: off; else the last time a finger of the burst was down (DoRescue: the tap on the card)
        readonly List<int> rescIds = new List<int>();   // the burst's fingers still down

        void HandleInput()
        {
            if (Pointer.Key("b")) Blast();
            if (Pointer.Key("r")) { App.I.PlayLevel(levelIdx, true, true); return; }
            if (Pointer.Key("p")) PlacePlan();
            if (Pointer.Key("j")) { bondMode = bondMode == BondMode.Spring ? BondMode.Rigid : BondMode.Spring; App.I.PlayLevel(levelIdx, true, true); return; }
            if (forcing) { pinching = false; pinchArm = false; downId = int.MinValue; tap2Id = int.MinValue; return; }   // U-23b: no pinch / wheel / drag under the forced use
            float wh = Pointer.Wheel(); if (Mathf.Abs(wh) > 0.01f) rig.Wheel(wh);
            var pts = FakePts.Count > 0 ? FakePts.Dequeue() : Pointer.Read();
            // U-357(1): the burst of taps that closed the Lose card with Play On is not played on the town
            if (rescTapT >= 0f)
            {
                float tu = Time.unscaledTime; bool burst = false;
                for (int i = 0; i < pts.Count; i++)
                {
                    var q = pts[i];
                    if (q.began && !rescIds.Contains(q.id)) rescIds.Add(q.id);
                    if (!rescIds.Contains(q.id)) continue;
                    burst = true;
                    if (q.ended) rescIds.Remove(q.id);
                }
                if (burst) rescTapT = tu;
                else if (tu - rescTapT >= RescueTapGap) { rescTapT = -1f; rescIds.Clear(); }   // a finger lost without its end: cleared too
                if (rescTapT >= 0f)
                {
                    if (dragging && downId != int.MinValue) rig.DragEnd(downPos);   // never left half begun (as the lifted-finger rule below)
                    downId = int.MinValue; tap2Id = int.MinValue; pinching = false; pinchArm = false; dragging = false;
                    return;
                }
            }
            // (review of U-325(1)) a finger that lifted while no input was read (the pause card, a lesson hold) never sent its end:
            // its id is forgotten here, a drag it had begun dropped where it began, so the next touch is a first finger again. A
            // dead downId had made every later touch a second finger (no drag, no turn) and held U-323's wait (BoostStep) for good.
            // Pointer.Read lists every finger still down, resting ones too.
            bool hasDown = false, has2 = false;
            for (int i = 0; i < pts.Count; i++) { if (pts[i].id == downId) hasDown = true; if (pts[i].id == tap2Id) has2 = true; }
            if (downId != int.MinValue && !hasDown) { if (dragging) rig.DragEnd(downPos); downId = int.MinValue; dragging = false; }
            if (!has2) tap2Id = int.MinValue;
            if (againStep == 2) foreach (var q in pts) if (q.began) againTap = true;   // U-310: a touch skips "N TNT left. Blast again!" (and still works)
            if (turnPill != null) foreach (var q in pts) if (q.began) turnTouch = true;   // U-361: same for "Your turn!"
            if (pts.Count >= 2)
            {
                float d = Vector2.Distance(pts[0].pos, pts[1].pos), minD = PinchMinD * UI.Scale;
                // (review of U-325(1)) the distance is of the two fingers that armed / began it: another pair (one lifted and a third
                // came down in the next frame) arms or begins afresh from its own distance, so it neither starts a pinch nor jumps
                bool samePair = (pts[0].id == pinchA && pts[1].id == pinchB) || (pts[0].id == pinchB && pts[1].id == pinchA);
                if (pinching)
                {
                    if (samePair) rig.Pinch(Mathf.Max(d, minD));
                    else { pinchA = pts[0].id; pinchB = pts[1].id; rig.PinchBegin(Mathf.Max(d, minD)); }
                    return;
                }
                if (!pinchArm || !samePair) { pinchArm = true; pinchArmD = d; pinchA = pts[0].id; pinchB = pts[1].id; }
                else if (Mathf.Abs(d - pinchArmD) > PinchSlop * UI.Scale && d >= minD)
                {
                    // a drag the first finger had begun is dropped, not finished: it ends where it began, so no quarter turn
                    // (and no flick, U-321) comes out of the fingers spreading
                    if (downId != int.MinValue && dragging) rig.DragEnd(downPos);
                    pinching = true; pinchArm = false; rig.PinchBegin(d);
                    dragging = true; downId = int.MinValue; tap2Id = int.MinValue;
                    return;
                }
            }
            else { pinching = false; pinchArm = false; }   // a finger left after a pinch is no tap (downId / tap2Id are gone)
            for (int i = 0; i < pts.Count; i++) Finger(pts[i]);
        }

        // one finger of this frame: the first one down (downId) taps, drags or turns as always; a second one while the first is
        // down is a tap of its own (Tap2) until a pinch starts
        void Finger(Pt p)
        {
            if (p.began)
            {
                var es = UnityEngine.EventSystems.EventSystem.current;
                bool overUi = es != null && es.IsPointerOverGameObject(p.id < 0 ? -1 : p.id);
                if (downId != int.MinValue && downId != p.id)
                {
                    if (tap2Id == int.MinValue && !pinching && !overUi && !rig.Opening) { tap2Id = p.id; tap2Pos = p.pos; tap2T = Time.unscaledTime; tap2Phase = phase; }
                    return;
                }
                if (overUi) { downId = int.MinValue; return; }
                if (rig.Opening) { rig.TouchDuringOpening(); downId = int.MinValue; return; }
                downId = p.id; downPos = p.pos; downT = Time.unscaledTime; downPhase = phase; dragging = false; rig.DragBegin(p.pos); turnYaw0 = CamYaw(); return;
            }
            if (p.id == tap2Id && p.id != downId) { Tap2(p); return; }
            if (p.id != downId) return;
            // U-122: a quick tap that slips up to 18 pt is still a tap (it was a drag of 10-18 pt that turned nothing and placed nothing)
            float slip = Vector2.Distance(p.pos, downPos) / UI.Scale;
            if (!dragging && slip > (Time.unscaledTime - downT < 0.2f ? 18f : 10f)) dragging = true;
            if (dragging && !p.ended)   // U-361: the L1 lesson turns the view too (its step 2 asks for it)
            {
                rig.DragMove(p.pos);
                if (phase == Phase.Plan && moment != null && momDef != null && momDef.mode == "swipe" && Mathf.Abs(Mathf.DeltaAngle(turnYaw0, CamYaw())) > 25f)
                    Turned();
            }
            if (p.ended)
            {
                if (dragging) { rig.DragEnd(p.pos); if (phase == Phase.Plan) turnCheckT = 0f; }   // U-92: did this drag turn the view?
                else if (downPhase == Phase.Plan) Tap(slip > 10f ? downPos : p.pos);   // U-122 / U-142: only Tap if pointer began in Plan
                downId = int.MinValue; dragging = false;
            }
        }

        // U-325(1): the second finger of two quick taps: a tap when it lifts, if it stayed within a tap's slip (18 pt in its first
        // 0.2 s, else 10 pt, as the first finger) and no pinch started; moved further, it is no tap
        void Tap2(Pt p)
        {
            float slip = Vector2.Distance(p.pos, tap2Pos) / UI.Scale;
            if (slip > (Time.unscaledTime - tap2T < 0.2f ? 18f : 10f)) { tap2Id = int.MinValue; return; }
            if (!p.ended) return;
            tap2Id = int.MinValue;
            if (tap2Phase == Phase.Plan) Tap(slip > 10f ? tap2Pos : p.pos);
        }

        void Tap(Vector2 screen)
        {
            if (phase != Phase.Plan) return;
            if (LessonTap(screen)) return;   // U-361: the L1 lesson takes every tap until its BLAST
            // U-310: a tap in the hand's ring always moves the hand on, wherever its TNT goes (a part in front can take it)
            if (againStep == 3 && tutor != null && tutor.Inside(screen)) { int ak = AgainNext(); if (ak >= 0) againDone[ak] = true; }
            Member m; Vector3 point, normal; bool touched;
            Aim(screen, out m, out point, out normal, out touched);
            if (armed == "wreck" || armed == "sky")
            {
                if (m == null && touched) PickAt(screen, out m, out point, out normal);   // the Ball / Strike may still go for the base, as before U-122
                if (m != null) UseBoosterAt(m, point, screen);
                else if (armed == "wreck") RetRefuse(screen, true);   // U-61b
                return;
            }
            // U-360 (Khai 02/01/2027: "bỏ chạm đúp để nổ"): a double tap no longer fires, only BLAST does (a quick second tap on
            // a TNT stacks one more on it, below). A quick double tap on empty ground still resets the view: 300 ms / 24 px
            // (L1: 400 ms; in its lesson 600 ms / 40 px, LessonTap).
            float dtMax = levelIdx == 0 ? 0.4f : 0.3f, dpMax = 24f * UI.Scale;
            bool dblRaw = Time.unscaledTime - lastTapT < dtMax && Vector2.Distance(screen, lastTapPos) < dpMax;
            lastTapT = Time.unscaledTime; lastTapPos = screen;
            var onT = TntUnder(screen);   // U-360: the TNT picture under the finger, if any
            // U-360 ("chồng TNT x2 x3 bị lệch"): a tap on a TNT's picture puts one more TNT on that TNT (x2, x3 ...), whatever part
            // the picture is drawn over and wherever on the picture the finger is
            if (onT != null) { if (!PlaceOnTnt(onT)) DullTap(); return; }   // no TNT left
            if (m == null) { if (dblRaw && !touched) { missN = 0; rig.ResetFraming(); } else Missed(touched); return; }
            if (!Place(m, point, normal) && !m.keep) DullTap();   // no TNT left (a protected building has its own words)
        }

        // U-361: the L1 lesson takes every tap until its BLAST. A tap in the ring (Tutor.Inside: the ring + 16 pt, so the hand's
        // fingertip counts, U-352) puts the step's TNT on the ring's own spot, the point the lesson wave was measured with (step 0
        // small pagoda 1's post; step 1 one more on that TNT, a tap on its picture too; step 3 small pagoda 2's post, on the
        // face the ring shows). Any other tap places nothing (the level was measured with these three): a dull tap on the town,
        // silence on empty ground, where a quick double tap (600 ms / 40 px) still resets the view. Steps 2 (swipe) and 4
        // (BLAST, its own button) have no ring. True = the tap was taken.
        bool LessonTap(Vector2 screen)
        {
            if (!lesson1 || tutor == null) return false;
            bool ring = (lessonStep == 0 || lessonStep == 1 || lessonStep == 3) && tutor.Inside(screen);
            if (!ring && lessonStep == 1) { var t = LessonHead(); ring = t != null && TntUnder(screen) == t; }
            bool dbl = Time.unscaledTime - lastTapT < 0.6f && Vector2.Distance(screen, lastTapPos) < 40f * UI.Scale;
            lastTapT = Time.unscaledTime; lastTapPos = screen;
            if (ring)
            {
                bool ok;
                if (lessonStep == 1) { var t = LessonHead(); ok = t != null && PlaceOnTnt(t); }
                else
                {
                    var h = PlanHost(lessonStep == 0 ? 0 : 2);
                    ok = false;
                    if (h != null && !h.dead && !h.anchor && h.go != null)
                    {
                        Vector3 p, n; LessonSpot(h, lessonStep == 0 ? lessonLocB : lessonLocC, out p, out n);
                        ok = Place(h, p, n);
                    }
                }
                if (!ok) DullTap();
                return true;
            }
            Member m; Vector3 point, normal; bool touched;
            Aim(screen, out m, out point, out normal, out touched);
            if (m == null && !touched) { if (dbl) { missN = 0; rig.ResetFraming(); } return true; }
            DullTap();
            return true;
        }

        // U-122: a tap that did nothing is still answered: the dull tap sound and the light "invalid" tick
        void DullTap() { AudioMan.I.Sfx("tap"); Services.Haptics.Play("invalid"); }

        // U-94a: the second tap on empty ground within 4 s says what to do. Not in a lesson (it has its own words), not with no TNT
        // left, not for a double tap (that one resets the view).
        // U-122: a miss ON the building (its base, a part that takes no TNT) is answered every time, in a lesson too; the L2 lesson
        // has no words of its own, so it gets the toast as well.
        int missN; float missT;
        void Missed(bool onBuilding)
        {
            if (onBuilding) DullTap();
            if (tutor != null || stock <= 0 || (againStep >= 1 && againStep <= 4)) { missN = 0; return; }   // U-310: the lesson has its words
            float now = Time.unscaledTime;
            if (missN == 0 || now - missT > 4f) { missN = 1; missT = now; return; }
            missN = 0;
            if (!onBuilding) AudioMan.I.Sfx("tap");
            UI.Toast("Tap the building");
        }

        // ------------------------------------------------------------------ U-122: what the player sees is what the tap takes
        // The colliders are the web's physics boxes; the drawn shape reaches past them (L2: decor up to 4.7 m outside its box), so
        // a tap on it fell through, and a tap on the base (anchor) was taken by a member that refuses TNT. Now, in this order:
        //  1. the nearest DRAWN mesh of any live member on the tap's line (protected and base included, they hide what is behind);
        //  2. nothing drawn there: the collider under the finger, moved onto the look by SitOnLook (U-110), as before;
        //  3. 1-2 gave nothing or a base: the nearest placeable part within 22 pt (SnapPick, same rule on every ring point).
        // m = the member the TNT (or the booster) goes to, null when there is none; touched = the finger was on the building all the
        // same. The point is on a drawn face whenever 1 decided. Bots and PlacePlan do not come through here. No physics change.
        // tools/bench/tapgrid.cs calls this one by reflection.
        bool Aim(Vector2 screen, out Member m, out Vector3 point, out Vector3 normal, out bool touched)
        {
            CollectSeen(screen);
            touched = SeenAt(screen, out m, out point, out normal);
            if (m != null && !m.anchor && !m.dead) return true;   // protected ones too: Place says "Protected!"
            m = null;
            return SnapPick(screen, out m, out point, out normal);
        }

        // step 1 + 2 for one screen point; CollectSeen() must have run for this tap. True = something of the building is there
        // (m can still be null: empty air inside a collider box).
        bool SeenAt(Vector2 screen, out Member m, out Vector3 point, out Vector3 normal)
        {
            m = null; point = Vector3.zero; normal = Vector3.up;
            var ray = cam.ScreenPointToRay(screen);
            float best = 500f; Vector3 bn = Vector3.up; int bi = -1;
            for (int i = 0; i < seenMf.Count; i++)
                if (BoxBefore(seenB[i], ray, best) && RayMesh(seenMf[i], ray, ref best, ref bn)) bi = i;
            if (bi >= 0) { m = seenOwn[bi]; point = ray.GetPoint(best); normal = bn; return true; }
            if (!PickAt(screen, out m, out point, out normal)) return false;
            if (m.dead || (!m.anchor && !m.keep && !SitOnLook(ref m, ref point, ref normal))) m = null;
            return true;
        }

        readonly List<MeshFilter> seenMf = new List<MeshFilter>();
        readonly List<Member> seenOwn = new List<Member>();
        readonly List<Bounds> seenB = new List<Bounds>();

        // U-142: screen-space bounding-box filter (pad covers 22 pt SnapPick rings) so SnapPick misses stay well under 8 ms
        bool BoxNearScreen(Bounds b, Vector2 screen, float padPx)
        {
            Vector3 mn = b.min, mx = b.max;
            float sx0 = float.MaxValue, sx1 = float.MinValue, sy0 = float.MaxValue, sy1 = float.MinValue;
            for (int c = 0; c < 8; c++)
            {
                var p = cam.WorldToScreenPoint(new Vector3((c & 1) != 0 ? mx.x : mn.x, (c & 2) != 0 ? mx.y : mn.y, (c & 4) != 0 ? mx.z : mn.z));
                if (p.z <= 0.01f) return true;
                if (p.x < sx0) sx0 = p.x; if (p.x > sx1) sx1 = p.x;
                if (p.y < sy0) sy0 = p.y; if (p.y > sy1) sy1 = p.y;
            }
            return sx1 >= screen.x - padPx && sx0 <= screen.x + padPx && sy1 >= screen.y - padPx && sy0 <= screen.y + padPx;
        }

        // every drawn mesh of every live member + dead rubble + frags (occluders with owner null, U-142), filtered by screen box
        void CollectSeen(Vector2 screen)
        {
            seenMf.Clear(); seenOwn.Clear(); seenB.Clear();
            float padPx = 22f * UI.Scale + 4f;
            foreach (var q in sim.blocks)
            {
                if (q.go == null || (q.dead && !q.rubble)) continue;
                var own = q.dead ? null : q;
                q.go.GetComponentsInChildren(false, lookTmp);
                foreach (var mf in lookTmp)
                {
                    var mesh = mf.sharedMesh; var mr = mf.GetComponent<MeshRenderer>();
                    if (mesh == null || !mesh.isReadable || mr == null || !mr.enabled) continue;
                    var b = mr.bounds;
                    if (!BoxNearScreen(b, screen, padPx)) continue;
                    seenMf.Add(mf); seenOwn.Add(own); seenB.Add(b);
                }
            }
            foreach (var f in sim.frags)
            {
                if (f.go == null) continue;
                f.go.GetComponentsInChildren(false, lookTmp);
                foreach (var mf in lookTmp)
                {
                    var mesh = mf.sharedMesh; var mr = mf.GetComponent<MeshRenderer>();
                    if (mesh == null || !mesh.isReadable || mr == null || !mr.enabled) continue;
                    var b = mr.bounds;
                    if (!BoxNearScreen(b, screen, padPx)) continue;
                    seenMf.Add(mf); seenOwn.Add(null); seenB.Add(b);
                }
            }
        }

        // slab test: the ray enters the box before distance maxD (or starts inside it). Plain C#: it runs ~2000 x per ray.
        static bool BoxBefore(Bounds b, Ray r, float maxD)
        {
            Vector3 mn = b.min, mx = b.max, o = r.origin, d = r.direction;
            float t0 = 0f, t1 = maxD;
            for (int a = 0; a < 3; a++)
            {
                float dn = d[a], on = o[a], lo = mn[a] - 1e-3f, hi = mx[a] + 1e-3f;
                if (Mathf.Abs(dn) < 1e-9f) { if (on < lo || on > hi) return false; continue; }
                float x = (lo - on) / dn, y = (hi - on) / dn;
                if (x > y) { float z = x; x = y; y = z; }
                if (x > t0) t0 = x;
                if (y < t1) t1 = y;
                if (t0 > t1) return false;
            }
            return true;
        }

        // the game's own collider pick: the first collider under the finger, when it belongs to a member (protected and anchors included)
        bool PickAt(Vector2 screen, out Member m, out Vector3 point, out Vector3 normal)
        {
            m = null; point = Vector3.zero; normal = Vector3.up;
            RaycastHit hit; Member mm;
            if (!Physics.Raycast(cam.ScreenPointToRay(screen), out hit, 500f)) return false;
            var rb = hit.collider.attachedRigidbody;
            if (rb == null || !byGo.TryGetValue(rb.gameObject, out mm)) return false;
            m = mm; point = hit.point; normal = hit.normal;
            return true;
        }

        // U-55 (R9, Khai 17/12 replaces D-blast-TAPEXACT; web feel Q2, src/levels6/patch/v13-feel.js q2Pick): a tap that hits a
        // member is never moved. A miss takes the nearest placeable part (not protected, not an anchor) within 22 pt: the pick is
        // run on rings of 7.5 / 15 / 22 pt round the finger (8 points, then 12), the first ring that finds a part wins, and the
        // point is walked back toward the finger (3 halvings), so the charge sits where a direct tap at most 22 pt away puts it.
        // Thin columns get a 22 pt halo this way. Bots (BotBench) keep their exact taps.
        // U-122: the ring points take what is drawn (SeenAt), not the bare colliders; Aim has run CollectSeen().
        readonly float[] SnapRings = { 7.5f, 15f, 22f };
        bool SnapPick(Vector2 screen, out Member m, out Vector3 point, out Vector3 normal)
        {
            m = null; point = Vector3.zero; normal = Vector3.up;
            float bd = float.MaxValue;
            for (int r = 0; r < SnapRings.Length && m == null; r++)
            {
                float R = SnapRings[r] * UI.Scale; int n = r > 0 ? 12 : 8;
                for (int a = 0; a < n; a++)
                {
                    float an = a / (float)n * 6.2832f + r * 0.26f;
                    var ps = screen + new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * R;
                    Member q; Vector3 qp, qn;
                    if (!SeenAt(ps, out q, out qp, out qn) || !SnapOk(q)) continue;
                    float lo = 0f, hi = 1f; var qs = ps;
                    for (int s = 0; s < 3; s++)
                    {
                        float mid = (lo + hi) * 0.5f; var ms = screen + (ps - screen) * mid;
                        Member t; Vector3 tp, tn;
                        if (SeenAt(ms, out t, out tp, out tn) && SnapOk(t)) { hi = mid; q = t; qp = tp; qn = tn; qs = ms; } else lo = mid;
                    }
                    float d = Vector2.Distance(qs, screen);
                    if (d < bd) { bd = d; m = q; point = qp; normal = qn; }
                }
            }
            return m != null;
        }

        static bool SnapOk(Member q) { return q != null && !q.keep && !q.anchor && !q.dead && q.go != null; }

        // U-110 (Khai 20/12 TestFlight L14 "bom vẫn có quả lơ lửng"): the pick hits the member's BoxCollider (web physics), but
        // what the player sees may be smaller than that box: a dome / curved roof / prism roof / cylinder tank / decor-only
        // member (def.hide). The TNT then sat on the invisible box corner, in the air. Here the tap point is moved onto the
        // member's visible meshes (the web's raycaster hits the drawn mesh too): (a) the first visible face of this member on
        // the line from the camera through the tap; (b) when that line misses the look (tap on the empty box corner), the first
        // visible face from the tap point toward the look's centre. The normal is that face's, turned toward where it was seen
        // from. No visible mesh found: unchanged. Player taps only; bench / bots (PlacePlan, BotBench) keep their exact points.
        // FAIL 08c47617 (L22 shell, test-20261220-1625): a hidden core member that draws nothing itself (g7uShCore: 10 of 12
        // cores have kd = [], the dome is drawn by 2 of them) was left as is -> TNT in the air up to 2.6 m. Such a member now
        // looks at the drawn meshes of its own building (same bid, live, not anchor / keep): (a) camera line as above; (b) from
        // the tap toward the member's own box centre (inside the shell); the TNT goes on the member that draws the face it
        // lands on. Both miss -> the tap was on empty air beside the shape: false, nothing placed (web raycaster hits the mesh).
        readonly Dictionary<Mesh, Vector3[]> lookV = new Dictionary<Mesh, Vector3[]>();
        readonly Dictionary<Mesh, int[]> lookT = new Dictionary<Mesh, int[]>();
        readonly List<MeshFilter> lookMf = new List<MeshFilter>(), lookTmp = new List<MeshFilter>();
        readonly List<Member> lookOwn = new List<Member>();

        bool SitOnLook(ref Member m, ref Vector3 point, ref Vector3 normal)
        {
            if (m == null || m.go == null || cam == null) return true;
            var col = m.go.GetComponent<Collider>();
            float span = col != null ? col.bounds.size.magnitude : 4f;
            Vector3 cp = cam.transform.position, d = point - cp;
            float dist = d.magnitude;
            if (dist < 1e-3f) return true;
            Bounds lb; float t; Vector3 n; int hi;
            bool own = LookBounds(m, out lb);
            if (!own)
            {
                if (!LookBuilding(m)) return true;   // nothing drawn in the whole building: as before
                lb = col != null ? col.bounds : new Bounds(m.P, Vector3.one);
            }
            var r1 = new Ray(cp, d / dist);
            if (LookHit(r1, dist + span, out t, out n, out hi)) { point = r1.GetPoint(t); normal = n; m = lookOwn[hi]; return true; }
            Vector3 toC = lb.center - point; float dc = toC.magnitude;
            if (dc < 1e-3f) return own;
            var r2 = new Ray(point, toC / dc);
            // a hidden core: only up to a little past its own centre (its shell covers it), never a far wall of the building
            if (LookHit(r2, dc + (own ? span : 0.25f * span), out t, out n, out hi)) { point = r2.GetPoint(t); normal = n; m = lookOwn[hi]; return true; }
            return own;
        }

        // adds the member's drawn meshes (enabled renderer, readable mesh) to lookMf / lookOwn; false when it has none
        bool AddLook(Member m, ref Bounds b, ref bool any)
        {
            bool got = false;
            m.go.GetComponentsInChildren(false, lookTmp);
            foreach (var mf in lookTmp)
            {
                var mesh = mf.sharedMesh; var mr = mf.GetComponent<MeshRenderer>();
                if (mesh == null || !mesh.isReadable || mr == null || !mr.enabled) continue;
                lookMf.Add(mf); lookOwn.Add(m); got = true;
                if (!any) { b = mr.bounds; any = true; } else b.Encapsulate(mr.bounds);
            }
            return got;
        }

        // lookMf = the member's own drawn meshes; false when it has none
        bool LookBounds(Member m, out Bounds b)
        {
            b = new Bounds(); bool any = false;
            lookMf.Clear(); lookOwn.Clear();
            return AddLook(m, ref b, ref any);
        }

        // lookMf = the drawn meshes of every live, placeable member of m's building (same bid); false when none draws anything
        bool LookBuilding(Member m)
        {
            lookMf.Clear(); lookOwn.Clear();
            if (string.IsNullOrEmpty(m.d.bid)) return false;
            var b = new Bounds(); bool any = false;
            foreach (var q in sim.blocks)
                if (q != m && q.go != null && !q.dead && !q.anchor && !q.keep && q.d.bid == m.d.bid) AddLook(q, ref b, ref any);
            return any;
        }

        // nearest hit of the world ray on the meshes in lookMf (drawn faces only), within maxD; n = the face normal, facing the ray;
        // bestI = index in lookMf / lookOwn of the mesh hit
        bool LookHit(Ray wr, float maxD, out float best, out Vector3 bestN, out int bestI)
        {
            best = maxD; bestN = Vector3.zero; bestI = -1; bool hit = false;
            for (int mi = 0; mi < lookMf.Count; mi++)
            {
                var mf = lookMf[mi];
                var mr = mf.GetComponent<MeshRenderer>(); float bd;
                if (!mr.bounds.Contains(wr.origin) && (!mr.bounds.IntersectRay(wr, out bd) || bd > best)) continue;
                if (RayMesh(mf, wr, ref best, ref bestN)) { bestI = mi; hit = true; }
            }
            return hit;
        }

        // one mesh against the world ray, front faces only like the toy shader (U-122: the 'prism' roofs of L22 / L25 / L30 are wound
        // inside out, their outer faces are not drawn and a TNT put there hung up to 2.4 m before the roof): true = a face nearer than `best`, which then becomes the new best / bestN
        bool RayMesh(MeshFilter mf, Ray wr, ref float best, ref Vector3 bestN)
        {
            var mesh = mf.sharedMesh; bool hit = false;
            Vector3[] v; int[] tri;
            if (!lookV.TryGetValue(mesh, out v)) { v = mesh.vertices; lookV[mesh] = v; }
            if (!lookT.TryGetValue(mesh, out tri)) { tri = mesh.triangles; lookT[mesh] = tri; }
            var tr = mf.transform;
            // the ray in the mesh's own frame: the map is affine, so the ray parameter t is the same in both frames
            Vector3 o = tr.InverseTransformPoint(wr.origin), dir = tr.InverseTransformPoint(wr.origin + wr.direction) - o;
            for (int k = 0; k + 2 < tri.Length; k += 3)
            {
                Vector3 a = v[tri[k]], e1 = v[tri[k + 1]] - a, e2 = v[tri[k + 2]] - a;
                var pv = Vector3.Cross(dir, e2); float det = Vector3.Dot(e1, pv);
                if (det < 1e-9f) continue;   // edge-on, or turned away from the ray: the GPU culls it (Cull Back), nobody sees it
                float inv = 1f / det; var tv = o - a;
                float u = Vector3.Dot(tv, pv) * inv; if (u < 0f || u > 1f) continue;
                var qv = Vector3.Cross(tv, e1);
                float w = Vector3.Dot(dir, qv) * inv; if (w < 0f || u + w > 1f) continue;
                float tt = Vector3.Dot(e2, qv) * inv;
                if (tt < 1e-4f || tt >= best) continue;
                // a normal goes to world by the inverse transpose (non-uniform scale: the member box mesh is scaled by h x 2)
                var nw = tr.worldToLocalMatrix.transpose.MultiplyVector(Vector3.Cross(e1, e2));
                if (nw.sqrMagnitude < 1e-12f) continue;
                nw.Normalize();
                if (Vector3.Dot(nw, wr.direction) > 0f) nw = -nw;
                best = tt; bestN = nw; hit = true;
            }
            return hit;
        }

        // BENCH: the web level's own solution on the same members (unity/BENCH.md)
        void PlacePlan()
        {
            if (phase != Phase.Plan || wave != 1 || charges.Count > 0) return;
            EndTutor(); lesson1 = false; LessonSwipeOff(); if (moment != null) EndMoment(false); forceKey = null;   // bench: no forced booster use (web: never in the harness)
            AgainQuit();   // U-310: nor the L2 "blast again" lesson (not set in the save)
            stock = Mathf.Max(stock, L.plan.Count);
            foreach (var kv in L.plan)
            {
                if (kv.Key < 0 || kv.Key >= sim.blocks.Count) continue;
                var m = sim.blocks[kv.Key]; var n = kv.Value - m.P; n.y = 0;
                Place(m, kv.Value, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward);
            }
            Hud.I.ShowBlast(true, true);
            UI.Toast("Web plan placed (" + L.plan.Count + " TNT). BLAST!");
        }

        // ------------------------------------------------------------------ debug overlay (development builds; F1)
        void OnGUI()
        {
            if (!showDebug || sim == null || L == null) return;
            float s = Mathf.Max(1f, Screen.height / 852f);
            var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12 * s) }; st.normal.textColor = Color.black;
            var r = new Rect(8 * s, Screen.height * 0.22f, 240 * s, 112 * s);
            GUI.color = new Color(1, 1, 1, 0.75f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(new Rect(r.x + 6 * s, r.y + 4 * s, r.width, r.height),
                "fps " + fps.ToString("0") + "  (" + (1000f / Mathf.Max(1f, fps)).ToString("0.0") + " ms)\n" +
                "bodies " + sim.BodyCount() + "  frags " + sim.frags.Count + "\n" +
                "bonds " + sim.alivBonds + " / " + sim.links.Count + "  [" + bondMode + ", J]\n" +
                "physics " + sim.stepMsAvg.ToString("0.00") + " ms/step, " + sim.stepsThisFrame + " steps this frame\n" +
                "phase " + phase + "  wave " + wave + "  " + Mathf.FloorToInt(pct * 100) + "%\n" + L.webResult + "  [P plan]", st);
        }
    }

    // U-23b: a clear full-screen layer that takes every tap (and drag) while a forced use is up; reports where a tap landed
    public class TapCatch : MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler
    {
        public System.Action<Vector2> onTap;
        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData e) { if (onTap != null) onTap(e.position); }
    }
}
