// The level's one camera (U-87: preset level framing + strictly player-driven orbit/pan/zoom; zero automatic gameplay motion).
//   FOV 34; pivot = the pad centre or the counting members' x/z centre (whichever needs the shorter distance);
//   Frame() snaps cleanly to the level's 45-deg pose (Unity -PI/4 = web +PI/4, camera in web +X/+Z quadrant) inside 5-95% x, 10-90% y;
//   swipe = a quarter turn (snap if |dx| > 40 px), pinch / wheel = zoom (damped 0.14 s), vertical drag = pan,
//   zooming in levels the pitch (0.36 + 0.17 x min(close, closeO) - 0.17 x tiltK), never closer than the clearance distance.
//   Dynamic fog shifts with camera distance D so wide lots stay crisp (U-54).
//   During placing / countdown / blast / collapse / between waves: camera position & rotation stay completely stationary unless dragged by the player;
//   blasts only apply a brief, light lens-shift screen rumble (trauma) that decays back to zero without shifting camera angle or position.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class CameraRig : MonoBehaviour
    {
        public Camera cam;
        public float topInsetPx, botInsetPx;   // HUD bands (screen px) above / below the play area
        public bool reduceMotion;

        // pose (strictly preset by Frame() and modified only by player gestures)
        float baseYaw, yaw, yawVel, pitch = 0.36f, pitchVel;
        float dist = 30f, zoomK = 1f, zoomT = 1f, zoomVel, zOpen = 1f, zMin = 0.3f, zMax = 2.5f;
        float focusY, camFocusY, focusVel, panT, pan, panVel, tiltK, tiltVel;
        Vector3 pivot, padPivot, boxXZ, diagXZ, heroXZ;
        float lotRadius, heroTop, finalYawSaved;
        int lastScreenW, lastScreenH, lastChipMask = -1;
        float lastTopInsetPx = -1f, lastBotInsetPx = -1f;
        Vector2 shift, shiftT, shiftVel;   // lens shift in px
        // gestures
        float dragYaw0; Vector2 dragStart, dragPrevPos; float dragPrevT, dragVelX; bool dragH, dragV; float pan0; float pinchZ0, pinchD0;
        // light blast screen-rumble (projection shift only; never changes transform pose) + dynamic fog
        float trauma;
        float fogBaseStart = 95f, fogBaseEnd = 260f, fogWrittenStart = -1f, fogWrittenEnd = -1f;
        // kept for public API compatibility with Game.cs (U-87: no automatic collapse camera motion)
        public bool collapseMode;
        public float standingH;

        // LevelData mirrors z -> -z and negates L.yawDeg, so Unity yaw = -webYaw.
        // Web turns +PI/4 (camera into +X/+Z); in Unity that is -PI/4 (camera into +X/-Z = web +X/+Z).
        const float FOV = 34f, PITCH = 0.36f, TILT = 0.17f, TURN = -Mathf.PI / 4f;
        float ViewW { get { return cam != null && cam.pixelWidth > 10 ? cam.pixelWidth : Screen.width; } }
        float ViewH { get { return cam != null && cam.pixelHeight > 10 ? cam.pixelHeight : Screen.height; } }
        float cssK { get { return Mathf.Max(0.5f, ViewH / 852f); } }   // web layouts are in CSS px of a 393 x 852 phone

        readonly List<Bounds> boxes = new List<Bounds>();
        readonly List<Renderer> tmpRends = new List<Renderer>(16);
        float[] fitFx = new float[0], fitFy = new float[0], fitFz = new float[0];

        public void Setup(Camera c) { cam = c; cam.fieldOfView = FOV; cam.farClipPlane = 600f; }

        // ------------------------------------------------------------------ framing
        public void Frame(Sim sim, bool animate)
        {
            var L = sim.L;
            boxes.Clear();
            var all = new Bounds(); bool has = false;
            float solidTop = 0f;
            float uMin = 1e9f, uMax = -1e9f, vMin = 1e9f, vMax = -1e9f;
            foreach (var m in sim.blocks)
            {
                if (m.anchor || m.prop) continue;   // U-89: include protected (keep) buildings in Plan framing bounds
                solidTop = Mathf.Max(solidTop, m.spawn.y + m.half.y);
                var bb = new Bounds(m.spawn, m.half * 2f);
                if (m.go != null)
                {
                    tmpRends.Clear();
                    m.go.GetComponentsInChildren<Renderer>(false, tmpRends);
                    for (int r = 0; r < tmpRends.Count; r++)
                        if (tmpRends[r] != null && tmpRends[r].enabled) bb.Encapsulate(tmpRends[r].bounds);
                }
                boxes.Add(bb);
                if (!has) { all = bb; has = true; } else all.Encapsulate(bb);
                // U-193: accumulate 45-deg rotated XZ extents (u = x + z, v = x - z) for symmetric framing on asymmetric/keep lots
                float x0 = bb.min.x, x1 = bb.max.x, z0 = bb.min.z, z1 = bb.max.z;
                float u00 = x0 + z0, u11 = x1 + z1, v01 = x0 - z1, v10 = x1 - z0;
                if (u00 < uMin) uMin = u00; if (u11 > uMax) uMax = u11;
                if (v01 < vMin) vMin = v01; if (v10 > vMax) vMax = v10;
            }
            if (!has)
            {
                all = new Bounds(new Vector3(L.padX, 5, L.padZ), Vector3.one * 10);
                boxes.Add(all);
                uMin = all.min.x + all.min.z; uMax = all.max.x + all.max.z;
                vMin = all.min.x - all.max.z; vMax = all.max.x - all.min.z;
            }
            lotRadius = new Vector2(all.extents.x, all.extents.z).magnitude;
            heroTop = all.max.y;
            boxXZ = new Vector3(all.center.x, 0f, all.center.z);
            float uMid = 0.5f * (uMin + uMax), vMid = 0.5f * (vMin + vMax);
            diagXZ = new Vector3(0.5f * (uMid + vMid), 0f, 0.5f * (uMid - vMid));
            heroXZ = boxXZ;
            float visualFocusY = all.max.y * 0.44f;
            // U-193: when tall lightweight decor (e.g. L33 Shell Hall sails 23 m vs solid hall 11 m) extends well above the solid blocks,
            // anchor focusY closer to the solid structure so buildings & blue keeps stay vertically centred both in Plan and after collapse.
            if (solidTop > 1f && all.max.y > solidTop * 1.25f)
                visualFocusY = Mathf.Lerp(solidTop * 0.50f, visualFocusY, 0.45f);
            focusY = visualFocusY;
            float face = Mathf.Round(L.yawDeg * Mathf.Deg2Rad / (Mathf.PI / 2)) * (Mathf.PI / 2);
            float finalYaw = face + TURN;
            finalYawSaved = finalYaw;
            // pivot: the pad centre, AABB centre, or 45-deg diagonal centre — whichever frames closest & most centred (web FIX-1237 + U-193)
            padPivot = new Vector3(L.padX, 0, L.padZ);
            dist = SolvePivotAndDist(finalYaw);
            zOpen = 1f; zoomT = zoomK = 1f; zoomVel = 0f;
            lastScreenW = Mathf.RoundToInt(ViewW); lastScreenH = Mathf.RoundToInt(ViewH);
            lastTopInsetPx = topInsetPx; lastBotInsetPx = botInsetPx; lastChipMask = CurrentChipMask();
            zMax = Mathf.Max(1.25f, 2.0f);
            panT = pan = 0f; panVel = 0f; tiltK = 0f; tiltVel = 0f; pitchVel = 0f; focusVel = 0f;
            trauma = 0f;
            standingH = sim.buildingH;
            camFocusY = focusY;
            pitch = PITCH; collapseMode = false;
            // U-75: keep per-level shadow distance & near clip fixed so shadows never pop off/on or shimmer
            QualitySettings.shadowDistance = Mathf.Clamp(Mathf.Max(220f, dist * 1.40f + lotRadius + 60f), 180f, 360f);
            QualitySettings.shadowCascade2Split = 0.25f;
            if (cam != null) cam.nearClipPlane = Mathf.Clamp(dist * 0.03f, 0.8f, 5.0f);
            // U-87: always snap straight to the preset opening framing (no automatic entry spin/zoom)
            baseYaw = yaw = finalYaw;
            yawVel = 0f;
            ComputeZMin();
            Apply(true);
        }

        int CurrentChipMask()
        {
            if (Hud.I == null || Hud.I.chips == null) return 0;
            int m = 0;
            if (Hud.I.chips.ContainsKey("net")) m |= 1;
            if (Hud.I.chips.ContainsKey("wreck")) m |= 2;
            if (Hud.I.chips.ContainsKey("sky")) m |= 4;
            return m;
        }

        // U-193: booster chip keep-out rects (in px relative to screen centre, +right / +up) and vertical play-band lift.
        // Matches Hud.Build layout: SafeColumn(520), bs=64, bGap=10, lX=10 (badge +6), rX=-10, rY=92 above botSafe.
        void GetChipMetrics(float VW, float VH, out bool hasLeft, out int rightCount, out float chipLiftPx,
                            out float leftChipX, out float leftChipY, out float rightChipX, out float rightChipY)
        {
            int mask = CurrentChipMask();
            hasLeft = (mask & 1) != 0;
            rightCount = ((mask & 2) != 0 ? 1 : 0) + ((mask & 4) != 0 ? 1 : 0);
            float sc = UI.Scale;
            if (sc <= 0.01f) sc = Mathf.Min(VW / 393f, VH / 852f);
            float botSafePx = Mathf.Max(0f, botInsetPx - 94f * sc);
            float colW = Mathf.Min(VW / sc, 520f);
            float colX0 = (VW - colW * sc) * 0.5f;
            float pad = 6f * sc;
            leftChipX = (colX0 + 80f * sc + pad) - VW * 0.5f;
            leftChipY = (botSafePx + 156f * sc + pad) - VH * 0.5f;
            rightChipX = (colX0 + (colW - 74f) * sc - pad) - VW * 0.5f;
            float rightTopCss = rightCount > 0 ? (92f + rightCount * 64f + Mathf.Max(0, rightCount - 1) * 10f) : 0f;
            rightChipY = (botSafePx + rightTopCss * sc + pad) - VH * 0.5f;
            chipLiftPx = (rightCount >= 2 ? 28f : (hasLeft || rightCount == 1 ? 18f : 0f)) * sc;
        }

        float PlayMidPx(float VH, float chipLiftPx)
        {
            float effBot = botInsetPx + chipLiftPx;
            return (effBot + (VH - topInsetPx)) * 0.5f - VH * 0.5f;   // px from screen centre, + up
        }

        // Shared framing distance solver for both Frame() and LateUpdate() resize (web CAM-NEAR: x0.8, 0.97 guard on 45-deg yaws + U-193 chip clearance)
        float SolvePivotAndDist(float finalYaw)
        {
            float dPad = FitAll(padPivot, finalYaw), dBox = FitAll(boxXZ, finalYaw);
            float dDiag = (diagXZ - boxXZ).sqrMagnitude > 0.04f ? FitAll(diagXZ, finalYaw) : dBox;
            pivot = padPivot; float D = dPad;
            if (dBox < D) { D = dBox; pivot = boxXZ; }
            if (dDiag < D) { D = dDiag; pivot = diagXZ; }
            heroXZ = dDiag < dBox ? diagXZ : boxXZ;
            float DE = 0f;
            for (int k = 0; k < 4; k++) DE = Mathf.Max(DE, Fit(pivot, finalYaw + k * Mathf.PI / 2f, PITCH, 0.97f, true));
            return Mathf.Max(D * 0.8f, DE);
        }

        float FitAll(Vector3 piv, float finalYaw)
        {
            float d = 0;
            for (int face = 0; face < 4; face++)
                for (int s = 0; s < 4; s++)
                    d = Mathf.Max(d, Fit(piv, finalYaw + face * Mathf.PI / 2 - TURN * (s / 3f), PITCH, 0.9f, false));
            return d;
        }

        // the distance at which the lot fits the play area from this yaw / pitch (lens shift centres it; strict 5-95% x, 10-90% y viewport bounds + U-193 chip avoidance)
        // U-104b: rotate every box corner once per Fit (rotation is independent of D: q = inv * (corner - target) + (0, 0, D)), then bisect on z + D.
        float Fit(Vector3 piv, float yw, float pt, float hFrac, bool checkChips)
        {
            float VH = ViewH, VW = ViewW, f = (VH / 2f) / Mathf.Tan(FOV * Mathf.Deg2Rad / 2f);
            bool hasLeft; int rightCount; float chipLiftPx, leftChipX, leftChipY, rightChipX, rightChipY;
            GetChipMetrics(VW, VH, out hasLeft, out rightCount, out chipLiftPx, out leftChipX, out leftChipY, out rightChipX, out rightChipY);
            float sc = UI.Scale;
            if (sc <= 0.01f) sc = Mathf.Min(VW / 393f, VH / 852f);
            float playH = Mathf.Max(100f, VH - topInsetPx - (botInsetPx + chipLiftPx));
            float playMid = PlayMidPx(VH, chipLiftPx);
            float halfW = Mathf.Min(VW * 0.435f, VW * 0.5f - 16f * cssK);
            float minSy = Mathf.Max((0.12f - 0.5f) * VH, (botInsetPx + 4f * sc) - VH * 0.5f) - playMid;
            float maxSy = Mathf.Min((0.88f - 0.5f) * VH, (VH - topInsetPx - 8f * sc) - VH * 0.5f) - playMid;
            float maxH = playH * hFrac;

            var inv = Quaternion.Inverse(Quaternion.Euler(pt * Mathf.Rad2Deg, yw * Mathf.Rad2Deg, 0));
            var tg = new Vector3(piv.x, focusY, piv.z);
            Vector3 ax = inv * Vector3.right, ay = inv * Vector3.up, az = inv * Vector3.forward;

            int boxCount = boxes.Count;
            int n = boxCount * 8;
            if (fitFx.Length < n)
            {
                fitFx = new float[n];
                fitFy = new float[n];
                fitFz = new float[n];
            }
            int k = 0;
            for (int i = 0; i < boxCount; i++)
            {
                var b = boxes[i];
                Vector3 mn = b.min - tg, mx = b.max - tg;
                for (int c = 0; c < 8; c++, k++)
                {
                    float px = (c & 1) != 0 ? mx.x : mn.x;
                    float py = (c & 2) != 0 ? mx.y : mn.y;
                    float pz = (c & 4) != 0 ? mx.z : mn.z;
                    fitFx[k] = f * (ax.x * px + ay.x * py + az.x * pz);
                    fitFy[k] = f * (ax.y * px + ay.y * py + az.y * pz);
                    fitFz[k] = ax.z * px + ay.z * py + az.z * pz;
                }
            }

            float lo = 4f, hi = 800f;
            for (int it = 0; it < 24; it++)
            {
                float D = (lo + hi) / 2f;
                float ymin = 1e9f, ymax = -1e9f;
                bool ok = true;
                for (int j = 0; j < n; j++)
                {
                    float z = fitFz[j] + D;
                    if (z < 0.5f) { ok = false; break; }
                    float sx = fitFx[j] / z, sy = fitFy[j] / z;
                    if (sx > halfW || sx < -halfW || sy < minSy || sy > maxSy) { ok = false; break; }
                    if (checkChips)
                    {
                        float syScr = sy + playMid;
                        if (hasLeft && sx < leftChipX && syScr < leftChipY) { ok = false; break; }
                        if (rightCount > 0 && sx > rightChipX && syScr < rightChipY) { ok = false; break; }
                    }
                    if (sy < ymin) ymin = sy;
                    if (sy > ymax) ymax = sy;
                }
                if (ok && ymax - ymin <= maxH) hi = D; else lo = D;
            }
            return hi;
        }

        // never inside a building: march out from the lot centre along the view ray; the last blocked distance + 1 m (min 8)
        void ComputeZMin()
        {
            var rot = Quaternion.Euler((PITCH - TILT) * Mathf.Rad2Deg, baseYaw * Mathf.Rad2Deg, 0);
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
        public bool Opening { get { return false; } }

        public void TouchDuringOpening() { }

        public void DragBegin(Vector2 p)
        {
            dragStart = dragPrevPos = p;
            dragPrevT = Time.unscaledTime;
            dragVelX = 0f;
            dragYaw0 = baseYaw;
            dragH = dragV = false;
            pan0 = panT;
        }

        public void DragMove(Vector2 p)
        {
            var d = (p - dragStart) / cssK;
            float now = Time.unscaledTime;
            float dt = Mathf.Max(0.004f, now - dragPrevT);
            dragVelX = Mathf.Lerp(dragVelX, ((p.x - dragPrevPos.x) / cssK) / dt, 0.55f);
            dragPrevPos = p;
            dragPrevT = now;

            if (!dragH && !dragV && d.magnitude > 10f) { if (Mathf.Abs(d.y) > 1.15f * Mathf.Abs(d.x)) dragV = true; else if (Mathf.Abs(d.x) > 6f) dragH = true; }
            if (dragH)
            {
                // U-321(7): Smooth 1:1 finger-tracking orbit with gentle rubber-band past +-quarter-turn
                float rawAng = d.x * 0.0068f;
                float qTurn = Mathf.PI * 0.5f;
                float ang = Mathf.Abs(rawAng) <= qTurn
                    ? rawAng
                    : Mathf.Sign(rawAng) * (qTurn + (Mathf.Abs(rawAng) - qTurn) * 0.28f);
                baseYaw = dragYaw0 + ang;
            }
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
                bool flick = Mathf.Abs(dragVelX) > 360f && Mathf.Abs(dx) > 14f;
                bool commit = Mathf.Abs(dx) > 38f || flick;
                baseYaw = commit ? dragYaw0 + Mathf.Sign(dx) * Mathf.PI * 0.5f : dragYaw0;
                if (reduceMotion) { yaw = baseYaw; yawVel = 0f; }
                if (commit && Services.Haptics != null) Services.Haptics.Play("ui_tap");
                ComputeZMin();
            }
            dragH = dragV = false;
            dragVelX = 0f;
        }

        public void PinchBegin(float d) { pinchD0 = Mathf.Max(1f, d); pinchZ0 = zoomT; }
        public void Pinch(float d) { zoomT = Mathf.Clamp(pinchZ0 * pinchD0 / Mathf.Max(1f, d), zMin, zMax); }
        public void Wheel(float notches) { zoomT = Mathf.Clamp(zoomT * Mathf.Exp(Mathf.Clamp(-notches * 100f, -200f, 200f) * 0.0015f), zMin, zMax); }

        public void ResetFraming() { zoomT = zOpen; panT = 0; baseYaw = Mathf.Round((baseYaw - TURN) / (Mathf.PI / 2)) * (Mathf.PI / 2) + TURN; }

        // ------------------------------------------------------------------ feel hooks (U-87: light trauma rumble only; no kick, no roll, no yaw/dolly)
        public void Boom(float scale, int waveN)
        {
            if (reduceMotion) return;
            float wn = Mathf.Sqrt(Mathf.Max(1, waveN));
            trauma = Mathf.Min(0.70f, trauma + 0.30f * scale / wn);
        }
        public void SmallBoom(float add)
        {
            if (reduceMotion) return;
            trauma = Mathf.Min(0.70f, trauma + add * 0.60f);
        }
        public void Timber(float dur) { }

        // ------------------------------------------------------------------ per frame
        void LateUpdate()
        {
            int vw = Mathf.RoundToInt(ViewW), vh = Mathf.RoundToInt(ViewH);
            int chipMask = CurrentChipMask();
            float curTop = Hud.I != null ? Hud.I.TopInsetCss * UI.Scale : topInsetPx;
            float curBot = Hud.I != null ? Hud.I.BotInsetCss * UI.Scale : botInsetPx;
            bool insetsChanged = Mathf.Abs(curTop - lastTopInsetPx) > 1f || Mathf.Abs(curBot - lastBotInsetPx) > 1f;
            if (boxes.Count > 0 && vw > 10 && vh > 10 && (vw != lastScreenW || vh != lastScreenH || insetsChanged || chipMask != lastChipMask))
            {
                lastScreenW = vw; lastScreenH = vh;
                topInsetPx = lastTopInsetPx = curTop;
                botInsetPx = lastBotInsetPx = curBot;
                lastChipMask = chipMask;
                dist = SolvePivotAndDist(finalYawSaved);
                ComputeZMin();
            }
            Apply(false);
        }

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
            // U-308 (LEAD-5): Push Unity linear fog past the entire 4-row neighborhood (~135 m behind lot)
            // so houses, trees & lawn stay crisp with true colors (shader handles <= 8% subtle softening on far back row)
            float start = Mathf.Max(220f, D + lotRadius + 165f);
            float end = start + Mathf.Max(360f, fogBaseEnd - fogBaseStart);
            fogWrittenStart = RenderSettings.fogStartDistance = start;
            fogWrittenEnd = RenderSettings.fogEndDistance = end;
            if (cam != null) cam.farClipPlane = Mathf.Max(700f, end + 120f);
        }

        void Apply(bool snap)
        {
            if (cam == null) return;
            float udt = snap ? 0f : Mathf.Min(0.1f, Time.unscaledDeltaTime);

            // player-driven zoom & orbit only
            if (udt > 0f)
            {
                zoomK = Mathf.SmoothDamp(zoomK, zoomT, ref zoomVel, 0.14f, Mathf.Infinity, udt);
                float lim = zMin;
                if (zoomK < lim) zoomK = zoomK + (lim - zoomK) * Mathf.Min(1f, udt / 0.12f);   // clearance ease (perf P3)
                if (zoomT < lim) zoomT = lim;
                if (reduceMotion && !dragH) { yaw = baseYaw; yawVel = 0f; }
                else yaw = Mathf.SmoothDamp(yaw, baseYaw, ref yawVel, dragH ? 0.032f : 0.12f, Mathf.Infinity, udt);
            }

            // tilt follows manual player zoom only (remains exactly PITCH at default zoomK = 1)
            float close = Mathf.Clamp01((1f - zoomK) / 0.45f), closeO = Mathf.Clamp01((1f - zOpen) / 0.45f);
            if (udt > 0f) tiltK = Mathf.SmoothDamp(tiltK, close, ref tiltVel, 0.3f / 3f, Mathf.Infinity, udt);
            float pt = PITCH + TILT * Mathf.Min(close, closeO) - TILT * tiltK;
            if (snap) pitch = pt;
            else if (udt > 0f) pitch = Mathf.SmoothDamp(pitch, pt, ref pitchVel, 0.1f, Mathf.Infinity, udt);

            // focus height follows preset focusY + player's manual vertical pan only (U-87: never auto-slides during collapse/between waves)
            if (udt > 0f) pan = Mathf.SmoothDamp(pan, panT, ref panVel, 0.25f / 3f, Mathf.Infinity, udt);
            float fy = focusY + pan;
            if (snap) camFocusY = fy;
            else if (udt > 0f) camFocusY = Mathf.SmoothDamp(camFocusY, fy, ref focusVel, 0.25f / 3f, Mathf.Infinity, udt);

            var look = Vector3.Lerp(new Vector3(pivot.x, 0, pivot.z), heroXZ, tiltK);
            look.y = camFocusY;
            float D = dist * zoomK;
            var rot = Quaternion.Euler(pitch * Mathf.Rad2Deg, yaw * Mathf.Rad2Deg, 0f);
            cam.transform.SetPositionAndRotation(look + rot * new Vector3(0, 0, -D), rot);
            UpdateFog(D);

            // lens shift: the pivot at the horizontal centre, the lot's centre at the middle of the play area (above dock + booster chips)
            bool hasLeft; int rightCount; float chipLiftPx, lcx, lcy, rcx, rcy;
            GetChipMetrics(ViewW, ViewH, out hasLeft, out rightCount, out chipLiftPx, out lcx, out lcy, out rcx, out rcy);
            float playMid = PlayMidPx(ViewH, chipLiftPx);
            shiftT = new Vector2(0, playMid);
            if (snap) shift = shiftT;
            else if (udt > 0f) shift = Vector2.SmoothDamp(shift, shiftT, ref shiftVel, 0.25f / 3f, Mathf.Infinity, udt);

            // U-87: light low-frequency projection-shift rumble on blast (decays cleanly to 0; zero camera position/angle drift)
            Vector2 sh = Vector2.zero;
            if (trauma > 0f)
            {
                float t = Time.unscaledTime, pxPerM = ViewH / (2f * D * Mathf.Tan(FOV * Mathf.Deg2Rad / 2f));
                float amp = Mathf.Min(8f * cssK, trauma * trauma * 0.16f * pxPerM);
                float sx = 0.50f * Mathf.Sin(17f * t + 0.4f) + 0.32f * Mathf.Sin(29f * t) + 0.18f * Mathf.Sin(37f * t + 1.3f);
                float sy = 0.48f * Mathf.Sin(21f * t + 1.1f) + 0.34f * Mathf.Sin(31f * t + 0.7f) + 0.18f * Mathf.Sin(41f * t + 2.1f);
                sh = new Vector2(sx, sy) * amp;
                trauma = Mathf.Max(0f, trauma - 2.8f * udt);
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
