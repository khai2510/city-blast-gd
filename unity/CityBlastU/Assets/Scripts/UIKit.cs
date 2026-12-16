// uGUI built from code: one Screen Space Overlay canvas at the web's reference phone (393 x 852 CSS px), sprites from
// Resources/UI (the live gemart assets-p1 set), Bebas Neue for headlines and Barlow for body text, outlines as the web's
// text strokes. Every layout number in the screens is in those CSS px.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CityBlast
{
    public static class C   // colour tokens (docs/UI-STANDARDS.md, gemart)
    {
        public static readonly Color Ink = Hex("#0E2466"), Cream = Hex("#FEF5E1"), Gold = Hex("#FFCB2E"), Orange = Hex("#FD702A"),
            Body = Hex("#3A2E54"), Hard = Hex("#7A2BC4"), HardOl = Hex("#2A0B4D"), Boss = Hex("#FB8C18"), BossOl = Hex("#7A3200"),
            Green = Hex("#4DBA2F"), Blue = Hex("#2F7CF6"), Badge = Hex("#FB7418"), Ring = Hex("#FFC633"), Dim = new Color(27 / 255f, 20 / 255f, 48 / 255f, 0.6f),
            BtnOl = Hex("#14460F"), Timber = Hex("#FFD23F");
        public static Color Hex(string h) { return ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.magenta; }
    }

    public static class UI
    {
        public static Canvas canvas;
        public static RectTransform root;
        public static Font head, body, bodyBold;
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        static MonoBehaviour runner;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { canvas = null; root = null; head = body = bodyBold = null; sprites.Clear(); runner = null; toastT = null; toastBg = null; toastC = null; }

        // 9-slice borders (texture px) for the stretchable art: pills get round caps = half their height
        static Vector4 Border(string n, Texture2D t)
        {
            float h = t.height, w = t.width;
            if (n.StartsWith("btn-") && n != "btn-round" || n.StartsWith("pill-") || n.StartsWith("bar-")) return new Vector4(h / 2f, 0, h / 2f, 0);
            if (n == "panel" || n.StartsWith("panel-")) return new Vector4(48, 48, 48, 48);
            if (n.StartsWith("ribbon")) return new Vector4(w * 0.24f, 0, w * 0.24f, 0);
            if (n == "tab-on") return new Vector4(36, 36, 36, 36);
            if (n == "tabbar") return new Vector4(80, 0, 80, 70);
            if (n == "bubble") return new Vector4(50, 80, 50, 40);
            return Vector4.zero;
        }

        public static Sprite S(string name)
        {
            if (sprites.TryGetValue(name, out var s)) return s;
            var t = Resources.Load<Texture2D>(name.Contains("/") ? name : "UI/" + name);
            if (t == null) { Debug.LogWarning("UI: missing sprite " + name); t = Texture2D.whiteTexture; }
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Border(name, t));
            sprites[name] = s; return s;
        }

        public static void Init(MonoBehaviour host)
        {
            runner = host;
            head = Resources.Load<Font>("Fonts/BebasNeue"); body = Resources.Load<Font>("Fonts/Barlow-Medium"); bodyBold = Resources.Load<Font>("Fonts/Barlow-ExtraBold");
            if (head == null) head = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (body == null) body = head; if (bodyBold == null) bodyBold = body;
            var g = new GameObject("UI", typeof(RectTransform));
            UnityEngine.Object.DontDestroyOnLoad(g);
            canvas = g.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var cs = g.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(393, 852); cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; cs.matchWidthOrHeight = 0.5f;
            g.AddComponent<GraphicRaycaster>();
            root = (RectTransform)g.transform;
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
                UnityEngine.Object.DontDestroyOnLoad(es);
            }
        }

        // canvas units per screen pixel (for camera insets)
        public static float Scale { get { return canvas != null ? canvas.scaleFactor : 1f; } }
        public static Vector2 Size { get { var s = root != null ? root.rect.size : Vector2.zero; return s.x > 1 ? s : new Vector2(393, 852); } }
        public static Rect SafeCss
        {
            get { var s = Screen.safeArea; float k = 1f / Scale; return new Rect(s.x * k, s.y * k, s.width * k, s.height * k); }
        }

        // ---------------------------------------------------------------- builders
        public static RectTransform Node(string name, Transform parent)
        {
            var g = new GameObject(name, typeof(RectTransform)); g.transform.SetParent(parent, false); return (RectTransform)g.transform;
        }

        public static RectTransform Full(string name, Transform parent) { var r = Node(name, parent); Stretch(r); return r; }
        public static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }

        // anchor (0..1) + pivot + position (CSS px from the anchor) + size
        public static RectTransform Place(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? anchor; r.anchoredPosition = pos; r.sizeDelta = size; return r;
        }

        public static Image Img(string name, Transform parent, string sprite, Color? tint = null)
        {
            var r = Node(name, parent); var im = r.gameObject.AddComponent<Image>();
            if (sprite != null) { im.sprite = S(sprite); if (im.sprite.border != Vector4.zero) im.type = Image.Type.Sliced; }
            im.color = tint ?? Color.white; return im;
        }

        public static Image Rect(string name, Transform parent, Color c) { var r = Node(name, parent); var im = r.gameObject.AddComponent<Image>(); im.color = c; return im; }

        // the sliced caps follow the rect's height (pill art keeps round ends at any height)
        public static void FitSlice(Image im)
        {
            if (im.type != Image.Type.Sliced || im.sprite == null) return;
            float h = im.rectTransform.rect.height; if (h < 1) h = im.rectTransform.sizeDelta.y;
            if (h > 1) im.pixelsPerUnitMultiplier = im.sprite.rect.height / h * (100f / 100f);
        }

        public static Text Txt(string name, Transform parent, string s, float size, Color col, bool headline = true, TextAnchor a = TextAnchor.MiddleCenter, Color? outline = null, float ol = 0)
        {
            var r = Node(name, parent); var t = r.gameObject.AddComponent<Text>();
            t.font = headline ? head : bodyBold; t.fontSize = Mathf.RoundToInt(size); t.color = col; t.alignment = a; t.text = s;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
            t.resizeTextForBestFit = false;
            if (outline.HasValue && ol > 0)
            {   // the web's stroke: 4 offset outlines read as a solid rim at this size
                var o = r.gameObject.AddComponent<Outline>(); o.effectColor = outline.Value; o.effectDistance = new Vector2(ol / 2f, -ol / 2f);
                var o2 = r.gameObject.AddComponent<Outline>(); o2.effectColor = outline.Value; o2.effectDistance = new Vector2(-ol / 2f, ol / 2f);
            }
            return t;
        }

        public static Button Btn(string name, Transform parent, string sprite, string label, float fontSize, Action onClick, Color? labelCol = null, Color? ol = null)
        {
            var im = Img(name, parent, sprite);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; b.navigation = new Navigation { mode = Navigation.Mode.None };
            var cb = b.colors; cb.pressedColor = new Color(0.85f, 0.85f, 0.85f); cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.75f); b.colors = cb;
            b.onClick.AddListener(() => { if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null); if (AudioMan.I != null) AudioMan.I.Sfx("tap", 0.6f); Services.Haptics.Play("ui_tap"); onClick?.Invoke(); });
            if (label != null) { var t = Txt("label", im.transform, label, fontSize, labelCol ?? Color.white, true, TextAnchor.MiddleCenter, ol ?? C.BtnOl, 3); Stretch(t.rectTransform); }
            return b;
        }

        public static void SetLabel(Button b, string s) { var t = b.GetComponentInChildren<Text>(); if (t != null) t.text = s; }

        // a full-screen panel that eats touches (dim or clear)
        public static Image Blocker(Transform parent, Color c) { var im = Rect("blocker", parent, c); Stretch(im.rectTransform); im.raycastTarget = true; return im; }

        // ---------------------------------------------------------------- tiny tweens (unscaled time)
        public static Coroutine Run(IEnumerator e) { return runner.StartCoroutine(e); }

        public static IEnumerator Tween(float dur, Action<float> f)
        {
            float t = 0; while (t < dur) { f(t / dur); yield return null; t += Time.unscaledDeltaTime; } f(1f);
        }

        public static float OutCubic(float t) { return 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f); }
        public static float InOutCubic(float t) { t = Mathf.Clamp01(t); return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f; }
        public static float PopIn(float t) { return t < 0.6f ? Mathf.Lerp(0f, 1.2f, OutCubic(t / 0.6f)) : Mathf.Lerp(1.2f, 1f, (t - 0.6f) / 0.4f); }   // 0 -> 1.2 -> 1

        public static void Bump(Transform t, float k = 1.15f, float dur = 0.18f) { if (t != null) Run(Tween(dur, x => t.localScale = Vector3.one * (1f + (k - 1f) * Mathf.Sin(x * Mathf.PI)))); }

        // toast (bottom-centre bubble, 1.6 s)
        static Text toastT; static Image toastBg; static Coroutine toastC;
        public static void Toast(string s)
        {
            if (toastBg == null)
            {
                toastBg = Rect("toast", root, new Color(C.Ink.r, C.Ink.g, C.Ink.b, 0.88f)); Place(toastBg.rectTransform, new Vector2(0.5f, 0.25f), Vector2.zero, new Vector2(320, 46));
                toastBg.raycastTarget = false;
                toastT = Txt("t", toastBg.transform, "", 20, Color.white, false); Stretch(toastT.rectTransform);
            }
            toastBg.transform.SetAsLastSibling(); toastT.text = s; toastBg.gameObject.SetActive(true);
            var cg = toastBg.GetComponent<CanvasGroup>(); if (cg == null) cg = toastBg.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false;
            if (toastC != null) runner.StopCoroutine(toastC);
            toastC = Run(ToastRun(cg));
        }
        static IEnumerator ToastRun(CanvasGroup cg)
        {
            cg.alpha = 1; float t = 0; while (t < 1.6f) { t += Time.unscaledDeltaTime; yield return null; }
            yield return Tween(0.3f, x => cg.alpha = 1 - x); cg.gameObject.SetActive(false);
        }

        // coin pill (coin icon + number), used on Home, Map, Upgrades, in the level and on the lose card
        public static Text CoinPill(Transform parent, Vector2 anchor, Vector2 pos, out RectTransform rt)
        {
            var bg = Img("coins", parent, "pill-coin"); rt = bg.rectTransform; Place(rt, anchor, pos, new Vector2(120, 40)); FitSlice(bg);
            var ic = Img("ic", bg.transform, "ic-coin"); Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(-6, 0), new Vector2(44, 44), new Vector2(0, 0.5f));
            var t = Txt("n", bg.transform, Save.D.coins.ToString(), 26, C.Ink, true); Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(14, 0), new Vector2(80, 40));
            return t;
        }
    }
}
