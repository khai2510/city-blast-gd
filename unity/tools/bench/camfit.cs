// U-104b reference for Gemini: a faster body for CameraRig.Fit (+ Fits). NOT in Assets, not compiled: paste into CameraRig.cs.
// Why: SolvePivotAndDist runs 36 Fit x 24 bisections x (up to) 8 corners x every box, each with a quaternion product: 54-84 ms per level load.
// The rotation does not depend on D: q = inv * (corner - target) + (0, 0, D). So rotate every corner once per Fit, then bisect on z + D.
// Measured 21/12 (Editor, L1-5, 8, 10, 20, 30; the 32 Fit calls of FitAll): 67.3 -> 4.4 ms on L8, 74.5 -> 5.0 ms on L10; largest
// difference of the returned distance 0.00009 m, i.e. the same framing. Same limits as Fits: z < 0.5, halfW, minSy / maxSy, playH * hFrac.
float[] fx = new float[0], fy2, fz;
float Fit(Vector3 piv, float yw, float pt, float hFrac)
{
    float VH = ViewH, VW = ViewW, f = (VH / 2f) / Mathf.Tan(FOV * Mathf.Deg2Rad / 2f);
    float playH = Mathf.Max(100f, VH - topInsetPx - botInsetPx);
    float playMid = (botInsetPx + (VH - topInsetPx)) * 0.5f - VH * 0.5f;
    float halfW = Mathf.Min(VW * 0.435f, VW * 0.5f - 16f * cssK);
    float minSy = (0.12f - 0.5f) * VH - playMid, maxSy = (0.88f - 0.5f) * VH - playMid, maxH = playH * hFrac;
    var inv = Quaternion.Inverse(Quaternion.Euler(pt * Mathf.Rad2Deg, yw * Mathf.Rad2Deg, 0));
    var tg = new Vector3(piv.x, focusY, piv.z);
    Vector3 ax = inv * Vector3.right, ay = inv * Vector3.up, az = inv * Vector3.forward;
    int n = boxes.Count * 8, k = 0;
    if (fx.Length < n) { fx = new float[n]; fy2 = new float[n]; fz = new float[n]; }
    foreach (var b in boxes)
    {
        Vector3 mn = b.min - tg, mx = b.max - tg;
        for (int c = 0; c < 8; c++, k++)
        {
            float px = (c & 1) != 0 ? mx.x : mn.x, py = (c & 2) != 0 ? mx.y : mn.y, pz = (c & 4) != 0 ? mx.z : mn.z;
            fx[k] = f * (ax.x * px + ay.x * py + az.x * pz); fy2[k] = f * (ax.y * px + ay.y * py + az.y * pz); fz[k] = ax.z * px + ay.z * py + az.z * pz;
        }
    }
    float lo = 4f, hi = 800f;
    for (int it = 0; it < 24; it++)
    {
        float D = (lo + hi) / 2f, y0 = 1e9f, y1 = -1e9f; bool ok = true;
        for (int j = 0; j < n; j++)
        {
            float z = fz[j] + D; if (z < 0.5f) { ok = false; break; }
            float sx = fx[j] / z, sy = fy2[j] / z;
            if (sx > halfW || sx < -halfW || sy < minSy || sy > maxSy) { ok = false; break; }
            if (sy < y0) y0 = sy; if (sy > y1) y1 = sy;
        }
        if (ok && y1 - y0 <= maxH) hi = D; else lo = D;
    }
    return hi;
}
