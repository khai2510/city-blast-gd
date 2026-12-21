// U-130a level editor: the mouse and keys in the Scene view. Picking is done on the document's own boxes (no colliders in the scene).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CityBlast.LevelEd
{
    public partial class LevelEditorWindow
    {
        const string DRAG = "cbLevelEdBlock";
        PaletteItem placing; bool boxing, dragging, moved; Vector2 down; Vector3 dragAt, by; float dragY;

        static Vector3 U(double[] v) { return LevelEditorPreview.U(v); }

        void OnScene(SceneView sv)
        {
            if (doc == null || EditorApplication.isPlayingOrWillChangePlaymode) return; var e = Event.current; int id = GUIUtility.GetControlID("cbLevelEd".GetHashCode(), FocusType.Passive);
            if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(id);   // a click must not pick Unity objects
            if (e.type == EventType.Repaint) Draw();
            Commands(e); Keys(e); DropFromPalette(e);
            if (placing != null) { Placing(e, id, placing); return; }
            if (sel.Count > 0 && !boxing && !dragging) MoveHandle();
            Mouse(e, id);
        }

        void Draw()
        {
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always; Handles.color = new Color(1f, 0.85f, 0.1f);
            if (wholeBuilding && sel.Count > 0)
                foreach (var g in doc.blocks.Where(b => sel.Contains(b.uid)).GroupBy(b => buildings[b.uid])) { double[] lo, hi; EdOps.Bounds(g, out lo, out hi); Box(lo, hi, by); }
            else foreach (var b in doc.blocks) if (sel.Contains(b.uid)) Wire(U(b.spawn) + by, new Vector3((float)b.h[0], (float)b.h[1], (float)b.h[2]) * 2);
            Handles.color = new Color(1f, 0.15f, 0.1f); var at = doc.Map();
            foreach (var i in issues.Take(60)) foreach (var u in new[] { i.a, i.b }) { EdBlock b; if (u >= 0 && at.TryGetValue(u, out b)) Wire(U(b.spawn) + (sel.Contains(u) ? by : Vector3.zero), new Vector3((float)b.h[0], (float)b.h[1], (float)b.h[2]) * 2.02f); }
            if (boxing) { Handles.BeginGUI(); GUI.Box(Rct(down, Event.current.mousePosition), GUIContent.none, "SelectionRect"); Handles.EndGUI(); }
        }
        static void Box(double[] lo, double[] hi, Vector3 by) { Wire(U(new[] { (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2 }) + by, new Vector3((float)(hi[0] - lo[0]), (float)(hi[1] - lo[1]), (float)(hi[2] - lo[2]))); }
        static void Wire(Vector3 c, Vector3 size)   // DrawWireCube is one pixel wide: lost on a brick wall
        {
            var h = size / 2; for (int a = 0; a < 3; a++) for (int i = 0; i < 4; i++)
                { var p = h; int b = (a + 1) % 3, d = (a + 2) % 3; if ((i & 1) != 0) p[b] = -p[b]; if ((i & 2) != 0) p[d] = -p[d]; var q = p; q[a] = -q[a]; Handles.DrawLine(c + p, c + q, 3f); }
        }
        static Rect Rct(Vector2 a, Vector2 b) { return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)); }

        EdBlock Pick(Vector2 m, out Vector3 at, out int ax, out int sign)
        {
            var r = HandleUtility.GUIPointToWorldRay(m); double t; var b = EdOps.Ray(doc, LevelEditorPreview.File(r.origin), LevelEditorPreview.File(r.direction), out t, out ax, out sign); at = b != null ? r.GetPoint((float)t) : Vector3.zero;
            if (b == null || at.y < 0) { b = null; ax = 1; sign = 1; at = r.direction.y < -1e-4f ? r.GetPoint(-r.origin.y / r.direction.y) : new Vector3(9999, 0, 0); }
            return b;
        }

        // ------------------------------------------------------------------ select, drag on the floor plane, box select
        void Mouse(Event e, int id)
        {
            Vector3 at; int ax, sg;
            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt && HandleUtility.nearestControl == id)
            {
                var b = Pick(e.mousePosition, out at, out ax, out sg); down = e.mousePosition; GUIUtility.hotControl = id; moved = false; bool add = e.shift || e.control || e.command;
                if (b == null) { boxing = true; if (!add) sel.Clear(); }
                else
                {
                    var g = wholeBuilding ? buildings.Where(x => x.Value == buildings[b.uid]).Select(x => x.Key).ToList() : new List<int> { b.uid };
                    if (add) { if (g.All(sel.Contains)) foreach (var u in g) sel.Remove(u); else foreach (var u in g) sel.Add(u); }
                    else { if (!g.All(sel.Contains)) { sel.Clear(); foreach (var u in g) sel.Add(u); } dragging = true; dragAt = at; dragY = at.y; by = Vector3.zero; }
                }
                pendingColor = null; Repaint(); e.Use();
            }
            else if (e.type == EventType.MouseDrag && GUIUtility.hotControl == id)
            {
                if (dragging && (moved || (e.mousePosition - down).magnitude > 6))
                {
                    var r = HandleUtility.GUIPointToWorldRay(e.mousePosition); if (Mathf.Abs(r.direction.y) > 0.02f) { var p = r.GetPoint((dragY - r.origin.y) / r.direction.y); var v = p - dragAt; v.y = 0; if (v.magnitude < 200) { moved = true; Slide(v); } }
                }
                e.Use(); SceneView.RepaintAll();
            }
            else if (e.type == EventType.MouseUp && GUIUtility.hotControl == id)
            {
                GUIUtility.hotControl = 0;
                if (boxing)
                {
                    var r = Rct(down, e.mousePosition); if (r.width > 4 && r.height > 4) foreach (var b in doc.blocks) if (r.Contains(HandleUtility.WorldToGUIPoint(U(b.spawn))) && (!wholeBuilding || !b.anchor)) sel.Add(b.uid);
                    if (wholeBuilding) GrowToBuildings();
                }
                else if (dragging && moved) DropMove();
                boxing = dragging = moved = false; by = Vector3.zero; Repaint(); e.Use();
            }
        }

        void Slide(Vector3 v) { if (wholeBuilding) v.y = 0;   // a building stays on the ground
            by = U(EdOps.Snap(doc, sel, LevelEditorPreview.File(v), Grid, snapFace ? 0.3 : 0)); view.Offset(doc, sel, by); }
        void DropMove() { var v = LevelEditorPreview.File(by); by = Vector3.zero; if (v.All(x => Math.Abs(x) < 1e-5)) { view.Offset(doc, sel, Vector3.zero); return; } var s = new HashSet<int>(sel); Edit(wholeBuilding ? "Dời toà nhà" : "Dời " + s.Count + " khối", d => EdOps.Move(d, s, v[0], v[1], v[2])); }

        bool onHandle; Vector3 raw;
        void MoveHandle()
        {
            double[] lo, hi; EdOps.Bounds(doc.blocks.Where(b => sel.Contains(b.uid)), out lo, out hi); if (lo[0] > hi[0]) return; var c = U(new[] { (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2 });
            bool up = onHandle && Event.current.rawType == EventType.MouseUp; EditorGUI.BeginChangeCheck(); var p = Handles.PositionHandle(c + (onHandle ? raw : Vector3.zero), Quaternion.identity);
            if (EditorGUI.EndChangeCheck()) { onHandle = true; raw = p - c; Slide(Clean(raw)); }
            if (up) { onHandle = false; raw = Vector3.zero; DropMove(); Repaint(); }
        }
        static Vector3 Clean(Vector3 v) { for (int a = 0; a < 3; a++) if (Mathf.Abs(v[a]) < 1e-3f) v[a] = 0; return v; }   // an axis that was not dragged must not snap

        // ------------------------------------------------------------------ new blocks
        void Placing(Event e, int id, PaletteItem it)
        {
            Vector3 at; int ax, sg; var host = Pick(e.mousePosition, out at, out ax, out sg); if (at.x > 9000) return; var c = EdOps.PlaceOn(doc, it.h, LevelEditorPreview.File(at), host, ax, sg, Grid);
            if (it.anchor) { host = null; c[1] = -it.h[1]; }   // a foundation lies just under the ground, as in every level
            if (e.type == EventType.Repaint) { Handles.zTest = UnityEngine.Rendering.CompareFunction.Always; Handles.color = new Color(0.3f, 1f, 0.4f); Wire(U(c), new Vector3((float)it.h[0], (float)it.h[1], (float)it.h[2]) * 2); }
            if (e.type == EventType.MouseMove) SceneView.RepaintAll();
            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt) { Put(it, c, host); if (!e.shift) placing = null; GUIUtility.hotControl = id; e.Use(); }
            if (e.type == EventType.MouseUp && GUIUtility.hotControl == id) { GUIUtility.hotControl = 0; e.Use(); }
        }

        void DropFromPalette(Event e)
        {
            if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return; var it = DragAndDrop.GetGenericData(DRAG) as PaletteItem; if (it == null) return;
            Vector3 at; int ax, sg; var host = Pick(e.mousePosition, out at, out ax, out sg); DragAndDrop.visualMode = at.x > 9000 ? DragAndDropVisualMode.Rejected : DragAndDropVisualMode.Copy;
            if (e.type == EventType.DragPerform && at.x < 9000) { DragAndDrop.AcceptDrag(); var c = EdOps.PlaceOn(doc, it.h, LevelEditorPreview.File(at), host, ax, sg, Grid); if (it.anchor) { host = null; c[1] = -it.h[1]; } Put(it, c, host); DragAndDrop.SetGenericData(DRAG, null); }
            e.Use();
        }

        // on a block: joins that building; on the ground: joins the selected building's foundation, or starts a new building
        void Put(PaletteItem it, double[] c, EdBlock host)
        {
            var d = doc.Clone(); string bid = null;
            if (host != null) bid = host.bid;
            else if (!it.anchor)
            {   // standing on somebody's foundation
                var b = d.blocks.FirstOrDefault(x => x.anchor && Math.Abs(x.Top - (c[1] - it.h[1])) < 0.03 && c[0] > x.Lo(0) && c[0] < x.Hi(0) && c[2] > x.Lo(2) && c[2] < x.Hi(2)); if (b != null) { bid = b.bid; host = b; }
            }
            if (bid == null && !(host != null && host.keep)) bid = EdOps.NewBid(d);
            int f = EdOps.FloorAt(d, bid, c[1]); if (host != null && !host.anchor && it.h[1] > 0.6 && c[1] - it.h[1] > host.Top - 0.05 && host.h[1] < 0.6) f = host.floor + 1;   // a pillar on a deck: the next storey
            EdBlock nb; try { nb = EdOps.Add(d, lib, it, c, bid, f); if (host != null && host.keep && !it.prop) nb.keep = true; } catch (Exception x) { Say("Không đặt được: " + x.Message, true); return; }
            sel.Clear(); sel.Add(nb.uid); Commit(d, "Đặt " + it.name + " (nhà " + (bid ?? "xanh") + ")");
        }

        // ------------------------------------------------------------------ keys
        void Commands(Event e)
        {
            if (e.type != EventType.ValidateCommand && e.type != EventType.ExecuteCommand) return; string c = e.commandName; bool run = e.type == EventType.ExecuteCommand;
            if (c == "Delete" || c == "SoftDelete") { if (run) DeleteSel(); e.Use(); }
            else if (c == "Duplicate") { if (run) Duplicate(); e.Use(); }
            else if (c == "SelectAll") { if (run) foreach (var b in doc.blocks) sel.Add(b.uid); e.Use(); }
            else if (c == "FrameSelected") { if (run) { if (sel.Count > 0) FrameSel(); else FrameAll(); } e.Use(); }
        }

        void Keys(Event e)
        {
            if (e.type != EventType.KeyDown || e.command || e.control || e.alt || Tools.viewTool == ViewTool.FPS) return;
            if (e.keyCode == KeyCode.Escape) { placing = null; sel.Clear(); Repaint(); e.Use(); return; }
            if (sel.Count == 0) return;
            if (e.keyCode == KeyCode.Delete || e.keyCode == KeyCode.Backspace) { DeleteSel(); e.Use(); }
            else if (e.keyCode == KeyCode.R) { RotateSel(1); e.Use(); }
        }

        void DeleteSel()
        {
            if (sel.Count == 0) return; var s = new HashSet<int>(sel); sel.Clear(); Edit("Xoá " + s.Count + " khối", d => EdOps.Delete(d, s));
        }

        void RotateSel(int ax) { if (sel.Count == 0) return; var d = doc.Clone(); var why = EdOps.Rotate90(d, sel, ax); if (why != null) Say(why, true); else Commit(d, ax == 1 ? "Xoay 90°" : "Đặt nằm"); }

        void Duplicate()
        {
            if (sel.Count == 0) return; double[] lo, hi; EdOps.Bounds(doc.blocks.Where(b => sel.Contains(b.uid)), out lo, out hi); double dx = Math.Ceiling((hi[0] - lo[0]) / 0.5) * 0.5 + (wholeBuilding ? 1 : 0); var d = doc.Clone(); var s = new HashSet<int>(sel);
            var map = wholeBuilding ? EdOps.CopyBuilding(d, s, dx, 0) : EdOps.Copy(d, s, dx, 0, 0, null); sel.Clear(); foreach (var u in map.Values) sel.Add(u); Commit(d, wholeBuilding ? "Nhân bản toà nhà sang phải" : "Nhân bản " + s.Count + " khối sang phải");
        }

        void Frame(IEnumerable<EdBlock> bs)
        {
            var l = bs.ToList(); var sv = SceneView.lastActiveSceneView; if (sv == null) sv = GetWindow<SceneView>(); if (l.Count == 0) return; double[] lo, hi; EdOps.Bounds(l, out lo, out hi);
            sv.in2DMode = false; sv.Frame(new Bounds(U(new[] { (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2 }), new Vector3((float)(hi[0] - lo[0]), (float)(hi[1] - lo[1]), (float)(hi[2] - lo[2]))), false); sv.Repaint();
        }
        void FrameSel() { Frame(doc.blocks.Where(b => sel.Contains(b.uid))); }
        void FrameAll() { if (doc != null) Frame(doc.blocks); }
    }
}
