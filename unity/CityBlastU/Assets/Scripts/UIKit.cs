// Unity-native responsive uGUI toolkit for CityBlast:
// - Screen Space Overlay Canvas using ScaleWithScreenSize (393x852, ScreenMatchMode.Expand) so every aspect ratio
//   (9:16, 19.5:9, 4:3, 16:9) always has at least 393x852 logical units with zero clipping.
// - Native Resources.Load<Sprite> (configured by CityBlastAssetPipeline) with automatic SlicedPillFitter so
//   9-sliced rounded buttons, pills, bars, and ribbons never squash or distort when resized.
// - SafeAreaFitter & ResponsiveColumn (clamped max width on tablets/desktop), ScrollList (ScrollRect + RectMask2D),
//   aspect-preserving icons, and smooth circular CartoonOutline typography.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CityBlast
{
    public static class C   // colour tokens
    {
        public static readonly Color Ink = Hex("#0E2466"), Cream = Hex("#FEF5E1"), Gold = Hex("#FFCB2E"), Orange = Hex("#FD702A"),
            Body = Hex("#3A2E54"), Hard = Hex("#7A2BC4"), HardOl = Hex("#2A0B4D"), Boss = Hex("#E04528"), BossOl = Hex("#6B1209"),
            Green = Hex("#4DBA2F"), Blue = Hex("#2F7CF6"), Badge = Hex("#FB7418"), Ring = Hex("#FFC633"),
            Dim = new Color(27 / 255f, 20 / 255f, 48 / 255f, 0.62f),
            BtnOl = Hex("#14460F"), Timber = Hex("#FFD23F");

        public static Color Hex(string h) { return ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.magenta; }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep ResetStatics behaviour
    public static class UI
    {
        public const float RefW = 393f;
        public const float RefH = 852f;
        public const float MaxContentWidth = 480f;

        public static Canvas canvas;
        public static RectTransform root;
        public const string CardFontPath = "Fonts/LilitaOne-Regular";   // U-274: single source of truth for card font (fallback -> Barlow ExtraBold)
        public static Font head, body, bodyBold, cardFont;
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        static MonoBehaviour runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            canvas = null; root = null; head = body = bodyBold = cardFont = null;
            sprites.Clear(); runner = null;
            toastT = null; toastBg = null; toastC = null; toastTopCount = 0;
            backGiftBg = null; backGiftActive = false; Motion.CoinRollActive = false;
            botFadeSpr = null; UIScrollTapGuard.BlockUntilUnscaled = 0f;
        }

        // Fallback 9-slice border calculation only used if a Texture2D has not yet been imported as Sprite
        static Vector4 FallbackBorder(string name, Texture2D t)
        {
            int slash = name.LastIndexOf('/');
            string n = slash >= 0 ? name.Substring(slash + 1) : name;
            float w = t.width, h = t.height;
            if (n == "panel" || n.StartsWith("panel-")) return new Vector4(72, 72, 72, 72);
            if (n == "tabbar") return new Vector4(104, 0, 104, 72);
            if (n == "tab-on") return new Vector4(42, 38, 42, 38);
            if (n == "bubble") return new Vector4(124, 86, 48, 44);
            if (n == "ribbon" || n == "ribbon-hard") return new Vector4(96, 0, 96, 0);
            bool isSub = n.EndsWith("-l") || n.EndsWith("-m") || n.EndsWith("-r");
            if (!isSub && n != "btn-round" && (n.StartsWith("btn-") || n.StartsWith("pill-") || n.StartsWith("bar-")))
            {
                float cap = Mathf.Min(Mathf.Round(h * 0.5f), Mathf.Floor(w * 0.45f));
                return new Vector4(cap, 0, cap, 0);
            }
            return Vector4.zero;
        }

        public static Sprite S(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (sprites.TryGetValue(name, out var cached) && cached != null) return cached;

            string path = name.Contains("/") ? name : "UI/" + name;
            var s = Resources.Load<Sprite>(path);
            if (s == null)
            {
                var t = Resources.Load<Texture2D>(path);
                if (t == null)
                {
                    Debug.LogWarning("UI: missing sprite " + path);
                    t = Texture2D.whiteTexture;
                }
                s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, FallbackBorder(name, t));
            }
            sprites[name] = s;
            return s;
        }

        public static void Init(MonoBehaviour host)
        {
            runner = host;
            head = Resources.Load<Font>("Fonts/BebasNeue");
            body = Resources.Load<Font>("Fonts/Barlow-Medium");
            bodyBold = Resources.Load<Font>("Fonts/Barlow-ExtraBold");
            cardFont = Resources.Load<Font>(CardFontPath);
            if (head == null) head = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (body == null) body = head;
            if (bodyBold == null) bodyBold = body;
            if (cardFont == null) cardFont = bodyBold;

            var g = new GameObject("UI", typeof(RectTransform));
            UnityEngine.Object.DontDestroyOnLoad(g);
            canvas = g.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var cs = g.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(RefW, RefH);
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            cs.referencePixelsPerUnit = 100f;
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;   // U-313: CartoonOutline.shader

            g.AddComponent<GraphicRaycaster>();
            root = (RectTransform)g.transform;
            Canvas.ForceUpdateCanvases();

            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
                es.AddComponent<DragThresholdSync>();   // U-321(6): density-aware ~9 pt drag threshold
                UnityEngine.Object.DontDestroyOnLoad(es);
            }
            else if (EventSystem.current.GetComponent<DragThresholdSync>() == null)
            {
                EventSystem.current.gameObject.AddComponent<DragThresholdSync>();
            }
            SyncDragThreshold();
        }

        // U-321(6): Scale EventSystem.pixelDragThreshold to ~9 pt so 6 pt tap jitter still clicks reliably on 3x iPhones
        public static void SyncDragThreshold()
        {
            var es = EventSystem.current;
            if (es == null) return;
            int px = Mathf.Clamp(Mathf.RoundToInt(9f * Scale), 12, 36);
            if (es.pixelDragThreshold != px) es.pixelDragThreshold = px;
        }

        static Sprite botFadeSpr;
        // U-321(4): Procedural bottom gradient fade sprite (opaque at bottom -> transparent at top) for Shop scroll affordance
        public static Sprite BottomFadeSprite()
        {
            if (botFadeSpr != null) return botFadeSpr;
            const int h = 32;
            var tex = new Texture2D(1, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[h];
            for (int y = 0; y < h; y++)
            {
                float u = 1f - (y / (float)(h - 1));   // y=0 is bottom (opaque), y=h-1 is top (transparent)
                float a = u * u * 0.88f;
                px[y] = new Color32(10, 28, 76, (byte)Mathf.RoundToInt(a * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            botFadeSpr = Sprite.Create(tex, new Rect(0, 0, 1, h), new Vector2(0.5f, 0.5f), 100f);
            return botFadeSpr;
        }

        public static float Scale { get { return canvas != null && canvas.scaleFactor > 0.001f ? canvas.scaleFactor : 1f; } }
        public static Vector2 Size { get { var s = root != null ? root.rect.size : Vector2.zero; return s.x > 1 ? s : new Vector2(RefW, RefH); } }
        public static float TopSafeCss { get { return (Screen.height - Screen.safeArea.yMax) / Scale; } }
        public static float BotSafeCss { get { return Screen.safeArea.yMin / Scale; } }

        public static Rect SafeCss
        {
            get { var s = Screen.safeArea; float k = 1f / Scale; return new Rect(s.x * k, s.y * k, s.width * k, s.height * k); }
        }

        // ---------------------------------------------------------------- builders
        public static RectTransform Node(string name, Transform parent)
        {
            var g = new GameObject(name, typeof(RectTransform));
            g.transform.SetParent(parent, false);
            return (RectTransform)g.transform;
        }

        public static RectTransform Full(string name, Transform parent)
        {
            var r = Node(name, parent);
            Stretch(r);
            return r;
        }

        public static void Stretch(RectTransform r, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.pivot = new Vector2(0.5f, 0.5f);
            r.offsetMin = new Vector2(left, bottom);
            r.offsetMax = new Vector2(-right, -top);
        }

        // Full safe-area container, optionally clamped horizontally for tablets / desktop landscape
        public static RectTransform SafeColumn(string name, Transform parent, float maxWidth = MaxContentWidth)
        {
            var r = Node(name, parent);
            Stretch(r);
            var f = r.gameObject.AddComponent<SafeColumnFitter>();
            f.maxWidth = maxWidth;
            f.ApplyNow();
            return r;
        }

        public static RectTransform Place(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = pivot ?? anchor;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            return r;
        }

        public static UnityEngine.UI.Image Img(string name, Transform parent, string sprite, Color? tint = null)
        {
            var r = Node(name, parent);
            var im = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            if (sprite != null)
            {
                im.sprite = S(sprite);
                if (im.sprite != null && im.sprite.border != Vector4.zero)
                {
                    im.type = UnityEngine.UI.Image.Type.Sliced;
                    // Horizontal pills / ribbons / bars keep 1:1 round endcaps at any height
                    if (im.sprite.border.y <= 0.1f && im.sprite.border.w <= 0.1f)
                        r.gameObject.AddComponent<SlicedPillFitter>();
                    else if (sprite.StartsWith("ui-k-") || sprite.StartsWith("ui-k2-"))
                        im.pixelsPerUnitMultiplier = 1.0f;   // U-274/U-287: 2x HD K0/K1/K2 card kit (PPU 200 -> 1:1 exact logical corners)
                    else if (sprite.StartsWith("ui-"))
                        im.pixelsPerUnitMultiplier = 2.0f; // crisp rounded-rect/square corners (never over-rounded stadium circles!)
                }
            }
            im.color = tint ?? Color.white;
            return im;
        }

        public static UnityEngine.UI.Image Icon(string name, Transform parent, string sprite, float inset = 0f, Color? tint = null)
        {
            var im = Img(name, parent, sprite, tint);
            im.type = UnityEngine.UI.Image.Type.Simple;
            im.preserveAspect = true;
            im.raycastTarget = false;
            Stretch(im.rectTransform, inset, inset, inset, inset);
            return im;
        }

        public static UnityEngine.UI.Image Rect(string name, Transform parent, Color c)
        {
            var r = Node(name, parent);
            var im = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            im.color = c;
            return im;
        }

        public static void FitSlice(UnityEngine.UI.Image im)
        {
            if (im == null || im.type != UnityEngine.UI.Image.Type.Sliced || im.sprite == null) return;
            var fitter = im.GetComponent<SlicedPillFitter>();
            if (fitter != null) { fitter.Refresh(); return; }
            float h = im.rectTransform.rect.height;
            if (h < 1f) h = im.rectTransform.sizeDelta.y;
            if (h > 1f) im.pixelsPerUnitMultiplier = im.sprite.rect.height / h * 100f / im.sprite.pixelsPerUnit;   // U-121b: 2x sprites are 200 ppu
        }

        // Framed 9-sliced panel that returns an inner content RectTransform padded safely inside the thick frame bezel
        public static UnityEngine.UI.Image Panel(string name, Transform parent, string sprite, Vector2 size, float ppuMul, out RectTransform inner, float padX = 24f, float padTop = 24f, float padBot = 24f)
        {
            var im = Img(name, parent, sprite);
            Place(im.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            im.pixelsPerUnitMultiplier = ppuMul;
            inner = Node("inner", im.transform);
            Stretch(inner, padX, padBot, padX, padTop);
            return im;
        }

        public static ScrollRect ScrollList(string name, Transform parent, out RectTransform content, float spacing = 12f, RectOffset padding = null)
        {
            var r = Node(name, parent);
            Stretch(r);
            var sr = r.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.08f;            // U-321(4): crisp elastic edge bounce
            sr.inertia = true;
            sr.decelerationRate = 0.09f;      // U-321(4): smooth iOS-like momentum glide
            sr.scrollSensitivity = 24f;
            r.gameObject.AddComponent<UIScrollTapGuard>();   // U-321(4): prevent accidental purchase taps during/right after scroll

            var vp = Node("viewport", r);
            Stretch(vp);
            vp.gameObject.AddComponent<RectMask2D>();
            var vpImg = vp.gameObject.AddComponent<UnityEngine.UI.Image>();
            vpImg.color = new Color(0, 0, 0, 0);
            vpImg.raycastTarget = true;

            content = Node("content", vp);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = padding ?? new RectOffset(14, 14, 10, 18);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = vp;
            sr.content = content;
            return sr;
        }

        public static UnityEngine.UI.Text Txt(string name, Transform parent, string s, float size, Color col, bool headline = true, TextAnchor a = TextAnchor.MiddleCenter, Color? outline = null, float ol = 0)
        {
            var r = Node(name, parent);
            var t = r.gameObject.AddComponent<UnityEngine.UI.Text>();
            t.font = headline ? head : bodyBold;
            t.fontSize = Mathf.RoundToInt(size);
            t.color = col;
            t.alignment = a;
            t.text = s;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.resizeTextForBestFit = false;
            if (outline.HasValue && ol > 0.1f)
            {
                // Smooth 8-direction cartoon outline with clamped thickness so letters never form blocky rectangles
                var co = r.gameObject.AddComponent<CartoonOutline>();
                co.outlineColor = outline.Value;
                co.thickness = Mathf.Clamp(ol * 0.45f, 1.2f, Mathf.Max(2.2f, size * 0.055f));
                co.shadowDrop = Mathf.Clamp(ol * 0.25f, 0.8f, 3.0f);
            }
            return t;
        }

        // U-274: Pick Lilita One when every non-whitespace glyph is supported (ignoring simple rich-text tags), else fall back to Barlow ExtraBold (never OS/Mac system fonts)
        public static Font CardFontFor(string s)
        {
            if (cardFont == null) return bodyBold != null ? bodyBold : head;
            if (string.IsNullOrEmpty(s)) return cardFont;
            bool inTag = false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == '<') { inTag = true; continue; }
                if (ch == '>') { inTag = false; continue; }
                if (inTag || char.IsWhiteSpace(ch)) continue;
                if (!cardFont.HasCharacter(ch)) return bodyBold != null ? bodyBold : cardFont;
            }
            return cardFont;
        }

        // U-274: K0 card text helper with Lilita One (fallback Barlow ExtraBold) and crisp circular outline matching k.png
        public static UnityEngine.UI.Text CardTxt(string name, Transform parent, string s, float size, Color col, TextAnchor a = TextAnchor.MiddleCenter, Color? outline = null, float strokePx = 0f, float dropPx = 0f)
        {
            var t = Txt(name, parent, s, Mathf.Max(16f, size), col, true, a, null, 0f);
            t.font = CardFontFor(s);
            t.supportRichText = true;
            if (outline.HasValue && strokePx > 0.1f)
            {
                var co = t.gameObject.AddComponent<CartoonOutline>();
                co.outlineColor = outline.Value;
                co.thickness = strokePx;
                co.shadowDrop = dropPx;
            }
            return t;
        }

        // U-287 (K2 spec.md / mk2.py lay()): 4-layer celebratory title text
        // (1) dark-brown drop shadow #4A1002 + soft black base -> (2) bright gold rim #FFB52E ->
        // (3) deep rust-red inner stroke #A32A06 -> (4) 4-stop vertical gold-to-orange gradient fill (#FFFBD0 -> #FFE23C -> #FFB40F -> #FF8A08).
        public static RectTransform CelebrateTxt(string name, Transform parent, string s, float size, float k, TextAnchor a = TextAnchor.MiddleCenter, float rotDeg = 0f, bool bestFit = false, int minFit = 18)
        {
            float fs = Mathf.Max(20f, size);
            var root = Node(name, parent);
            if (Mathf.Abs(rotDeg) > 0.01f) root.localEulerAngles = new Vector3(0f, 0f, rotDeg);

            float innerR = Mathf.Clamp(fs * 0.095f, 2.6f, 10.5f * k);
            float goldR = innerR + 4.2f * k;
            float shdR = innerR + 5.6f * k;
            float shdOffY = -5.8f * k;

            UnityEngine.UI.Text MakeLayer(string lname, Color col, Vector2 off)
            {
                var lt = Txt(lname, root, s, fs, col, true, a, null, 0f);
                lt.font = CardFontFor(s);
                lt.supportRichText = false;
                lt.horizontalOverflow = bestFit ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
                lt.verticalOverflow = bestFit ? VerticalWrapMode.Truncate : VerticalWrapMode.Overflow;
                if (bestFit) { lt.resizeTextForBestFit = true; lt.resizeTextMinSize = Mathf.Max(16, minFit); lt.resizeTextMaxSize = Mathf.RoundToInt(fs); }
                Stretch(lt.rectTransform);
                lt.rectTransform.offsetMin += off;
                lt.rectTransform.offsetMax += off;
                return lt;
            }

            // Layer 0: soft dark ambient shadow behind dark-brown extrusion (matches CSS drop-shadow(0 6px 5px rgba(0,0,0,0.6)))
            var amb = MakeLayer("amb", new Color(0f, 0f, 0f, 0.42f), new Vector2(0f, shdOffY - 4.2f * k));
            var ambCo = amb.gameObject.AddComponent<CartoonOutline>();
            ambCo.outlineColor = new Color(0f, 0f, 0f, 0.34f);
            ambCo.thickness = shdR + 2.2f * k;
            ambCo.shadowDrop = 3.2f * k;

            // Layer 1: deep brown 3D extrusion (#4A1002)
            var shd = MakeLayer("shd", C.Hex("#4A1002"), new Vector2(0f, shdOffY));
            var shdCo = shd.gameObject.AddComponent<CartoonOutline>();
            shdCo.outlineColor = C.Hex("#4A1002");
            shdCo.thickness = shdR;
            shdCo.shadowDrop = 2.4f * k;

            // Layer 2: outer luminous gold rim (#FFB52E)
            var gold = MakeLayer("gold", C.Hex("#FFB52E"), Vector2.zero);
            var goldCo = gold.gameObject.AddComponent<CartoonOutline>();
            goldCo.outlineColor = C.Hex("#FFB52E");
            goldCo.thickness = goldR;
            goldCo.shadowDrop = 0f;

            // Layer 3: inner deep rust-brown outline (#A32A06)
            var rust = MakeLayer("rust", C.Hex("#A32A06"), Vector2.zero);
            var rustCo = rust.gameObject.AddComponent<CartoonOutline>();
            rustCo.outlineColor = C.Hex("#A32A06");
            rustCo.thickness = innerR;
            rustCo.shadowDrop = 0f;

            // Layer 4: crisp 4-stop vertical gold->orange gradient fill
            var fill = MakeLayer("fill", Color.white, Vector2.zero);
            var grad = fill.gameObject.AddComponent<K2TextGradient4>();
            grad.c0 = C.Hex("#FFFBD0"); grad.p0 = 0.14f;
            grad.c1 = C.Hex("#FFE23C"); grad.p1 = 0.42f;
            grad.c2 = C.Hex("#FFB40F"); grad.p2 = 0.62f;
            grad.c3 = C.Hex("#FF8A08"); grad.p3 = 0.88f;

            return root;
        }

        public static void SetCelebrateText(RectTransform celebrateRoot, string s)
        {
            if (celebrateRoot == null) return;
            var f = CardFontFor(s);
            for (int i = 0; i < celebrateRoot.childCount; i++)
            {
                var t = celebrateRoot.GetChild(i).GetComponent<UnityEngine.UI.Text>();
                if (t != null) { t.font = f; t.text = s; }
            }
        }

        // U-287: Soft drop-shadow silhouette behind any hero/tile Image icon (matches CSS filter: drop-shadow(0 offY ...))
        public static UnityEngine.UI.Image AddIconShadow(UnityEngine.UI.Image icon, float offY = -6f, float alpha = 0.40f, Color? tint = null)
        {
            if (icon == null || icon.sprite == null || icon.transform.parent == null) return null;
            var col = tint ?? new Color(0.12f, 0.06f, 0.02f, alpha);
            col.a = alpha;
            var sh = Img(icon.name + "_shd", icon.transform.parent, null, col);
            sh.sprite = icon.sprite;
            sh.type = icon.type;
            sh.preserveAspect = icon.preserveAspect;
            sh.raycastTarget = false;
            var sr = sh.rectTransform;
            var ir = icon.rectTransform;
            sr.anchorMin = ir.anchorMin; sr.anchorMax = ir.anchorMax; sr.pivot = ir.pivot;
            sr.anchoredPosition = ir.anchoredPosition + new Vector2(0f, offY);
            sr.sizeDelta = ir.sizeDelta;
            sr.localEulerAngles = ir.localEulerAngles;
            sr.localScale = ir.localScale;
            if (icon.transform.parent.GetComponent<HorizontalOrVerticalLayoutGroup>() != null)
                sh.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            sr.SetSiblingIndex(ir.GetSiblingIndex());
            return sh;
        }

        public static UnityEngine.UI.Button Btn(string name, Transform parent, string sprite, string label, float fontSize, Action onClick, Color? labelCol = null, Color? ol = null)
        {
            var im = Img(name, parent, sprite);
            var b = im.gameObject.AddComponent<UIScrollSafeButton>();
            b.targetGraphic = im;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.gameObject.AddComponent<UIPressSpring>();
            var cb = b.colors;
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f);
            cb.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.65f);
            b.colors = cb;
            b.onClick.AddListener(() =>
            {
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                if (AudioMan.I != null) AudioMan.I.Sfx("tap");
                Services.Haptics.Play("ui_tap");
                onClick?.Invoke();
            });
            if (label != null)
            {
                var t = Txt("label", im.transform, label, fontSize, labelCol ?? Color.white, true, TextAnchor.MiddleCenter, ol ?? C.BtnOl, 3f);
                Stretch(t.rectTransform, 12f, 2f, 12f, 2f);
            }
            return b;
        }

        public static UnityEngine.UI.Button RoundBtn(string name, Transform parent, string iconSprite, float iconInset, float size, Action onClick, string bgSprite = "btn-round")
        {
            var b = Btn(name, parent, bgSprite, null, 0, onClick);
            var im = b.targetGraphic as UnityEngine.UI.Image;
            if (im != null) { im.type = UnityEngine.UI.Image.Type.Simple; im.preserveAspect = true; }
            ((RectTransform)b.transform).sizeDelta = new Vector2(size, size);
            if (!string.IsNullOrEmpty(iconSprite)) Icon("ic", b.transform, iconSprite, iconInset);
            return b;
        }

        public static void SetLabel(UnityEngine.UI.Button b, string s)
        {
            var t = b.GetComponentInChildren<UnityEngine.UI.Text>();
            if (t != null) t.text = s;
        }

        public static UnityEngine.UI.Image Blocker(Transform parent, Color c)
        {
            var im = Rect("blocker", parent, c);
            Stretch(im.rectTransform);
            im.raycastTarget = true;
            return im;
        }

        // ---------------------------------------------------------------- tiny tweens (unscaled time)
        public static Coroutine Run(IEnumerator e) { return runner != null ? runner.StartCoroutine(e) : null; }
        public static void Stop(Coroutine c) { if (runner != null && c != null) runner.StopCoroutine(c); }

        public static IEnumerator Tween(float dur, Action<float> f)
        {
            float t = 0;
            while (t < dur) { f(t / dur); yield return null; t += Time.unscaledDeltaTime; }
            f(1f);
        }

        public static float OutCubic(float t) { return 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f); }
        public static float InOutCubic(float t) { t = Mathf.Clamp01(t); return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f; }
        public static float PopIn(float t) { return t < 0.6f ? Mathf.Lerp(0f, 1.2f, OutCubic(t / 0.6f)) : Mathf.Lerp(1.2f, 1f, (t - 0.6f) / 0.4f); }

        public static void Bump(Transform t, float k = 1.15f, float dur = 0.18f)
        {
            if (t == null || (Save.D != null && Save.D.rm)) return;
            Run(Tween(dur, x => { if (t != null) t.localScale = Vector3.one * (1f + (k - 1f) * Mathf.Sin(x * Mathf.PI)); }));
        }

        // U-202: single consistent demolition % rounding across HUD, Win, Lose, and Continue cards
        // Floor with tiny epsilon avoids IEEE-754 drift (e.g. 0.46f * 100f -> 45.999996f -> 45) while never rounding 84.9% up to 85%
        public static int PctInt(float pct) { return Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(pct) * 100f + 1e-4f), 0, 100); }

        // U-251(3) + U-322: concise <=5-word booster descriptions shown on Unlock & Get More (keeps Economy.cs untouched per relay ownership)
        public static string BoosterLine(BoosterDef b)
        {
            if (b == null) return "";
            if (b.key == "wreck") return "Smash any wall · 2 hits";
            if (b.key == "net") return "Shields the blue building";
            if (b.key == "sky") return "Strikes roof from above";
            return b.line ?? "";
        }

        // toast (bottom-centre pill, or top sky while Win card is open — U-77c) — dedicated sortingOrder 20 so newly built screens/modals never cover it
        static UnityEngine.UI.Text toastT;
        static UnityEngine.UI.Image toastBg;
        static UnityEngine.UI.Image backGiftBg;   // U-272(1): illustrated Welcome Back gift banner in Home sky gap
        static bool backGiftActive;
        static Coroutine toastC;
        static int toastTopCount;

        public static bool BackGiftToastActive { get { return backGiftActive; } }
        public static bool ToastActive { get { return backGiftActive || (toastBg != null && toastBg.gameObject.activeInHierarchy); } }

        static bool TryParseBackGift(string s, out int coins, out int bstCount, out string bstIcon)
        {
            coins = 0; bstCount = 0; bstIcon = null;
            if (string.IsNullOrEmpty(s) || !s.StartsWith("Welcome back!", StringComparison.OrdinalIgnoreCase)) return false;
            var cm = System.Text.RegularExpressions.Regex.Match(s, @"\+\s*(\d+)\s*Coins", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            coins = cm.Success && int.TryParse(cm.Groups[1].Value, out var cv) ? cv : Economy.BackGiftCoins;
            int coinsEnd = cm.Success ? cm.Index + cm.Length : 0;
            if (coinsEnd > 0 && coinsEnd < s.Length)
            {
                string tail = s.Substring(coinsEnd);
                var bm = System.Text.RegularExpressions.Regex.Match(tail, @"\+\s*(\d+)\s+(.+)$");
                if (bm.Success && int.TryParse(bm.Groups[1].Value, out var bv) && bv > 0)
                {
                    string bName = bm.Groups[2].Value.Trim();
                    foreach (var b in Boosters.All)
                    {
                        if (string.Equals(bName, b.shortName, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(bName, b.name, StringComparison.OrdinalIgnoreCase)
                            || bName.IndexOf(b.shortName, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            bstCount = bv;
                            bstIcon = b.icon;
                            break;
                        }
                    }
                }
            }
            return true;
        }

        static void ApplyBackGiftPos()
        {
            if (backGiftBg == null) return;
            float k = Overlays.K1Scale();
            float colW = Mathf.Min(Size.x, MaxContentWidth);
            float topY = (Screens.I != null && Screens.I.HomeLogoBottomCss > 60f)
                ? (Screens.I.HomeLogoBottomCss + 6f * k)
                : (TopSafeCss + 236f * k);
            var rt = backGiftBg.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -topY);
            float maxClear = (Screens.I != null && Screens.I.HomeBannerClearWidthCss > 120f)
                ? Screens.I.HomeBannerClearWidthCss
                : Mathf.Max(160f * k, colW - 224f * k);
            if (rt.sizeDelta.x > maxClear) rt.sizeDelta = new Vector2(maxClear, rt.sizeDelta.y);
        }

        static void HideBackGiftPayFlyPlus(int coins)
        {
            if (root == null) return;
            string want = "+" + coins;
            for (int i = 0; i < root.childCount; i++)
            {
                var ch = root.GetChild(i);
                if (ch == null || ch.name != "plus" || !ch.gameObject.activeSelf) continue;
                var txt = ch.GetComponent<UnityEngine.UI.Text>();
                if (txt != null && txt.text == want)
                    ch.gameObject.SetActive(false);   // Hide without Destroy so App.PayFly cleanup stays safe
            }
        }

        static void ShowBackGiftToast(string raw, int coins, int bstCount, string bstIcon)
        {
            // U-299(5): Suppress duplicate floating "+200" over the Home building while keeping PayFly coin fly intact
            HideBackGiftPayFlyPlus(coins);
            if (toastBg != null) toastBg.gameObject.SetActive(false);
            if (toastT != null) toastT.text = raw ?? "";
            if (backGiftBg != null) { UnityEngine.Object.Destroy(backGiftBg.gameObject); backGiftBg = null; }

            float k = Overlays.K1Scale();
            float colW = Mathf.Min(Size.x, MaxContentWidth);
            float clearW = (Screens.I != null && Screens.I.HomeBannerClearWidthCss > 120f)
                ? Screens.I.HomeBannerClearWidthCss
                : Mathf.Max(160f * k, colW - 224f * k);
            float wantW = (bstCount > 0 ? 244f : 196f) * k;
            float bannerW = Mathf.Clamp(wantW, 184f * k, Mathf.Max(194f * k, clearW));
            float bannerH = 104f * k;

            backGiftBg = Img("backGiftToast", root, "ui-k-hex-plate");
            Overlays.ApplyK1Slice(backGiftBg, k, 1.0f);
            backGiftBg.raycastTarget = false;
            backGiftBg.rectTransform.sizeDelta = new Vector2(bannerW, bannerH);
            var tc = backGiftBg.gameObject.AddComponent<Canvas>();
            tc.overrideSorting = true;
            tc.sortingOrder = 20;
            tc.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;   // U-313: CartoonOutline.shader
            var cg = backGiftBg.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;

            // U-299(5): Larger ~32 pt reward icons, 22 pt amounts, clean vertical separation inside ui-k-hex-plate
            int titleFs = Mathf.Max(17, Mathf.RoundToInt(19f * k));
            var title = CardTxt("title", backGiftBg.transform, "Welcome back!", titleFs, C.Hex("#FFE44D"), TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.4f * k, 1.1f * k);
            title.resizeTextForBestFit = true; title.resizeTextMinSize = 16; title.resizeTextMaxSize = titleFs;
            Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 22f * k), new Vector2(bannerW - 24f * k, 24f * k));

            var row = Node("rewards", backGiftBg.transform);
            Place(row, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f * k), new Vector2(bannerW - 20f * k, 38f * k));
            var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = (bannerW < 204f ? 6f : 10f) * k;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;

            int amtFs = 22;
            float icSz = Mathf.Clamp(32.5f * k, 31f, 33f);

            // Coin reward chip (icon + amount)
            var coinGrp = Node("coinItem", row);
            coinGrp.sizeDelta = new Vector2(0f, 36f);
            var coinHlg = coinGrp.gameObject.AddComponent<HorizontalLayoutGroup>();
            coinHlg.spacing = 4f * k; coinHlg.childAlignment = TextAnchor.MiddleCenter;
            coinHlg.childControlWidth = true; coinHlg.childControlHeight = false;
            coinHlg.childForceExpandWidth = false; coinHlg.childForceExpandHeight = false;
            var coinSlot = Node("coinSlot", coinGrp);
            coinSlot.sizeDelta = new Vector2(icSz, icSz);
            var coinSlotLe = coinSlot.gameObject.AddComponent<LayoutElement>();
            coinSlotLe.preferredWidth = coinSlotLe.minWidth = icSz; coinSlotLe.preferredHeight = coinSlotLe.minHeight = icSz;
            var coinIc = Img("coinIc", coinSlot, "ic-coin");
            coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
            Place(coinIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(icSz, icSz));
            AddIconShadow(coinIc, -2f * k, 0.34f);
            var coinTxt = CardTxt("coinAmt", coinGrp, "+" + coins.ToString("N0"), amtFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 2.4f * k, 1.1f * k);
            coinTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
            coinTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            coinTxt.rectTransform.sizeDelta = new Vector2(56f, 32f);

            if (bstCount > 0 && !string.IsNullOrEmpty(bstIcon))
            {
                var bstGrp = Node("bstItem", row);
                bstGrp.sizeDelta = new Vector2(0f, 36f);
                var bstHlg = bstGrp.gameObject.AddComponent<HorizontalLayoutGroup>();
                bstHlg.spacing = 3f * k; bstHlg.childAlignment = TextAnchor.MiddleCenter;
                bstHlg.childControlWidth = true; bstHlg.childControlHeight = false;
                bstHlg.childForceExpandWidth = false; bstHlg.childForceExpandHeight = false;
                float bSz = icSz + 1f;
                var bstSlot = Node("bstSlot", bstGrp);
                bstSlot.sizeDelta = new Vector2(bSz, bSz);
                var bstSlotLe = bstSlot.gameObject.AddComponent<LayoutElement>();
                bstSlotLe.preferredWidth = bstSlotLe.minWidth = bSz; bstSlotLe.preferredHeight = bstSlotLe.minHeight = bSz;
                var bstIc = Img("bstIc", bstSlot, bstIcon);
                bstIc.type = UnityEngine.UI.Image.Type.Simple; bstIc.preserveAspect = true; bstIc.raycastTarget = false;
                Place(bstIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(bSz, bSz));
                AddIconShadow(bstIc, -2f * k, 0.34f);
                var bstTxt = CardTxt("bstAmt", bstGrp, "+" + bstCount, amtFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 2.4f * k, 1.1f * k);
                bstTxt.horizontalOverflow = HorizontalWrapMode.Overflow;
                bstTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                bstTxt.rectTransform.sizeDelta = new Vector2(28f, 32f);
            }

            backGiftBg.transform.SetAsLastSibling();
            ApplyBackGiftPos();
            backGiftBg.gameObject.SetActive(true);
            backGiftActive = true;
            if (toastC != null) Stop(toastC);
            toastC = Run(BackGiftToastRun(cg, backGiftBg.rectTransform, coins));
        }

        static IEnumerator BackGiftToastRun(CanvasGroup cg, RectTransform rt, int coins)
        {
            if (cg == null || rt == null) { backGiftActive = false; yield break; }
            HideBackGiftPayFlyPlus(coins);
            cg.alpha = 1f;
            if (Save.D == null || !Save.D.rm)
            {
                yield return Tween(0.18f, x =>
                {
                    if (rt == null) return;
                    HideBackGiftPayFlyPlus(coins);
                    ApplyBackGiftPos();
                    rt.localScale = Vector3.one * Mathf.Lerp(0.84f, 1f, Motion.OutBack(x));
                });
            }
            if (rt != null) rt.localScale = Vector3.one;
            float t = 0f;
            while (t < 3.0f)
            {
                if (cg == null || !cg.gameObject.activeSelf) { backGiftActive = false; yield break; }
                if (t < 0.25f) HideBackGiftPayFlyPlus(coins);
                ApplyBackGiftPos();
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            yield return Tween(0.32f, x =>
            {
                if (cg != null) { ApplyBackGiftPos(); cg.alpha = 1f - x; }
            });
            if (cg != null) cg.gameObject.SetActive(false);
            backGiftActive = false;
            toastC = null;
        }

        static readonly Vector3[] s_toastCorners = new Vector3[4];

        static float RectBottomFromTopCss(RectTransform target)
        {
            if (target == null || root == null || !target.gameObject.activeInHierarchy) return -1f;
            target.GetWorldCorners(s_toastCorners);
            float minLocalY = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                float ly = root.InverseTransformPoint(s_toastCorners[i]).y;
                if (ly < minLocalY) minLocalY = ly;
            }
            float h = root.rect.height > 1f ? root.rect.height : Size.y;
            return (h * 0.5f) - minLocalY;
        }

        static float LiveTopSafeCss()
        {
            float topSafe = TopSafeCss;
            if (root == null) return topSafe;
            float h = root.rect.height > 1f ? root.rect.height : Size.y;
            var fitters = root.GetComponentsInChildren<SafeColumnFitter>(false);
            for (int i = 0; i < fitters.Length; i++)
            {
                var r = fitters[i].transform as RectTransform;
                if (r != null && r.anchorMax.y < 0.999f)
                    topSafe = Mathf.Max(topSafe, (1f - r.anchorMax.y) * h);
            }
            return topSafe;
        }

        static float NonGameToastTopCss()
        {
            float topSafe = LiveTopSafeCss();
            if (root != null)
            {
                // 1) Active modal on top: measure its top bar (coin pill / close bar) so toast sits cleanly below it and above the card ribbon
                for (int i = root.childCount - 1; i >= 0; i--)
                {
                    var ch = root.GetChild(i);
                    if (!ch.gameObject.activeInHierarchy) continue;
                    string n = ch.name;
                    if (n == "toast" || n == "backGiftToast" || n == "home" || n == "map" || n == "shop" || n == "hud" || n == "fade") continue;
                    var col = ch.Find("col");
                    if (col == null || !col.gameObject.activeInHierarchy) continue;
                    var topBar = col.Find("top") as RectTransform;
                    if (topBar != null && topBar.gameObject.activeInHierarchy)
                    {
                        float bot = RectBottomFromTopCss(topBar);
                        if (bot > 20f) return bot + 8f;
                    }
                    break;
                }

                // 2) Shop (no modal covering it): sit cleanly below the fixed Shop top bar (wallet + "Shop")
                var shopT = root.Find("shop");
                if (shopT != null && shopT.gameObject.activeInHierarchy)
                {
                    var shopCol = shopT.Find("col");
                    if (shopCol != null && shopCol.gameObject.activeInHierarchy)
                    {
                        var st = shopT.Find("shopTopBar") as RectTransform;
                        float bot = RectBottomFromTopCss(st);
                        if (bot > 20f) return bot + 8f;
                    }
                }

                // 3) City Map (no modal covering it): sit cleanly below "City Map" + "Area N · Lv.X-Y" pill
                var mapT = root.Find("map");
                if (mapT != null && mapT.gameObject.activeInHierarchy)
                {
                    var mapCol = mapT.Find("col");
                    if (mapCol != null && mapCol.gameObject.activeInHierarchy)
                    {
                        var top = mapCol.Find("top");
                        var areaChip = top != null ? top.Find("mapAreaChip") as RectTransform : null;
                        float bot = RectBottomFromTopCss(areaChip);
                        if (bot > 20f) return bot + 8f;
                        return topSafe + 114f;
                    }
                }
            }
            return topSafe + 74f;
        }

        static void ApplyToastPos()
        {
            if (toastBg == null) return;
            var rt = toastBg.rectTransform;
            if (toastTopCount > 0)
            {
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                // Sit cleanly below the Win top bar (Home + Coin wallet) and above the Win card ribbon
                rt.anchoredPosition = new Vector2(0f, -(LiveTopSafeCss() + 74f));
            }
            else if (Hud.I != null && Hud.I.Visible)
            {
                // U-135 / U-183(2): during gameplay place toasts cleanly below the 85% target tag (never overlapping the % bar or 85% pill)
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -Hud.I.ToastTopCss);
            }
            else if (Screens.I != null && Screens.I.HomeVisible && Screens.I.HomeCoinPill != null && Screens.I.HomeCoinPill.gameObject.activeInHierarchy)
            {
                // F132 / U-376: On Home (no modal covering it), place toasts in the open sky gap below CITY BLAST! logo
                // instead of anchorY=0.22 where the pill sliced directly across the Level N CTA text.
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                float topY = Screens.I.HomeLogoBottomCss > 60f
                    ? (Screens.I.HomeLogoBottomCss + 4f)
                    : (LiveTopSafeCss() + 74f);
                rt.anchoredPosition = new Vector2(0f, -topY);
            }
            else
            {
                // F132 / U-376: On Map, Shop, or modals (CoinShortage/Settings/PreLevel/DailyGift), measure live header/top-bar
                // bottom so toasts sit cleanly below wallet/"Shop"/"City Map"+"Area" and never cover CTA buttons.
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -NonGameToastTopCss());
            }
        }

        public static void PushToastTop() { toastTopCount++; ApplyToastPos(); }
        public static void PopToastTop() { toastTopCount = Mathf.Max(0, toastTopCount - 1); ApplyToastPos(); }

        public static void Toast(string s)
        {
            // U-272(1): Render returning-player gift as an illustrated banner in the Home sky gap (never covering Level N button)
            if (TryParseBackGift(s, out int bgCoins, out int bgBstN, out string bgBstIcon))
            {
                ShowBackGiftToast(s, bgCoins, bgBstN, bgBstIcon);
                return;
            }
            backGiftActive = false;
            if (backGiftBg != null) backGiftBg.gameObject.SetActive(false);

            if (toastBg == null)
            {
                toastBg = Img("toast", root, "pill-level", new Color(0.14f, 0.18f, 0.36f, 0.94f));
                Place(toastBg.rectTransform, new Vector2(0.5f, 0.22f), Vector2.zero, new Vector2(348f, 42f));
                toastBg.raycastTarget = false;
                var tc = toastBg.gameObject.AddComponent<Canvas>();
                tc.overrideSorting = true;
                tc.sortingOrder = 20;
                toastT = Txt("t", toastBg.transform, "", 17, Color.white, false, TextAnchor.MiddleCenter);
                Stretch(toastT.rectTransform, 16f, 4f, 16f, 4f);
            }
            toastBg.transform.SetAsLastSibling();
            toastT.text = s ?? "";
            // U-77c: shrink single-line toasts cleanly (avoid orphan "Coins!" wrap); only wrap & grow height for very long copy
            const float maxW = 316f;
            toastT.horizontalOverflow = HorizontalWrapMode.Overflow;
            int sz = 17;
            toastT.fontSize = sz;
            float pw = toastT.preferredWidth;
            if (pw > maxW && pw > 1f)
            {
                sz = Mathf.Clamp(Mathf.FloorToInt(sz * (maxW / pw)), 13, 17);
                toastT.fontSize = sz;
                while (sz > 13 && toastT.preferredWidth > maxW) { sz--; toastT.fontSize = sz; }
            }
            bool wrap = toastT.preferredWidth > maxW;
            toastT.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            // U-202: fit pill width cleanly to message so short gameplay toasts sit compactly under the % bar without crowding HUD controls
            float pillW = wrap ? 344f : Mathf.Clamp(toastT.preferredWidth + 44f, 164f, 344f);
            toastBg.rectTransform.sizeDelta = new Vector2(pillW, wrap ? 50f : 38f);
            FitSlice(toastBg);
            ApplyToastPos();
            toastBg.gameObject.SetActive(true);
            var tcActive = toastBg.GetComponent<Canvas>();
            if (tcActive != null) { tcActive.overrideSorting = true; tcActive.sortingOrder = 20; }
            var cg = toastBg.GetComponent<CanvasGroup>();
            if (cg == null) cg = toastBg.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            if (toastC != null) Stop(toastC);
            toastC = Run(ToastRun(cg));
        }

        public static void HideToast()
        {
            if (toastC != null) { Stop(toastC); toastC = null; }
            if (toastBg != null) toastBg.gameObject.SetActive(false);
            if (backGiftBg != null) backGiftBg.gameObject.SetActive(false);
            backGiftActive = false;
        }

        static IEnumerator ToastRun(CanvasGroup cg)
        {
            if (cg == null) yield break;
            cg.alpha = 1;
            float t = 0;
            while (t < 1.6f) { if (cg == null) yield break; ApplyToastPos(); t += Time.unscaledDeltaTime; yield return null; }
            yield return Tween(0.3f, x => { if (cg != null) { ApplyToastPos(); cg.alpha = 1 - x; } });
            if (cg != null) cg.gameObject.SetActive(false);
        }

        // coin pill (coin icon + number), used on Home, Map, Upgrades, HUD, Lose card
        public static UnityEngine.UI.Text CoinPill(Transform parent, Vector2 anchor, Vector2 pos, out RectTransform rt, float width = 114f, float height = 38f)
        {
            var bg = Img("coins", parent, "pill-coin");
            rt = bg.rectTransform;
            Place(rt, anchor, pos, new Vector2(width, height));
            var ic = Img("ic", bg.transform, "ic-coin");
            ic.type = UnityEngine.UI.Image.Type.Simple;
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            float icSize = height + 4f;
            Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(-4f, 0), new Vector2(icSize, icSize), new Vector2(0, 0.5f));

            var t = Txt("n", bg.transform, Save.D.coins.ToString(), 24, C.Ink, true, TextAnchor.MiddleCenter);
            Stretch(t.rectTransform, icSize * 0.85f, 2f, 10f, 2f);
            return t;
        }
    }

    // Moves active & new toasts to the top sky band while a tall modal (e.g. Win card) is open (U-77c)
    public class ToastTopGuard : MonoBehaviour
    {
        bool pushed;
        void OnEnable() { if (!pushed) { pushed = true; UI.PushToastTop(); } }
        void OnDestroy() { if (pushed) { pushed = false; UI.PopToastTop(); } }
    }

    // Automatically keeps 9-sliced horizontal pills / ribbons / bars at exact 1:1 round endcaps at any height
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    public class SlicedPillFitter : MonoBehaviour
    {
        UnityEngine.UI.Image im;
        float lastH = -1f;
        Sprite lastSpr;

        void Awake() { im = GetComponent<UnityEngine.UI.Image>(); Refresh(); }
        void OnEnable() { Refresh(); }
        void OnRectTransformDimensionsChange() { Refresh(); }
        void LateUpdate()
        {
            if (im == null) return;
            float h = im.rectTransform.rect.height;
            if (Mathf.Abs(h - lastH) > 0.25f || im.sprite != lastSpr) Refresh();
        }

        public void Refresh()
        {
            if (im == null) im = GetComponent<UnityEngine.UI.Image>();
            if (im == null || im.sprite == null || im.type != UnityEngine.UI.Image.Type.Sliced) return;
            float h = im.rectTransform.rect.height;
            if (h < 1f) h = im.rectTransform.sizeDelta.y;
            if (h < 1f) return;
            lastH = h;
            lastSpr = im.sprite;
            im.pixelsPerUnitMultiplier = im.sprite.rect.height / h * 100f / im.sprite.pixelsPerUnit;   // U-121b: 2x sprites are 200 ppu
        }
    }

    // Keeps a UI column inside Screen.safeArea and capped to maxWidth on wide / tablet / desktop displays
    public class SafeColumnFitter : MonoBehaviour
    {
        public float maxWidth = UI.MaxContentWidth;
        Rect lastSafe;
        Vector2 lastScreen;
        float lastParentW = -1f;

        void OnEnable() { ApplyNow(); }
        void OnRectTransformDimensionsChange()
        {
            var p = transform.parent as RectTransform;
            if (p != null && Mathf.Abs(p.rect.width - lastParentW) > 0.5f) ApplyNow();
        }
        void LateUpdate()
        {
            var p = transform.parent as RectTransform;
            float pw = p != null ? p.rect.width : -1f;
            if (Screen.safeArea != lastSafe || lastScreen.x != Screen.width || lastScreen.y != Screen.height || Mathf.Abs(pw - lastParentW) > 0.5f) ApplyNow();
        }

        public void ApplyNow()
        {
            lastSafe = Screen.safeArea;
            lastScreen = new Vector2(Screen.width, Screen.height);
            var r = (RectTransform)transform;
            var parent = r.parent as RectTransform;
            if (parent == null || Screen.width <= 0 || Screen.height <= 0) return;

            float rawParentW = parent.rect.width;
            lastParentW = rawParentW;
            float xMin = lastSafe.xMin / Screen.width;
            float xMax = lastSafe.xMax / Screen.width;
            float yMin = lastSafe.yMin / Screen.height;
            float yMax = lastSafe.yMax / Screen.height;

            float parentW = rawParentW > 1f ? rawParentW : UI.Size.x;
            float safeW = parentW * (xMax - xMin);
            if (maxWidth > 0f && safeW > maxWidth)
            {
                float pad = (safeW - maxWidth) * 0.5f / parentW;
                xMin += pad;
                xMax -= pad;
            }

            r.anchorMin = new Vector2(xMin, yMin);
            r.anchorMax = new Vector2(xMax, yMax);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }
    }

    // U-131c / U-305: Shared motion rhythm & timing tokens across the whole game (durations, bounce, breathing, sheen, celebration FX; all <= 0.30 s interaction budget)
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-305: UAL0010/0013, reset explicitly below
    public static class Motion
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { CoinRollActive = false; }
        public const float PressDown = 0.09f;
        public const float PressUp = 0.14f;
        public const float PopIn = 0.28f;
        public const float ModalPopIn = 0.22f;
        public const float ModalPopOut = 0.14f;
        public const float TabSlide = 0.18f;
        public const float Transition = 0.26f;
        public const float BreathePeriod = 1.60f;
        public const float BreatheAmp = 0.030f;
        public const float SheenInterval = 3.00f;
        public const float SheenDuration = 0.58f;
        // U-305 Batch 2: Home ambient, tab slide, modal open/close & Map progression
        public const float GiftWigglePeriod = 4.00f;
        public const float GiftWiggleDur = 0.38f;
        public const float TabIconBounce = 0.18f;
        public const float TabSlideOffset = 28f;
        public const float MapNodePulsePeriod = 1.40f;
        public const float MapPathRunDur = 0.42f;
        // U-305 Batch 3: In-level TNT drop, near-win meter shake & reward fly-to-target
        public const float TntDropDur = 0.14f;
        public const float NearWinShakeDur = 0.22f;
        public const float RewardFlyDur = 0.38f;
        public const float RewardCountDur = 0.32f;
        public static bool CoinRollActive;

        // U-305 Batch 1: Celebration choreography & particle budgets
        public const float TitleSlamDur = 0.18f;
        public const float TitleGlideDur = 0.12f;
        public const float FwLaunchDur = 0.35f;
        public const float FwBurstGrowDur = 0.25f;
        public const float FwFadeFallDur = 0.80f;
        public const float FwStaggerMin = 0.40f;
        public const float FwStaggerMax = 0.70f;
        public const float ConfettiBurstMin = 2.40f;
        public const float ConfettiBurstMax = 3.30f;
        public const float ConfettiAmbientIntervalMin = 0.22f;
        public const float ConfettiAmbientIntervalMax = 0.34f;
        public const float ConfettiAmbientMin = 3.40f;
        public const float ConfettiAmbientMax = 4.60f;
        public const float WinCoinPileDur = 0.24f;
        public const float WinChestFillDur = 0.26f;
        public const float WinNextBreatheAmp = 0.025f;
        public const float WinNextBreathePeriod = 1.65f;
        public const float ChestDoubleShakeDur = 0.16f;
        public const float ChestLidPopDur = 0.26f;
        public const float ChestFlashDur = 0.28f;
        public const float UnlockPopDur = 0.26f;
        public const float RaysSpinDegPerSec = 18f;
        public const float AreaStarPopDur = 0.24f;
        public const float AreaStarStagger = 0.07f;
        public const int MaxCelebrationParticles = 96;

        public static float OutCubic(float x)
        {
            float u = 1f - Mathf.Clamp01(x);
            return 1f - u * u * u;
        }

        public static float InQuad(float x)
        {
            float u = Mathf.Clamp01(x);
            return u * u;
        }

        public static float InOutSine(float x)
        {
            return 0.5f - 0.5f * Mathf.Cos(Mathf.Clamp01(x) * Mathf.PI);
        }

        public static float OutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = Mathf.Clamp01(x) - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        public static float OutBackLite(float x)
        {
            const float c1 = 1.15f;
            const float c3 = c1 + 1f;
            float u = Mathf.Clamp01(x) - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        // U-131c: Non-blocking <= 0.26 s soft navy veil flash when transitioning Home -> Level (0 ms input delay!)
        public static void FlashTransition()
        {
            if (UI.root == null || (Save.D != null && Save.D.rm)) return;
            var veil = UI.Rect("sceneTransition", UI.root, new Color(0.05f, 0.10f, 0.24f, 0f));
            veil.raycastTarget = false;
            veil.rectTransform.SetAsLastSibling();
            UI.Stretch(veil.rectTransform);
            UI.Run(RunFlashTransition(veil));
        }

        static IEnumerator RunFlashTransition(UnityEngine.UI.Image veil)
        {
            yield return UI.Tween(Transition * 0.42f, x =>
            {
                if (veil != null) veil.color = new Color(0.05f, 0.10f, 0.24f, Mathf.Lerp(0f, 0.72f, UI.OutCubic(x)));
            });
            yield return UI.Tween(Transition * 0.58f, x =>
            {
                if (veil != null) veil.color = new Color(0.05f, 0.10f, 0.24f, Mathf.Lerp(0.72f, 0f, UI.OutCubic(x)));
            });
            if (veil != null) UnityEngine.Object.Destroy(veil.gameObject);
        }

        // U-305 Batch 2: Standardized 0.22 s modal entrance (OutBack for standard modals, softer OutCubic for empathetic Lose/OOPS)
        public static void ModalOpen(Transform card, float targetScale = 1f, bool empathetic = false)
        {
            ModalOpen(card, () => targetScale, empathetic);
        }

        // F094: Read targetScale lazily on every tween frame so SafeColumnFitter / RectHeightWatcher updates never get clobbered by a stale frame-0 scale.
        public static void ModalOpen(Transform card, System.Func<float> getTargetScale, bool empathetic = false)
        {
            if (card == null) return;
            float tgt0 = getTargetScale != null ? getTargetScale() : 1f;
            if (Save.D != null && Save.D.rm) { card.localScale = Vector3.one * tgt0; return; }
            float startFrac = empathetic ? 0.90f : 0.86f;
            card.localScale = Vector3.one * (tgt0 * startFrac);
            UI.Run(UI.Tween(ModalPopIn, x =>
            {
                if (card == null) return;
                float tgt = getTargetScale != null ? getTargetScale() : tgt0;
                float ease = empathetic ? OutCubic(x) : OutBack(x);
                card.localScale = Vector3.one * Mathf.Lerp(tgt * startFrac, tgt, ease);
            }));
        }

        // U-305 Batch 2: Non-blocking 0.14 s modal exit (renames immediately, restores backdrop guards & disables raycasts so UI/tests never stall or see stale modals)
        public static void ModalClose(GameObject root, Transform card = null)
        {
            if (root == null) return;
            foreach (var g in root.GetComponents<PopupCleanupGuard>()) g.RestoreNow();
            root.name = "_closing_" + root.name;
            var cg = root.GetComponent<CanvasGroup>();
            if (cg == null) cg = root.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
            if (Save.D != null && Save.D.rm) { UnityEngine.Object.Destroy(root); return; }
            Vector3 s0 = card != null ? card.localScale : Vector3.one;
            UI.Run(RunModalClose(root, cg, card, s0));
        }

        static IEnumerator RunModalClose(GameObject root, CanvasGroup cg, Transform card, Vector3 s0)
        {
            yield return UI.Tween(ModalPopOut, x =>
            {
                float e = InQuad(x);
                if (cg != null) cg.alpha = 1f - e;
                if (card != null) card.localScale = s0 * Mathf.Lerp(1f, 0.90f, e);
            });
            if (root != null) UnityEngine.Object.Destroy(root);
        }

        // U-305 Batch 2: 0.18 s horizontal slide + fade for tab content and 0.18 s bounce on active tab icon (0 layout drift)
        public static void TabEnter(RectTransform content, RectTransform activeIcon, float slideDir)
        {
            if (Save.D != null && Save.D.rm) return;
            if (content != null && Mathf.Abs(slideDir) > 0.01f)
            {
                var cg = content.GetComponent<CanvasGroup>();
                if (cg == null) cg = content.gameObject.AddComponent<CanvasGroup>();
                Vector2 basePos = content.anchoredPosition;
                float startX = basePos.x + slideDir * TabSlideOffset;
                content.anchoredPosition = new Vector2(startX, basePos.y);
                cg.alpha = 0.80f;
                UI.Run(UI.Tween(TabSlide, x =>
                {
                    if (content == null) return;
                    float e = OutCubic(x);
                    content.anchoredPosition = new Vector2(Mathf.Lerp(startX, basePos.x, e), basePos.y);
                    if (cg != null) cg.alpha = Mathf.Lerp(0.80f, 1f, e);
                }));
            }
            if (activeIcon != null)
            {
                activeIcon.localScale = Vector3.one;
                UI.Run(UI.Tween(TabIconBounce, x =>
                {
                    if (activeIcon == null) return;
                    float s = x < 0.45f
                        ? Mathf.Lerp(1f, 1.16f, OutCubic(x / 0.45f))
                        : Mathf.Lerp(1.16f, 1f, OutBack((x - 0.45f) / 0.55f));
                    activeIcon.localScale = new Vector3(s, s, 1f);
                }));
            }
        }

        // U-305 Batch 3: Fly granted reward icons (coins/boosters) along a soft Bezier arc into their target pill/badge & roll display counter (purely visual, RM-safe)
        public static void FlyRewards(string iconSprite, int count, Vector2 startScreenPos, RectTransform targetRt, UnityEngine.UI.Text targetCountTxt = null, int startCount = -1, int endCount = -1)
        {
            if (targetCountTxt != null && endCount >= 0 && (Save.D != null && Save.D.rm))
            {
                targetCountTxt.text = endCount.ToString("N0");
                return;
            }
            if (UI.root == null || targetRt == null || string.IsNullOrEmpty(iconSprite) || (Save.D != null && Save.D.rm)) return;
            int n = Mathf.Clamp(count, 1, 8);
            UI.Run(RunFlyRewards(iconSprite, n, startScreenPos, targetRt, targetCountTxt, startCount, endCount));
        }

        static IEnumerator RunFlyRewards(string iconSprite, int n, Vector2 startScreenPos, RectTransform targetRt, UnityEngine.UI.Text targetCountTxt, int startCount, int endCount)
        {
            if (UI.root == null || targetRt == null) yield break;
            Canvas.ForceUpdateCanvases();
            var w1 = targetRt.TransformPoint(targetRt.rect.center);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, RectTransformUtility.WorldToScreenPoint(null, w1), null, out var p1);
            Vector2 p0;
            if (startScreenPos.sqrMagnitude > 1f)
                RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, startScreenPos, null, out p0);
            else
                p0 = Vector2.zero;

            bool rollNum = targetCountTxt != null && startCount >= 0 && endCount >= 0 && startCount != endCount;
            if (rollNum) { CoinRollActive = true; targetCountTxt.text = startCount.ToString("N0"); }

            var layer = UI.Full("rewardFlyFx", UI.root);
            layer.SetAsLastSibling();
            int landed = 0;
            for (int i = 0; i < n; i++)
            {
                if (layer == null || targetRt == null) break;
                var ic = UI.Img("fly" + i, layer, iconSprite);
                ic.type = UnityEngine.UI.Image.Type.Simple;
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var crt = ic.rectTransform;
                crt.sizeDelta = new Vector2(28f, 28f);
                Vector2 s = p0 + new Vector2(UnityEngine.Random.Range(-24f, 24f), UnityEngine.Random.Range(-16f, 16f));
                Vector2 mid = (s + p1) * 0.5f + new Vector2(UnityEngine.Random.Range(-46f, 46f), UnityEngine.Random.Range(32f, 68f));
                crt.anchoredPosition = s;
                UI.Run(UI.Tween(RewardFlyDur, u =>
                {
                    if (crt == null) return;
                    float e = OutCubic(u);
                    float inv = 1f - e;
                    crt.anchoredPosition = inv * inv * s + 2f * inv * e * mid + e * e * p1;
                    crt.localScale = Vector3.one * Mathf.Lerp(1.08f, 0.72f, e);
                    if (u >= 0.999f)
                    {
                        landed++;
                        if (rollNum && targetCountTxt != null)
                        {
                            int curVal = landed >= n ? endCount : Mathf.RoundToInt(Mathf.Lerp(startCount, endCount, (float)landed / n));
                            targetCountTxt.text = curVal.ToString("N0");
                        }
                        if (targetRt != null) UI.Bump(targetRt, 1.12f, 0.12f);
                        UnityEngine.Object.Destroy(crt.gameObject);
                    }
                }));
                float wait = 0f;
                while (wait < 0.038f) { wait += Time.unscaledDeltaTime; yield return null; }
            }
            yield return new WaitForSecondsRealtime(RewardFlyDur + 0.08f);
            if (rollNum)
            {
                CoinRollActive = false;
                if (targetCountTxt != null) targetCountTxt.text = endCount.ToString("N0");
            }
            if (layer != null) UnityEngine.Object.Destroy(layer.gameObject);
        }
    }

    // U-131c: Reusable gentle CTA breathing component (disabled automatically under Reduce Motion)
    public class UIBreathe : MonoBehaviour
    {
        public float amplitude = Motion.BreatheAmp;
        public float period = Motion.BreathePeriod;
        public float phase = 0f;
        void Update()
        {
            if (Save.D != null && Save.D.rm) { transform.localScale = Vector3.one; return; }
            float w = 0.5f - 0.5f * Mathf.Cos((Time.unscaledTime / Mathf.Max(0.2f, period)) * Mathf.PI * 2f + phase);
            float s = 1f + amplitude * w;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    // U-131c: Subtle vertical bob for logos, floating badges & diorama elements
    public class UIIdleFloat : MonoBehaviour
    {
        public float amplitude = 3.5f;
        public float period = 3.2f;
        public float phase = 0f;
        Vector2 p0; bool init;
        void Update()
        {
            var rt = transform as RectTransform;
            if (rt == null) return;
            if (!init) { p0 = rt.anchoredPosition; init = true; }
            if (Save.D != null && Save.D.rm) { rt.anchoredPosition = p0; return; }
            float dy = Mathf.Sin((Time.unscaledTime / Mathf.Max(0.2f, period)) * Mathf.PI * 2f + phase) * amplitude;
            rt.anchoredPosition = p0 + new Vector2(0f, dy);
        }
    }

    // U-131c: Tactile press-down / spring-back feedback for hero buttons (<= 0.14 s, respects Reduce Motion)
    public class UIPressSpring : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        Coroutine co;
        void AnimateTo(float target, float dur)
        {
            if (GetComponent<UIBreathe>() != null || GetComponent<WinNextBreathe>() != null || gameObject.name == "blast") return;
            if (Save.D != null && Save.D.rm) { transform.localScale = Vector3.one; return; }
            if (co != null) UI.Stop(co);
            float start = transform.localScale.x;
            co = UI.Run(UI.Tween(dur, x =>
            {
                if (this == null) return;
                float s = Mathf.Lerp(start, target, target >= 1f ? Motion.OutBack(x) : UI.OutCubic(x));
                transform.localScale = new Vector3(s, s, 1f);
            }));
        }
        public void OnPointerDown(PointerEventData e) { AnimateTo(0.94f, Motion.PressDown); }
        public void OnPointerUp(PointerEventData e) { AnimateTo(1.0f, Motion.PressUp); }
        public void OnPointerExit(PointerEventData e) { AnimateTo(1.0f, Motion.PressUp); }
    }

    // U-131c / U-171(6): Glossy diagonal sheen sweep across CTA buttons every 3.0 s, clipped to the button's rounded/pill silhouette (disabled under Reduce Motion)
    public class UISheenSweep : MonoBehaviour
    {
        public RectTransform bar;
        public UnityEngine.UI.Image img;
        public UnityEngine.UI.Image srcImg;
        public UnityEngine.UI.Image maskImg;
        public float travel = 190f;
        public float interval = Motion.SheenInterval;
        public float duration = Motion.SheenDuration;

        public static RectTransform CreateShapeClip(Transform btnTransform, float inset, out UnityEngine.UI.Image maskImage, out UnityEngine.UI.Image sourceImage)
        {
            var clip = UI.Node("sheenClip", btnTransform);
            clip.SetAsFirstSibling();
            sourceImage = btnTransform != null ? btnTransform.GetComponent<UnityEngine.UI.Image>() : null;
            float padL = inset, padB = inset, padR = inset, padT = inset;
            if (sourceImage != null && sourceImage.sprite != null)
            {
                // F108: K1/K2 CTA sprites carry an asymmetric baked bottom drop shadow (alpha>0 extends to B=2..14 px while inner face starts at 44..52 px);
                // expand clip insets proportionally so Unity's stencil Mask keeps the sheen cleanly inside the colored face and never leaks below the bottom gold rim.
                string spName = sourceImage.sprite.name ?? "";
                bool isKBtn = spName.StartsWith("ui-k-btn-");
                bool isKCta = spName.StartsWith("ui-k-cta-");
                bool isK2Btn = spName.StartsWith("ui-k2-btn-");
                bool isKHex = spName.StartsWith("ui-k-hex-");
                if (isKBtn || isKCta || isK2Btn || isKHex)
                {
                    var btnRt = btnTransform as RectTransform;
                    float spH = sourceImage.sprite.rect.height;
                    float pxToUi = sourceImage.type == UnityEngine.UI.Image.Type.Simple && btnRt != null && btnRt.sizeDelta.y > 1f && spH > 1f
                        ? (btnRt.sizeDelta.y / spH)
                        : ((sourceImage.sprite.pixelsPerUnit > 0f ? 100f / sourceImage.sprite.pixelsPerUnit : 1f) / Mathf.Max(0.1f, sourceImage.pixelsPerUnitMultiplier));
                    float needB = isKHex ? 42f : (isKBtn ? 50f : 38f);
                    float needT = isKHex ? 20f : (isKBtn ? 16f : 14f);
                    float needS = isKHex ? 36f : (isKBtn ? 26f : 22f);
                    padB = Mathf.Max(padB, needB * pxToUi);
                    padT = Mathf.Max(padT, needT * pxToUi);
                    padL = Mathf.Max(padL, needS * pxToUi);
                    padR = Mathf.Max(padR, needS * pxToUi);
                }
            }
            UI.Stretch(clip, padL, padB, padR, padT);
            if (sourceImage != null && sourceImage.sprite != null)
            {
                maskImage = clip.gameObject.AddComponent<UnityEngine.UI.Image>();
                maskImage.raycastTarget = false;
                SyncMaskFromSource(sourceImage, maskImage);
                var mask = clip.gameObject.AddComponent<Mask>();
                mask.showMaskGraphic = false;
            }
            else
            {
                maskImage = null;
                clip.gameObject.AddComponent<RectMask2D>();
            }
            return clip;
        }

        static void SyncMaskFromSource(UnityEngine.UI.Image src, UnityEngine.UI.Image dst)
        {
            if (src == null || dst == null) return;
            dst.sprite = src.sprite;
            dst.type = src.type;
            dst.preserveAspect = src.preserveAspect;
            dst.pixelsPerUnitMultiplier = src.pixelsPerUnitMultiplier;
            bool needPill = src.sprite != null && src.sprite.border != Vector4.zero
                && src.sprite.border.y <= 0.1f && src.sprite.border.w <= 0.1f;
            var fitter = dst.GetComponent<SlicedPillFitter>();
            if (needPill)
            {
                if (fitter == null) fitter = dst.gameObject.AddComponent<SlicedPillFitter>();
                fitter.Refresh();
            }
            else if (fitter != null)
            {
                Destroy(fitter);
                dst.pixelsPerUnitMultiplier = src.pixelsPerUnitMultiplier;
            }
        }

        public static UISheenSweep Attach(Transform btnTransform, float inset = 6f, float width = 44f, float travel = 190f)
        {
            var clip = CreateShapeClip(btnTransform, inset, out var mImg, out var sImg);
            var bar = UI.Rect("sheen", clip, new Color(1f, 0.99f, 0.88f, 0f));
            bar.raycastTarget = false;
            UI.Place(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-travel, 0f), new Vector2(width, 140f));
            bar.rectTransform.localEulerAngles = new Vector3(0f, 0f, -22f);
            var sw = clip.gameObject.AddComponent<UISheenSweep>();
            sw.bar = bar.rectTransform; sw.img = bar; sw.srcImg = sImg; sw.maskImg = mImg; sw.travel = travel;
            return sw;
        }

        void Update()
        {
            if (bar == null || img == null) return;
            if (srcImg != null && maskImg != null && maskImg.sprite != srcImg.sprite)
                SyncMaskFromSource(srcImg, maskImg);
            if (Save.D != null && Save.D.rm) { img.color = new Color(1f, 0.99f, 0.88f, 0f); return; }
            float cyc = Mathf.Repeat(Time.unscaledTime, Mathf.Max(0.8f, interval));
            if (cyc < duration)
            {
                float u = cyc / duration;
                bar.anchoredPosition = new Vector2(Mathf.Lerp(-travel, travel, UI.OutCubic(u)), 0f);
                img.color = new Color(1f, 0.99f, 0.88f, 0.34f * Mathf.Sin(u * Mathf.PI));
            }
            else
            {
                img.color = new Color(1f, 0.99f, 0.88f, 0f);
            }
        }
    }

    // U-125a / U-150: 4-layer painted steel & brass construction chest (glow + body + crack glow + coins + animated lid; stays sealed shut until opened; respects Reduce Motion)
    public class SteelChestView : MonoBehaviour
    {
        public RectTransform root, glowRt, bodyRt, crackGlowRt, coinsRt, lidRt;
        public UnityEngine.UI.Image glowImg, bodyImg, crackGlowImg, coinsImg, lidImg;
        public float baseSize = 64f;
        // U-363(3): Opt-in compact-in-frame layout (used ONLY on Cleared! chest bar so Home / Level Chest / Streak stay unchanged)
        public bool compactFrameMode;
        float rattleAmp, rattleSpeed, shakeT, shakeDur, shakeAmp;
        bool spinGlow, allowLidBob;
        Vector2 lidRestPos;
        float lidRestRot;

        public static SteelChestView Create(Transform parent, float size)
        {
            var r = UI.Node("steelChest", parent);
            r.sizeDelta = new Vector2(size, size);
            var v = r.gameObject.AddComponent<SteelChestView>();
            v.root = r;
            v.baseSize = size;

            v.glowImg = UI.Img("glow", r, "chest-steel-glow", new Color(1f, 0.94f, 0.62f, 0f));
            v.glowImg.type = UnityEngine.UI.Image.Type.Simple; v.glowImg.preserveAspect = true; v.glowImg.raycastTarget = false;
            v.glowRt = v.glowImg.rectTransform;
            UI.Place(v.glowRt, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 1.65f, size * 1.65f));

            v.bodyImg = UI.Img("body", r, "chest-steel-body");
            v.bodyImg.type = UnityEngine.UI.Image.Type.Simple; v.bodyImg.preserveAspect = true; v.bodyImg.raycastTarget = false;
            v.bodyRt = v.bodyImg.rectTransform;
            UI.Place(v.bodyRt, new Vector2(0.5f, 0.5f), new Vector2(0f, -0.16f * size), new Vector2(size * 0.90f, size * 0.90f));

            // U-150: Inner golden light spilling from the lid seam when cracked (1/3 & 2/3)
            v.crackGlowImg = UI.Img("crackGlow", r, "chest-steel-glow", new Color(1f, 0.96f, 0.68f, 0f));
            v.crackGlowImg.type = UnityEngine.UI.Image.Type.Simple; v.crackGlowImg.preserveAspect = false; v.crackGlowImg.raycastTarget = false;
            v.crackGlowRt = v.crackGlowImg.rectTransform;
            UI.Place(v.crackGlowRt, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.03f * size), new Vector2(size * 1.08f, size * 0.42f));

            v.coinsImg = UI.Img("coins", r, "chest-steel-coins", new Color(1f, 1f, 1f, 0f));
            v.coinsImg.type = UnityEngine.UI.Image.Type.Simple; v.coinsImg.preserveAspect = true; v.coinsImg.raycastTarget = false;
            v.coinsRt = v.coinsImg.rectTransform;
            UI.Place(v.coinsRt, new Vector2(0.5f, 0.5f), new Vector2(0f, -0.01f * size), new Vector2(size * 0.78f, size * 0.78f));

            v.lidImg = UI.Img("lid", r, "chest-steel-lid");
            v.lidImg.type = UnityEngine.UI.Image.Type.Simple; v.lidImg.preserveAspect = true; v.lidImg.raycastTarget = false;
            v.lidRt = v.lidImg.rectTransform;
            v.lidRestPos = new Vector2(0f, 0.095f * size);
            UI.Place(v.lidRt, new Vector2(0.5f, 0.5f), v.lidRestPos, new Vector2(size * 0.90f, size * 0.90f));
            return v;
        }

        public void SetState(int progress, int max, bool openBurst = false, int tapStage = 0)
        {
            float s = baseSize;
            float glowA = 0f, crackA = 0f, coinsA = 0f, coinsY = -0.01f * s, coinsSc = 0.84f;
            lidRestPos = new Vector2(0f, 0.095f * s);
            lidRestRot = 0f;
            rattleAmp = 0f; rattleSpeed = 0f; spinGlow = false; allowLidBob = false;

            if (compactFrameMode)
            {
                if (openBurst)
                {
                    // U-363(3): Open lid hinged straight back behind chest rim (rot=0, x=0), centered vertically (<=1px @1080) & strictly inside ui-k2-chest-frame
                    glowA = 0.52f; crackA = 0f; spinGlow = true;
                    coinsA = 1f; coinsY = 0.020f * s; coinsSc = 1.00f;
                    lidRestPos = new Vector2(0f, 0.220f * s);
                    lidRestRot = 0f;
                    if (glowRt != null) glowRt.sizeDelta = new Vector2(s * 0.96f, s * 0.96f);
                    if (bodyRt != null) { bodyRt.anchoredPosition = new Vector2(0f, -0.130f * s); bodyRt.sizeDelta = new Vector2(s * 0.86f, s * 0.86f); }
                    if (coinsRt != null) { coinsRt.sizeDelta = new Vector2(s * 0.78f, s * 0.78f); }
                    if (lidRt != null)
                    {
                        lidRt.sizeDelta = new Vector2(s * 0.79f, s * 0.79f);
                        lidRt.localScale = new Vector3(1f, 0.80f, 1f);
                        if (bodyRt != null) lidRt.SetSiblingIndex(bodyRt.GetSiblingIndex());
                    }
                    if (glowImg != null) glowImg.color = new Color(1f, 0.94f, 0.62f, glowA);
                    if (crackGlowImg != null) crackGlowImg.color = new Color(1f, 0.96f, 0.68f, crackA);
                    if (coinsImg != null) coinsImg.color = new Color(1f, 1f, 1f, coinsA);
                    if (coinsRt != null) { coinsRt.anchoredPosition = new Vector2(0f, coinsY); coinsRt.localScale = Vector3.one * coinsSc; }
                    if (lidRt != null) { lidRt.anchoredPosition = lidRestPos; lidRt.localEulerAngles = new Vector3(0f, 0f, lidRestRot); }
                    return;
                }
                else
                {
                    // Closed chest lifted so visible (body+lid) vertical center sits within <=1px @1080 inside ui-k2-chest-frame; glow compact inside frame
                    if (glowRt != null) glowRt.sizeDelta = new Vector2(s * 0.92f, s * 0.92f);
                    if (bodyRt != null) { bodyRt.anchoredPosition = new Vector2(0f, -0.115f * s); bodyRt.sizeDelta = new Vector2(s * 0.90f, s * 0.90f); }
                    if (coinsRt != null) { coinsRt.sizeDelta = new Vector2(s * 0.78f, s * 0.78f); }
                    if (lidRt != null) { lidRt.sizeDelta = new Vector2(s * 0.90f, s * 0.90f); lidRt.localScale = Vector3.one; lidRt.SetAsLastSibling(); }
                    lidRestPos = new Vector2(0f, 0.140f * s);
                    if (progress >= max)
                    {
                        glowA = 0.36f; spinGlow = true; rattleAmp = 2.4f; rattleSpeed = 10f;
                    }
                    else if (progress >= max - 1)
                    {
                        glowA = 0.30f; spinGlow = true; rattleAmp = 2.0f; rattleSpeed = 10f;
                    }
                    else if (progress >= 3) glowA = 0.14f;
                    else if (progress >= 2) glowA = 0.08f;
                    if (glowImg != null) glowImg.color = new Color(1f, 0.94f, 0.62f, glowA);
                    if (crackGlowImg != null) crackGlowImg.color = new Color(1f, 0.96f, 0.68f, 0f);
                    if (coinsImg != null) coinsImg.color = new Color(1f, 1f, 1f, 0f);
                    if (lidRt != null) { lidRt.anchoredPosition = lidRestPos; lidRt.localEulerAngles = Vector3.zero; }
                    return;
                }
            }

            if (openBurst)
            {
                // 3/3: Lid flung wide open, full coin burst
                glowA = 1.0f; crackA = 0.65f; spinGlow = true;
                coinsA = 1f; coinsY = 0.07f * s; coinsSc = 1.00f;
                lidRestPos = new Vector2(0.09f * s, 0.34f * s);
                lidRestRot = -32f;
            }
            else if (progress >= max)
            {
                if (tapStage >= 2)
                {
                    // 2/3: Wide crack revealing gleaming coins inside
                    glowA = 0.96f; crackA = 0.85f; spinGlow = true;
                    coinsA = 0.92f; coinsY = -0.01f * s; coinsSc = 0.85f;
                    lidRestPos = new Vector2(0.045f * s, 0.225f * s);
                    lidRestRot = -15f;
                    rattleAmp = 6.5f; rattleSpeed = 20f; allowLidBob = true;
                }
                else if (tapStage == 1)
                {
                    // 1/3: Lid cracked slightly, golden light pouring out (no coins exposed yet)
                    glowA = 0.80f; crackA = 0.92f; spinGlow = true;
                    coinsA = 0f;
                    lidRestPos = new Vector2(0.015f * s, 0.145f * s);
                    lidRestRot = -5.5f;
                    rattleAmp = 4.6f; rattleSpeed = 16f; allowLidBob = true;
                }
                else
                {
                    // 0/3 (U-150): Sealed tight & rattling gently, zero coins visible
                    glowA = 0.48f; crackA = 0f; spinGlow = true;
                    coinsA = 0f;
                    lidRestPos = new Vector2(0f, 0.095f * s);
                    lidRestRot = 0f;
                    rattleAmp = 2.8f; rattleSpeed = 11f; allowLidBob = false;
                }
            }
            else if (progress >= max - 1)
            {
                // 4/5 (U-150): Lid stays sealed shut, zero coins visible; soft anticipation glow & gentle rattle
                glowA = 0.42f; crackA = 0f; spinGlow = true;
                coinsA = 0f;
                lidRestPos = new Vector2(0f, 0.095f * s);
                lidRestRot = 0f;
                rattleAmp = 2.4f; rattleSpeed = 10f; allowLidBob = false;
            }
            else if (progress >= 3)
            {
                glowA = 0.16f;
            }
            else if (progress >= 2)
            {
                glowA = 0.08f;
            }

            if (glowImg != null) glowImg.color = new Color(1f, 0.94f, 0.62f, glowA);
            if (crackGlowImg != null) crackGlowImg.color = new Color(1f, 0.96f, 0.68f, crackA);
            if (coinsImg != null) coinsImg.color = new Color(1f, 1f, 1f, coinsA);
            if (coinsRt != null) { coinsRt.anchoredPosition = new Vector2(0f, coinsY); coinsRt.localScale = Vector3.one * coinsSc; }
            if (lidRt != null) { lidRt.anchoredPosition = lidRestPos; lidRt.localEulerAngles = new Vector3(0f, 0f, lidRestRot); }
        }

        public void Shake(float amp = 9f, float dur = 0.28f)
        {
            if (Save.D != null && Save.D.rm) return;
            shakeAmp = amp; shakeDur = Mathf.Max(0.08f, dur); shakeT = shakeDur;
        }

        void Update()
        {
            bool rm = Save.D != null && Save.D.rm;
            if (rm)
            {
                if (root != null) root.localEulerAngles = Vector3.zero;
                if (lidRt != null) { lidRt.anchoredPosition = lidRestPos; lidRt.localEulerAngles = new Vector3(0f, 0f, lidRestRot); }
                return;
            }
            float t = Time.unscaledTime;
            if (spinGlow && glowRt != null) glowRt.Rotate(0f, 0f, -20f * Time.unscaledDeltaTime);

            float zRot = 0f;
            if (shakeT > 0f)
            {
                shakeT = Mathf.Max(0f, shakeT - Time.unscaledDeltaTime);
                float u = shakeT / shakeDur;
                zRot = Mathf.Sin(u * Mathf.PI * 6f) * shakeAmp * u;
            }
            else if (rattleAmp > 0.05f)
            {
                float cyc = Mathf.Repeat(t, 1.55f);
                if (cyc < 0.48f)
                    zRot = Mathf.Sin(cyc * rattleSpeed * Mathf.PI) * rattleAmp * Mathf.Sin(cyc / 0.48f * Mathf.PI);
            }
            if (root != null) root.localEulerAngles = new Vector3(0f, 0f, zRot);
            if (lidRt != null)
            {
                float bob = allowLidBob && rattleAmp > 0.05f ? 0.015f * baseSize * Mathf.Abs(Mathf.Sin(t * 5.2f)) : 0f;
                lidRt.anchoredPosition = lidRestPos + new Vector2(0f, bob);
            }
        }
    }

    // U-313: shared materials for CartoonOutline (Resources/Shaders/CartoonOutline.shader). One material per stencil state, never one
    // per label, so outlined texts on the same font atlas still batch. Null when the shader is missing -> CartoonOutline keeps its old mesh.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // reset explicitly below
    static class CartoonOutlineMat
    {
        const string ShaderName = "CityBlast/CartoonOutline";
        static readonly int StencilId = Shader.PropertyToID("_Stencil"), StencilOp = Shader.PropertyToID("_StencilOp"),
            StencilComp = Shader.PropertyToID("_StencilComp"), StencilRead = Shader.PropertyToID("_StencilReadMask"),
            StencilWrite = Shader.PropertyToID("_StencilWriteMask"), ColorMask = Shader.PropertyToID("_ColorMask"),
            AlphaClip = Shader.PropertyToID("_UseUIAlphaClip");
        static readonly Dictionary<Vector4, Material> mats = new Dictionary<Vector4, Material>();
        static Shader shader;
        static bool looked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            foreach (var m in mats.Values) if (m != null) UnityEngine.Object.DestroyImmediate(m);
            mats.Clear(); shader = null; looked = false;
        }

        public static bool Ready
        {
            get
            {
                if (!looked)
                {
                    looked = true;
                    shader = Shader.Find(ShaderName);
                    if (shader == null) shader = Resources.Load<Shader>("Shaders/CartoonOutline");
                    if (shader != null && !shader.isSupported) shader = null;
                    if (shader == null) Debug.LogWarning("U-313: " + ShaderName + " missing, outlines use the old stacked mesh");
                }
                return shader != null;
            }
        }

        // `src` is the default UI material, or the stencil copy a Mask parent made of it: carry the stencil state over
        public static Material For(Material src)
        {
            if (!Ready || src == null || src.shader == shader) return src;
            bool st = src.HasProperty(StencilId);
            float id = st ? src.GetFloat(StencilId) : 0f, op = st ? src.GetFloat(StencilOp) : 0f, comp = st ? src.GetFloat(StencilComp) : 8f;
            float rd = st ? src.GetFloat(StencilRead) : 255f, wr = st ? src.GetFloat(StencilWrite) : 255f, cm = st ? src.GetFloat(ColorMask) : 15f;
            bool clip = src.IsKeywordEnabled("UNITY_UI_ALPHACLIP");
            var key = new Vector4(id, op * 16f + comp, rd * 256f + wr, cm + (clip ? 16f : 0f));
            if (mats.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(shader) { name = "CartoonOutline " + id, hideFlags = HideFlags.HideAndDontSave };
            m.SetFloat(StencilId, id); m.SetFloat(StencilOp, op); m.SetFloat(StencilComp, comp);
            m.SetFloat(StencilRead, rd); m.SetFloat(StencilWrite, wr); m.SetFloat(ColorMask, cm);
            m.SetFloat(AlphaClip, clip ? 1f : 0f);
            if (clip) m.EnableKeyword("UNITY_UI_ALPHACLIP");
            mats[key] = m;
            return m;
        }
    }

    // U-313: smooth outline + rounded drop shadow. Each glyph (or icon) gets ONE expanded quad that CartoonOutline.shader fills with the
    // max of the glyph's coverage around a capsule, then the faces are drawn on top: soft edges, no stair steps, no lumps.
    // The old way (U-284(B): 24-60 offset copies, whose soft edges added up to opaque steps) stays only as fallback without the shader.
    // Several CartoonOutline on one object stack outwards in component order.
    public class CartoonOutline : BaseMeshEffect, IMaterialModifier
    {
        public Color outlineColor = new Color(0.055f, 0.141f, 0.4f, 1f);
        public float thickness = 2.0f;
        public float shadowDrop = 1.5f;

        static readonly Vector2[] Dirs8 = BuildRing(8);
        static readonly Vector2[] Dirs12 = BuildRing(12);
        static readonly Vector2[] Dirs16 = BuildRing(16);
        static readonly Vector2[] Dirs24 = BuildRing(24);
        static readonly Vector2[] Dirs48 = BuildRing(48);
        static readonly Vector2[] ShadowArc9 = BuildBottomArc(9);
        static readonly Vector2[] ShadowArc19 = BuildBottomArc(19);

        static Vector2[] BuildRing(int n)
        {
            var a = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float ang = i * (2f * Mathf.PI / n);
                a[i] = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            }
            return a;
        }

        // 9 evenly spaced points along the lower semicircle [-165 deg .. -15 deg] -> smooth rounded drop shadow, 0 stair-step ledges
        static Vector2[] BuildBottomArc(int n)
        {
            var a = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float t = n > 1 ? (float)i / (n - 1) : 0.5f;
                float ang = Mathf.Lerp(-165f, -15f, t) * Mathf.Deg2Rad;
                a[i] = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            }
            return a;
        }

        readonly List<UIVertex> verts = new List<UIVertex>(256);
        readonly List<UIVertex> outVerts = new List<UIVertex>(4096);

        protected override void OnEnable()
        {
            base.OnEnable();
            if (graphic != null) graphic.SetMaterialDirty();
        }

        protected override void OnDisable()
        {
            if (graphic != null) graphic.SetMaterialDirty();
            base.OnDisable();
        }

        // Only replaces the stock UI material; a graphic with its own shader keeps it (and the old mesh)
        bool UsesShader { get { return graphic != null && graphic.material == graphic.defaultMaterial && CartoonOutlineMat.Ready; } }

        public Material GetModifiedMaterial(Material baseMaterial)
        {
            return IsActive() && UsesShader ? CartoonOutlineMat.For(baseMaterial) : baseMaterial;
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;
            verts.Clear();
            vh.GetUIVertexStream(verts);
            if (verts.Count == 0) return;
            if (!UsesShader || !BuildSmooth(vh)) BuildStacked(vh);   // the old mesh also draws correctly with the new shader
        }

        static bool IsOutline(in UIVertex v) { return v.uv2 != Vector4.zero; }

        // False when the mesh is not made of plain quads (radial fill, tight sprite mesh) or there is no canvas to carry the extra channels
        bool BuildSmooth(VertexHelper vh)
        {
            var cv = graphic.canvas;
            int n = verts.Count;
            if (cv == null || n % 6 != 0) return false;

            bool stacked = false;   // a previous CartoonOutline already put its quads in: grow those instead of the faces
            for (int q = 0; q < n; q += 6)
            {
                UIVertex a = verts[q], b = verts[q + 1], c = verts[q + 2], d = verts[q + 4];
                if ((c.position - verts[q + 3].position).sqrMagnitude > 1e-4f || (a.position - verts[q + 5].position).sqrMagnitude > 1e-4f) return false;
                if ((a.position + c.position - b.position - d.position).sqrMagnitude > 1e-2f) return false;
                if ((a.uv0 + c.uv0 - b.uv0 - d.uv0).sqrMagnitude > 1e-6f) return false;
                stacked |= IsOutline(a);
            }

            const AdditionalCanvasShaderChannels need = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
            if ((cv.additionalShaderChannels & need) != need) cv.additionalShaderChannels |= need;
            var rc = cv.rootCanvas;
            if (rc != null && (rc.additionalShaderChannels & need) != need) rc.additionalShaderChannels |= need;

            vh.Clear();
            // all outlines first, then all faces: an outline never covers the letter before it
            float px = 1f / Mathf.Max(0.01f, cv.scaleFactor);
            for (int q = 0; q < n; q += 6)
                if (!stacked || IsOutline(verts[q])) AddOutlineQuad(vh, q, px);
            for (int q = 0; q < n; q += 6)
                AddQuad(vh, verts[q], verts[q + 1], verts[q + 2], verts[q + 4]);
            return true;
        }

        void AddOutlineQuad(VertexHelper vh, int q, float px)
        {
            UIVertex a = verts[q], b = verts[q + 1], c = verts[q + 2], d = verts[q + 4];
            // uv as an affine function of local position: works for glyphs stored rotated / mirrored in the atlas and for slanted italics
            Vector2 e1 = b.position - a.position, e2 = d.position - a.position, u1 = b.uv0 - a.uv0, u2 = d.uv0 - a.uv0;
            float det = e1.x * e2.y - e1.y * e2.x;
            if (Mathf.Abs(det) < 1e-4f) return;   // space
            Vector2 du = (u1 * e2.y - u2 * e1.y) / det, dv = (u2 * e1.x - u1 * e2.x) / det;

            Vector4 rect;
            float r0 = 0f, drop0 = 0f;
            if (IsOutline(a))
            {
                rect = a.uv1;
                r0 = new Vector2(a.uv2.x, a.uv2.y).magnitude / Mathf.Max(1e-9f, du.magnitude);
                drop0 = r0 * a.uv0.z;
            }
            else
            {
                rect = new Vector4(Mathf.Min(Mathf.Min(a.uv0.x, b.uv0.x), Mathf.Min(c.uv0.x, d.uv0.x)), Mathf.Min(Mathf.Min(a.uv0.y, b.uv0.y), Mathf.Min(c.uv0.y, d.uv0.y)),
                                   Mathf.Max(Mathf.Max(a.uv0.x, b.uv0.x), Mathf.Max(c.uv0.x, d.uv0.x)), Mathf.Max(Mathf.Max(a.uv0.y, b.uv0.y), Mathf.Max(c.uv0.y, d.uv0.y)));
            }

            float drop = shadowDrop > 0.1f ? shadowDrop : 0f;
            float t = Mathf.Max(0.05f, thickness) + (r0 > 0f ? 0f : EdgeGrowPx * px);
            float r = r0 + t;
            float pad = t + 1.5f * px;
            var uv2 = new Vector4(du.x * r, du.y * r, dv.x * r, dv.y * r);
            float ratio = (drop0 + drop) / r;

            float x0 = Mathf.Min(Mathf.Min(a.position.x, b.position.x), Mathf.Min(c.position.x, d.position.x)) - pad;
            float x1 = Mathf.Max(Mathf.Max(a.position.x, b.position.x), Mathf.Max(c.position.x, d.position.x)) + pad;
            float y0 = Mathf.Min(Mathf.Min(a.position.y, b.position.y), Mathf.Min(c.position.y, d.position.y)) - pad - drop;
            float y1 = Mathf.Max(Mathf.Max(a.position.y, b.position.y), Mathf.Max(c.position.y, d.position.y)) + pad;

            Vector2 o = a.position, uo = a.uv0;
            UIVertex Corner(UIVertex v, float x, float y)
            {
                Vector2 uv = uo + du * (x - o.x) + dv * (y - o.y);
                v.position = new Vector3(x, y, v.position.z);
                v.uv0 = new Vector4(uv.x, uv.y, ratio, 0f);
                v.uv1 = rect;
                v.uv2 = uv2;
                v.color = OutlineTint(v.color.a);
                return v;
            }
            AddQuad(vh, Corner(a, x0, y1), Corner(a, x1, y1), Corner(a, x1, y0), Corner(a, x0, y0));
        }

        // The stacked copies read about half a pixel fatter than `thickness` (their soft rim became solid): keep that weight
        const float EdgeGrowPx = 0.35f;
        // How many stacked copies covered a typical outline pixel: see-through outlines and fading labels keep the strength they had (U-249(3))
        const float StackLayers = 15.6f;

        Color32 OutlineTint(byte faceAlpha)
        {
            Color c = outlineColor;
            float fa = faceAlpha * (1f / 255f);
            float perLayer = faceAlpha == 255 ? 1f : 1f - Mathf.Pow(1f - fa * fa, 1f / StackLayers);
            c.a = 1f - Mathf.Pow(Mathf.Max(0f, 1f - c.a * perLayer), StackLayers);
            return c;
        }

        static void AddQuad(VertexHelper vh, in UIVertex a, in UIVertex b, in UIVertex c, in UIVertex d)
        {
            int i = vh.currentVertCount;
            vh.AddVert(a); vh.AddVert(b); vh.AddVert(c); vh.AddVert(d);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i + 2, i + 3, i);
        }

        void BuildStacked(VertexHelper vh)
        {
            int baseCount = verts.Count;
            // U-304(4): Smooth high-step circular outline for large celebration titles (e.g. Daily Gift 72pt) so thick strokes never stair-step
            bool ultraSmooth = thickness >= 6.5f && baseCount * 84 < 60000;
            var dirs = ultraSmooth ? Dirs48 : (thickness > 1.4f ? Dirs24 : Dirs8);
            var midDirs = ultraSmooth ? Dirs16 : Dirs12;
            var shArc = ultraSmooth ? ShadowArc19 : ShadowArc9;
            bool needMidRing = thickness >= 4.5f;
            bool hasShadow = shadowDrop > 0.1f;
            bool twoStepShadow = hasShadow && shadowDrop > Mathf.Max(2.2f, thickness * 0.75f);
            int shPasses = twoStepShadow ? shArc.Length * 2 : (hasShadow ? shArc.Length : 0);
            int midPasses = needMidRing ? midDirs.Length : 0;
            int total = baseCount * (dirs.Length + midPasses + shPasses + 1);
            outVerts.Clear();
            if (outVerts.Capacity < total) outVerts.Capacity = total;

            Color32 col32 = outlineColor;
            float layerCount = Mathf.Max(1f, dirs.Length * 0.65f);
            if (hasShadow)
            {
                if (twoStepShadow)
                {
                    Color32 shFar = new Color32(col32.r, col32.g, col32.b, (byte)(col32.a * 0.78f));
                    for (int d = 0; d < shArc.Length; d++)
                        AppendOffset(outVerts, baseCount, shArc[d].x * thickness, shArc[d].y * thickness - shadowDrop, shFar, layerCount);
                    for (int d = 0; d < shArc.Length; d++)
                        AppendOffset(outVerts, baseCount, shArc[d].x * thickness, shArc[d].y * thickness - shadowDrop * 0.5f, col32, layerCount);
                }
                else
                {
                    for (int d = 0; d < shArc.Length; d++)
                        AppendOffset(outVerts, baseCount, shArc[d].x * thickness, shArc[d].y * thickness - shadowDrop, col32, layerCount);
                }
            }
            if (needMidRing)
            {
                float midR = thickness * 0.55f;
                for (int d = 0; d < midDirs.Length; d++)
                    AppendOffset(outVerts, baseCount, midDirs[d].x * midR, midDirs[d].y * midR, col32, layerCount);
            }
            for (int d = 0; d < dirs.Length; d++)
            {
                AppendOffset(outVerts, baseCount, dirs[d].x * thickness, dirs[d].y * thickness, col32, layerCount);
            }
            // Original text on top
            for (int i = 0; i < baseCount; i++) outVerts.Add(verts[i]);

            vh.Clear();
            vh.AddUIVertexTriangleStream(outVerts);
        }

        void AppendOffset(List<UIVertex> dst, int count, float dx, float dy, Color32 col, float layerCount)
        {
            for (int i = 0; i < count; i++)
            {
                var v = verts[i];
                var p = v.position;
                p.x += dx; p.y += dy;
                v.position = p;
                var c = col;
                if (v.color.a < 255)
                {
                    // U-249(3): compensate for stacked outline passes so fading outlined text never turns into a dark silhouette
                    float fa = v.color.a * (1f / 255f);
                    float perLayer = fa <= 0.001f ? 0f : (1f - Mathf.Pow(1f - fa * fa, 1f / layerCount));
                    c.a = (byte)Mathf.RoundToInt(c.a * perLayer);
                }
                v.color = c;
                dst.Add(v);
            }
        }
    }

    // U-287: Exact 4-stop vertical gradient on uGUI Text by splitting each glyph quad into 3 horizontal strips
    // (top->p1, p1->p2, p2->bottom) so CSS linear-gradient(#FFFBD0 14%, #FFE23C 42%, #FFB40F 62%, #FF8A08 88%) matches with deltaE < 1.
    public class K2TextGradient4 : BaseMeshEffect
    {
        public Color c0 = new Color(1f, 0.984f, 0.816f, 1f);
        public float p0 = 0.14f;
        public Color c1 = new Color(1f, 0.886f, 0.235f, 1f);
        public float p1 = 0.42f;
        public Color c2 = new Color(1f, 0.706f, 0.059f, 1f);
        public float p2 = 0.62f;
        public Color c3 = new Color(1f, 0.541f, 0.031f, 1f);
        public float p3 = 0.88f;

        readonly List<UIVertex> src = new List<UIVertex>(128);
        readonly List<UIVertex> dst = new List<UIVertex>(384);

        Color SampleStop(float t)
        {
            if (t <= p0) return c0;
            if (t <= p1) return Color.Lerp(c0, c1, (t - p0) / Mathf.Max(0.001f, p1 - p0));
            if (t <= p2) return Color.Lerp(c1, c2, (t - p1) / Mathf.Max(0.001f, p2 - p1));
            if (t <= p3) return Color.Lerp(c2, c3, (t - p2) / Mathf.Max(0.001f, p3 - p2));
            return c3;
        }

        static UIVertex LerpVert(UIVertex a, UIVertex b, float u, Color gradCol)
        {
            var v = a;
            v.position = Vector3.Lerp(a.position, b.position, u);
            v.uv0 = Vector4.Lerp(a.uv0, b.uv0, u);
            byte alpha = (byte)Mathf.RoundToInt(Mathf.Lerp(a.color.a, b.color.a, u) * gradCol.a);
            Color32 gc = gradCol;
            gc.a = alpha;
            v.color = gc;
            return v;
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;
            src.Clear();
            vh.GetUIVertexStream(src);
            int n = src.Count;
            if (n < 6) return;

            float minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                float y = src[i].position.y;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
            float span = Mathf.Max(1f, maxY - minY);

            dst.Clear();
            if (dst.Capacity < n * 3) dst.Capacity = n * 3;

            // uGUI Text emits 2 triangles (6 verts) per glyph: [0]=TL, [1]=TR, [2]=BR, [3]=BR, [4]=BL, [5]=TL
            float[] stops = { 0f, p1, p2, 1f };
            for (int q = 0; q + 5 < n; q += 6)
            {
                var tl = src[q + 0];
                var tr = src[q + 1];
                var br = src[q + 2];
                var bl = src[q + 4];

                float tTop = Mathf.Clamp01((maxY - tl.position.y) / span);
                float tBot = Mathf.Clamp01((maxY - bl.position.y) / span);
                float dt = tBot - tTop;
                if (dt < 0.0005f)
                {
                    Color c = SampleStop(tTop);
                    for (int k = 0; k < 6; k++)
                    {
                        var v = src[q + k];
                        Color32 gc = c; gc.a = (byte)Mathf.RoundToInt(v.color.a * c.a);
                        v.color = gc;
                        dst.Add(v);
                    }
                    continue;
                }

                // Split quad at any stop strictly inside (tTop, tBot)
                float prevU = 0f;
                Color prevC = SampleStop(tTop);
                for (int si = 1; si < stops.Length; si++)
                {
                    float nextT = si == stops.Length - 1 ? tBot : stops[si];
                    if (si < stops.Length - 1 && (nextT <= tTop + 0.005f || nextT >= tBot - 0.005f)) continue;
                    float nextU = Mathf.Clamp01((nextT - tTop) / dt);
                    Color nextC = SampleStop(nextT);

                    var aL = LerpVert(tl, bl, prevU, prevC);
                    var aR = LerpVert(tr, br, prevU, prevC);
                    var bR = LerpVert(tr, br, nextU, nextC);
                    var bL = LerpVert(tl, bl, nextU, nextC);
                    dst.Add(aL); dst.Add(aR); dst.Add(bR);
                    dst.Add(bR); dst.Add(bL); dst.Add(aL);

                    prevU = nextU;
                    prevC = nextC;
                }
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(dst);
        }
    }

    // U-294: keeps a background rays/glow node centered 0 pt on a layout-managed sibling (e.g. artWrap/starStage) while drawing strictly behind titles
    public class UISyncCenter : MonoBehaviour
    {
        public RectTransform target;
        public void SyncNow()
        {
            var rt = transform as RectTransform;
            if (rt == null || target == null) return;
            rt.position = target.TransformPoint(target.rect.center);
        }
        void LateUpdate() => SyncNow();
    }

    // U-305 Batch 2: Periodic attention wiggle for claimable gift/chest badges (every 4.0 s, 0.38 s burst; staggered off Level CTA breathe; RM-safe)
    public class UIGiftWiggle : MonoBehaviour
    {
        public bool active;
        public float period = Motion.GiftWigglePeriod;
        public float duration = Motion.GiftWiggleDur;
        public float phase = 1.8f;
        public float maxAngle = 7.5f;
        public float popScale = 0.08f;
        bool appPaused;

        void OnApplicationPause(bool paused) { appPaused = paused; }

        void Update()
        {
            if (!active || appPaused || (Save.D != null && Save.D.rm))
            {
                if (transform.localRotation != Quaternion.identity) transform.localRotation = Quaternion.identity;
                if (transform.localScale != Vector3.one) transform.localScale = Vector3.one;
                return;
            }
            float cyc = Mathf.Repeat(Time.unscaledTime + phase, Mathf.Max(1f, period));
            if (cyc < duration)
            {
                float u = cyc / duration;
                float env = Mathf.Sin(u * Mathf.PI);
                float ang = Mathf.Sin(u * Mathf.PI * 4f) * maxAngle * env;
                float sc = 1f + popScale * env;
                transform.localEulerAngles = new Vector3(0f, 0f, ang);
                transform.localScale = new Vector3(sc, sc, 1f);
            }
            else
            {
                if (transform.localRotation != Quaternion.identity) transform.localRotation = Quaternion.identity;
                if (transform.localScale != Vector3.one) transform.localScale = Vector3.one;
            }
        }
    }

    // U-305 Batch 2: Subtle sunlit ambient motion on Home diorama plate (drifting sky clouds, swaying rooftop pennant, soft window glints; 0 allocations/frame; off under Reduce Motion)
    public class UIHomeAmbient : MonoBehaviour
    {
        RectTransform rootRt;
        readonly RectTransform[] clouds = new RectTransform[3];
        readonly float[] cloudSpeed = { 16f, 11f, 20f };
        readonly float[] cloudY = { 575f, 510f, 448f };
        readonly float[] cloudStartX = { -260f, 120f, -40f };
        RectTransform pennantRt;
        readonly UnityEngine.UI.Image[] glints = new UnityEngine.UI.Image[5];
        readonly float[] glintPeriod = { 3.8f, 4.7f, 4.1f, 5.2f, 4.4f };
        readonly float[] glintPhase = { 0.2f, 1.5f, 2.8f, 0.9f, 3.6f };
        bool appPaused;

        public static UIHomeAmbient Attach(RectTransform plate)
        {
            var node = UI.Node("homeAmbient", plate);
            UI.Stretch(node);
            var amb = node.gameObject.AddComponent<UIHomeAmbient>();
            amb.Build(node);
            return amb;
        }

        void Build(RectTransform host)
        {
            rootRt = host;
            // 1) Three soft drifting sky clouds behind logo & upper diorama sky
            Vector2[] cloudSizes = { new Vector2(280f, 82f), new Vector2(230f, 68f), new Vector2(190f, 56f) };
            float[] cloudAlphas = { 0.30f, 0.24f, 0.20f };
            for (int i = 0; i < clouds.Length; i++)
            {
                var c = UI.Img("cloud" + i, host, "ui-glow-round-soft", new Color(1f, 1f, 1f, cloudAlphas[i]));
                c.type = UnityEngine.UI.Image.Type.Simple;
                c.raycastTarget = false;
                UI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(cloudStartX[i], cloudY[i]), cloudSizes[i]);
                clouds[i] = c.rectTransform;
            }

            // 2) Subtle swaying pennant on the upper-right diorama skyline
            var penHost = UI.Node("skyPennant", host);
            UI.Place(penHost, new Vector2(0.5f, 0.5f), new Vector2(204f, 246f), new Vector2(36f, 14f), new Vector2(0f, 0.5f));
            var penImg = UI.Rect("flag", penHost, new Color(1f, 0.84f, 0.26f, 0.58f));
            penImg.raycastTarget = false;
            UI.Stretch(penImg.rectTransform, 0f, 2f, 4f, 2f);
            pennantRt = penHost;

            // 3) Five staggered sunlit window glints across the diorama buildings
            Vector2[] gPos = {
                new Vector2(-220f, 86f), new Vector2(-95f, 165f), new Vector2(118f, 142f),
                new Vector2(216f, 38f),  new Vector2(-148f, -64f)
            };
            float[] gSz = { 18f, 22f, 20f, 16f, 18f };
            for (int i = 0; i < glints.Length; i++)
            {
                var g = UI.Img("glint" + i, host, "fx-sparkle-4pt", new Color(1f, 0.96f, 0.72f, 0f));
                g.type = UnityEngine.UI.Image.Type.Simple;
                g.preserveAspect = true;
                g.raycastTarget = false;
                UI.Place(g.rectTransform, new Vector2(0.5f, 0.5f), gPos[i], new Vector2(gSz[i], gSz[i]));
                glints[i] = g;
            }
        }

        void OnApplicationPause(bool paused) { appPaused = paused; }

        void Update()
        {
            if (rootRt == null || appPaused) return;
            bool rm = Save.D != null && Save.D.rm;
            if (rm)
            {
                for (int i = 0; i < clouds.Length; i++)
                    if (clouds[i] != null && clouds[i].gameObject.activeSelf) clouds[i].gameObject.SetActive(false);
                if (pennantRt != null && pennantRt.gameObject.activeSelf) pennantRt.gameObject.SetActive(false);
                for (int i = 0; i < glints.Length; i++)
                    if (glints[i] != null && glints[i].gameObject.activeSelf) glints[i].gameObject.SetActive(false);
                return;
            }

            float t = Time.unscaledTime;
            for (int i = 0; i < clouds.Length; i++)
            {
                var c = clouds[i];
                if (c == null) continue;
                if (!c.gameObject.activeSelf) c.gameObject.SetActive(true);
                float span = 1140f;
                float x = Mathf.Repeat(cloudStartX[i] + 570f + t * cloudSpeed[i], span) - 570f;
                c.anchoredPosition = new Vector2(x, cloudY[i] + Mathf.Sin(t * 0.45f + i * 1.7f) * 3.5f);
            }

            if (pennantRt != null)
            {
                if (!pennantRt.gameObject.activeSelf) pennantRt.gameObject.SetActive(true);
                float ang = Mathf.Sin(t * 1.55f) * 6.5f + Mathf.Sin(t * 3.1f) * 2.2f;
                pennantRt.localEulerAngles = new Vector3(0f, 0f, ang);
                float sx = 0.88f + 0.12f * Mathf.Cos(t * 2.4f);
                pennantRt.localScale = new Vector3(sx, 1f, 1f);
            }

            for (int i = 0; i < glints.Length; i++)
            {
                var g = glints[i];
                if (g == null) continue;
                if (!g.gameObject.activeSelf) g.gameObject.SetActive(true);
                float cyc = Mathf.Repeat(t + glintPhase[i], glintPeriod[i]);
                float a = 0f;
                float sc = 0.7f;
                if (cyc < 1.15f)
                {
                    float u = cyc / 1.15f;
                    float w = Mathf.Sin(u * Mathf.PI);
                    a = w * w * 0.34f;
                    sc = 0.70f + 0.42f * w;
                }
                g.color = new Color(1f, 0.96f, 0.72f, a);
                g.rectTransform.localScale = new Vector3(sc, sc, 1f);
            }
        }
    }

    // U-305 Batch 2: Gentle pulsing beacon for the active City Map node & its golden sparkles (RM-safe, pause-safe)
    public class UIMapNodePulse : MonoBehaviour
    {
        public UnityEngine.UI.Image glowImg;
        public UnityEngine.UI.Image[] sparkles;
        public float period = Motion.MapNodePulsePeriod;
        bool appPaused;

        void OnApplicationPause(bool paused) { appPaused = paused; }

        void Update()
        {
            if (appPaused) return;
            bool rm = Save.D != null && Save.D.rm;
            if (rm)
            {
                transform.localScale = Vector3.one;
                if (glowImg != null) glowImg.color = Color.white;
                if (sparkles != null)
                    for (int i = 0; i < sparkles.Length; i++)
                        if (sparkles[i] != null) { sparkles[i].rectTransform.localScale = Vector3.one; sparkles[i].color = Color.white; }
                return;
            }
            float t = Time.unscaledTime;
            float w = 0.5f - 0.5f * Mathf.Cos((t / Mathf.Max(0.4f, period)) * Mathf.PI * 2f);
            float sc = 1f + 0.052f * w;
            transform.localScale = new Vector3(sc, sc, 1f);
            if (glowImg != null)
            {
                float gs = 0.96f + 0.10f * w;
                glowImg.rectTransform.localScale = new Vector3(gs, gs, 1f);
                glowImg.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.70f, 1f, w));
            }
            if (sparkles != null)
            {
                for (int i = 0; i < sparkles.Length; i++)
                {
                    var sp = sparkles[i];
                    if (sp == null) continue;
                    float sw = 0.5f + 0.5f * Mathf.Sin(t * 3.4f + i * 2.1f);
                    float ss = 0.72f + 0.42f * sw;
                    sp.rectTransform.localScale = new Vector3(ss, ss, 1f);
                    sp.color = new Color(1f, 0.98f, 0.84f, 0.45f + 0.55f * sw);
                }
            }
        }
    }

    // U-321(6): Keeps EventSystem.pixelDragThreshold synced to ~9 pt across orientation/resolution/scale changes
    public class DragThresholdSync : MonoBehaviour
    {
        float lastScale = -1f;
        void Update()
        {
            float s = UI.Scale;
            if (Mathf.Abs(s - lastScale) > 0.01f)
            {
                lastScale = s;
                UI.SyncDragThreshold();
            }
        }
    }

    // U-321(4): Button subclass that blocks pointer clicks (ALL onClick listeners) while a parent ScrollRect is dragging,
    // gliding rapidly, or within 0.14 s of drag end. Programmatic onClick.Invoke() (used by automated benches) is unaffected.
    public class UIScrollSafeButton : UnityEngine.UI.Button
    {
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (UIScrollTapGuard.ShouldBlockClick(this)) return;
            base.OnPointerClick(eventData);
        }
    }

    // U-321(4): Guards ScrollRect child buttons from accidental clicks during active scrolling or fast momentum flick-stops
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-321: UAL0010/0013
    public class UIScrollTapGuard : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        public static float BlockUntilUnscaled;
        public static bool Dragging { get; private set; }
        public static void MarkScrollDrag(bool active)
        {
            Dragging = active;
            BlockUntilUnscaled = Time.unscaledTime + (active ? 0.16f : 0.14f);
        }
        public static bool ShouldBlockClick(Component target)
        {
            if (target == null) return false;
            var sr = target.GetComponentInParent<ScrollRect>();
            if (sr == null) return false;
            if (Dragging || Time.unscaledTime < BlockUntilUnscaled) return true;
            return sr.velocity.sqrMagnitude > 2500f;
        }
        public void OnBeginDrag(PointerEventData e)
        {
            MarkScrollDrag(true);
            if (e != null) { e.pointerPress = null; e.rawPointerPress = null; }
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }
        public void OnEndDrag(PointerEventData e)
        {
            MarkScrollDrag(false);
        }
        void OnDisable() { Dragging = false; }
    }

    // U-321: Shared swipe/gesture system (one unified class & Motion timing):
    // - Excludes iOS system gesture zones (bottom 24 pt, left 16 pt edge)
    // - Locks drag direction after ~10 pt (horizontal vs vertical)
    // - 1:1 live finger tracking (<= 1 frame lag), soft rubber-band at edges, velocity + 25% commit, OutCubic glide (instant on Reduce Motion)
    // - Subtle haptic via Services.Haptics.Play("ui_tap") on commit (respects Vibration toggle)
    public class UISwipeGesture : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public enum Mode { HorizontalCarousel, HorizontalTab, HorizontalAndVertical, PullDownDismiss }

        public Mode mode = Mode.HorizontalTab;
        public RectTransform trackRt;        // visual target moved horizontally (or downward in PullDownDismiss)
        public RectTransform verticalRt;     // optional secondary target moved vertically (HorizontalAndVertical: City Map nodesLayer)
        public UnityEngine.UI.Image fadeBackdrop;   // optional backdrop dimmed proportionally in PullDownDismiss

        // HorizontalCarousel config
        public int pageCount = 1;
        public int currentPage = 0;
        public float pageStep = 400f;
        public float baseTrackX = 0f;
        public Action<int> onPageChanged;

        // HorizontalTab config
        public bool canSwipeLeft;            // drag finger left -> next tab on right (e.g. Home -> Map, Shop -> Home)
        public bool canSwipeRight;           // drag finger right -> prev tab on left (e.g. Home -> Shop, Map -> Home)
        public Action onSwipeLeft;
        public Action onSwipeRight;
        // U-338(b): Live side-by-side tab drag callbacks (dx in logical pt, velX in pt/s)
        public Action<float> onHorizDrag;
        public Action<float, float> onHorizEnd;

        // Vertical chapter config (City Map)
        public bool canSwipeUp;              // drag finger up -> next/higher or lower chapter
        public bool canSwipeDown;
        public Action onSwipeUp;
        public Action onSwipeDown;

        // PullDownDismiss config (Settings, claimed Daily Gift, non-ready Chest preview ONLY)
        public Action onDismiss;
        public float dismissDistPt = 90f;

        bool validStart;
        bool dragging;
        int lockAxis;   // 0=none, 1=horiz, 2=vert
        Vector2 startPos, prevPos, dragLockOffset;
        float prevTime;
        float velX, velY;
        Vector2 trackOrigin, vertOrigin;
        float backdropBaseAlpha;
        Coroutine snapCo;

        void OnDisable()
        {
            if (dragging && lockAxis == 1 && onHorizEnd != null)
            {
                dragging = false; lockAxis = 0;
                onHorizEnd(0f, 0f);
                return;
            }
            dragging = false; lockAxis = 0;
        }

        public static bool IsInSystemEdge(Vector2 screenPos)
        {
            float sc = Mathf.Max(1f, UI.Scale);
            return screenPos.y < 24f * sc || screenPos.x < 16f * sc;
        }

        public static float RubberBand(float delta, float limit)
        {
            float a = Mathf.Abs(delta);
            if (a <= 0.001f || limit <= 1f) return delta * 0.30f;
            float r = (a * 0.32f * limit) / (limit + a * 0.32f);
            return Mathf.Sign(delta) * r;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (e == null) return;
            validStart = !IsInSystemEdge(e.position);
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (e == null) return;
            if (!validStart && IsInSystemEdge(e.pressPosition)) return;
            validStart = !IsInSystemEdge(e.pressPosition);
            if (!validStart) return;
            if (snapCo != null) { UI.Stop(snapCo); snapCo = null; }
            dragging = true;
            lockAxis = 0;
            startPos = e.pressPosition;
            prevPos = e.position;
            dragLockOffset = Vector2.zero;
            prevTime = Time.unscaledTime;
            velX = velY = 0f;
            if (trackRt != null) trackOrigin = trackRt.anchoredPosition;
            if (verticalRt != null) vertOrigin = verticalRt.anchoredPosition;
            if (fadeBackdrop != null) backdropBaseAlpha = fadeBackdrop.color.a;
        }

        public void OnDrag(PointerEventData e)
        {
            if (!dragging || e == null) return;
            float sc = Mathf.Max(0.5f, UI.Scale);
            float now = Time.unscaledTime;
            float dt = Mathf.Max(0.004f, now - prevTime);
            Vector2 dPx = e.position - startPos;
            Vector2 dPt = dPx / sc;
            Vector2 stepPt = (e.position - prevPos) / sc;
            velX = Mathf.Lerp(velX, stepPt.x / dt, 0.55f);
            velY = Mathf.Lerp(velY, stepPt.y / dt, 0.55f);
            prevPos = e.position;
            prevTime = now;

            if (lockAxis == 0)
            {
                if (dPt.magnitude < 10f) return;
                if (mode == Mode.HorizontalCarousel || mode == Mode.HorizontalTab)
                {
                    if (Mathf.Abs(dPt.x) >= Mathf.Abs(dPt.y) * 1.10f) lockAxis = 1;
                    else { dragging = false; return; }
                }
                else if (mode == Mode.PullDownDismiss)
                {
                    if (dPt.y < -6f && Mathf.Abs(dPt.y) >= Mathf.Abs(dPt.x) * 1.25f) lockAxis = 2;
                    else { dragging = false; return; }
                }
                else // HorizontalAndVertical (City Map)
                {
                    lockAxis = Mathf.Abs(dPt.x) >= Mathf.Abs(dPt.y) * 1.15f ? 1 : 2;
                }
                dragLockOffset = dPt;
                // Cancel any child button press once gesture locks
                e.pointerPress = null;
                e.rawPointerPress = null;
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            }

            Vector2 effPt = dPt - dragLockOffset;
            if (mode == Mode.HorizontalCarousel && lockAxis == 1 && trackRt != null)
            {
                float targetBase = baseTrackX - currentPage * pageStep;
                float dx = effPt.x;
                bool atLeftEnd = currentPage <= 0 && dx > 0f;
                bool atRightEnd = currentPage >= pageCount - 1 && dx < 0f;
                float applied = (atLeftEnd || atRightEnd) ? RubberBand(dx, pageStep * 0.45f) : dx;
                trackRt.anchoredPosition = new Vector2(targetBase + applied, trackOrigin.y);
            }
            else if (mode == Mode.HorizontalTab || (mode == Mode.HorizontalAndVertical && lockAxis == 1))
            {
                float dx = effPt.x;
                if (onHorizDrag != null)
                {
                    onHorizDrag(dx);
                }
                else if (trackRt != null)
                {
                    bool blocked = (dx < 0f && !canSwipeLeft) || (dx > 0f && !canSwipeRight);
                    float applied = blocked ? RubberBand(dx, 140f) : Mathf.Clamp(dx, -UI.Size.x * 0.65f, UI.Size.x * 0.65f);
                    trackRt.anchoredPosition = new Vector2(trackOrigin.x + applied, trackOrigin.y);
                }
            }
            else if (mode == Mode.HorizontalAndVertical && lockAxis == 2)
            {
                var vRt = verticalRt != null ? verticalRt : trackRt;
                if (vRt != null)
                {
                    float dy = effPt.y;
                    bool blocked = (dy > 0f && !canSwipeUp) || (dy < 0f && !canSwipeDown);
                    float applied = blocked ? RubberBand(dy, 160f) : Mathf.Clamp(dy, -UI.Size.y * 0.45f, UI.Size.y * 0.45f);
                    vRt.anchoredPosition = new Vector2(vertOrigin.x, vertOrigin.y + applied);
                }
            }
            else if (mode == Mode.PullDownDismiss && lockAxis == 2 && trackRt != null)
            {
                float dy = Mathf.Min(0f, effPt.y);
                trackRt.anchoredPosition = new Vector2(trackOrigin.x, trackOrigin.y + dy);
                if (fadeBackdrop != null && backdropBaseAlpha > 0.01f)
                {
                    float k = Mathf.Clamp01(1f - (-dy) / (dismissDistPt * 2.6f));
                    var c = fadeBackdrop.color;
                    fadeBackdrop.color = new Color(c.r, c.g, c.b, backdropBaseAlpha * Mathf.Lerp(0.30f, 1f, k));
                }
            }
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!dragging) return;
            dragging = false;
            float sc = Mathf.Max(0.5f, UI.Scale);
            Vector2 dPt = e != null ? (e.position - startPos) / sc : Vector2.zero;
            bool rm = Save.D != null && Save.D.rm;

            if (mode == Mode.HorizontalCarousel && lockAxis == 1)
            {
                int next = currentPage;
                float thresh = Mathf.Max(44f, pageStep * 0.25f);
                if ((dPt.x < -thresh || (velX < -360f && dPt.x < -16f)) && currentPage < pageCount - 1) next = currentPage + 1;
                else if ((dPt.x > thresh || (velX > 360f && dPt.x > 16f)) && currentPage > 0) next = currentPage - 1;
                bool changed = next != currentPage;
                currentPage = next;
                GoToPage(currentPage, !rm);
                if (changed)
                {
                    if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                    onPageChanged?.Invoke(currentPage);
                }
            }
            else if (mode == Mode.HorizontalTab || (mode == Mode.HorizontalAndVertical && lockAxis == 1))
            {
                if (onHorizEnd != null)
                {
                    onHorizEnd(dPt.x - dragLockOffset.x, velX);
                }
                else
                {
                    float thresh = Mathf.Max(68f, UI.Size.x * 0.22f);
                    if (canSwipeLeft && (dPt.x < -thresh || (velX < -420f && dPt.x < -22f)))
                    {
                        if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                        if (trackRt != null) trackRt.anchoredPosition = trackOrigin;
                        onSwipeLeft?.Invoke();
                    }
                    else if (canSwipeRight && (dPt.x > thresh || (velX > 420f && dPt.x > 22f)))
                    {
                        if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                        if (trackRt != null) trackRt.anchoredPosition = trackOrigin;
                        onSwipeRight?.Invoke();
                    }
                    else
                    {
                        SpringBack(trackRt, trackOrigin, rm);
                    }
                }
            }
            else if (mode == Mode.HorizontalAndVertical && lockAxis == 2)
            {
                var vRt = verticalRt != null ? verticalRt : trackRt;
                float thresh = Mathf.Max(72f, UI.Size.y * 0.14f);
                if (canSwipeUp && (dPt.y > thresh || (velY > 360f && dPt.y > 22f)))
                {
                    if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                    if (vRt != null) vRt.anchoredPosition = vertOrigin;
                    onSwipeUp?.Invoke();
                }
                else if (canSwipeDown && (dPt.y < -thresh || (velY < -360f && dPt.y < -22f)))
                {
                    if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                    if (vRt != null) vRt.anchoredPosition = vertOrigin;
                    onSwipeDown?.Invoke();
                }
                else
                {
                    SpringBack(vRt, vertOrigin, rm);
                }
            }
            else if (mode == Mode.PullDownDismiss && lockAxis == 2)
            {
                if (-dPt.y > dismissDistPt || (velY < -420f && -dPt.y > 24f))
                {
                    if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                    onDismiss?.Invoke();
                }
                else
                {
                    SpringBack(trackRt, trackOrigin, rm);
                    if (fadeBackdrop != null && backdropBaseAlpha > 0.01f)
                    {
                        var c = fadeBackdrop.color;
                        fadeBackdrop.color = new Color(c.r, c.g, c.b, backdropBaseAlpha);
                    }
                }
            }
            lockAxis = 0;
        }

        public void GoToPage(int page, bool animate)
        {
            currentPage = Mathf.Clamp(page, 0, Mathf.Max(0, pageCount - 1));
            if (trackRt == null) return;
            float targetX = baseTrackX - currentPage * pageStep;
            if (snapCo != null) { UI.Stop(snapCo); snapCo = null; }
            bool rm = Save.D != null && Save.D.rm;
            if (!animate || rm)
            {
                trackRt.anchoredPosition = new Vector2(targetX, trackRt.anchoredPosition.y);
                return;
            }
            float startX = trackRt.anchoredPosition.x;
            float y = trackRt.anchoredPosition.y;
            snapCo = UI.Run(UI.Tween(0.20f, u =>
            {
                if (trackRt == null) return;
                trackRt.anchoredPosition = new Vector2(Mathf.Lerp(startX, targetX, Motion.OutCubic(u)), y);
            }));
        }

        void SpringBack(RectTransform rt, Vector2 dest, bool instant)
        {
            if (rt == null) return;
            if (snapCo != null) { UI.Stop(snapCo); snapCo = null; }
            if (instant) { rt.anchoredPosition = dest; return; }
            Vector2 from = rt.anchoredPosition;
            snapCo = UI.Run(UI.Tween(0.18f, u =>
            {
                if (rt == null) return;
                rt.anchoredPosition = Vector2.Lerp(from, dest, Motion.OutCubic(u));
            }));
        }
    }

    // U-321(2,4): Coordinates vertical ScrollRect scrolling with horizontal tab swipe (direction-locked after ~10 pt)
    // and smoothly fades the bottom scroll affordance gradient when reaching the end of the Shop list.
    public class UIScrollSwipeRouter : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public ScrollRect scrollRect;
        public RectTransform tabSlideRt;
        public CanvasGroup bottomFadeCg;
        public bool canSwipeLeft;
        public bool canSwipeRight;
        public Action onSwipeLeft;
        public Action onSwipeRight;
        // U-338(b): Live side-by-side tab drag callbacks (dx in logical pt, velX in pt/s)
        public Action<float> onHorizDrag;
        public Action<float, float> onHorizEnd;

        bool validStart;
        bool routeHoriz;
        bool routingScroll;
        Vector2 startPos, prevPos;
        float pressTime, dragStartTime, prevTime, lastMoveTime, velX, velY, lockDx;
        int dragTicks;
        Vector2 slideOrigin;
        Coroutine snapCo;

        void OnDisable()
        {
            if (routingScroll) UIScrollTapGuard.MarkScrollDrag(false);
            bool wasHoriz = routeHoriz;
            routingScroll = false;
            routeHoriz = false;
            if (wasHoriz && onHorizEnd != null) onHorizEnd(0f, 0f);
        }

        void Update()
        {
            if (bottomFadeCg == null || scrollRect == null || scrollRect.content == null) return;
            var vp = scrollRect.viewport != null ? scrollRect.viewport : (RectTransform)scrollRect.transform;
            float overflow = scrollRect.content.rect.height - vp.rect.height;
            float targetA = overflow > 16f ? Mathf.Clamp01((scrollRect.verticalNormalizedPosition - 0.015f) / 0.08f) : 0f;
            bottomFadeCg.alpha = Mathf.MoveTowards(bottomFadeCg.alpha, targetA, Time.unscaledDeltaTime * 8f);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (e != null)
            {
                validStart = !UISwipeGesture.IsInSystemEdge(e.position);
                pressTime = Time.unscaledTime;
            }
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (e == null) return;
            validStart = !UISwipeGesture.IsInSystemEdge(e.pressPosition);
            if (snapCo != null) { UI.Stop(snapCo); snapCo = null; }
            startPos = e.pressPosition;
            prevPos = e.position;
            float now = Time.unscaledTime;
            dragStartTime = prevTime = lastMoveTime = now;
            if (pressTime <= 0f || now - pressTime > 1.5f) pressTime = now;
            dragTicks = 0;
            velX = 0f;
            velY = 0f;
            lockDx = 0f;
            routeHoriz = false;
            routingScroll = false;
            if (tabSlideRt != null) slideOrigin = tabSlideRt.anchoredPosition;

            float sc = Mathf.Max(0.5f, UI.Scale);
            Vector2 dPt = (e.position - startPos) / sc;
            if (dPt.magnitude >= 10f) TryLockAxis(e, dPt);
        }

        void BeginScrollFromPress(PointerEventData e)
        {
            if (scrollRect == null || e == null) return;
            routingScroll = true;
            UIScrollTapGuard.MarkScrollDrag(true);
            e.pointerPress = null;
            e.rawPointerPress = null;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            // U-338(c): Anchor ScrollRect drag start at pressPosition (not late e.position at low FPS) so fast vertical swipes keep full distance & inertia
            Vector2 curPos = e.position;
            Vector2 curDelta = e.delta;
            e.position = startPos;
            e.delta = Vector2.zero;
            scrollRect.OnBeginDrag(e);
            e.position = curPos;
            e.delta = curPos - startPos;
            scrollRect.OnDrag(e);
            e.delta = curDelta;
        }

        void TryLockAxis(PointerEventData e, Vector2 dPt)
        {
            if (validStart && Mathf.Abs(dPt.x) > Mathf.Abs(dPt.y) * 1.35f)
            {
                routeHoriz = true;
                lockDx = dPt.x;
                e.pointerPress = null;
                e.rawPointerPress = null;
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            }
            else if (scrollRect != null)
            {
                BeginScrollFromPress(e);
            }
        }

        public void OnDrag(PointerEventData e)
        {
            if (e == null) return;
            float sc = Mathf.Max(0.5f, UI.Scale);
            Vector2 dPt = (e.position - startPos) / sc;
            float now = Time.unscaledTime;
            float dt = Mathf.Max(0.004f, now - prevTime);
            float stepX = e.position.x - prevPos.x;
            float stepY = e.position.y - prevPos.y;
            velX = Mathf.Lerp(velX, (stepX / sc) / dt, 0.55f);
            velY = Mathf.Lerp(velY, stepY / dt, 0.55f);
            if (Mathf.Abs(stepX) > 0.75f || Mathf.Abs(stepY) > 0.75f) lastMoveTime = now;
            dragTicks++;
            prevPos = e.position;
            prevTime = now;

            bool justLockedScroll = false;
            if (!routeHoriz && !routingScroll && dPt.magnitude >= 10f)
            {
                TryLockAxis(e, dPt);
                justLockedScroll = routingScroll;
            }

            if (routeHoriz)
            {
                float dx = dPt.x - lockDx;
                if (onHorizDrag != null)
                {
                    onHorizDrag(dx);
                }
                else if (tabSlideRt != null)
                {
                    bool blocked = (dx < 0f && !canSwipeLeft) || (dx > 0f && !canSwipeRight);
                    float applied = blocked ? UISwipeGesture.RubberBand(dx, 140f) : Mathf.Clamp(dx, -UI.Size.x * 0.65f, UI.Size.x * 0.65f);
                    tabSlideRt.anchoredPosition = new Vector2(slideOrigin.x + applied, slideOrigin.y);
                }
            }
            else if (routingScroll && !justLockedScroll && scrollRect != null)
            {
                scrollRect.OnDrag(e);
            }
        }

        public void OnEndDrag(PointerEventData e)
        {
            float sc = Mathf.Max(0.5f, UI.Scale);
            float now = Time.unscaledTime;
            // U-338(c): Recover ultra-fast 1-frame vertical or horizontal flicks at low FPS (e.g. 1100 px / 150 ms @ 15 fps) where OnEndDrag fires before a second OnDrag tick
            if (!routeHoriz && !routingScroll && e != null)
            {
                Vector2 endDPt = (e.position - startPos) / sc;
                if (validStart && Mathf.Abs(endDPt.x) >= 48f && Mathf.Abs(endDPt.x) > Mathf.Abs(endDPt.y) * 1.35f && onHorizEnd != null)
                {
                    float flickDt = Mathf.Max(0.03f, now - (pressTime > 0f && now - pressTime <= 0.6f ? pressTime : dragStartTime));
                    onHorizEnd(endDPt.x, endDPt.x / flickDt);
                    return;
                }
                if (scrollRect != null && Mathf.Abs(endDPt.y) >= 10f && Mathf.Abs(endDPt.y) >= Mathf.Abs(endDPt.x))
                    BeginScrollFromPress(e);
            }

            if (routingScroll && scrollRect != null)
            {
                routingScroll = false;
                UIScrollTapGuard.MarkScrollDrag(false);
                scrollRect.OnEndDrag(e);
                bool recentlyMoved = dragTicks == 0 || (now - lastMoveTime) <= 0.085f;
                if (scrollRect.inertia && e != null && recentlyMoved)
                {
                    float totalDt = Mathf.Max(0.03f, now - (pressTime > 0f && now - pressTime <= 0.6f ? pressTime : dragStartTime));
                    float avgVelY = (e.position.y - startPos.y) / totalDt;
                    bool isFastFlick = dragTicks <= 1 || totalDt <= 0.22f;
                    float bestVelY = isFastFlick && Mathf.Abs(avgVelY) > Mathf.Abs(velY) ? avgVelY : velY;
                    float canvasVelY = Mathf.Clamp(bestVelY / sc, -4200f, 4200f);
                    if (Mathf.Abs(canvasVelY) > 120f && (Mathf.Abs(scrollRect.velocity.y) < Mathf.Abs(canvasVelY) * 0.72f || Mathf.Sign(scrollRect.velocity.y) != Mathf.Sign(canvasVelY)))
                        scrollRect.velocity = new Vector2(scrollRect.velocity.x, canvasVelY);
                }
                return;
            }
            if (!routeHoriz) return;
            routeHoriz = false;
            Vector2 dPt = e != null ? (e.position - startPos) / sc : Vector2.zero;
            if (onHorizEnd != null)
            {
                onHorizEnd(dPt.x - lockDx, velX);
                return;
            }
            float thresh = Mathf.Max(68f, UI.Size.x * 0.22f);
            bool rm = Save.D != null && Save.D.rm;
            if (canSwipeLeft && (dPt.x < -thresh || (velX < -420f && dPt.x < -22f)))
            {
                if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                if (tabSlideRt != null) tabSlideRt.anchoredPosition = slideOrigin;
                onSwipeLeft?.Invoke();
            }
            else if (canSwipeRight && (dPt.x > thresh || (velX > 420f && dPt.x > 22f)))
            {
                if (Services.Haptics != null) Services.Haptics.Play("ui_tap");
                if (tabSlideRt != null) tabSlideRt.anchoredPosition = slideOrigin;
                onSwipeRight?.Invoke();
            }
            else if (tabSlideRt != null)
            {
                if (rm) tabSlideRt.anchoredPosition = slideOrigin;
                else
                {
                    Vector2 from = tabSlideRt.anchoredPosition;
                    snapCo = UI.Run(UI.Tween(0.18f, u =>
                    {
                        if (tabSlideRt == null) return;
                        tabSlideRt.anchoredPosition = Vector2.Lerp(from, slideOrigin, Motion.OutCubic(u));
                    }));
                }
            }
        }
    }
}
