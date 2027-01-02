// U-343 (Khai 01/01/2027 23:0x: "sau khi xong thì tạo loop level, khi chạm level cuối thì sẽ random level nhưng vẫn đảm bảo vị
// trí curve đúng"; the rules: unity/.loop/QUEUE.md U-343). Past the last level of the build the game goes on: position p > N
// (N = the levels of the build, App.levels; no number of levels is written here) plays an older level of the tier the curve
// gives p.
// - Tier of p (the curve from 51 on): tail 4 or 7 Hard, round ten Super Hard, tail 9 very easy (Rest), tail 1 (right after a
//   round ten) the easiest Normal levels (Easy), the other tails Normal.
// - The levels that loop are those of positions 21..N (1-20 teach). Their group comes from the level itself: boss = Super, hard
//   = Hard, JSON tier "R" = Rest, the others Normal; the first sixth of the Normal ones in play order (the lowest on the curve)
//   make the Easy group (tail 1 is one of the six Normal tails of a ten). A group with no level borrows from the next one of
//   Fallback.
// - A group gives its levels in rounds: each once, in an order drawn from the seed, before any comes back. Inside the round a
//   level played in the last 15 positions (Window) is passed over while another one is left, and two positions in a row never
//   play the same level. So a group with more levels than it has positions in 15 in a row (Normal 10, Hard 4, the others 2)
//   never brings a level back within 15 positions; a smaller one (Super Hard) still goes round all of its levels first.
// - Levels of the path never won come first, in play order, at the next positions of their group ("khi có level mới thì loop bị
//   lùi lại"): a build that adds 101-120 gives them at 101-120 to a player before 101 (the path itself: N moved) and, to one
//   already past (at 130), at his next positions of the same group; the draw goes on when none is left. The same for a level an
//   Order change put below the player.
// - Fixed per player: the draw reads the seed of the save (LoopState.seed), the loop's own record (LoopState) and the levels won
//   (Save.D.bp) only, and these change only when a position is won: a loss, a retry, the app closed give the same level at the
//   same position. The level the first try of a position past the path began on (LoopState.at / slot) stays until that position
//   is won, even when a new build puts a new level there (that one then comes later, as above).
// On false (OnDefault, until the Lead turns it on): App, Screens and Overlays use nothing of this, past the last level is
// "New Levels Soon" as before. tools/bench/u343.cs checks the rules (500 positions x 20 seeds, a build going from 100 to 120).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    // U-343: the loop's part of the save (SaveData.loop). seed: 0 = not drawn yet. at / slot: the level file the first try of
    // position `at` (1-based) began on, kept until that position is won (0 = none). wonAt / wonSlot: the last Keep positions won
    // in the loop (oldest first) and the file each one played. used: the files given in the current round of their group.
    [Serializable]
    public class LoopState
    {
        public int seed, at, slot;
        public List<int> wonAt = new List<int>(), wonSlot = new List<int>(), used = new List<int>();
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class LevelLoop
    {
        public const bool OnDefault = false;
        public static bool On = OnDefault;
        public const int FirstLooped = 21;   // 1-based: positions 1-20 teach, their levels never loop
        public const int Window = 15;        // positions back a level is not played again (while its round has another one)
        public const int Keep = 40;          // loop wins kept in the save: the window and the City Map's last pages
        public const int EasyShare = 6;      // Easy = a sixth of the Normal levels

        public const int Normal = 0, Easy = 1, Hard = 2, Super = 3, Rest = 4, Groups = 5;
        public static readonly string[] GroupName = { "normal", "easy", "hard", "super", "rest" };
        // by the tier of the position: its group first, then the ones to borrow from when it has no level
        static readonly int[][] Fallback =
        {
            new[] { Normal, Easy, Rest, Hard, Super },
            new[] { Easy, Normal, Rest, Hard, Super },
            new[] { Hard, Normal, Easy, Rest, Super },
            new[] { Super, Hard, Normal, Easy, Rest },
            new[] { Rest, Easy, Normal, Hard, Super },
        };

        static Path bound;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { bound = null; On = OnDefault; }

        // the tier of 1-based position p: Normal, Easy (tail 1), Hard (tails 4, 7), Super (round ten), Rest (tail 9)
        public static int TierAt(int p)
        {
            int d = ((p % 10) + 10) % 10;
            return d == 0 ? Super : d == 4 || d == 7 ? Hard : d == 9 ? Rest : d == 1 ? Easy : Normal;
        }

        // a fixed 32-bit hash of (seed, p): the same draw on every phone and every run
        public static uint Mix(int seed, int p)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u + (uint)p * 0x85EBCA77u + 0x165667B1u;
                h ^= h >> 16; h *= 0x7FEB352Du; h ^= h >> 15; h *= 0x846CA68Bu; h ^= h >> 16;
                return h;
            }
        }

        // ---------------------------------------------------------------- the path as the loop sees it
        // App.levels in play order (index = position - 1); a bench can make its own from any LevelInfo list
        public sealed class Path
        {
            public readonly int n;
            public readonly int[] slots, group;   // per index: level file, group (-1 = not looped: positions 1-20)
            public readonly string[] names;
            public readonly List<int>[] members = new List<int>[Groups];   // the indices of each group, in play order
            readonly Dictionary<int, int> index = new Dictionary<int, int>();

            public Path(IList<LevelInfo> levels)
            {
                n = levels != null ? levels.Count : 0;
                slots = new int[n]; group = new int[n]; names = new string[n];
                for (int g = 0; g < Groups; g++) members[g] = new List<int>();
                var normal = new List<int>();
                for (int i = 0; i < n; i++)
                {
                    var li = levels[i];
                    group[i] = -1;
                    if (li == null) continue;
                    slots[i] = li.slot; names[i] = li.name;
                    if (!index.ContainsKey(li.slot)) index[li.slot] = i;
                    if (i + 1 < FirstLooped) continue;
                    int g = li.boss ? Super : li.hard ? Hard : li.tier == "R" ? Rest : Normal;
                    if (g == Normal) normal.Add(i);
                    else { group[i] = g; members[g].Add(i); }
                }
                int easy = normal.Count >= 2 ? Math.Max(1, (normal.Count + EasyShare / 2) / EasyShare) : 0;
                for (int k = 0; k < normal.Count; k++)
                {
                    int g = k < easy ? Easy : Normal;
                    group[normal[k]] = g; members[g].Add(normal[k]);
                }
            }

            // index of level file slot on the path, -1 = not in this build
            public int IndexOf(int slot) { int i; return index.TryGetValue(slot, out i) ? i : -1; }

            // the group position p draws from: its tier's, else the first of Fallback with a level; -1 = no level past 20
            public int GroupAt(int p)
            {
                foreach (int g in Fallback[TierAt(p)]) if (members[g].Count > 0) return g;
                return -1;
            }
        }

        // ---------------------------------------------------------------- the rules (pure: the bench runs them on its own state)
        // the file that position q was won with in the loop, 0 = not in the record
        public static int WonSlotAt(LoopState st, int q)
        {
            if (st == null || st.wonAt == null || st.wonSlot == null) return 0;
            int k = st.wonAt.LastIndexOf(q);
            return k >= 0 && k < st.wonSlot.Count ? st.wonSlot[k] : 0;
        }

        // what position q played, for the window: the loop's record, else the path's level there (0 = not known)
        static int PlayedAt(Path path, LoopState st, int q)
        {
            int s = WonSlotAt(st, q);
            if (s == 0 && q >= 1 && q <= path.n) s = path.slots[q - 1];
            return s;
        }

        // the levels of group g not given yet in its round; all of them when the round is over (a new round)
        static List<int> Round(Path path, LoopState st, int g)
        {
            var mem = path.members[g];
            var r = mem.FindAll(x => !st.used.Contains(path.slots[x]));
            return r.Count > 0 ? r : new List<int>(mem);
        }

        // the draw for position p past the path (p > path.n) on this state: an index into the path, -1 = empty path.
        // won(slot) = that file was won once (Save.D.bp). how: "new" (a level of the group never won), "round" (the draw),
        // "any" (no level past 20 in the build), "again" (a group of one level, played just before: tiny builds only)
        public static int Pick(Path path, LoopState st, Func<int, bool> won, int p, out string how)
        {
            how = "any";
            if (path == null || path.n == 0) return -1;
            int g0 = path.GroupAt(p);
            if (g0 < 0)
            {   // no level past 20 (test builds): any level but the one just before
                int last = PlayedAt(path, st, p - 1), r = (int)(Mix(st.seed, p) % (uint)path.n);
                return path.n > 1 && path.slots[r] == last ? (r + 1) % path.n : r;
            }
            var mem = path.members[g0];
            foreach (int x in mem) if (!won(path.slots[x])) { how = "new"; return x; }
            var recent = new HashSet<int>();
            for (int q = Math.Max(1, p - Window); q < p; q++) { int s = PlayedAt(path, st, q); if (s != 0) recent.Add(s); }
            int prev = PlayedAt(path, st, p - 1);
            var round = Round(path, st, g0);
            var from = round.FindAll(x => !recent.Contains(path.slots[x]));
            if (from.Count == 0) from = round.FindAll(x => path.slots[x] != prev);
            if (from.Count == 0)
            {   // the round's only level was played just before: another group of the tier's list that has a different one
                foreach (int g in Fallback[TierAt(p)])
                {
                    if (g == g0) continue;
                    from = path.members[g].FindAll(x => path.slots[x] != prev);
                    if (from.Count > 0) break;
                }
                if (from.Count == 0) { how = "again"; return round[0]; }
            }
            how = "round";
            return from[(int)(Mix(st.seed, p) % (uint)from.Count)];
        }

        // what 1-based position p plays when the player is on position cur (Save.D.level + 1): an index into the path, -1 = none.
        // The kept level of the position being played; else the path itself up to its end; past it a position already won plays
        // what the record says (a level of its group drawn from the seed when the record no longer has it), the others the draw.
        public static int Resolve(Path path, LoopState st, Func<int, bool> won, int cur, int p)
        {
            if (path == null || path.n == 0 || p < 1) return -1;
            if (p == cur && st != null && st.at == p && st.slot != 0) { int k = path.IndexOf(st.slot); if (k >= 0) return k; }
            if (p <= path.n) return p - 1;
            if (st == null) return -1;
            if (p < cur)
            {
                int s = WonSlotAt(st, p), k = s != 0 ? path.IndexOf(s) : -1;
                if (k >= 0) return k;
                int g = path.GroupAt(p);
                if (g < 0) return (int)(Mix(st.seed, p) % (uint)path.n);
                var mem = path.members[g];
                return mem[(int)(Mix(st.seed, p) % (uint)mem.Count)];
            }
            string how;
            return Pick(path, st, won, p, out how);
        }

        // the first try of position p past the path, the one the player is on, begins on path index i: that level is kept for p
        // until it is won. true = the state changed (a new position, not a retry)
        public static bool Begin(Path path, LoopState st, int cur, int p, int i)
        {
            if (path == null || st == null || p != cur || p <= path.n || i < 0 || i >= path.n) return false;
            if (st.at == p && st.slot == path.slots[i]) return false;
            st.at = p; st.slot = path.slots[i];
            return true;
        }

        // the first win of position p on path index i, p past the path or kept: its round, the record, the kept level goes
        public static void Won(Path path, LoopState st, int p, int i)
        {
            if (path == null || st == null || i < 0 || i >= path.n) return;
            int slot = path.slots[i], g = path.group[i];
            st.used.RemoveAll(s => path.IndexOf(s) < 0);   // files no longer in the build
            if (g >= 0)
            {
                var mem = path.members[g];
                if (mem.TrueForAll(x => st.used.Contains(path.slots[x])))   // its round was over: this one opens the next
                    foreach (int m in mem) st.used.Remove(path.slots[m]);
            }
            if (!st.used.Contains(slot)) st.used.Add(slot);
            st.wonAt.Add(p); st.wonSlot.Add(slot);
            while (st.wonAt.Count > Keep) st.wonAt.RemoveAt(0);
            while (st.wonSlot.Count > st.wonAt.Count) st.wonSlot.RemoveAt(0);
            if (st.at == p) { st.at = 0; st.slot = 0; }
        }

        // ---------------------------------------------------------------- the game's side (App.levels, Save.D)
        // App.Awake, once the levels of the build are read
        public static void Bind(IList<LevelInfo> levels) { bound = new Path(levels); }
        public static Path Bound { get { return bound; } }

        // the save's part, made on first use; seed: draw it (and write the save) if it is not drawn yet
        static LoopState State(bool seed)
        {
            if (Save.D.loop == null) Save.D.loop = new LoopState();
            var st = Save.D.loop;
            if (st.wonAt == null) st.wonAt = new List<int>();
            if (st.wonSlot == null) st.wonSlot = new List<int>();
            if (st.used == null) st.used = new List<int>();
            if (seed && st.seed == 0) { st.seed = NewSeed(); Save.Write(); }
            return st;
        }
        static int NewSeed() { int s = Guid.NewGuid().GetHashCode(); return s != 0 ? s : 1; }
        static bool WonOnce(int slot) { return SaveData.Get(Save.D.bp, slot.ToString()) > 0; }

        // what 0-based position idx plays, as an index into App.levels (Resolve on the save). -1 = off, no path or idx < 0.
        // The seed is drawn the first time a position past the path is asked for.
        public static int IndexAt(int idx)
        {
            var path = bound;
            if (!On || path == null || path.n == 0 || idx < 0) return -1;
            int p = idx + 1;
            var st = p > path.n ? State(true) : Save.D.loop;
            return Resolve(path, st, WonOnce, Save.D.level + 1, p);
        }

        // the level file 1-based position levelN plays, 0 = off (LevelData.SlotAt asks here first)
        public static int SlotAt(int levelN)
        {
            var path = bound;
            int i = IndexAt(levelN - 1);
            return path != null && i >= 0 && i < path.n ? path.slots[i] : 0;
        }

        // the position being played when it plays level file slot, else 0 (booster_refund's level)
        public static int PositionOf(int slot)
        {
            int cur = Save.D.level + 1;
            return slot > 0 && SlotAt(cur) == slot ? cur : 0;
        }

        // App.PlayRun, before Game.Begin: the first try of a position past the path keeps its level (saved at once) and sends
        // loop_level with the position and the level it plays (retries, replays and the path send nothing)
        public static void Started(int idx, int i)
        {
            var path = bound;
            if (!On || path == null || i < 0 || i >= path.n || idx + 1 <= path.n) return;
            int p = idx + 1, cur = Save.D.level + 1;
            if (p != cur) return;
            var st = State(true);
            string how; int k = Pick(path, st, WonOnce, p, out how);
            if (!Begin(path, st, cur, p, i)) return;
            Save.Write();
            if (Services.Analytics == null) return;
            int g = path.group[i];
            Services.Analytics.Event("loop_level", new Dictionary<string, object>
            {
                { "level", p }, { "slot", path.slots[i] }, { "name", path.names[i] ?? "" },
                { "group", g >= 0 ? GroupName[g] : "lesson" }, { "how", k == i ? how : "other" }
            });
        }

        // Game.Win on the first win of 0-based position idx (after Save.D.level moved on, before the save is written): a position
        // past the path, or one whose kept level was played, goes into the loop's record
        public static void NoteWin(int idx, int slot)
        {
            var path = bound;
            if (!On || path == null || idx < 0) return;
            int p = idx + 1;
            var st0 = Save.D.loop;
            bool kept = st0 != null && st0.at == p;
            if (p <= path.n && !kept) return;
            Won(path, State(true), p, path.IndexOf(slot));
        }
    }
}
