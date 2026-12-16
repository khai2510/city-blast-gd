// The level's one camera, ported from the web (src/main/frame.js CAM-ALL + v14-monument.js + v13-feel.js; spec in
// unity/PORT-NOTES.md §Camera). Levels 1-5 take the CAM-ALL path:
//   FOV 34; pivot = the pad centre or the counting members' x/z centre (whichever needs the shorter distance);
//   opening: start square to the level's face, zoom 1.22 x zOpen -> zOpen in 1 s (ease-out cubic) while turning +45 deg in
//   0.6 s (ease-in-out cubic); distance = the lot fits (16 px side margins, 0.9 of the play height) on every turn sample,
//   then x0.8 but never past the 0.97 guard on the final 45-degree yaws; a lens shift centres the pivot / the lot in the play area.
//   swipe = a quarter turn (snap if |dx| > 40 px), pinch / wheel = zoom (damped 0.14 s), vertical drag = pan,
//   zooming in levels the pitch (0.36 + 0.17 x min(close, closeO) - 0.17 x tiltK), never closer than the clearance distance.
//   BLAST keeps the pose; shake (trauma), kick, TIMBER roll + a small yaw push.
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
        float dist = 30f, zoomK = 1f, zoomT = 1f, zoomVel, zOpen = 1f, zMin = 0.3f, zMax = 2.5f;
        float focusY, camFocusY, focusVel, panT, pan, panVel, tiltK, tiltVel;
        Vector3 pivot, heroXZ;
        float heroTop, buildingH, finalYawSaved;
        int lastScreenW, lastScreenH;
        Vector2 shift, shiftT, shiftVel;   // lens shift in px
        // opening
        float openT = 99f, turnT = 99f, turnFrom, zFrom;
        bool opening;
        // gestures
        float dragYaw0; Vector2 dragStart; bool dragH, dragV; float pan0; float pinchZ0, pinchD0;
        // feel
        float trauma, kickT, kickPx, rollT, roll, timberT = -1f;
        public bool collapseMode;   // boom / settle: focus follows what still stands
        public float standingH;

        const float FOV = 34f, PITCH = 0.36f, TILT = 0.17f, TURN = Mathf.PI / 4f, TURN_DUR = 0.6f, ZOOM_DUR = 1f;
        float cssK { get { return Mathf.Max(0.5f, Screen.height / 852f); } }   // web layouts are in CSS px of a 393 x 852 phone

        readonly List<Bounds> boxes = new List<Bounds>();

        public void Setup(Camera c) { cam = c; cam.fieldOfView = FOV; cam.farClipPlane = 600f; }

        // ------------------------------------------------------------------ framing
        public void Frame(Sim sim, bool animate)
        {
            var L = sim.L;
            boxes.Clear();
            var all = new Bounds(); bool has = false;
            foreach (var m in sim.blocks)
            {
                if (m.anchor || m.keep || m.prop) continue;
                var bb = new Bounds(m.spawn, m.half * 2f); boxes.Add(bb);
                if (!has) { all = bb; has = true; } else all.Encapsulate(bb);
            }
            if (!has) { all = new Bounds(new Vector3(L.padX, 5, L.padZ), Vector3.one * 10); boxes.Add(all); }
            heroTop = all.max.y; buildingH = sim.buildingH; heroXZ = new Vector3(all.center.x, 0, all.center.z);
            focusY = all.max.y * 0.44f;
            float face = Mathf.Round(L.yawDeg * Mathf.Deg2Rad / (Mathf.PI / 2)) * (Mathf.PI / 2);
            float finalYaw = face + TURN;
            finalYawSaved = finalYaw;
            // pivot: the pad centre, or the lot's x/z centre if that frames closer (web FIX-1237)
            var padP = new Vector3(L.padX, 0, L.padZ);
            float dPad = FitAll(padP, finalYaw), dBox = FitAll(heroXZ, finalYaw);
            pivot = dBox < dPad ? heroXZ : padP;
            float D = Mathf.Min(dPad, dBox);
            float DE = 0; for (int k = 0; k < 4; k++) DE = Mathf.Max(DE, Fit(pivot, finalYaw + k * Mathf.PI / 2, PITCH, 0.97f));
            D = Mathf.Max(D * 0.66f, DE * 0.78f);   // Hero close-up framing (~24% tighter so target fills Y:26%..74%!)
            dist = D; zOpen = 1f; zoomT = zoomK = 1f;
            lastScreenW = Screen.width; lastScreenH = Screen.height;
            zMax = Mathf.Max(1.25f, 2.0f);
            panT = pan = 0; tiltK = 0; trauma = 0; kickT = 0; roll = 0; timberT = -1;
            camFocusY = focusY;
            pitch = PITCH; collapseMode = false;
            if (animate && !reduceMotion)
            {
                opening = true; openT = 0; turnT = 0; turnFrom = face; zFrom = 1.22f; zoomK = zoomT = zFrom;
                baseYaw = yaw = face;
            }
            else { opening = false; openT = turnT = 99f; baseYaw = yaw = finalYaw; }
            yawVel = 0;
            ComputeZMin();
            Apply(0f);
        }

        float FitAll(Vector3 piv, float finalYaw)
        {
            float d = 0;
            for (int face = 0; face < 4; face++)
                for (int s = 0; s < 4; s++)
                    d = Mathf.Max(d, Fit(piv, finalYaw + face * Mathf.PI / 2 - TURN * (s / 3f), PITCH, 0.9f));
            return d;
        }

        // the distance at which the lot fits the play area from this yaw / pitch (lens shift centres it, so only extents count)
        float Fit(Vector3 piv, float yw, float pt, float hFrac)
        {
            float VH = Screen.height, VW = Screen.width, f = (VH / 2f) / Mathf.Tan(FOV * Mathf.Deg2Rad / 2f);
            float playH = Mathf.Max(100f, VH - topInsetPx - botInsetPx), halfW = VW / 2f - 16f * cssK;
            float lo = 4f, hi = 600f;
            for (int it = 0; it < 22; it++)
            {
                float D = (lo + hi) / 2f;
                if (Fits(piv, yw, pt, D, f, halfW, playH * hFrac)) hi = D; else lo = D;
            }
            return hi;
        }

        bool Fits(Vector3 piv, float yw, float pt, float D, float f, float halfW, float maxH)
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
                panT = pan0 - d.y * cssK * (visH / Screen.height);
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
            if (reduceMotion) return;
            float wn = Mathf.Sqrt(Mathf.Max(1, waveN));
            trauma = Mathf.Min(1.2f, trauma + 0.5f * scale / wn);
            kickPx = Mathf.Max(kickT > 0 ? kickPx * kickT / 0.25f : 0, 8f * scale / wn); kickT = 0.25f;
        }
        public void SmallBoom(float add) { if (!reduceMotion) trauma = Mathf.Min(1.2f, trauma + add); }
        public void Timber(float dur) { timberT = 0; rollT = dur; }

        // ------------------------------------------------------------------ per frame
        void LateUpdate()
        {
            if (boxes.Count > 0 && (Screen.width != lastScreenW || Screen.height != lastScreenH) && Screen.width > 10 && Screen.height > 10)
            {
                lastScreenW = Screen.width; lastScreenH = Screen.height;
                if (Hud.I != null) { topInsetPx = Hud.I.TopInsetCss * UI.Scale; botInsetPx = Hud.I.BotInsetCss * UI.Scale; }
                float D = FitAll(pivot, finalYawSaved);
                float DE = 0; for (int k = 0; k < 4; k++) DE = Mathf.Max(DE, Fit(pivot, finalYawSaved + k * Mathf.PI / 2, PITCH, 0.97f));
                dist = Mathf.Max(D * 0.8f, DE);
                ComputeZMin();
            }
            Apply(Time.deltaTime);
        }

        static float EaseOutCubic(float t) { return 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f); }
        static float EaseInOutCubic(float t) { t = Mathf.Clamp01(t); return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f; }

        void Apply(float dt)
        {
            if (cam == null) return;
            float udt = Time.unscaledDeltaTime;
            // opening
            if (opening)
            {
                openT += udt; turnT += udt * (turnT >= TURN_DUR - 0.2f && openT >= ZOOM_DUR ? 1f : 1f);
                zoomT = zoomK = Mathf.Lerp(zFrom, zOpen, EaseOutCubic(openT / ZOOM_DUR));
                baseYaw = yaw = turnFrom + TURN * EaseInOutCubic(turnT / TURN_DUR);
                if (openT >= ZOOM_DUR && turnT >= TURN_DUR) { opening = false; ComputeZMin(); }
            }
            else
            {
                zoomK = Mathf.SmoothDamp(zoomK, zoomT, ref zoomVel, 0.14f, Mathf.Infinity, udt);
                float lim = zMin;
                if (zoomK < lim) zoomK = zoomK + (lim - zoomK) * Mathf.Min(1f, udt / 0.12f);   // clearance ease (perf P3)
                if (zoomT < lim) zoomT = lim;
                yaw = Mathf.SmoothDamp(yaw, baseYaw, ref yawVel, 0.5f / 3f, Mathf.Infinity, udt);
            }
            // TIMBER: +0.12 rad over 1.2 s, eased, then back
            float ty = 0;
            if (timberT >= 0) { timberT += udt; ty = timberT < 1.2f ? 0.12f * EaseInOutCubic(timberT / 1.2f) : 0.12f * (1f - EaseInOutCubic((timberT - 1.2f) / 0.6f)); if (timberT > 1.8f) timberT = -1; }
            rollT -= udt;
            roll = Mathf.Lerp(roll, rollT > 0 && !reduceMotion ? 1.5f : 0f, 1f - Mathf.Exp(-udt / 0.25f * 3f));
            // tilt with zoom
            float close = Mathf.Clamp01((1f - zoomK) / 0.45f), closeO = Mathf.Clamp01((1f - zOpen) / 0.45f);
            tiltK = Mathf.SmoothDamp(tiltK, close, ref tiltVel, 0.3f / 3f, Mathf.Infinity, udt);
            float pt = PITCH + TILT * Mathf.Min(close, closeO) - TILT * tiltK;
            pitch = Mathf.SmoothDamp(pitch, pt, ref pitchVel, 0.1f, Mathf.Infinity, udt);
            // focus height: planning = the lot's mid height (+ pan); collapse = what still stands
            pan = Mathf.SmoothDamp(pan, collapseMode ? 0 : panT, ref panVel, 0.25f / 3f, Mathf.Infinity, udt);
            float fy = collapseMode ? Mathf.Max(0.3f * buildingH, Mathf.Max(0.5f * standingH, 3f)) : focusY + pan;
            camFocusY = Mathf.SmoothDamp(camFocusY, fy, ref focusVel, 0.83f / 3f, Mathf.Infinity, udt);
            var look = Vector3.Lerp(new Vector3(pivot.x, 0, pivot.z), heroXZ, tiltK);
            look.y = camFocusY;
            float D = dist * zoomK;
            var rot = Quaternion.Euler(pitch * Mathf.Rad2Deg, (yaw + ty) * Mathf.Rad2Deg, roll);
            cam.transform.SetPositionAndRotation(look + rot * new Vector3(0, 0, -D), rot);
            cam.nearClipPlane = Mathf.Max(0.5f, Mathf.Min(6f, Mathf.Min(0.04f * D, Mathf.Max(0.5f, 0.5f * cam.transform.position.y))));
            // lens shift: the pivot at the horizontal centre, the lot's centre at the middle of the play area
            float playMid = (botInsetPx + (Screen.height - topInsetPx)) / 2f - Screen.height / 2f;   // px from screen centre, + up
            shiftT = new Vector2(0, playMid);
            shift = Vector2.SmoothDamp(shift, shiftT, ref shiftVel, 0.25f / 3f, Mathf.Infinity, udt);
            // shake + kick (px), as the web: trauma^2 x 0.3 m at the focus distance
            Vector2 sh = Vector2.zero;
            if (trauma > 0 || kickT > 0)
            {
                float t = Time.unscaledTime, pxPerM = Screen.height / (2f * D * Mathf.Tan(FOV * Mathf.Deg2Rad / 2f));
                float amp = trauma * trauma * 0.3f * pxPerM;
                sh = new Vector2(0.6f * Mathf.Sin(41 * t) + 0.4f * Mathf.Sin(67 * t + 1.3f), 0.6f * Mathf.Sin(47 * t + 0.7f) + 0.4f * Mathf.Sin(71 * t + 2.1f)) * amp;
                if (kickT > 0) { float k = kickPx * cssK * (kickT / 0.25f); sh += new Vector2(Mathf.Sin(53 * t), Mathf.Cos(61 * t)) * k; kickT -= udt; }
                trauma = Mathf.Max(0, trauma - 2.5f * udt);
            }
            if (reduceMotion) sh = Vector2.zero;
            ApplyShift(shift + sh);
        }

        void ApplyShift(Vector2 px)
        {
            cam.ResetProjectionMatrix();
            var P = cam.projectionMatrix;
            P.m02 = -2f * px.x / Screen.width;    // positive px moves the image right / up
            P.m12 = -2f * px.y / Screen.height;
            cam.projectionMatrix = P;
        }
    }
}
