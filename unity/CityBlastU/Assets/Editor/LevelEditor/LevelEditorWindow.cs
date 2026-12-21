// U-130a level editor: the window (menu City Blast > Level Editor). Panels only; mouse work in the Scene view is in LevelEditorScene.cs, the
// drawing in LevelEditorPreview.cs, play / quick check in LevelEditorPlay.cs, every edit in Core/ (no Unity there). Guide: unity/docs/level-editor.md
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CityBlast.LevelEd
{
    public partial class LevelEditorWindow : EditorWindow
    {
        [SerializeField] int openSlot = -1, tab;
        [SerializeField] bool wholeBuilding = true, snapFace = true; [SerializeField] int gridI = 1;
        static readonly float[] GRID = { 0.05f, 0.25f, 0.5f, 1f }; static readonly string[] GRIDN = { "5 cm", "25 cm", "50 cm", "1 m" };
        double Grid { get { return GRID[Mathf.Clamp(gridI, 0, 3)]; } }

        EdStore store; EdLib lib; LevelDoc doc; LevelEditorState state; readonly Dictionary<int, LevelDoc> snaps = new Dictionary<int, LevelDoc>(); int counter;
        readonly HashSet<int> sel = new HashSet<int>(); Dictionary<int, string> buildings = new Dictionary<int, string>(); List<Issue> issues = new List<Issue>();
        readonly LevelEditorPreview view = new LevelEditorPreview(); bool viewDirty;
        class Row { public int slot; public string name; public bool draft, hand, game; }
        List<Row> rows = new List<Row>(); string msg = ""; bool msgBad; readonly List<string> log = new List<string>();
        Vector2 scL, scR, scI; string tplName = ""; Texture2D phone; Vector4 phoneBox; int matI, decorI;
        GUIStyle wrap;

        [MenuItem("City Blast/Level Editor")]
        public static void Open()
        {
            bool had = HasOpenInstances<LevelEditorWindow>(); var w = GetWindow<LevelEditorWindow>("Level Editor"); w.minSize = new Vector2(560, 480); w.Show(); if (had) return;
            // first opening: the Scene on the left, this window beside it. Windows the user has docked stay where they are.
            var sv = SceneView.lastActiveSceneView; if (sv == null) sv = GetWindow<SceneView>(); float k = EditorGUIUtility.pixelsPerPoint, W = Screen.currentResolution.width / k, H = Screen.currentResolution.height / k; if (W < 1000 || H < 600) return;
            float side = Mathf.Clamp(W * 0.36f, 560, 700); if (!sv.docked) { sv.position = new Rect(8, 40, W - side - 24, H - 150); sv.Focus(); } if (!w.docked) w.position = new Rect(W - side - 8, 40, side, H - 150); w.Focus();
        }

        void OnEnable()
        {
            store = new EdStore(Path.Combine(Application.dataPath, "Resources/Levels"), LevelEditorPlay.Home);
            state = CreateInstance<LevelEditorState>(); state.hideFlags = HideFlags.HideAndDontSave;
            Undo.undoRedoPerformed += OnUndo; SceneView.duringSceneGui += OnScene; EditorApplication.playModeStateChanged += OnPlay;
            ReadLibrary(); if (openSlot >= 0 && rows.Any(r => r.slot == openSlot)) OpenLevel(openSlot, false);
        }

        void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndo; SceneView.duringSceneGui -= OnScene; EditorApplication.playModeStateChanged -= OnPlay;
            view.Clear(); if (state != null) { Undo.ClearUndo(state); DestroyImmediate(state); } if (phone != null) DestroyImmediate(phone);
        }

        void OnPlay(PlayModeStateChange c) { if (c == PlayModeStateChange.ExitingEditMode) view.Clear(); if (c == PlayModeStateChange.EnteredEditMode) { viewDirty = true; if (LevelEditorPlay.JustRan) EditorApplication.delayCall += Front; } Repaint(); }
        void Front() { LevelEditorPlay.JustRan = false; if (this == null) return; var sv = SceneView.lastActiveSceneView; if (sv != null) sv.Focus(); Focus(); }   // the Game window came to the front for the test
        void OnInspectorUpdate() { if (LevelEditorPlay.Mode != "") Repaint(); }
        void Update()
        {
            if (doc == null || EditorApplication.isPlayingOrWillChangePlaymode) return; if (view.Broken) { view.Clear(); viewDirty = true; }
            if (!viewDirty) return; viewDirty = false;
            try { view.Rebuild(doc); TintIssues(); } catch (Exception e) { Debug.LogException(e); Say("Không dựng được hình: " + e.Message, true); }
            SceneView.RepaintAll(); Repaint();
        }

        // names, marks and the material library, from every level file
        void ReadLibrary()
        {
            lib = new EdLib(); rows = new List<Row>();
            foreach (var s in store.Slots())
                try { var f = store.InGame(s) ? store.LevelPath(s) : store.DraftPath(s); var j = JV.Parse(File.ReadAllText(f)); lib.Learn(new LevelDoc { root = j }); rows.Add(new Row { slot = s, name = j.St("name"), hand = j.Has("handEdited"), draft = store.HasDraft(s), game = store.InGame(s) }); }
                catch (Exception e) { Debug.LogError("Level Editor: L" + s + ": " + e.Message); }
        }

        void Say(string s, bool bad = false) { msg = s; msgBad = bad; Repaint(); }

        // ------------------------------------------------------------------ documents
        void OpenLevel(int slot, bool frame = true)
        {
            try { Show(store.Open(slot), store.HasDraft(slot) ? "Đang mở bản nháp của màn " + slot + "." : "Đang mở màn " + slot + "."); if (frame) FrameAll(); }
            catch (Exception e) { Debug.LogException(e); Say("Không mở được màn " + slot + ": " + e.Message, true); }
        }

        void Show(LevelDoc d, string text)
        {
            doc = d; openSlot = d.Slot; sel.Clear(); placing = null; log.Clear(); snaps.Clear(); Undo.ClearUndo(state); counter++; state.rev = counter; snaps[counter] = d; if (phone != null) DestroyImmediate(phone); phone = null;
            Refresh(); Say(text);
        }

        void Refresh() { buildings = EdOps.Buildings(doc); sel.RemoveWhere(u => !buildings.ContainsKey(u)); issues = EdCheck.New(doc); viewDirty = true; }

        // every edit goes through here: a copy is changed, Undo gets a step, the draft is saved, links and mistakes are computed again
        void Edit(string what, Action<LevelDoc> f)
        {
            if (doc == null) return; var d = doc.Clone();
            try { f(d); } catch (Exception e) { Debug.LogException(e); Say("Không làm được: " + e.Message, true); return; }
            Commit(d, what);
        }

        void Commit(LevelDoc d, string what)
        {
            if (EdOps.PadOk(doc) && !EdOps.PadOk(d)) { EdOps.FitPad(d); what += ", bãi cát nới theo"; }
            Undo.IncrementCurrentGroup(); Undo.RegisterCompleteObjectUndo(state, what); state.rev = ++counter; snaps[counter] = d; doc = d; if (snaps.Count > 300) snaps.Remove(snaps.Keys.Min());
            int before = issues.Count; Refresh(); Changed(); SaveDraft(); log.Add(what); if (log.Count > 30) log.RemoveAt(0);
            if (issues.Count > before) Say(what + ". Có " + issues.Count + " chỗ sai (tô đỏ): " + issues[0].text, true); else Say(what + ".");
        }

        void OnUndo()
        {
            LevelDoc d; if (state == null || doc == null || ReferenceEquals(d = snaps.TryGetValue(state.rev, out d) ? d : null, doc)) return;
            if (d == null) { Say("Không lùi xa hơn được nữa.", true); return; }
            doc = d; Refresh(); Changed(); SaveDraft(); Say("Đã hoàn tác / làm lại.");
        }

        void Changed() { LevelEditorPlay.Stale(doc.Slot); if (phone != null) DestroyImmediate(phone); phone = null; }   // the check and the picture were of the level before this edit

        void SaveDraft()
        {
            try { store.SaveDraft(doc); var r = rows.FirstOrDefault(x => x.slot == doc.Slot); if (r == null) rows.Add(r = new Row { slot = doc.Slot, game = store.InGame(doc.Slot) }); r.draft = true; r.name = doc.Name; }
            catch (Exception e) { Say("KHÔNG LƯU ĐƯỢC NHÁP: " + e.Message, true); }
        }

        void TintIssues() { var red = new HashSet<int>(); foreach (var i in issues) { red.Add(i.a); if (i.b >= 0) red.Add(i.b); } view.Tint(red); }

        // ------------------------------------------------------------------ window
        void OnGUI()
        {
            if (wrap == null) wrap = new GUIStyle(EditorStyles.label) { wordWrap = true };
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(190))) LevelList();
                using (new EditorGUILayout.VerticalScope())
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode)
                    {
                        EditorGUILayout.HelpBox(LevelEditorPlay.Progress != "" ? LevelEditorPlay.Progress : "Unity đang Play. Dừng Play để sửa màn.", MessageType.Info);
                        if (EditorApplication.isPlaying && GUILayout.Button("Dừng, quay về chỉnh sửa", GUILayout.Height(28))) { EditorApplication.isPaused = false; EditorApplication.ExitPlaymode(); }
                    }
                    else if (doc == null) EditorGUILayout.HelpBox("Bấm một màn ở cột trái để mở.", MessageType.Info);
                    else Right();
                }
            }
        }

        void LevelList()
        {
            GUILayout.Label("Các màn", EditorStyles.boldLabel); scL = EditorGUILayout.BeginScrollView(scL);
            foreach (var r in rows)
            {
                var c = GUI.backgroundColor; if (doc != null && r.slot == doc.Slot) GUI.backgroundColor = new Color(0.45f, 0.75f, 1f);
                var t = "L" + r.slot + "  " + r.name + (r.draft ? "  ●" : "") + (r.hand ? "  ✎" : "") + (r.game ? "" : "  (mới)");
                using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode)) if (GUILayout.Button(t, EditorStyles.miniButton)) { GUI.backgroundColor = c; OpenLevel(r.slot); GUIUtility.ExitGUI(); }
                GUI.backgroundColor = c;
            }
            EditorGUILayout.EndScrollView(); GUILayout.Label("● có bản nháp   ✎ đã sửa tay", EditorStyles.miniLabel);
        }

        void Right()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                if (GUILayout.Button("↶ Hoàn tác", EditorStyles.toolbarButton)) { Undo.PerformUndo(); GUIUtility.ExitGUI(); }
                if (GUILayout.Button("↷ Làm lại", EditorStyles.toolbarButton)) { Undo.PerformRedo(); GUIUtility.ExitGUI(); }
                GUILayout.FlexibleSpace(); GUILayout.Label("Bước lưới", EditorStyles.miniLabel); gridI = EditorGUILayout.Popup(gridI, GRIDN, EditorStyles.toolbarPopup, GUILayout.Width(60)); snapFace = GUILayout.Toggle(snapFace, "Hít mặt khối", EditorStyles.toolbarButton);
                if (GUILayout.Button("Xem toàn màn", EditorStyles.toolbarButton)) FrameAll();
            }
            GUILayout.Label("L" + doc.Slot + " · " + doc.Name + " · " + doc.blocks.Count + " khối · " + doc.Tnt + " TNT", EditorStyles.boldLabel);
            tab = GUILayout.Toolbar(tab, new[] { "Toà nhà", "Khối", "Màn", "Chơi thử & Lưu" }, GUILayout.Height(26)); bool w = wholeBuilding;
            if (tab == 0) wholeBuilding = true; if (tab == 1) wholeBuilding = false; if (w != wholeBuilding) { if (wholeBuilding) GrowToBuildings(); SceneView.RepaintAll(); }
            scR = EditorGUILayout.BeginScrollView(scR);
            if (tab == 0) TabBuilding(); else if (tab == 1) TabBlock(); else if (tab == 2) TabLevel(); else TabPlay();
            EditorGUILayout.EndScrollView();
            if (issues.Count > 0)
            {
                GUILayout.Label("Chỗ sai mới tạo ra: " + issues.Count + " (tô đỏ trong Scene, bấm để tới)", EditorStyles.boldLabel); scI = EditorGUILayout.BeginScrollView(scI, GUILayout.Height(Mathf.Min(110, 22 * issues.Count + 6)));
                foreach (var i in issues.Take(40).ToList()) if (GUILayout.Button(i.text, EditorStyles.miniButton)) { sel.Clear(); sel.Add(i.a); if (i.b >= 0) sel.Add(i.b); FrameSel(); }
                EditorGUILayout.EndScrollView();
            }
            if (msg != "") EditorGUILayout.HelpBox(msg, msgBad ? MessageType.Warning : MessageType.None);
            if (view.Alive && (!view.gameLook || view.why != "")) EditorGUILayout.HelpBox(view.gameLook ? "Hình đúng khối của game, nhưng " + view.why + "." : "Đang hiện khối xem trước (đúng cỡ và màu), không phải hình của game: " + view.why, MessageType.None);
        }

        // ------------------------------------------------------------------ tab: buildings
        void TabBuilding()
        {
            GUILayout.Label("Bấm vào toà nhà trong Scene, hoặc chọn ở đây. Kéo để dời.", wrap);
            foreach (var g in buildings.GroupBy(e => e.Value).OrderBy(g => g.Key).ToList())
            {
                var bs = doc.blocks.Where(b => buildings[b.uid] == g.Key).ToList(); bool on = bs.All(b => sel.Contains(b.uid)); var c = GUI.backgroundColor; if (on) GUI.backgroundColor = new Color(1f, 0.85f, 0.35f);
                if (GUILayout.Button((g.Key.Length <= 3 ? "Nhà " + g.Key : g.Key) + " · " + bs.Count + " khối · cao " + bs.Max(b => b.Top).ToString("0.0") + " m" + (bs.Any(b => b.keep) ? " · BẢO VỆ" : ""), EditorStyles.miniButton)) { if (!Event.current.shift) sel.Clear(); foreach (var b in bs) sel.Add(b.uid); FrameSel(); }
                GUI.backgroundColor = c;
            }
            EditorGUILayout.Space(); var ids = SelBuildings(); var bids = doc.blocks.Where(b => sel.Contains(b.uid) && b.bid != null).Select(b => b.bid).Distinct().ToList();
            using (new EditorGUI.DisabledScope(ids.Count == 0))
            {
                GUILayout.Label(ids.Count == 0 ? "Chưa chọn toà nào" : "Đang chọn: " + string.Join(", ", ids), EditorStyles.boldLabel);
                using (new EditorGUILayout.HorizontalScope()) { if (GUILayout.Button("Xoay 90°")) RotateSel(1); if (GUILayout.Button("Nhân bản")) Duplicate(); if (GUILayout.Button("Xoá")) DeleteSel(); }
                using (new EditorGUI.DisabledScope(bids.Count != 1)) using (new EditorGUILayout.HorizontalScope())
                { if (GUILayout.Button("Thêm 1 tầng")) Try(EdOps.AddStorey(doc, bids[0], out var t), t); if (GUILayout.Button("Bớt 1 tầng")) Try(EdOps.RemoveStorey(doc, bids[0], out var t), t); }
                if (bids.Count == 1)
                {
                    int k = EdOps.BaseKind(doc, bids[0]); if (k < 0) k = 0; int n = EditorGUILayout.Popup(new GUIContent("Khi mất trụ tầng trệt", "Luật đổ của toà nhà, có sẵn trong game"), k, EdOps.BaseNames);
                    if (n != k) { var d = doc.Clone(); if (EdOps.SetBase(d, bids[0], n)) Commit(d, "Nhà " + bids[0] + ": " + EdOps.BaseNames[n].ToLower()); else Say("Nhà " + bids[0] + " không có trụ đứng ở tầng trệt nên không đặt được luật này.", true); }
                }
                bool keep = ids.Count > 0 && doc.blocks.Where(b => sel.Contains(b.uid) && !b.prop).All(b => b.keep), kn = EditorGUILayout.ToggleLeft("Nhà cần bảo vệ (tô xanh, làm hỏng là thua)", keep);
                if (kn != keep) { var s = new HashSet<int>(sel); Edit(kn ? "Đánh dấu nhà bảo vệ" : "Bỏ bảo vệ", d => EdOps.SetKeep(d, s, kn, null)); }
                using (new EditorGUILayout.HorizontalScope())
                {
                    tplName = EditorGUILayout.TextField("Lưu thành mẫu, tên", tplName);
                    if (GUILayout.Button("Lưu mẫu", GUILayout.Width(80))) { var p = store.SaveTemplate(tplName == "" ? doc.Name + " " + string.Join("+", ids) : tplName, EdOps.MakeTemplate(doc, sel, tplName == "" ? doc.Name : tplName)); tplName = ""; Say("Đã lưu mẫu " + Path.GetFileNameWithoutExtension(p) + "."); }
                }
            }
            EditorGUILayout.Space(); GUILayout.Label("Mẫu toà nhà", EditorStyles.boldLabel); var ts = store.Templates(); if (ts.Count == 0) GUILayout.Label("Chưa có mẫu. Chọn một toà rồi bấm Lưu mẫu.", wrap);
            foreach (var t in ts) using (new EditorGUILayout.HorizontalScope())
                { GUILayout.Label(Path.GetFileNameWithoutExtension(t)); if (GUILayout.Button("Thả vào màn này", GUILayout.Width(120))) DropTemplate(t); if (GUILayout.Button("Màn mới từ mẫu", GUILayout.Width(120))) { NewLevel(t); GUIUtility.ExitGUI(); } }
            if (GUILayout.Button("Màn mới trống")) { NewLevel(null); GUIUtility.ExitGUI(); }
        }

        List<string> SelBuildings() { return sel.Where(buildings.ContainsKey).Select(u => buildings[u]).Distinct().OrderBy(x => x).ToList(); }
        void GrowToBuildings() { var ids = new HashSet<string>(SelBuildings()); foreach (var e in buildings) if (ids.Contains(e.Value)) sel.Add(e.Key); }
        void Try(LevelDoc d, string what) { if (d == null) Say(what, true); else Commit(d, what); }

        // clear of everything that stands: to the right of the level
        void DropTemplate(string path)
        {
            try
            {
                var t = JV.Parse(File.ReadAllText(path)); double w = t["blocks"].arr.Max(b => b.Ds("spawn")[0] + b.Ds("h")[0]); double[] lo, hi; var d = doc.Clone(); double x = 0, z = 0; if (d.blocks.Count > 0) { EdOps.Bounds(d.blocks, out lo, out hi); x = Math.Ceiling(hi[0] + w + 0.5); z = Math.Round((lo[2] + hi[2]) / 2); }
                var added = EdOps.Insert(d, t, x, z); Commit(d, "Thả mẫu " + Path.GetFileNameWithoutExtension(path) + " bên phải màn, hãy kéo vào chỗ"); sel.Clear(); foreach (var u in added) sel.Add(u); tab = 0; FrameSel();
            }
            catch (Exception e) { Say("Không thả được mẫu: " + e.Message, true); }
        }

        void NewLevel(string template)
        {
            int slot = store.Slots().DefaultIfEmpty(0).Max() + 1; var like = doc ?? store.OpenGame(1); var d = EdOps.NewLevel(like, slot, "Màn " + slot);
            try { if (template != null) { EdOps.Insert(d, JV.Parse(File.ReadAllText(template)), 0, 0); EdOps.FitPad(d); } } catch (Exception e) { Say("Mẫu hỏng: " + e.Message, true); return; }
            Show(d, "Màn mới L" + slot + ". Chỉ vào game khi bấm Dùng bản này."); SaveDraft(); FrameAll();
        }

        // ------------------------------------------------------------------ tab: blocks
        void TabBlock()
        {
            GUILayout.Label("Bấm một loại rồi bấm vào chỗ đặt trong Scene, hoặc kéo thả vào Scene. Giữ Shift để đặt nhiều. Esc để thôi.", wrap);
            foreach (var g in EdLib.Items.GroupBy(i => i.cat)) using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(g.Key, GUILayout.Width(48));
                    foreach (var it in g)
                    {
                        var r = GUILayoutUtility.GetRect(new GUIContent(it.name), EditorStyles.miniButton); var e = Event.current; var c = GUI.backgroundColor; if (placing == it) GUI.backgroundColor = new Color(0.5f, 1f, 0.5f);
                        if (e.type == EventType.MouseDrag && r.Contains(e.mousePosition)) { DragAndDrop.PrepareStartDrag(); DragAndDrop.objectReferences = new UnityEngine.Object[0]; DragAndDrop.SetGenericData(DRAG, it); DragAndDrop.StartDrag(it.name); placing = null; GUIUtility.hotControl = 0; e.Use(); }
                        if (GUI.Button(r, it.name, EditorStyles.miniButton)) { placing = placing == it ? null : it; if (placing != null) { Say("Bấm vào mặt khối hoặc mặt đất để đặt " + it.name + "."); if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.Focus(); } }
                        GUI.backgroundColor = c;
                    }
                }
            EditorGUILayout.Space(); var bs = doc.blocks.Where(b => sel.Contains(b.uid)).ToList(); if (bs.Count == 0) { GUILayout.Label("Bấm vào một khối trong Scene để sửa. Shift + bấm hoặc kéo khung để chọn nhiều.", wrap); return; }
            var s = new HashSet<int>(sel); var b0 = bs[0]; GUILayout.Label(bs.Count == 1 ? EdCheck.Label(doc, b0) : "Đang chọn " + bs.Count + " khối", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope()) { if (GUILayout.Button("Xoay 90°")) RotateSel(1); if (GUILayout.Button("Đặt nằm")) RotateSel(2); if (GUILayout.Button("Nhân bản")) Duplicate(); if (GUILayout.Button("Xoá")) DeleteSel(); }
            if (bs.Count == 1)
            {
                EditorGUI.BeginChangeCheck(); var p = Vec("Vị trí (trái-phải, đáy cao, trước-sau)", new Vector3((float)b0.spawn[0], (float)b0.Bottom, -(float)b0.spawn[2]));
                if (EditorGUI.EndChangeCheck()) Edit("Dời khối", d => EdOps.Move(d, s, p.x - b0.spawn[0], p.y - b0.Bottom, -p.z - b0.spawn[2]));
                EditorGUI.BeginChangeCheck(); var z = Vec("Cỡ (rộng, cao, dày) mét", new Vector3((float)b0.h[0], (float)b0.h[1], (float)b0.h[2]) * 2);
                if (EditorGUI.EndChangeCheck()) Edit("Đổi cỡ khối", d => EdOps.Resize(d, d.ByUid(b0.uid), new double[] { z.x, z.y, z.z }));
                int nl = EdPhysicsLinks(b0.uid); GUILayout.Label("Nặng " + (b0.mass / 1000).ToString("0.0") + " tấn · dính với " + nl + " khối", wrap);
            }
            // material: visible strength comes with it
            var keys = EdLib.Items.Select(i => i.key).Where(k => k != "tank" && k != "crate" && k != "base").Distinct().ToList(); matI = Mathf.Clamp(matI, 0, keys.Count - 1);
            using (new EditorGUILayout.HorizontalScope()) { matI = EditorGUILayout.Popup("Vật liệu", matI, keys.Select(EdNames.Mat).ToArray()); if (GUILayout.Button("Đổi", GUILayout.Width(50))) { var k = keys[matI]; Edit("Đổi vật liệu thành " + EdNames.Mat(k), d => { foreach (var b in d.blocks) if (s.Contains(b.uid) && !b.anchor && !b.prop) EdOps.SetMaterial(d, lib, b, k); }); } }
            Color col; ColorUtility.TryParseHtmlString(b0.color, out col); EditorGUI.BeginChangeCheck(); var nc = EditorGUILayout.ColorField(new GUIContent("Màu"), col, true, false, false); if (EditorGUI.EndChangeCheck()) pendingColor = "#" + ColorUtility.ToHtmlStringRGB(nc).ToLower();
            if (pendingColor != null) using (new EditorGUILayout.HorizontalScope()) { GUILayout.Label("Màu mới " + pendingColor); if (GUILayout.Button("Tô màu này")) { var h = pendingColor; pendingColor = null; Edit("Tô màu", d => { foreach (var b in d.blocks) if (s.Contains(b.uid)) b.color = h; }); } if (GUILayout.Button("Thôi")) pendingColor = null; }
            using (new EditorGUILayout.HorizontalScope())
            {
                decorI = EditorGUILayout.Popup("Trang trí", decorI, EdLib.DecorNames);
                if (GUILayout.Button("Gắn mặt trước", GUILayout.Width(100))) AddDecor(s, 2, 1); if (GUILayout.Button("Gắn mặt phải", GUILayout.Width(95))) AddDecor(s, 0, 1);
            }
            if (bs.Any(b => b.kd != null) && GUILayout.Button("Gỡ hết trang trí của khối đang chọn")) Edit("Gỡ trang trí", d => { foreach (var b in d.blocks) if (s.Contains(b.uid) && !d.Mat(b.key).Bo("hide")) b.kd = null; });
            var strong = bs.Where(b => !b.anchor && EdOps.HpMul(doc, b) > 1.05).ToList();
            if (strong.Count > 0) { EditorGUILayout.HelpBox(strong.Count + " khối đang bền hơn vật liệu nhìn thấy (cao nhất ×" + strong.Max(b => EdOps.HpMul(doc, b)).ToString("0.#") + "), có từ bản cũ.", MessageType.None); if (GUILayout.Button("Trả về đúng độ bền vật liệu")) Edit("Trả độ bền về đúng vật liệu", d => EdOps.PlainHp(d, s)); }
        }
        string pendingColor;
        void AddDecor(HashSet<int> s, int ax, int sign) { Edit("Gắn " + EdLib.DecorNames[decorI].ToLower(), d => { foreach (var b in d.blocks) if (s.Contains(b.uid)) EdOps.AddDecor(d, lib, b, decorI, ax, sign < 0 ? -1 : 1); }); }
        int EdPhysicsLinks(int uid) { if (!ReferenceEquals(linkDoc, doc)) { linkDoc = doc; linkN = new Dictionary<int, int>(); foreach (var l in EdPhysics.Links(doc)) foreach (var u in new[] { l.a, l.b }) { int n; linkN.TryGetValue(u, out n); linkN[u] = n + 1; } } int r; linkN.TryGetValue(uid, out r); return r; }
        LevelDoc linkDoc; Dictionary<int, int> linkN;

        static Vector3 Vec(string label, Vector3 v)
        {
            GUILayout.Label(label); using (new EditorGUILayout.HorizontalScope()) return new Vector3(EditorGUILayout.DelayedFloatField(Rd(v.x)), EditorGUILayout.DelayedFloatField(Rd(v.y)), EditorGUILayout.DelayedFloatField(Rd(v.z)));
        }
        static float Rd(float x) { return Mathf.Round(x * 1000) / 1000; }

        // ------------------------------------------------------------------ tab: level
        void TabLevel()
        {
            var nm = EditorGUILayout.DelayedTextField(new GUIContent("Tên màn", "Từ L6 tới L29 game chọn màu riêng theo tên này: đổi tên thì màn về màu gốc của khối"), doc.Name); if (nm != doc.Name && nm != "") Edit("Đổi tên màn", d => d.Set("name", JV.S(nm)));
            int t = EditorGUILayout.IntSlider("Số TNT", pendTnt >= 0 ? pendTnt : doc.Tnt, 1, 40); if (t != doc.Tnt) pendTnt = t; else pendTnt = -1;
            if (pendTnt >= 0 && Event.current.type == EventType.Repaint && GUIUtility.hotControl == 0) { int n = pendTnt; pendTnt = -1; EditorApplication.delayCall += () => Edit("Số TNT: " + doc.Tnt + " → " + n, d => EdOps.SetTnt(d, n)); }
            int tg = Mathf.RoundToInt((float)doc.root.D("target", 0.85) * 100), tn = EditorGUILayout.DelayedIntField("Điểm để thắng (%)", tg); if (tn != tg) Edit("Điểm để thắng: " + tn + " %", d => d.Set("target", JV.N(Mathf.Clamp(tn, 10, 100) / 100.0)));
            int mw = doc.root.I("maxWaves", 99); bool lim = mw < 99, l2 = EditorGUILayout.Toggle("Giới hạn số đợt nổ", lim); if (l2 != lim) Edit(l2 ? "Giới hạn 3 đợt nổ" : "Bỏ giới hạn số đợt", d => d.Set("maxWaves", JV.N(l2 ? 3 : 99)));
            if (lim && l2) { int m2 = EditorGUILayout.DelayedIntField("Số đợt tối đa", mw); if (m2 != mw) Edit("Tối đa " + m2 + " đợt", d => d.Set("maxWaves", JV.N(Mathf.Clamp(m2, 1, 98)))); }
            int ti = Mathf.Max(0, Array.IndexOf(EdNames.TierKey, doc.Tier)), t2 = EditorGUILayout.Popup("Bậc khó (nhãn)", ti, EdNames.TierName); if (t2 != ti) Edit("Bậc khó: " + EdNames.TierName[t2], d => EdOps.SetTier(d, EdNames.TierKey[t2]));
            int v = ((int)Math.Round(doc.root.D("yaw") / (Math.PI / 2)) % 4 + 4) % 4, v2 = EditorGUILayout.Popup("Góc nhìn mở màn", v, new[] { "Hướng 1 (gốc)", "Hướng 2 (xoay 90°)", "Hướng 3 (xoay 180°)", "Hướng 4 (xoay 270°)" }); if (v2 != v) Edit("Góc nhìn: hướng " + (v2 + 1), d => d.Set("yaw", JV.N(EdPhysics.R4(v2 * Math.PI / 2))));
            if (doc.blocks.Any(b => b.keep && !b.anchor)) { var kn = EditorGUILayout.DelayedTextField("Tên nhà bảo vệ (tiếng Anh)", doc.root.St("keepName") ?? ""); if (kn != (doc.root.St("keepName") ?? "") && kn != "") Edit("Tên nhà bảo vệ", d => d.Set("keepName", JV.S(kn))); }
            using (new EditorGUILayout.HorizontalScope()) { GUILayout.Label(EdOps.PadOk(doc) ? "Bãi cát: vừa" : "Bãi cát: công trình đang tràn ra ngoài"); if (GUILayout.Button("Vừa bãi cát", GUILayout.Width(100))) Edit("Chỉnh bãi cát vừa công trình", EdOps.FitPad); }
            EditorGUILayout.Space(); GUILayout.Label("Chỉnh nhanh độ khó", EditorStyles.boldLabel); GUILayout.Label("Mỗi lần bấm đổi đúng một thứ người chơi nhìn thấy được, không tăng độ bền ngầm.", wrap);
            using (new EditorGUILayout.HorizontalScope()) { if (GUILayout.Button("Dễ hơn", GUILayout.Height(28))) Try(EdOps.Easier(doc, out var w), "Dễ hơn · " + w); if (GUILayout.Button("Khó hơn", GUILayout.Height(28))) Try(EdOps.Harder(doc, out var w), "Khó hơn · " + w); }
            if (log.Count > 0) { GUILayout.Label("Đã đổi (mới nhất ở trên)", EditorStyles.boldLabel); foreach (var x in Enumerable.Reverse(log).Take(10)) GUILayout.Label("• " + x, wrap); }
        }
        int pendTnt = -1;

        // ------------------------------------------------------------------ tab: play and save
        void TabPlay()
        {
            GUILayout.Label("Mọi thay đổi tự lưu vào bản nháp. Game chỉ đổi khi bấm Dùng bản này.", wrap); int host = store.InGame(doc.Slot) ? doc.Slot : store.Slots().Where(store.InGame).DefaultIfEmpty(1).Max();
            using (new EditorGUI.DisabledScope(doc.blocks.All(b => b.anchor || b.keep || b.prop))) using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("▶ Chơi thử", GUILayout.Height(32))) { LevelEditorPlay.Start(doc, false, host); GUIUtility.ExitGUI(); }
                if (GUILayout.Button("Kiểm nhanh (dưới 1 phút)", GUILayout.Height(32))) { LevelEditorPlay.Start(doc, true, host); GUIUtility.ExitGUI(); }
                if (GUILayout.Button("Xem khung điện thoại", GUILayout.Height(32))) TakePhone();
            }
            var res = LevelEditorPlay.Result(doc.Slot); if (res != "") { EditorGUILayout.HelpBox("Kết quả Kiểm nhanh gần nhất:\n" + res, MessageType.Info); if (phone == null && !ReferenceEquals(phoneTried, doc) && Event.current.type == EventType.Repaint && view.Alive) { phoneTried = doc; EditorApplication.delayCall += TakePhone; } }
            if (phone != null)
            {
                bool ok = phoneBox.x >= 0.03f && phoneBox.y <= 0.97f && phoneBox.z >= 0.10f && phoneBox.w <= 0.90f; GUILayout.Label((ok ? "ĐẠT" : "CHƯA ĐẠT") + " · Khung hình: ngang " + Pc(phoneBox.x) + "–" + Pc(phoneBox.y) + " %, dọc " + Pc(phoneBox.z) + "–" + Pc(phoneBox.w) + " %", wrap);
                var r = GUILayoutUtility.GetRect(180, 391, GUILayout.ExpandWidth(false)); GUI.DrawTexture(r, phone, ScaleMode.ScaleToFit);
            }
            EditorGUILayout.Space();
            if (GUILayout.Button("Dùng bản này (thay màn trong game)", GUILayout.Height(32)) && EditorUtility.DisplayDialog("Dùng bản này", (store.InGame(doc.Slot) ? "Thay màn L" + doc.Slot + " trong game. Bản đang dùng được sao lưu, quay lại lúc nào cũng được." : "Thêm màn L" + doc.Slot + " vào cuối game.") + (issues.Count > 0 ? "\n\nĐANG CÓ " + issues.Count + " CHỖ SAI (tô đỏ)." : "") + (EdOps.PadOk(doc) ? "" : "\n\nCông trình đang tràn khỏi bãi cát.") + (res == "" || res.StartsWith(LevelEditorPlay.OLD) ? "\n\nChưa chạy Kiểm nhanh cho bản này." : ""), "Dùng bản này", "Thôi"))
            {
                try { store.Publish(doc); AssetDatabase.ImportAsset("Assets/Resources/Levels/L" + doc.Slot.ToString("00") + ".json", ImportAssetOptions.ForceUpdate); ReadLibrary(); Show(store.OpenGame(doc.Slot), "Màn L" + doc.Slot + " trong game đã là bản này."); }
                catch (Exception e) { Debug.LogException(e); Say("KHÔNG THAY ĐƯỢC: " + e.Message, true); }
                GUIUtility.ExitGUI();
            }
            using (new EditorGUI.DisabledScope(!store.HasDraft(doc.Slot) || !store.InGame(doc.Slot))) if (GUILayout.Button("Bỏ bản nháp, về bản trong game") && EditorUtility.DisplayDialog("Bỏ bản nháp", "Bỏ mọi thay đổi chưa dùng của L" + doc.Slot + "? Bản nháp được cất vào thư mục sao lưu.", "Bỏ nháp", "Thôi")) { store.DropDraft(doc.Slot); ReadLibrary(); OpenLevel(doc.Slot, false); GUIUtility.ExitGUI(); }
            if (!store.InGame(doc.Slot) && GUILayout.Button("Xoá màn mới này") && EditorUtility.DisplayDialog("Xoá màn mới", "Xoá màn mới L" + doc.Slot + "? Bản nháp được cất vào thư mục sao lưu.", "Xoá", "Thôi")) { store.DropDraft(doc.Slot); doc = null; openSlot = -1; sel.Clear(); issues.Clear(); view.Clear(); ReadLibrary(); GUIUtility.ExitGUI(); }
            var baks = store.Backups(doc.Slot); if (baks.Count > 0) GUILayout.Label("Bản cũ của màn này", EditorStyles.boldLabel);
            foreach (var b in baks.Take(8)) using (new EditorGUILayout.HorizontalScope())
                {
                    var f = Path.GetFileNameWithoutExtension(b); GUILayout.Label(When(f)); if (!GUILayout.Button("Quay lại bản này", GUILayout.Width(130)) || !EditorUtility.DisplayDialog("Quay lại bản cũ", "Đưa bản " + When(f) + " vào game cho L" + doc.Slot + "? Bản hiện tại (và bản nháp nếu có) được sao lưu trước.", "Quay lại", "Thôi")) continue;
                    try { int s = doc.Slot; store.DropDraft(s); store.Restore(s, b); AssetDatabase.ImportAsset("Assets/Resources/Levels/L" + s.ToString("00") + ".json", ImportAssetOptions.ForceUpdate); ReadLibrary(); OpenLevel(s, false); Say("Đã quay lại bản " + When(f) + "."); } catch (Exception e) { Say("Không quay lại được: " + e.Message, true); }
                    GUIUtility.ExitGUI();
                }
        }
        LevelDoc phoneTried;
        static string When(string f) { DateTime t; var p = f.Split('-'); return p.Length >= 3 && DateTime.TryParseExact(p[1] + p[2], "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out t) ? t.ToString("dd/MM/yyyy HH:mm:ss") : f; }
        static string Pc(float x) { return Mathf.RoundToInt(x * 100).ToString(); }
        void TakePhone() { if (this == null || doc == null || EditorApplication.isPlayingOrWillChangePlaymode) return; if (viewDirty || !view.Alive) { viewDirty = false; view.Rebuild(doc); TintIssues(); } if (phone != null) DestroyImmediate(phone); view.Tint(new HashSet<int>()); try { phone = view.Phone(out phoneBox); } catch (Exception e) { Debug.LogException(e); Say("Không chụp được khung điện thoại: " + e.Message, true); } TintIssues(); Repaint(); }
    }
}
