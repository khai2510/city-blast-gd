// The level's one camera, ported from the web (src/main/frame.js CAM-ALL + v14-monument.js + v13-feel.js; spec in
// unity/PORT-NOTES.md §Camera). Levels 1-5 take the CAM-ALL path:
//   FOV 34; pivot = the pad centre or the counting members' x/z centre (whichever needs the shorter distance);
//   opening: start square to the level's face, zoom 1.22 x zOpen -> zOpen in 1 s (ease-out cubic) while turning -45 deg
//   (Unity left-handed Z-mirrored = web +45 deg, camera in web +X/+Z quadrant) in 0.6 s (ease-in-out cubic);
//   distance = the lot fits (16 px side margins, 0.9 of the play height) on every turn sample,
//   then x0.8 but never past the 0.97 guard on the final 45-degree yaws; a lens shift centres the pivot / the lot in the play area.
//   swipe = a quarter turn (snap if |dx| > 40 px), pinch / wheel = zoom (damped 0.14 s), vertical drag = pan,
//   zooming in levels the pitch (0.36 + 0.17 x min(close, closeO) - 0.17 x tiltK), never closer than the clearance distance.
//   Dynamic fog shifts with camera distance D so wide lots (L2-L5) stay crisp; fuse pushes in 0.97x;
//   BLAST keeps the pose; shake (trauma), kick, TIMBER roll + held yaw drift (-0.12 rad) + live dolly (0.82-1.15x).
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class CameraRig : MonoBehaviour
    {
        public Camera cam;
        public float topInsetPx, botInsetPx;   // HUD bands (screen px) above / below the play area
        public bool reduceMotion;

        // pose
        float baseYaw, yaw, yawVel, pitch = 0.36f, pitchVel;
        float dist = 30f, camDist = 30f, camDistVel, zoomK = 1f, zoomT = 1f, zoomVel, zOpen = 1f, zMin = 0.3f, zMax = 2.5f;
        float focusY, camFocusY, focusVel, panT, pan, panVel, tiltK, tiltVel;
        Vector3 pivot, padPivot, heroXZ;
        Bounds lotBounds;
        float lotRadius, heroTop, buildingH, finalYawSaved;
        int lastScreenW, lastScreenH;
        Vector2 shift, shiftT, shiftVel;   // lens shift in px
        // opening
        float openT = 99f, turnT = 99f, turnFrom, zFrom;
        bool opening;
        // gestures
        float dragYaw0; Vector2 dragStart; bool dragH, dragV; float pan0; float pinchZ0, pinchD0;
        // feel (Q3 collapse camera + dynamic fog + U-34/U-75 smooth blast shake)
        float trauma, kickT, kickPx, boomRollT, boomRollAmp, boomRollCur, boomRollVel, rollT, roll, timberT = -1f;
        int boomSign = 1;
        bool timberActive, timberReturning, prevCollapse, fuseFallback;
        float timberBackT, timberYaw, timberYaw0, dollyK = 1f, dollyT = 1f, dolly0 = 1f, dollyVel, timberScanT;
        float fuseK = 1f, fuseVel;
        float fogBaseStart = 95f, fogBaseEnd = 260f, fogWrittenStart = -1f, fogWrittenEnd = -1f;
        Sim simRef;
        Game gameRef;
        public bool collapseMode;   // boom / settle: focus follows what still stands
        public float standingH;

        // LevelData mirrors z -> -z and negates L.yawDeg, so Unity yaw = -webYaw.
        // Web turns +PI/4 (camera into +X/+Z); in Unity that is -PI/4 (camera into +X/-Z = web +X/+Z).
        const float FOV = 34f, PITCH = 0.36f, TILT = 0.17f, TURN = -Mathf.PI / 4f, TURN_DUR = 0.6f, ZOOM_DUR = 1f;
        const float TIMBER_YAW = -0.12f, TIMBER_YAW_T = 1.2f, TIMBER_BACK_T = 0.6f;
        const float FUSE_K = 0.97f, DOLLY_FILL_W = 0.70f, DOLLY_FILL_H = 0.95f, DOLLY_MIN = 0.85f, DOLLY_MAX = 1.12f;
        const float DOLLY_MARGIN = 6f, DOLLY_SCAN_DT = 0.14f;
        float ViewW { get { return cam != null && cam.pixelWidth > 10 ? cam.pixelWidth : Screen.width; } }
        float ViewH { get { return cam != null && cam.pixelHeight > 10 ? cam.pixelHeight : Screen.height; } }
        float cssK { get { return Mathf.Max(0.5f, ViewH / 852f); } }   // web layouts are in CSS px of a 393 x 852 phone

        readonly List<Bounds> boxes = new List<Bounds>();

        public void Setup(Camera c) { cam = c; cam.fieldOfView = FOV; cam.farClipPlane = 600f; }

        // ------------------------------------------------------------------ framing
        public void Frame(Sim sim, bool animate)
        {
            simRef = sim;
            gameRef = sim != null ? sim.GetComponent<Game>() : null;
            var L = sim.L;
            boxes.Clear();
            var all = new Bounds(); bool has = false;
            foreach (var m in sim.blocks)
            {
                if (m.anchor || m.keep || m.prop) continue;
                var bb = new Bounds(m.spawn, m.half * 2f);
                if (m.go != null)
                {
                    var rends = m.go.GetComponentsInChildren<Renderer>();
                    for (int r = 0; r < rends.Length; r++)
                        if (rends[r] != null && rends[r].enabled) bb.Encapsulate(rends[r].bounds);
                }
                boxes.Add(bb);
                if (!has) { all = bb; has = true; } else all.Encapsulate(bb);
            }
            if (!has) { all = new Bounds(new Vector3(L.padX, 5, L.padZ), Vector3.one * 10); boxes.Add(all); }
            lotBounds = all;
            lotRadius = new Vector2(all.extents.x, all.extents.z).magnitude;
            heroTop = all.max.y; buildingH = sim.buildingH; heroXZ = new Vector3(all.center.x, 0, all.center.z);
            focusY = all.max.y * 0.44f;
            float face = Mathf.Round(L.yawDeg * Mathf.Deg2Rad / (Mathf.PI / 2)) * (Mathf.PI / 2);
            float finalYaw = face + TURN;
            finalYawSaved = finalYaw;
            // pivot: the pad centre, or the lot's x/z centre if that frames closer (web FIX-1237)
            padPivot = new Vector3(L.padX, 0, L.padZ);
            dist = SolvePivotAndDist(finalYaw);
            camDist = dist; camDistVel = 0f;
            zOpen = 1f; zoomT = zoomK = 1f;
            lastScreenW = Mathf.RoundToInt(ViewW); lastScreenH = Mathf.RoundToInt(ViewH);
            zMax = Mathf.Max(1.25f, 2.0f);
            panT = pan = 0; tiltK = 0; trauma = 0; kickT = 0; boomRollT = 0; boomRollAmp = 0; boomRollCur = 0; boomRollVel = 0; roll = 0; rollT = 0;
            timberT = -1f; timberActive = false; timberReturning = false; timberBackT = 0f;
            timberYaw = 0f; timberYaw0 = 0f; dollyK = dollyT = dolly0 = 1f; dollyVel = 0f; timberScanT = 0f;
            fuseK = 1f; fuseVel = 0f; prevCollapse = false; fuseFallback = false;
            standingH = buildingH;   // U-75: prevent 5m vertical camera whiplash during Count before Boom updates standingH
            camFocusY = focusY;
            pitch = PITCH; collapseMode = false;
            // U-75: keep per-level shadow distance & near clip fixed so shadows never pop off/on or shimmer during dolly/shake (covers L1-L5 including L5 D~210m)
            QualitySettings.shadowDistance = Mathf.Clamp(Mathf.Max(220f, dist * 1.40f + lotRadius + 60f), 180f, 360f);
            QualitySettings.shadowCascade2Split = 0.25f;
            if (cam != null) cam.nearClipPlane = Mathf.Clamp(dist * 0.03f, 0.8f, 5.0f);
            if (animate && !reduceMotion)
            {
                opening = true; openT = 0; turnT = 0; turnFrom = face; zFrom = 1.22f; zoomK = zoomT = zFrom;
                baseYaw = yaw = face;
            }
            else { opening = false; openT = turnT = 99f; baseYaw = yaw = finalYaw; }
            yawVel = 0;
            ComputeZMin();
            Apply(true);
        }

        // Shared framing distance solver for both Frame() and LateUpdate() resize (web CAM-NEAR: x0.8, 0.97 guard on 45-deg yaws)
        float SolvePivotAndDist(float finalYaw)
        {
            float dPad = FitAll(padPivot, finalYaw), dBox = FitAll(heroXZ, finalYaw);
            pivot = dBox < dPad ? heroXZ : padPivot;
            float D = Mathf.Min(dPad, dBox);
            float DE = 0f;
            for (int k = 0; k < 4; k++) DE = Mathf.Max(DE, Fit(pivot, finalYaw + k * Mathf.PI / 2f, PITCH, 0.97f));
            return Mathf.Max(D * 0.8f, DE);
        }

        float FitAll(Vector3 piv, float finalYaw)
        {
            float d = 0;
            for (int face = 0; face < 4; face++)
                for (int s = 0; s < 4; s++)
                    d = Mathf.Max(d, Fit(piv, finalYaw + face * Mathf.PI / 2 - TURN * (s / 3f), PITCH, 0.9f));
            return d;
        }

        // the distance at which the lot fits the play area from this yaw / pitch (lens shift centres it; strict 5-95% x, 10-90% y viewport bounds)
        float Fit(Vector3 piv, float yw, float pt, float hFrac)
        {
            float VH = ViewH, VW = ViewW, f = (VH / 2f) / Mathf.Tan(FOV * Mathf.Deg2Rad / 2f);
            float playH = Mathf.Max(100f, VH - topInsetPx - botInsetPx);
            float playMid = (botInsetPx + (VH - topInsetPx)) * 0.5f - VH * 0.5f;
            float halfW = Mathf.Min(VW * 0.435f, VW * 0.5f - 16f * cssK);
            float minSy = (0.12f - 0.5f) * VH - playMid;
            float maxSy = (0.88f - 0.5f) * VH - playMid;
            float lo = 4f, hi = 800f;
            for (int it = 0; it < 24; it++)
            {
                float D = (lo + hi) / 2f;
                if (Fits(piv, yw, pt, D, f, halfW, minSy, maxSy, playH * hFrac)) hi = D; else lo = D;
            }
            return hi;
        }

        bool Fits(Vector3 piv, float yw, float pt, float D, float f, float halfW, float minSy, float maxSy, float maxH)
        {
            var rot = Quaternion.Euler(pt * Mathf.Rad2Deg, yw * Mathf.Rad2Deg, 0);
            var target = new Vector3(piv.x, focusY, piv.z);
            var pos = target + rot * new Vector3(0, 0, -D);
            var inv = Quaternion.Inverse(rot);
            float ymin = 1e9f, ymax = -1e9f;
            foreach (var b in boxes)
                for (int c = 0; c < 8; c++)
                {
                    var p = new Vector3((c & 1) != 0 ? b.max.x : b.min.x, (c & 2) != 0 ? b.max.y : b.min.y, (c & 4) != 0 ? b.max.z : b.min.z);
                    var q = inv * (p - pos);
                    if (q.z < 0.5f) return false;
                    float sx = f * q.x / q.z, sy = f * q.y / q.z;
                    if (Mathf.Abs(sx) > halfW) return false;
                    if (sy < minSy || sy > maxSy) return false;
                    ymin = Mathf.Min(ymin, sy); ymax = Mathf.Max(ymax, sy);
                }
            return ymax - ymin <= maxH;
        }

        // never inside a building: march out from the lot centre along the view ray; the last blocked distance + 1 m (min 8)
        void ComputeZMin()
        {
            var rot = Quaternion.Euler((PITCH - TILT) * Mathf.Rad2Deg, (baseYaw) * Mathf.Rad2Deg, 0);
            var c = new Vector3(heroXZ.x, focusY, heroXZ.z);
            float last = 0;
            for (float D = 6f; D <= 110f; D += 1f)
            {
                var p = c + rot * new Vector3(0, 0, -D);
                foreach (var b in boxes)
                {
                    var g = b; g.Expand(6f);   // grown by 3 m each side
                    if (p.y < b.max.y + 3f && g.Contains(p)) { last = D; break; }
                }
            }
            float clearD = Mathf.Max(8f, last + 1f);
            zMin = Mathf.Clamp(clearD / Mathf.Max(1f, dist), 0.2f, 1f);
        }

        // ------------------------------------------------------------------ gestures (screen px)
        public bool Opening { get { return opening; } }

        public void TouchDuringOpening()
        {
            if (!opening) return;
            openT = Mathf.Max(openT, ZOOM_DUR); zoomT = zOpen;
            if (turnT < TURN_DUR) turnT = Mathf.Max(turnT, TURN_DUR - 0.2f);   // the rest of the turn in 0.2 s
        }

        public void DragBegin(Vector2 p) { dragStart = p; dragYaw0 = baseYaw; dragH = dragV = false; pan0 = panT; }

        public void DragMove(Vector2 p)
        {
            if (opening) return;
            var d = (p - dragStart) / cssK;
            if (!dragH && !dragV && d.magnitude > 10f) { if (Mathf.Abs(d.y) > 1.15f * Mathf.Abs(d.x)) dragV = true; else if (Mathf.Abs(d.x) > 6f) dragH = true; }
            if (dragH) baseYaw = dragYaw0 - Mathf.Clamp(-d.x * 0.006f, -Mathf.PI / 2, Mathf.PI / 2);
            if (dragV)
            {
                float visH = 2f * dist * zoomK * Mathf.Tan(FOV * Mathf.Deg2Rad / 2f);
                panT = pan0 - d.y * cssK * (visH / ViewH);
                float top = heroTop, v = visH, fy = focusY;
                float low = Mathf.Max(2f, Mathf.Min(fy, Mathf.Min(0.15f * top, 0.25f * v))), high = Mathf.Min(top, Mathf.Max(fy, Mathf.Max(0.9f * top, top - 0.25f * v)));
                panT = Mathf.Clamp(panT, low - fy, high - fy);
            }
        }

        public void DragEnd(Vector2 p)
        {
            if (dragH)
            {
                float dx = (p.x - dragStart.x) / cssK;
                baseYaw = Mathf.Abs(dx) > 40f ? dragYaw0 + Mathf.Sign(dx) * Mathf.PI / 2 : dragYaw0;
                ComputeZMin();
            }
            dragH = dragV = false;
        }

        public void PinchBegin(float d) { pinchD0 = Mathf.Max(1f, d); pinchZ0 = zoomT; }
        public void Pinch(float d) { if (opening) return; zoomT = Mathf.Clamp(pinchZ0 * pinchD0 / Mathf.Max(1f, d), zMin, zMax); }
        public void Wheel(float notches) { if (opening) return; zoomT = Mathf.Clamp(zoomT * Mathf.Exp(Mathf.Clamp(-notches * 100f, -200f, 200f) * 0.0015f), zMin, zMax); }

        public void ResetFraming() { zoomT = zOpen; panT = 0; baseYaw = Mathf.Round((baseYaw - TURN) / (Mathf.PI / 2)) * (Mathf.PI / 2) + TURN; }

        // ------------------------------------------------------------------ feel hooks
        public void Boom(float scale, int waveN)
        {
            fuseFallback = false;
            if (reduceMotion) return;
            float wn = Mathf.Sqrt(Mathf.Max(1, waveN));
            trauma = Mathf.Min(0.85f, trauma + 0.36f * scale / wn);
            kickPx = Mathf.Max(kickT > 0 ? kickPx * kickT / 0.22f : 0, 6.0f * scale / wn); kickT = 0.22f;
            boomSign = -boomSign;
            boomRollAmp = Mathf.Min(0.42f, 0.38f * scale / wn) * boomSign;
            boomRollT = 0.24f;
        }
        public void SmallBoom(float add)
        {
            if (reduceMotion) return;
            trauma = Mathf.Min(0.85f, trauma + add * 0.75f);
            if (add >= 0.08f) { kickPx = Mathf.Max(kickPx, Mathf.Min(3.2f, add * 16f)); kickT = Mathf.Max(kickT, 0.14f); }
        }
        public void Timber(float dur)
        {
            timberActive = true; timberReturning = false; timberT = 0f; timberBackT = 0f;
            dollyT = dollyK; timberScanT = 0f;
            rollT = dur;
        }

        // ------------------------------------------------------------------ per frame
        void LateUpdate()
        {
            int vw = Mathf.RoundToInt(ViewW), vh = Mathf.RoundToInt(ViewH);
            if (boxes.Count > 0 && (vw != lastScreenW || vh != lastScreenH) && vw > 10 && vh > 10)
            {
                lastScreenW = vw; lastScreenH = vh;
                if (Hud.I != null) { topInsetPx = Hud.I.TopInsetCss * UI.Scale; botInsetPx = Hud.I.BotInsetCss * UI.Scale; }
                dist = SolvePivotAndDist(finalYawSaved);
                camDist = dist * dollyK * fuseK; camDistVel = 0f;
                ComputeZMin();
            }
            Apply(false);
        }

        static float EaseOutCubic(float t) { return 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f); }
        static float EaseInOutCubic(float t) { t = Mathf.Clamp01(t); return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f; }

        void UpdateFog(float D)
        {
            if (!RenderSettings.fog) return;
            if (fogWrittenStart >= 0f &&
                (Mathf.Abs(RenderSettings.fogStartDistance - fogWrittenStart) > 0.05f ||
                 Mathf.Abs(RenderSettings.fogEndDistance - fogWrittenEnd) > 0.05f))
            {
                fogBaseStart = RenderSettings.fogStartDistance;
                fogBaseEnd = RenderSettings.fogEndDistance;
            }
            else if (fogWrittenStart < 0f && RenderSettings.fogEndDistance > RenderSettings.fogStartDistance + 10f && RenderSettings.fogStartDistance > 1f)
            {
                fogBaseStart = RenderSettings.fogStartDistance;
                fogBaseEnd = RenderSettings.fogEndDistance;
            }
            float span = Mathf.Max(60f, fogBaseEnd - fogBaseStart);
            float start = Mathf.Max(fogBaseStart, D + lotRadius + 30f);
            float end = start + span;
            fogWrittenStart = RenderSettings.fogStartDistance = start;
            fogWrittenEnd = RenderSettings.fogEndDistance = end;
            if (cam != null) cam.farClipPlane = Mathf.Max(600f, end + 100f);
        }

        // Web Q3 q3Dolly(): live bounding box of falling blocks + fragments (clamped to lotBounds +/- 14 m so far flyers never yank camera)
        float ComputeTimberDolly()
        {
            if (simRef == null || ViewW <= 10 || ViewH <= 10) return 1f;
            float minX = 1e9f, maxX = -1e9f, minZ = 1e9f, maxZ = -1e9f, maxY = 1f;
            float cx0 = lotBounds.min.x - DOLLY_MARGIN, cx1 = lotBounds.max.x + DOLLY_MARGIN;
            float cz0 = lotBounds.min.z - DOLLY_MARGIN, cz1 = lotBounds.max.z + DOLLY_MARGIN;
            float cy1 = lotBounds.max.y + 4f;
            int n = 0;
            for (int i = 0; i < simRef.blocks.Count; i++)
            {
                var o = simRef.blocks[i];
                if (o == null || o.anchor || o.keep || o.prop || o.rb == null || (o.dead && !o.rubble)) continue;
                var p = o.P;
                float r = Mathf.Max(o.half.x, o.half.z);
                float x = Mathf.Clamp(p.x, cx0, cx1);
                float z = Mathf.Clamp(p.z, cz0, cz1);
                if (x - r < minX) minX = x - r; if (x + r > maxX) maxX = x + r;
                if (z - r < minZ) minZ = z - r; if (z + r > maxZ) maxZ = z + r;
                float y = Mathf.Min(p.y + r, cy1);
                if (y > maxY) maxY = y;
                n++;
            }
            for (int i = 0; i < simRef.frags.Count; i++)
            {
                var o = simRef.frags[i];
                if (o == null || o.keep || o.prop || o.rb == null) continue;
                var p = o.P;
                float x = Mathf.Clamp(p.x, cx0, cx1);
                float z = Mathf.Clamp(p.z, cz0, cz1);
                if (x - 0.5f < minX) minX = x - 0.5f; if (x + 0.5f > maxX) maxX = x + 0.5f;
                if (z - 0.5f < minZ) minZ = z - 0.5f; if (z + 0.5f > maxZ) maxZ = z + 0.5f;
                float y = Mathf.Min(p.y + 0.5f, cy1);
                if (y > maxY) maxY = y;
                n++;
            }
            if (n == 0) return 1f;
            float VH = ViewH, VW = ViewW;
            float f = (VH * 0.5f) / Mathf.Tan(FOV * Mathf.Deg2Rad * 0.5f);
            var rot = Quaternion.Euler(pitch * Mathf.Rad2Deg, (baseYaw + timberYaw) * Mathf.Rad2Deg, 0f);
            var look = new Vector3(pivot.x, camFocusY, pivot.z);
            var pos = look + rot * new Vector3(0f, 0f, -dist);
            var inv = Quaternion.Inverse(rot);
            float xmin = 1e9f, xmax = -1e9f, ymin = 1e9f, ymax = -1e9f;
            for (int c = 0; c < 8; c++)
            {
                var corner = new Vector3((c & 1) != 0 ? maxX : minX, (c & 2) != 0 ? maxY : 0f, (c & 4) != 0 ? maxZ : minZ);
                var q = inv * (corner - pos);
                if (q.z < 0.5f) return DOLLY_MAX;
                float sx = f * q.x / q.z, sy = f * q.y / q.z;
                if (sx < xmin) xmin = sx; if (sx > xmax) xmax = sx;
                if (sy < ymin) ymin = sy; if (sy > ymax) ymax = sy;
            }
            float eW = (xmax - xmin) / VW;
            float eH = (ymax - ymin) / VH;
            float usable = Mathf.Max(0.3f, 1f - (topInsetPx + botInsetPx) / VH);
            return Mathf.Clamp(Mathf.Max(eW / DOLLY_FILL_W, eH / (usable * DOLLY_FILL_H)), DOLLY_MIN, DOLLY_MAX);
        }

        void Apply(bool snap)
        {
            if (cam == null) return;
            float udt = snap ? 0f : Mathf.Min(0.1f, Time.unscaledDeltaTime);
            // track fuse countdown fallback when gameRef is unavailable
            if (!prevCollapse && collapseMode) fuseFallback = true;
            else if (prevCollapse && !collapseMode) fuseFallback = false;
            prevCollapse = collapseMode;

            bool hasGame = gameRef != null;
            bool inCount = hasGame ? gameRef.phase == Game.Phase.Count : fuseFallback;
            bool falling = hasGame ? (gameRef.phase == Game.Phase.Boom || gameRef.phase == Game.Phase.Settle) : collapseMode;

            // opening
            if (opening)
            {
                openT += udt; turnT += udt;
                zoomT = zoomK = Mathf.Lerp(zFrom, zOpen, EaseOutCubic(openT / ZOOM_DUR));
                baseYaw = yaw = turnFrom + TURN * EaseInOutCubic(turnT / TURN_DUR);
                if (openT >= ZOOM_DUR && turnT >= TURN_DUR) { opening = false; ComputeZMin(); }
            }
            else if (udt > 0f)
            {
                zoomK = Mathf.SmoothDamp(zoomK, zoomT, ref zoomVel, 0.14f, Mathf.Infinity, udt);
                float lim = zMin;
                if (zoomK < lim) zoomK = zoomK + (lim - zoomK) * Mathf.Min(1f, udt / 0.12f);   // clearance ease (perf P3)
                if (zoomT < lim) zoomT = lim;
                yaw = Mathf.SmoothDamp(yaw, baseYaw, ref yawVel, 0.5f / 3f, Mathf.Infinity, udt);
            }

            // Q3 TIMBER: hold -0.12 rad yaw (= web +0.12 rad) and dolly (0.82-1.15x) throughout fall; ease back in 0.6 s after wave ends
            if (timberActive && udt > 0f)
            {
                if (!timberReturning && !falling)
                {
                    timberReturning = true; timberBackT = 0f; timberYaw0 = timberYaw; dolly0 = dollyK;
                }
                if (!timberReturning)
                {
                    timberT += udt;
                    timberYaw = reduceMotion ? 0f : TIMBER_YAW * EaseInOutCubic(timberT / TIMBER_YAW_T);
                    if (!reduceMotion)
                    {
                        timberScanT -= udt;
                        if (timberScanT <= 0f) { timberScanT = DOLLY_SCAN_DT; dollyT = ComputeTimberDolly(); }
                        dollyK = Mathf.SmoothDamp(dollyK, dollyT, ref dollyVel, 0.3f, Mathf.Infinity, udt);
                    }
                    else { dollyK = dollyT = 1f; dollyVel = 0f; }
                }
                else
                {
                    timberBackT += udt;
                    float kb = Mathf.Clamp01(timberBackT / TIMBER_BACK_T);
                    float e = 1f - EaseInOutCubic(kb);
                    timberYaw = timberYaw0 * e;
                    dollyK = 1f + (dolly0 - 1f) * e;
                    if (kb >= 1f)
                    {
                        timberActive = false; timberReturning = false; timberT = -1f;
                        timberYaw = 0f; dollyK = dollyT = 1f; dollyVel = 0f;
                    }
                }
            }
            // Q3 fuse push-in: 0.97x during Count (damped 0.2 s)
            float fuseTarget = (inCount && !reduceMotion) ? FUSE_K : 1f;
            if (snap) { fuseK = fuseTarget; fuseVel = 0f; }
            else if (udt > 0f) fuseK = Mathf.SmoothDamp(fuseK, fuseTarget, ref fuseVel, 0.2f, Mathf.Infinity, udt);

            rollT -= udt;
            if (boomRollT > 0f) boomRollT = Mathf.Max(0f, boomRollT - udt);
            float bRollTarget = (boomRollT > 0f && !reduceMotion) ? boomRollAmp * (boomRollT / 0.24f) * (boomRollT / 0.24f) : 0f;
            if (snap) { boomRollCur = 0f; boomRollVel = 0f; roll = 0f; }
            else if (udt > 0f)
            {
                boomRollCur = Mathf.SmoothDamp(boomRollCur, bRollTarget, ref boomRollVel, 0.06f, Mathf.Infinity, udt);
                roll = Mathf.Lerp(roll, rollT > 0 && !reduceMotion ? 1.2f : 0f, 1f - Mathf.Exp(-udt / 0.25f * 3f));
            }
            // tilt with zoom
            float close = Mathf.Clamp01((1f - zoomK) / 0.45f), closeO = Mathf.Clamp01((1f - zOpen) / 0.45f);
            if (udt > 0f) tiltK = Mathf.SmoothDamp(tiltK, close, ref tiltVel, 0.3f / 3f, Mathf.Infinity, udt);
            float pt = PITCH + TILT * Mathf.Min(close, closeO) - TILT * tiltK;
            if (snap) pitch = pt;
            else if (udt > 0f) pitch = Mathf.SmoothDamp(pitch, pt, ref pitchVel, 0.1f, Mathf.Infinity, udt);
            // focus height: planning/count = lot mid height (+ pan); collapse (falling only) = smoothly follow what still stands (U-75)
            if (udt > 0f) pan = Mathf.SmoothDamp(pan, collapseMode ? 0 : panT, ref panVel, 0.25f / 3f, Mathf.Infinity, udt);
            float effStandingH = standingH > 0.01f ? standingH : buildingH;
            float fy = (collapseMode && falling) ? Mathf.Max(0.3f * buildingH, Mathf.Max(0.5f * effStandingH, 3f)) : focusY + pan;
            if (snap) camFocusY = fy;
            else if (udt > 0f) camFocusY = Mathf.SmoothDamp(camFocusY, fy, ref focusVel, 0.83f / 3f, Mathf.Infinity, udt);
            var look = Vector3.Lerp(new Vector3(pivot.x, 0, pivot.z), heroXZ, tiltK);
            look.y = camFocusY;
            float dTarget = dist * dollyK * fuseK;
            if (snap || opening) { camDist = dTarget; camDistVel = 0f; }
            else if (udt > 0f)
            {
                float tD = timberActive ? 0.36f : (inCount ? 0.18f : 0.67f);
                camDist = Mathf.SmoothDamp(camDist, dTarget, ref camDistVel, tD, Mathf.Infinity, udt);
            }
            float D = camDist * zoomK;
            var rot = Quaternion.Euler(pitch * Mathf.Rad2Deg, (yaw + timberYaw) * Mathf.Rad2Deg, roll + boomRollCur);
            cam.transform.SetPositionAndRotation(look + rot * new Vector3(0, 0, -D), rot);
            UpdateFog(D);
            // lens shift: the pivot at the horizontal centre, the lot's centre at the middle of the play area
            float playMid = (botInsetPx + (ViewH - topInsetPx)) / 2f - ViewH / 2f;   // px from screen centre, + up
            shiftT = new Vector2(0, playMid);
            if (snap) shift = shiftT;
            else if (udt > 0f) shift = Vector2.SmoothDamp(shift, shiftT, ref shiftVel, 0.25f / 3f, Mathf.Infinity, udt);
            // U-75: smooth low-frequency seismic rumble (zero 11Hz frame-aliasing jitter) + smooth kick envelope
            Vector2 sh = Vector2.zero;
            if (trauma > 0 || kickT > 0)
            {
                float t = Time.unscaledTime, pxPerM = ViewH / (2f * D * Mathf.Tan(FOV * Mathf.Deg2Rad / 2f));
                float amp = Mathf.Min(12f * cssK, trauma * trauma * 0.22f * pxPerM);
                float sx = 0.50f * Mathf.Sin(17f * t + 0.4f) + 0.32f * Mathf.Sin(29f * t) + 0.18f * Mathf.Sin(37f * t + 1.3f);
                float sy = 0.48f * Mathf.Sin(21f * t + 1.1f) + 0.34f * Mathf.Sin(31f * t + 0.7f) + 0.18f * Mathf.Sin(41f * t + 2.1f);
                sh = new Vector2(sx, sy) * amp;
                if (kickT > 0)
                {
                    float kn = Mathf.Clamp01(kickT / 0.22f);
                    float env = Mathf.Sin(kn * Mathf.PI) * kn;
                    float k = kickPx * cssK * env;
                    sh += new Vector2(Mathf.Sin(27f * t) * 0.55f, -0.45f + Mathf.Cos(33f * t) * 0.35f) * k;
                    kickT -= udt;
                }
                float maxSh = 14f * cssK;
                if (sh.sqrMagnitude > maxSh * maxSh) sh = sh.normalized * maxSh;
                trauma = Mathf.Max(0, trauma - 2.8f * udt);
            }
            if (reduceMotion) sh = Vector2.zero;
            ApplyShift(shift + sh);
        }

        void ApplyShift(Vector2 px)
        {
            cam.ResetProjectionMatrix();
            var P = cam.projectionMatrix;
            P.m02 = -2f * px.x / ViewW;    // positive px moves the image right / up
            P.m12 = -2f * px.y / ViewH;
            cam.projectionMatrix = P;
        }
    }
}
