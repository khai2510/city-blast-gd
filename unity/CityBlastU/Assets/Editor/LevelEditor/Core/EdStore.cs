// U-130a level editor, data core: files. Drafts, templates and backups live in unity/level-editor/ (outside Assets: the game never sees them).
// Lxx.json is only written by Publish / Restore. A published file carries "handEdited": tools/export-levels.js refuses to overwrite it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace CityBlast.LevelEd
{
    public class EdStore
    {
        public readonly string levels, home;   // Assets/Resources/Levels, unity/level-editor
        public EdStore(string levelsDir, string homeDir) { levels = levelsDir; home = homeDir; }
        static string N(int slot) { return "L" + slot.ToString("00"); }
        public string LevelPath(int slot) { return Path.Combine(levels, N(slot) + ".json"); }
        public string DraftPath(int slot) { return Path.Combine(home, "drafts", N(slot) + ".json"); }
        public string TemplateDir { get { return Path.Combine(home, "templates"); } }
        string BackupDir { get { return Path.Combine(home, "backups"); } }

        public List<int> Slots()
        {
            var r = new SortedSet<int>();
            foreach (var dir in new[] { levels, Path.Combine(home, "drafts") }) if (Directory.Exists(dir)) foreach (var f in Directory.GetFiles(dir, "L*.json")) { int n; if (int.TryParse(Path.GetFileNameWithoutExtension(f).Substring(1), out n)) r.Add(n); }
            return r.ToList();
        }
        public bool InGame(int slot) { return File.Exists(LevelPath(slot)); }
        public bool HasDraft(int slot) { return File.Exists(DraftPath(slot)); }

        // write to a temp file, then swap it in: a crash never leaves half a level
        static void WriteSafe(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)); var tmp = path + ".tmp"; File.WriteAllText(tmp, text, new UTF8Encoding(false));
            if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
        }

        public LevelDoc Open(int slot) { return LevelDoc.Load(File.ReadAllText(HasDraft(slot) ? DraftPath(slot) : LevelPath(slot))); }
        public LevelDoc OpenGame(int slot) { return LevelDoc.Load(File.ReadAllText(LevelPath(slot))); }
        public void SaveDraft(LevelDoc d) { WriteSafe(DraftPath(d.Slot), d.Save(true, null)); }
        public void DropDraft(int slot) { if (HasDraft(slot)) { Backup(DraftPath(slot), N(slot) + "-nhap"); File.Delete(DraftPath(slot)); } }

        string Backup(string file, string name)
        {
            Directory.CreateDirectory(BackupDir); var t = DateTime.Now; string to;
            do { to = Path.Combine(BackupDir, name + "-" + t.ToString("yyyyMMdd-HHmmss") + ".json"); t = t.AddSeconds(1); } while (File.Exists(to));
            File.Copy(file, to); return to;
        }

        // "Dùng bản này": back up the live file, write the new one, drop the draft
        public string Publish(LevelDoc d)
        {
            var text = d.Save(false, DateTime.Now.ToString("yyyy-MM-dd HH:mm")); LevelDoc.Load(text);   // must read back
            string bak = InGame(d.Slot) ? Backup(LevelPath(d.Slot), N(d.Slot)) : null; WriteSafe(LevelPath(d.Slot), text);
            if (HasDraft(d.Slot)) File.Delete(DraftPath(d.Slot)); return bak;
        }

        public List<string> Backups(int slot)
        {
            if (!Directory.Exists(BackupDir)) return new List<string>();
            return Directory.GetFiles(BackupDir, N(slot) + "-2*.json").OrderByDescending(f => Path.GetFileName(f), StringComparer.Ordinal).ToList();
        }
        // back to an older file, as it was (its own mark included: an exported file is exportable again); the current one is backed up first
        public void Restore(int slot, string backup) { var t = File.ReadAllText(backup); LevelDoc.Load(t); if (InGame(slot)) Backup(LevelPath(slot), N(slot)); WriteSafe(LevelPath(slot), t); }

        public string SaveTemplate(string name, string text)
        {
            var safe = new string(name.Trim().Select(c => Path.GetInvalidFileNameChars().Contains(c) || c == '/' ? '-' : c).ToArray()); if (safe == "") safe = "mau";
            var p = Path.Combine(TemplateDir, safe + ".json"); for (int i = 2; File.Exists(p); i++) p = Path.Combine(TemplateDir, safe + " " + i + ".json"); WriteSafe(p, text); return p;
        }
        public List<string> Templates() { return Directory.Exists(TemplateDir) ? Directory.GetFiles(TemplateDir, "*.json").OrderBy(f => f).ToList() : new List<string>(); }
    }
}
