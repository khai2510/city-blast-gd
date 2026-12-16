// The level's one camera (web D-blast-CAM-ONE, src/main/frame.js): pivot = the yellow pad centre, 3/4 view (yaw 45 deg
// off the level's front, pitch 0.36 rad as CF.pitch after fx1207), opening framing = the target fills ~72 % of the
// height or 68 % of the width, 1 s ease-out-cubic zoom-in. Swipe = orbit (yaw, a little pitch), pinch / wheel = zoom.
using UnityEngine;

namespace CityBlast
{
    public class CameraRig : MonoBehaviour
    {
        public Camera cam;
        public Vector3 pivot;
        public float yaw, pitch = 0.36f, dist = 30f, zoomK = 1f, shake;
        float baseYaw, fitDist = 30f, openT = 1f, openFrom = 1.6f;
        const float PitchMin = 0.12f, PitchMax = 1.15f, ZMin = 0.45f, ZMax = 2.2f;

        public void Frame(Sim sim)
        {
            var L = sim.L;
            // the target box (members of the target buildings, not anchors / protected / props)
            var b = new Bounds(); bool has = false;
            foreach (var m in sim.blocks)
            {
                if (m.anchor || m.keep || m.prop) continue;
                var bb = new Bounds(m.spawn, m.half * 2f);
                if (!has) { b = bb; has = true; } else b.Encapsulate(bb);
            }
            if (!has) b = new Bounds(new Vector3(L.padX, 5, L.padZ), Vector3.one * 10);
            pivot = new Vector3(L.padX, b.center.y, L.padZ);
            baseYaw = L.yawDeg + 45f; yaw = baseYaw; pitch = 0.36f; zoomK = 1f;
            // distance so the box (seen from the 3/4 view) fills 72 % of the height or 68 % of the width
            float vfov = cam.fieldOfView * Mathf.Deg2Rad, hfov = 2f * Mathf.Atan(Mathf.Tan(vfov / 2f) * cam.aspect);
            float w = new Vector2(b.size.x, b.size.z).magnitude, h = b.size.y;
            float dh = (h / 0.72f) / (2f * Mathf.Tan(vfov / 2f)), dw = (w / 0.68f) / (2f * Mathf.Tan(hfov / 2f));
            float off = Vector2.Distance(new Vector2(b.center.x, b.center.z), new Vector2(pivot.x, pivot.z));
            fitDist = Mathf.Max(dh, dw) + w * 0.5f + off;
            dist = fitDist; openT = 0f;
            Apply();
        }

        public void Orbit(Vector2 deltaPx)
        {
            yaw += deltaPx.x * 0.25f;
            pitch = Mathf.Clamp(pitch - deltaPx.y * 0.004f, PitchMin, PitchMax);
        }

        public void Zoom(float factor) { zoomK = Mathf.Clamp(zoomK * factor, ZMin, ZMax); }

        public void BackToLot() { zoomK = Mathf.Max(zoomK, 1.15f); }   // BLAST: hand back a little wider for the collapse

        void LateUpdate() { Apply(); }

        void Apply()
        {
            if (cam == null) return;
            if (openT < 1f) openT = Mathf.Min(1f, openT + Time.deltaTime);
            float e = 1f - Mathf.Pow(1f - openT, 3f);   // ease-out cubic
            float d = Mathf.Lerp(fitDist * openFrom, fitDist, e) * zoomK;
            var rot = Quaternion.Euler(pitch * Mathf.Rad2Deg, yaw, 0f);
            cam.transform.position = pivot + rot * new Vector3(0, 0, -d);
            cam.transform.rotation = rot;
            if (shake > 0) { shake = Mathf.Max(0, shake - Time.deltaTime * 2.5f); cam.transform.position += Random.insideUnitSphere * shake * 0.25f; }
            dist = d;
        }
    }
}
