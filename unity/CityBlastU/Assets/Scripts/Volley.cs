// U-124 + U-126: when each TNT of one BLAST goes off. One rule for Game.Fire and BotBench.FireWave, so the bots play the real rhythm.
//   U-126 rhythm: 1-6 TNT keep the old 0.2 s step (at most 1.0 s; faster than that, L19's 4 TNT hit the blue building 16 of 40
//         runs instead of 6, 21/12). From 7 on: 0.12 s, 0.12 s, then each gap 0.72 x the one before down to a floor;
//         the whole volley never takes longer than `cap` game seconds (no slow-mo runs before the last TNT, so also real seconds
//         on a device that keeps up). Plan A: floor 0.045, cap 1.2. Plan B: floor 0.06, cap 1.7. Plan 0: 0.2 s as before (A/B test).
//   U-124 chain: a TNT whose block is gone (burst, crushed, taken by a booster) does not hang in the air until its turn: it goes off
//         at its last place, 0.05 s after the one before; a crowd of them is let off faster so that none waits more than ~0.1 s.
//         Not in a volley of 1-6: there it moved L19's OOPS from 23 to 44 of 120 runs; Game lets the picture drop until its turn.
//   Never more than 2 blasts in one physics step. Placing order is kept. Every TNT goes off exactly once.
using System;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // tuning knobs set over MCP; plain statics
    public class Volley
    {
        public static char plan = 'A';      // 'A' | 'B' | '0' (before U-126)
        public static bool chain = true;    // false = before U-124
        public static bool stack = true;    // U-203: a stack (same block, same spot) goes off as ONE bigger blast; false = N blasts as before
        const int PER_STEP = 2, SMALL = 6;
        const float CHAIN_GAP = 0.05f, CHAIN_MAX = 0.1f, TAIL = 0.5f;

        public int left;                    // TNT still to go off
        public float lastT;                 // game time of the last one that went off
        public bool Done { get { return left == 0; } }
        // game time at which the wave may start to settle (as before: 0.5 s after the last TNT). Valid once Done.
        public float SettleAt { get { return lastT + TAIL; } }

        readonly Sim sim; readonly float[] due, lostAt; readonly bool[] done;
        readonly Func<int, bool> lost; readonly Action<int> fire; readonly Action end;
        float nextChain;

        // lost(i): TNT i has no block any more; fire(i): set it off now; end: called once, right after the last one
        public Volley(Sim s, int n, Func<int, bool> lost, Action<int> fire, Action end)
        {
            sim = s; this.lost = lost; this.fire = fire; this.end = end; left = n;
            due = Offsets(n); done = new bool[n]; lostAt = new float[n];
            for (int i = 0; i < n; i++) { due[i] += s.gameT; lostAt[i] = -1f; }
            lastT = s.gameT - (n == 0 ? 0.2f : 0f); nextChain = s.gameT;
            if (n > 0) s.Later(0f, Step);
        }

        public static float[] Offsets(int n)
        {
            var t = new float[n];
            if (n <= SMALL || plan == '0') { for (int i = 1; i < n; i++) t[i] = i * 0.2f; return t; }
            float floor = plan == 'B' ? 0.06f : 0.045f, cap = plan == 'B' ? 1.7f : 1.2f, gap = 0.12f;
            for (int i = 1; i < n; i++) { if (i > 2) gap = Mathf.Max(floor, gap * 0.72f); t[i] = t[i - 1] + gap; }
            // too long: squeeze what comes after the third TNT
            if (t[n - 1] > cap) { float k = (cap - t[2]) / (t[n - 1] - t[2]); for (int i = 3; i < n; i++) t[i] = t[2] + (t[i] - t[2]) * k; }
            return t;
        }

        void Step()
        {
            float now = sim.gameT + 1e-4f; int shots = 0;
            if (chain && done.Length > SMALL)
            {
                int waiting = 0; float oldest = now;
                for (int i = 0; i < done.Length; i++)
                    if (!done[i] && lost(i)) { waiting++; if (lostAt[i] < 0f) lostAt[i] = sim.gameT; oldest = Mathf.Min(oldest, lostAt[i]); }
                if (waiting > 0)
                {
                    // steps left before the oldest one has waited CHAIN_MAX: a crowd that would not make it goes 1-2 a step
                    int steps = Mathf.Max(1, Mathf.FloorToInt((oldest + CHAIN_MAX - now) / sim.L.dt) + 1);
                    int must = Mathf.Min(PER_STEP, Mathf.CeilToInt(waiting / (float)steps));
                    bool crowd = (waiting - 1) * CHAIN_GAP > oldest + CHAIN_MAX - now;
                    int want = crowd ? must : now >= nextChain ? 1 : 0;
                    for (int i = 0; i < done.Length && shots < want; i++) if (!done[i] && lostAt[i] >= 0f) { Shoot(i); shots++; }
                }
            }
            for (int i = 0; i < done.Length && shots < PER_STEP; i++) if (!done[i] && now >= due[i]) { Shoot(i); shots++; }
            // next physics step (half a step ahead: a timer due "now" would run again inside this same step)
            if (left > 0) sim.Later(sim.L.dt * 0.5f, Step); else if (end != null) end();
        }

        void Shoot(int i)
        {
            done[i] = true; left--; lastT = sim.gameT; nextChain = sim.gameT + CHAIN_GAP;
            fire(i);
        }
    }
}
