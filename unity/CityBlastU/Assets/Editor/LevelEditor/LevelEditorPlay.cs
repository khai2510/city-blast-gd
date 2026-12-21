// U-130a level editor: "Chơi thử" and "Kiểm nhanh". Both enter Play with the draft in the level's place (LevelData.EditorDraft); Resources is
// not touched. The player's save is put back afterwards. The state is kept in SessionState / files, so a script reload does not lose it.
using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace CityBlast.LevelEd
{
    [InitializeOnLoad]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // Play starts without a domain reload here: keep the hooks
    public static class LevelEditorPlay
    {
        const string kMode = "cbLevelEd.mode", kSlot = "cbLevelEd.slot", kResult = "cbLevelEd.result", kFor = "cbLevelEd.resultSlot";
        public static string Home { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "../../level-editor")); } }
        static string RunFile { get { return Path.Combine(Home, "run", "level.json"); } }
        static string SaveBackup { get { return Path.Combine(Home, "run", "save-backup.txt"); } }
        static bool started; static double t0, tShow; static string err;
        public static string Mode { get { return SessionState.GetString(kMode, ""); } }
        public static string Progress = ""; public static bool JustRan;
        public static string Result(int slot) { return SessionState.GetString(kResult + slot, ""); }
        static string Key { get { return kResult + SessionState.GetInt(kFor, -1); } }   // one result per level

        public const string OLD = "(Màn đã sửa sau lần kiểm này)";
        public static void Stale(int slot) { var r = Result(slot); if (r != "" && !r.StartsWith(OLD)) SessionState.SetString(kResult + slot, OLD + "\n" + r); }

        static LevelEditorPlay()
        {
            EditorApplication.playModeStateChanged += Changed; EditorApplication.update += Tick;
            if (Mode != "" && EditorApplication.isPlayingOrWillChangePlaymode) Hook();
            else EditorApplication.delayCall += () => { if (!EditorApplication.isPlayingOrWillChangePlaymode) RestoreSave(); };   // Unity closed in the middle of a test
        }

        static void Hook()
        {
            string want = "Levels/L" + SessionState.GetInt(kSlot, 0).ToString("00"), text = File.ReadAllText(RunFile); LevelData.EditorDraft = p => p == want ? text : null;
        }

        // playSlot: the level it stands in for. A level that is not in the game yet borrows the last one's place.
        public static void Start(LevelDoc d, bool check, int playSlot)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Directory.CreateDirectory(Path.GetDirectoryName(RunFile)); File.WriteAllText(RunFile, d.Save(false, null));
            RestoreSave(); File.WriteAllText(SaveBackup, PlayerPrefs.GetString(Save.Key, ""));
            SessionState.SetString(kMode, check ? "check" : "play"); SessionState.SetInt(kSlot, playSlot); SessionState.SetInt(kFor, d.Slot); if (check) SessionState.SetString(Key, "");
            JustRan = true; started = false; t0 = double.MaxValue; Progress = "Đang vào Play…"; Hook(); EditorApplication.EnterPlaymode();
        }

        static void RestoreSave()
        {
            if (!File.Exists(SaveBackup)) return; var s = File.ReadAllText(SaveBackup);
            if (s == "") PlayerPrefs.DeleteKey(Save.Key); else PlayerPrefs.SetString(Save.Key, s); PlayerPrefs.Save(); File.Delete(SaveBackup);
        }

        static void Changed(PlayModeStateChange c)
        {
            if (c == PlayModeStateChange.ExitingEditMode) LevelEditorPreview.Sweep();
            if (c == PlayModeStateChange.EnteredPlayMode) { started = false; t0 = EditorApplication.timeSinceStartup; }
            if (c == PlayModeStateChange.EnteredEditMode)
            {
                if (Mode == "check" && SessionState.GetString(Key, "") == "") SessionState.SetString(Key, "Kiểm nhanh bị dừng giữa chừng, chưa có kết quả.");
                SessionState.SetString(kMode, ""); LevelData.EditorDraft = null; CityBlast.Bench.BotBench.outDir = null; Progress = ""; RestoreSave();
            }
        }

        static void Tick()
        {
            if (Mode == "" || !EditorApplication.isPlaying || App.I == null) return;
            double now = EditorApplication.timeSinceStartup;
            if (!started)
            {
                if (now - t0 < 1 || (GameObject.Find("studio") != null && now - t0 < 12)) return;   // the studio card at start-up
                int idx = App.I.levels.FindIndex(l => l.slot == SessionState.GetInt(kSlot, 0)); started = true; tShow = now; if (idx < 0) { Finish("Không tìm thấy màn trong game."); return; }
                if (Mode == "play") { App.I.PlayLevel(idx, true, true); Progress = "Đang chơi thử. Bấm nút Play lần nữa để về."; return; }
                CityBlast.Bench.BotBench.outDir = Path.Combine(Home, "check"); Application.runInBackground = true;
                Progress = CityBlast.Bench.BotBench.StartBlind((idx + 1).ToString(), 3, "level-editor"); return;
            }
            if (Mode != "check") return;
            string s;
            try { s = CityBlast.Bench.BotBench.Tick(0.3f); } catch (Exception e) { Debug.LogException(e); Finish("Kiểm nhanh lỗi: " + e.Message); return; }
            if (s.StartsWith("DONE")) { Finish(Read(s)); return; }
            if (now - tShow > 900) { CityBlast.Bench.BotBench.Stop(); Finish("Kiểm nhanh quá 15 phút nên đã dừng."); return; }
            Progress = "Đang kiểm: " + Regex.Match(s, "· ([^·\n]*) · done").Groups[1].Value;
        }

        static void Finish(string r) { SessionState.SetString(Key, r); Progress = ""; EditorApplication.isPaused = false; EditorApplication.ExitPlaymode(); }

        // BotBench's summary in plain Vietnamese
        static string Read(string s)
        {
            var g1 = Regex.Match(s, @"g1 (PASS|FAIL) ([\d.,]+)% dead (\d+)"); var pad = Regex.Match(s, @"pad (PASS|FAIL[^·\n]*)"); var er = Regex.Match(s, "ERR ([^\n]*)");
            string r = er.Success ? "LỖI khi chạy: " + er.Groups[1].Value + "\n" : "";
            r += g1.Success ? (g1.Groups[1].Value == "PASS" ? "ĐẠT" : "CHƯA ĐẠT") + " · Đứng yên 8 giây: tự đổ " + g1.Groups[2].Value + " %, " + g1.Groups[3].Value + " khối tự vỡ\n" : "CHƯA ĐẠT · Không đo được đứng yên 8 giây\n";
            if (pad.Success) r += pad.Groups[1].Value == "PASS" ? "ĐẠT · Công trình nằm trong bãi cát\n" : "CHƯA ĐẠT · Tràn ra ngoài bãi cát (tab Màn → Vừa bãi cát)\n";
            int w = 0, n = 0; string who = "";
            foreach (var p in new[] { new[] { "moi", "người mới" }, new[] { "thuong", "chơi thường" }, new[] { "gioi", "chơi giỏi" } })
            { var m = Regex.Match(s, @"\n\s+" + p[0] + @" (\d+)/(\d+)"); if (!m.Success) continue; int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value); w += a; n += b; who += (who == "" ? "" : ", ") + p[1] + " " + a + "/" + b; }
            return r + (n > 0 ? "Bot mù thắng " + Mathf.RoundToInt(100f * w / n) + " % (" + who + ")" : "Bot mù không chạy được lượt nào");
        }
    }
}
