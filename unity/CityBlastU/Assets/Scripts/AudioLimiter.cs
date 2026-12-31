// U-293 (Khai 31/12, sound round 2): the master bus limiter. It sits on the AudioListener's object, so OnAudioFilterRead sees
//   the whole mix (music + every effect) just before the output. The files are levelled to peak at -1 dBFS each, so a big
//   BLAST (boom_first + boom_follow + boom_stack + breaks) stacks above 0 dBFS and the device clips. This keeps the mix's
//   sample peak at or below CEIL (-1 dBFS): a short look-ahead (LA_MS) sees the peak coming, the gain glides down over it
//   (no click), holds, and comes back over REL_MS. A soft clip above KNEE catches what the glide leaves. Below KNEE the
//   sound passes untouched (gain 1, the delay only).
//   Meters for the bench (tools/bench/u293.cs): peakIn / peakOut (linear, max since ResetMeters), minGain, overs (samples that
//   would have gone over CEIL without the limiter). They are written on the audio thread and only read on the main thread
//   (plain floats: a torn read is one stale value, not a crash). on = false passes the mix through (delay kept) and still meters.
using UnityEngine;

namespace CityBlast
{
    public class AudioLimiter : MonoBehaviour
    {
        public const float CEIL = 0.8913f;    // -1 dBFS
        const float THRESH = 0.7943f;          // -2 dBFS: the gain aims here, so the soft clip above KNEE rarely has work
        const float KNEE = 0.8414f;            // -1.5 dBFS
        const float LA_MS = 1.5f, REL_MS = 120f;

        [System.NonSerialized] public volatile bool on = true;
        [System.NonSerialized] public float peakIn, peakOut, minGain = 1f;
        [System.NonSerialized] public int overs;

        int sr = 48000, la = 72, ch = -1;
        float[] ring;          // delayed frames (la + 1) * ch
        float[] req;           // required gain per frame in the window
        int[] dq; int dqH, dqN;  // monotonic deque of ring slots (sliding minimum of req)
        int w;                 // write slot
        float g = 1f, relK, attK;

        void Awake()
        {
            sr = AudioSettings.outputSampleRate; if (sr <= 0) sr = 48000;
            la = Mathf.Max(8, Mathf.RoundToInt(sr * LA_MS / 1000f));
            relK = 1f - Mathf.Exp(-1f / (sr * REL_MS / 1000f));
            attK = 1f - Mathf.Exp(-4f / la);   // ~98 % of the way down inside the look-ahead
        }

        public void ResetMeters() { peakIn = 0f; peakOut = 0f; minGain = 1f; overs = 0; }

        void Setup(int channels)
        {
            ch = channels;
            int n = la + 1;
            ring = new float[n * ch]; req = new float[n]; dq = new int[n];
            for (int i = 0; i < n; i++) req[i] = 1f;
            dqH = 0; dqN = 0; w = 0; g = 1f;
        }

        // soft clip: linear up to KNEE, then a smooth bend that never passes CEIL
        static float Soft(float x)
        {
            float a = x < 0f ? -x : x;
            if (a <= KNEE) return x;
            float room = CEIL - KNEE, over = a - KNEE;
            float y = KNEE + room * (over / (over + room));
            return x < 0f ? -y : y;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (channels <= 0) return;
            if (channels != ch || ring == null) Setup(channels);
            int n = la + 1;
            float pIn = peakIn, pOut = peakOut, mg = minGain; int ov = overs;
            bool lim = on;
            for (int f = 0; f + channels <= data.Length; f += channels)
            {
                // 1. the incoming frame: its peak and the gain it needs
                float p = 0f;
                for (int c = 0; c < channels; c++) { float a = data[f + c]; if (a < 0f) a = -a; if (a > p) p = a; }
                if (p > pIn) pIn = p;
                if (p > CEIL) ov++;
                float r = p > THRESH ? THRESH / p : 1f;
                // 2. slot w leaves the window (it is the frame that goes out now) and the new frame takes it
                if (dqN > 0 && dq[dqH] == w) { dqH = (dqH + 1) % n; dqN--; }
                int ob = w * channels;
                for (int c = 0; c < channels; c++) { float o = ring[ob + c]; ring[ob + c] = data[f + c]; data[f + c] = o; }
                req[w] = r;
                while (dqN > 0 && req[dq[(dqH + dqN - 1) % n]] >= r) dqN--;
                dq[(dqH + dqN) % n] = w; dqN++;
                w = (w + 1) % n;
                // 3. the gain: down toward the window's minimum (it covers the next la frames), back up slowly
                float t = lim ? req[dq[dqH]] : 1f;
                g += (t - g) * (t < g ? attK : relK);
                if (g < mg) mg = g;
                for (int c = 0; c < channels; c++)
                {
                    float y = data[f + c];
                    if (lim) y = Soft(y * g);
                    data[f + c] = y;
                    float a = y < 0f ? -y : y; if (a > pOut) pOut = a;
                }
            }
            peakIn = pIn; peakOut = pOut; minGain = mg; overs = ov;
        }
    }
}
