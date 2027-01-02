// Responsive Unity-native flow overlays: CLEARED! stamp, Lose card, Pause, Intro cards, Booster GetMore, and Tutorial ring.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Overlays
    {
        // U-101 / U-305: Celebration palettes live in K1ConfettiPal & FwPal below.
        static Sprite pagerDotSpr;

        static Sprite GetPagerDotSprite()
        {
            if (pagerDotSpr != null) return pagerDotSpr;
            const int S = 16;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontUnloadUnusedAsset };
            var px = new Color[S * S];
            float c = (S - 1) * 0.5f, r = S * 0.44f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.65f);
                    px[y * S + x] = new Color(1f, 1f, 1f, a);
                }
            tex.SetPixels(px); tex.Apply(false, true);
            pagerDotSpr = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f));
            pagerDotSpr.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return pagerDotSpr;
        }

        // the icon of a booster / new material opening (U-96e / U-102 art; U-286 win-card progress bar)
        static string UnlockIcon(IntroDef d)
        {
            if (d.how == "unlock") { var b = Boosters.Get(d.id); return b != null ? b.icon : "ic-boosts"; }
            string ic = NewCardArt(!string.IsNullOrEmpty(d.title) ? d.title : d.id);
            return ic == "card-keep" ? "card-keep-school" : ic;
        }

        static string UnlockName(IntroDef d)
        {
            if (d == null) return "Unlock";
            if (d.how == "unlock") { var b = Boosters.Get(d.id); if (b != null && !string.IsNullOrEmpty(b.name)) return b.name; }
            if (!string.IsNullOrEmpty(d.title)) return d.title;
            return d.id ?? "Unlock";
        }

        // U-204: Self-contained coin-fountain scatter + bounce into pile + curved flight to wallet (with wallet pop & sparkle hit!)
        static void FlyCoinsDelta(RectTransform overlayRoot, RectTransform fromRt, RectTransform toRt, int delta, Action<int> addShown, int count, float delay, Action onComplete = null)
        {
            if (overlayRoot == null || delta <= 0) { onComplete?.Invoke(); return; }
            UI.Run(FlyCoinsRoutine(overlayRoot, fromRt, toRt, delta, addShown, count, delay, onComplete));
        }

        static IEnumerator FlyCoinsRoutine(RectTransform overlayRoot, RectTransform fromRt, RectTransform toRt, int delta, Action<int> addShown, int count, float delay, Action onComplete = null)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (overlayRoot == null) { onComplete?.Invoke(); yield break; }
            if (Save.D.rm || fromRt == null || toRt == null || count <= 0)
            {
                addShown?.Invoke(delta);
                if (toRt != null) UI.Bump(toRt, 1.12f, 0.16f);
                onComplete?.Invoke();
                yield break;
            }
            Canvas.ForceUpdateCanvases();
            var wFrom = fromRt.TransformPoint(fromRt.rect.center);
            var wTo = toRt.TransformPoint(toRt.rect.center);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wFrom), null, out var p0);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wTo), null, out var p1);
            int landed = 0;
            int paid = 0;
            for (int i = 0; i < count; i++)
            {
                if (overlayRoot == null) { onComplete?.Invoke(); yield break; }
                var coin = UI.Img("flyCoin" + i, overlayRoot, "ic-coin-gold");
                coin.type = UnityEngine.UI.Image.Type.Simple; coin.preserveAspect = true; coin.raycastTarget = false;
                coin.rectTransform.sizeDelta = new Vector2(30f, 30f);
                coin.rectTransform.anchoredPosition = p0;
                // U-204(b): Keep scatter bounce around the coin pile and arc along the right flank so coins never cover the "% Down" stat pill or CLEARED!
                float fan = count > 1 ? ((float)i / (count - 1) * 2f - 1f) : 0f;
                bool toTopRightWallet = p1.x > p0.x + 20f && p1.y > p0.y + 80f;
                var pilePos = p0 + new Vector2(
                    fan * 48f + UnityEngine.Random.Range(-8f, 8f),
                    toTopRightWallet
                        ? UnityEngine.Random.Range(-28f, -4f) - Mathf.Abs(fan) * 8f
                        : UnityEngine.Random.Range(-18f, 14f) - Mathf.Abs(fan) * 10f);
                float hopHeight = toTopRightWallet ? UnityEngine.Random.Range(22f, 38f) : UnityEngine.Random.Range(32f, 56f);
                float flyDelay = 0.06f + i * 0.048f;
                var ctrl = toTopRightWallet
                    ? new Vector2(
                        Mathf.Max(pilePos.x, p1.x) + UnityEngine.Random.Range(36f, 76f),
                        Mathf.Lerp(pilePos.y, p1.y, 0.24f) + UnityEngine.Random.Range(-18f, 14f))
                    : (pilePos + p1) * 0.5f + new Vector2(
                        (fan >= 0f ? 1f : -1f) * UnityEngine.Random.Range(36f, 78f),
                        UnityEngine.Random.Range(48f, 96f));
                UI.Run(FlyOneCoin(overlayRoot, coin, p0, pilePos, hopHeight, flyDelay, ctrl, p1, () =>
                {
                    landed++;
                    int targetPaid = landed == count ? delta : Mathf.RoundToInt(delta * (float)landed / count);
                    int step = targetPaid - paid;
                    paid = targetPaid;
                    if (step > 0) addShown?.Invoke(step);
                    if (toRt != null)
                    {
                        UI.Bump(toRt, 1.16f, 0.13f);
                        SpawnWalletHitSparkles(overlayRoot, p1);
                    }
                    if (AudioMan.I != null) AudioMan.I.Sfx("coin", landed == count ? 1f : 0.57f);   // U-291: the last coin is the full one
                    if (landed >= count) { Services.Haptics.Play("coin_last"); onComplete?.Invoke(); }
                    else if (landed % 2 == 1 && landed < count - 1) Services.Haptics.Play("coin_tick");   // U-109: web glue coin
                }));
                yield return new WaitForSecondsRealtime(0.018f);
            }
        }

        static void SpawnWalletHitSparkles(RectTransform overlayRoot, Vector2 at)
        {
            if (overlayRoot == null || Save.D.rm) return;
            for (int k = 0; k < 3; k++)
            {
                var sp = UI.Img("wSp" + k, overlayRoot, "fx-sparkle-4pt", k == 0 ? Color.white : C.Hex("#FFE048"));
                sp.type = UnityEngine.UI.Image.Type.Simple; sp.preserveAspect = true; sp.raycastTarget = false;
                float sz = UnityEngine.Random.Range(12f, 20f);
                sp.rectTransform.sizeDelta = new Vector2(sz, sz);
                float ang = k * 2.094f + UnityEngine.Random.Range(-0.45f, 0.45f);
                float dist = UnityEngine.Random.Range(18f, 34f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist;
                UI.Run(AnimateHitSparkle(sp, at, at + dir));
            }
        }

        static IEnumerator AnimateHitSparkle(UnityEngine.UI.Image sp, Vector2 a, Vector2 b)
        {
            Color c0 = sp != null ? sp.color : Color.white;
            yield return UI.Tween(0.24f, x =>
            {
                if (sp == null) return;
                float e = UI.OutCubic(x);
                sp.rectTransform.anchoredPosition = Vector2.Lerp(a, b, e);
                float sc = x < 0.35f ? Mathf.Lerp(0.3f, 1.2f, x / 0.35f) : Mathf.Lerp(1.2f, 0f, (x - 0.35f) / 0.65f);
                sp.rectTransform.localScale = new Vector3(sc, sc, 1f);
                sp.rectTransform.localEulerAngles = new Vector3(0f, 0f, x * 90f);
                sp.color = new Color(c0.r, c0.g, c0.b, 1f - x * x);
            });
            if (sp != null) UnityEngine.Object.Destroy(sp.gameObject);
        }

        static IEnumerator FlyOneCoin(RectTransform overlayRoot, UnityEngine.UI.Image coin, Vector2 origin, Vector2 pilePos, float hopHeight, float holdBeforeFly, Vector2 ctrl, Vector2 dest, Action onHit)
        {
            // Phase 1: Pop out into a scattered bouncing pile around the coin stack
            float spinDir = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            yield return UI.Tween(0.24f, x =>
            {
                if (coin == null) return;
                float e = UI.OutCubic(x);
                Vector2 pos = Vector2.Lerp(origin, pilePos, e);
                // Main arc + playful small secondary bounce on landing
                float arc = x < 0.74f
                    ? Mathf.Sin((x / 0.74f) * Mathf.PI) * hopHeight
                    : Mathf.Sin(((x - 0.74f) / 0.26f) * Mathf.PI) * (hopHeight * 0.22f);
                coin.rectTransform.anchoredPosition = pos + new Vector2(0f, arc);
                float sc = x < 0.35f ? Mathf.Lerp(0.32f, 1.22f, x / 0.35f) : Mathf.Lerp(1.22f, 0.96f, (x - 0.35f) / 0.65f);
                coin.transform.localScale = new Vector3(sc, sc, 1f);
                coin.rectTransform.localEulerAngles = new Vector3(0f, 0f, spinDir * x * 140f);
            });
            if (coin == null) { onHit?.Invoke(); yield break; }
            if (holdBeforeFly > 0f) yield return new WaitForSecondsRealtime(holdBeforeFly);
            if (coin == null) { onHit?.Invoke(); yield break; }

            // Phase 2: Graceful curved flight from the scattered pile into the top-right wallet
            float flipPhase = UnityEngine.Random.Range(0f, 6.28f);
            yield return UI.Tween(0.42f, x =>
            {
                if (coin == null) return;
                float u = 1f - x;
                coin.rectTransform.anchoredPosition = u * u * pilePos + 2f * u * x * ctrl + x * x * dest;
                float sc = Mathf.Lerp(1.04f, 0.70f, x);
                float flipX = 0.55f + 0.45f * Mathf.Abs(Mathf.Cos(x * 9.5f + flipPhase));
                coin.transform.localScale = new Vector3(sc * flipX, sc, 1f);
                coin.rectTransform.localEulerAngles = new Vector3(0f, 0f, spinDir * (140f + x * 200f));
            });
            if (coin != null) UnityEngine.Object.Destroy(coin.gameObject);
            onHit?.Invoke();
        }

        // U-129a: buy from inside a card. The reward is already saved when onOk runs (Store.Grant)
        internal static void BuyInline(RectTransform hostRoot, string internalId, string title, string rewardLine, Action onOk)
        {
            Store.Buy(internalId, confirm => ShowInlineMockIap(hostRoot, internalId, title, rewardLine, Iap.Get(internalId).usd, confirm), onOk);
        }

        // Inline Sandbox IAP Confirmation Modal for Lose Fail Offer / Quick Coin Pack / No Ads (U-102 Steps 2, 4 & 5, zero real charge!)
        static void ShowInlineMockIap(RectTransform hostRoot, string internalId, string title, string rewardLine, float usd, Action confirm)
        {
            if (hostRoot == null) return;
            string sku = Screens.StoreSku(internalId);
            string priceStr = "$" + usd.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            var m = UI.Full("inlineMockIap", hostRoot); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.04f, 0.07f, 0.16f, 0.72f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(326, 300));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · IAP" : "TEST · SANDBOX IAP", Vector2.zero, 266f, 70f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tTitle = UI.Txt("tTitle", panel.transform, title + " · " + priceStr, 18, C.Ink, true, TextAnchor.MiddleCenter);
            tTitle.font = UI.bodyBold;
            tTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(12, 12, 8, 8); bVlg.spacing = 4f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;
            var tRew = UI.Txt("rew", box.transform, rewardLine, 14, C.Ink, true, TextAnchor.MiddleCenter);
            tRew.font = UI.bodyBold; tRew.horizontalOverflow = HorizontalWrapMode.Wrap; tRew.verticalOverflow = VerticalWrapMode.Overflow;
            tRew.gameObject.AddComponent<LayoutElement>().minHeight = 20f;
            var tSku = UI.Txt("sku", box.transform, "SKU: " + sku, 11, C.Hex("#4A5D82"), false, TextAnchor.MiddleCenter);
            tSku.font = UI.bodyBold; tSku.resizeTextForBestFit = true; tSku.resizeTextMinSize = 9; tSku.resizeTextMaxSize = 11;
            tSku.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            var note = UI.Txt("note", panel.transform, "Local mock checkout — no real payment.", 12, C.Hex("#6B4208"), false, TextAnchor.MiddleCenter);
            note.font = UI.bodyBold;
            note.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            var row = UI.Node("btns", panel.transform);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 10f; hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;

            var cancelBtn = UI.Btn("cancel", row, "ui-pill-ice", "CANCEL", 16, () =>
            {
                if (Services.Analytics != null) Services.Analytics.Event("iap_cancel", new Dictionary<string, object> { { "sku", sku }, { "id", internalId }, { "usd", usd }, { "mock", true }, { "level", Save.D.level + 1 }, { "coins", Save.D.coins } });
                UnityEngine.Object.Destroy(m.gameObject);
            }, C.Ink, Color.clear);
            if (cancelBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct) ct.font = UI.bodyBold;

            var buyBtn = UI.Btn("simBuy", row, "ui-btn-green-rect", "SIMULATE BUY", 16, () =>
            {
                UnityEngine.Object.Destroy(m.gameObject);
                confirm();
            }, Color.white, C.Hex("#135E24"));
            if (buyBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text bt) { bt.font = UI.bodyBold; UI.Stretch(bt.rectTransform, 6f, 6f, 6f, 3f); }

            UI.Run(UI.Tween(0.22f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }

        // ===================================================================== U-274 / U-279: K1 Shared Card Helpers
        internal static float K1Scale()
        {
            float w = Mathf.Min(UI.Size.x, UI.MaxContentWidth);
            return w > 1f ? w / 440f : 393f / 440f;
        }

        internal static void ApplyK1Slice(UnityEngine.UI.Image im, float k, float extra = 1f)
        {
            if (im == null || im.type != UnityEngine.UI.Image.Type.Sliced) return;
            im.pixelsPerUnitMultiplier = (1f / Mathf.Max(0.45f, k)) * extra;
        }

        internal static UnityEngine.UI.Image BuildK1Backdrop(RectTransform root, float k, out GameObject botFadeGo, float dimAlpha = 0.90f, bool withBotFade = true)
        {
            var dim = UI.Blocker(root, new Color(3f / 255f, 4f / 255f, 12f / 255f, dimAlpha));
            if (!withBotFade)
            {
                botFadeGo = null;
                return dim;
            }
            var bot = UI.Img("dimBot", root, "ui-k-dim-bot");
            bot.type = UnityEngine.UI.Image.Type.Simple; bot.raycastTarget = false;
            bot.rectTransform.anchorMin = new Vector2(0f, 0f);
            bot.rectTransform.anchorMax = new Vector2(1f, 0f);
            bot.rectTransform.pivot = new Vector2(0.5f, 0f);
            bot.rectTransform.anchoredPosition = Vector2.zero;
            bot.rectTransform.sizeDelta = new Vector2(0f, 170f * k);
            botFadeGo = bot.gameObject;
            return dim;
        }

        // U-287: Static K2 celebration confetti (matching mk2.py conf) so both animated & Reduce Motion screens stay crisp
        internal static void SpawnK2StaticConfetti(RectTransform layer, float k, int seed = 4, int count = 34)
        {
            if (layer == null) return;
            var confRng = new System.Random(seed);
            for (int ci = 0; ci < count; ci++)
            {
                float nx = (10f + (float)confRng.NextDouble() * 420f) / 440f;
                float ny = 1f - (40f + (float)confRng.NextDouble() * 520f) / 956f;
                float cw = (7f + (float)confRng.NextDouble() * 5f) * k;
                float ch = (4f + (float)confRng.NextDouble() * 3f) * k;
                float rot = -50f + (float)confRng.NextDouble() * 100f;
                var cf = UI.Rect("k2Conf" + ci, layer, K1ConfettiPal[confRng.Next(K1ConfettiPal.Length)]);
                cf.raycastTarget = false;
                UI.Place(cf.rectTransform, new Vector2(nx, ny), Vector2.zero, new Vector2(cw, ch));
                cf.rectTransform.localEulerAngles = new Vector3(0f, 0f, rot);
            }
        }

        internal static void AttachK1Skyline(UnityEngine.UI.Image card, float k)
        {
            if (card == null) return;
            var clip = UI.Img("cardSkyClip", card.transform, "ui-k-card-mask");
            clip.raycastTarget = false;
            ApplyK1Slice(clip, k);
            UI.Stretch(clip.rectTransform);
            clip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var mask = clip.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var tileGo = UI.Node("skyTile", clip.transform);
            UI.Stretch(tileGo);
            var raw = tileGo.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            raw.raycastTarget = false;
            var tex = Resources.Load<Texture2D>("UI/ui-k-skyline-tile");
            if (tex != null) raw.texture = tex;
            var tiler = tileGo.gameObject.AddComponent<K1SkylineTiler>();
            tiler.tileW = 56f * k;
            tiler.tileH = 56f * k;
            tiler.RefreshNow();
        }

        internal static void AttachK1BarSkyline(UnityEngine.UI.Image bar, float k)
        {
            if (bar == null) return;
            var clip = UI.Img("barSkyClip", bar.transform, "ui-k-well-mask");
            clip.raycastTarget = false;
            ApplyK1Slice(clip, k);
            bool isK2Frame = bar.sprite != null && bar.sprite.name == "ui-k2-chest-frame";
            if (isK2Frame) UI.Stretch(clip.rectTransform, 4.5f * k, 12.5f * k, 4.5f * k, 1.5f * k);
            else UI.Stretch(clip.rectTransform, 10f * k, 16f * k, 10f * k, 10f * k);
            clip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var mask = clip.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var tileGo = UI.Node("skyTile", clip.transform);
            UI.Stretch(tileGo);
            var raw = tileGo.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            raw.raycastTarget = false;
            var tex = Resources.Load<Texture2D>("UI/ui-k-skyline-tile");
            if (tex != null) raw.texture = tex;
            var tiler = tileGo.gameObject.AddComponent<K1SkylineTiler>();
            tiler.tileW = 56f * k;
            tiler.tileH = 56f * k;
            tiler.RefreshNow();
        }

        // U-281: Shared K2 diagonal-stripe overlay helper (45-deg 56x56 pt tile, clipped cleanly inside rounded bars & single-item cards)
        internal static void AttachK2Stripes(Transform parent, float k, float padL, float padB, float padR, float padT, string maskSprite = "ui-k-well-mask")
        {
            if (parent == null) return;
            var clip = UI.Img("k2StripeClip", parent, maskSprite);
            clip.raycastTarget = false;
            ApplyK1Slice(clip, k);
            UI.Stretch(clip.rectTransform, padL, padB, padR, padT);
            clip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var mask = clip.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var tileGo = UI.Node("skyTile", clip.transform);
            UI.Stretch(tileGo);
            var raw = tileGo.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            raw.raycastTarget = false;
            var tex = Resources.Load<Texture2D>("UI/ui-k-skyline-tile");
            if (tex != null) raw.texture = tex;
            var tiler = tileGo.gameObject.AddComponent<K1SkylineTiler>();
            tiler.tileW = 56f * k;
            tiler.tileH = 56f * k;
            tiler.RefreshNow();
        }

        // U-281: Recessed K2 warm-cream item tile with shadowed icon + optional bottom count label
        internal static UnityEngine.UI.Image BuildK2ItemTile(Transform parent, string name, string iconSpr, string countLabel, float k, float iconSz = 0f, int labelFs = 0)
        {
            var tile = UI.Img(name, parent, "ui-k2-offer-tile");
            ApplyK1Slice(tile, k);
            tile.raycastTarget = false;

            bool hasLbl = !string.IsNullOrEmpty(countLabel);
            float lblH = hasLbl ? 26f * k : 0f;
            float sz = iconSz > 1f ? iconSz : (hasLbl ? 64f * k : 74f * k);

            var ic = UI.Img("ic", tile.transform, iconSpr);
            ic.type = UnityEngine.UI.Image.Type.Simple;
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            if (hasLbl)
                UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -3.5f * k), new Vector2(sz, sz), new Vector2(0.5f, 1f));
            else
                UI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(sz, sz));
            UI.AddIconShadow(ic, -4.5f * k, 0.36f);

            if (hasLbl)
            {
                int fs = labelFs > 0 ? labelFs : Mathf.Max(16, Mathf.RoundToInt(24f * k));
                var lbl = UI.CardTxt("n", tile.transform, countLabel, fs, Color.white, TextAnchor.MiddleCenter, C.Hex("#5A2F08"), 2.6f * k, 1.2f * k);
                lbl.resizeTextForBestFit = true; lbl.resizeTextMinSize = 13; lbl.resizeTextMaxSize = fs;
                lbl.rectTransform.anchorMin = new Vector2(0f, 0f);
                lbl.rectTransform.anchorMax = new Vector2(1f, 0f);
                // F126: keep outlined count label + comma descender cleanly inside ui-k2-offer-tile bottom bevel (5.3*k)
                lbl.rectTransform.offsetMin = new Vector2(4f * k, 10f * k);
                lbl.rectTransform.offsetMax = new Vector2(-4f * k, 10f * k + lblH);
            }
            return tile;
        }

        // U-281 / U-302 / LEAD-2: Unified K1/K2 price/action button with >= 12% side padding, >= 18% vertical padding & VND-safe BestFit
        internal static UnityEngine.UI.Button BuildK2PriceBtn(Transform parent, string name, string label, float k, float w, float h, Action onClick, string sprite = "ui-k-btn-green", Color? ol = null, int maxFs = 0)
        {
            var bt = UI.Btn(name, parent, sprite, null, 0, onClick);
            if (bt.targetGraphic is UnityEngine.UI.Image bi) ApplyK1Slice(bi, k, 1.44f);
            // VI-TRI #10: -2.8*k vertical offset compensates PNG bottom shadow so buttons optically center in card rows
            UI.Place((RectTransform)bt.transform, new Vector2(1f, 0.5f), new Vector2(0f, -2.8f * k), new Vector2(w, h), new Vector2(1f, 0.5f));
            string safe = (label ?? "").Replace(' ', '\u00A0');
            bool longStr = safe.Length > 7;
            int fs = maxFs > 0 ? maxFs : Mathf.Max(18, Mathf.RoundToInt((longStr ? 23f : 29f) * k));
            Color stroke = ol ?? (sprite == "ui-k-btn-blue" ? C.Hex("#0A3A80") : sprite == "ui-k2-btn-grey" ? C.Hex("#243047") : C.Hex("#0F5A06"));
            var t = UI.CardTxt("t", bt.transform, safe, fs, Color.white, TextAnchor.MiddleCenter, stroke, 2.8f * k, 1.3f * k);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = longStr ? 10 : 12; t.resizeTextMaxSize = fs;
            // F124 (R6-S5 / U-351): reserve CartoonOutline stroke (2.8*k) outside 12.5% margin so long VND ("1.499.000 ₫", "2.499.000 ₫") always keeps >= 12.8% pad at 1320/1080/750
            float sidePad = Mathf.Max(16f * k, w * 0.125f + 3.2f * k);
            float botPad = Mathf.Max(13f * k, h * 0.21f);
            float topPad = Mathf.Max(7f * k, h * 0.12f);
            UI.Stretch(t.rectTransform, sidePad, botPad, sidePad, topPad);
            return bt;
        }

        internal static PopupCleanupGuard AttachCleanup(GameObject host, Action cleanup)
        {
            if (host == null || cleanup == null) return null;
            var g = host.AddComponent<PopupCleanupGuard>();
            g.onCleanup = cleanup;
            return g;
        }

        internal static UnityEngine.UI.Text BuildK0CoinPill(Transform parent, Vector2 anchor, Vector2 pos, out RectTransform pillRt, bool showPlus, Action onPlus, float k = 0f)
        {
            float s = k > 0.01f ? k : (393f / 440f);
            var pill = UI.Img("coinPill", parent, "ui-k-coin-pill");
            pillRt = pill.rectTransform;
            float h = 42f * s;
            float w = (showPlus ? 164f : 134f) * s;
            UI.Place(pillRt, anchor, pos, new Vector2(w, h), new Vector2(anchor.x, 0.5f));

            var ci = UI.Img("ic", pillRt, "ic-coin-gold");
            ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
            float cSz = 50f * s;
            UI.Place(ci.rectTransform, new Vector2(0f, 0.5f), new Vector2(-6f * s, 0f), new Vector2(cSz, cSz), new Vector2(0f, 0.5f));

            int fs = Mathf.Max(16, Mathf.RoundToInt(23f * s));
            var tx = UI.CardTxt("n", pillRt, Save.D.coins.ToString("N0"), fs, C.Hex("#5A3510"), TextAnchor.MiddleCenter);
            // VI-TRI #1: keep 7+ digit balances strictly on 1 centered line down to 11 pt (lineSpacing 1.6 + single-line height prevents 2-line wrap)
            tx.verticalOverflow = VerticalWrapMode.Truncate;
            tx.lineSpacing = 1.6f;
            tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 11; tx.resizeTextMaxSize = fs;
            tx.rectTransform.anchorMin = new Vector2(0f, 0.5f); tx.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            tx.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            tx.rectTransform.offsetMin = new Vector2(44f * s, -12f * s);
            tx.rectTransform.offsetMax = new Vector2(-(showPlus ? 40f : 14f) * s, 12f * s);

            if (showPlus)
            {
                var pBg = UI.Img("plus", pillRt, "ui-btn-plus");
                float pSz = 32f * s;
                UI.Place(pBg.rectTransform, new Vector2(1f, 0.5f), new Vector2(-5f * s, 0f), new Vector2(pSz, pSz), new Vector2(1f, 0.5f));
                var pb = pBg.gameObject.AddComponent<UnityEngine.UI.Button>();
                pb.navigation = new Navigation { mode = Navigation.Mode.None };
                pb.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); onPlus?.Invoke(); });
                var pIc = UI.Img("ic", pBg.transform, "ui-ic-white-plus");
                pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                UI.Stretch(pIc.rectTransform, 5f * s, 5f * s, 5f * s, 5f * s);
            }
            return tx;
        }

        internal static UnityEngine.UI.Image BuildK0Well(Transform parent, out RectTransform content, float raysOffsetY = 26f, bool withRays = true, float k = 0f)
        {
            float s = k > 0.01f ? k : 1f;
            var well = UI.Img("well", parent, "ui-k-well-cream");
            well.raycastTarget = false;
            if (k > 0.01f) ApplyK1Slice(well, k);
            if (withRays)
            {
                var clip = UI.Img("wellClip", well.transform, "ui-k-well-mask");
                clip.raycastTarget = false;
                if (k > 0.01f) ApplyK1Slice(clip, k);
                UI.Stretch(clip.rectTransform);
                var clipLe = clip.gameObject.AddComponent<LayoutElement>();
                clipLe.ignoreLayout = true;
                var mask = clip.gameObject.AddComponent<Mask>();
                mask.showMaskGraphic = false;

                float rayA = k > 0.01f ? 0.55f : 0.38f;
                var rays = UI.Img("wellRays", clip.transform, "ui-k-well-rays", new Color(1f, 1f, 1f, rayA));
                rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
                float rSz = k > 0.01f ? 640f * k : 540f;
                UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, raysOffsetY), new Vector2(rSz, rSz));
            }

            content = UI.Node("wellContent", well.transform);
            UI.Stretch(content, 10f * s, 12f * s, 10f * s, 10f * s);
            return well;
        }

        // ---------------------------------------------------------------- U-280: K1 Win Celebration ("Cleared!", fireworks + confetti, coin stack, chest bar with lid, twin Next / x2 buttons)
        static readonly Color[] K1ConfettiPal = { C.Hex("#FF4B3E"), C.Hex("#36B6FF"), C.Hex("#FFD52E"), C.Hex("#5BE03A"), C.Hex("#FF8A1F") };

        public static RectTransform Cleared(int levelN, float pct, int baseCoins, int chestFrom, int chestTo, Action onNext, Action onHome, int piggyAdd = 0, int streakChestStep = 0, int streakChestCoins = 0)
        {
            int totalCoins = baseCoins;   // U-82: no TNT BONUS
            // U-125b: chestFrom -> chestTo = chest level before and after this win; equal = an old level replayed, nothing added
            bool chestOpen = chestTo >= Economy.ChestEvery, chestReplay = chestTo == chestFrom;
            int chestPay = chestOpen ? Economy.ChestCoins : 0;
            // U-146(2) (Khai 22/12): the 2x ad doubles the level chest too when it opens on this win
            int x2Pay = totalCoins + chestPay;
            int finalWallet = Save.D.coins;
            int startWallet = Mathf.Max(0, finalWallet - totalCoins - chestPay - streakChestCoins);

            var li = App.I != null ? App.I.Info(levelN - 1) : null;
            bool isBoss = li != null && li.boss;
            bool isHard = li != null && li.hard && !isBoss;
            bool claimed2x = false, watchedRvThisWin = false, rvBusy = false;
            bool useRvFor2x = levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable();
            bool lastLv = !LevelLoop.On && App.I != null && App.I.levels.Count > 0 && levelN >= App.I.levels.Count;   // U-343: the loop has a next one
            MockAds.RecordWin();

            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            UI.HideToast();   // U-276(3): clear any gameplay toast before Win card opens
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("cleared", UI.root); r.SetAsLastSibling();
            r.gameObject.AddComponent<ToastTopGuard>();

            // U-287 K2: 95.5% dark navy backdrop (rgba(3,4,12,0.955)), NO bottom black band during Phase 1 collapse (UX 21:4x b)
            float targetDimA = 0.955f;
            var dim = BuildK1Backdrop(r, k, out _, Save.D.rm ? targetDimA : 0.16f, withBotFade: false);
            bool skipAnim = Save.D.rm;
            var dimSkipBtn = dim.gameObject.AddComponent<UnityEngine.UI.Button>();
            dimSkipBtn.transition = Selectable.Transition.None;
            dimSkipBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            var dimSkipGuard = dim.gameObject.AddComponent<WinDimSkipGuard>();
            dimSkipBtn.onClick.AddListener(() => { if (dimSkipGuard.AllowSkip()) skipAnim = true; });
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var backFxLayer = UI.Full("winBackFx", col);

            // U-305 + U-363(1) + U-359: Static procedural A+B radiant fireworks (zero edge clip, zero title/coin overlap) & confetti ONLY when Reduce Motion is enabled
            if (Save.D.rm)
            {
                WinFireworkCanvas.AttachStaticRM(backFxLayer, k, shortScr);
                SpawnK2StaticConfetti(backFxLayer, k, seed: 4, count: 34);
            }

            // Phase 2 Container (always active in hierarchy so buttons are queryable; CanvasGroup handles reveal)
            var p2 = UI.Full("phase2", col);
            var p2Cg = p2.gameObject.AddComponent<CanvasGroup>();
            p2Cg.alpha = Save.D.rm ? 1f : 0f;
            p2Cg.blocksRaycasts = Save.D.rm;

            // Top Bar geometry computed first so "Cleared!" mathematically clears Home button & wallet >= 8 pt (U-296(5))
            float topPadY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            float topBarBot = topPadY + 52f * k;

            // U-287 K2 + UX 21:4x(b) + U-296(5): Single cohesive celebratory "Cleared!" positioned >= 10 pt below Home button & wallet (accounting for +3 deg tilt)
            float clearW = (shortScr ? 344f : 382f) * k;
            float clearH = clearW / 3.046f;
            float tierScale = isBoss ? 1.03f : isHard ? 1.015f : 1.0f;
            float clearTopExt = (clearH * 0.5f + clearW * 0.5f * 0.0524f) * (0.96f * tierScale);
            float headerRestY = Mathf.Min(shortScr ? -120f * k : -154f * k, -(topBarBot + 10f + clearTopExt));
            float headerSlamY = shortScr ? -236f * k : -292f * k;
            var heroHeader = UI.Node("clearStamp", col);
            UI.Place(heroHeader, new Vector2(0.5f, 1f), new Vector2(0, Save.D.rm ? headerRestY : headerSlamY), new Vector2(416f * k, 128f * k), new Vector2(0.5f, 0.5f));
            heroHeader.localEulerAngles = new Vector3(0f, 0f, 3f);
            var headerCg = heroHeader.gameObject.AddComponent<CanvasGroup>();
            headerCg.blocksRaycasts = false;
            headerCg.alpha = Save.D.rm ? 1f : 0f;

            // U-294(1): High-res pre-rendered "Cleared!" sprite (solid #A32A06 interior in C/e/a/d, outer #FFB52E rim only, zero aliasing at 200% zoom)
            var clearedImg = UI.Img("sTxt", heroHeader, "ui-k2-title-cleared");
            clearedImg.type = UnityEngine.UI.Image.Type.Simple;
            clearedImg.preserveAspect = true;
            clearedImg.raycastTarget = false;
            var lettersRow = clearedImg.rectTransform;
            UI.Place(lettersRow, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(clearW, clearH));
            if (!Save.D.rm) lettersRow.localScale = Vector3.zero;
            var letterRts = new[] { lettersRow };

            // Top Bar: K1 Coin Pill at TOP-LEFT (matching K1/win.png) + clean Home button at TOP-RIGHT
            var top = UI.Node("top", p2);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -topPadY); top.sizeDelta = new Vector2(0, 52f * k);

            var walletTxt = BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out var walletRt, showPlus: false, onPlus: null, k: k);
            int shownWallet = startWallet;
            if (walletTxt != null) walletTxt.text = shownWallet.ToString("N0");
            Action<int> addShownWallet = d =>
            {
                shownWallet = Mathf.Min(Save.D.coins, shownWallet + d);
                if (walletTxt != null) walletTxt.text = shownWallet.ToString("N0");
            };

            // VI-TRI #23 + F123 (R5-S8 + build tune): align gold-rimmed Home frame vertically to walletPill center (|dy| <= 1 px @1080)
            var homeBg = UI.Img("home", top, "ui-k-home-gear-frame");
            homeBg.type = UnityEngine.UI.Image.Type.Simple;
            UI.Place(homeBg.rectTransform, new Vector2(1f, 0.5f), new Vector2(-14f * k, -2.0f * k), new Vector2(56f * k, 61f * k), new Vector2(1f, 0.5f));
            var homeBtn = homeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            homeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            homeBtn.gameObject.AddComponent<UIPressSpring>();
            homeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap");
                UnityEngine.Object.Destroy(r.gameObject);
                MockAds.TryShowPostWinInterstitial(levelN, "win_home", watchedRvThisWin, onHome);
            });
            var homeIc = UI.Img("ic", homeBg.transform, "ui-ic-white-home");
            homeIc.type = UnityEngine.UI.Image.Type.Simple; homeIc.preserveAspect = true; homeIc.raycastTarget = false;
            UI.Place(homeIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2.5f * k), new Vector2(28f * k, 28f * k));

            // Body stack between "Cleared!" and bottom action buttons
            IntroDef upNext; int upDone, upTotal;
            bool hasUnlockProg = Intros.UnlockProgress(Save.D.level, out upNext, out upDone, out upTotal);

            var bodyStack = UI.Node("bodyStack", p2);
            bodyStack.anchorMin = new Vector2(0.5f, 0f);
            bodyStack.anchorMax = new Vector2(0.5f, 1f);
            bodyStack.pivot = new Vector2(0.5f, 0.5f);
            // U-322 layout (K2/win.png & CHU.md): balanced vertical cadence — Coin+Num (~33-57%H) -> ~9%H gap -> Chest (~67-75%H) -> ~7.5%H gap -> Buttons (~83-91%H)
            bool hasStreakBar = streakChestStep > 0 && streakChestCoins > 0;
            bool hasExtraBar = hasUnlockProg || hasStreakBar;
            float botReserve = (shortScr ? 124f : 162f) * k;
            float topReserve = Mathf.Max((shortScr ? 168f : 212f) * k, -headerRestY + clearTopExt + 4f * k);
            float stackHalfW = 202f * k;
            bodyStack.offsetMin = new Vector2(-stackHalfW, botReserve);
            bodyStack.offsetMax = new Vector2(stackHalfW, -topReserve);
            var bsVlg = bodyStack.gameObject.AddComponent<VerticalLayoutGroup>();
            bsVlg.spacing = (shortScr ? (hasExtraBar ? 10f : 18f) : ((hasUnlockProg && hasStreakBar) ? 14f : hasExtraBar ? 22f : 44f)) * k;
            bsVlg.childAlignment = TextAnchor.MiddleCenter;
            bsVlg.childControlWidth = false; bsVlg.childControlHeight = true;
            bsVlg.childForceExpandWidth = false; bsVlg.childForceExpandHeight = false;

            // U-287 + U-302 K2 Coin Hero Stage (matching K2/win.png: coin width 170, +50 clear below coin stack)
            var coinStage = UI.Node("coinStage", bodyStack);
            float stageH = (shortScr ? (hasUnlockProg ? 186f : 204f) : 238f) * k;
            coinStage.sizeDelta = new Vector2(360f * k, stageH);
            var csLe = coinStage.gameObject.AddComponent<LayoutElement>();
            csLe.minWidth = csLe.preferredWidth = 360f * k;
            csLe.minHeight = csLe.preferredHeight = stageH;

            // U-363(1): Clean dark backdrop behind coin stack & "+N" (no muddy golden winGlow halo)
            float coinSz = (shortScr ? (hasUnlockProg ? 148f : 158f) : 172f) * k;

            var coinHero = UI.Img("coinHero", coinStage, "ic-coin-stack");
            coinHero.type = UnityEngine.UI.Image.Type.Simple; coinHero.preserveAspect = true; coinHero.raycastTarget = false;
            UI.Place(coinHero.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -4f * k), new Vector2(coinSz, coinSz * 0.90f), new Vector2(0.5f, 1f));
            UI.AddIconShadow(coinHero, -8f * k, 0.45f);
            coinHero.gameObject.AddComponent<WinHeroBob>();

            int coinNumFs = Mathf.RoundToInt((shortScr ? 68f : 76f) * k);
            var cn = UI.CardTxt("n", coinStage, "+0", coinNumFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#6B3605"), 6.2f * k, 3.4f * k);
            cn.horizontalOverflow = HorizontalWrapMode.Overflow;
            cn.verticalOverflow = VerticalWrapMode.Overflow;
            UI.Place(cn.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(340f * k, 80f * k), new Vector2(0.5f, 0f));

            // U-287 K2 4-stop Gold-Rimmed Royal-Blue Chest Bar with diagonal stripes + glowing green progress + SteelChestView WITH LID
            var card = UI.Img("card", bodyStack, "ui-k2-chest-frame");
            card.raycastTarget = false;
            ApplyK1Slice(card, k);
            AttachK1BarSkyline(card, k);
            float chestCardW = 404f * k;
            float chestCardH = (shortScr ? 98f : 114f) * k;
            card.rectTransform.sizeDelta = new Vector2(chestCardW, chestCardH);
            var cardLe = card.gameObject.AddComponent<LayoutElement>();
            cardLe.minWidth = cardLe.preferredWidth = chestCardW;
            cardLe.minHeight = cardLe.preferredHeight = chestCardH;

            // U-363(3): Align chestWrap to exact rendered blue inner area of ui-k2-chest-frame (measured in Unity 1320 & 1080: <=1px @1080)
            var chestWrap = UI.Node("chestWrap", card.transform);
            UI.Stretch(chestWrap, 11.67f * k, 21.0f * k, 11.67f * k, 7.33f * k);

            float sideM = 16f * k;
            float chestSz = (shortScr ? 64f : 78f) * k;
            float visChestW = 0.8104f * chestSz;
            var chestView = SteelChestView.Create(chestWrap, chestSz);
            chestView.compactFrameMode = true;
            UI.Place(chestView.root, new Vector2(0f, 0.5f), new Vector2(sideM + visChestW * 0.5f, 0f), new Vector2(chestSz, chestSz), new Vector2(0.5f, 0.5f));

            var track = UI.Img("track", chestWrap, "ui-k2-bar-track");
            track.raycastTarget = false;
            ApplyK1Slice(track, k);
            float trackH = (shortScr ? 36f : 42f) * k;
            float trackLeft = sideM + visChestW + 14f * k;
            track.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            track.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            track.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            track.rectTransform.offsetMin = new Vector2(trackLeft, -trackH * 0.5f - 0.3f * k);
            track.rectTransform.offsetMax = new Vector2(-sideM, trackH * 0.5f - 0.3f * k);

            var fill = UI.Img("fill", track.transform, "ui-k2-bar-green");
            fill.raycastTarget = false;
            ApplyK1Slice(fill, k);
            var fillRt = fill.rectTransform;
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(0f, 1f);
            float padBar = 4f * k;
            fillRt.offsetMin = new Vector2(padBar, padBar);
            fillRt.offsetMax = new Vector2(-padBar, -padBar);

            var notchTarget = UI.Node("chestNotch", track.transform);
            notchTarget.anchorMin = notchTarget.anchorMax = new Vector2(0.5f, 0.5f);
            notchTarget.sizeDelta = new Vector2(20f * k, 20f * k);

            // Keep "cr" direct child of "chestWrap" for wallet.cs compatibility; +0.8*k lift compensates outline shadowDrop for <=1px optical vertical center
            int crFs = Mathf.Max(18, Mathf.RoundToInt(27f * k));
            var cLblRight = UI.CardTxt("cr", chestWrap, "", crFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.8f * k, 1.4f * k);
            cLblRight.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            cLblRight.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            cLblRight.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            cLblRight.rectTransform.offsetMin = new Vector2(trackLeft, -trackH * 0.5f + 0.8f * k);
            cLblRight.rectTransform.offsetMax = new Vector2(-sideM, trackH * 0.5f + 0.8f * k);

            Action<float> setChestFillFrac = frac =>
            {
                if (fillRt == null || fill == null) return;
                float f = Mathf.Clamp01(frac);
                fillRt.anchorMax = new Vector2(f, 1f);
                fill.gameObject.SetActive(f > 0.005f);
            };
            bool chestOpenedDone = false;
            bool heroInitialCountDone = false;
            bool chestCoinFlyActive = false;
            int displayedHeroCoins = 0;
            UnityEngine.UI.Text c2t = null;
            Func<int> getDisplayedTotal = () => (totalCoins + (chestOpenedDone ? chestPay : 0)) * (claimed2x ? 2 : 1);
            Action<bool> setChest = after =>
            {
                if (cLblRight == null || fillRt == null) return;
                int n = after ? chestTo : chestFrom;
                float frac = Mathf.Clamp01(n / (float)Economy.ChestEvery);
                setChestFillFrac(frac);
                if (notchTarget != null) notchTarget.anchorMin = notchTarget.anchorMax = new Vector2(Mathf.Clamp(frac, 0.1f, 0.92f), 0.5f);
                if (after && chestOpen && chestPay > 0 && chestOpenedDone)
                    cLblRight.text = "+" + (claimed2x ? chestPay * 2 : chestPay);
                else
                    cLblRight.text = n + "/" + Economy.ChestEvery;
                if (chestView != null) chestView.SetState(n, Economy.ChestEvery, openBurst: after && chestOpen && (Save.D.rm || skipAnim || chestOpenedDone));
            };
            Action markChestOpened = () =>
            {
                if (chestOpenedDone) return;
                chestOpenedDone = true;
                heroInitialCountDone = true;
                if (cLblRight != null && chestOpen && chestPay > 0)
                {
                    cLblRight.text = "+" + (claimed2x ? chestPay * 2 : chestPay);
                    if (!Save.D.rm) UI.Bump(cLblRight.transform, 1.18f, 0.22f);
                }
                // U-311(1) + U-299(6)/F049: Chest coins fly into the big center reward number and roll BOTH big number and x2 button label up together (+20 -> +120), visual only
                if (cn != null && chestOpen && chestPay > 0)
                {
                    int targetHero = getDisplayedTotal();
                    if (Save.D.rm || skipAnim)
                    {
                        displayedHeroCoins = targetHero;
                        cn.text = "+" + displayedHeroCoins;
                        if (!claimed2x && c2t != null) c2t.text = "+" + x2Pay;
                    }
                    else
                    {
                        int baseNow = Mathf.Max(displayedHeroCoins, totalCoins * (claimed2x ? 2 : 1));
                        displayedHeroCoins = baseNow;
                        cn.text = "+" + displayedHeroCoins;
                        int flyAmt = Mathf.Max(0, targetHero - displayedHeroCoins);
                        if (flyAmt > 0)
                        {
                            chestCoinFlyActive = true;
                            FlyCoinsDelta(r, chestView != null ? chestView.root : card.rectTransform, cn.rectTransform, flyAmt, d =>
                            {
                                if (cn == null) return;
                                displayedHeroCoins = Mathf.Min(getDisplayedTotal(), displayedHeroCoins + d);
                                cn.text = "+" + displayedHeroCoins;
                                if (!claimed2x && c2t != null) c2t.text = "+" + Mathf.Min(x2Pay, displayedHeroCoins);
                            }, 8, 0.02f, () =>
                            {
                                chestCoinFlyActive = false;
                                if (cn == null) return;
                                displayedHeroCoins = getDisplayedTotal();
                                cn.text = "+" + displayedHeroCoins;
                                UI.Bump(cn.transform, 1.22f, 0.20f);
                                if (!claimed2x && c2t != null)
                                {
                                    c2t.text = "+" + x2Pay;
                                    UI.Bump(c2t.transform, 1.18f, 0.20f);
                                }
                            });
                        }
                        else
                        {
                            displayedHeroCoins = targetHero;
                            cn.text = "+" + displayedHeroCoins;
                            if (!claimed2x && c2t != null) c2t.text = "+" + x2Pay;
                        }
                    }
                }
            };
            setChest(Save.D.rm);

            // Optional Streak Chest / Next Unlock pill (>= 16 pt, clean & unobtrusive)
            RectTransform streakChestRt = null;
            if (streakChestStep > 0 && streakChestCoins > 0)
            {
                var scRow = UI.Img("streakChest", bodyStack, "ui-pill-hud-hard");
                streakChestRt = scRow.rectTransform;
                scRow.rectTransform.sizeDelta = new Vector2(320f * k, 34f * k);
                var scLe = scRow.gameObject.AddComponent<LayoutElement>();
                scLe.minWidth = scLe.preferredWidth = 320f * k; scLe.preferredHeight = 34f * k;
                var scT = UI.CardTxt("t", scRow.transform, streakChestStep + "-Win Streak +" + streakChestCoins, Mathf.Max(16, Mathf.RoundToInt(18f * k)), C.Hex("#FFE27A"), TextAnchor.MiddleCenter, C.HardOl, 2.0f, 1.0f);
                UI.Stretch(scT.rectTransform, 12f * k, 2f, 12f * k, 2f);
            }
            // U-286g + U-311(2): compact & lighter unlock progress pill below Chest Bar with explicit "Next: <Item>" label (never mistaken for booster count).
            // Keeps exact node names: unlockProg / ic / track / fill / n and exact Intros.UnlockProgress calculation.
            RectTransform unlockProgRt = null;
            if (hasUnlockProg)
            {
                string upIc = UnlockIcon(upNext);
                string upLabelStr = "Next: " + UnlockName(upNext);
                float upW = 326f * k, upH = (shortScr ? 54f : 58f) * k;
                var upPill = UI.Img("unlockProg", bodyStack, "ui-k2-bar-track", new Color(0.18f, 0.44f, 0.92f, 0.86f));
                unlockProgRt = upPill.rectTransform;
                upPill.raycastTarget = false;
                ApplyK1Slice(upPill, k);
                upPill.rectTransform.sizeDelta = new Vector2(upW, upH);
                var upLe = upPill.gameObject.AddComponent<LayoutElement>();
                upLe.minWidth = upLe.preferredWidth = upW; upLe.minHeight = upLe.preferredHeight = upH;

                float icSz = (shortScr ? 36f : 40f) * k;
                var upI = UI.Img("ic", upPill.transform, upIc); upI.type = UnityEngine.UI.Image.Type.Simple; upI.preserveAspect = true; upI.raycastTarget = false;
                UI.Place(upI.rectTransform, new Vector2(0f, 0.5f), new Vector2(10f * k, 1f * k), new Vector2(icSz, icSz), new Vector2(0f, 0.5f));
                UI.AddIconShadow(upI, -3f * k, 0.34f);

                float rowTopPad = (shortScr ? 5f : 6f) * k;
                float rowTxtH = (shortScr ? 22f : 24f) * k;
                int upLblFs = Mathf.Max(16, Mathf.RoundToInt((shortScr ? 17f : 18f) * k));
                var upLbl = UI.CardTxt("lbl", upPill.transform, upLabelStr, upLblFs, C.Hex("#EAF4FF"), TextAnchor.MiddleLeft, C.Hex("#0A2358"), 2.0f * k, 1.0f * k);
                upLbl.resizeTextForBestFit = true; upLbl.resizeTextMinSize = 15; upLbl.resizeTextMaxSize = upLblFs;
                upLbl.rectTransform.anchorMin = new Vector2(0f, 1f); upLbl.rectTransform.anchorMax = new Vector2(1f, 1f);
                upLbl.rectTransform.pivot = new Vector2(0.5f, 1f);
                upLbl.rectTransform.offsetMin = new Vector2(56f * k, -(rowTopPad + rowTxtH));
                upLbl.rectTransform.offsetMax = new Vector2(-64f * k, -rowTopPad);

                int upFs = Mathf.Max(16, Mathf.RoundToInt((shortScr ? 17f : 19f) * k));
                var upN = UI.CardTxt("n", upPill.transform, upDone + "/" + upTotal, upFs, Color.white, TextAnchor.MiddleRight, C.Hex("#0A2358"), 2.2f * k, 1.0f * k);
                upN.rectTransform.anchorMin = new Vector2(1f, 1f); upN.rectTransform.anchorMax = new Vector2(1f, 1f);
                upN.rectTransform.pivot = new Vector2(1f, 1f);
                upN.rectTransform.anchoredPosition = new Vector2(-12f * k, -rowTopPad);
                upN.rectTransform.sizeDelta = new Vector2(52f * k, rowTxtH);

                float trH = (shortScr ? 14f : 16f) * k;
                float trBot = (shortScr ? 7f : 8f) * k;
                var upTrack = UI.Img("track", upPill.transform, "ui-k2-bar-track");
                upTrack.raycastTarget = false;
                ApplyK1Slice(upTrack, k);
                upTrack.rectTransform.anchorMin = new Vector2(0f, 0f); upTrack.rectTransform.anchorMax = new Vector2(1f, 0f);
                upTrack.rectTransform.pivot = new Vector2(0.5f, 0f);
                upTrack.rectTransform.offsetMin = new Vector2(56f * k, trBot);
                upTrack.rectTransform.offsetMax = new Vector2(-12f * k, trBot + trH);

                var upFill = UI.Img("fill", upTrack.transform, "ui-k2-bar-green");
                upFill.raycastTarget = false;
                ApplyK1Slice(upFill, k);
                float uFrac = Mathf.Clamp01((float)upDone / Mathf.Max(1, upTotal));
                upFill.rectTransform.anchorMin = Vector2.zero; upFill.rectTransform.anchorMax = new Vector2(uFrac, 1f);
                float uPad = 2f * k;
                upFill.rectTransform.offsetMin = new Vector2(uPad, uPad);
                upFill.rectTransform.offsetMax = new Vector2(uFrac > 0.01f ? -uPad : 0f, -uPad);
                upFill.gameObject.SetActive(upDone > 0);
            }

            // Bottom Action Row (U-302 + LEAD-2): K2 twin equal buttons aligned to win.png (196x94 visible, compensating 9-slice bottom shadow)
            // with optical text centering (<= 1px) and >= 12% horizontal / >= 18% vertical inner breathing room
            float btnH = (useRvFor2x ? 102f : 104f) * k;
            var footRow = UI.Node("footRow", p2);
            UI.Place(footRow, new Vector2(0.5f, 0f), new Vector2(0f, (shortScr ? 24f : 56f) * k), new Vector2(410f * k, btnH), new Vector2(0.5f, 0f));
            var fHlg = footRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 10f * k; fHlg.childAlignment = TextAnchor.MiddleCenter;
            fHlg.childControlWidth = false; fHlg.childControlHeight = false;
            fHlg.childForceExpandWidth = false; fHlg.childForceExpandHeight = false;

            float nextW = (useRvFor2x ? 200f : 326f) * k;
            var nextBtn = UI.Btn("next", footRow, "ui-k-btn-green", null, 0, null);
            ApplyK1Slice(nextBtn.targetGraphic as UnityEngine.UI.Image, k);
            var nextGuard = nextBtn.gameObject.AddComponent<WinNextTapGuard>();
            nextGuard.Init();
            nextBtn.onClick.RemoveAllListeners();
            nextBtn.onClick.AddListener(() =>
            {
                if (!nextGuard.AllowClick()) return;
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                if (AudioMan.I != null) AudioMan.I.Sfx("tap");
                Services.Haptics.Play("ui_tap");
                UnityEngine.Object.Destroy(r.gameObject);
                MockAds.TryShowPostWinInterstitial(levelN, "win_next", watchedRvThisWin, lastLv ? onHome : onNext);
            });
            ((RectTransform)nextBtn.transform).sizeDelta = new Vector2(nextW, btnH);
            var nextLe = nextBtn.gameObject.AddComponent<LayoutElement>();
            nextLe.minWidth = nextLe.preferredWidth = nextW; nextLe.minHeight = nextLe.preferredHeight = btnH;
            nextBtn.gameObject.AddComponent<WinNextBreathe>();
            int nextFs = Mathf.Max(22, Mathf.RoundToInt((useRvFor2x ? 36f : 42f) * k));
            var nt = UI.CardTxt("t", nextBtn.transform, lastLv ? "Home" : "Next", nextFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.8f * k, 2.0f * k);
            UI.Stretch(nt.rectTransform, 24f * k, 20f * k, 24f * k, 14f * k);

            // Twin equal blue RV ×2 button when RV is ready (inactive when !useRvFor2x -> iap.cs x2 0)
            var claimWrap = UI.Node("claimWrap", footRow);
            float x2W = 200f * k;
            claimWrap.sizeDelta = new Vector2(x2W, btnH);
            var claimLe = claimWrap.gameObject.AddComponent<LayoutElement>();
            claimLe.minWidth = claimLe.preferredWidth = x2W; claimLe.minHeight = claimLe.preferredHeight = btnH;
            claimWrap.gameObject.SetActive(useRvFor2x);

            UnityEngine.UI.Button claimBtn = null; UnityEngine.UI.Image claimImg = null;
            UnityEngine.UI.Image c2Ic = null, c2Coin = null;
            Action grant2x = () =>
            {
                if (claimed2x || r == null) return;
                claimed2x = true;
                heroInitialCountDone = true;
                Save.D.coins += x2Pay; Save.Write();
                Economy.TrackCoins(x2Pay, "win_x2", levelN);
                AudioMan.I.Sfx("coin");
                int targetHero = getDisplayedTotal();
                if (Save.D.rm)
                {
                    displayedHeroCoins = targetHero;
                    cn.text = "+" + displayedHeroCoins;
                }
                else if (chestCoinFlyActive)
                {
                    displayedHeroCoins = Mathf.Min(targetHero, displayedHeroCoins + totalCoins);
                    cn.text = "+" + displayedHeroCoins;
                    UI.Bump(cn.transform, 1.22f, 0.22f);
                }
                else
                {
                    int startHero = Mathf.Max(displayedHeroCoins, totalCoins + (chestOpenedDone ? chestPay : 0));
                    UI.Run(UI.Tween(0.28f, x =>
                    {
                        if (cn == null) return;
                        if (x >= 0.999f)
                        {
                            displayedHeroCoins = getDisplayedTotal();
                            cn.text = "+" + displayedHeroCoins;
                            UI.Bump(cn.transform, 1.22f, 0.22f);
                        }
                        else
                        {
                            int v = Mathf.RoundToInt(Mathf.Lerp(startHero, getDisplayedTotal(), Motion.OutCubic(x)));
                            displayedHeroCoins = v;
                            cn.text = "+" + v;
                        }
                    }));
                }
                if (chestOpen && chestPay > 0 && chestOpenedDone && cLblRight != null)
                {
                    cLblRight.text = "+" + (chestPay * 2);
                    UI.Bump(cLblRight.transform, 1.18f, 0.22f);
                }
                UI.Toast("+" + x2Pay + " Bonus Coins!");
                if (c2Ic != null) c2Ic.gameObject.SetActive(false);
                if (c2Coin != null) c2Coin.gameObject.SetActive(false);
                if (c2t != null) c2t.text = "Claimed";
                if (claimImg != null) claimImg.color = new Color(0.68f, 0.72f, 0.80f, 0.92f);
                if (claimBtn != null) claimBtn.interactable = false;
                FlyCoinsDelta(r, (RectTransform)claimBtn.transform, walletRt, x2Pay, addShownWallet, 8, 0.04f);
            };
            claimBtn = UI.Btn("claim2x", claimWrap, "ui-k-btn-blue", null, 0, () =>
            {
                if (claimed2x || rvBusy || !useRvFor2x) return;
                rvBusy = true;
                MockAds.ShowRewarded("win_x2", "+" + x2Pay + " Extra Coins (2× Win Bonus)", ok =>
                {
                    rvBusy = false;
                    if (!ok) { UI.Toast("Finish video for +" + x2Pay + " Coins"); return; }
                    watchedRvThisWin = true;
                    grant2x();
                });
            });
            claimImg = claimBtn.targetGraphic as UnityEngine.UI.Image;
            ApplyK1Slice(claimImg, k);
            UI.Stretch((RectTransform)claimBtn.transform);

            // U-287 UX 21:4x(a) + U-282(d) + U-302/LEAD-2 + F122 (R5-S8): -2.2*k optical shift compensates ui-ic-white-play 11.5% left pad (dcx +4.91->~0px@1080)
            var c2h = UI.Node("h", claimBtn.transform); UI.Stretch(c2h, 21.8f * k, 20f * k, 26.2f * k, 14f * k);
            var c2l = c2h.gameObject.AddComponent<HorizontalLayoutGroup>();
            c2l.spacing = 4f * k; c2l.childAlignment = TextAnchor.MiddleCenter;
            c2l.childControlWidth = true; c2l.childControlHeight = false; c2l.childForceExpandWidth = false; c2l.childForceExpandHeight = false;
            float winPlaySz = Mathf.Clamp(38f * k, 37.5f, 38.5f);   // 96x96 movie rect (69.8% vis H) -> 26.2-26.9pt visible height
            c2Ic = UI.Img("ic", c2h, "ui-ic-white-play"); c2Ic.type = UnityEngine.UI.Image.Type.Simple; c2Ic.preserveAspect = true; c2Ic.raycastTarget = false;
            var c2IcLe = c2Ic.gameObject.AddComponent<LayoutElement>(); c2IcLe.preferredWidth = winPlaySz; c2IcLe.preferredHeight = winPlaySz;
            var c2IcOl = c2Ic.gameObject.AddComponent<CartoonOutline>(); c2IcOl.outlineColor = C.Hex("#0A3A80"); c2IcOl.thickness = 1.6f * k; c2IcOl.shadowDrop = 1.0f * k;
            c2Coin = UI.Img("coinIc", c2h, "ic-coin-gold"); c2Coin.type = UnityEngine.UI.Image.Type.Simple; c2Coin.preserveAspect = true; c2Coin.raycastTarget = false;
            var c2CoinLe = c2Coin.gameObject.AddComponent<LayoutElement>(); c2CoinLe.preferredWidth = 26f * k; c2CoinLe.preferredHeight = 26f * k;
            int x2Fs = Mathf.Max(20, Mathf.RoundToInt(27f * k));
            int initX2Disp = (chestOpen && chestPay > 0 && !Save.D.rm && !skipAnim) ? totalCoins : x2Pay;
            c2t = UI.CardTxt("t", c2h, "+" + initX2Disp, x2Fs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 3.0f * k, 1.4f * k);
            c2t.resizeTextForBestFit = true; c2t.resizeTextMinSize = 18; c2t.resizeTextMaxSize = x2Fs;
            c2t.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            c2t.rectTransform.sizeDelta = new Vector2(82f * k, 38f * k);

            if (!Save.D.rm)
            {
                // U-305 + U-359: Corner-burst confetti at Cleared! slam + full 4-burst mixed A->B radiant optical fireworks (A Gold, A Blue, B Gold, B Blue; 4x18=72 rays + <=24 confetti <= 96 cap)
                StartCelebrationFx(backFxLayer, k, isBoss ? 30 : isHard ? 26 : 22, 4, continuous: true, continuousFireworks: true, isHard: isHard, isBoss: isBoss);
            }
            AudioMan.I.Sfx("star"); Services.Haptics.Play("win");

            Action<bool> setWinBackdropVisible = vis =>
            {
                if (heroHeader != null) heroHeader.gameObject.SetActive(vis);
                if (backFxLayer != null) backFxLayer.gameObject.SetActive(vis);
                if (bodyStack != null) bodyStack.gameObject.SetActive(vis);
                if (footRow != null) footRow.gameObject.SetActive(vis);
                if (homeBg != null) homeBg.gameObject.SetActive(vis);
            };

            UI.Run(WinSequenceRoutine(
                r, dim, targetDimA, backFxLayer, heroHeader, headerCg, letterRts, tierScale, headerSlamY, headerRestY,
                p2Cg, coinStage, card.rectTransform, coinHero.rectTransform, claimWrap, (RectTransform)nextBtn.transform,
                cn, getDisplayedTotal, totalCoins, walletRt, addShownWallet,
                chestOpen, chestPay, chestView, chestReplay || chestTo < 1 ? null : notchTarget, setChest,
                isHard, isBoss, () => skipAnim, streakChestCoins, streakChestRt, setWinBackdropVisible, null, 0, markChestOpened, nextGuard, unlockProgRt,
                k, setChestFillFrac, Mathf.Clamp01(chestFrom / (float)Economy.ChestEvery), Mathf.Clamp01(chestTo / (float)Economy.ChestEvery),
                v => { displayedHeroCoins = v; }, () => heroInitialCountDone));
            return r;
        }

        static readonly Vector2[] WinStarPos = { new Vector2(-150, 22), new Vector2(-114, 48), new Vector2(114, 48), new Vector2(150, 22), new Vector2(-168, -18), new Vector2(168, -18) };
        static readonly float[] WinStarSz = { 26f, 20f, 20f, 26f, 18f, 18f };
        // U-359: Shared additive UI material for procedural optical fireworks (single draw call, clean SubsystemRegistration reset)
        static Material fwAddMat;
        static bool fwAddLooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetFwAddMat()
        {
            if (fwAddMat != null) UnityEngine.Object.DestroyImmediate(fwAddMat);
            fwAddMat = null;
            fwAddLooked = false;
        }

        static Material GetFwAddMat()
        {
            if (!fwAddLooked)
            {
                fwAddLooked = true;
                var sh = Shader.Find("CityBlast/UIAdditive") ?? Resources.Load<Shader>("Shaders/UIAdditive");
                if (sh != null && sh.isSupported)
                {
                    fwAddMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                }
            }
            return fwAddMat;
        }

        // U-359 / U-372: Mixed A+B firework slot table (35-45% W visible diameter, 2-3 simultaneous bursts, strictly behind foreground UI).
        // Verified mathematically across 1320x2868 (Editor & iOS SafeArea=59), 1080x1920, and 750x1334 (both hasUnlockProg states):
        // peak visible diameter 35.4-39.5% W (full bloom 40.0-44.7% W), zero edge clip, >= 68.2% unoccluded visibility per burst.
        // Every 4-burst wave opens with Type A (Starburst rays) and concludes with Type B (Willow plumes + 4-pt diamond glitter), mixing Gold & Sapphire Blue.
        struct FwSlot
        {
            public float x, yTall, yShort, rTall, rShort;
            public bool isWillow, isGold, isTopSky;
            public FwSlot(float x, float yTall, float yShort, float rTall, float rShort, bool isWillow, bool isGold, bool isTopSky = false)
            {
                this.x = x; this.yTall = yTall; this.yShort = yShort;
                this.rTall = rTall; this.rShort = rShort;
                this.isWillow = isWillow; this.isGold = isGold; this.isTopSky = isTopSky;
            }
        }

        static readonly FwSlot[] FwSlots =
        {
            // Wave 1 (Opening A -> Concluding B): varied big & medium 35-45% W, Gold + Blue in both styles
            new FwSlot(0.742f, 0.656f, 0.652f, 0.236f, 0.234f, false, true),   // 0: A · Gold  (Right Upper, big)
            new FwSlot(0.244f, 0.630f, 0.632f, 0.214f, 0.214f, false, false),  // 1: A · Blue  (Left Upper, med)
            new FwSlot(0.752f, 0.592f, 0.602f, 0.230f, 0.226f, true,  true),   // 2: B · Gold  (Right Mid Willow, big)
            new FwSlot(0.246f, 0.586f, 0.598f, 0.220f, 0.218f, true,  false),  // 3: B · Blue  (Left Mid Willow, med-big)
            // Wave 2 (Varied heights & sizes, 35-45% W)
            new FwSlot(0.740f, 0.676f, 0.668f, 0.238f, 0.234f, false, false),  // 4: A · Blue  (Right High, big)
            new FwSlot(0.242f, 0.576f, 0.582f, 0.214f, 0.212f, false, true),   // 5: A · Gold  (Left Lower-Mid, med)
            new FwSlot(0.748f, 0.626f, 0.634f, 0.234f, 0.230f, true,  false),  // 6: B · Blue  (Right Upper-Mid Willow, big)
            new FwSlot(0.254f, 0.664f, 0.660f, 0.228f, 0.224f, true,  true),   // 7: B · Gold  (Left High Willow, med-big)
            // Wave 3 (Varied heights & sizes, 35-45% W)
            new FwSlot(0.252f, 0.678f, 0.670f, 0.236f, 0.232f, false, true),   // 8: A · Gold  (Left High, big)
            new FwSlot(0.756f, 0.578f, 0.584f, 0.216f, 0.214f, false, false),  // 9: A · Blue  (Right Lower-Mid, med)
            new FwSlot(0.246f, 0.604f, 0.614f, 0.230f, 0.226f, true,  true),   // 10: B · Gold (Left Mid Willow, big)
            new FwSlot(0.750f, 0.646f, 0.648f, 0.226f, 0.224f, true,  false)   // 11: B · Blue (Right Upper-Mid Willow, med-big)
        };

        // U-359: Single-draw-call procedural optical fireworks renderer (zero GC allocs/frame, exact v2 A+B palettes & tapered streaks)
        sealed class WinFireworkCanvas : MaskableGraphic
        {
            struct FwPalette
            {
                public Color core, inner, mid, outer;
                public FwPalette(Color core, Color inner, Color mid, Color outer)
                {
                    this.core = core; this.inner = inner; this.mid = mid; this.outer = outer;
                }
            }

            // Exact U-359 v2 palettes approved by Khai (no brown-gold tint, no muddy blue core)
            static readonly FwPalette PalABlue = new FwPalette(
                new Color(245f / 255f, 1f, 1f, 1f),
                new Color(115f / 255f, 245f / 255f, 1f, 1f),
                new Color(26f / 255f, 204f / 255f, 1f, 1f),
                new Color(10f / 255f, 92f / 255f, 250f / 255f, 1f));
            static readonly FwPalette PalAGold = new FwPalette(
                new Color(1f, 1f, 235f / 255f, 1f),
                new Color(1f, 242f / 255f, 133f / 255f, 1f),
                new Color(1f, 209f / 255f, 36f / 255f, 1f),
                new Color(1f, 122f / 255f, 8f / 255f, 1f));
            static readonly FwPalette PalBBlue = new FwPalette(
                new Color(242f / 255f, 1f, 1f, 1f),
                new Color(128f / 255f, 250f / 255f, 1f, 1f),
                new Color(41f / 255f, 230f / 255f, 1f, 1f),
                new Color(15f / 255f, 112f / 255f, 1f, 1f));
            static readonly FwPalette PalBGold = new FwPalette(
                new Color(1f, 1f, 242f / 255f, 1f),
                new Color(1f, 245f / 255f, 158f / 255f, 1f),
                new Color(1f, 219f / 255f, 56f / 255f, 1f),
                new Color(1f, 143f / 255f, 13f / 255f, 1f));

            struct Spike { public float ang, len, life; }
            struct Ray { public int tier; public float ang, v0, life, gMul, wScale, twPhase; }
            struct Ember { public float ang, v0, gMul, tOn, dur, sz; }

            sealed class Burst
            {
                public float xNorm, yNorm, rFracW;
                public bool isWillow, isGold, isTopSky, shortScr;
                public float delay, age, life, drag;
                public int spikeCount, rayCount, emberCount;
                public readonly Spike[] spikes = new Spike[12];
                public readonly Ray[] rays = new Ray[26];
                public readonly Ember[] embers = new Ember[22];
            }

            readonly List<Burst> bursts = new List<Burst>(6);
            readonly Stack<Burst> burstPool = new Stack<Burst>(6);
            readonly Vector2[] ptsBuf = new Vector2[12];
            readonly Vector2[] nrmBuf = new Vector2[12];
            bool staticMode;
            float scaleK = 1f;
            uint rngState = 3001u;

            public int ActiveRayCount
            {
                get
                {
                    int n = 0;
                    for (int i = 0; i < bursts.Count; i++)
                    {
                        var b = bursts[i];
                        if (b.delay > 0f) { n += b.rayCount; continue; }
                        for (int r = 0; r < b.rayCount; r++) if (b.age <= b.rays[r].life) n++;
                    }
                    return n;
                }
            }

            public static WinFireworkCanvas GetOrCreate(RectTransform layer, float k)
            {
                if (layer == null) return null;
                var existing = layer.GetComponentInChildren<WinFireworkCanvas>(true);
                if (existing != null)
                {
                    existing.scaleK = Mathf.Max(0.55f, k);
                    return existing;
                }
                var go = new GameObject("winFwCanvas", typeof(RectTransform), typeof(CanvasRenderer), typeof(WinFireworkCanvas));
                var rt = (RectTransform)go.transform;
                rt.SetParent(layer, false);
                UI.Stretch(rt);
                rt.SetAsFirstSibling();
                var fw = go.GetComponent<WinFireworkCanvas>();
                fw.raycastTarget = false;
                fw.scaleK = Mathf.Max(0.55f, k);
                var m = GetFwAddMat();
                if (m != null) fw.material = m;
                return fw;
            }

            public static void AttachStaticRM(RectTransform layer, float k, bool shortScr)
            {
                var fw = GetOrCreate(layer, k);
                if (fw == null) return;
                fw.ClearBursts();
                fw.staticMode = true;
                // U-372: Static crisp A + B bursts (35-45% W, Gold + Sapphire Blue, opposite flanks behind foreground UI, zero edge clip)
                fw.SpawnSlot(FwSlots[0], 0f, 0.52f, 22, shortScr);   // A · Gold  (Right Upper, full 37-40% W starburst)
                fw.SpawnSlot(FwSlots[3], 0f, 0.68f, 22, shortScr);   // B · Blue  (Left Mid Willow, full 36-39% W plumes)
                fw.SetVerticesDirty();
            }

            float NextRng()
            {
                rngState = rngState * 1664525u + 1013904223u;
                return (rngState & 0x00FFFFFFu) / 16777216f;
            }

            public void ClearBursts()
            {
                for (int i = bursts.Count - 1; i >= 0; i--)
                {
                    burstPool.Push(bursts[i]);
                    bursts.RemoveAt(i);
                }
                SetVerticesDirty();
            }

            public void SpawnSlot(FwSlot sl, float delay, float initialAge, int maxRays, bool shortScr)
            {
                if (maxRays < 10) return;
                var b = burstPool.Count > 0 ? burstPool.Pop() : new Burst();
                b.xNorm = sl.x;
                b.yNorm = shortScr ? sl.yShort : sl.yTall;
                b.rFracW = shortScr ? sl.rShort : sl.rTall;
                b.isWillow = sl.isWillow;
                b.isGold = sl.isGold;
                b.isTopSky = sl.isTopSky;
                b.shortScr = shortScr;
                b.delay = Mathf.Max(0f, delay);
                b.age = Mathf.Max(0f, initialAge);
                b.drag = sl.isWillow ? 2.25f : 2.95f;
                float baseLife = sl.isWillow ? 1.18f : 1.08f;
                b.life = baseLife + 0.08f;

                // Core starburst spikes (zero circular fog disc)
                b.spikeCount = 12;
                for (int i = 0; i < b.spikeCount; i++)
                {
                    b.spikes[i] = new Spike
                    {
                        ang = (i / (float)b.spikeCount) * Mathf.PI * 2f + (NextRng() - 0.5f) * 0.26f,
                        len = 0.30f + NextRng() * 0.28f,
                        life = 0.30f + NextRng() * 0.22f
                    };
                }

                // Tapered optical rays (strict speed ceiling <= 1.04 so zero stray tips ever clip edges or hit foreground UI)
                int budget = Mathf.Clamp(maxRays, 14, sl.isWillow ? 22 : 24);
                b.rayCount = budget;
                for (int i = 0; i < budget; i++)
                {
                    int tier = i % 3;
                    float ang = (i / (float)budget) * Mathf.PI * 2f + (NextRng() - 0.5f) * 0.16f;
                    float sp = tier == 0 ? (0.92f + NextRng() * 0.12f) : (tier == 1 ? (0.66f + NextRng() * 0.18f) : (0.42f + NextRng() * 0.18f));
                    b.rays[i] = new Ray
                    {
                        tier = tier,
                        ang = ang,
                        v0 = b.drag * sp * (sl.isWillow ? 1.06f : 1.04f),
                        life = baseLife * (tier == 0 ? (0.93f + NextRng() * 0.09f) : (tier == 1 ? (0.78f + NextRng() * 0.15f) : (0.64f + NextRng() * 0.16f))),
                        gMul = 0.86f + NextRng() * 0.19f,
                        wScale = tier == 0 ? (1.05f + NextRng() * 0.28f) : (tier == 1 ? (0.80f + NextRng() * 0.22f) : (0.62f + NextRng() * 0.20f)),
                        twPhase = NextRng() * 6.283f
                    };
                }

                // Shimmering 4-point diamond star sparks (richer on Willow B, subtle crisp accents on Starburst A)
                b.emberCount = sl.isWillow ? 20 : 10;
                for (int i = 0; i < b.emberCount; i++)
                {
                    b.embers[i] = new Ember
                    {
                        ang = NextRng() * Mathf.PI * 2f,
                        v0 = b.drag * (0.24f + NextRng() * 0.68f),
                        gMul = 0.86f + NextRng() * 0.20f,
                        tOn = (sl.isWillow ? 0.26f : 0.36f) + NextRng() * 0.34f,
                        dur = 0.22f + NextRng() * 0.22f,
                        sz = (sl.isWillow ? 0.036f : 0.026f) + NextRng() * 0.024f
                    };
                }

                bursts.Add(b);
                SetVerticesDirty();
            }

            public void Step(float dt)
            {
                if (staticMode || bursts.Count == 0) return;
                bool anyVisible = false;
                for (int i = bursts.Count - 1; i >= 0; i--)
                {
                    var b = bursts[i];
                    if (b.delay > 0f)
                    {
                        b.delay -= dt;
                        if (b.delay > 0f) continue;
                        b.age += -b.delay;
                        b.delay = 0f;
                    }
                    else
                    {
                        b.age += dt;
                    }

                    if (b.age > b.life)
                    {
                        burstPool.Push(b);
                        bursts.RemoveAt(i);
                        anyVisible = true;
                        continue;
                    }
                    anyVisible = true;
                }
                if (anyVisible || bursts.Count == 0) SetVerticesDirty();
            }

            static Vector2 PosAt(float cx, float cy, float radius, float drag, float grav, float tNow, float v0Norm, float ang, float gMul)
            {
                float tc = tNow > 0f ? tNow : 0f;
                float d = (v0Norm * radius) * (1f - Mathf.Exp(-drag * tc)) / drag;
                // Unity UI Y-axis points UP, so gravity subtracts from Y
                return new Vector2(cx + Mathf.Cos(ang) * d, cy + Mathf.Sin(ang) * d - 0.5f * grav * gMul * tc * tc);
            }

            protected override void OnPopulateMesh(VertexHelper vh)
            {
                vh.Clear();
                if (bursts.Count == 0) return;
                Rect rc = rectTransform.rect;
                if (rc.width < 10f || rc.height < 10f) return;

                float topEdgeY = rc.yMax + UI.TopSafeCss - 6f * scaleK;
                float marginX = 5f * scaleK;

                for (int bi = 0; bi < bursts.Count; bi++)
                {
                    var b = bursts[bi];
                    if (b.delay > 0f) continue;
                    float t = b.age;
                    if (t < 0f || t > b.life) continue;

                    float cx = rc.xMin + b.xNorm * rc.width;
                    float cy = rc.yMin + b.yNorm * rc.height;
                    float radius = b.rFracW * rc.width;

                    // Dynamic TopSky pocket centering: fits cleanly between Cleared! top and physical screen top for BOTH TopSafeCss == 0 (Editor/Android) and TopSafeCss > 0 (notched iPhone)
                    if (b.isTopSky)
                    {
                        float topPadY = b.shortScr ? 12f * scaleK : Mathf.Max(14f, 54f * scaleK - UI.TopSafeCss);
                        float topBarBot = topPadY + 52f * scaleK;
                        float clearW = (b.shortScr ? 344f : 382f) * scaleK;
                        float clearH = clearW / 3.046f;
                        float clearTopExt = (clearH * 0.5f + clearW * 0.5f * 0.0524f) * (0.96f * 1.03f);
                        float headerRestY = Mathf.Min(b.shortScr ? -120f * scaleK : -154f * scaleK, -(topBarBot + 10f + clearTopExt));
                        float clearedTopSafe = rc.yMax + headerRestY + clearTopExt + 6f * scaleK;
                        float skyH = topEdgeY - clearedTopSafe;
                        cy = (clearedTopSafe + topEdgeY) * 0.5f;
                        radius = Mathf.Min(radius, Mathf.Max(0f, (skyH * 0.5f) / 1.09f));
                    }

                    // Runtime boundary guard: mathematically guarantees zero edge clipping at ANY aspect ratio (max ray reach <= 1.04*radius)
                    float maxRLeft = Mathf.Max(0f, (cx - (rc.xMin + marginX)) / 1.05f);
                    float maxRRight = Mathf.Max(0f, ((rc.xMax - marginX) - cx) / 1.05f);
                    float maxRTop = Mathf.Max(0f, (topEdgeY - cy) / 1.05f);
                    radius = Mathf.Min(radius, Mathf.Min(maxRLeft, Mathf.Min(maxRRight, maxRTop)));
                    if (radius < 12f) continue;

                    float grav = (b.isWillow ? 0.76f : 0.22f) * radius;
                    FwPalette pal = b.isWillow
                        ? (b.isGold ? PalBGold : PalBBlue)
                        : (b.isGold ? PalAGold : PalABlue);

                    // 1. Core starburst spikes (zero circular fog disc)
                    for (int si = 0; si < b.spikeCount; si++)
                    {
                        var sp = b.spikes[si];
                        if (t >= sp.life) continue;
                        float u = t / sp.life;
                        float grow = 1f - Mathf.Pow(1f - Mathf.Min(1f, u / 0.30f), 2.2f);
                        float fade = Mathf.Pow(1f - u, 1.35f);
                        float rStart = (sp.len * radius) * Mathf.Max(0f, (u - 0.32f) * 0.40f);
                        float rEnd = (sp.len * radius) * grow;
                        float ca = Mathf.Cos(sp.ang), sa = Mathf.Sin(sp.ang);
                        ptsBuf[0] = new Vector2(cx + ca * rStart, cy + sa * rStart - 0.5f * grav * 0.35f * t * t);
                        ptsBuf[1] = new Vector2(cx + ca * rEnd,   cy + sa * rEnd   - 0.5f * grav * 0.55f * t * t);
                        AddGlowingStreak(vh, ptsBuf, 2, radius * 0.036f * (1f - 0.35f * u), 0.25f, pal, fade * 0.85f, Mathf.Max(0.25f, 1f - u * 1.1f));
                    }

                    // 2. Hero & Secondary tapered rays (straight radiant starburst A / curved drooping willow B, zero round tip dots)
                    int segs = b.isWillow ? 9 : 6;
                    int ptN = segs + 1;
                    for (int ri = 0; ri < b.rayCount; ri++)
                    {
                        var r = b.rays[ri];
                        if (t > r.life) continue;
                        float u = t / r.life;
                        float trailDur = b.isWillow ? (r.tier == 0 ? 0.58f : 0.44f) : (r.tier == 0 ? 0.42f : 0.34f);
                        float tStart = Mathf.Max(0f, t - trailDur * (1f - 0.12f * u));
                        float invSegs = 1f / segs;
                        for (int s = 0; s <= segs; s++)
                        {
                            float ts = tStart + (t - tStart) * (s * invSegs);
                            ptsBuf[s] = PosAt(cx, cy, radius, b.drag, grav, ts, r.v0, r.ang, r.gMul);
                        }

                        float fade;
                        if (u < 0.10f) fade = 0.72f + 0.28f * (u / 0.10f);
                        else if (u < 0.55f) fade = 1.0f - 0.16f * ((u - 0.10f) / 0.45f);
                        else fade = 0.84f * Mathf.Pow(1f - (u - 0.55f) / 0.45f, 1.50f);

                        float baseW = radius * (b.isWillow ? 0.029f : 0.036f) * r.wScale * (1f - 0.28f * u);
                        float hotK = Mathf.Max(0f, 1f - u * 1.18f);
                        AddGlowingStreak(vh, ptsBuf, ptN, baseW, b.isWillow ? 0.52f : 0.36f, pal, fade, hotK);

                        float gStart = b.isWillow ? 0.34f : 0.52f;
                        if (u > gStart && r.tier <= 1)
                        {
                            float gu = (u - gStart) / (1f - gStart);
                            float tw = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(t * 22f + r.twPhase));
                            Vector2 tip = ptsBuf[ptN - 1];
                            AddDiamond(vh, tip.x, tip.y, radius * (b.isWillow ? 0.050f : 0.036f) * (0.65f + 0.50f * tw), pal, Mathf.Sin(gu * Mathf.PI) * tw * (b.isWillow ? 0.96f : 0.74f));
                        }
                    }

                    // 3. Shimmering 4-point diamond star sparks
                    for (int ei = 0; ei < b.emberCount; ei++)
                    {
                        var e = b.embers[ei];
                        if (t >= e.tOn && t <= e.tOn + e.dur)
                        {
                            float gu = (t - e.tOn) / e.dur;
                            Vector2 p = PosAt(cx, cy, radius, b.drag, grav, t, e.v0, e.ang, e.gMul);
                            float pulse = Mathf.Sin(gu * Mathf.PI);
                            AddDiamond(vh, p.x, p.y, (e.sz * radius) * pulse, pal, pulse * 0.92f);
                        }
                    }
                }
            }

            void AddGlowingStreak(VertexHelper vh, Vector2[] pts, int n, float baseW, float peakPos, FwPalette pal, float fade, float hotK)
            {
                if (n < 2 || fade <= 0.005f || baseW <= 0.1f) return;
                // Precompute smooth unit normals along the polyline once for all 3 additive passes
                for (int i = 0; i < n; i++)
                {
                    Vector2 p0 = pts[i > 0 ? i - 1 : 0];
                    Vector2 p1 = pts[i < n - 1 ? i + 1 : n - 1];
                    Vector2 d = p1 - p0;
                    float len = d.magnitude;
                    if (len < 1e-4f) nrmBuf[i] = new Vector2(0f, 1f);
                    else nrmBuf[i] = new Vector2(-d.y / len, d.x / len);
                }

                // 3-layer feathered additive optical ribbon (outer halo + luminous body + white-hot core)
                AddFeatheredRibbon(vh, pts, n, baseW * 0.25f, baseW * 4.0f, peakPos, pal.outer, fade * 0.24f);
                Color midIn = Color.Lerp(pal.mid, pal.inner, 0.42f);
                AddFeatheredRibbon(vh, pts, n, baseW * 0.16f, baseW * 1.72f, peakPos, midIn, fade * 0.88f);
                Color hotCol = Color.Lerp(pal.inner, pal.core, hotK);
                AddFeatheredRibbon(vh, pts, n, baseW * 0.06f, baseW * 0.60f, peakPos * 0.85f, hotCol, fade * (0.70f + 0.30f * hotK));
            }

            void AddFeatheredRibbon(VertexHelper vh, Vector2[] pts, int n, float wTail, float wPeak, float peakPos, Color col, float alpha)
            {
                if (alpha <= 0.004f) return;
                int baseV = vh.currentVertCount;
                float invN = 1f / (n - 1);
                Color32 cEdge = new Color32((byte)Mathf.RoundToInt(col.r * 255f), (byte)Mathf.RoundToInt(col.g * 255f), (byte)Mathf.RoundToInt(col.b * 255f), 0);
                UIVertex v = UIVertex.simpleVert;
                v.uv0 = Vector2.zero;

                for (int i = 0; i < n; i++)
                {
                    float u = i * invN;
                    float hw;
                    if (u <= peakPos)
                    {
                        float k = peakPos > 1e-4f ? u / peakPos : 1f;
                        hw = (wTail * (1f - k) + wPeak * k) * 0.5f;
                    }
                    else
                    {
                        float k = (u - peakPos) / Mathf.Max(1e-4f, 1f - peakPos);
                        hw = wPeak * Mathf.Pow(1f - k, 1.25f) * 0.5f;
                    }
                    // Taper tail alpha gently to 0 so rear edge never cuts abruptly
                    float aSeg = alpha * (u < 0.12f ? (u / 0.12f) : 1f);
                    Color32 cMid = cEdge;
                    cMid.a = (byte)Mathf.Clamp(Mathf.RoundToInt(aSeg * 255f), 0, 255);

                    Vector2 p = pts[i];
                    Vector2 nr = nrmBuf[i] * hw;

                    v.position = new Vector3(p.x - nr.x, p.y - nr.y, 0f); v.color = cEdge; vh.AddVert(v);
                    v.position = new Vector3(p.x,        p.y,        0f); v.color = cMid;  vh.AddVert(v);
                    v.position = new Vector3(p.x + nr.x, p.y + nr.y, 0f); v.color = cEdge; vh.AddVert(v);
                }

                for (int i = 0; i < n - 1; i++)
                {
                    int r0 = baseV + i * 3;
                    int r1 = r0 + 3;
                    vh.AddTriangle(r0, r0 + 1, r1 + 1);
                    vh.AddTriangle(r0, r1 + 1, r1);
                    vh.AddTriangle(r0 + 1, r0 + 2, r1 + 2);
                    vh.AddTriangle(r0 + 1, r1 + 2, r1 + 1);
                }
            }

            static void AddDiamond(VertexHelper vh, float x, float y, float sz, FwPalette pal, float alpha)
            {
                if (sz < 0.8f || alpha <= 0.01f) return;
                AddStarPass(vh, x, y, sz * 1.60f, sz * 1.60f * 0.22f, pal.mid, alpha * 0.42f);
                AddStarPass(vh, x, y, sz,         sz * 0.13f,         pal.core, alpha * 0.96f);
            }

            static void AddStarPass(VertexHelper vh, float x, float y, float s, float inn, Color col, float alpha)
            {
                int cIdx = vh.currentVertCount;
                Color32 cCenter = new Color32((byte)Mathf.RoundToInt(col.r * 255f), (byte)Mathf.RoundToInt(col.g * 255f), (byte)Mathf.RoundToInt(col.b * 255f), (byte)Mathf.Clamp(Mathf.RoundToInt(alpha * 255f), 0, 255));
                Color32 cTip = cCenter; cTip.a = 0;
                UIVertex v = UIVertex.simpleVert;
                v.uv0 = Vector2.zero;

                v.position = new Vector3(x, y, 0f); v.color = cCenter; vh.AddVert(v);
                // 8 perimeter points around the 4-point star (tips fade cleanly to 0 alpha)
                v.position = new Vector3(x,       y + s,   0f); v.color = cTip;    vh.AddVert(v);
                v.position = new Vector3(x + inn, y + inn, 0f); v.color = cCenter; vh.AddVert(v);
                v.position = new Vector3(x + s,   y,       0f); v.color = cTip;    vh.AddVert(v);
                v.position = new Vector3(x + inn, y - inn, 0f); v.color = cCenter; vh.AddVert(v);
                v.position = new Vector3(x,       y - s,   0f); v.color = cTip;    vh.AddVert(v);
                v.position = new Vector3(x - inn, y - inn, 0f); v.color = cCenter; vh.AddVert(v);
                v.position = new Vector3(x - s,   y,       0f); v.color = cTip;    vh.AddVert(v);
                v.position = new Vector3(x - inn, y + inn, 0f); v.color = cCenter; vh.AddVert(v);

                for (int i = 0; i < 8; i++)
                {
                    int a = cIdx + 1 + i;
                    int b = cIdx + 1 + ((i + 1) & 7);
                    vh.AddTriangle(cIdx, a, b);
                }
            }
        }

        // U-105 / U-204 / U-305 / U-359: Object-pooled, zero-churn celebration particle driver (capped <= 96 live particles across confetti + firework rays, pauses when hidden/backgrounded, respects Reduce Motion)
        sealed class WinBackFxRunner : MonoBehaviour
        {
            public enum PKind { Confetti, Sparkle }
            public enum PoolKind { Rect, Glow, Sparkle }

            struct Particle
            {
                public PKind kind;
                public PoolKind poolKind;
                public RectTransform rt;
                public UnityEngine.UI.Image img;
                public Vector2 pos;
                public Vector2 vel;
                public Color col;
                public float delay, age, dur, grav, drag, spin, fadeStart, baseAlpha;
                public float flipSpeed, swayAmp, swayFreq, phase, baseAngle;
            }

            const int MaxParticles = Motion.MaxCelebrationParticles;
            readonly List<Particle> items = new List<Particle>(112);
            readonly Stack<UnityEngine.UI.Image>[] pools =
            {
                new Stack<UnityEngine.UI.Image>(64),
                new Stack<UnityEngine.UI.Image>(8),
                new Stack<UnityEngine.UI.Image>(16)
            };

            RectTransform contLayer;
            WinFireworkCanvas fwCanvas;
            float scaleK = 1f;
            bool continuousConfetti, continuousFireworks, appPaused;
            float confettiTimer, fwTimer;
            int fwSide, activeConfetti;

            public static WinBackFxRunner Get(RectTransform layer)
            {
                var r = layer.GetComponent<WinBackFxRunner>();
                return r != null ? r : layer.gameObject.AddComponent<WinBackFxRunner>();
            }

            public WinFireworkCanvas EnsureFwCanvas(RectTransform layer, float k)
            {
                if (fwCanvas == null && layer != null) fwCanvas = WinFireworkCanvas.GetOrCreate(layer, k);
                return fwCanvas;
            }

            public void StartContinuous(RectTransform layer, float k, bool withFireworks, bool isHard, bool isBoss, int initialFwCount = 0)
            {
                contLayer = layer;
                scaleK = Mathf.Max(0.55f, k);
                bool rm = Save.D != null && Save.D.rm;
                continuousConfetti = !rm;
                continuousFireworks = !rm && withFireworks;
                confettiTimer = 0.65f;
                fwSide = initialFwCount > 0 ? initialFwCount : (isBoss ? 4 : 3);
                float lastInitDelay = initialFwCount <= 1 ? 0.04f : (initialFwCount == 2 ? 0.24f : (0.24f + (initialFwCount - 2) * 0.25f));
                fwTimer = lastInitDelay + 0.34f; // U-372: keeps 2-3 simultaneous bursts blooming seamlessly after Wave 1
            }

            public int TotalActiveParticles
            {
                get { return items.Count + (fwCanvas != null ? fwCanvas.ActiveRayCount : 0); }
            }

            public bool HasRoom(int need = 1) { return TotalActiveParticles + need <= MaxParticles; }
            public int RemainingRoom { get { return Mathf.Max(0, MaxParticles - TotalActiveParticles); } }
            public int ActiveConfettiCount { get { return activeConfetti; } }

            public UnityEngine.UI.Image Rent(PoolKind pk, RectTransform layer, Color col)
            {
                var st = pools[(int)pk];
                UnityEngine.UI.Image im = null;
                while (st.Count > 0 && im == null) im = st.Pop();
                if (im == null)
                {
                    switch (pk)
                    {
                        case PoolKind.Glow:
                            im = UI.Img("pGlow", layer, "ui-glow-round-soft", col);
                            im.type = UnityEngine.UI.Image.Type.Simple; im.preserveAspect = true;
                            break;
                        case PoolKind.Sparkle:
                            im = UI.Img("pSpk", layer, "fx-sparkle-4pt", col);
                            im.type = UnityEngine.UI.Image.Type.Simple; im.preserveAspect = true;
                            break;
                        default:
                            im = UI.Rect("pConf", layer, col);
                            break;
                    }
                    im.raycastTarget = false;
                }
                else
                {
                    if (im.transform.parent != layer) im.transform.SetParent(layer, false);
                    im.color = col;
                    im.rectTransform.localScale = Vector3.one;
                    im.rectTransform.localRotation = Quaternion.identity;
                    im.gameObject.SetActive(true);
                }
                return im;
            }

            void ReleaseAt(int index)
            {
                var p = items[index];
                if (p.kind == PKind.Confetti && activeConfetti > 0) activeConfetti--;
                if (p.img != null)
                {
                    p.img.gameObject.SetActive(false);
                    pools[(int)p.poolKind].Push(p.img);
                }
                items.RemoveAt(index);
            }

            public void ClearAll()
            {
                for (int i = items.Count - 1; i >= 0; i--) ReleaseAt(i);
                activeConfetti = 0;
                if (fwCanvas != null) fwCanvas.ClearBursts();
            }

            public void Add(PoolKind poolKind, RectTransform rt, UnityEngine.UI.Image img, Vector2 vel, Color col, float delay, float dur,
                float grav, float drag, float spin, float fadeStart, float baseAlpha,
                PKind kind = PKind.Confetti, float flipSpeed = 0f, float swayAmp = 0f, float swayFreq = 0f, float baseAngle = 0f)
            {
                if (delay > 0f && rt != null) rt.gameObject.SetActive(false);
                if (kind == PKind.Confetti) activeConfetti++;
                items.Add(new Particle
                {
                    kind = kind, poolKind = poolKind, rt = rt, img = img,
                    pos = Vector2.zero, vel = vel, col = col,
                    delay = delay, age = 0f, dur = Mathf.Max(0.05f, dur), grav = grav, drag = drag, spin = spin,
                    fadeStart = fadeStart, baseAlpha = baseAlpha,
                    flipSpeed = flipSpeed, swayAmp = swayAmp, swayFreq = swayFreq,
                    phase = UnityEngine.Random.Range(0f, 6.283f),
                    baseAngle = baseAngle
                });
            }

            void OnApplicationPause(bool paused) { appPaused = paused; }

            void Update()
            {
                if (appPaused || !gameObject.activeInHierarchy) return;
                if (Save.D != null && Save.D.rm)
                {
                    if (items.Count > 0 || (fwCanvas != null && fwCanvas.ActiveRayCount > 0)) ClearAll();
                    continuousConfetti = false;
                    continuousFireworks = false;
                    return;
                }

                float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                if (fwCanvas != null) fwCanvas.Step(dt);

                if (contLayer != null)
                {
                    if (continuousConfetti)
                    {
                        confettiTimer -= dt;
                        if (confettiTimer <= 0f)
                        {
                            confettiTimer = UnityEngine.Random.Range(Motion.ConfettiAmbientIntervalMin, Motion.ConfettiAmbientIntervalMax);
                            // Keep ambient confetti light (<= 20) so mixed A+B fireworks stay lush within the 96-particle cap
                            if (activeConfetti < 20 && HasRoom(1)) SpawnAmbientConfettiPiece(this, contLayer, scaleK);
                        }
                    }
                    if (continuousFireworks)
                    {
                        fwTimer -= dt;
                        if (fwTimer <= 0f)
                        {
                            int room = RemainingRoom;
                            if (room >= 14)
                            {
                                // U-372: 0.34-0.44 s cadence maintains 2-3 simultaneous staggered bursts within the 96-particle cap
                                fwTimer = UnityEngine.Random.Range(0.34f, 0.44f);
                                bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;
                                var fw = EnsureFwCanvas(contLayer, scaleK);
                                if (fw != null)
                                {
                                    int idx = fwSide++;
                                    fw.SpawnSlot(FwSlots[idx % FwSlots.Length], 0f, 0f, Mathf.Min(20, room), shortScr);
                                }
                            }
                            else
                            {
                                fwTimer = 0.08f;
                            }
                        }
                    }
                }

                for (int i = items.Count - 1; i >= 0; i--)
                {
                    var p = items[i];
                    if (p.rt == null || p.img == null)
                    {
                        if (p.kind == PKind.Confetti && activeConfetti > 0) activeConfetti--;
                        items.RemoveAt(i);
                        continue;
                    }
                    if (p.delay > 0f)
                    {
                        p.delay -= dt;
                        if (p.delay <= 0f) p.rt.gameObject.SetActive(true);
                        items[i] = p;
                        continue;
                    }

                    p.age += dt;
                    float x = p.age / p.dur;
                    if (x >= 1f)
                    {
                        ReleaseAt(i);
                        continue;
                    }

                    float alpha = p.baseAlpha;
                    if (p.kind == PKind.Confetti)
                    {
                        float damp = 1f - Mathf.Exp(-p.drag * dt);
                        p.vel.x *= (1f - damp);
                        p.vel.y = Mathf.Lerp(p.vel.y, p.grav, damp);
                        p.pos += p.vel * dt;
                        float sway = p.swayAmp > 0f ? Mathf.Sin(p.age * p.swayFreq + p.phase) * p.swayAmp * Mathf.Clamp01(p.age * 1.8f) : 0f;
                        p.rt.anchoredPosition = p.pos + new Vector2(sway, 0f);
                        if (p.spin != 0f) p.rt.localRotation = Quaternion.Euler(0f, 0f, p.baseAngle + p.spin * x);
                        float flip = p.flipSpeed > 0f ? (0.20f + 0.80f * Mathf.Abs(Mathf.Cos(p.age * p.flipSpeed + p.phase))) : 1f;
                        p.rt.localScale = new Vector3(flip, 1f, 1f);
                        alpha = (1f - Mathf.Max(0f, x - p.fadeStart) / Mathf.Max(0.01f, 1f - p.fadeStart)) * p.baseAlpha;
                    }
                    else
                    {
                        float e = Motion.OutCubic(x);
                        p.rt.anchoredPosition = p.vel * e + new Vector2(0f, p.grav * x * x);
                        if (p.spin != 0f) p.rt.localRotation = Quaternion.Euler(0f, 0f, p.spin * x);
                        float sc = x < 0.26f ? Mathf.Lerp(0.20f, 1.18f, x / 0.26f) : Mathf.Lerp(1.18f, 0.08f, (x - 0.26f) / 0.74f);
                        p.rt.localScale = new Vector3(sc, sc, 1f);
                        alpha = (1f - Mathf.Max(0f, x - p.fadeStart) / Mathf.Max(0.01f, 1f - p.fadeStart)) * p.baseAlpha;
                    }

                    p.img.color = new Color(p.col.r, p.col.g, p.col.b, Mathf.Clamp01(alpha));
                    items[i] = p;
                }
            }
        }

        // U-305 + U-359: Shared entry point for all 5 celebration surfaces (Win, Chest, New Material, New Booster, Area Complete)
        internal static void StartCelebrationFx(RectTransform layer, float k, int confettiCount, int fwCount, bool continuous, bool continuousFireworks = false, bool isHard = false, bool isBoss = false)
        {
            if (layer == null || (Save.D != null && Save.D.rm)) return;
            var runner = WinBackFxRunner.Get(layer);
            if (fwCount > 0) SpawnBackFireworks(runner, layer, fwCount, k, continuousFireworks);
            if (confettiCount > 0) SpawnCornerConfettiBurst(runner, layer, confettiCount, k, 0f);
            if (continuous) runner.StartContinuous(layer, k, continuousFireworks, isHard, isBoss, fwCount);
        }

        static void SpawnAmbientConfettiPiece(WinBackFxRunner runner, RectTransform layer, float k)
        {
            Color col = K1ConfettiPal[UnityEngine.Random.Range(0, K1ConfettiPal.Length)];
            var p = runner.Rent(WinBackFxRunner.PoolKind.Rect, layer, col);
            float w = UnityEngine.Random.Range(8f, 13f) * k;
            float h = UnityEngine.Random.Range(5f, 8.5f) * k;
            UI.Place(p.rectTransform, new Vector2(UnityEngine.Random.Range(0.05f, 0.95f), 1.03f), Vector2.zero, new Vector2(w, h));
            float vx = UnityEngine.Random.Range(-36f, 36f) * k;
            float fallSpeed = -UnityEngine.Random.Range(88f, 138f) * k;
            float dur = UnityEngine.Random.Range(Motion.ConfettiAmbientMin, Motion.ConfettiAmbientMax);
            runner.Add(WinBackFxRunner.PoolKind.Rect, p.rectTransform, p, new Vector2(vx, fallSpeed), col, 0f, dur,
                fallSpeed, 1.4f, UnityEngine.Random.Range(-420f, 420f), 0.78f, 0.96f,
                WinBackFxRunner.PKind.Confetti, UnityEngine.Random.Range(5.5f, 10.5f), UnityEngine.Random.Range(16f, 32f) * k, UnityEngine.Random.Range(2.4f, 4.2f),
                UnityEngine.Random.Range(-50f, 50f));
        }

        // U-305 Batch 1: Confetti shoots up high from BOTH bottom corners at Cleared!/celebration impact, then sways, flips, and flutters down
        static void SpawnCornerConfettiBurst(WinBackFxRunner runner, RectTransform layer, int n, float k, float delayOffset)
        {
            if (runner == null || layer == null || (Save.D != null && Save.D.rm)) return;
            for (int i = 0; i < n; i++)
            {
                if (!runner.HasRoom(1)) break;
                bool left = (i % 2 == 0);
                Color col = K1ConfettiPal[UnityEngine.Random.Range(0, K1ConfettiPal.Length)];
                var p = runner.Rent(WinBackFxRunner.PoolKind.Rect, layer, col);
                float startY = UnityEngine.Random.Range(0.06f, 0.14f);
                float w = UnityEngine.Random.Range(8.5f, 14f) * k;
                float h = UnityEngine.Random.Range(5f, 9f) * k;
                UI.Place(p.rectTransform, new Vector2(left ? 0.03f : 0.97f, startY), Vector2.zero, new Vector2(w, h));
                float vx = (left ? 1f : -1f) * UnityEngine.Random.Range(460f, 1180f) * k;
                float vy = UnityEngine.Random.Range(1750f, 3050f) * k;
                float drag = UnityEngine.Random.Range(3.2f, 4.1f);
                float fallSpeed = -UnityEngine.Random.Range(78f, 122f) * k;
                float dur = UnityEngine.Random.Range(Motion.ConfettiBurstMin, Motion.ConfettiBurstMax);
                float spin = UnityEngine.Random.Range(-640f, 640f);
                runner.Add(WinBackFxRunner.PoolKind.Rect, p.rectTransform, p, new Vector2(vx, vy), col,
                    delayOffset + UnityEngine.Random.Range(0f, 0.12f), dur, fallSpeed, drag, spin, 0.74f, 0.98f,
                    WinBackFxRunner.PKind.Confetti, UnityEngine.Random.Range(6.2f, 12.2f), UnityEngine.Random.Range(16f, 34f) * k, UnityEngine.Random.Range(2.6f, 4.6f),
                    UnityEngine.Random.Range(-60f, 60f));
            }
        }

        // U-359: Opens every celebration with Type A (Starburst rays) and concludes with Type B (Willow plumes + diamond stars), staggered phases, Gold + Sapphire Blue
        static void SpawnBackFireworks(WinBackFxRunner runner, RectTransform layer, int bursts, float k, bool continuousFireworks = true)
        {
            if (runner == null || layer == null || (Save.D != null && Save.D.rm)) return;
            var fw = runner.EnsureFwCanvas(layer, k);
            if (fw == null) return;
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            // Non-continuous 2-burst celebration (UnlockCard / AreaComplete): open with A · Gold, close with B · Blue
            if (!continuousFireworks && bursts == 2)
            {
                fw.SpawnSlot(FwSlots[0], 0.04f, 0f, 22, shortScr);
                fw.SpawnSlot(FwSlots[3], 0.36f, 0f, 22, shortScr);
                return;
            }

            // Reserve ~24 slots for opening corner confetti so total active particles stays <= 96
            int rayBudgetTotal = Mathf.Max(24, Motion.MaxCelebrationParticles - 24);
            int perBurst = Mathf.Clamp(rayBudgetTotal / Mathf.Max(1, bursts), 16, 20);
            float delayAcc = 0.04f;
            for (int b = 0; b < bursts; b++)
            {
                int room = runner.RemainingRoom;
                if (room < 14) break;
                fw.SpawnSlot(FwSlots[b % FwSlots.Length], delayAcc, 0f, Mathf.Min(perBurst, room), shortScr);
                delayAcc += (b == 0 ? 0.20f : b == 1 ? 0.24f : 0.26f);
            }
        }

        static IEnumerator WinSequenceRoutine(
            RectTransform r, UnityEngine.UI.Image dim, float targetDimA, RectTransform backFxLayer,
            RectTransform headerRt, CanvasGroup headerCg, RectTransform[] letterRts, float tierScale, float slamY, float restY,
            CanvasGroup p2Cg, RectTransform coinStageRt, RectTransform cardRt, RectTransform coinHeroRt,
            RectTransform claimWrapRt, RectTransform nextBtnRt,
            UnityEngine.UI.Text cn, Func<int> getDisplayedTotal, int totalCoins,
            RectTransform walletRt, Action<int> addShownWallet,
            bool chestOpen, int chestPay, SteelChestView chestView,
            RectTransform newNotch, Action<bool> setChest,
            bool isHard, bool isBoss, Func<bool> isSkip,
            int streakChestCoins = 0, RectTransform streakChestRt = null, Action<bool> setWinBackdropVisible = null,
            RectTransform[] starRts = null, int celebStars = 0, Action markChestOpened = null, WinNextTapGuard nextGuard = null, RectTransform unlockProgRt = null,
            float k = 1f, Action<float> setChestFillFrac = null, float chestFromFrac = 0f, float chestToFrac = 0f,
            Action<int> onHeroCountStep = null, Func<bool> stopInitialCount = null)
        {
            // Phase 1 (<= 0.28 s wall-clock, frame-rate independent, skippable on upper/mid tap):
            // Tight per-letter "CLEARED!" slam -> glide up so Next reaches full size at ~0.38-0.44 s + 0.60 s U-253 guard <= 1.08 s (passes U-204 <= 1.2 s & wallet.cs NEXT at 1.1 s)
            if (headerRt != null && headerCg != null && !Save.D.rm && (isSkip == null || !isSkip()))
            {
                if (coinStageRt != null) coinStageRt.localScale = Vector3.zero;
                if (cardRt != null) cardRt.localScale = Vector3.zero;
                if (unlockProgRt != null) unlockProgRt.localScale = Vector3.zero;
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.zero;
                if (nextBtnRt != null) nextBtnRt.localScale = Vector3.zero;

                headerCg.alpha = 1f;
                headerRt.localScale = Vector3.one * tierScale;
                float p1Start = Time.unscaledTime;
                if (letterRts != null)
                {
                    int nextL = 0;
                    const float letterStagger = 0.014f;
                    while (nextL < letterRts.Length)
                    {
                        if (isSkip != null && isSkip()) break;
                        float elapsed = Time.unscaledTime - p1Start;
                        while (nextL < letterRts.Length && elapsed >= nextL * letterStagger)
                        {
                            var lrt = letterRts[nextL];
                            bool isBang = (nextL == letterRts.Length - 1);
                            nextL++;
                            if (lrt == null) continue;
                            float peakIn = isBang ? 1.28f : 1.42f;
                            UI.Run(UI.Tween(Motion.TitleSlamDur, x =>
                            {
                                if (lrt == null) return;
                                float s = x < 0.50f
                                    ? Mathf.Lerp(peakIn, 0.90f, Motion.OutCubic(x / 0.50f))
                                    : (x < 0.78f ? Mathf.Lerp(0.90f, isBang ? 1.05f : 1.08f, (x - 0.50f) / 0.28f) : Mathf.Lerp(isBang ? 1.05f : 1.08f, 1.00f, (x - 0.78f) / 0.22f));
                                float sx = (x > 0.44f && x < 0.64f) ? s * 1.08f : s;
                                float sy = (x > 0.44f && x < 0.64f) ? s * 0.92f : s;
                                lrt.localScale = new Vector3(sx, sy, 1f);
                            }));
                        }
                        if (nextL < letterRts.Length) yield return null;
                    }
                }
                float holdUntil = p1Start + Motion.TitleGlideDur;
                while (Time.unscaledTime < holdUntil && (isSkip == null || !isSkip())) yield return null;

                if (isSkip == null || !isSkip())
                {
                    float glideStart = Time.unscaledTime;
                    float glideDur = Motion.TitleGlideDur;
                    while (true)
                    {
                        if (isSkip != null && isSkip()) break;
                        float gx = Mathf.Clamp01((Time.unscaledTime - glideStart) / glideDur);
                        float e = Motion.OutCubic(gx);
                        if (headerRt != null)
                        {
                            headerRt.anchoredPosition = new Vector2(0f, Mathf.Lerp(slamY, restY, e));
                            headerRt.localScale = Vector3.one * Mathf.Lerp(tierScale, 0.96f * tierScale, e);
                        }
                        if (dim != null) dim.color = new Color(3f / 255f, 4f / 255f, 12f / 255f, Mathf.Lerp(0.16f, targetDimA, e));
                        if (p2Cg != null) p2Cg.alpha = e;
                        if (nextBtnRt != null) nextBtnRt.localScale = Vector3.one * UI.PopIn(gx);
                        if (gx >= 1f) break;
                        yield return null;
                    }
                    // U-305: Subtle follow-up corner confetti puff if particle budget has headroom
                    if (backFxLayer != null)
                    {
                        var rnr = WinBackFxRunner.Get(backFxLayer);
                        if (rnr.ActiveConfettiCount < 24 && rnr.HasRoom(10))
                            SpawnCornerConfettiBurst(rnr, backFxLayer, isBoss ? 14 : 10, k, 0.04f);
                    }
                }
            }

            // Snap final Phase-1 / interactive state: Next Level is now at full size (<= 0.35 s) so the 0.60 s U-253 guard arms at ~0.90-1.00 s (passes U-204 <= 1.2 s & wallet.cs NEXT at 1.1 s)
            if (r == null) yield break;
            if (letterRts != null) foreach (var lrt in letterRts) if (lrt != null) lrt.localScale = Vector3.one;
            if (headerRt != null) { headerRt.anchoredPosition = new Vector2(0f, restY); headerRt.localScale = Vector3.one * (0.96f * tierScale); }
            if (headerCg != null) headerCg.alpha = 1f;
            if (dim != null) dim.color = new Color(3f / 255f, 4f / 255f, 12f / 255f, targetDimA);
            if (p2Cg != null) { p2Cg.alpha = 1f; p2Cg.blocksRaycasts = true; }
            if (nextBtnRt != null) nextBtnRt.localScale = Vector3.one;
            if (nextGuard != null) nextGuard.MarkFullSize();

            if (Save.D.rm || (isSkip != null && isSkip()))
            {
                if (starRts != null) for (int si = 0; si < starRts.Length; si++) if (starRts[si] != null) starRts[si].localScale = Vector3.one;
                if (coinStageRt != null) coinStageRt.localScale = Vector3.one;
                if (cardRt != null) cardRt.localScale = Vector3.one;
                if (unlockProgRt != null) unlockProgRt.localScale = Vector3.one;
                if (coinHeroRt != null) coinHeroRt.localScale = Vector3.one;
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.one;
                if (cn != null)
                {
                    int v = getDisplayedTotal != null ? getDisplayedTotal() : totalCoins;
                    cn.text = "+" + v;
                    onHeroCountStep?.Invoke(v);
                }
                addShownWallet?.Invoke(totalCoins + chestPay + streakChestCoins);
                if (setChest != null) setChest(true);
                if (chestOpen && chestPay > 0) markChestOpened?.Invoke();
                yield break;
            }

            UI.Run(UI.Tween(Motion.WinCoinPileDur + 0.04f, x =>
            {
                if (coinStageRt != null) coinStageRt.localScale = Vector3.one * Motion.OutBackLite(Mathf.Clamp01(x / 0.55f));
                if (cardRt != null) cardRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.05f) / 0.52f));
                if (unlockProgRt != null) unlockProgRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.08f) / 0.48f));
                if (coinHeroRt != null)
                {
                    float u = Mathf.Clamp01((x - 0.04f) / 0.56f);
                    float sc = Motion.OutBackLite(u);
                    // Coins drop into a bouncy pile with subtle squash-stretch on land
                    float sq = (u > 0.55f && u < 0.85f) ? Mathf.Sin((u - 0.55f) / 0.30f * Mathf.PI) * 0.07f : 0f;
                    coinHeroRt.localScale = new Vector3(sc * (1f + sq), sc * (1f - sq), 1f);
                }
                if (claimWrapRt != null) claimWrapRt.localScale = Vector3.one * UI.PopIn(Mathf.Clamp01((x - 0.10f) / 0.42f));
            }));
            // U-204: Sequential bouncy entrance for earned celebration stars (with sparkle burst on each pop)
            if (starRts != null && celebStars > 0)
            {
                for (int si = 0; si < Mathf.Min(celebStars, starRts.Length); si++)
                {
                    var srt = starRts[si];
                    if (srt == null) continue;
                    float sDelay = 0.06f + si * 0.095f;
                    UI.Run(PopWinStar(r, srt, sDelay));
                }
            }
            UI.Run(CountUpWinCoins(cn, getDisplayedTotal, totalCoins, onHeroCountStep, stopInitialCount));

            bool levelCoinsDone = totalCoins <= 0;
            FlyCoinsDelta(r, coinHeroRt, walletRt, totalCoins, addShownWallet, isBoss ? 12 : isHard ? 10 : 8, 0.24f, () => { levelCoinsDone = true; });

            // U-125a: Star flies from coin reward into the newly earned chest notch -> notch lights up & steel chest jostles!
            yield return new WaitForSecondsRealtime(0.28f);
            if (r == null) yield break;
            if (newNotch != null && coinHeroRt != null)
            {
                Canvas.ForceUpdateCanvases();
                var star = UI.Img("flyChestStar", r, "ic-star");
                star.type = UnityEngine.UI.Image.Type.Simple; star.preserveAspect = true; star.raycastTarget = false;
                star.rectTransform.sizeDelta = new Vector2(26f, 26f);
                var w0 = coinHeroRt.TransformPoint(coinHeroRt.rect.center);
                var w1 = newNotch.TransformPoint(newNotch.rect.center);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(r, RectTransformUtility.WorldToScreenPoint(null, w0), null, out var sp0);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(r, RectTransformUtility.WorldToScreenPoint(null, w1), null, out var sp1);
                var smid = (sp0 + sp1) * 0.5f + new Vector2(-36f, 34f);
                yield return UI.Tween(0.28f, x =>
                {
                    if (star == null) return;
                    float u = 1f - x;
                    star.rectTransform.anchoredPosition = u * u * sp0 + 2f * u * x * smid + x * x * sp1;
                    star.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.25f, 0.85f, x);
                    star.rectTransform.localEulerAngles = new Vector3(0f, 0f, x * 240f);
                });
                if (star != null) UnityEngine.Object.Destroy(star.gameObject);
            }
            if (r == null) yield break;
            if (setChest != null) setChest(true);
            // U-305 Batch 1: Smoothly animate chest progress bar fill from chestFrom -> chestTo (instead of instant jump)
            if (setChestFillFrac != null && !Save.D.rm && Mathf.Abs(chestToFrac - chestFromFrac) > 0.005f)
            {
                setChestFillFrac(chestFromFrac);
                UI.Run(UI.Tween(Motion.WinChestFillDur, x => { setChestFillFrac(Mathf.Lerp(chestFromFrac, chestToFrac, Motion.OutCubic(x))); }));
            }
            if (newNotch != null)
            {
                UI.Bump(newNotch, 1.32f, 0.22f);
                if (AudioMan.I != null) AudioMan.I.Sfx("tap");
                if (chestView != null)
                {
                    UI.Bump(chestView.root, chestOpen ? 1.24f : 1.16f, 0.24f);
                    chestView.Shake(chestOpen ? 10f : 6f, 0.28f);
                }
            }

            // U-125a / U-150 / U-171(4): 5/5 Interactive Chest Open Ceremony (visual-only; coins are ALREADY in Save.D.coins!)
            if (chestOpen && chestPay > 0)
            {
                // U-171(4): wait until all level reward coins finish landing in the wallet before opening the chest ceremony
                float waitCoins = 0f;
                while (r != null && !levelCoinsDone && waitCoins < 2.0f)
                {
                    waitCoins += Time.unscaledDeltaTime;
                    yield return null;
                }
                yield return new WaitForSecondsRealtime(0.18f);
                if (r == null) yield break;
                yield return ChestOpenCeremonyRoutine(r, chestView, chestPay, walletRt, addShownWallet, setWinBackdropVisible);
                markChestOpened?.Invoke();
            }
            if (streakChestCoins > 0)
            {
                yield return new WaitForSecondsRealtime(chestOpen && chestPay > 0 ? 0.36f : (Save.D.rm ? 0.40f : 0.68f));
                if (r == null) yield break;
                if (streakChestRt != null) UI.Bump(streakChestRt, 1.18f, 0.24f);
                if (AudioMan.I != null) AudioMan.I.Sfx("coin");
                FlyCoinsDelta(r, streakChestRt ?? cardRt, walletRt, streakChestCoins, addShownWallet, 6, 0.04f);
            }
        }

        static IEnumerator PopWinStar(RectTransform overlayRoot, RectTransform srt, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            if (srt == null) yield break;
            yield return UI.Tween(0.28f, x =>
            {
                if (srt == null) return;
                float s = x < 0.52f
                    ? Mathf.Lerp(0f, 1.38f, UI.OutCubic(x / 0.52f))
                    : (x < 0.78f ? Mathf.Lerp(1.38f, 0.90f, (x - 0.52f) / 0.26f) : Mathf.Lerp(0.90f, 1.00f, (x - 0.78f) / 0.22f));
                srt.localScale = new Vector3(s, s, 1f);
            });
            if (srt != null) srt.localScale = Vector3.one;
            if (overlayRoot != null && srt != null && !Save.D.rm)
            {
                var wp = srt.TransformPoint(srt.rect.center);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, RectTransformUtility.WorldToScreenPoint(null, wp), null, out var lp);
                SpawnWalletHitSparkles(overlayRoot, lp);
            }
        }

        static IEnumerator CountUpWinCoins(UnityEngine.UI.Text cn, Func<int> getDisplayedTotal, int totalCoins, Action<int> onStep = null, Func<bool> stopEarly = null)
        {
            yield return UI.Tween(0.58f, x =>
            {
                if (cn == null || (stopEarly != null && stopEarly())) return;
                int target = getDisplayedTotal != null ? getDisplayedTotal() : totalCoins;
                int v = Mathf.RoundToInt(target * UI.OutCubic(x));
                cn.text = "+" + v;
                onStep?.Invoke(v);
            });
            if (cn != null && (stopEarly == null || !stopEarly()))
            {
                int target = getDisplayedTotal != null ? getDisplayedTotal() : totalCoins;
                cn.text = "+" + target;
                onStep?.Invoke(target);
                UI.Bump(cn.transform, 1.18f, 0.18f);
            }
        }

        // U-125a / U-150: 5/5 interactive chest ceremony — hides CLEARED! backdrop completely, chest starts sealed (0/3 -> 1/3 crack glow -> 2/3 wide crack -> 3/3 burst), coins fly to wallet (VISUAL ONLY, never mutates Save.D.coins!)
        static IEnumerator ChestOpenCeremonyRoutine(RectTransform winRoot, SteelChestView cardChest, int chestPay, RectTransform walletRt, Action<int> addShownWallet, Action<bool> setWinBackdropVisible = null)
        {
            if (winRoot == null) yield break;
            if (Save.D.rm)
            {
                if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                addShownWallet?.Invoke(chestPay);
                yield break;
            }

            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;
            float topPadY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);

            setWinBackdropVisible?.Invoke(false);
            var modal = UI.Full("chestOpenCeremony", winRoot);
            modal.SetAsLastSibling();
            var scrim = UI.Blocker(modal, new Color(3f / 255f, 4f / 255f, 12f / 255f, 0f));
            var col = UI.SafeColumn("col", modal, UI.MaxContentWidth);

            // U-296(1) / U-305: K2 pooled celebration confetti (static ONLY under Reduce Motion) + spinning golden rays & halo strictly BEHIND "Level Chest!" title
            var chestBackFx = UI.Full("chestBackFx", col);
            if (Save.D.rm) SpawnK2StaticConfetti(chestBackFx, k, seed: 7, count: 34);
            else StartCelebrationFx(chestBackFx, k, confettiCount: 24, fwCount: 0, continuous: true, continuousFireworks: false);

            float chestAnchorY = shortScr ? 0.52f : 0.53f;
            var raysBack = UI.Node("raysBack", col);
            UI.Place(raysBack, new Vector2(0.5f, chestAnchorY), Vector2.zero, Vector2.zero);
            var chestRays = UI.Img("chestRays", raysBack, "ui-k-well-rays", new Color(1f, 0.90f, 0.56f, 0.48f));
            chestRays.type = UnityEngine.UI.Image.Type.Simple; chestRays.preserveAspect = true; chestRays.raycastTarget = false;
            float raySz = (shortScr ? 580f : 720f) * k;
            UI.Place(chestRays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(raySz, raySz));
            chestRays.gameObject.AddComponent<SlowSpin>();
            var chestGlow = UI.Img("chestGlow", raysBack, "ui-k2-win-glow");
            chestGlow.type = UnityEngine.UI.Image.Type.Simple; chestGlow.preserveAspect = true; chestGlow.raycastTarget = false;
            float glowSz = (shortScr ? 380f : 450f) * k;
            UI.Place(chestGlow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(glowSz, glowSz));

            // U-171(4): Lift wallet coin pill above the dark scrim at its exact top-left slot so the balance stays crisp & readable
            Transform origWalletParent = walletRt != null ? walletRt.parent : null;
            int origWalletSibling = walletRt != null ? walletRt.GetSiblingIndex() : 0;
            bool walletRestored = false;
            Action restoreWallet = () =>
            {
                if (walletRestored || walletRt == null || origWalletParent == null) return;
                walletRestored = true;
                walletRt.SetParent(origWalletParent, false);
                walletRt.SetSiblingIndex(origWalletSibling);
            };
            if (walletRt != null)
            {
                var walletTop = UI.Node("walletTop", col);
                walletTop.anchorMin = new Vector2(0, 1); walletTop.anchorMax = new Vector2(1, 1); walletTop.pivot = new Vector2(0.5f, 1);
                walletTop.anchoredPosition = new Vector2(0, -topPadY); walletTop.sizeDelta = new Vector2(0, 52f * k);
                walletRt.SetParent(walletTop, false);
            }

            // U-296(1): 4-layer celebratory "Level Chest!" title matching Cleared! / New Booster! (strictly ABOVE raysBack)
            var titleRt = UI.CelebrateTxt("title", col, "Level Chest!", (shortScr ? 58f : 68f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f, bestFit: true, minFit: 36);
            UI.Place(titleRt, new Vector2(0.5f, shortScr ? 0.78f : 0.77f), Vector2.zero, new Vector2(404f * k, (shortScr ? 82f : 96f) * k));

            // U-296(1): Enlarged chest hero (+25% over 196 -> ~244..252) centered 0 pt on raysBack
            float chestHeroSz = shortScr ? 244f : 252f * k;
            var hero = SteelChestView.Create(col, chestHeroSz);
            UI.Place(hero.root, new Vector2(0.5f, chestAnchorY), Vector2.zero, new Vector2(chestHeroSz, chestHeroSz));
            hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: false, tapStage: 0);
            hero.root.localScale = Vector3.zero;

            var rewardRt = UI.CelebrateTxt("rew", col, "+" + chestPay + " Coins!", (shortScr ? 48f : 56f) * k, k, TextAnchor.MiddleCenter, rotDeg: 0f, bestFit: true, minFit: 28);
            UI.Place(rewardRt, new Vector2(0.5f, shortScr ? 0.25f : 0.27f), Vector2.zero, new Vector2(360f * k, 72f * k));
            rewardRt.gameObject.SetActive(false);

            // U-296(1) + U-302/LEAD-2 (F019): Bouncing K1 green CTA button with >= 12% L/R & >= 18% T/B margins and optical vertical centering
            var promptWrap = UI.Node("promptWrap", col);
            float pBtnW = (shortScr ? 306f : 326f) * k;
            float pBtnH = (shortScr ? 84f : 94f) * k;
            UI.Place(promptWrap, new Vector2(0.5f, shortScr ? 0.24f : 0.26f), Vector2.zero, new Vector2(pBtnW, pBtnH));
            var pBreathe = promptWrap.gameObject.AddComponent<UIBreathe>();
            pBreathe.amplitude = 0.055f; pBreathe.period = 1.15f;

            var promptPill = UI.Img("promptPill", promptWrap, "ui-k-btn-green");
            promptPill.raycastTarget = false;
            ApplyK1Slice(promptPill, k);
            UI.Stretch(promptPill.rectTransform);
            UISheenSweep.Attach(promptPill.transform, 8f * k, 36f * k, 150f * k);
            int pFs = Mathf.Max(22, Mathf.RoundToInt(24f * k));
            var promptTxt = UI.CardTxt("t", promptPill.transform, "Tap to Open!", pFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.2f * k, 1.6f * k);
            promptTxt.resizeTextForBestFit = true; promptTxt.resizeTextMinSize = 20; promptTxt.resizeTextMaxSize = pFs;
            UI.Stretch(promptTxt.rectTransform, 38f * k, 22f * k, 38f * k, 16f * k);

            int taps = 0;
            bool opened = false, skipAll = false, dismissAfterOpen = false;

            // Tap anywhere on scrim to strike chest (or dismiss once opened)
            var tapBtn = scrim.gameObject.AddComponent<UnityEngine.UI.Button>();
            tapBtn.transition = Selectable.Transition.None;
            tapBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            tapBtn.onClick.AddListener(() =>
            {
                if (!opened) taps++;
                else dismissAfterOpen = true;
            });

            // Explicit Skip button in top-right aligned with wallet row (>= 44 pt HIG touch target, U-171(4))
            var skipBtn = UI.Btn("skipChest", col, null, null, 0, () => { skipAll = true; });
            if (skipBtn.targetGraphic is UnityEngine.UI.Image skHit) skHit.color = new Color(0f, 0f, 0f, 0f);
            UI.Place((RectTransform)skipBtn.transform, new Vector2(1f, 1f), new Vector2(-12f * k, -(topPadY + 4f * k)), new Vector2(92f, 44f), new Vector2(1f, 1f));
            var skipPill = UI.Img("pill", skipBtn.transform, "ui-pill-dark-trans");
            skipPill.raycastTarget = false;
            UI.Place(skipPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(86f, 34f));
            var skt = UI.CardTxt("t", skipPill.transform, "Skip ›", 16f, Color.white, TextAnchor.MiddleCenter, C.Hex("#0B1B42"), 1.8f, 0.8f);
            UI.Stretch(skt.rectTransform, 6f, 2f, 6f, 2f);

            // Entrance pop
            yield return UI.Tween(0.28f, x =>
            {
                if (scrim != null) scrim.color = new Color(3f / 255f, 4f / 255f, 12f / 255f, 0.955f * UI.OutCubic(x));
                if (hero != null && hero.root != null) hero.root.localScale = Vector3.one * Motion.OutBack(x);
            });

            int lastHandledTap = 0;
            float idleT = 0f;
            while (modal != null && !skipAll && taps < 3 && idleT < 4.0f)
            {
                if (taps > lastHandledTap)
                {
                    lastHandledTap = taps;
                    idleT = 0f;
                    if (taps < 3)
                    {
                        hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: false, tapStage: taps);
                        hero.Shake(8f + taps * 4f, 0.24f);
                        UI.Bump(hero.root, 1.14f + taps * 0.04f, 0.18f);
                        if (promptTxt != null) promptTxt.text = "Tap to Open! (" + taps + "/3)";
                        if (AudioMan.I != null) AudioMan.I.Sfx("tap");
                        Services.Haptics.Play(taps == 2 ? "upgrade" : "ui_tap");
                    }
                }
                idleT += Time.unscaledDeltaTime;
                yield return null;
            }
            if (winRoot == null) { restoreWallet(); yield break; }

            if (skipAll)
            {
                if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                addShownWallet?.Invoke(chestPay);
                restoreWallet();
                setWinBackdropVisible?.Invoke(true);
                if (modal != null) UnityEngine.Object.Destroy(modal.gameObject);
                yield break;
            }

            // U-305 Batch 1: Burst open sequence -> crisp 2-shake anticipation (0.16 s) -> lid pop -> golden flash -> confetti & coin burst!
            opened = true;
            if (hero != null && hero.root != null && !Save.D.rm)
            {
                yield return UI.Tween(Motion.ChestDoubleShakeDur, x =>
                {
                    if (hero == null || hero.root == null) return;
                    float ang = Mathf.Sin(x * Mathf.PI * 4f) * 12f * (1f - x * 0.25f);
                    float sq = Mathf.Sin(x * Mathf.PI * 2f) * 0.06f;
                    hero.root.localEulerAngles = new Vector3(0f, 0f, ang);
                    hero.root.localScale = new Vector3(1f + sq, 1f - sq, 1f);
                });
                if (hero != null && hero.root != null) { hero.root.localEulerAngles = Vector3.zero; hero.root.localScale = Vector3.one; }
            }
            if (winRoot == null) { restoreWallet(); yield break; }

            if (hero != null)
            {
                hero.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
                UI.Bump(hero.root, 1.24f, Motion.ChestLidPopDur);
            }
            // Golden radial burst flash on lid open
            if (!Save.D.rm && col != null)
            {
                var flash = UI.Img("chestOpenFlash", col, "ui-k2-win-glow", new Color(1f, 0.96f, 0.72f, 0.95f));
                flash.type = UnityEngine.UI.Image.Type.Simple; flash.preserveAspect = true; flash.raycastTarget = false;
                float flSz = (shortScr ? 380f : 440f) * k;
                UI.Place(flash.rectTransform, new Vector2(0.5f, chestAnchorY), Vector2.zero, new Vector2(flSz, flSz));
                flash.rectTransform.localScale = Vector3.one * 0.22f;
                UI.Run(UI.Tween(Motion.ChestFlashDur, x =>
                {
                    if (flash == null) return;
                    float sc = Mathf.Lerp(0.22f, 1.42f, Motion.OutCubic(x));
                    flash.rectTransform.localScale = new Vector3(sc, sc, 1f);
                    flash.color = new Color(1f, 0.96f, 0.72f, (1f - x * x) * 0.95f);
                    if (x >= 1f) UnityEngine.Object.Destroy(flash.gameObject);
                }));
                var cRunner = WinBackFxRunner.Get(chestBackFx);
                SpawnCornerConfettiBurst(cRunner, chestBackFx, 16, k, 0f);
            }
            if (cardChest != null) cardChest.SetState(Economy.ChestEvery, Economy.ChestEvery, openBurst: true);
            if (promptWrap != null) promptWrap.gameObject.SetActive(false);
            if (rewardRt != null)
            {
                rewardRt.gameObject.SetActive(true);
                rewardRt.localScale = Vector3.zero;
                UI.Run(UI.Tween(Motion.ChestLidPopDur, x => { if (rewardRt != null) rewardRt.localScale = Vector3.one * Motion.OutBack(x); }));
            }
            if (AudioMan.I != null) { AudioMan.I.Sfx("star"); AudioMan.I.Sfx("coin"); }
            Services.Haptics.Play("win");
            FlyCoinsDelta(winRoot, hero != null ? hero.root : null, walletRt, chestPay, addShownWallet, 10, 0.05f);

            float waitDone = 0f;
            while (modal != null && !dismissAfterOpen && waitDone < 1.15f)
            {
                waitDone += Time.unscaledDeltaTime;
                yield return null;
            }
            restoreWallet();
            setWinBackdropVisible?.Invoke(true);
            if (modal != null)
            {
                yield return UI.Tween(0.18f, x =>
                {
                    if (scrim != null) scrim.color = new Color(3f / 255f, 4f / 255f, 12f / 255f, 0.955f * (1f - x));
                    if (col != null) col.localScale = Vector3.one * Mathf.Lerp(1f, 0.92f, x);
                });
                if (modal != null) UnityEngine.Object.Destroy(modal.gameObject);
            }
        }

        // Compatibility stub if Stamp is ever referenced directly
        public static IEnumerator Stamp(int levelN, float pct, int coins)
        {
            bool done = false;
            Cleared(levelN, pct, coins, (levelN - 1) % Economy.ChestEvery, (levelN - 1) % Economy.ChestEvery + 1, () => done = true, () => done = true);
            while (!done) yield return null;
        }

        // U-276(1): Inspect the active Sim to find the most-damaged protected building (by Sim.KeepHurt, fallback to moved/dead),
        // classify its actual roof geometry (school clock spire vs hospital H-helipad vs generic card-keep), and return its world Bounds for Hold to See.
        static bool FindWorstKeepGroup(int levelN, out Sim simOut, out int bestKg, out Bounds keepBounds)
        {
            simOut = null; bestKg = -1; keepBounds = new Bounds();
            int slot = LevelData.SlotAt(levelN);
            if (App.I == null) return false;
            var g = App.I.GetComponentInChildren<Game>();
            if (g == null || g.L == null || g.L.slot != slot || g.sim == null || g.sim.blocks == null || g.sim.keepCount <= 0) return false;
            simOut = g.sim;

            var tot = new Dictionary<int, int>();
            var hurt = new Dictionary<int, int>();
            var moved = new Dictionary<int, int>();
            var boxes = new Dictionary<int, Bounds>();
            foreach (var b in simOut.blocks)
            {
                if (b == null || !b.keep || b.anchor || b.kg < 0) continue;
                int kg = b.kg;
                tot.TryGetValue(kg, out int tc); tot[kg] = tc + 1;
                if (simOut.KeepHurt(b)) { hurt.TryGetValue(kg, out int hc); hurt[kg] = hc + 1; }
                if (b.dead || Vector3.Distance(b.P, b.spawn) > 0.35f) { moved.TryGetValue(kg, out int mc); moved[kg] = mc + 1; }
                Vector3 pos = (!b.dead && b.go != null) ? b.P : b.spawn;
                var bx = new Bounds(pos, b.half * 2f);
                if (!boxes.TryGetValue(kg, out var acc)) boxes[kg] = bx;
                else { acc.Encapsulate(bx); boxes[kg] = acc; }
            }
            if (tot.Count == 0) return false;

            int bestH = 0; float bestHFrac = -1f;
            foreach (var kv in tot)
            {
                hurt.TryGetValue(kv.Key, out int h);
                float frac = h / (float)Mathf.Max(1, kv.Value);
                if (h > bestH || (h > 0 && h == bestH && (frac > bestHFrac + 1e-4f || (Mathf.Abs(frac - bestHFrac) <= 1e-4f && (bestKg < 0 || kv.Key < bestKg)))))
                {
                    bestH = h; bestHFrac = frac; bestKg = kv.Key;
                }
            }
            if (bestKg < 0)
            {
                int bestM = 0; float bestMFrac = -1f;
                foreach (var kv in tot)
                {
                    moved.TryGetValue(kv.Key, out int m);
                    float frac = m / (float)Mathf.Max(1, kv.Value);
                    if (m > bestM || (m > 0 && m == bestM && (frac > bestMFrac + 1e-4f || (Mathf.Abs(frac - bestMFrac) <= 1e-4f && (bestKg < 0 || kv.Key < bestKg)))))
                    {
                        bestM = m; bestMFrac = frac; bestKg = kv.Key;
                    }
                }
            }
            if (bestKg < 0 && tot.Count == 1)
            {
                foreach (var kv in tot) { bestKg = kv.Key; break; }
            }
            if (bestKg < 0 || !boxes.TryGetValue(bestKg, out keepBounds)) return false;
            return true;
        }

        // Classify a single keep building group from its actual kd geometry so multi-keep levels (L33, L35) always match the building that got hit.
        static string KeepSpriteForGroup(Sim sim, int kg)
        {
            if (sim == null || sim.blocks == null || kg < 0) return null;
            bool hasClockSpire = false, hasHelipad = false;
            foreach (var b in sim.blocks)
            {
                if (b == null || !b.keep || b.anchor || b.kg != kg || b.d == null || b.d.kd == null) continue;
                bool isCap = b.d.key == "kcap";
                for (int i = 0; i < b.d.kd.Count; i++)
                {
                    var kd = b.d.kd[i];
                    if (kd == null || string.IsNullOrEmpty(kd.g)) continue;
                    if (kd.g == "cone" || kd.g == "dome") hasClockSpire = true;
                    else if (isCap && kd.g == "cyl") hasHelipad = true;
                }
            }
            if (hasClockSpire) return "card-keep-school";
            if (hasHelipad) return "card-keep-hospital";
            return "card-keep";
        }

        // U-171(1) + U-276(1): Pick the OOPS blue-building illustration matching the most-damaged keep building (fallback to generic card-keep)
        static string KeepSpriteForLevel(int levelN)
        {
            if (FindWorstKeepGroup(levelN, out var sim, out int bestKg, out _))
            {
                string byGroup = KeepSpriteForGroup(sim, bestKg);
                if (!string.IsNullOrEmpty(byGroup)) return byGroup;
            }
            string kn = null;
            int slot = LevelData.SlotAt(levelN);   // U-258: levelN is the position; the keep belongs to the file
            if (App.I != null)
            {
                var g = App.I.GetComponentInChildren<Game>();
                if (g != null && g.L != null && g.L.slot == slot) kn = g.L.keepName;
            }
            if (string.IsNullOrEmpty(kn))
            {
                var ld = LevelData.Load(slot);
                if (ld != null) kn = ld.keepName;
            }
            if (!string.IsNullOrEmpty(kn) && kn.IndexOf("school", StringComparison.OrdinalIgnoreCase) >= 0)
                return "card-keep-school";
            if (!string.IsNullOrEmpty(kn) && kn.IndexOf("hospital", StringComparison.OrdinalIgnoreCase) >= 0)
                return "card-keep-hospital";
            return "card-keep";
        }

        // U-139 + U-238: Cracked/tilted blue-building illustration for OOPS! Option B (graceful fallback to intact sprite)
        static string KeepCrackedSpriteForLevel(int levelN)
        {
            string baseName = KeepSpriteForLevel(levelN);
            string cracked = baseName + "-cracked";
            return Resources.Load<Sprite>("UI/" + cracked) != null ? cracked : baseName;
        }

        // U-373: Exact opaque-pixel bounding metrics for every Oops! keep-building sprite (measured 1:1 on source PNGs)
        // so tall, medium, and flat buildings (e.g. L15 school vs L19 flat helipad vs generic fallback) all sit optically centered <= 2 px @1080 with uniform gap to text.
        static void GetOopsArtMetrics(string spriteName, out float drawSzK, out float visHFrac, out float yBiasFrac, out float xBiasFrac)
        {
            switch (spriteName)
            {
                case "card-keep-hospital-cracked":
                    drawSzK = 186f; visHFrac = 0.7148f; yBiasFrac = 0f; xBiasFrac = -0.0059f; return;
                case "card-keep-hospital":
                    drawSzK = 178f; visHFrac = 0.7910f; yBiasFrac = -0.0010f; xBiasFrac = 0f; return;
                case "card-keep-school-cracked":
                    drawSzK = 170f; visHFrac = 0.8242f; yBiasFrac = 0f; xBiasFrac = -0.0059f; return;
                case "card-keep-school":
                    drawSzK = 162f; visHFrac = 0.8926f; yBiasFrac = -0.0010f; xBiasFrac = 0f; return;
                default: // "card-keep" and any future fallback
                    drawSzK = 156f; visHFrac = 0.9219f; yBiasFrac = 0f; xBiasFrac = 0f; return;
            }
        }

        // ---------------------------------------------------------------- U-279: K1 Lose / Continue? / OOPS! / Rescue Offer Strip
        public class LoseCard { public RectTransform r; public UnityEngine.UI.Button rescue; public Action refresh; }

        public static LoseCard Lose(int levelN, float pct, string reason, string ftip, bool canRescue, bool replayBeaten, Action onRescue, Action onRetry, Action onSkip, Action onHome, Action onRetryNet = null, Action onDecline = null, string streakLine = null, string[] rescuePackIds = null, Action onRescueAd = null, string standLine = null, Action onSeeDown = null, Action onSeeUp = null, int streakN = 0)
        {
            var lc = new LoseCard();
            bool isOops = !string.IsNullOrEmpty(reason) && reason.IndexOf("OOPS", StringComparison.OrdinalIgnoreCase) >= 0;
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            UI.HideToast();   // U-276(3): clear any gameplay toast (e.g. "Didn't budge...") before Lose/OOPS opens
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("lose", UI.root); r.SetAsLastSibling(); lc.r = r;
            var dim = BuildK1Backdrop(r, k, out var dimBotGo, 0.90f);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Top Bar: K1 Coin Pill at TOP-LEFT (matching K1/cont.png)
            float coinTopY = shortScr ? 10f * k : Mathf.Max(12f * k, 54f * k - UI.TopSafeCss);
            float holdBotY = (shortScr ? 8f : 14f) * k;
            float holdH = Mathf.Max(44f, 46f * k);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);

            UnityEngine.UI.Text loseCoinTxt = null;
            RectTransform loseCoinRt = null;
            RectTransform loseCardRt = null;
            int loseShownCoins = Save.D.coins;
            Action<int> addLoseCoins = d =>
            {
                loseShownCoins = Mathf.Min(Save.D.coins, loseShownCoins + d);
                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
            };
            Action refreshRescueSlot = null;
            bool inStep2 = false, step2PlayOn = false;
            int lastWalletCoins = Save.D.coins;
            Action noteWalletChange = () =>
            {
                if (Save.D.coins == lastWalletCoins) return;
                lastWalletCoins = Save.D.coins;
                if (inStep2 && !isOops && canRescue && Save.D.coins >= Economy.RescueCost) step2PlayOn = true;
            };
            lc.refresh = () =>
            {
                if (r == null) return;
                noteWalletChange();
                loseShownCoins = Save.D.coins;
                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
                refreshRescueSlot?.Invoke();
            };
            Action openQuickCoins = () =>
            {
                var p = Iap.Coins[0];
                string quickDesc = "+" + p.coins.ToString("N0") + " Coins" + (!isOops && canRescue ? " (enough for +" + Economy.RescueTnt(levelN) + " TNT Rescue!)" : "");
                BuyInline(r, p.id, p.name, quickDesc, () =>
                {
                    if (r == null) return;
                    noteWalletChange();
                    UI.Toast("+" + p.coins.ToString("N0") + " Coins added");
                    FlyCoinsDelta(r, loseCardRt ?? top, loseCoinRt, p.coins, addLoseCoins, 6, 0.02f);
                    refreshRescueSlot?.Invoke();
                });
            };
            bool quickOk = Store.Sellable(Iap.Coins[0].id);
            loseCoinTxt = BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(20f * k, 0f), out loseCoinRt, showPlus: quickOk, onPlus: quickOk ? openQuickCoins : null, k: k);

            // Stage container (card + optional separate IAP offer banner below, hidden together by HoldToSee)
            var loseStage = UI.Node("loseStage", col);
            UI.Place(loseStage, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(414f * k, 520f * k));
            var stageVlg = loseStage.gameObject.AddComponent<VerticalLayoutGroup>();
            stageVlg.spacing = (shortScr ? 8f : 18f) * k;
            stageVlg.childAlignment = TextAnchor.UpperCenter;
            stageVlg.childControlWidth = false;
            stageVlg.childControlHeight = true;
            stageVlg.childForceExpandWidth = false;
            stageVlg.childForceExpandHeight = false;
            var stageCsf = loseStage.gameObject.AddComponent<ContentSizeFitter>();
            stageCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            stageCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Main K1 deep-blue gold-rimmed card (visible width 388*k = 88.2% of screen width + 8*k shadow pad)
            var card = UI.Img("card", loseStage, "ui-k-card-blue");
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            loseCardRt = card.rectTransform;
            float cardW = 396f * k;
            card.rectTransform.sizeDelta = new Vector2(cardW, 400f * k);
            var cardLe = card.gameObject.AddComponent<LayoutElement>();
            cardLe.minWidth = cardLe.preferredWidth = cardW;

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(20f * k), Mathf.RoundToInt(20f * k), Mathf.RoundToInt(74f * k), Mathf.RoundToInt(38f * k));
            vlg.spacing = 20f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Gently Arched K1 Header Plaque: RED only for OOPS!, BLUE for Continue? / Step 2 (visible 412x98*k)
            bool close = !isOops && Config.PASS - pct <= 0.10f;
            string step2Title = isOops ? "Oops!" : !string.IsNullOrEmpty(reason) ? reason : close ? "So Close!" : "Not Quite!";
            var headerBand = UI.Img("ribbon", card.transform, isOops ? "ui-k-header-red" : "ui-k-header-blue");
            headerBand.type = UnityEngine.UI.Image.Type.Simple;
            headerBand.raycastTarget = false;
            headerBand.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(headerBand.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));

            int hdrFs = Mathf.Max(26, Mathf.RoundToInt(46f * k));
            var ribTxt = UI.CardTxt("t", headerBand.transform, step2Title, hdrFs, Color.white, TextAnchor.MiddleCenter, isOops ? C.Hex("#6B0C0C") : C.Hex("#0A2358"), 4.2f * k, 2.2f * k);
            ribTxt.resizeTextForBestFit = true; ribTxt.resizeTextMinSize = 24; ribTxt.resizeTextMaxSize = hdrFs;
            UI.Stretch(ribTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            // Top-right corner button (name "loseClose" preserved for App.cs Android Back & u256.cs):
            // Step 1 ("Continue?"): circular red/gold X (steps back to Step 2)
            // Step 2 / OOPS ("Oops!", "So Close!", "Not Quite!"): gold-rimmed blue Home button with white house icon matching Cleared! (U-311(3))
            var closeXBg = UI.Img("loseClose", card.transform, "ui-k-btn-x");
            closeXBg.type = UnityEngine.UI.Image.Type.Simple; closeXBg.preserveAspect = true;
            closeXBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeXBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1f, 1f));
            var closeXBtn = closeXBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeXBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeXBtn.gameObject.AddComponent<UIPressSpring>();
            var closeHomeIc = UI.Img("ic", closeXBg.transform, "ui-ic-white-home");
            closeHomeIc.type = UnityEngine.UI.Image.Type.Simple; closeHomeIc.preserveAspect = true; closeHomeIc.raycastTarget = false;
            UI.Place(closeHomeIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f * k), new Vector2(36f * k, 36f * k));
            var closeHomeSh = closeHomeIc.gameObject.AddComponent<Shadow>();
            closeHomeSh.effectColor = C.Hex("#0A2358");
            closeHomeSh.effectDistance = new Vector2(0f, -2f * k);
            closeHomeIc.gameObject.SetActive(false);
            Action<bool> syncCloseCorner = goesHome =>
            {
                if (closeXBg == null) return;
                closeXBg.sprite = UI.S(goesHome ? "ui-k-home-gear-frame" : "ui-k-btn-x");
                if (goesHome)
                    UI.Place(closeXBg.rectTransform, new Vector2(1f, 1f), new Vector2(10f * k, 50f * k), new Vector2(73f * k, 80f * k), new Vector2(1f, 1f));
                else
                    UI.Place(closeXBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1f, 1f));
                if (closeHomeIc != null) closeHomeIc.gameObject.SetActive(goesHome);
            };

            // U-284(D): Sunburst Cream Well inside card — align ray center to hero artwork center (OOPS +38*k, Continue +23*k)
            var well = BuildK0Well(card.transform, out var wellContent, raysOffsetY: isOops ? 38f * k : 23f * k, withRays: true, k: k);
            var wellRaysRt = well.transform.Find("wellClip/wellRays") as RectTransform;
            var wellLe = well.gameObject.AddComponent<LayoutElement>();
            wellLe.preferredHeight = 224f * k;

            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(0, 0, Mathf.RoundToInt(4f * k), Mathf.RoundToInt(8f * k));
            wVlg.spacing = 4f * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            int addTnt = Economy.RescueTnt(levelN);
            int targetInt = UI.PctInt(pct);
            int goalInt = Mathf.RoundToInt(Config.PASS * 100);
            int shortPct = goalInt - targetInt;
            bool isNearShort = shortPct > 0 && shortPct <= 15;
            // U-269: near-loss (>=70%, non-OOPS) with no whole building >=50% up -> replace coaching ftip & mark 1-3 heaviest standing remnants on Hold to See
            bool isNearRemnant = !isOops && string.IsNullOrEmpty(standLine) && targetInt >= 70;
            List<Bounds> remnantBoxes = isNearRemnant ? FindTopStandingPartClusters(3) : null;
            // U-322(b): shorten standing-building line to <= 4 words and show strictly ONE line in Step 1 (no duplicate % + standing sentences)
            string shortStand = string.IsNullOrEmpty(standLine) ? null
                : standLine.Replace(" buildings are still standing.", " buildings still up!")
                           .Replace("One building is still standing.", "1 building still up!")
                           .Replace("The building is still standing.", "Building still up!");
            // U-274 UX (1) + U-322(b): Near-win -> "Only N% to go!"; far loss -> standing buildings if any, else compact "N% of 85% goal"
            string progressRich = isNearShort
                ? "Only <color=#E02A22>" + shortPct + "%</color> to go!"
                : !string.IsNullOrEmpty(shortStand)
                    ? shortStand
                    : targetInt + "% of <color=#E02A22>" + goalInt + "%</color> goal";

            RectTransform tntHeroWrap = null;
            UnityEngine.UI.Image tntArtRef = null;
            UnityEngine.UI.Text bigPlusRef = null;
            RectTransform step2MeterWrap = null;
            UnityEngine.UI.Text mainHeadRef = null;
            LayoutElement mainHeadLe = null;
            GameObject step1StandGo = null;

            if (isOops)
            {
                // U-373: Pixel-accurate optical vertical & horizontal centering inside the cream well for EVERY Oops! building art (L15 tall school, L19 flat helipad, generic card-keep)
                wellLe.preferredHeight = 258f * k;
                UI.Stretch(wellContent, 10f * k, 10f * k, 10f * k, 10f * k); // Symmetric top/bottom so wellContent center == visible cream interior center
                wVlg.enabled = false;

                string keepSpr = KeepCrackedSpriteForLevel(levelN);
                GetOopsArtMetrics(keepSpr, out float drawSzK, out float visHFrac, out float yBiasFrac, out float xBiasFrac);
                float artSz = drawSzK * k;
                float visArtH = artSz * visHFrac;

                int oopsFs = Mathf.Max(20, Mathf.RoundToInt(29f * k));
                float txtScale = oopsFs / 29f;
                float visGap = 15f * k;
                float visTxtH = 60.67f * txtScale;
                float txtOpticalLift = 3.67f * txtScale;
                float totalVisH = visArtH + visGap + visTxtH;
                float artVisCenterY = totalVisH * 0.5f - visArtH * 0.5f;
                float txtVisCenterY = -totalVisH * 0.5f + visTxtH * 0.5f;

                var keepWrap = UI.Node("oopsHero", wellContent);
                UI.Place(keepWrap, new Vector2(0.5f, 0.5f), new Vector2(0f, artVisCenterY), new Vector2(artSz, artSz));
                var keepArt = UI.Img("keepArt", keepWrap, keepSpr);
                keepArt.type = UnityEngine.UI.Image.Type.Simple; keepArt.preserveAspect = true; keepArt.raycastTarget = false;
                UI.Place(keepArt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(xBiasFrac * artSz, yBiasFrac * artSz), new Vector2(artSz, artSz));

                var headTxt = UI.CardTxt("oopsHead", wellContent, "You hit the <color=#1C6FE0>blue\nbuilding!</color>", oopsFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
                headTxt.lineSpacing = 1.04f;
                UI.Place(headTxt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, txtVisCenterY + txtOpticalLift), new Vector2(336f * k, 68f * txtScale));

                if (wellRaysRt != null) wellRaysRt.anchoredPosition = new Vector2(0f, artVisCenterY);
            }
            else
            {
                // Step 1 hero: Big TNT bundle + "+3" (matching K1/cont.png: img 160px, +3 92px; F014: always use fused red ic-tnt3 bundle)
                tntHeroWrap = UI.Node("tntHero", wellContent);
                var tntLe = tntHeroWrap.gameObject.AddComponent<LayoutElement>();
                tntLe.preferredHeight = 152f * k;
                // F129: optically center [ic-tnt3] + "+3" cluster inside cream well (old -56/+72*k sat +30.3 px @1080 right across 1320 & 1080)
                tntArtRef = UI.Img("tntArt", tntHeroWrap, "ic-tnt3");
                tntArtRef.type = UnityEngine.UI.Image.Type.Simple; tntArtRef.preserveAspect = true; tntArtRef.raycastTarget = false;
                UI.Place(tntArtRef.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-67.5f * k, 2f * k), new Vector2(160f * k, 160f * k));
                bigPlusRef = UI.CardTxt("bigPlus", tntHeroWrap, "+" + addTnt, Mathf.RoundToInt(92f * k), Color.white, TextAnchor.MiddleCenter, C.Hex("#A81A12"), 6.6f * k, 3.2f * k);
                UI.Place(bigPlusRef.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(56.5f * k, -4f * k), new Vector2(150f * k, 110f * k));

                // Step 2 progress bar (hidden in Step 1, shown in Step 2; U-278(5) + F016: clipped rounded fill so low % < 15% never collapses into a detached dot)
                step2MeterWrap = UI.Node("meterWrap", wellContent);
                step2MeterWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f * k;
                var track = UI.Img("track", step2MeterWrap, "ui-k-bar-track");
                track.raycastTarget = false;
                UI.Place(track.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(314f * k, 40f * k));
                var fillInner = UI.Node("fillInner", track.transform);
                UI.Stretch(fillInner, 4f * k, 4f * k, 4f * k, 4f * k);
                var fillMask = UI.Node("fillMask", fillInner);
                fillMask.gameObject.AddComponent<RectMask2D>();
                fillMask.anchorMin = new Vector2(0f, 0f);
                fillMask.anchorMax = new Vector2(Save.D.rm ? Mathf.Clamp01(pct) : 0f, 1f);
                fillMask.offsetMin = Vector2.zero;
                fillMask.offsetMax = Vector2.zero;
                var fill = UI.Img("fill", fillMask, "ui-bar-fill-white", C.Hex("#FF6B28"));
                fill.raycastTarget = false;
                var fr = fill.rectTransform;
                fr.anchorMin = new Vector2(0f, 0f);
                fr.anchorMax = new Vector2(0f, 1f);
                fr.pivot = new Vector2(0f, 0.5f);
                fr.anchoredPosition = Vector2.zero;
                float initCur = Save.D.rm ? Mathf.Clamp01(pct) : 0f;
                fr.sizeDelta = new Vector2(initCur > 0.001f ? Mathf.Max(36f * k, 306f * k * initCur) : 0f, 0f);
                var notch = UI.Img("notch", track.transform, "ui-notch-green");
                notch.type = UnityEngine.UI.Image.Type.Simple; notch.raycastTarget = false;
                notch.rectTransform.anchorMin = notch.rectTransform.anchorMax = new Vector2(Config.PASS, 0.5f);
                notch.rectTransform.sizeDelta = new Vector2(8f * k, 44f * k);
                var goalInBar = UI.CardTxt("goalIn", track.transform, goalInt + "%", Mathf.Max(16, Mathf.RoundToInt(17f * k)), C.Hex("#7DFF98"), TextAnchor.MiddleCenter, C.Hex("#091E4E"), 2.0f * k, 1.0f * k);
                goalInBar.horizontalOverflow = HorizontalWrapMode.Overflow;
                goalInBar.rectTransform.anchorMin = new Vector2(Config.PASS, 0f);
                goalInBar.rectTransform.anchorMax = new Vector2(1f, 1f);
                goalInBar.rectTransform.offsetMin = new Vector2(4f * k, 0f);
                goalInBar.rectTransform.offsetMax = new Vector2(-2f * k, 0f);
                var pctInBar = UI.CardTxt("pctIn", track.transform, (Save.D.rm ? targetInt : 0) + "%", Mathf.Max(18, Mathf.RoundToInt(22f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0B2C74"), 2.4f * k, 1.2f * k);
                pctInBar.rectTransform.anchorMin = new Vector2(0f, 0f);
                pctInBar.rectTransform.anchorMax = new Vector2(Config.PASS, 1f);
                pctInBar.rectTransform.offsetMin = new Vector2(6f * k, 0f);
                pctInBar.rectTransform.offsetMax = new Vector2(-4f * k, 0f);
                if (!Save.D.rm)
                {
                    float endPct = Mathf.Clamp01(pct);
                    bool nearWinBar = endPct >= 0.70f && endPct < Config.PASS;
                    var trackRt = track.rectTransform;
                    UI.Run(UI.Tween(0.55f, x =>
                    {
                        if (fillMask == null || fr == null || pctInBar == null) return;
                        float cur = endPct * UI.OutCubic(x);
                        fillMask.anchorMax = new Vector2(cur, 1f);
                        fr.sizeDelta = new Vector2(cur > 0.001f ? Mathf.Max(36f * k, 306f * k * cur) : 0f, 0f);
                        int shown = x >= 0.999f ? targetInt : Mathf.Min(targetInt, UI.PctInt(cur));
                        pctInBar.text = shown + "%";
                        // U-305 Batch 3: Subtle near-win bar tremble when stopping right below 85%
                        if (x >= 0.999f && nearWinBar && trackRt != null && !Save.D.rm)
                        {
                            Vector2 p0 = trackRt.anchoredPosition;
                            UI.Run(UI.Tween(Motion.NearWinShakeDur, s =>
                            {
                                if (trackRt == null) return;
                                float dx = Mathf.Sin(s * Mathf.PI * 6f) * 4.0f * k * (1f - s);
                                trackRt.anchoredPosition = s >= 0.999f ? p0 : p0 + new Vector2(dx, 0f);
                            }));
                        }
                    }));
                }

                // Main progress message (U-322(b): strictly ONE concise <=5-word line in Step 1 cream well)
                int msgFs = Mathf.Max(20, Mathf.RoundToInt(29f * k));
                var mainHead = UI.CardTxt("shortNote", wellContent, progressRich, msgFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
                mainHead.resizeTextForBestFit = true; mainHead.resizeTextMinSize = 16; mainHead.resizeTextMaxSize = msgFs;
                mainHeadLe = mainHead.gameObject.AddComponent<LayoutElement>();
                mainHeadLe.preferredHeight = 36f * k;
                mainHeadRef = mainHead;
            }

            // U-333: Step 2 ("Not Quite!") drops "N buildings still up!" — the progress bar & eye Hold-to-See button speak for themselves
            GameObject step2TipGo = null;
            if (!isOops && string.IsNullOrEmpty(shortStand) && !isNearRemnant && !string.IsNullOrEmpty(ftip))
            {
                string plainTip = PlainLoseTip(ftip);
                var tipWrap = UI.Node("tipBox", wellContent);
                var tipHlg = tipWrap.gameObject.AddComponent<HorizontalLayoutGroup>();
                tipHlg.padding = new RectOffset(Mathf.RoundToInt(8f * k), Mathf.RoundToInt(8f * k), 2, 2);
                tipHlg.childAlignment = TextAnchor.MiddleCenter;
                tipHlg.childControlWidth = true; tipHlg.childControlHeight = true;
                tipHlg.childForceExpandWidth = true; tipHlg.childForceExpandHeight = false;
                int tipFs = Mathf.Max(16, Mathf.RoundToInt(20f * k));
                var tip = UI.CardTxt("tip", tipWrap, plainTip, tipFs, C.Hex("#36528A"), TextAnchor.MiddleCenter);
                tip.horizontalOverflow = HorizontalWrapMode.Wrap;
                tip.verticalOverflow = VerticalWrapMode.Overflow;
                tip.lineSpacing = 1.08f;
                tip.gameObject.AddComponent<LayoutElement>().minHeight = 28f * k;
                step2TipGo = tipWrap.gameObject;
            }

            // Optional streak reminder inside well (Step 1 only, >= 16 pt)
            UnityEngine.UI.Text streakTxt = null;
            if (!string.IsNullOrEmpty(streakLine) && !isOops && canRescue)
            {
                int skFs = Mathf.Max(16, Mathf.RoundToInt(18f * k));
                streakTxt = UI.CardTxt("streakKeep", wellContent, streakLine, skFs, C.Hex("#C44A06"), TextAnchor.MiddleCenter);
                streakTxt.resizeTextForBestFit = true; streakTxt.resizeTextMinSize = 16; streakTxt.resizeTextMaxSize = skFs;
                streakTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f * k;
            }

            // Step 1 ("Continue?") vs Step 2 ("Try Again") logic (unchanged conditions!)
            string[] activeOfferIds = Store.SellableOnly(rescuePackIds != null ? rescuePackIds : new[] { Iap.FailOffer.id });
            int rescueSeq0 = Store.RescueDeliverySeq;
            Func<bool> rescueOfferHidden = () =>
            {
                if (Store.RescueDeliverySeq != rescueSeq0) return true;
                if (Store.IsWaiting(Iap.FailOffer.id)) return true;
                for (int i = 0; i < activeOfferIds.Length; i++) if (Store.IsWaiting(activeOfferIds[i])) return true;
                return false;
            };
            bool hasInitialStep1 = !isOops && canRescue && (Save.D.coins >= Economy.RescueCost || CoinPackFor(Economy.RescueCost - Save.D.coins) != null || (levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable()) || (Store.CanSell && activeOfferIds.Length > 0 && !rescueOfferHidden()));
            inStep2 = !hasInitialStep1;

            // Step 1 button slot inside card
            var rbWrap = UI.Node("rescueWrap", card.transform);
            var rbWrapLe = rbWrap.gameObject.AddComponent<LayoutElement>();
            rbWrapLe.preferredHeight = 114f * k;

            // Step 2 / OOPS button group inside card
            var step2Group = UI.Node("step2Group", card.transform);
            var s2Vlg = step2Group.gameObject.AddComponent<VerticalLayoutGroup>();
            s2Vlg.spacing = 12f * k;
            s2Vlg.childAlignment = TextAnchor.UpperCenter;
            s2Vlg.childControlWidth = false;
            s2Vlg.childControlHeight = true;
            s2Vlg.childForceExpandWidth = false;
            s2Vlg.childForceExpandHeight = false;

            // Separate K1 Rescue Offer Banner BELOW the card in Step 1 (visible 404*k wide = 91.8% of screen width; U-321(1) swipeable carousel with ~16 pt peek)
            var offerBanner = UI.Img("offerBanner", loseStage, "ui-k-offer-frame");
            ApplyK1Slice(offerBanner, k);
            offerBanner.gameObject.AddComponent<RectMask2D>();
            float offerW = 414f * k;
            float offerH = (shortScr ? 202f : 224f) * k;
            offerBanner.rectTransform.sizeDelta = new Vector2(offerW, offerH);
            var offerBannerLe = offerBanner.gameObject.AddComponent<LayoutElement>();
            offerBannerLe.minWidth = offerBannerLe.preferredWidth = offerW;
            offerBannerLe.preferredHeight = offerH;

            var offerPager = UI.Node("offerPager", loseStage);
            offerPager.sizeDelta = new Vector2(offerW, 32f * k);
            var offerPagerLe = offerPager.gameObject.AddComponent<LayoutElement>();
            offerPagerLe.minWidth = offerPagerLe.preferredWidth = offerW;
            offerPagerLe.preferredHeight = 32f * k;
            offerPager.gameObject.SetActive(false);
            int offerPage = 0;

            bool streakWarned = false;
            GameObject holdGo = null;
            Action<Action> streakGate = go =>
            {
                if (!inStep2 && streakN > 0 && !streakWarned && !isOops && canRescue && r != null)
                {
                    streakWarned = true;
                    // U-288(1): same path as the Continue card's green Play On when the wallet covers it (playOnTap's afford branch)
                    Action streakPlayOn = onRescue == null ? (Action)null : () =>
                    {
                        if (r == null) return;
                        if (Hud.I != null) Hud.I.Hide(false);
                        onRescue.Invoke();
                    };
                    StreakWarn(r, streakN, go, loseStage != null ? loseStage.gameObject : null, holdGo, streakPlayOn);
                    return;
                }
                go();
            };
            Action declineStep = () =>
            {
                inStep2 = true;
                step2PlayOn = false;
                lastWalletCoins = Save.D.coins;
                onDecline?.Invoke();
                refreshRescueSlot?.Invoke();
            };

            bool showOopsNetSlot = isOops && levelN >= 19 && Boosters.Unlocked("net");
            bool rvRescueBusy = false;
            bool lifeLossAnimShown = false;
            var shownOfferIds = new HashSet<string>();
            float stageTargetScale = 1f;

            // K1 primary button exact dimensions (visible gold-to-gold 324x98*k = 73.6% x 22.3% of screen width)
            float priBtnW = 342f * k;
            float priBtnH = 118f * k;

            refreshRescueSlot = () =>
            {
                if (rbWrap == null || offerBanner == null) return;
                for (int i = rbWrap.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(rbWrap.GetChild(i).gameObject);
                for (int i = offerBanner.transform.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(offerBanner.transform.GetChild(i).gameObject);
                for (int i = offerPager.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(offerPager.GetChild(i).gameObject);

                bool afford = Save.D.coins >= Economy.RescueCost;
                bool playOnOk = afford || CoinPackFor(Economy.RescueCost - Save.D.coins) != null;
                bool showFreeRv = levelN >= MockAds.RewardedFromLevel && MockAds.RewardedAvailable();
                bool showOffer = Store.CanSell && activeOfferIds.Length > 0 && !rescueOfferHidden();
                bool canShowStep1 = !inStep2 && !isOops && canRescue && (playOnOk || showFreeRv || showOffer);
                if (!canShowStep1) inStep2 = true;
                bool showStep2PlayOn = inStep2 && step2PlayOn && !isOops && canRescue && afford;

                bool showOfferNow = !inStep2 && showOffer;
                rbWrap.gameObject.SetActive(!inStep2 || showStep2PlayOn);
                offerBanner.gameObject.SetActive(showOfferNow);
                offerPager.gameObject.SetActive(showOfferNow && activeOfferIds.Length > 1);
                if (streakTxt != null) streakTxt.gameObject.SetActive(!inStep2);
                step2Group.gameObject.SetActive(inStep2);
                ribTxt.text = inStep2 ? step2Title : "Continue?";
                syncCloseCorner(isOops || inStep2);
                // U-320(4): brief <= 0.55s "-1" heart loss cue when entering final Lose step on L20+ (respects Reduce Motion; purely visual)
                if (inStep2 && !lifeLossAnimShown && Lives.Active(Save.D.level))
                {
                    lifeLossAnimShown = true;
                    SpawnLifeLossCue(col, k);
                }

                if (!isOops)
                {
                    if (tntHeroWrap != null) tntHeroWrap.gameObject.SetActive(!inStep2);
                    if (step2MeterWrap != null) step2MeterWrap.gameObject.SetActive(inStep2);
                    if (step1StandGo != null) step1StandGo.SetActive(!inStep2);
                    if (step2TipGo != null) step2TipGo.SetActive(inStep2);

                    bool compactStack = showOfferNow && showFreeRv;
                    stageVlg.spacing = (shortScr ? 6f : (compactStack ? 10f : 14f)) * k;
                    int padTop = Mathf.RoundToInt((shortScr && showOfferNow ? (compactStack ? 46f : 50f) : (compactStack ? 60f : 68f)) * k);
                    // U-284(3) + U-299(3): Keep >= 8 pt breathing room while preventing stage scale from dropping below 0.88 on 1080x1920
                    int padBot = Mathf.RoundToInt((shortScr && showOfferNow ? 22f : (compactStack ? 28f : 34f)) * k);
                    vlg.padding = new RectOffset(Mathf.RoundToInt(26f * k), Mathf.RoundToInt(26f * k), padTop, padBot);
                    vlg.spacing = (shortScr && showOfferNow ? (compactStack ? 6f : 10f) : (compactStack ? 10f : 16f)) * k;
                    // U-284(2)&(6) + U-299(3): Clean icon/count/"This level" separation while keeping Continue+Offer scale >= 0.88
                    float curOfferH = (shortScr ? (compactStack ? 186f : 196f) : (compactStack ? 214f : 226f)) * k;
                    offerBanner.rectTransform.sizeDelta = new Vector2(offerW, curOfferH);
                    offerBannerLe.preferredHeight = curOfferH;
                    offerPagerLe.preferredHeight = (shortScr ? 26f : 32f) * k;
                    // U-322(b): Step 2 ("Not Quite!") shows strictly ONE line below the progress bar (tipBox wins over duplicate mainHead)
                    bool showMainHead = !inStep2 || (isNearShort && step2TipGo == null);
                    if (!inStep2)
                    {
                        float whBase = compactStack ? (shortScr ? 132f : 166f) : (showOfferNow ? (shortScr ? 152f : 200f) : 228f);
                        float wh = whBase * k;
                        if (step1StandGo != null) wh += (shortScr && showOfferNow ? 26f : 34f) * k;
                        if (streakTxt != null) wh += (shortScr && showOfferNow ? 22f : 26f) * k;
                        wellLe.preferredHeight = wh;
                        float heroH = (compactStack ? (shortScr ? 84f : 120f) : (showOfferNow ? (shortScr ? 100f : 140f) : 156f)) * k;
                        if (tntHeroWrap != null && tntHeroWrap.GetComponent<LayoutElement>() is LayoutElement tle)
                            tle.preferredHeight = heroH;
                        if (tntArtRef != null)
                        {
                            float artSz = Mathf.Min(160f * k, heroH * 1.06f);
                            UI.Place(tntArtRef.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-67.5f * k, 2f * k), new Vector2(artSz, artSz));
                        }
                        if (bigPlusRef != null)
                            bigPlusRef.fontSize = Mathf.Max(50, Mathf.RoundToInt((shortScr && showOfferNow ? (compactStack ? 64f : 76f) : 92f) * k));
                        if (wellRaysRt != null)
                        {
                            float subRowsH = 36f * k + 4f * k + (step1StandGo != null ? 30f * k : 0f) + (streakTxt != null ? 28f * k : 0f);
                            wellRaysRt.anchoredPosition = new Vector2(0f, subRowsH * 0.5f + 2f * k);
                        }
                    }
                    else
                    {
                        wellLe.preferredHeight = (showMainHead
                            ? (step2TipGo != null ? 176f : 132f)
                            : (step2TipGo != null ? 136f : 96f)) * k;
                        if (wellRaysRt != null) wellRaysRt.anchoredPosition = Vector2.zero;
                    }

                    if (mainHeadRef != null)
                    {
                        // U-278(5): In Step 2 ("Not Quite!"), the bar already shows "42%" and "85%" beside the green tick — drop the duplicate "42% down. Need 85%." line.
                        mainHeadRef.gameObject.SetActive(showMainHead);
                        if (showMainHead)
                        {
                            // F119: U-333 dropped the standing-building line in Step 2, so "Only N% to go!" is the sole caption in So Close! — keep crisp navy weight instead of stale muted 19*k grey
                            int mFs = Mathf.Max(18, Mathf.RoundToInt((inStep2 ? 27f : 29f) * k));
                            mainHeadRef.fontSize = mFs;
                            mainHeadRef.resizeTextMinSize = 16;
                            mainHeadRef.resizeTextMaxSize = mFs;
                            mainHeadRef.color = C.Hex("#17357D");
                            if (mainHeadLe != null) mainHeadLe.preferredHeight = (inStep2 ? 34f : 36f) * k;
                        }
                    }
                }

                if (inStep2 && !showStep2PlayOn) { lc.rescue = null; goto FitStage; }

                Action<float, float, float, string, Color> buildFreeRvBtn = (yTop, width, height, spriteName, olCol) =>
                {
                    var rvBtn = UI.Btn("rescueRv", rbWrap, spriteName, null, 0, () =>
                    {
                        if (rvRescueBusy) return;
                        rvRescueBusy = true;
                        MockAds.ShowRewarded("lose_tnt", "+" + addTnt + " TNT Free Rescue", ok =>
                        {
                            rvRescueBusy = false;
                            if (r == null) return;
                            if (!ok) { UI.Toast("Finish video for +" + addTnt + " TNT"); return; }
                            if (onRescueAd != null)
                            {
                                if (Hud.I != null) Hud.I.Hide(false);
                                onRescueAd.Invoke();
                            }
                            else if (onRescue != null)
                            {
                                Save.D.coins += Economy.RescueCost;
                                Save.Write();
                                if (Hud.I != null) Hud.I.Hide(false);
                                onRescue.Invoke();
                            }
                        });
                    });
                    if (rvBtn.targetGraphic is UnityEngine.UI.Image rvIm) ApplyK1Slice(rvIm, k, height < 90f * k ? 1.38f : 1f);
                    UI.Place((RectTransform)rvBtn.transform, new Vector2(0.5f, 1f), new Vector2(0f, yTop), new Vector2(width, height), new Vector2(0.5f, 1f));
                    bool tallRv = height >= 90f * k;
                    var rvRow = UI.Node("row", rvBtn.transform);
                    // F122 (R5-S8): -1.7*k optical shift compensates ui-ic-white-play 11.5% transparent left pad (dcx +4.09/+3.27->~0px@1080)
                    UI.Stretch(rvRow, 34.3f * k, (tallRv ? 22f : 17f) * k, 37.7f * k, (tallRv ? 14f : 10f) * k);
                    var rvH = rvRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                    // F101: uniform 8*k spacing without redundant rvSp spacer so ▶ + TNT + "Free +3" sits evenly like "Play On 900"
                    rvH.spacing = 8f * k; rvH.childAlignment = TextAnchor.MiddleCenter;
                    rvH.childControlWidth = true; rvH.childControlHeight = false;
                    rvH.childForceExpandWidth = false; rvH.childForceExpandHeight = false;
                    // U-282 (UX 01/01 00:4x b + 03:4x d + UX 31/12 18:4x #4): unified 26-28pt movie icon
                    float playSz = Mathf.Clamp(39f * k, 38f, 39.5f);   // 96x96 movie rect (69.8% vis H) -> 26.5-27.6pt visible height
                    var pIc = UI.Img("play", rvRow, "ui-ic-white-play"); pIc.type = UnityEngine.UI.Image.Type.Simple; pIc.preserveAspect = true; pIc.raycastTarget = false;
                    var pLe = pIc.gameObject.AddComponent<LayoutElement>(); pLe.preferredWidth = playSz; pLe.preferredHeight = playSz;
                    var pOl = pIc.gameObject.AddComponent<CartoonOutline>(); pOl.outlineColor = olCol; pOl.thickness = 1.6f * k; pOl.shadowDrop = 1.0f * k;
                    var ti2 = UI.Img("ti", rvRow, "ic-tnt3"); ti2.type = UnityEngine.UI.Image.Type.Simple; ti2.preserveAspect = true; ti2.raycastTarget = false;
                    var ti2Le = ti2.gameObject.AddComponent<LayoutElement>(); ti2Le.preferredWidth = 31f * k; ti2Le.preferredHeight = 31f * k;
                    int rvFs = Mathf.Max(18, Mathf.RoundToInt((height < 90f * k ? 25f : 34f) * k));
                    // U-333: TNT icon sits beside text so drop redundant "TNT" word -> "Free +3"
                    var rTxt = UI.CardTxt("t", rvRow, "Free +" + addTnt, rvFs, Color.white, TextAnchor.MiddleCenter, olCol, 2.8f * k, 1.4f * k);
                    rTxt.resizeTextForBestFit = true; rTxt.resizeTextMinSize = 18; rTxt.resizeTextMaxSize = rvFs;
                    rTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    rTxt.rectTransform.sizeDelta = new Vector2(180f * k, 36f * k);
                };

                Action playOnTap = () =>
                {
                    if (r == null) return;
                    if (Save.D.coins >= Economy.RescueCost)
                    {
                        if (Hud.I != null) Hud.I.Hide(false);
                        onRescue?.Invoke();
                        return;
                    }
                    var p = CoinPackFor(Economy.RescueCost - Save.D.coins);
                    if (p == null) { refreshRescueSlot?.Invoke(); return; }
                    BuyInline(r, p.id, p.name, "+" + p.coins.ToString("N0") + " Coins (enough for +" + addTnt + " TNT Rescue!)", () =>
                    {
                        if (r == null) return;
                        noteWalletChange();
                        UI.Toast("+" + p.coins.ToString("N0") + " Coins added");
                        FlyCoinsDelta(r, loseCardRt ?? top, loseCoinRt, p.coins, addLoseCoins, 6, 0.02f);
                        refreshRescueSlot?.Invoke();
                    });
                };

                // U-288(2) + U-299(3): short of coins AND a rewarded ad ready (step 1 only) -> "Free +N TNT" on top,
                // smaller blue "Play On [coin] 900" with "Need N more" merged right inside the 900 button face (0 extra stack height).
                float btnHNow = (shortScr && showOfferNow && !inStep2) ? 100f * k : priBtnH;
                bool rvFirst = playOnOk && !afford && showFreeRv && !inStep2;
                if (rvFirst)
                {
                    // U-333: drop redundant "Need N" line (red 900 already communicates shortfall); keep secondary Play On vertically centered
                    float smallW = 316f * k, smallH = (shortScr && showOfferNow ? 74f : 80f) * k, gapR = 4f * k;
                    rbWrapLe.preferredHeight = btnHNow + gapR + smallH;
                    buildFreeRvBtn(0f, priBtnW, btnHNow, "ui-k-btn-green", C.Hex("#0F5A06"));
                    var rbS = UI.Btn("rescue", rbWrap, "ui-k-btn-blue", null, 0, () => playOnTap());
                    if (rbS.targetGraphic is UnityEngine.UI.Image rbSIm) ApplyK1Slice(rbSIm, k, 1.38f);
                    UI.Place((RectTransform)rbS.transform, new Vector2(0.5f, 1f), new Vector2(0f, -(btnHNow + gapR)), new Vector2(smallW, smallH), new Vector2(0.5f, 1f));
                    var rowS = UI.Node("row", rbS.transform);
                    UI.Stretch(rowS, 34f * k, 18f * k, 34f * k, 11f * k);
                    var hlgS = rowS.gameObject.AddComponent<HorizontalLayoutGroup>();
                    hlgS.spacing = 6f * k; hlgS.childAlignment = TextAnchor.MiddleCenter;
                    hlgS.childControlWidth = true; hlgS.childControlHeight = false;
                    hlgS.childForceExpandWidth = false; hlgS.childForceExpandHeight = false;
                    int sFs = Mathf.Max(18, Mathf.RoundToInt(27f * k));
                    var s1 = UI.CardTxt("t1", rowS, "Play On", sFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.6f * k, 1.2f * k);
                    s1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    s1.rectTransform.sizeDelta = new Vector2(92f * k, 32f * k);
                    float sCoin = 32f * k;
                    var sc = UI.Img("c", rowS, "ic-coin-gold"); sc.type = UnityEngine.UI.Image.Type.Simple; sc.preserveAspect = true; sc.raycastTarget = false;
                    var scLe = sc.gameObject.AddComponent<LayoutElement>(); scLe.preferredWidth = sCoin; scLe.preferredHeight = sCoin;
                    var s2 = UI.CardTxt("t2", rowS, Economy.RescueCost.ToString("N0"), sFs, C.Hex("#FF4A4A"), TextAnchor.MiddleCenter, C.Hex("#640808"), 2.6f * k, 1.2f * k);
                    s2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    s2.rectTransform.sizeDelta = new Vector2(52f * k, 32f * k);
                    lc.rescue = null;
                }
                // U-279 + U-278(2) + U-333: Primary green "Play On [coin] 900" (red 900 signals shortfall; no redundant "Need N" line)
                else if (playOnOk)
                {
                    int shortfall = Mathf.Max(0, Economy.RescueCost - Save.D.coins);
                    bool shortCoins = !afford && shortfall > 0;
                    float rvBtnH = (shortScr && showOfferNow ? 64f : 74f) * k;
                    float rvH = (showFreeRv && !inStep2) ? rvBtnH + 2f * k : 0f;
                    rbWrapLe.preferredHeight = btnHNow + (rvH > 0f ? rvH + 6f * k : 0f);
                    var rb = UI.Btn("rescue", rbWrap, "ui-k-btn-green", null, 0, () => playOnTap());
                    if (rb.targetGraphic is UnityEngine.UI.Image rbIm) ApplyK1Slice(rbIm, k, btnHNow < 110f * k ? 1.15f : 1f);
                    UI.Place((RectTransform)rb.transform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(priBtnW, btnHNow), new Vector2(0.5f, 1f));
                    UISheenSweep.Attach(rb.transform, 10f * k, 44f * k, 180f * k);

                    var row = UI.Node("row", rb.transform);
                    UI.Stretch(row, 42f * k, 22f * k, 42f * k, 14f * k);
                    var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                    // F103 (LEAD-2): keep >= 12% horizontal side padding inside Play On 900 button while staying dead-centered
                    hlg.spacing = 7f * k; hlg.childAlignment = TextAnchor.MiddleCenter;
                    hlg.childControlWidth = true; hlg.childControlHeight = false;
                    hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                    int btnFs = Mathf.Max(22, Mathf.RoundToInt((shortScr ? 32f : 35f) * k));
                    var t1 = UI.CardTxt("t1", row, "Play On", btnFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.4f * k, 1.5f * k);
                    t1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    t1.rectTransform.sizeDelta = new Vector2(114f * k, 42f * k);
                    float coinSz = (shortScr ? 38f : 42f) * k;
                    var ci = UI.Img("c", row, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                    var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = coinSz; ciLe.preferredHeight = coinSz;
                    var t2 = UI.CardTxt("t2", row, Economy.RescueCost.ToString("N0"), btnFs, shortCoins ? C.Hex("#FF4A4A") : Color.white, TextAnchor.MiddleCenter, shortCoins ? C.Hex("#640808") : C.Hex("#0F5A06"), 3.4f * k, 1.5f * k);
                    t2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    t2.rectTransform.sizeDelta = new Vector2(60f * k, 42f * k);
                    lc.rescue = afford ? rb : null;

                    if (showFreeRv && !inStep2)
                        buildFreeRvBtn(-(btnHNow + 4f * k), 308f * k, rvBtnH, "ui-k-btn-blue", C.Hex("#0A3A80"));
                }
                else if (showFreeRv)
                {
                    rbWrapLe.preferredHeight = btnHNow;
                    buildFreeRvBtn(0f, priBtnW, btnHNow, "ui-k-btn-green", C.Hex("#0F5A06"));
                    lc.rescue = null;
                }
                else
                {
                    rbWrapLe.preferredHeight = 76f * k;
                    lc.rescue = null;
                    var noBtn = UI.Btn("rescueNo", rbWrap, "ui-k-btn-blue", null, 0, () => streakGate(declineStep));
                    if (noBtn.targetGraphic is UnityEngine.UI.Image noIm) ApplyK1Slice(noIm, k, 1.38f);
                    UI.Place((RectTransform)noBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(268f * k, 74f * k));
                    var noTxt = UI.CardTxt("t", noBtn.transform, "No Thanks", Mathf.Max(18, Mathf.RoundToInt(25f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.4f * k);
                    UI.Stretch(noTxt.rectTransform, 34f * k, 17f * k, 34f * k, 11f * k);
                }

                // Separate K1 Rescue Offer Strip below the card (exact K1/cont.png: 404*k wide, skyline bar, green price CTA; U-321(1) horizontal swipe carousel + ~16 pt next-pack peek)
                if (showOfferNow)
                {
                    offerPage = Mathf.Clamp(offerPage, 0, activeOfferIds.Length - 1);
                    bool multiOffer = activeOfferIds.Length > 1;
                    float curOffH = offerBannerLe.preferredHeight;
                    float cardW = multiOffer ? (offerW - 22f * k) : offerW;   // ~14 pt peek of neighbor pack on right (p0) / left (last)
                    float cardGap = 8f * k;
                    float cardPitch = cardW + cardGap;
                    float totalTrackW = multiOffer ? (cardW * activeOfferIds.Length + cardGap * (activeOfferIds.Length - 1)) : offerW;
                    float pageStep = multiOffer ? (totalTrackW - offerW) / (activeOfferIds.Length - 1) : offerW;

                    offerBanner.color = multiOffer ? new Color(0f, 0f, 0f, 0f) : Color.white;
                    offerBanner.raycastTarget = true;

                    var trackRt = multiOffer ? UI.Node("offerTrack", offerBanner.transform) : null;
                    if (trackRt != null)
                    {
                        trackRt.anchorMin = new Vector2(0f, 0.5f);
                        trackRt.anchorMax = new Vector2(0f, 0.5f);
                        trackRt.pivot = new Vector2(0f, 0.5f);
                        trackRt.sizeDelta = new Vector2(totalTrackW, curOffH);
                        trackRt.anchoredPosition = new Vector2(-offerPage * pageStep, 0f);
                    }

                    var pageBuyBtns = new UnityEngine.UI.Button[activeOfferIds.Length];
                    var pageDotImgs = new List<UnityEngine.UI.Image>();
                    var pageDotLes = new List<LayoutElement>();

                    Action<int> recordOfferShown = pg =>
                    {
                        int idx = Mathf.Clamp(pg, 0, activeOfferIds.Length - 1);
                        var foShown = Iap.Get(activeOfferIds[idx]) ?? Iap.FailOffer;
                        if (shownOfferIds.Add(foShown.id))
                        {
                            Economy.TrackOfferView(foShown.id, "lose", levelN);
                            if (Services.Analytics != null) Services.Analytics.Event("offer_show", new Dictionary<string, object> { { "id", foShown.id }, { "trigger", "lose" }, { "level", levelN }, { "slot", LevelData.SlotAt(levelN) }, { "pct", pct } });
                        }
                    };
                    recordOfferShown(offerPage);

                    Action<int> syncPagerDots = pg =>
                    {
                        offerPage = Mathf.Clamp(pg, 0, activeOfferIds.Length - 1);
                        recordOfferShown(offerPage);
                        for (int pi = 0; pi < pageDotImgs.Count; pi++)
                        {
                            bool act = pi == offerPage;
                            if (pageDotImgs[pi] != null) pageDotImgs[pi].color = act ? C.Hex("#FFD84D") : new Color(1f, 1f, 1f, 0.42f);
                            if (pi < pageDotLes.Count && pageDotLes[pi] != null)
                            {
                                float dSz = (act ? 9f : 7f) * k;
                                pageDotLes[pi].preferredWidth = dSz; pageDotLes[pi].preferredHeight = dSz;
                            }
                        }
                        for (int pi = 0; pi < pageBuyBtns.Length; pi++)
                        {
                            if (pageBuyBtns[pi] != null) pageBuyBtns[pi].gameObject.name = pi == offerPage ? "rescueOffer" : ("rescueOffer_" + pi);
                        }
                        if (offerPage >= 0 && offerPage < pageBuyBtns.Length && pageBuyBtns[offerPage] != null)
                            lc.rescue = pageBuyBtns[offerPage];
                    };

                    for (int pg = 0; pg < activeOfferIds.Length; pg++)
                    {
                        int pgIdx = pg;
                        var fo = Iap.Get(activeOfferIds[pgIdx]) ?? Iap.FailOffer;
                        string foItems = Iap.ItemsLine(fo, 40);
                        string rewSummary = "+" + addTnt + " TNT for this level!" + (foItems.Length > 0 ? " " + foItems : "");
                        string priceStr = Store.Price(fo.id);

                        Transform cardHost;
                        if (multiOffer)
                        {
                            var cardImg = UI.Img("offerCard_" + pgIdx, trackRt, "ui-k-offer-frame");
                            ApplyK1Slice(cardImg, k);
                            cardImg.raycastTarget = false;
                            cardImg.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                            cardImg.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                            cardImg.rectTransform.pivot = new Vector2(0f, 0.5f);
                            cardImg.rectTransform.sizeDelta = new Vector2(cardW, curOffH);
                            cardImg.rectTransform.anchoredPosition = new Vector2(pgIdx * cardPitch, 0f);
                            cardHost = cardImg.transform;
                        }
                        else
                        {
                            cardHost = offerBanner.transform;
                        }

                        // Collect EVERY item actually granted by this pack (coins, TNT, and every unlocked booster; U-316(2): short name under every booster)
                        var packIcons = new List<string>();
                        var packVals = new List<string>();
                        var packSubs = new List<string>();
                        if (fo.coins > 0) { packIcons.Add("ic-coin-stack"); packVals.Add(fo.coins.ToString("N0")); packSubs.Add(null); }
                        // U-322(i) + Lead 01/01 16:40: drop sub-label under "+3" on Rescue Pack so icon & "+3" breathe cleanly
                        if (fo.tnt > 0) { packIcons.Add("ic-tnt3"); packVals.Add("+" + addTnt); packSubs.Add(null); }
                        foreach (var b in Boosters.All)
                        {
                            if (!Boosters.Unlocked(b.key)) continue;
                            int n = fo.boosterEach + (b.key == "wreck" ? fo.ball : 0);
                            // U-333(g): drop booster names under pack item tiles; icon + ×N speaks for itself
                            if (n > 0) { packIcons.Add(b.icon); packVals.Add("×" + n); packSubs.Add(null); }
                        }
                        int packCount = packIcons.Count;

                        var inner = UI.Node("offIn", cardHost);
                        // F095: tighten Rescue Pack inset to match Shop Booster Bundle (VI-TRI #17) so bottom blue bar hugs gold rim cleanly
                        UI.Stretch(inner, 10f * k, 17f * k, 10f * k, 11f * k);

                        // Top tiles strip (K1: 112px tall + 10px pad)
                        float barH = (shortScr ? 60f : 72f) * k;
                        var tilesRow = UI.Node("tiles", inner);
                        tilesRow.anchorMin = new Vector2(0f, 0f); tilesRow.anchorMax = new Vector2(1f, 1f);
                        tilesRow.pivot = new Vector2(0.5f, 0.5f);
                        tilesRow.offsetMin = new Vector2(0f, barH);
                        tilesRow.offsetMax = Vector2.zero;
                        var tHlg = tilesRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                        int tPad = Mathf.RoundToInt((packCount >= 5 ? 4f : 8f) * k);
                        tHlg.padding = new RectOffset(tPad, tPad, Mathf.RoundToInt(5f * k), Mathf.RoundToInt(5f * k));
                        tHlg.spacing = (packCount >= 5 ? 4f : (packCount == 4 ? 6f : 8f)) * k;
                        tHlg.childAlignment = TextAnchor.MiddleCenter;
                        tHlg.childControlWidth = true; tHlg.childControlHeight = true;
                        tHlg.childForceExpandWidth = true; tHlg.childForceExpandHeight = true;

                        // U-284(2)&(6) + U-299(3) + U-316(2): "Now" >= 13 pt on TNT tile & short booster names ("Ball"/"Net"/"Strike") on every booster tile
                        float tileZoneH = Mathf.Max(74f * k, curOffH - 36f * k - barH - 10f * k);
                        float lblZoneH = (shortScr ? 22f : 24f) * k;
                        float subLineH = 20f * k;
                        int lblFs = Mathf.Max(16, Mathf.RoundToInt((packCount >= 5 ? 18f : (packCount == 4 ? 20f : (shortScr ? 22f : 25f))) * k));
                        int subFs = Mathf.Max(14, Mathf.RoundToInt((packCount >= 5 ? 14f : 15f) * k));
                        for (int ti = 0; ti < packCount; ti++)
                        {
                            bool isTntTile = packIcons[ti] == "ic-tnt3";
                            string subStr = packSubs[ti];
                            bool hasSub = !string.IsNullOrEmpty(subStr);
                            var tile = UI.Img("tl" + ti, tilesRow, "ui-k-offer-tile");
                            ApplyK1Slice(tile, k);
                            tile.raycastTarget = false;
                            if (packCount >= 4)
                            {
                                var tle = tile.gameObject.AddComponent<LayoutElement>();
                                tle.flexibleWidth = isTntTile ? 1.28f : 1.0f;
                            }

                            float lblBot = hasSub ? (2f * k + subLineH + 1f * k) : 4f * k;
                            float bottomReserve = lblBot + lblZoneH;
                            float availIcH = Mathf.Max(28f * k, tileZoneH - bottomReserve - 4f * k);
                            float maxIcW = (packCount >= 5 ? 46f : (packCount == 4 ? 56f : 70f)) * k;
                            float iconSz = Mathf.Min(availIcH, maxIcW);

                            var ic = UI.Img("ic", tile.transform, packIcons[ti]);
                            ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                            UI.Place(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -3f * k), new Vector2(iconSz, iconSz), new Vector2(0.5f, 1f));

                            var tlLbl = UI.CardTxt("n", tile.transform, packVals[ti], lblFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#5A2F08"), 2.6f * k, 1.2f * k);
                            tlLbl.horizontalOverflow = HorizontalWrapMode.Wrap;
                            tlLbl.verticalOverflow = VerticalWrapMode.Truncate;
                            tlLbl.resizeTextForBestFit = true; tlLbl.resizeTextMinSize = 13; tlLbl.resizeTextMaxSize = lblFs;
                            tlLbl.rectTransform.anchorMin = new Vector2(0f, 0f);
                            tlLbl.rectTransform.anchorMax = new Vector2(1f, 0f);
                            tlLbl.rectTransform.offsetMin = new Vector2(3f * k, lblBot);
                            tlLbl.rectTransform.offsetMax = new Vector2(-3f * k, lblBot + lblZoneH);

                            if (hasSub)
                            {
                                var subL = UI.CardTxt(isTntTile ? "thisLv" : "sub", tile.transform, subStr, subFs, C.Hex("#6B3A0A"), TextAnchor.MiddleCenter);
                                subL.font = UI.bodyBold;
                                subL.fontSize = subFs;
                                subL.horizontalOverflow = isTntTile ? HorizontalWrapMode.Overflow : HorizontalWrapMode.Wrap;
                                subL.verticalOverflow = isTntTile ? VerticalWrapMode.Overflow : VerticalWrapMode.Truncate;
                                subL.resizeTextForBestFit = true; subL.resizeTextMinSize = 13; subL.resizeTextMaxSize = subFs;
                                subL.rectTransform.anchorMin = new Vector2(0f, 0f);
                                subL.rectTransform.anchorMax = new Vector2(1f, 0f);
                                subL.rectTransform.offsetMin = new Vector2(2f * k, 1f * k);
                                subL.rectTransform.offsetMax = new Vector2(-2f * k, 1f * k + subLineH);
                            }
                        }

                        // Bottom blue skyline bar with pack name + green price button (exact K1/cont.png)
                        var bar = UI.Img("bar", inner, "ui-k-offer-bar");
                        bar.type = UnityEngine.UI.Image.Type.Simple;
                        bar.raycastTarget = false;
                        bar.rectTransform.anchorMin = new Vector2(0f, 0f);
                        bar.rectTransform.anchorMax = new Vector2(1f, 0f);
                        bar.rectTransform.pivot = new Vector2(0.5f, 0f);
                        bar.rectTransform.anchoredPosition = Vector2.zero;
                        bar.rectTransform.sizeDelta = new Vector2(0f, barH);

                        bool longPrice = priceStr != null && priceStr.Length > 7;
                        float foBtnW = (longPrice ? 188f : 164f) * k;
                        float foBtnH = (shortScr ? 58f : 70f) * k;
                        int barNameFs = Mathf.Max(18, Mathf.RoundToInt((longPrice ? 24f : 29f) * k));
                        var foHead = UI.CardTxt("h", bar.transform, fo.name, barNameFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 3.2f * k, 1.4f * k);
                        foHead.verticalOverflow = VerticalWrapMode.Truncate;
                        foHead.resizeTextForBestFit = true; foHead.resizeTextMinSize = 16; foHead.resizeTextMaxSize = barNameFs;
                        foHead.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                        foHead.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                        foHead.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                        foHead.rectTransform.offsetMin = new Vector2(16f * k, -19f * k);
                        foHead.rectTransform.offsetMax = new Vector2(-(foBtnW + 14f * k), 19f * k);

                        var foCap = fo;
                        string rewCap = rewSummary;
                        var foBtn = UI.Btn(pgIdx == offerPage ? "rescueOffer" : ("rescueOffer_" + pgIdx), bar.transform, "ui-k-btn-green", null, 0, () =>
                        {
                            BuyInline(r, foCap.id, foCap.name, rewCap, () =>
                            {
                                if (r == null) return;
                                if (Hud.I != null) Hud.I.Hide(false);
                                onRescue?.Invoke();
                            });
                        });
                        if (foBtn.targetGraphic is UnityEngine.UI.Image foIm) ApplyK1Slice(foIm, k, 1.42f);
                        UI.Place((RectTransform)foBtn.transform, new Vector2(1f, 0.5f), new Vector2(-10f * k, -2f * k), new Vector2(foBtnW, foBtnH), new Vector2(1f, 0.5f));
                        string safePrice = (priceStr ?? "").Replace(' ', '\u00A0');
                        int pFs = Mathf.Max(16, Mathf.RoundToInt((longPrice ? 22f : 29f) * k));
                        var pTxt = UI.CardTxt("pt", foBtn.transform, safePrice, pFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.0f * k, 1.4f * k);
                        if (longPrice) pTxt.font = UI.bodyBold;
                        pTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
                        pTxt.verticalOverflow = VerticalWrapMode.Truncate;
                        pTxt.resizeTextForBestFit = true; pTxt.resizeTextMinSize = 14; pTxt.resizeTextMaxSize = pFs;
                        UI.Stretch(pTxt.rectTransform, 22f * k, 16f * k, 22f * k, 10f * k);
                        pageBuyBtns[pgIdx] = foBtn;
                        if (pgIdx == offerPage && lc.rescue == null) lc.rescue = foBtn;
                    }

                    // U-321(1): Shared UISwipeGesture horizontal carousel on offerBanner when > 1 pack
                    var offerSwipe = offerBanner.GetComponent<UISwipeGesture>();
                    if (multiOffer)
                    {
                        if (offerSwipe == null) offerSwipe = offerBanner.gameObject.AddComponent<UISwipeGesture>();
                        offerSwipe.enabled = true;
                        offerSwipe.mode = UISwipeGesture.Mode.HorizontalCarousel;
                        offerSwipe.trackRt = trackRt;
                        offerSwipe.pageCount = activeOfferIds.Length;
                        offerSwipe.currentPage = offerPage;
                        offerSwipe.pageStep = pageStep;
                        offerSwipe.baseTrackX = 0f;
                        offerSwipe.onPageChanged = syncPagerDots;
                    }
                    else if (offerSwipe != null)
                    {
                        offerSwipe.enabled = false;
                    }

                    if (multiOffer)
                    {
                        var sw = UI.Btn("nextOffer", offerPager, null, null, 0, () =>
                        {
                            AudioMan.I.Sfx("tap");
                            int nextPg = (offerPage + 1) % activeOfferIds.Length;
                            if (offerSwipe != null && offerSwipe.enabled)
                            {
                                offerSwipe.GoToPage(nextPg, true);
                                syncPagerDots(nextPg);
                            }
                            else
                            {
                                offerPage = nextPg;
                                refreshRescueSlot?.Invoke();
                            }
                        });
                        if (sw.targetGraphic is UnityEngine.UI.Image swHit) swHit.color = new Color(0f, 0f, 0f, 0f);
                        UI.Place((RectTransform)sw.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(132f * k, 36f * k));

                        var pill = UI.Img("pill", sw.transform, "ui-pill-hud-dark");
                        pill.raycastTarget = false;
                        UI.Place(pill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f * k, 26f * k));
                        var rowP = UI.Node("row", pill.transform); UI.Stretch(rowP, 12f * k, 2f, 10f * k, 2f);
                        var hP = rowP.gameObject.AddComponent<HorizontalLayoutGroup>();
                        hP.spacing = 8f * k; hP.childAlignment = TextAnchor.MiddleCenter;
                        hP.childControlWidth = true; hP.childControlHeight = false;
                        hP.childForceExpandWidth = false; hP.childForceExpandHeight = false;
                        var dotSp = GetPagerDotSprite();
                        for (int pi = 0; pi < activeOfferIds.Length; pi++)
                        {
                            bool act = pi == offerPage;
                            var dImg = UI.Img("dot" + pi, rowP, null, act ? C.Hex("#FFD84D") : new Color(1f, 1f, 1f, 0.42f));
                            dImg.sprite = dotSp; dImg.type = UnityEngine.UI.Image.Type.Simple; dImg.preserveAspect = true; dImg.raycastTarget = false;
                            float dSz = (act ? 9f : 7f) * k;
                            var dLe = dImg.gameObject.AddComponent<LayoutElement>(); dLe.preferredWidth = dSz; dLe.preferredHeight = dSz;
                            pageDotImgs.Add(dImg);
                            pageDotLes.Add(dLe);
                        }
                        var arr = UI.Img("arr", rowP, "ui-ic-white-chevron", Color.white);
                        arr.type = UnityEngine.UI.Image.Type.Simple; arr.preserveAspect = true; arr.raycastTarget = false;
                        var aLe = arr.gameObject.AddComponent<LayoutElement>(); aLe.preferredWidth = 13f * k; aLe.preferredHeight = 13f * k;
                    }
                }

                FitStage:
                // U-279 UX(1) + U-284 + U-299(3)/F050: mathematically guarantee BOTH >= 10 pt clearance below coin pill AND >= 12 pt clearance above "Hold to See" on 1080x1920 & 1320x2868 (real & simulated SafeColumn)
                Action fitStage = () =>
                {
                    if (card == null || loseStage == null || col == null) return;
                    float topSafeNow = Mathf.Max(UI.TopSafeCss, Mathf.Max((1f - col.anchorMax.y) * UI.Size.y, -col.offsetMax.y));
                    float curCoinTopY = shortScr ? 10f * k : (topSafeNow > 20f ? 10f * k : Mathf.Max(12f * k, 54f * k - topSafeNow));
                    if (top != null) top.anchoredPosition = new Vector2(0f, -curCoinTopY);

                    stageVlg.spacing = (shortScr ? 6f : (offerPager != null && offerPager.gameObject.activeSelf ? 8f : 16f)) * k;
                    LayoutRebuilder.ForceRebuildLayoutImmediate(card.rectTransform);
                    LayoutRebuilder.ForceRebuildLayoutImmediate(loseStage);
                    float safeH = col.rect.height > 100f ? col.rect.height : (UI.Size.y - topSafeNow - UI.BotSafeCss);
                    float coinBotFromTop = curCoinTopY + 56f * k;
                    float holdTopFromBot = holdBotY + holdH;
                    float gapTop = Mathf.Max(12f, 14f * k);
                    float gapBot = Mathf.Max(14f, 16f * k); // F041/F050/F094: keep offerPager cleanly >= 14 pt above "Hold to See" eyePill
                    float maxTopY = safeH * 0.5f - coinBotFromTop - gapTop;
                    float minBotY = -safeH * 0.5f + holdTopFromBot + gapBot;
                    float availVisualH = Mathf.Max(200f, maxTopY - minBotY);
                    float overhangTop = 58f * k;   // covers both headerBand (45*k) and closeX (55*k) + arched rim above card top
                    float visualH = loseStage.rect.height + overhangTop;
                    // F094: allow scaling down to 0.80f when Continue? + multiOffer pager is tall so offerPager NEVER overlaps Hold to See eyePill
                    stageTargetScale = visualH > availVisualH ? Mathf.Clamp(availVisualH / visualH, 0.80f, 1f) : 1f;
                    loseStage.localScale = Vector3.one * stageTargetScale;
                    float targetMidY = (maxTopY + minBotY) * 0.5f;
                    float targetY = targetMidY - overhangTop * 0.5f * stageTargetScale;
                    float maxCenterY = maxTopY - (loseStage.rect.height * 0.5f + overhangTop) * stageTargetScale;
                    float minCenterY = minBotY + (loseStage.rect.height * 0.5f) * stageTargetScale;
                    targetY = minCenterY <= maxCenterY ? Mathf.Clamp(targetY, minCenterY, maxCenterY) : (minCenterY + maxCenterY) * 0.5f;
                    loseStage.anchoredPosition = new Vector2(0f, targetY);
                };
                fitStage();
                var fitWatch = loseStage.GetComponent<RectHeightWatcher>();
                if (fitWatch == null) fitWatch = loseStage.gameObject.AddComponent<RectHeightWatcher>();
                fitWatch.Bind(col, fitStage);
            };

            closeXBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap");
                if (isOops || inStep2) onHome?.Invoke();
                else streakGate(declineStep);
            });

            // Primary Green "Try Again" button (exact K1 324x98*k visible = 22.3% screen width)
            var retryWrap = UI.Node("retryWrap", step2Group);
            retryWrap.sizeDelta = new Vector2(priBtnW, priBtnH);
            var retryLe = retryWrap.gameObject.AddComponent<LayoutElement>();
            retryLe.minWidth = retryLe.preferredWidth = priBtnW; retryLe.minHeight = retryLe.preferredHeight = priBtnH;
            var retry = UI.Btn("retry", retryWrap, "ui-k-btn-green", null, 0, () => { onRetry?.Invoke(); });
            if (retry.targetGraphic is UnityEngine.UI.Image retIm) ApplyK1Slice(retIm, k);
            UI.Stretch((RectTransform)retry.transform);
            UISheenSweep.Attach(retry.transform, 10f * k, 44f * k, 180f * k);
            var retryT = UI.CardTxt("t", retry.transform, "Try Again", Mathf.Max(26, Mathf.RoundToInt(40f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.0f * k, 2.0f * k);
            // U-302 / LEAD-2 (F023): >= 12% L/R & >= 18% T/B margins + optical vertical centering above bottom shadow
            UI.Stretch(retryT.rectTransform, 42f * k, 22f * k, 42f * k, 14f * k);

            // Secondary Blue "Use/Get Safety Net" button BELOW Try Again (OOPS L19+ only, U-271 + U-274 UX (2) + U-302/LEAD-2 F023)
            if (showOopsNetSlot)
            {
                float netW = 318f * k, netH = 80f * k;
                var netWrap = UI.Node("oopsNetWrap", step2Group);
                netWrap.sizeDelta = new Vector2(netW, netH);
                var netLe = netWrap.gameObject.AddComponent<LayoutElement>();
                netLe.minWidth = netLe.preferredWidth = netW; netLe.minHeight = netLe.preferredHeight = netH;
                Action buildNet = null;
                buildNet = () =>
                {
                    if (netWrap == null) return;
                    for (int ni = netWrap.childCount - 1; ni >= 0; ni--) UnityEngine.Object.Destroy(netWrap.GetChild(ni).gameObject);
                    int stock = Boosters.Stock("net");
                    bool have = stock > 0;
                    var netBtn = UI.Btn(have ? "oopsNetBtn" : "oopsGetNetBtn", netWrap, "ui-k-btn-blue", null, 0, () =>
                    {
                        if (!have)
                        {
                            AudioMan.I.Sfx("tap");
                            var nd = Boosters.Get("net");
                            Action refreshOopsAfterGetMore = () =>
                            {
                                if (r == null) return;
                                noteWalletChange();
                                loseShownCoins = Save.D.coins;
                                if (loseCoinTxt != null) loseCoinTxt.text = loseShownCoins.ToString("N0");
                                buildNet();
                            };
                            if (nd != null) GetMore(nd, refreshOopsAfterGetMore, col.gameObject, refreshOopsAfterGetMore);
                            return;
                        }
                        if (onRetryNet != null) onRetryNet.Invoke();
                        else onRetry?.Invoke();
                    });
                    if (netBtn.targetGraphic is UnityEngine.UI.Image nIm) ApplyK1Slice(nIm, k, 1.38f);
                    UI.Stretch((RectTransform)netBtn.transform);

                    // VI-TRI #26 + F109 + F122 (R5-S8 + build tune): widen icSlot, tuck x1 pill, and center icon+text row optically (|dcx| <= 1 px @1080)
                    var nRow = UI.Node("row", netBtn.transform); UI.Stretch(nRow, 34.0f * k, 16f * k, 38.0f * k, 10f * k);
                    var nHlg = nRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                    nHlg.spacing = 11f * k; nHlg.childAlignment = TextAnchor.MiddleCenter;
                    nHlg.childControlWidth = true; nHlg.childControlHeight = false;
                    nHlg.childForceExpandWidth = false; nHlg.childForceExpandHeight = false;

                    var icSlot = UI.Node("icSlot", nRow);
                    icSlot.sizeDelta = new Vector2(54f * k, 44f * k);
                    var icSlotLe = icSlot.gameObject.AddComponent<LayoutElement>();
                    icSlotLe.preferredWidth = 54f * k; icSlotLe.preferredHeight = 44f * k;
                    var netIc = UI.Img("ic", icSlot, "ic-net");
                    netIc.type = UnityEngine.UI.Image.Type.Simple; netIc.preserveAspect = true; netIc.raycastTarget = false;
                    UI.Place(netIc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-5f * k, 2f * k), new Vector2(40f * k, 40f * k));

                    // U-274 UX (2) + F023 + F109: corner badge ("×1" when owned, "+" when empty; lifted +3*k clear of bottom rim & tucked inside icSlot)
                    var badge = UI.Img("badge", icSlot, have ? "ui-k-badge-navy" : "ui-k-badge-green");
                    badge.raycastTarget = false;
                    UI.Place(badge.rectTransform, new Vector2(1f, 0f), new Vector2(2f * k, 3f * k), have ? new Vector2(36f * k, 22f * k) : new Vector2(24f * k, 24f * k), new Vector2(1f, 0f));
                    var bTxt = UI.CardTxt("bt", badge.transform, have ? ("×" + stock) : "+", Mathf.Max(16, Mathf.RoundToInt(17f * k)), Color.white, TextAnchor.MiddleCenter, have ? C.Hex("#081B4A") : C.Hex("#135E24"), 1.6f * k, 0.6f * k);
                    UI.Stretch(bTxt.rectTransform, 1f, 0f, 1f, 0f);

                    int ntFs = Mathf.Max(18, Mathf.RoundToInt(24f * k));
                    var nTitle = UI.CardTxt("t", nRow, have ? "Use Safety Net" : "Get Safety Net", ntFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.4f * k);
                    nTitle.resizeTextForBestFit = true; nTitle.resizeTextMinSize = 16; nTitle.resizeTextMaxSize = ntFs;
                    nTitle.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    nTitle.rectTransform.sizeDelta = new Vector2(176f * k, 32f * k);
                };
                buildNet();
            }

            // Optional Next Level button when replaying an already-beaten level
            if (replayBeaten)
            {
                var sk = UI.Btn("skip", step2Group, "ui-k-btn-blue", null, 0, onSkip);
                if (sk.targetGraphic is UnityEngine.UI.Image skIm) ApplyK1Slice(skIm, k, 1.40f);
                ((RectTransform)sk.transform).sizeDelta = new Vector2(290f * k, 68f * k);
                var skLe = sk.gameObject.AddComponent<LayoutElement>();
                skLe.minWidth = skLe.preferredWidth = 290f * k; skLe.minHeight = skLe.preferredHeight = 68f * k;
                var st = UI.CardTxt("t", sk.transform, "Next Level ›", Mathf.Max(18, Mathf.RoundToInt(26f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.4f * k);
                UI.Stretch(st.rectTransform, 12f * k, 12f * k, 12f * k, 6f * k);
            }

            refreshRescueSlot();

            // U-333: Replace "Hold to See" text with a compact eye icon pill (>= 44 pt hit target; keeps exact "hold" name for u312.cs)
            var hold = UI.Rect("hold", col, new Color(0f, 0f, 0f, 0f));
            holdGo = hold.gameObject;
            float holdPillW = Mathf.Max(72f, 76f * k);
            float holdPillH = Mathf.Max(46f, holdH);
            UI.Place(hold.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, holdBotY), new Vector2(holdPillW, holdPillH), new Vector2(0.5f, 0f));
            var eyePill = UI.Img("eyePill", hold.transform, "ui-pill-dark-trans");
            eyePill.raycastTarget = false;
            UI.Place(eyePill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(68f * k, 42f * k));
            var eyeIc = UI.Img("eye", eyePill.transform, "ui-ic-white-eye");
            eyeIc.type = UnityEngine.UI.Image.Type.Simple; eyeIc.preserveAspect = true; eyeIc.raycastTarget = false;
            UI.Place(eyeIc.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34f * k, 34f * k));
            var hs = hold.gameObject.AddComponent<HoldToSee>();
            hs.card = loseStage.gameObject;
            hs.dim = dim;
            hs.dimExtra = dimBotGo;
            hs.label = null;
            if (!isOops)
            {
                if (onSeeDown != null)
                {
                    hs.onDown = onSeeDown; hs.onUp = onSeeUp;
                }
                else if (isNearRemnant && remnantBoxes != null && remnantBoxes.Count > 0)
                {
                    // U-269 + U-299(1): Hold to See on near-flat loss rings 1-3 heaviest standing pieces (center strictly on piece, 0 overlap with blue buildings)
                    Tutor remnantSeeRing = null;
                    var rBoxes = remnantBoxes;
                    hs.onDown = () =>
                    {
                        if (remnantSeeRing != null) { UnityEngine.Object.Destroy(remnantSeeRing.gameObject); remnantSeeRing = null; }
                        remnantSeeRing = Tutor.Make("", false);
                        remnantSeeRing.noHand = true;
                        remnantSeeRing.life = 1.5f;
                        remnantSeeRing.SetCustomTargets(rBoxes, 0.50f);
                    };
                    hs.onUp = () =>
                    {
                        if (remnantSeeRing != null) { UnityEngine.Object.Destroy(remnantSeeRing.gameObject); remnantSeeRing = null; }
                    };
                }
            }
            else if (FindWorstKeepGroup(levelN, out _, out _, out var oopsKeepBounds))
            {
                // U-276(1): Hold to See on OOPS circles the exact damaged blue building (e.g. right tower vs left hospital on L35)
                Tutor oopsSeeRing = null;
                var kb = oopsKeepBounds;
                hs.onDown = () =>
                {
                    if (oopsSeeRing != null) { UnityEngine.Object.Destroy(oopsSeeRing.gameObject); oopsSeeRing = null; }
                    oopsSeeRing = Tutor.Make("", false);
                    oopsSeeRing.noHand = true;
                    oopsSeeRing.life = 1.5f;
                    oopsSeeRing.SetCustomTarget(kb);
                };
                hs.onUp = () =>
                {
                    if (oopsSeeRing != null) { UnityEngine.Object.Destroy(oopsSeeRing.gameObject); oopsSeeRing = null; }
                };
            }
            hs.held = isOops
                ? "Keep Blue Building safe!"
                : UI.PctInt(pct) + "% · Goal " + goalInt + "%";

            // U-305 Batch 3 + F094: Empathetic entrance reading live stageTargetScale so SafeColumnFitter resize never gets clobbered by frame-0 scale
            Motion.ModalOpen(loseStage, () => stageTargetScale, empathetic: true);
            AudioMan.I.Sting(isOops ? "oops" : "lose"); Services.Haptics.Play(isOops ? "lose_rule" : "lose");
            return lc;
        }

        // U-269 + U-299(1): Group remaining standing target parts (same StandPart criterion as Game.StandPart) into spatial clusters.
        // For each top cluster, center the ring on the HEAVIEST individual standing piece whose projected ring does NOT overlap any
        // blue Keep building on screen; if a piece overlaps a blue building, pick the next heaviest non-overlapping piece instead.
        static List<Bounds> FindTopStandingPartClusters(int maxClusters = 3)
        {
            var result = new List<Bounds>();
            var sim = UnityEngine.Object.FindAnyObjectByType<Sim>();
            if (sim == null || sim.blocks == null || sim.L == null) return result;

            var cam = Camera.main;
            var keepRects = new List<Rect>();
            var parts = new List<Member>();
            foreach (var b in sim.blocks)
            {
                if (b == null || b.anchor || b.prop || b.dead) continue;
                if (b.keep)
                {
                    if (cam != null)
                    {
                        var kb = new Bounds(b.P, b.half * 2f);
                        Vector2 klo = new Vector2(float.MaxValue, float.MaxValue), khi = new Vector2(float.MinValue, float.MinValue);
                        bool kok = true;
                        for (int c = 0; c < 8; c++)
                        {
                            var w = new Vector3((c & 1) == 0 ? kb.min.x : kb.max.x, (c & 2) == 0 ? kb.min.y : kb.max.y, (c & 4) == 0 ? kb.min.z : kb.max.z);
                            var s = cam.WorldToScreenPoint(w);
                            if (s.z <= 0f) { kok = false; break; }
                            klo = Vector2.Min(klo, new Vector2(s.x, s.y));
                            khi = Vector2.Max(khi, new Vector2(s.x, s.y));
                        }
                        if (kok) keepRects.Add(Rect.MinMaxRect(klo.x, klo.y, khi.x, khi.y));
                    }
                    continue;
                }
                if (!sim.Standing(b)) continue;
                if (b.spawn.y - b.P.y > sim.L.standDrop && b.P.y < sim.L.groundY) continue;
                parts.Add(b);
            }
            int n = parts.Count;
            if (n == 0) return result;

            float uiScale = Mathf.Max(0.01f, UI.Scale);
            bool ProjectPiece(Member m, out Vector2 mid, out float rPx)
            {
                mid = Vector2.zero; rPx = 28f * uiScale;
                if (cam == null) return true;
                var bx = new Bounds(m.P, m.half * 2f);
                Vector2 lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue);
                for (int c = 0; c < 8; c++)
                {
                    var w = new Vector3((c & 1) == 0 ? bx.min.x : bx.max.x, (c & 2) == 0 ? bx.min.y : bx.max.y, (c & 4) == 0 ? bx.min.z : bx.max.z);
                    var s = cam.WorldToScreenPoint(w);
                    if (s.z <= 0f) return false;
                    lo = Vector2.Min(lo, new Vector2(s.x, s.y));
                    hi = Vector2.Max(hi, new Vector2(s.x, s.y));
                }
                mid = new Vector2((lo.x + hi.x) * 0.5f, (lo.y + hi.y) * 0.5f);
                Vector2 halfCss = (hi - lo) * 0.5f / uiScale;
                float rCss = Mathf.Clamp(Mathf.Min(halfCss.x, halfCss.y) * 0.44f, 18f, 28f);
                rPx = (rCss + 6f) * uiScale;
                return true;
            }
            bool HitsKeep(Vector2 mid, float rPx)
            {
                float r2 = rPx * rPx;
                for (int ki = 0; ki < keepRects.Count; ki++)
                {
                    var kr = keepRects[ki];
                    float dx = Mathf.Clamp(mid.x, kr.xMin, kr.xMax) - mid.x;
                    float dy = Mathf.Clamp(mid.y, kr.yMin, kr.yMax) - mid.y;
                    if (dx * dx + dy * dy <= r2) return true;
                }
                return false;
            }

            const float padXZ = 1.8f;
            const float padY = 1.5f;
            var visited = new bool[n];
            var queue = new Queue<int>();
            var clusters = new List<(float mass, float maxY, List<Member> members)>();
            for (int i = 0; i < n; i++)
            {
                if (visited[i]) continue;
                visited[i] = true;
                queue.Clear();
                queue.Enqueue(i);
                float massSum = 0f;
                float maxY = float.MinValue;
                var members = new List<Member>();
                while (queue.Count > 0)
                {
                    int cur = queue.Dequeue();
                    var a = parts[cur];
                    massSum += Mathf.Max(0.01f, a.mass);
                    if (a.P.y > maxY) maxY = a.P.y;
                    members.Add(a);
                    for (int j = 0; j < n; j++)
                    {
                        if (visited[j]) continue;
                        var b = parts[j];
                        if (Mathf.Abs(a.P.x - b.P.x) <= a.half.x + b.half.x + padXZ
                            && Mathf.Abs(a.P.y - b.P.y) <= a.half.y + b.half.y + padY
                            && Mathf.Abs(a.P.z - b.P.z) <= a.half.z + b.half.z + padXZ)
                        {
                            visited[j] = true;
                            queue.Enqueue(j);
                        }
                    }
                }
                if (members.Count > 0)
                {
                    members.Sort((x, y) =>
                    {
                        int cmp = y.mass.CompareTo(x.mass);
                        return cmp != 0 ? cmp : y.P.y.CompareTo(x.P.y);
                    });
                    clusters.Add((massSum, maxY, members));
                }
            }
            clusters.Sort((x, y) =>
            {
                int cmp = y.mass.CompareTo(x.mass);
                return cmp != 0 ? cmp : y.maxY.CompareTo(x.maxY);
            });

            int want = Mathf.Max(1, maxClusters);
            var picked = new HashSet<Member>();
            var pickedMids = new List<Vector2>();
            for (int i = 0; i < clusters.Count && result.Count < want; i++)
            {
                var ms = clusters[i].members;
                for (int mi = 0; mi < ms.Count; mi++)
                {
                    var m = ms[mi];
                    if (!ProjectPiece(m, out var mid, out var rPx)) continue;
                    if (HitsKeep(mid, rPx)) continue;
                    picked.Add(m);
                    pickedMids.Add(mid);
                    result.Add(new Bounds(m.P, m.half * 2f));
                    break;
                }
            }
            // If fewer than want clusters had non-overlapping pieces, fill from remaining heaviest non-keep-overlapping standing pieces well separated on screen
            if (result.Count < want)
            {
                var rest = new List<Member>(parts);
                rest.Sort((x, y) => { int cmp = y.mass.CompareTo(x.mass); return cmp != 0 ? cmp : y.P.y.CompareTo(x.P.y); });
                float minSep2 = (46f * uiScale) * (46f * uiScale);
                for (int i = 0; i < rest.Count && result.Count < want; i++)
                {
                    var m = rest[i];
                    if (picked.Contains(m)) continue;
                    if (!ProjectPiece(m, out var mid, out var rPx)) continue;
                    if (HitsKeep(mid, rPx)) continue;
                    bool tooClose = false;
                    for (int pi = 0; pi < pickedMids.Count; pi++)
                        if ((pickedMids[pi] - mid).sqrMagnitude < minSep2) { tooClose = true; break; }
                    if (tooClose) continue;
                    picked.Add(m);
                    pickedMids.Add(mid);
                    result.Add(new Bounds(m.P, m.half * 2f));
                }
            }
            return result;
        }

        // U-195: Replace technical architectural jargon ("piers") in level coaching tips with everyday player words (visual-only)
        public static string PlainLoseTip(string ftip)
        {
            if (string.IsNullOrEmpty(ftip)) return ftip;
            if (ftip == "Turn the camera. Some piers are thinner.")
                return "Spin the view — some legs are thinner.";
            if (ftip == "Stone piers need two BLASTs. Hit the same side again.")
                return "Stone legs need two BLASTs. Hit the same side again.";
            if (ftip == "Shed first. Then the piers.")
                return "Shed first. Then the legs.";
            string s = System.Text.RegularExpressions.Regex.Replace(ftip, @"\bpiers\b", "legs");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bPiers\b", "Legs");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bpier\b", "leg");
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\bPier\b", "Leg");
            return s;
        }

        // ---------------------------------------------------------------- Pause (U-302 + F001: unified K1/K2 card frame matching Settings!)
        public static RectTransform Pause(Action onResume, Action onRestart, Action onHome)
        {
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            var r = UI.Full("pause", UI.root); r.SetAsLastSibling();
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);   // F085: hide in-level HUD cleanly behind Pause & PauseStreakWarn scrim
            BuildK1Backdrop(r, k, out _, 0.88f);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var p = UI.Img("panel", col, "ui-k-card-blue");
            ApplyK1Slice(p, k);
            AttachK1Skyline(p, k);
            UI.Place(p.rectTransform, new Vector2(0.5f, 0.49f), Vector2.zero, new Vector2(396f * k, 460f * k));

            var vlg = p.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(22f * k), Mathf.RoundToInt(22f * k), Mathf.RoundToInt(68f * k), Mathf.RoundToInt(24f * k));
            vlg.spacing = (shortScr ? 10f : 12f) * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = p.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", p.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 44f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(42f * k));
            var hTxt = UI.CardTxt("t", header.transform, "Paused", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.2f * k, 2.0f * k);
            UI.Stretch(hTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            float xSz = Mathf.Max(52f, 88f * k);
            var closeBg = UI.Img("closeX", p.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(xSz, xSz), new Vector2(1f, 1f));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); onResume?.Invoke(); });

            // U-333 (22:45): Pause card carries the current level title (since in-level HUD pill was dropped)
            string pauseLv = Hud.I != null ? Hud.I.CurrentLevelLabel : null;
            if (!string.IsNullOrEmpty(pauseLv))
            {
                int lvFs = Mathf.Max(16, Mathf.RoundToInt(22f * k));
                var lvTxt = UI.CardTxt("levelTitle", p.transform, pauseLv, lvFs, C.Hex("#FFE27A"), TextAnchor.MiddleCenter, C.Hex("#0A2358"), 2.6f * k, 1.2f * k);
                lvTxt.resizeTextForBestFit = true; lvTxt.resizeTextMinSize = 14; lvTxt.resizeTextMaxSize = lvFs;
                lvTxt.verticalOverflow = VerticalWrapMode.Truncate;
                lvTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f * k;
            }

            // Cream well holding toggle rows (exact parity with ShowSettings; VI-TRI #24 balanced top/bottom optical padding)
            var well = BuildK0Well(p.transform, out var wellContent, raysOffsetY: 0f, withRays: false, k: k);
            var wellV = well.gameObject.AddComponent<VerticalLayoutGroup>();
            wellV.padding = new RectOffset(Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(12f * k), Mathf.RoundToInt(8f * k));
            wellV.childControlWidth = true; wellV.childControlHeight = true;
            wellV.childForceExpandWidth = true; wellV.childForceExpandHeight = false;
            var wellCsf = well.gameObject.AddComponent<ContentSizeFitter>();
            wellCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            wellCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var togVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            togVlg.spacing = 8f * k;
            togVlg.childAlignment = TextAnchor.UpperCenter;
            togVlg.childControlWidth = true; togVlg.childControlHeight = true;
            togVlg.childForceExpandWidth = true; togVlg.childForceExpandHeight = false;

            // U-293: saved at once, so the choice outlives the app being closed from the pause card
            Screens.ToggleRowLayout(wellContent, "Sound", () => !Save.D.mute, v => { Save.D.mute = !v; Save.Write(); }, "ui-ic-white-sound");
            Screens.ToggleRowLayout(wellContent, "Music", () => Save.D.music, v => { Save.D.music = v; Save.Write(); }, "ui-ic-white-music");
            if (Application.isMobilePlatform)
                Screens.ToggleRowLayout(wellContent, "Vibration", () => Save.D.vib, v => { Save.D.vib = v; if (v) Services.Haptics.Play("toggle_on"); else Services.Haptics.Cancel(null); }, "ui-ic-white-vib");   // U-109 + U-304(5)
            Screens.ToggleRowLayout(wellContent, "Reduce Motion", () => Save.D.rm, v => { Save.D.rm = v; App.I.ApplyReduceMotion(); }, "ui-ic-white-motion");

            float pairH = (shortScr ? 66f : 72f) * k;
            var pair = UI.Node("pair", p.transform);
            pair.gameObject.AddComponent<LayoutElement>().preferredHeight = pairH;
            var ph = pair.gameObject.AddComponent<HorizontalLayoutGroup>();
            ph.spacing = 12f * k; ph.childControlWidth = true; ph.childControlHeight = true; ph.childForceExpandWidth = true; ph.childForceExpandHeight = true;

            int secFs = Mathf.Max(18, Mathf.RoundToInt(24f * k));
            var rBtn = UI.Btn("restart", pair, "ui-k-btn-blue", null, 0, onRestart);
            if (rBtn.targetGraphic is UnityEngine.UI.Image rIm) ApplyK1Slice(rIm, k, 1.35f);
            var rt2 = UI.CardTxt("t", rBtn.transform, "Restart", secFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.3f * k);
            rt2.resizeTextForBestFit = true; rt2.resizeTextMinSize = 15; rt2.resizeTextMaxSize = secFs;
            UI.Stretch(rt2.rectTransform, 22f * k, 16f * k, 22f * k, 10f * k);

            var hBtn = UI.Btn("home", pair, "ui-k-btn-blue", null, 0, onHome);
            if (hBtn.targetGraphic is UnityEngine.UI.Image hIm) ApplyK1Slice(hIm, k, 1.35f);
            var ht2 = UI.CardTxt("t", hBtn.transform, "Home", secFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.3f * k);
            ht2.resizeTextForBestFit = true; ht2.resizeTextMinSize = 15; ht2.resizeTextMaxSize = secFs;
            UI.Stretch(ht2.rectTransform, 22f * k, 16f * k, 22f * k, 10f * k);

            float rsmH = (shortScr ? 84f : 92f) * k;
            var rsmWrap = UI.Node("resumeWrap", p.transform);
            rsmWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = rsmH;
            var rsm = UI.Btn("resume", rsmWrap, "ui-k-btn-green", null, 0, onResume);
            if (rsm.targetGraphic is UnityEngine.UI.Image rsmIm) ApplyK1Slice(rsmIm, k);
            UI.Place((RectTransform)rsm.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332f * k, rsmH));
            int rsmFs = Mathf.Max(24, Mathf.RoundToInt(36f * k));
            var rsmT = UI.CardTxt("t", rsm.transform, "Resume", rsmFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.8f * k, 1.8f * k);
            rsmT.resizeTextForBestFit = true; rsmT.resizeTextMinSize = 20; rsmT.resizeTextMaxSize = rsmFs;
            UI.Stretch(rsmT.rectTransform, 42f * k, 22f * k, 42f * k, 14f * k);

            Motion.ModalOpen(p.transform);

            return r;
        }

        // U-325(2) (logic only): Pause > Home / Restart would end a win streak (the try was spent and not won): the Lose card's own
        // "Lose Your Streak?" over the pause card, its panel hidden meanwhile. Keep Playing = back to the pause card; Give Up Streak
        // = go. No new words, no new look.
        public static void PauseStreakWarn(RectTransform pause, int n, Action go)
        {
            if (pause == null) { if (go != null) go(); return; }
            var col = pause.Find("col");
            StreakWarn(pause, n, go, col != null ? col.gameObject : null);
        }

        // U-280 UX 31/12 15:4x: New: Blue Building must show the actual blue building of the active level (KeepSpriteForLevel), never generic grey card-keep
        static string KeepSpriteForCurrentLevel()
        {
            if (App.I != null)
            {
                var g = App.I.GetComponentInChildren<Game>();
                if (g != null && g.L != null)
                {
                    if (g.sim != null && g.sim.blocks != null && g.sim.keepCount > 0)
                    {
                        int firstKg = -1;
                        foreach (var b in g.sim.blocks)
                            if (b != null && b.keep && !b.anchor && b.kg >= 0) { firstKg = b.kg; break; }
                        if (firstKg >= 0)
                        {
                            string byGroup = KeepSpriteForGroup(g.sim, firstKg);
                            if (!string.IsNullOrEmpty(byGroup)) return byGroup;
                        }
                    }
                    string kn = g.L.keepName;
                    if (!string.IsNullOrEmpty(kn) && kn.IndexOf("school", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "card-keep-school";
                    if (!string.IsNullOrEmpty(kn) && kn.IndexOf("hospital", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "card-keep-hospital";
                }
            }
            return KeepSpriteForLevel(Save.D.level + 1);
        }

        // ---------------------------------------------------------------- intro cards (U-280 K1 unified card frame)
        static string NewCardArt(string name)
        {
            string k = (name ?? "").ToLowerInvariant();
            if (k.Contains("brick")) return "card-brick";
            if (k.Contains("concrete")) return "card-concrete";
            if (k.Contains("blue") || k.Contains("keep")) return KeepSpriteForCurrentLevel();
            if (k.Contains("steel")) return "card-steel";
            if (k.Contains("barrel")) return "card-barrels";
            // U-136(7): Unlock cards share the exact same icon as booster buttons
            if (k.Contains("wreck") || k.Contains("ball")) return "ic-ball";
            if (k.Contains("net") || k.Contains("safety")) return "ic-net";
            if (k.Contains("sky") || k.Contains("strike")) return "ic-sky";
            return "ic-boosts";
        }

        static string NewCardFallbackLine(string name)
        {
            string k = (name ?? "").ToLowerInvariant();
            if (k.Contains("brick")) return null;   // U-77a (Khai 18/12): no gameplay hint on New: Brick card
            if (k.Contains("blue") || k.Contains("keep")) return "Keep it standing!";
            if (k.Contains("concrete")) return null;   // U-77c: drop outdated hint
            if (k.Contains("barrel")) return null;     // U-43 L25 (Khai no-spoiler rule)
            if (k.Contains("steel")) return "Extra tough!";
            return "Tap to place TNT";
        }

        public static IEnumerator NewCard(string name, string line)
        {
            bool done = false;
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            UI.HideToast();
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("newcard", UI.root); r.SetAsLastSibling();
            var cleanup = AttachCleanup(r.gameObject, () => { if (Hud.I != null) Hud.I.Hide(false); });
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);
            // U-287 K2: Full-screen 95.5% dark celebration (NO blue card box; matches DG-2/K2/unlock.png & UX 19:0x)
            BuildK1Backdrop(r, k, out _, 0.955f, withBotFade: false);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            var unlockBackFx = UI.Full("unlockBackFx", col);
            if (Save.D.rm) SpawnK2StaticConfetti(unlockBackFx, k, seed: 4, count: 34);

            // U-333 (22:45, chu-royal-so-minh.jpg): drop coin wallet & explanation line on item unlock (tutorial hand teaches use)
            var card = UI.Node("panel", col);
            card.anchorMin = new Vector2(0.5f, 0f);
            card.anchorMax = new Vector2(0.5f, 1f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.offsetMin = new Vector2(-212f * k, (shortScr ? 24f : 44f) * k);
            card.offsetMax = new Vector2(212f * k, -(shortScr ? 24f : 44f) * k);
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = (shortScr ? 10f : 18f) * k;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;

            // U-294(2): Rays & halo live at child index 0 (ignoreLayout) so they render strictly BEHIND title while staying centered 0 pt on artwork
            var raysBack = UI.Node("raysBack", card);
            raysBack.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(raysBack, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            var rays = UI.Img("unlockRays", raysBack, "ui-k-well-rays", new Color(1f, 0.90f, 0.56f, 0.48f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            float raySz = (shortScr ? 600f : 756f) * k;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(raySz, raySz));
            rays.gameObject.AddComponent<SlowSpin>();

            var glow = UI.Img("unlockGlow", raysBack, "ui-k2-win-glow");
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
            float glowSz = (shortScr ? 360f : 430f) * k;
            UI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(glowSz, glowSz));

            // U-333(f): Drop redundant "New Material/Building!" top heading; promote item NAME as the main celebratory title above artwork
            var hdrBox = UI.Node("hdrBox", card);
            float hdrH = (shortScr ? 78f : 92f) * k;
            hdrBox.sizeDelta = new Vector2(412f * k, hdrH);
            var hdrLe = hdrBox.gameObject.AddComponent<LayoutElement>();
            hdrLe.minWidth = hdrLe.preferredWidth = 412f * k; hdrLe.minHeight = hdrLe.preferredHeight = hdrH;
            var itemNm = UI.CelebrateTxt("itemName", hdrBox, name ?? "", (shortScr ? 58f : 68f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f, bestFit: true, minFit: 30);
            UI.Place(itemNm, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(404f * k, hdrH));

            // Center glowing hero stage (raysBack synced 0 pt to artWrap)
            var artWrap = UI.Node("artWrap", card);
            float artStageH = (shortScr ? 228f : 276f) * k;
            artWrap.sizeDelta = new Vector2(360f * k, artStageH);
            var artLe = artWrap.gameObject.AddComponent<LayoutElement>();
            artLe.minWidth = artLe.preferredWidth = 360f * k; artLe.minHeight = artLe.preferredHeight = artStageH;
            var raysSync = raysBack.gameObject.AddComponent<UISyncCenter>();
            raysSync.target = artWrap;

            // U-314: match UnlockCard hero art scale (232*k = 696px @1320) so 704px material cards render at >= 1.01x native density
            float artSz = (shortScr ? 198f : 232f) * k;
            var art = UI.Img("art", artWrap, NewCardArt(name));
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(artSz, artSz));
            UI.AddIconShadow(art, -10f * k, 0.46f);
            var artFloat = art.gameObject.AddComponent<UIIdleFloat>(); artFloat.amplitude = 3.0f; artFloat.period = 2.8f;

            // Primary green K1 button (326*k x 100*k = 74% x 22.7% screen width)
            var okWrap = UI.Node("okWrap", card);
            float okH = (shortScr ? 92f : 100f) * k;
            okWrap.sizeDelta = new Vector2(326f * k, okH);
            var okLe = okWrap.gameObject.AddComponent<LayoutElement>();
            okLe.minWidth = okLe.preferredWidth = 326f * k; okLe.minHeight = okLe.preferredHeight = okH;
            var ok = UI.Btn("ok", okWrap, "ui-k-btn-green", null, 0, () => done = true);
            ApplyK1Slice(ok.targetGraphic as UnityEngine.UI.Image, k);
            UI.Stretch((RectTransform)ok.transform);
            UISheenSweep.Attach(ok.transform, 8f, 38f, 170f);
            int okFs = Mathf.Max(26, Mathf.RoundToInt((shortScr ? 36f : 38f) * k));
            var okT = UI.CardTxt("t", ok.transform, "Got It", okFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.0f * k, 2.0f * k);
            okT.resizeTextForBestFit = true; okT.resizeTextMinSize = 22; okT.resizeTextMaxSize = okFs;
            // U-302 / LEAD-2: >= 12% L/R & >= 18% T/B margins + optical vertical centering above ui-k-btn-green bottom shadow
            UI.Stretch(okT.rectTransform, 40f * k, (shortScr ? 20f : 22f) * k, 40f * k, (shortScr ? 13f : 14f) * k);

            AudioMan.I.Sting("new");
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(card);
            raysSync.SyncNow();
            if (!Save.D.rm)
            {
                StartCelebrationFx(unlockBackFx, k, confettiCount: 22, fwCount: 0, continuous: true, continuousFireworks: false);
                if (art != null)
                {
                    art.rectTransform.localScale = Vector3.zero;
                    UI.Run(UI.Tween(Motion.UnlockPopDur, x => { if (art != null) art.rectTransform.localScale = Vector3.one * Motion.OutBack(x); }));
                }
                yield return UI.Tween(Motion.ModalPopIn, x => { if (card != null) card.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.0f, Motion.OutBack(x)); });
            }
            else if (card != null) card.localScale = Vector3.one;
            while (!done) yield return null;
            if (cleanup != null) cleanup.RestoreNow();
            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        public static IEnumerator UnlockCard(BoosterDef b)
        {
            bool done = false;
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            UI.HideToast();
            if (Hud.I != null) Hud.I.Hide(true);
            var r = UI.Full("unlock", UI.root); r.SetAsLastSibling();
            var cleanup = AttachCleanup(r.gameObject, () => { if (Hud.I != null) Hud.I.Hide(false); });
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);
            // U-287 K2: Full-screen 95.5% dark celebration (NO blue card box; matches DG-2/K2/unlock.png & UX 19:0x)
            BuildK1Backdrop(r, k, out _, 0.955f, withBotFade: false);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);
            var unlockBackFx = UI.Full("unlockBackFx", col);
            if (Save.D.rm) SpawnK2StaticConfetti(unlockBackFx, k, seed: 5, count: 34);

            // U-333 (22:45, chu-royal-so-minh.jpg): drop coin wallet & explanation line on booster unlock (tutorial hand teaches use)
            var card = UI.Node("panel", col);
            card.anchorMin = new Vector2(0.5f, 0f);
            card.anchorMax = new Vector2(0.5f, 1f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.offsetMin = new Vector2(-212f * k, (shortScr ? 24f : 44f) * k);
            card.offsetMax = new Vector2(212f * k, -(shortScr ? 24f : 44f) * k);
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = (shortScr ? 10f : 18f) * k;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;

            // U-294(2): Rays & halo live at child index 0 (ignoreLayout) so they render strictly BEHIND "New Booster!" title while staying centered 0 pt on icon
            var raysBack = UI.Node("raysBack", card);
            raysBack.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(raysBack, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            var rays = UI.Img("unlockRays", raysBack, "ui-k-well-rays", new Color(1f, 0.90f, 0.56f, 0.48f));
            rays.type = UnityEngine.UI.Image.Type.Simple; rays.preserveAspect = true; rays.raycastTarget = false;
            float raySz = (shortScr ? 600f : 756f) * k;
            UI.Place(rays.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(raySz, raySz));
            rays.gameObject.AddComponent<SlowSpin>();

            var glow = UI.Img("unlockGlow", raysBack, "ui-k2-win-glow");
            glow.type = UnityEngine.UI.Image.Type.Simple; glow.preserveAspect = true; glow.raycastTarget = false;
            float glowSz = (shortScr ? 360f : 430f) * k;
            UI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(glowSz, glowSz));

            // U-333(f): Drop redundant "New Booster!" top heading; promote booster NAME as the main celebratory title above icon
            var hdrBox = UI.Node("hdrBox", card);
            float hdrH = (shortScr ? 78f : 92f) * k;
            hdrBox.sizeDelta = new Vector2(412f * k, hdrH);
            var hdrLe = hdrBox.gameObject.AddComponent<LayoutElement>();
            hdrLe.minWidth = hdrLe.preferredWidth = 412f * k; hdrLe.minHeight = hdrLe.preferredHeight = hdrH;
            var un = UI.CelebrateTxt("u", hdrBox, b.name, (shortScr ? 54f : 64f) * k, k, TextAnchor.MiddleCenter, rotDeg: 2f, bestFit: true, minFit: 28);
            UI.Place(un, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(404f * k, hdrH));

            // Center glowing hero stage (raysBack synced 0 pt to artWrap)
            var artWrap = UI.Node("artWrap", card);
            float artStageH = (shortScr ? 224f : 272f) * k;
            artWrap.sizeDelta = new Vector2(360f * k, artStageH);
            var artLe = artWrap.gameObject.AddComponent<LayoutElement>();
            artLe.minWidth = artLe.preferredWidth = 360f * k; artLe.minHeight = artLe.preferredHeight = artStageH;
            var raysSync = raysBack.gameObject.AddComponent<UISyncCenter>();
            raysSync.target = artWrap;

            float artSz = (shortScr ? 198f : 232f) * k;
            var art = UI.Img("art", artWrap, b.icon);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(artSz, artSz));
            UI.AddIconShadow(art, -10f * k, 0.46f);
            var artFloat = art.gameObject.AddComponent<UIIdleFloat>(); artFloat.amplitude = 3.2f; artFloat.period = 2.6f;

            // Primary green K1 button (326*k x 100*k, keeps "Claim ×2")
            var okWrap = UI.Node("okWrap", card);
            float okH = (shortScr ? 92f : 100f) * k;
            okWrap.sizeDelta = new Vector2(326f * k, okH);
            var okLe = okWrap.gameObject.AddComponent<LayoutElement>();
            okLe.minWidth = okLe.preferredWidth = 326f * k; okLe.minHeight = okLe.preferredHeight = okH;
            var ok = UI.Btn("claim", okWrap, "ui-k-btn-green", null, 0, () => done = true);
            ApplyK1Slice(ok.targetGraphic as UnityEngine.UI.Image, k);
            UI.Stretch((RectTransform)ok.transform);
            UISheenSweep.Attach(ok.transform, 8f, 38f, 170f);
            int clFs = Mathf.Max(24, Mathf.RoundToInt((shortScr ? 34f : 36f) * k));
            var okT = UI.CardTxt("t", ok.transform, "Claim ×" + Boosters.INTRO_FREE, clFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.0f * k, 2.0f * k);
            okT.resizeTextForBestFit = true; okT.resizeTextMinSize = 22; okT.resizeTextMaxSize = clFs;
            // U-302 / LEAD-2: >= 12% L/R & >= 18% T/B margins + optical vertical centering above ui-k-btn-green bottom shadow
            UI.Stretch(okT.rectTransform, 40f * k, (shortScr ? 20f : 22f) * k, 40f * k, (shortScr ? 13f : 14f) * k);

            AudioMan.I.Sting("unlock"); Services.Haptics.Play("unlock_card");
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(card);
            raysSync.SyncNow();
            if (!Save.D.rm)
            {
                StartCelebrationFx(unlockBackFx, k, confettiCount: 24, fwCount: 2, continuous: true, continuousFireworks: false);
                if (art != null)
                {
                    art.rectTransform.localScale = Vector3.zero;
                    UI.Run(UI.Tween(Motion.UnlockPopDur, x => { if (art != null) art.rectTransform.localScale = Vector3.one * Motion.OutBack(x); }));
                }
                yield return UI.Tween(Motion.ModalPopIn, x => { if (card != null) card.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.0f, Motion.OutBack(x)); });
            }
            else if (card != null) card.localScale = Vector3.one;
            while (!done) yield return null;
            Boosters.Add(b.key, Boosters.INTRO_FREE); SaveData.Set(Save.D.bseen, b.key, 1); Save.D.Intro(b.key).c = 1; Save.Write();
            yield return UI.Tween(0.3f, x => { if (card != null) card.localScale = Vector3.one * (1 - x); });
            if (cleanup != null) cleanup.RestoreNow();
            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        // ---------------------------------------------------------------- U-281: K2 booster "Get More" (Pay Coins = GREEN + coin, Watch Ad = BLUE + play icon; UX 31/12 18:4x #1)
        public static void GetMore(BoosterDef b, Action bought) => GetMore(b, bought, null, null);

        internal static void GetMore(BoosterDef b, Action bought, GameObject hideBehind, Action onRestoreBehind = null)
        {
            if (!Boosters.Unlocked(b.key)) { UI.Toast("Unlocks at Lv." + b.unlockAt); return; }   // U-129a
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            var r = UI.Full("getmore", UI.root); r.SetAsLastSibling();
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);
            if (hideBehind != null)
            {
                // U-377 / F134: hide underlying Oops!/PreLevel card while GetMore is stacked on top (no duplicate coin pill/ribbon/buttons or double-dark scrim)
                r.gameObject.AddComponent<ModalHideBehind>().Bind(hideBehind, onRestoreBehind);
                UI.Blocker(r, new Color(3f / 255f, 5f / 255f, 14f / 255f, 0.08f));
            }
            else
            {
                BuildK1Backdrop(r, k, out _, 0.88f);
            }
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Top-left K1 coin wallet pill
            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            var gmCoinTxt = BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(18f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var card = UI.Img("panel", col, "ui-k-card-blue");
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(396f * k, 460f * k));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(24f * k), Mathf.RoundToInt(24f * k), Mathf.RoundToInt(70f * k), Mathf.RoundToInt(28f * k));
            vlg.spacing = (shortScr ? 12f : 14f) * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", card.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(40f * k));
            var hTxt = UI.CardTxt("t", header.transform, b.name, hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * k, 2.0f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 22; hTxt.resizeTextMaxSize = hFs;
            UI.Stretch(hTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null); });

            // Cream well with centered booster icon + count (U-333(e): drop description line already taught in UnlockCard & center icon/rays)
            var well = BuildK0Well(card.transform, out var wellContent, raysOffsetY: 0f, withRays: true, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 154f : 168f) * k;
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k));
            wVlg.spacing = 6f * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            var artWrap = UI.Node("artWrap", wellContent);
            artWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 124f : 136f) * k;

            var art = UI.Img("art", artWrap, b.icon);
            art.type = UnityEngine.UI.Image.Type.Simple; art.preserveAspect = true; art.raycastTarget = false;
            float artSz = (shortScr ? 112f : 124f) * k;
            UI.Place(art.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-38f * k, 0f), new Vector2(artSz, artSz));
            UI.AddIconShadow(art, -6f * k, 0.40f);

            int cntFs = Mathf.Max(32, Mathf.RoundToInt(56f * k));
            var x3 = UI.CardTxt("n", artWrap, "×" + b.packN, cntFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#5A2F08"), 4.4f * k, 2.0f * k);
            UI.Place(x3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(68f * k, 0f), new Vector2(110f * k, 70f * k));

            // U-316(1) (F035): when short of coins AND rewarded ad ready -> "Free +1" is primary GREEN on top, coin buy is secondary BLUE below (matching Continue? U-288(2)).
            // Otherwise (can afford, or no ad / already used) -> keep coin buy primary GREEN on top and RV secondary BLUE below.
            bool afford = Save.D.coins >= b.packCost;
            bool rvAvail = MockAds.RewardedAvailable();
            bool canFree = rvAvail && MockAds.CanClaimFreeBooster(b.key);
            bool rvFirst = !afford && canFree;
            float priW = 336f * k, priH = (shortScr ? 96f : 106f) * k;
            float secW = 308f * k, secH = (shortScr ? 74f : 80f) * k;

            Action<bool> buildBuySlot = isPrimary =>
            {
                float bw = isPrimary ? priW : secW;
                float bhPx = isPrimary ? priH : secH;
                var buyWrap = UI.Node("buyWrap", card.transform);
                buyWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = bhPx;

                string btnSpr = isPrimary ? "ui-k-btn-green" : "ui-k-btn-blue";
                var buy = UI.Btn("buy", buyWrap, btnSpr, null, 0, () =>
                {
                    if (Save.D.coins < b.packCost)
                    {
                        AudioMan.I.Sfx("tap");
                        CoinShortage(b.packCost, b.name, () =>
                        {
                            if (r != null) { r.gameObject.SetActive(false); UnityEngine.Object.Destroy(r.gameObject); }
                            GetMore(b, bought, hideBehind, onRestoreBehind);
                        }, col.gameObject, () => { if (gmCoinTxt != null) gmCoinTxt.text = Save.D.coins.ToString("N0"); });
                        return;
                    }
                    Save.D.coins -= b.packCost; Boosters.Add(b.key, b.packN);
                    Economy.TrackCoins(-b.packCost, "getmore_" + b.key);
                    UI.Toast("+" + b.packN + " " + b.name + "!"); UnityEngine.Object.Destroy(r.gameObject); bought?.Invoke();
                });
                if (buy.targetGraphic is UnityEngine.UI.Image buyBg) ApplyK1Slice(buyBg, k, isPrimary ? 1f : 1.38f);
                UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(bw, bhPx), new Vector2(0.5f, 1f));

                var bh = UI.Node("content", buy.transform);
                // F122 (R5-S8): -2.2/-1.8*k optical shift compensates ic-coin-gold 7.8% left pad vs right outline (dcx +4.91->~0px@1080)
                UI.Stretch(bh, (isPrimary ? 37.8f : 36.2f) * k, (isPrimary ? 22f : 18f) * k, (isPrimary ? 42.2f : 39.8f) * k, (isPrimary ? 14f : 12f) * k);
                var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = (isPrimary ? 10f : 8f) * k; hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                float coinSz = (isPrimary ? 44f : 34f) * k;
                var ci = UI.Img("c", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = coinSz; ciLe.preferredHeight = coinSz;
                int costFs = Mathf.Max(isPrimary ? 26 : 20, Mathf.RoundToInt((isPrimary ? 40f : 30f) * k));
                Color costOl = afford ? C.Hex("#0F5A06") : C.Hex("#8B0E0A");
                var ct = UI.CardTxt("cost", bh, b.packCost.ToString("N0"), costFs, afford ? Color.white : C.Hex("#FF4A4A"), TextAnchor.MiddleCenter, costOl, (isPrimary ? 3.8f : 3.0f) * k, (isPrimary ? 1.8f : 1.4f) * k);
                ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                ct.rectTransform.sizeDelta = new Vector2((isPrimary ? 100f : 84f) * k, (isPrimary ? 52f : 38f) * k);
                if (afford && isPrimary) UISheenSweep.Attach(buy.transform, 10f * k, 40f * k, 175f * k);
                buy.interactable = true;
            };

            Action<bool> buildRvSlot = isPrimary =>
            {
                if (!rvAvail) return;
                var rvWrap = UI.Node("rvFreeWrap", card.transform);
                float rvW = isPrimary ? priW : secW;
                float rvH = canFree ? (isPrimary ? priH : secH) : 34f * k;
                rvWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = rvH;
                if (canFree)
                {
                    bool rvBstBusy = false;
                    string rvSpr = isPrimary ? "ui-k-btn-green" : "ui-k-btn-blue";
                    Color rvOl = isPrimary ? C.Hex("#0F5A06") : C.Hex("#0A3A80");
                    var rvBtn = UI.Btn("rvFree", rvWrap, rvSpr, null, 0, () =>
                    {
                        if (rvBstBusy) return;
                        rvBstBusy = true;
                        MockAds.ShowRewarded("booster_free_" + b.key, "+1 " + b.name + " (Free Ad Reward)", ok =>
                        {
                            rvBstBusy = false;
                            if (!ok) { UI.Toast("Finish video for +1 " + b.name); return; }
                            MockAds.MarkFreeBoosterClaimed(b.key);
                            Boosters.Add(b.key, 1); Save.Write();
                            AudioMan.I.Sfx("coin");
                            UI.Toast("+1 " + b.name + "!");
                            if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                            bought?.Invoke();
                        });
                    });
                    if (rvBtn.targetGraphic is UnityEngine.UI.Image rIm) ApplyK1Slice(rIm, k, isPrimary ? 1f : 1.38f);
                    UI.Place((RectTransform)rvBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(rvW, rvH));
                    var rvh = UI.Node("content", rvBtn.transform);
                    // F122 (R5-S8): -2.2*k optical shift compensates ui-ic-white-play 11.5% transparent left pad (dcx +4.91->~0px@1080)
                    UI.Stretch(rvh, (isPrimary ? 37.8f : 35.8f) * k, (isPrimary ? 22f : 18f) * k, (isPrimary ? 42.2f : 40.2f) * k, (isPrimary ? 14f : 12f) * k);
                    var rvl = rvh.gameObject.AddComponent<HorizontalLayoutGroup>();
                    rvl.spacing = 10f * k; rvl.childAlignment = TextAnchor.MiddleCenter;
                    rvl.childControlWidth = true; rvl.childControlHeight = false;
                    rvl.childForceExpandWidth = false; rvl.childForceExpandHeight = false;
                    // U-282 (UX 01/01 03:4x d): unified 26-28pt visible movie/ad icon matching Win +N and Continue Free +3 TNT
                    float gmPlaySz = Mathf.Clamp(39f * k, 38f, 39.5f);
                    var rpi = UI.Img("play", rvh, "ui-ic-white-play"); rpi.type = UnityEngine.UI.Image.Type.Simple; rpi.preserveAspect = true; rpi.raycastTarget = false;
                    var rpiLe = rpi.gameObject.AddComponent<LayoutElement>(); rpiLe.preferredWidth = gmPlaySz; rpiLe.preferredHeight = gmPlaySz;
                    var rpiOl = rpi.gameObject.AddComponent<CartoonOutline>(); rpiOl.outlineColor = rvOl; rpiOl.thickness = 1.6f * k; rpiOl.shadowDrop = 1.0f * k;
                    int rvFs = Mathf.Max(isPrimary ? 26 : 20, Mathf.RoundToInt((isPrimary ? 38f : 28f) * k));
                    var rvt = UI.CardTxt("lbl", rvh, "Free +1", rvFs, Color.white, TextAnchor.MiddleCenter, rvOl, (isPrimary ? 3.8f : 3.0f) * k, (isPrimary ? 1.8f : 1.4f) * k);
                    rvt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    rvt.rectTransform.sizeDelta = new Vector2((isPrimary ? 148f : 116f) * k, (isPrimary ? 48f : 38f) * k);
                    if (isPrimary) UISheenSweep.Attach(rvBtn.transform, 10f * k, 40f * k, 175f * k);
                }
                else
                {
                    var usedPill = UI.Img("rvUsed", rvWrap, "ui-k2-bar-track");
                    ApplyK1Slice(usedPill, k);
                    UI.Place(usedPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260f * k, 32f * k));
                    var ut = UI.CardTxt("t", usedPill.transform, "Used for this level", Mathf.Max(14, Mathf.RoundToInt(16f * k)), new Color(0.84f, 0.90f, 1f, 0.92f), TextAnchor.MiddleCenter);
                    UI.Stretch(ut.rectTransform, 10f * k, 2f * k, 10f * k, 2f * k);
                }
            };

            if (rvFirst)
            {
                buildRvSlot(true);
                buildBuySlot(false);
            }
            else
            {
                buildBuySlot(true);
                buildRvSlot(false);
            }

            // U-322(e): top-right red X already closes Get More -> drop redundant "Not Now" bottom text button
            Motion.ModalOpen(card.transform);
        }

        // ---------------------------------------------------------------- U-319: More Lives (works; its look is U-320's)
        // A Play with no life left for it (App.Gate; from = "home" / "chest" / "map" / "next" / "retry" / "skip" / "restart"), or the
        // Home pill while not full ("pill"). Shows the lives left and "Next life in 28:24" (LivesTicker), Refill (LivesConfig.
        // RefillCoins: full now; short of coins: the coin shortage card, back here after a pack) and Free +1 (a rewarded ad, only
        // when one is ready). A life got: the card closes and got runs (the Play that was tapped); ✕ stays where it was (closed).
        // Names kept for benches: moreLives, n, tm, refill, lifeAd, closeX.
        public static void MoreLives(string from, Action got, Action closed = null)
        {
            if (UI.root == null) return;
            var prev = UI.root.Find("moreLives");
            if (prev != null) { prev.name = "_oldMoreLives"; prev.gameObject.SetActive(false); UnityEngine.Object.Destroy(prev.gameObject); }
            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;
            int cost = LivesConfig.RefillCoins;
            GameClock.Read();
            int livesNow = Lives.Left(ref Save.D.lives, GameClock.Now);
            if (Services.Analytics != null) Services.Analytics.Event("lives_card", new Dictionary<string, object> { { "from", from ?? "" }, { "lives", livesNow } });

            var r = UI.Full("moreLives", UI.root); r.SetAsLastSibling();
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);
            GameObject botFade; BuildK1Backdrop(r, k, out botFade, 0.88f);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            RectTransform pillRt; var mlCoinTxt = BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(18f * k, 0f), out pillRt, showPlus: false, onPlus: null, k: k);

            var card = UI.Img("panel", col, "ui-k-card-blue");
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(396f * k, 460f * k));
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(24f * k), Mathf.RoundToInt(24f * k), Mathf.RoundToInt(70f * k), Mathf.RoundToInt(28f * k));
            vlg.spacing = (shortScr ? 12f : 14f) * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", card.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(40f * k));
            var hTxt = UI.CardTxt("t", header.transform, "More Lives", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * k, 2.0f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 22; hTxt.resizeTextMaxSize = hFs;
            UI.Stretch(hTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() =>
            {
                AudioMan.I.Sfx("tap");
                Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null);
                if (closed != null) closed();
            });

            // cream well: the big heart with the lives left on it, the time to the next life under it
            RectTransform wellContent;
            var well = BuildK0Well(card.transform, out wellContent, raysOffsetY: 16f * k, withRays: true, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 186f : 204f) * k;
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k), Mathf.RoundToInt(10f * k));
            wVlg.spacing = 8f * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;
            var artWrap = UI.Node("artWrap", wellContent);
            artWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = (shortScr ? 116f : 128f) * k;
            var heart = UI.Img("heart", artWrap, "ic-heart");
            heart.type = UnityEngine.UI.Image.Type.Simple; heart.preserveAspect = true; heart.raycastTarget = false;
            float heartSz = (shortScr ? 110f : 122f) * k;
            UI.Place(heart.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(heartSz, heartSz));
            UI.AddIconShadow(heart, -6f * k, 0.40f);
            int nFs = Mathf.Max(32, Mathf.RoundToInt(54f * k));
            var nTxt = UI.CardTxt("n", heart.transform, livesNow.ToString(), nFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#8B0E0A"), 4.0f * k, 2.0f * k);
            nTxt.raycastTarget = false;
            UI.Stretch(nTxt.rectTransform, 0f, 10f * k, 0f, 0f);
            int tmFs = Mathf.Max(16, Mathf.RoundToInt(22f * k));
            var tmTxt = UI.CardTxt("tm", wellContent, "", tmFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
            tmTxt.font = UI.bodyBold;
            tmTxt.resizeTextForBestFit = true; tmTxt.resizeTextMinSize = 14; tmTxt.resizeTextMaxSize = tmFs;
            tmTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f * k;
            var ticker = r.gameObject.AddComponent<LivesTicker>();
            ticker.n = nTxt; ticker.tm = tmTxt;
            ticker.Sync();

            Action<Action> gotLife = give =>
            {
                give();
                if (r != null) UnityEngine.Object.Destroy(r.gameObject);
                if (got != null) got();
            };

            // U-320 / F091: When short of coins AND rewarded ad is ready, promote Free +1 to primary green on top & demote Refill 900 to secondary blue below (matching Continue? / Get More).
            bool afford = Save.D.coins >= cost;
            bool hasRv = MockAds.RewardedAvailable();
            bool rvPrimary = !afford && hasRv;
            float priW = 336f * k, priH = (shortScr ? 96f : 106f) * k;
            float secW = 308f * k, secH = (shortScr ? 74f : 80f) * k;

            Action buildRefillBtn = () =>
            {
                bool isPri = !rvPrimary;
                float bw = isPri ? priW : secW, bhSz = isPri ? priH : secH;
                string btnSpr = isPri ? "ui-k-btn-green" : "ui-k-btn-blue";
                Color lblOl = isPri ? C.Hex("#0F5A06") : C.Hex("#0A3A80");
                var buyWrap = UI.Node("buyWrap", card.transform);
                buyWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = bhSz;
                var buy = UI.Btn("refill", buyWrap, btnSpr, null, 0, () =>
                {
                    AudioMan.I.Sfx("tap");
                    GameClock.Read();
                    // a life came back while the card was open: a Play goes on free; from the Home pill, full = nothing to buy
                    bool nothingToBuy = from == "pill" ? Lives.SecsToNext(ref Save.D.lives, GameClock.Now) <= 0 : !Lives.Blocks(ref Save.D.lives, Save.D.level, GameClock.Now);
                    if (nothingToBuy) { gotLife(() => { }); return; }
                    if (Save.D.coins < cost)
                    {
                        CoinShortage(cost, "Lives", () =>
                        {
                            if (r != null) { r.gameObject.SetActive(false); UnityEngine.Object.Destroy(r.gameObject); }
                            MoreLives(from, got, closed);
                        }, col.gameObject, () => { if (mlCoinTxt != null) mlCoinTxt.text = Save.D.coins.ToString("N0"); });
                        return;
                    }
                    gotLife(() =>
                    {
                        if (App.I != null) App.I.SettleTry();   // the open try's life goes first (its event), then all come back
                        GameClock.Read();
                        int was = Lives.Left(ref Save.D.lives, GameClock.Now);
                        Save.D.coins -= cost; Lives.Refill(ref Save.D.lives); Save.Write();
                        Economy.TrackCoins(-cost, "lives_refill");
                        if (Services.Analytics != null) Services.Analytics.Event("lives_refill", new Dictionary<string, object> { { "coins", cost }, { "lives", was } });
                        AudioMan.I.Sfx("coin");
                        UI.Toast("Lives full!");
                    });
                });
                var buyBg = buy.targetGraphic as UnityEngine.UI.Image; if (buyBg != null) ApplyK1Slice(buyBg, k, isPri ? 1f : 1.38f);
                UI.Place((RectTransform)buy.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(bw, bhSz));
                var bh = UI.Node("content", buy.transform);
                UI.Stretch(bh, (isPri ? 40f : 34f) * k, (isPri ? 22f : 18f) * k, (isPri ? 40f : 34f) * k, (isPri ? 14f : 12f) * k);
                var hlg = bh.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = (isPri ? 10f : 8f) * k; hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.childControlWidth = true; hlg.childControlHeight = false; hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
                int lblFs = Mathf.Max(isPri ? 24 : 20, Mathf.RoundToInt((isPri ? 34f : 26f) * k));
                Color costOl = afford ? lblOl : C.Hex("#8B0E0A");
                var lbl = UI.CardTxt("lbl", bh, "Refill", lblFs, Color.white, TextAnchor.MiddleCenter, lblOl, (isPri ? 3.6f : 2.8f) * k, (isPri ? 1.8f : 1.3f) * k);
                lbl.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                lbl.rectTransform.sizeDelta = new Vector2((isPri ? 110f : 84f) * k, (isPri ? 48f : 36f) * k);
                float coinSz = (isPri ? 40f : 32f) * k;
                var ci = UI.Img("c", bh, "ic-coin-gold"); ci.type = UnityEngine.UI.Image.Type.Simple; ci.preserveAspect = true; ci.raycastTarget = false;
                var ciLe = ci.gameObject.AddComponent<LayoutElement>(); ciLe.preferredWidth = coinSz; ciLe.preferredHeight = coinSz;
                int costFs = Mathf.Max(isPri ? 24 : 20, Mathf.RoundToInt((isPri ? 36f : 28f) * k));
                var ct = UI.CardTxt("cost", bh, cost.ToString("N0"), costFs, afford ? Color.white : C.Hex("#FF4A4A"), TextAnchor.MiddleCenter, costOl, (isPri ? 3.6f : 2.8f) * k, (isPri ? 1.8f : 1.3f) * k);
                ct.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                ct.rectTransform.sizeDelta = new Vector2((isPri ? 90f : 72f) * k, (isPri ? 48f : 36f) * k);
                if (afford && isPri) UISheenSweep.Attach(buy.transform, 10f * k, 40f * k, 175f * k);
            };

            Action buildRvBtn = () =>
            {
                if (!hasRv) return;
                bool isPri = rvPrimary;
                float bw = isPri ? priW : secW, bhSz = isPri ? priH : secH;
                string btnSpr = isPri ? "ui-k-btn-green" : "ui-k-btn-blue";
                Color rvOl = isPri ? C.Hex("#0F5A06") : C.Hex("#0A3A80");
                var rvWrap = UI.Node("rvWrap", card.transform);
                rvWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = bhSz;
                bool rvBusy = false;
                var rvBtn = UI.Btn("lifeAd", rvWrap, btnSpr, null, 0, () =>
                {
                    if (rvBusy) return;
                    rvBusy = true;
                    MockAds.ShowRewarded("life_free", "+1 Life", ok =>
                    {
                        rvBusy = false;
                        if (!ok) { UI.Toast("Watch full ad for +1 Life"); return; }
                        gotLife(() =>
                        {
                            if (App.I != null) App.I.SettleTry();
                            GameClock.Read();
                            Lives.AddOne(ref Save.D.lives, GameClock.Now); Save.Write();
                            if (Services.Analytics != null) Services.Analytics.Event("life_ad", new Dictionary<string, object> { { "lives", Lives.Left(ref Save.D.lives, GameClock.Now) } });
                            AudioMan.I.Sfx("coin");
                            UI.Toast("+1 Life!");
                        });
                    });
                });
                var rIm = rvBtn.targetGraphic as UnityEngine.UI.Image; if (rIm != null) ApplyK1Slice(rIm, k, isPri ? 1f : 1.38f);
                UI.Place((RectTransform)rvBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(bw, bhSz));
                var rvh = UI.Node("content", rvBtn.transform);
                // F122 (R5-S8): -2.2*k optical shift matches GetMore Free +1 compensating ui-ic-white-play 11.5% left pad
                UI.Stretch(rvh, (isPri ? 37.8f : 35.8f) * k, (isPri ? 22f : 18f) * k, (isPri ? 42.2f : 40.2f) * k, (isPri ? 14f : 12f) * k);
                var rvl = rvh.gameObject.AddComponent<HorizontalLayoutGroup>();
                rvl.spacing = 10f * k; rvl.childAlignment = TextAnchor.MiddleCenter;
                rvl.childControlWidth = true; rvl.childControlHeight = false;
                rvl.childForceExpandWidth = false; rvl.childForceExpandHeight = false;
                float playSz = isPri ? Mathf.Clamp(44f * k, 42f, 46f) : Mathf.Clamp(39f * k, 38f, 39.5f);
                var rpi = UI.Img("play", rvh, "ui-ic-white-play"); rpi.type = UnityEngine.UI.Image.Type.Simple; rpi.preserveAspect = true; rpi.raycastTarget = false;
                var rpiLe = rpi.gameObject.AddComponent<LayoutElement>(); rpiLe.preferredWidth = playSz; rpiLe.preferredHeight = playSz;
                var rpiOl = rpi.gameObject.AddComponent<CartoonOutline>(); rpiOl.outlineColor = rvOl; rpiOl.thickness = 1.6f * k; rpiOl.shadowDrop = 1.0f * k;
                int rvFs = Mathf.Max(isPri ? 24 : 20, Mathf.RoundToInt((isPri ? 34f : 28f) * k));
                var rvt = UI.CardTxt("lbl", rvh, "Free +1", rvFs, Color.white, TextAnchor.MiddleCenter, rvOl, (isPri ? 3.6f : 3.0f) * k, (isPri ? 1.8f : 1.4f) * k);
                rvt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                rvt.rectTransform.sizeDelta = new Vector2((isPri ? 132f : 116f) * k, (isPri ? 48f : 38f) * k);
                if (isPri) UISheenSweep.Attach(rvBtn.transform, 10f * k, 40f * k, 175f * k);
            };

            if (rvPrimary) { buildRvBtn(); buildRefillBtn(); }
            else { buildRefillBtn(); buildRvBtn(); }

            Motion.ModalOpen(card.transform);
        }

        // U-320(4): Short <= 0.55 s "-1" heart break cue on Lose Step 2 (L20+), respecting Reduce Motion
        static void SpawnLifeLossCue(RectTransform host, float k)
        {
            if (host == null) return;
            var cue = UI.Node("lifeLossCue", host);
            // F120: widen cue & separate heart right edge (0*k) from "-1" left edge (+8*k) so outline never collides into heart lobe
            UI.Place(cue, new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(136f * k, 64f * k));
            cue.SetAsLastSibling();
            var cg = cue.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false; cg.interactable = false;

            var heart = UI.Img("heart", cue, "ic-heart", C.Hex("#E84048"));
            heart.type = UnityEngine.UI.Image.Type.Simple; heart.preserveAspect = true; heart.raycastTarget = false;
            UI.Place(heart.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-26f * k, 0f), new Vector2(52f * k, 52f * k));

            int fs = Mathf.Max(22, Mathf.RoundToInt(30f * k));
            var txt = UI.CardTxt("t", cue, "-1", fs, C.Hex("#FF6666"), TextAnchor.MiddleLeft, C.Hex("#5A080C"), 3.0f * k, 1.4f * k);
            txt.raycastTarget = false;
            UI.Place(txt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(36f * k, 0f), new Vector2(56f * k, 44f * k));

            bool rm = Save.D != null && Save.D.rm;
            UI.Run(LifeLossCueRoutine(cue, heart.rectTransform, cg, k, rm));
        }

        static IEnumerator LifeLossCueRoutine(RectTransform cue, RectTransform heart, CanvasGroup cg, float k, bool rm)
        {
            const float dur = 0.55f;
            float elapsed = 0f;
            while (elapsed < dur && cue != null && cg != null)
            {
                float u = Mathf.Clamp01(elapsed / dur);
                if (!rm)
                {
                    // Brief crack shake in first 0.20 s, then drift downward and fade cleanly
                    float shake = u < 0.36f ? Mathf.Sin(u * 28f) * (1f - u / 0.36f) * 6f * k : 0f;
                    float drop = u > 0.30f ? -((u - 0.30f) / 0.70f) * 28f * k : 0f;
                    cue.anchoredPosition = new Vector2(shake, drop);
                    if (heart != null) heart.localRotation = Quaternion.Euler(0f, 0f, u > 0.25f ? -18f * ((u - 0.25f) / 0.75f) : shake * 1.4f);
                }
                cg.alpha = u < 0.55f ? 1f : Mathf.Clamp01(1f - (u - 0.55f) / 0.45f);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            if (cue != null) UnityEngine.Object.Destroy(cue.gameObject);
        }

        // U-262(2) + U-274 UX (3) + U-278(3) + U-279: K1 streak loss warning ("Lose Your Streak?" + "N wins in a row" + reward + "Go Back" / "Give Up Streak"; hides underlying card so no X peeks behind)
        // U-312(a): its own ✕ (top right, as the pause card's) goes back to the card it hid
        static void StreakWarn(RectTransform host, int n, Action go, GameObject hideStage = null, GameObject hideHold = null, Action onPlayOn = null)
        {
            if (hideStage != null) hideStage.SetActive(false);
            if (hideHold != null) hideHold.SetActive(false);
            Action restoreBehind = () =>
            {
                if (hideStage != null) hideStage.SetActive(true);
                if (hideHold != null) hideHold.SetActive(true);
            };

            float k = K1Scale();
            var r = UI.Full("streakWarn", host); r.SetAsLastSibling();
            if (hideStage != null)
                UI.Blocker(r, new Color(3f / 255f, 5f / 255f, 14f / 255f, 0.08f));
            else
                BuildK1Backdrop(r, k, out _, 0.90f);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            var card = UI.Img("p", col, "ui-k-card-blue");
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -12f * k), new Vector2(396f * k, 400f * k));
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(26f * k), Mathf.RoundToInt(26f * k), Mathf.RoundToInt(74f * k), Mathf.RoundToInt(36f * k));
            vlg.spacing = 16f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", card.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple;
            header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(26, Mathf.RoundToInt(40f * k));
            var hTxt = UI.CardTxt("t", header.transform, "Lose Your Streak?", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * k, 2.0f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 24; hTxt.resizeTextMaxSize = hFs;
            // U-312(a): the title keeps clear of the ✕ below (its circle starts ~66 pt left of the card's right edge, the ribbon is 8 pt
            // wider than the card on each side): the same side margin left and right so the title stays centred on the ribbon.
            // One line (build 01/01 18:5x: with the 80 pt margins it wrapped in two at full size, the second line on the ribbon's
            // lip): CardTxt lets lines overflow down, so best fit never had to shrink; Truncate makes it fit the box, and the box is
            // 56 k high around the same centre (64 k under the ribbon's top), too low for two lines over the min size
            hTxt.verticalOverflow = VerticalWrapMode.Truncate;
            UI.Stretch(hTxt.rectTransform, 80f * k, 36f * k, 80f * k, 26f * k);

            // U-312(a) (F040): the card's ✕ goes back to the card under it (Continue?, or the pause card) whatever the wallet. With
            // >= 900 coins the green button is Play On, so this is the way back to the free ad and Hold to See: nothing is spent, the
            // try goes on, as Keep Playing does. The pause card's ✕ in the same corner; named "closeX" so Android Back (App.CloseX)
            // takes it too (before, Back did nothing on this card).
            bool keepUsed = false;
            float xSz = Mathf.Max(52f, 88f * k);
            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(xSz, xSz), new Vector2(1f, 1f));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() =>
            {
                if (keepUsed) return;
                keepUsed = true;
                AudioMan.I.Sfx("tap");
                Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null);
                restoreBehind();
            });

            // U-284(4)&(D) + U-296(2): Center StreakWarn lines inside cream well (>= 12 pt top/bottom margin, exact 6 pt gap; fix 100px coin minHeight trap)
            var well = BuildK0Well(card.transform, out var wellContent, raysOffsetY: 0f, withRays: true, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = 122f * k;
            UI.Stretch(wellContent, 10f * k, 8f * k, 10f * k, 8f * k);
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(8f * k), Mathf.RoundToInt(8f * k), 0, 0);
            wVlg.spacing = 6f; wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            string rowStr = n == 1 ? "<color=#E02A22>1 win</color> in a row" : "<color=#E02A22>" + n + " wins</color> in a row";
            int t1Fs = Mathf.Max(20, Mathf.RoundToInt(28f * k));
            var t1 = UI.CardTxt("t1", wellContent, rowStr, t1Fs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
            t1.verticalOverflow = VerticalWrapMode.Truncate;
            t1.resizeTextForBestFit = true; t1.resizeTextMinSize = 18; t1.resizeTextMaxSize = t1Fs;
            var t1Le = t1.gameObject.AddComponent<LayoutElement>();
            t1Le.minHeight = t1Le.preferredHeight = 32f * k; t1Le.flexibleHeight = 0f;

            // Compute next milestone (3 / 5 / 7) and coin reward directly from Streak / StreakConfig
            int nextAt = Streak.NextChest(Save.D.shop.streak);
            int nextCoins = 0, moreWins = 0;
            if (nextAt > 0)
            {
                int ci = Array.IndexOf(StreakConfig.ChestAt, nextAt);
                if (ci >= 0 && ci < StreakConfig.ChestCoins.Length) nextCoins = StreakConfig.ChestCoins[ci];
                moreWins = Mathf.Max(1, nextAt - Save.D.shop.streak.step);
            }

            if (nextCoins > 0)
            {
                var rewRow = UI.Node("rewRow", wellContent);
                rewRow.sizeDelta = new Vector2(0f, 34f * k);
                var rewLe = rewRow.gameObject.AddComponent<LayoutElement>();
                rewLe.minHeight = rewLe.preferredHeight = 34f * k; rewLe.flexibleHeight = 0f;
                var rHlg = rewRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                rHlg.spacing = 7f * k; rHlg.childAlignment = TextAnchor.MiddleCenter;
                rHlg.childControlWidth = true; rHlg.childControlHeight = true;
                rHlg.childForceExpandWidth = false; rHlg.childForceExpandHeight = false;
                var coinIc = UI.Img("ic", rewRow, "ic-coin-gold");
                coinIc.type = UnityEngine.UI.Image.Type.Simple; coinIc.preserveAspect = true; coinIc.raycastTarget = false;
                coinIc.rectTransform.sizeDelta = new Vector2(30f * k, 30f * k);
                var cLe = coinIc.gameObject.AddComponent<LayoutElement>();
                cLe.minWidth = cLe.preferredWidth = 30f * k; cLe.minHeight = cLe.preferredHeight = 30f * k;
                string winWord = moreWins == 1 ? " more win: +" : " more wins: +";
                var t2 = UI.CardTxt("t2", rewRow, moreWins + winWord + nextCoins, Mathf.Max(18, Mathf.RoundToInt(24f * k)), C.Hex("#B84404"), TextAnchor.MiddleCenter);
                t2.verticalOverflow = VerticalWrapMode.Truncate;
                t2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                var t2Le = t2.gameObject.AddComponent<LayoutElement>();
                t2Le.minHeight = t2Le.preferredHeight = 32f * k;
            }
            else
            {
                var t2 = UI.CardTxt("t2", wellContent, "Continue this level to keep it.", Mathf.Max(16, Mathf.RoundToInt(21f * k)), C.Hex("#2D4A82"), TextAnchor.MiddleCenter);
                t2.verticalOverflow = VerticalWrapMode.Truncate;
                var t2Le = t2.gameObject.AddComponent<LayoutElement>();
                t2Le.minHeight = t2Le.preferredHeight = 30f * k; t2Le.flexibleHeight = 0f;
            }

            float priBtnW = 342f * k, priBtnH = 118f * k;
            var keepWrap = UI.Node("keepWrap", card.transform);
            keepWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = priBtnH;
            // U-288(1) (Khai 31/12 19:2x): enough coins -> the green button is "Play On [coin] 900" and continues right away through the
            // Continue card's own path (onPlayOn = onRescue: Game.DoRescue debits 900 once and drops the Lose card, so a double tap is a
            // no-op). Short of coins (or no onPlayOn) -> "Keep Playing" as before: back to the Continue card.
            bool playOn = onPlayOn != null && Save.D.coins >= Economy.RescueCost;
            var keep = UI.Btn("keep", keepWrap, "ui-k-btn-green", null, 0, () =>
            {
                if (keepUsed) return;
                keepUsed = true;
                AudioMan.I.Sfx("tap");
                Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null);
                restoreBehind();
                if (playOn && Save.D.coins >= Economy.RescueCost) onPlayOn();
            });
            if (keep.targetGraphic is UnityEngine.UI.Image kIm) ApplyK1Slice(kIm, k);
            UI.Place((RectTransform)keep.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(priBtnW, priBtnH));
            int keepFs = Mathf.Max(26, Mathf.RoundToInt(40f * k));
            if (playOn)
            {
                bool shortSw = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;
                // F118 (LEAD-2 / F103 parity): match Continue? Play On 900 proportions so side padding >= 12% on both 1320 and 1080
                var kRow = UI.Node("row", keep.transform); UI.Stretch(kRow, 42f * k, 22f * k, 42f * k, 14f * k);
                var kHlg = kRow.gameObject.AddComponent<HorizontalLayoutGroup>();
                kHlg.spacing = 7f * k; kHlg.childAlignment = TextAnchor.MiddleCenter;
                kHlg.childControlWidth = true; kHlg.childControlHeight = false;
                kHlg.childForceExpandWidth = false; kHlg.childForceExpandHeight = false;
                int poFs = Mathf.Max(22, Mathf.RoundToInt((shortSw ? 32f : 35f) * k));
                var po1 = UI.CardTxt("t1", kRow, "Play On", poFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.4f * k, 1.5f * k);
                po1.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                po1.rectTransform.sizeDelta = new Vector2(114f * k, 42f * k);
                float poCoinSz = (shortSw ? 38f : 42f) * k;
                var poC = UI.Img("c", kRow, "ic-coin-gold"); poC.type = UnityEngine.UI.Image.Type.Simple; poC.preserveAspect = true; poC.raycastTarget = false;
                var poCLe = poC.gameObject.AddComponent<LayoutElement>(); poCLe.preferredWidth = poCoinSz; poCLe.preferredHeight = poCoinSz;
                var po2 = UI.CardTxt("t2", kRow, Economy.RescueCost.ToString("N0"), poFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 3.4f * k, 1.5f * k);
                po2.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                po2.rectTransform.sizeDelta = new Vector2(60f * k, 42f * k);
                UISheenSweep.Attach(keep.transform, 10f * k, 44f * k, 180f * k);
            }
            else
            {
                var kt = UI.CardTxt("t", keep.transform, "Keep Playing", keepFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.0f * k, 2.0f * k);
                kt.resizeTextForBestFit = true; kt.resizeTextMinSize = 22; kt.resizeTextMaxSize = keepFs;
                UI.Stretch(kt.rectTransform, 42f * k, 22f * k, 42f * k, 14f * k);
            }

            var noWrap = UI.Node("giveUpWrap", card.transform);
            noWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 78f * k;
            var no = UI.Btn("giveUp", noWrap, "ui-k-btn-blue", null, 0, () =>
            {
                AudioMan.I.Sfx("tap");
                Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null);
                restoreBehind();
                go?.Invoke();
            });
            if (no.targetGraphic is UnityEngine.UI.Image nIm) ApplyK1Slice(nIm, k, 1.38f);
            UI.Place((RectTransform)no.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(308f * k, 78f * k));
            var nt = UI.CardTxt("t", no.transform, "Give Up Streak", Mathf.Max(18, Mathf.RoundToInt(25f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0A3A80"), 2.8f * k, 1.4f * k);
            UI.Stretch(nt.rectTransform, 38f * k, 18f * k, 38f * k, 12f * k);
            Motion.ModalOpen(card.transform);
        }

        // U-262(1): the smallest coin pack the store can sell that covers a shortfall; null when nothing is short or none covers it
        internal static IapDef CoinPackFor(int shortfall)
        {
            if (shortfall <= 0) return null;
            for (int i = 0; i < Iap.Coins.Length; i++)
                if (Iap.Coins[i].coins >= shortfall && Store.Sellable(Iap.Coins[i].id)) return Iap.Coins[i];
            return null;
        }

        // ---------------------------------------------------------------- U-145 / U-281: K2 Coin Shortage modal (preserves coinShortage + shortagePack/in/info/amt for iap.cs!)
        public static void CoinShortage(int cost, string itemName, Action onReturn) => CoinShortage(cost, itemName, onReturn, null, null);

        internal static void CoinShortage(int cost, string itemName, Action onReturn, GameObject hideBehind, Action onRestoreBehind = null)
        {
            if (UI.root == null) return;
            var prev = UI.root.Find("coinShortage");
            if (prev != null) { prev.name = "_oldShortage"; prev.gameObject.SetActive(false); UnityEngine.Object.Destroy(prev.gameObject); }

            // U-358: Do not open CoinShortage (or show a bogus "Need 1 coins") when wallet already covers cost
            int shortfall = cost - Save.D.coins;
            if (shortfall <= 0) return;
            IapDef pickPack = Iap.Coins[Iap.Coins.Length - 1];
            int pickIdx = Iap.Coins.Length - 1;
            // U-229: smallest pack the store can sell that covers the shortfall, else the biggest sellable one
            int lastSellable = -1;
            for (int i = 0; i < Iap.Coins.Length; i++)
            {
                if (!Store.Sellable(Iap.Coins[i].id)) continue;
                lastSellable = i;
                if (Iap.Coins[i].coins >= shortfall) { pickPack = Iap.Coins[i]; pickIdx = i; lastSellable = -2; break; }
            }
            if (lastSellable >= 0) { pickPack = Iap.Coins[lastSellable]; pickIdx = lastSellable; }

            GameClock.Read();
            bool dailyReady = DailyGift7.CanClaim(ref Save.D.shop.gift, GameClock.Day);
            int dailyStep = DailyGift7.NextStep(Save.D.shop.gift);
            var dailyPrev = DailyGift7.Preview(dailyStep, Screens.PickDailyBoosterPublic());
            bool showDaily = dailyReady && dailyPrev.coins > 0;

            Economy.TrackOfferView(pickPack.id, "coin_shortage");

            float k = K1Scale();
            bool shortScr = UI.Size.y / Mathf.Max(1f, UI.Size.x) < 1.95f;

            var r = UI.Full("coinShortage", UI.root); r.SetAsLastSibling();
            if (Screens.I != null) Screens.I.HideBackdropHudForModal(r.gameObject);
            if (hideBehind != null)
            {
                r.gameObject.AddComponent<ModalHideBehind>().Bind(hideBehind, onRestoreBehind);
                UI.Blocker(r, new Color(3f / 255f, 5f / 255f, 14f / 255f, 0.08f));
            }
            else
            {
                BuildK1Backdrop(r, k, out _, 0.88f);
            }
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            // Top-left K1 coin pill
            float coinTopY = shortScr ? 12f * k : Mathf.Max(14f, 54f * k - UI.TopSafeCss);
            var top = UI.Node("top", col);
            top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1);
            top.anchoredPosition = new Vector2(0, -coinTopY); top.sizeDelta = new Vector2(0, 52f * k);
            BuildK0CoinPill(top, new Vector2(0f, 0.5f), new Vector2(18f * k, 0f), out _, showPlus: false, onPlus: null, k: k);

            var card = UI.Img("panel", col, "ui-k-card-blue");
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            // U-356: match standard 388*k modal width (was 408*k) so blue card, gold rim & closeX never touch screen edges at 1320/1080/750
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(388f * k, 420f * k));

            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(Mathf.RoundToInt(14f * k), Mathf.RoundToInt(14f * k), Mathf.RoundToInt(70f * k), Mathf.RoundToInt(26f * k));
            vlg.spacing = 12f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var header = UI.Img("ribbon", card.transform, "ui-k-header-blue");
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(396f * k, 114f * k), new Vector2(0.5f, 1f));
            int hFs = Mathf.Max(24, Mathf.RoundToInt(36f * k));
            var hTxt = UI.CardTxt("t", header.transform, "Need More Coins", hFs, Color.white, TextAnchor.MiddleCenter, C.Hex("#0A2358"), 4.0f * k, 2.0f * k);
            hTxt.resizeTextForBestFit = true; hTxt.resizeTextMinSize = 19; hTxt.resizeTextMaxSize = hFs;
            // VI-TRI #7: wide right clearance so title never touches X; align X horizontally with other 388-396*k modals
            UI.Stretch(hTxt.rectTransform, 36f * k, 24f * k, 64f * k, 14f * k);

            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1, 1), new Vector2(4f * k, 53f * k), new Vector2(84f * k, 84f * k), new Vector2(1, 1));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); Motion.ModalClose(r != null ? r.gameObject : null, card != null ? card.transform : null); });

            // U-296(2): Cream well centered cleanly (>= 12 pt top/bottom margin, exact 6 pt gap between lines; fix 100px balIc minHeight trap)
            var well = BuildK0Well(card.transform, out var wellContent, raysOffsetY: 0f, withRays: false, k: k);
            well.gameObject.AddComponent<LayoutElement>().preferredHeight = 104f * k;
            UI.Stretch(wellContent, 10f * k, 8f * k, 10f * k, 8f * k);
            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(8f * k), Mathf.RoundToInt(8f * k), 0, 0);
            wVlg.spacing = 6f; wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            int headFs = Mathf.Max(20, Mathf.RoundToInt(25f * k));
            string needStr = shortfall == 1 ? "Need 1 coin" : "Need " + shortfall.ToString("N0") + " coins";
            var head = UI.CardTxt("shortfall", wellContent, needStr, headFs, C.Hex("#C81E14"), TextAnchor.MiddleCenter);
            head.verticalOverflow = VerticalWrapMode.Truncate;
            head.resizeTextForBestFit = true; head.resizeTextMinSize = 16; head.resizeTextMaxSize = headFs;
            var headLe = head.gameObject.AddComponent<LayoutElement>();
            headLe.minHeight = headLe.preferredHeight = 28f * k; headLe.flexibleHeight = 0f;

            var balRow = UI.Node("balRow", wellContent);
            var balRowLe = balRow.gameObject.AddComponent<LayoutElement>();
            balRowLe.minHeight = balRowLe.preferredHeight = 24f * k; balRowLe.flexibleHeight = 0f;
            var balH = balRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            balH.spacing = 6f * k; balH.childAlignment = TextAnchor.MiddleCenter;
            balH.childControlWidth = true; balH.childControlHeight = true;
            balH.childForceExpandWidth = false; balH.childForceExpandHeight = false;
            var balIc = UI.Img("ic", balRow, "ic-coin-gold"); balIc.type = UnityEngine.UI.Image.Type.Simple; balIc.preserveAspect = true; balIc.raycastTarget = false;
            balIc.rectTransform.sizeDelta = new Vector2(22f * k, 22f * k);
            var balIcLe = balIc.gameObject.AddComponent<LayoutElement>();
            balIcLe.minWidth = balIcLe.preferredWidth = 22f * k; balIcLe.minHeight = balIcLe.preferredHeight = 22f * k;
            string balStr = Save.D.coins.ToString("N0") + " / " + cost.ToString("N0");
            int balFs = Mathf.Max(16, Mathf.RoundToInt(18f * k));
            var balTxt = UI.CardTxt("t", balRow, balStr, balFs, C.Hex("#17357D"), TextAnchor.MiddleCenter);
            balTxt.font = UI.bodyBold;
            balTxt.verticalOverflow = VerticalWrapMode.Truncate;
            balTxt.resizeTextForBestFit = true; balTxt.resizeTextMinSize = 14; balTxt.resizeTextMaxSize = balFs;
            balTxt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var balTxtLe = balTxt.gameObject.AddComponent<LayoutElement>();
            balTxtLe.minHeight = balTxtLe.preferredHeight = 22f * k;

            // Option 1: Smallest Coin Pack covering the shortfall (K2 single-item card; preserves exact shortagePack/in/info/amt path for iap.cs!)
            if (Store.Sellable(pickPack.id))   // U-228: not when the store can't sell it (release build without IAP)
            {
                var packCard = UI.Img("shortagePack", card.transform, "ui-k2-shop-one-orange");
                ApplyK1Slice(packCard, k);
                AttachK2Stripes(packCard.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                packCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 128f * k;
                var pin = UI.Node("in", packCard.transform); UI.Stretch(pin, 20f * k, 26f * k, 20f * k, 16f * k);

                var pTile = BuildK2ItemTile(pin, "tile", Screens.CoinPackSprite(pickIdx), null, k, iconSz: 52f * k);
                UI.Place(pTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(64f * k, 66f * k), new Vector2(0, 0.5f));

                // F081: widen long-currency price button (e.g. "1.234.000 ₫") so label keeps >= 14 pt & >= 12% side padding
                string priceStr = Store.Price(pickPack.id);
                float btnW = (priceStr != null && priceStr.Length > 7 ? 132f : 112f) * k;
                var pInfo = UI.Node("info", pin); UI.Stretch(pInfo, 70f * k, 2f * k, btnW + 6f * k, 2f * k);
                var pVlg = pInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                pVlg.spacing = 2f * k; pVlg.childAlignment = TextAnchor.MiddleLeft;
                pVlg.childControlWidth = true; pVlg.childControlHeight = true;
                pVlg.childForceExpandWidth = true; pVlg.childForceExpandHeight = false;
                int amtFs = Mathf.Max(16, Mathf.RoundToInt(19f * k));
                var pAmt = UI.CardTxt("amt", pInfo, "+" + pickPack.coins.ToString("N0") + " Coins", amtFs, Color.white, TextAnchor.MiddleLeft, C.Hex("#6E2D04"), 2.2f * k, 1.0f * k);
                pAmt.verticalOverflow = VerticalWrapMode.Truncate;
                pAmt.resizeTextForBestFit = true; pAmt.resizeTextMinSize = 14; pAmt.resizeTextMaxSize = amtFs;
                pAmt.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f * k;
                var pSub = UI.CardTxt("sub", pInfo, pickPack.name, Mathf.Max(15, Mathf.RoundToInt(16f * k)), C.Hex("#FFF3C4"), TextAnchor.MiddleLeft, C.Hex("#6E2D04"), 1.6f * k, 0.8f * k);
                pSub.font = UI.bodyBold;
                pSub.verticalOverflow = VerticalWrapMode.Truncate;
                pSub.resizeTextForBestFit = true; pSub.resizeTextMinSize = 13; pSub.resizeTextMaxSize = pSub.fontSize;
                pSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f * k;

                string rewSummary = "+" + pickPack.coins.ToString("N0") + " Coins";
                var buyBtn = BuildK2PriceBtn(pin, "buyCoinPack", priceStr, k, btnW, 60f * k, () =>
                {
                    AudioMan.I.Sfx("tap");
                    BuyInline(r, pickPack.id, pickPack.name, rewSummary, () =>
                    {
                        AudioMan.I.Sfx("coin"); Services.Haptics.Play("upgrade");
                        UI.Toast((Store.Live ? "" : "[Mock] ") + "+" + pickPack.coins.ToString("N0") + " Coins!");
                        if (r != null) { r.gameObject.SetActive(false); UnityEngine.Object.Destroy(r.gameObject); }
                        onReturn?.Invoke();
                    });
                });
                UISheenSweep.Attach(buyBtn.transform, 6f * k, 28f * k, 86f * k);
            }
            else if (Store.Waiting)   // U-240(4): the store has no prices yet: one line, not an empty gap
            {
                var wait = UI.CardTxt("storeWait", card.transform, Store.WaitLine, Mathf.Max(16, Mathf.RoundToInt(18f * k)), Color.white, TextAnchor.MiddleCenter);
                wait.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f * k;
            }

            // Option 2 (conditional): Unclaimed Daily Gift if it grants coins today
            if (showDaily)
            {
                var dCard = UI.Img("shortageDaily", card.transform, "ui-k2-shop-one-blue");
                ApplyK1Slice(dCard, k);
                AttachK2Stripes(dCard.transform, k, 6f * k, 13f * k, 6f * k, 3f * k);
                dCard.gameObject.AddComponent<LayoutElement>().preferredHeight = 122f * k;
                var din = UI.Node("in", dCard.transform); UI.Stretch(din, 20f * k, 26f * k, 20f * k, 16f * k);

                var dTile = BuildK2ItemTile(din, "tile", "ic-daily", null, k, iconSz: 52f * k);
                UI.Place(dTile.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(64f * k, 66f * k), new Vector2(0, 0.5f));

                // F081: align Daily Gift button width with USD pack button & match compact Shop Daily Gift subtitle format
                float dBtnW = 112f * k;
                var dInfo = UI.Node("info", din); UI.Stretch(dInfo, 70f * k, 2f * k, dBtnW + 6f * k, 2f * k);
                var dVlg = dInfo.gameObject.AddComponent<VerticalLayoutGroup>();
                dVlg.spacing = 2f * k; dVlg.childAlignment = TextAnchor.MiddleLeft;
                dVlg.childControlWidth = true; dVlg.childControlHeight = true;
                dVlg.childForceExpandWidth = true; dVlg.childForceExpandHeight = false;
                var dHead = UI.CardTxt("nm", dInfo, "Daily Gift", Mathf.Max(16, Mathf.RoundToInt(20f * k)), Color.white, TextAnchor.MiddleLeft, C.Hex("#0A2358"), 2.4f * k, 1.1f * k);
                dHead.verticalOverflow = VerticalWrapMode.Truncate;
                dHead.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f * k;
                var dSub = UI.CardTxt("sub", dInfo, "Day " + dailyStep + "/7 · +" + dailyPrev.coins.ToString("N0"), Mathf.Max(15, Mathf.RoundToInt(16f * k)), C.Hex("#FFE27A"), TextAnchor.MiddleLeft, C.Hex("#0A2358"), 1.6f * k, 0.8f * k);
                dSub.font = UI.bodyBold;
                dSub.verticalOverflow = VerticalWrapMode.Truncate;
                dSub.resizeTextForBestFit = true; dSub.resizeTextMinSize = 13; dSub.resizeTextMaxSize = dSub.fontSize;
                dSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f * k;

                BuildK2PriceBtn(din, "claimDailyShortage", "Free", k, dBtnW, 56f * k, () =>
                {
                    var got = Screens.ClaimDailyGiftNow();
                    if (!got.Any) { UI.Toast("Claimed today — see you tomorrow!"); return; }
                    UI.Toast("Daily Gift: +" + got.coins.ToString("N0") + " Coins!");
                    if (r != null) { r.gameObject.SetActive(false); UnityEngine.Object.Destroy(r.gameObject); }
                    if (Save.D.coins >= cost) onReturn?.Invoke();
                    else CoinShortage(cost, itemName, onReturn, hideBehind, onRestoreBehind);
                });
            }

            // U-322(e): top-right red X already closes CoinShortage -> drop redundant "Not Now" text button
            Motion.ModalOpen(card.transform);
        }

        // ---------------------------------------------------------------- pre-level booster pick (U-23a, web main/prelevel.js)
        // Before a Hard / Boss level: "Hard Level N" / "Boss Level N", "Pick Your Boosters", the 3 tray boosters as round tiles
        // (owned count, "+" when 0 = Get more, locked = lock + "Lv.N", picked = gold tile + check), one PLAY, ✕ (nothing spent).
        // No teach hand (U-362).
        // onPlay gets the picked keys (spent by Game.PrePaid at the level start); ✕ calls onClose. Layout = logic skeleton:
        // the look (U-23 visual) is Gemini's.
        // U-277: hasKeep false (no blue building on the level) = no Safety Net tile; the other tiles close up and centre.
        public static IEnumerator PreLevel(int levelN, bool boss, Action<List<string>> onPlay, Action onClose, bool hasKeep = true)
        {
            bool done = false, closed = false;
            var picks = new List<string>();
            var tiles = new List<BoosterDef>();
            foreach (var b in Boosters.Pick) if (hasKeep || b.key != "net") tiles.Add(b);   // U-263: +3 TNT is a tile here too
            // U-362 (Khai 02/01/2027: "Có hình bàn tay khi mà chọn booster trước khi chơi, không cần cái yếu tố đó"): the teach hand
            // of U-284(A) / U-299(4) / F107 (on the first owned booster not yet taught, once per booster, "pre_<key>") is gone with
            // its bob (PreHandBob). It was drawn over the row, which was laid out as with no hand, so no tile moves. Old "pre_" marks
            // in a save are never read.

            // U-279: K1 PreLevel card (Normal blue / Hard purple / Boss red; 88% dark scrim + hide HUD/Home behind; exact K1/pre.png geometry)
            var li = App.I != null ? App.I.Info(levelN - 1) : null;
            bool isBoss = boss || (li != null && li.boss);
            bool isHard = !isBoss && (li != null && li.hard);
            float k = K1Scale();

            var r = UI.Full("prelevel", UI.root); r.SetAsLastSibling();
            var screenCleanup = Screens.I != null ? Screens.I.HideBackdropHudForModal(r.gameObject) : null;
            if (Hud.I != null) Hud.I.Hide(true);
            BuildK1Backdrop(r, k, out _, 0.90f);
            var col = UI.SafeColumn("col", r, UI.MaxContentWidth);

            string cardSpr = isBoss ? "ui-k-card-boss" : isHard ? "ui-k-card-hard" : "ui-k-card-blue";
            string hdrSpr = isBoss ? "ui-k-header-red" : isHard ? "ui-k-header-hard" : "ui-k-header-blue";
            Color hdrOl = isBoss ? C.Hex("#42060A") : isHard ? C.Hex("#2A0C66") : C.Hex("#0A2358");
            Color diffOl = isBoss ? C.Hex("#42060A") : C.Hex("#1C0648");

            // Main K1 card (visible 388*k wide = 88.2% of screen width + 8*k shadow pad)
            var card = UI.Img("panel", col, cardSpr);
            ApplyK1Slice(card, k);
            AttachK1Skyline(card, k);
            UI.Place(card.rectTransform, new Vector2(0.5f, 0.49f), Vector2.zero, new Vector2(396f * k, 460f * k));
            var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
            // U-302 + U-284(C): 26*k side padding matches DG-2/K1/pre.png well width (74.4%W); 22*k on 4-booster rows keeps >= 10.5 pt inner rim margin while staying <= 3% of ref
            int padH = Mathf.RoundToInt((tiles.Count >= 4 ? 22f : 26f) * k);
            vlg.padding = new RectOffset(padH, padH, Mathf.RoundToInt(70f * k), Mathf.RoundToInt(36f * k));
            vlg.spacing = 18f * k;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            var csf = card.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Gently Arched K1 Header Plaque (U-302: 412*k matches pre.png 90.8%W within 0.3%)
            var header = UI.Img("headerBand", card.transform, hdrSpr);
            header.type = UnityEngine.UI.Image.Type.Simple; header.raycastTarget = false;
            header.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 45f * k), new Vector2(412f * k, 118f * k), new Vector2(0.5f, 1f));
            int hdrFs = Mathf.Max(26, Mathf.RoundToInt(46f * k));
            var titleTxt = UI.CardTxt("title", header.transform, "Level " + levelN, hdrFs, Color.white, TextAnchor.MiddleCenter, hdrOl, 4.2f * k, 2.2f * k);
            titleTxt.resizeTextForBestFit = true; titleTxt.resizeTextMinSize = 24; titleTxt.resizeTextMaxSize = hdrFs;
            UI.Stretch(titleTxt.rectTransform, 32f * k, 24f * k, 32f * k, 14f * k);

            // Top-right circular red/gold X button (U-302: compensate ui-k-btn-x 82.1% solid & pull inward so cx=88.6%W matches pre.png)
            var closeBg = UI.Img("closeX", card.transform, "ui-k-btn-x");
            closeBg.type = UnityEngine.UI.Image.Type.Simple; closeBg.preserveAspect = true;
            closeBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UI.Place(closeBg.rectTransform, new Vector2(1f, 1f), new Vector2(14f * k, 55f * k), new Vector2(88f * k, 88f * k), new Vector2(1f, 1f));
            var closeBtn = closeBg.gameObject.AddComponent<UnityEngine.UI.Button>();
            closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.gameObject.AddComponent<UIPressSpring>();
            closeBtn.onClick.AddListener(() => { AudioMan.I.Sfx("tap"); closed = true; done = true; });

            // Hard / Boss subtitle & tilted coin reward tag on top-left shoulder (U-322(d): crisp "Hard!"/"Boss!" + coin/+N without micro "Bonus")
            UnityEngine.UI.Image bonusTag = null;
            if (isHard || isBoss)
            {
                var diffTxt = UI.CardTxt("diffTxt", card.transform, isBoss ? "Boss!" : "Hard!", Mathf.Max(24, Mathf.RoundToInt(35f * k)), C.Hex("#FFD52E"), TextAnchor.MiddleCenter, diffOl, 3.6f * k, 1.8f * k);
                diffTxt.raycastTarget = false;
                diffTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 38f * k;

                int rewardCoins = isBoss ? Economy.WinCoinsBoss : Economy.WinCoinsHard;
                bonusTag = UI.Img("rewardBadge", card.transform, isBoss ? "ui-k-bonus-boss" : "ui-k-bonus-hard");
                bonusTag.type = UnityEngine.UI.Image.Type.Simple; bonusTag.preserveAspect = false; bonusTag.raycastTarget = false;
                bonusTag.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                // VI-TRI #3 + F104: compact 86*k x 94*k badge shifted down so top clears header bottom gold rim while bottom keeps full clearance above locked TNT tile
                UI.Place(bonusTag.rectTransform, new Vector2(0f, 1f), new Vector2(38f * k, -85f * k), new Vector2(86f * k, 94f * k), new Vector2(0.5f, 0.85f));
                bonusTag.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                if (!Save.D.rm) bonusTag.gameObject.AddComponent<PreBonusTagSway>();

                var rewIc = UI.Img("ic", bonusTag.transform, "ic-coin-gold");
                rewIc.type = UnityEngine.UI.Image.Type.Simple; rewIc.preserveAspect = true; rewIc.raycastTarget = false;
                UI.Place(rewIc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -15f * k), new Vector2(34f * k, 34f * k), new Vector2(0.5f, 1f));

                int rFs = Mathf.Max(19, Mathf.RoundToInt(23f * k));
                var rewTxt = UI.CardTxt("t", bonusTag.transform, "+" + rewardCoins, rFs, C.Hex("#FFD52E"), TextAnchor.MiddleCenter, diffOl, 2.8f * k, 1.3f * k);
                rewTxt.raycastTarget = false;
                rewTxt.resizeTextForBestFit = true; rewTxt.resizeTextMinSize = 17; rewTxt.resizeTextMaxSize = rFs;
                UI.Place(rewTxt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -52f * k), new Vector2(74f * k, 28f * k), new Vector2(0.5f, 1f));
            }

            // Clean K1 Cream Well (NO rays on PreLevel; U-299(4) + U-322 layout: taller well & larger booster tiles matching K1/pre.png 21.3%H & CHU.md)
            // U-333(b): Drop "Boosters" heading, 4 booster names, and "Lv.N" pills on locked tiles (padlock speaks; tap toasts unlock level); tighten well height so tiles sit cleanly centered!
            var well = BuildK0Well(card.transform, out var wellContent, withRays: false, k: k);
            var wellLe = well.gameObject.AddComponent<LayoutElement>();
            wellLe.preferredHeight = 148f * k;

            var wVlg = wellContent.gameObject.AddComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(Mathf.RoundToInt(4f * k), Mathf.RoundToInt(4f * k), Mathf.RoundToInt(8f * k), Mathf.RoundToInt(8f * k));
            wVlg.spacing = 4f * k;
            wVlg.childAlignment = TextAnchor.MiddleCenter;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            var row = UI.Node("tiles", wellContent);
            float rowH = 116f * k;
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = rowH;

            // Primary K1 Green Play button (U-302: 332*k matches pre.png green interior 70.5%W within 0.5%)
            float priBtnW = 332f * k, priBtnH = 118f * k;
            var playWrap = UI.Node("playWrap", card.transform);
            playWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = priBtnH;
            playWrap.gameObject.AddComponent<UIBreathe>();
            var play = UI.Btn("play", playWrap, "ui-k-btn-green", null, 0, () => { Motion.FlashTransition(); done = true; });
            if (play.targetGraphic is UnityEngine.UI.Image playIm) ApplyK1Slice(playIm, k);
            UI.Place((RectTransform)play.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(priBtnW, priBtnH));
            UISheenSweep.Attach(play.transform, 10f * k, 44f * k, 180f * k);
            var playT = UI.CardTxt("label", play.transform, "Play", Mathf.Max(28, Mathf.RoundToInt(43f * k)), Color.white, TextAnchor.MiddleCenter, C.Hex("#0F5A06"), 4.2f * k, 2.0f * k);
            UI.Stretch(playT.rectTransform, 18f * k, 16f * k, 18f * k, 8f * k);

            // Keep overlapping chrome (hanging bonus tag, arched header plaque, circular X) cleanly above well & button (matching K1/pre.png z-index)
            if (bonusTag != null) bonusTag.transform.SetAsLastSibling();
            header.transform.SetAsLastSibling();
            closeBg.transform.SetAsLastSibling();

            Action render = null;
            render = () =>
            {
                if (row == null) return;
                for (int i = row.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(row.GetChild(i).gameObject);
                var all = tiles;
                if (!hasKeep) picks.Remove("net");   // U-277: never carry a Net pick into a level without a blue building

                int cnt = all.Count;
                // U-284(C) + U-296(3) + U-322 layout: bolder booster tiles (20.5%W on 3-tile, 17.0%W on 4-tile) with >= 10 pt inner rim margin on BOTH sides
                float boxSz = (cnt <= 2 ? 100f : (cnt == 3 ? 90f : 75f)) * k;
                float gap = (cnt <= 2 ? 28f : (cnt == 3 ? 18f : 7.5f)) * k;
                float step = boxSz + gap;
                float sprW = boxSz * (232f / 208f), sprH = boxSz * (240f / 208f);
                float iconSz = boxSz * 1.06f;
                float badgeSz = (cnt <= 2 ? 38f : (cnt == 3 ? 34f : 30f)) * k;

                float slotCenterY = 0f;

                for (int i = 0; i < cnt; i++)
                {
                    var b = all[i]; string bk = b.key;
                    bool lck = !Boosters.Unlocked(bk); int n = Boosters.Stock(bk);
                    if (lck || n <= 0) picks.Remove(bk);
                    bool sel = picks.Contains(bk);
                    // U-287 UX 21:4x(c): Out-of-stock unlocked boosters stay FULL COLOR (dimming is ONLY for locked items!)
                    string bgSp = lck ? "ui-k-boost-lock" : (sel ? "ui-k-boost-on" : "ui-k-boost-off");

                    var slotN = UI.Node("s-" + bk, row);
                    float xOff = (i - (cnt - 1) * 0.5f) * step;
                    UI.Place(slotN, new Vector2(0.5f, 0.5f), new Vector2(xOff, slotCenterY), new Vector2(boxSz, boxSz), new Vector2(0.5f, 0.5f));

                    var tileBtn = UI.Btn("t-" + bk, slotN, bgSp, null, 0, () =>
                    {
                        if (!Boosters.Unlocked(bk)) { UI.Toast("Unlocks at Lv." + b.unlockAt); render(); return; }
                        if (Boosters.Stock(bk) <= 0)
                        {
                            // U-263: no retail price for +3 TNT yet (Khai): only say it is out
                            if (bk == Boosters.Tnt3.key) UI.Toast("No +3 TNT left"); else GetMore(b, render, col.gameObject, () => { if (r != null) render(); });
                            render(); return;
                        }
                        if (picks.Contains(bk)) picks.Remove(bk); else picks.Add(bk);
                        render();
                    });
                    if (tileBtn.targetGraphic is UnityEngine.UI.Image tIm) { tIm.type = UnityEngine.UI.Image.Type.Simple; tIm.preserveAspect = true; }
                    UI.Place((RectTransform)tileBtn.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -3f * k), new Vector2(sprW, sprH), new Vector2(0.5f, 0.5f));

                    // Overflowing booster icon (exact K1/pre.png tactile pop; U-333(b): no name text under tile)
                    var ic = UI.Img("ic", tileBtn.transform, b.icon);
                    ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                    UI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 6f * k), new Vector2(iconSz, iconSz), new Vector2(0.5f, 0.5f));

                    if (lck)
                    {
                        ic.color = new Color(0.82f, 0.86f, 0.94f, 0.45f);
                        var miniLock = UI.Img("miniLock", tileBtn.transform, "ic-lock");
                        miniLock.type = UnityEngine.UI.Image.Type.Simple; miniLock.preserveAspect = true; miniLock.raycastTarget = false;
                        UI.Place(miniLock.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f * k), new Vector2(36f * k, 36f * k), new Vector2(0.5f, 0.5f));
                        continue;
                    }

                    if (sel)
                    {
                        var chk = UI.Img("selCheck", tileBtn.transform, "ui-badge-check-green");
                        chk.type = UnityEngine.UI.Image.Type.Simple; chk.preserveAspect = true; chk.raycastTarget = false;
                        UI.Place(chk.rectTransform, new Vector2(1f, 1f), new Vector2(6f * k, 6f * k), new Vector2(34f * k, 34f * k), new Vector2(1f, 1f));
                    }

                    bool noBuy = bk == Boosters.Tnt3.key;   // U-263: nothing to buy -> "0", not the green "+"
                    bool showCount = n > 0 || noBuy;
                    string badgeSpr = n > 0 ? "ui-k-badge-red" : (noBuy ? "ui-k-badge-zero" : "ui-k-badge-plus");
                    var badge = UI.Img("n", tileBtn.transform, badgeSpr);
                    badge.type = UnityEngine.UI.Image.Type.Simple; badge.preserveAspect = true; badge.raycastTarget = false;
                    // U-284(C) + U-287 UX 21:4x(c) + U-296(3): Bold 26-28 pt green "+" badge tucked cleanly inside tile rim (>= 11 pt margin inside well for 4 boosters)
                    float curBadgeSz = showCount ? badgeSz : Mathf.Max(badgeSz, 32f * k);
                    UI.Place(badge.rectTransform, new Vector2(1f, 0f), new Vector2((cnt >= 4 ? -2f : 1f) * k, 2f * k), new Vector2(curBadgeSz, curBadgeSz), new Vector2(1f, 0f));
                    int bFs = showCount ? Mathf.Max(16, Mathf.RoundToInt((cnt <= 2 ? 23f : 19f) * k)) : Mathf.Clamp(Mathf.RoundToInt(28f * k), 26, 28);
                    var nt = UI.CardTxt("t", badge.transform, showCount ? n.ToString() : "+", bFs, Color.white, TextAnchor.MiddleCenter);
                    nt.horizontalOverflow = HorizontalWrapMode.Overflow;
                    nt.verticalOverflow = VerticalWrapMode.Overflow;
                    UI.Stretch(nt.rectTransform, 1f, 1f, 1f, 1f);
                }
            };
            render();

            if (!Save.D.rm)
                yield return UI.Tween(Motion.ModalPopIn, x => { if (card != null) card.transform.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.0f, Motion.OutBack(x)); });
            else if (card != null) card.transform.localScale = Vector3.one;
            while (!done && r != null) yield return null;
            if (screenCleanup != null) screenCleanup.RestoreNow();
            if (closed && Hud.I != null) Hud.I.Hide(false);
            if (r != null)
            {
                if (closed) Motion.ModalClose(r.gameObject, card != null ? card.transform : null);
                else UnityEngine.Object.Destroy(r.gameObject);
            }
            row = null;
            if (closed || r == null) { if (onClose != null) onClose(); }
            else if (onPlay != null) onPlay(picks);
        }
    }

    // U-319: the More Lives card's count and "Next life in 28:24", kept up while the card is open (a life that comes back shows)
    // Build 01/01 21:2x (u319 back1 FAIL): it counted down on its own from the card's opening and read the clock again only at
    // 0, so a life back by the clock (a phone that slept with the card open: realtimeSinceStartup stops in sleep on iOS; a clock
    // moved) showed only when that count ran out, 0 and "16:32" on the card meanwhile. It reads the clock once a second now.
    public class LivesTicker : MonoBehaviour
    {
        public UnityEngine.UI.Text n, tm;
        float refT;

        public void Sync()
        {
            GameClock.Read();
            int left = Lives.Left(ref Save.D.lives, GameClock.Now);
            long secs = Lives.SecsToNext(ref Save.D.lives, GameClock.Now);
            refT = Time.realtimeSinceStartup;
            if (n != null) n.text = left.ToString();
            if (tm != null) tm.text = secs > 0 ? "Next life in " + Lives.Clock(secs) : "Lives are full!";
        }

        void LateUpdate()
        {
            float el = Time.realtimeSinceStartup - refT;
            if (el >= 1f || el < 0f) Sync();
        }

        void OnApplicationPause(bool paused) { if (!paused) Sync(); }   // back from the background: the real count at once
    }

    // U-128 Sample D v2: gentle inertial pendulum sway on the hanging BONUS tag (off when Reduce Motion is enabled)
    public class PreBonusTagSway : MonoBehaviour
    {
        float t0 = -1f;
        void Update()
        {
            if (Save.D != null && Save.D.rm) { transform.localRotation = Quaternion.Euler(0f, 0f, 7f); return; }
            if (t0 < 0f) t0 = Time.unscaledTime;
            float dt = Time.unscaledTime - t0;
            // Initial damped entry swing + subtle steady breathing pendulum (±2.2 deg)
            float entry = Mathf.Exp(-dt * 2.8f) * Mathf.Sin(dt * 9.5f) * 6.5f;
            float idle = Mathf.Sin(dt * 2.2f) * 2.2f;
            transform.localRotation = Quaternion.Euler(0f, 0f, 7f + entry + idle);
        }
    }

    public class SlowSpin : MonoBehaviour
    {
        void Update() { if (!Save.D.rm) transform.Rotate(0f, 0f, -Motion.RaysSpinDegPerSec * Time.unscaledDeltaTime); }
    }

    // U-117b: Celebratory pulsing halo + sweeping glossy sheen for the rewarded-ad button on the Win screen
    public class WinPulseGlow : MonoBehaviour
    {
        public UnityEngine.UI.Button btn;
        public UnityEngine.UI.Image glow;
        public RectTransform sheen;
        public UnityEngine.UI.Image sheenImg;

        void Update()
        {
            bool active = btn != null && btn.interactable;
            if (!active)
            {
                transform.localScale = Vector3.one;
                if (glow != null && glow.gameObject.activeSelf) glow.gameObject.SetActive(false);
                if (sheen != null && sheen.gameObject.activeSelf) sheen.gameObject.SetActive(false);
                return;
            }
            if (Save.D != null && Save.D.rm)
            {
                transform.localScale = Vector3.one;
                if (glow != null) glow.color = new Color(1f, 0.96f, 0.72f, 0.78f);
                if (sheen != null && sheen.gameObject.activeSelf) sheen.gameObject.SetActive(false);
                return;
            }
            if (transform.localScale.x < 0.92f) return;   // U-204: wait for staggered entrance pop before breathing
            float t = Time.unscaledTime;
            float s = 1.0f + 0.022f * (1f + Mathf.Sin(t * 4.4f));
            transform.localScale = new Vector3(s, s, 1f);
            if (glow != null)
            {
                float a = 0.60f + 0.36f * (0.5f + 0.5f * Mathf.Sin(t * 4.4f));
                glow.color = new Color(1f, 0.96f, 0.72f, a);
            }
            if (sheen != null)
            {
                float cycle = Mathf.Repeat(t, 2.2f);
                float u = Mathf.Clamp01(cycle / 0.62f);
                sheen.anchoredPosition = new Vector2(Mathf.Lerp(-148f, 148f, u), 0f);
                if (sheenImg != null) sheenImg.color = new Color(1f, 0.99f, 0.86f, cycle < 0.62f ? 0.38f * Mathf.Sin(u * Mathf.PI) : 0f);
            }
        }
    }

    // U-117b: Gentle staggered twinkle on celebration sparkles (static when Reduce Motion is on)
    public class WinSparkleTwinkle : MonoBehaviour
    {
        public float phase;
        UnityEngine.UI.Image img;
        void Awake() { img = GetComponent<UnityEngine.UI.Image>(); }
        void Update()
        {
            if (Save.D != null && Save.D.rm) return;
            float w = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.8f + phase);
            float sc = Mathf.Lerp(0.72f, 1.18f, w);
            transform.localScale = new Vector3(sc, sc, 1f);
            if (img != null) img.color = new Color(1f, 0.98f, 0.84f, Mathf.Lerp(0.45f, 1f, w));
        }
    }

    // U-117b: Subtle celebratory bob on the floating Win coin stack (static when Reduce Motion is on)
    public class WinHeroBob : MonoBehaviour
    {
        Vector2 p0; bool init;
        void Update()
        {
            var rt = (RectTransform)transform;
            if (!init) { p0 = rt.anchoredPosition; init = true; }
            if (Save.D != null && Save.D.rm) { rt.anchoredPosition = p0; return; }
            rt.anchoredPosition = p0 + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 3.2f) * 4.5f);
        }
    }

    // U-131b / U-305: Gentle breathing pulse on NEXT LEVEL CTA after staggered entrance (uses shared Motion tokens; static when Reduce Motion is on)
    public class WinNextBreathe : MonoBehaviour
    {
        void Update()
        {
            if (Save.D != null && Save.D.rm) { transform.localScale = Vector3.one; return; }
            if (transform.localScale.x < 0.95f) return;
            float w = 0.5f - 0.5f * Mathf.Cos((Time.unscaledTime / Motion.WinNextBreathePeriod) * Mathf.PI * 2f + 1.2f);
            float s = 1.0f + Motion.WinNextBreatheAmp * w;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    // U-253: Prevent stray bottom BLAST taps from fast-skipping Phase 1 of Cleared card while keeping upper/mid screen tap-to-skip intact
    public class WinDimSkipGuard : MonoBehaviour, IPointerDownHandler
    {
        float lastDownY = -1f;

        public void OnPointerDown(PointerEventData e)
        {
            lastDownY = e != null ? e.position.y : -1f;
        }

        public bool AllowSkip()
        {
            float y = lastDownY;
            lastDownY = -1f;
            if (y >= 0f && Screen.height > 0 && y < Screen.height * 0.22f) return false;
            return true;
        }
    }

    // U-253: Ignore taps on Cleared Next Level for 0.60 s after the button reaches full size and reject any touch/pointer that began before Cleared appeared
    public class WinNextTapGuard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public const float GuardDelay = 0.60f;

        bool fullSizeMarked;
        float fullSizeAt = -1f;
        bool preMouseDown;
        int preTouchBlockedUntilFrame = -1;
        readonly HashSet<int> preTouchIds = new HashSet<int>();
        readonly List<int> pruneBuf = new List<int>();
        bool pointerActive;
        bool pointerDownAllowed;
        int lastUpFrame = -1;

        public void Init()
        {
            fullSizeMarked = false;
            fullSizeAt = -1f;
            pointerActive = false;
            pointerDownAllowed = false;
            lastUpFrame = -1;
            preTouchIds.Clear();
            preMouseDown = Input.GetMouseButton(0);
            int tc = Input.touchCount;
            for (int i = 0; i < tc; i++)
            {
                var t = Input.GetTouch(i);
                if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                    preTouchIds.Add(t.fingerId);
            }
            if (preMouseDown || preTouchIds.Count > 0)
                preTouchBlockedUntilFrame = Time.frameCount + 1;
        }

        public void MarkFullSize()
        {
            if (fullSizeMarked) return;
            fullSizeMarked = true;
            fullSizeAt = Time.unscaledTime;
        }

        public bool IsArmed()
        {
            return fullSizeMarked && (Time.unscaledTime - fullSizeAt) >= GuardDelay;
        }

        void Update()
        {
            if (preMouseDown && !Input.GetMouseButton(0))
                preMouseDown = false;
            if (preTouchIds.Count > 0)
            {
                pruneBuf.Clear();
                int tc = Input.touchCount;
                foreach (int fid in preTouchIds)
                {
                    bool stillDown = false;
                    for (int i = 0; i < tc; i++)
                    {
                        var t = Input.GetTouch(i);
                        if (t.fingerId == fid && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                        {
                            stillDown = true;
                            break;
                        }
                    }
                    if (!stillDown) pruneBuf.Add(fid);
                }
                for (int i = 0; i < pruneBuf.Count; i++)
                    preTouchIds.Remove(pruneBuf[i]);
            }
            if (preMouseDown || preTouchIds.Count > 0)
                preTouchBlockedUntilFrame = Time.frameCount + 1;
        }

        public void OnPointerDown(PointerEventData e)
        {
            pointerActive = true;
            bool isPreTouch = false;
            if (e != null)
            {
                if (e.pointerId >= 0) isPreTouch = preTouchIds.Contains(e.pointerId);
                else isPreTouch = preMouseDown;
            }
            if (Time.frameCount <= preTouchBlockedUntilFrame && (preMouseDown || preTouchIds.Count > 0))
                isPreTouch = true;
            pointerDownAllowed = IsArmed() && !isPreTouch;
        }

        public void OnPointerUp(PointerEventData e)
        {
            pointerActive = false;
            lastUpFrame = Time.frameCount;
        }

        public bool AllowClick()
        {
            if (!IsArmed()) return false;
            if (pointerActive || Time.frameCount == lastUpFrame)
                return pointerDownAllowed;
            if (preMouseDown || preTouchIds.Count > 0 || Time.frameCount <= preTouchBlockedUntilFrame)
                return false;
            return true;
        }
    }

    // U-204: Periodic glossy diagonal sheen sweeping across the CLEARED! title after letter slam
    public class WinTitleSheen : MonoBehaviour
    {
        public RectTransform bar;
        public UnityEngine.UI.Image img;
        float elapsed;

        void Update()
        {
            if (bar == null || img == null) return;
            if (Save.D != null && Save.D.rm) { img.color = new Color(1f, 0.99f, 0.84f, 0f); return; }
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (elapsed < 0.36f) { img.color = new Color(1f, 0.99f, 0.84f, 0f); return; }
            float cycle = Mathf.Repeat(elapsed - 0.36f, 2.65f);
            if (cycle < 0.58f)
            {
                float u = cycle / 0.58f;
                bar.anchoredPosition = new Vector2(Mathf.Lerp(-220f, 220f, u), 0f);
                img.color = new Color(1f, 0.99f, 0.86f, 0.44f * Mathf.Sin(u * Mathf.PI));
            }
            else img.color = new Color(1f, 0.99f, 0.86f, 0f);
        }
    }

    // U-204: Distinct golden glitter & rising shimmer aura behind the Win coin stack (replaces duplicate spinning sunburst)
    public class WinCoinAura : MonoBehaviour
    {
        UnityEngine.UI.Image halo;
        UnityEngine.UI.Image flareA, flareB;
        readonly RectTransform[] glints = new RectTransform[8];
        readonly UnityEngine.UI.Image[] glintImgs = new UnityEngine.UI.Image[8];
        readonly float[] baseX = { -66f, -44f, -20f, 18f, 46f, 68f, -54f, 54f };
        readonly float[] baseY = { -16f, 12f, -24f, 18f, -12f, 10f, 28f, -26f };
        readonly float[] phases = { 0.0f, 0.9f, 1.8f, 2.7f, 3.6f, 4.5f, 5.4f, 6.0f };
        readonly float[] speeds = { 1.15f, 1.35f, 0.95f, 1.25f, 1.05f, 1.40f, 1.10f, 1.20f };

        public void Build(bool compactH)
        {
            var rt = (RectTransform)transform;
            halo = UI.Img("coinHalo", rt, "ui-glow-round-soft", new Color(1f, 0.84f, 0.28f, 0.62f));
            halo.type = UnityEngine.UI.Image.Type.Simple; halo.raycastTarget = false;
            float hSz = compactH ? 210f : 244f;
            UI.Place(halo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(hSz, hSz * 0.88f));

            flareA = UI.Img("flareA", rt, "fx-sparkle-4pt", new Color(1f, 0.95f, 0.64f, 0.56f));
            flareA.type = UnityEngine.UI.Image.Type.Simple; flareA.preserveAspect = true; flareA.raycastTarget = false;
            float fSz = compactH ? 156f : 182f;
            UI.Place(flareA.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(fSz, fSz));

            flareB = UI.Img("flareB", rt, "fx-sparkle-4pt", new Color(1f, 0.86f, 0.36f, 0.42f));
            flareB.type = UnityEngine.UI.Image.Type.Simple; flareB.preserveAspect = true; flareB.raycastTarget = false;
            UI.Place(flareB.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(fSz * 0.84f, fSz * 0.84f));
            flareB.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);

            for (int i = 0; i < glints.Length; i++)
            {
                var g = UI.Img("cg" + i, rt, "fx-sparkle-4pt", i % 2 == 0 ? Color.white : C.Hex("#FFE45C"));
                g.type = UnityEngine.UI.Image.Type.Simple; g.preserveAspect = true; g.raycastTarget = false;
                float sz = (i % 3 == 0) ? 20f : (i % 3 == 1) ? 15f : 12f;
                UI.Place(g.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(baseX[i], baseY[i]), new Vector2(sz, sz));
                glints[i] = g.rectTransform;
                glintImgs[i] = g;
            }
        }

        void Update()
        {
            if (Save.D != null && Save.D.rm)
            {
                if (halo != null) halo.color = new Color(1f, 0.84f, 0.28f, 0.56f);
                if (flareA != null) { flareA.rectTransform.localScale = Vector3.one; flareA.color = new Color(1f, 0.95f, 0.64f, 0.44f); }
                if (flareB != null) { flareB.rectTransform.localScale = Vector3.one; flareB.color = new Color(1f, 0.86f, 0.36f, 0.34f); }
                for (int i = 0; i < glints.Length; i++)
                {
                    if (glints[i] != null) { glints[i].anchoredPosition = new Vector2(baseX[i], baseY[i]); glints[i].localScale = Vector3.one * 0.85f; }
                    if (glintImgs[i] != null) glintImgs[i].color = new Color(1f, 0.96f, 0.72f, 0.72f);
                }
                return;
            }
            float t = Time.unscaledTime;
            if (halo != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 2.8f);
                float sc = Mathf.Lerp(0.94f, 1.10f, w);
                halo.rectTransform.localScale = new Vector3(sc, sc, 1f);
                halo.color = new Color(1f, 0.85f, 0.30f, Mathf.Lerp(0.48f, 0.72f, w));
            }
            if (flareA != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 3.4f);
                float sc = Mathf.Lerp(0.76f, 1.14f, w);
                flareA.rectTransform.localScale = new Vector3(sc, sc, 1f);
                flareA.color = new Color(1f, 0.96f, 0.66f, Mathf.Lerp(0.24f, 0.64f, w));
            }
            if (flareB != null)
            {
                float w = 0.5f + 0.5f * Mathf.Sin(t * 3.4f + 2.2f);
                float sc = Mathf.Lerp(0.72f, 1.12f, w);
                flareB.rectTransform.localScale = new Vector3(sc, sc, 1f);
                flareB.color = new Color(1f, 0.86f, 0.38f, Mathf.Lerp(0.18f, 0.52f, w));
            }
            for (int i = 0; i < glints.Length; i++)
            {
                if (glints[i] == null || glintImgs[i] == null) continue;
                float u = Mathf.Repeat(t * speeds[i] * 0.42f + phases[i] * 0.16f, 1f);
                float driftX = Mathf.Sin(t * 2.2f + phases[i]) * 7f;
                glints[i].anchoredPosition = new Vector2(baseX[i] + driftX, baseY[i] + u * 44f - 10f);
                float s = Mathf.Sin(u * Mathf.PI);
                glints[i].localScale = Vector3.one * (0.35f + 0.95f * s);
                glints[i].localEulerAngles = new Vector3(0f, 0f, u * 45f);
                Color c0 = i % 2 == 0 ? Color.white : C.Hex("#FFE45C");
                glintImgs[i].color = new Color(c0.r, c0.g, c0.b, s * 0.96f);
            }
        }
    }

    internal sealed class PopupCleanupGuard : MonoBehaviour
    {
        public Action onCleanup;
        bool restored, quitting;
        void OnApplicationQuit() { quitting = true; }
        public void RestoreNow()
        {
            if (restored) return;
            restored = true;
            onCleanup?.Invoke();
        }
        void OnDestroy()
        {
            if (quitting) return;
            RestoreNow();
        }
    }

    public class HoldToSee : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public GameObject card; public UnityEngine.UI.Image dim; public GameObject dimExtra; public UnityEngine.UI.Text label; public string held;
        string idle; Color savedDim; bool hasSaved;
        public Action onDown, onUp;   // U-256 / U-276(1): ring standing building or damaged keep building while held
        void Capture()
        {
            if (hasSaved) return;
            hasSaved = true;
            idle = label != null ? label.text : "Hold to See";
            savedDim = dim != null ? dim.color : new Color(3f / 255f, 5f / 255f, 14f / 255f, 0.88f);
        }
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { Capture(); if (card != null) card.SetActive(false); if (dim != null) dim.color = new Color(0, 0, 0, 0); if (dimExtra != null) dimExtra.SetActive(false); if (label != null) label.text = held; if (onDown != null) onDown(); }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { Capture(); if (card != null) card.SetActive(true); if (dim != null) dim.color = savedDim; if (dimExtra != null) dimExtra.SetActive(true); if (label != null) label.text = idle; if (onUp != null) onUp(); }
        void OnDestroy() { if (onUp != null) onUp(); }
    }

    // U-279: Tiles ui-k-skyline-tile at exact K1 120x90 scale inside any K1 card body regardless of card height
    public class K1SkylineTiler : MonoBehaviour
    {
        public float tileW = 120f;
        public float tileH = 90f;
        UnityEngine.UI.RawImage raw;
        RectTransform rt;
        Vector2 lastSz;

        void Awake()
        {
            raw = GetComponent<UnityEngine.UI.RawImage>();
            rt = (RectTransform)transform;
        }

        void OnEnable() { RefreshNow(); }
        void OnRectTransformDimensionsChange() { RefreshNow(); }
        void LateUpdate()
        {
            if (rt == null) rt = (RectTransform)transform;
            if ((rt.rect.size - lastSz).sqrMagnitude > 0.25f) RefreshNow();
        }

        public void RefreshNow()
        {
            if (raw == null) raw = GetComponent<UnityEngine.UI.RawImage>();
            if (rt == null) rt = (RectTransform)transform;
            if (raw == null || rt == null) return;
            var sz = rt.rect.size;
            if (sz.x < 1f || sz.y < 1f) return;
            lastSz = sz;
            raw.uvRect = new Rect(0f, 0f, sz.x / Mathf.Max(1f, tileW), sz.y / Mathf.Max(1f, tileH));
        }
    }

    // U-92: moment lesson pill (web intro.js #inMom / #inSwipe): a warm cream label pill with crisp ink lip that never takes
    // taps or drags (the game keeps playing under it). swipe: centred with directional chevrons + arched sweeping hand under it.
    // Otherwise it sits above the TNT pocket with a downward pointer (and clears Hud.placeHintR while visible).
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Moment : MonoBehaviour
    {
        static int activeDockCount, activeSwipeCount;
        public static bool ActiveDockHint => activeDockCount > 0;
        // U-295: one lesson on screen at a time: while "Swipe to Turn" is up (until the player turns or it times out and is
        // gone), Hud hides the "Tap to place TNT" line over the dock
        public static bool ActiveSwipeHint => activeSwipeCount > 0;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { activeDockCount = 0; activeSwipeCount = 0; }

        RectTransform pill, hand, ptr, chevL, chevR, track;
        UnityEngine.UI.Image chevLImg, chevRImg;
        bool swipe, outing, dockCounted, swipeCounted;
        float t;
        public Func<Vector2?> above;

        void ReleaseDockCount()
        {
            if (dockCounted)
            {
                dockCounted = false;
                if (activeDockCount > 0) activeDockCount--;
            }
            if (swipeCounted)
            {
                swipeCounted = false;
                if (activeSwipeCount > 0) activeSwipeCount--;
            }
        }

        void OnDestroy() { ReleaseDockCount(); }

        public static Moment Make(string text, bool swipe)
        {
            var r = UI.Full("moment", UI.root); r.SetAsLastSibling();
            var cg = r.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
            var m = r.gameObject.AddComponent<Moment>(); m.swipe = swipe;
            if (!swipe) { m.dockCounted = true; activeDockCount++; }
            else { m.swipeCounted = true; activeSwipeCount++; }

            var size = UI.Size;
            float pillH = 40f;
            float maxW = Mathf.Max(180f, size.x - 24f);

            // Outer wrapper holds rim + cream face + callout pointer so pop-in scale & screen clamping move as one unit
            var pillWrap = UI.Node("pill", r);
            pillWrap.pivot = new Vector2(0.5f, 0.5f);
            m.pill = pillWrap;

            var rim = UI.Img("rim", pillWrap, "ui-pill-hud-dark", Color.white);
            rim.raycastTarget = false;

            var bg = UI.Img("bg", pillWrap, "ui-pill-cream", Color.white);
            bg.raycastTarget = false;

            string momentLabel = text ?? "";
            if (momentLabel.Equals("Blast again!", StringComparison.OrdinalIgnoreCase)) momentLabel = "Blast Again!";
            else if (momentLabel.Equals("Swipe to turn", StringComparison.OrdinalIgnoreCase)) momentLabel = "Swipe to Turn";
            var tx = UI.Txt("t", bg.transform, momentLabel, 20, C.Ink, true, TextAnchor.MiddleCenter);
            tx.font = UI.bodyBold;
            tx.horizontalOverflow = HorizontalWrapMode.Overflow;
            tx.raycastTarget = false;

            float padSide = swipe ? 76f : 56f;
            float w = Mathf.Clamp(tx.preferredWidth + padSide, 168f, maxW);
            if (tx.preferredWidth + padSide > maxW && tx.preferredWidth > 1f)
                tx.fontSize = Mathf.Clamp(Mathf.FloorToInt(20f * (maxW - padSide) / tx.preferredWidth), 15, 20);

            pillWrap.sizeDelta = new Vector2(w, pillH);

            // Explicit sizeDelta on centered anchors so UI.FitSlice reads exact height on frame 0
            rim.rectTransform.anchorMin = rim.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rim.rectTransform.anchoredPosition = new Vector2(0f, -0.5f);
            rim.rectTransform.sizeDelta = new Vector2(w + 6f, pillH + 6f);
            UI.FitSlice(rim);

            bg.rectTransform.anchorMin = bg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            bg.rectTransform.anchoredPosition = Vector2.zero;
            bg.rectTransform.sizeDelta = new Vector2(w, pillH);
            UI.FitSlice(bg);

            if (swipe)
            {
                UI.Stretch(tx.rectTransform, 34f, 1f, 34f, 2f);

                var cl = UI.Img("chevL", bg.transform, "ui-ic-white-chevron", C.Hex("#D97A2B"));
                cl.type = UnityEngine.UI.Image.Type.Simple; cl.preserveAspect = true; cl.raycastTarget = false;
                UI.Place(cl.rectTransform, new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(14f, 14f), new Vector2(0.5f, 0.5f));
                cl.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                m.chevL = cl.rectTransform; m.chevLImg = cl;

                var cr = UI.Img("chevR", bg.transform, "ui-ic-white-chevron", C.Hex("#D97A2B"));
                cr.type = UnityEngine.UI.Image.Type.Simple; cr.preserveAspect = true; cr.raycastTarget = false;
                UI.Place(cr.rectTransform, new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(14f, 14f), new Vector2(0.5f, 0.5f));
                m.chevR = cr.rectTransform; m.chevRImg = cr;

                var tr = UI.Img("track", r, "ui-pill-dark-trans", new Color(1f, 1f, 1f, 0.42f));
                tr.raycastTarget = false;
                m.track = tr.rectTransform;
                m.track.sizeDelta = new Vector2(164f, 8f);
                UI.FitSlice(tr);

                var h = UI.Img("hand", r, "ic-hand");
                h.type = UnityEngine.UI.Image.Type.Simple; h.preserveAspect = true; h.raycastTarget = false;
                m.hand = h.rectTransform; m.hand.sizeDelta = new Vector2(64f, 64f); m.hand.pivot = new Vector2(0.22f, 0.85f);
            }
            else
            {
                var ic = UI.Img("ic", bg.transform, "ic-tnt");
                ic.type = UnityEngine.UI.Image.Type.Simple; ic.preserveAspect = true; ic.raycastTarget = false;
                UI.Place(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(19f, 0f), new Vector2(21f, 21f), new Vector2(0.5f, 0.5f));
                UI.Stretch(tx.rectTransform, 35f, 1f, 14f, 2f);

                // Crisp downward gold chevron kissing the bottom rim and aiming straight at the TNT pocket (enlarged per test-20261219-1816 §3)
                var pWrap = UI.Node("ptr", pillWrap);
                pWrap.anchorMin = pWrap.anchorMax = new Vector2(0.5f, 0.5f);
                pWrap.anchoredPosition = new Vector2(0f, -pillH * 0.5f - 10.5f);
                pWrap.sizeDelta = new Vector2(22f, 16f);
                pWrap.SetAsFirstSibling();
                var pSh = UI.Img("sh", pWrap, "ui-ic-white-chevron", C.Ink);
                pSh.type = UnityEngine.UI.Image.Type.Simple; pSh.preserveAspect = true; pSh.raycastTarget = false;
                pSh.rectTransform.sizeDelta = new Vector2(20f, 20f);
                pSh.rectTransform.anchoredPosition = new Vector2(0f, -0.5f);
                pSh.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                var pFg = UI.Img("fg", pWrap, "ui-ic-white-chevron", C.Hex("#FFD24A"));
                pFg.type = UnityEngine.UI.Image.Type.Simple; pFg.preserveAspect = true; pFg.raycastTarget = false;
                pFg.rectTransform.sizeDelta = new Vector2(14.5f, 14.5f);
                pFg.rectTransform.anchoredPosition = new Vector2(0f, 0.5f);
                pFg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                m.ptr = pWrap;
            }

            // U-295 + U-282 + U-302: swipe pill >= 218 over safe bottom, lifted automatically with K2 dock visible top (113*k) so swinging hand stays >= 24 pt above dock at both 1080 and 1320.
            float swipePillY = 218f + Mathf.Max(0f, 113f * Overlays.K1Scale() - 84f);
            pillWrap.anchoredPosition = new Vector2(0f, swipe ? -0.5f * size.y + UI.BotSafeCss + swipePillY : -0.5f * size.y + 108f);
            if (m.track != null) m.track.anchoredPosition = pillWrap.anchoredPosition + new Vector2(0f, -46f);
            pillWrap.localScale = Save.D.rm ? Vector3.one : Vector3.zero;
            m.Update();
            return m;
        }

        void Update()
        {
            if (pill == null) return;
            t += Time.unscaledDeltaTime;
            if (!outing) pill.localScale = Vector3.one * (Save.D.rm ? 1f : UI.PopIn(Mathf.Clamp01(t / 0.3f)));
            var size = UI.Size;
            if (!swipe && above != null)
            {
                var sp = above();
                if (sp.HasValue)
                {
                    Vector2 p;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out p);
                    float halfW = Mathf.Max(0f, size.x * 0.5f - (pill.sizeDelta.x * 0.5f + 3f) - 8f);
                    float px = Mathf.Clamp(p.x, -halfW, halfW);
                    float bob = Save.D.rm ? 0f : 1.5f * Mathf.Sin(t * 3.8f);
                    // F105: TntRect top sits 12.25*k below the K2 dock's top gold rim; lift pill so the downward pointer chevron (tip at -pillH/2 - 20.5) clears the gold rim cleanly on both 1080 and 1320
                    float kDock = Overlays.K1Scale();
                    pill.anchoredPosition = new Vector2(px, p.y + 12.25f * kDock + pill.sizeDelta.y * 0.5f + 22f + bob);
                    if (ptr != null)
                    {
                        float ptrX = Mathf.Clamp(p.x - px, -pill.sizeDelta.x * 0.5f + 22f, pill.sizeDelta.x * 0.5f - 22f);
                        ptr.anchoredPosition = new Vector2(ptrX, -pill.sizeDelta.y * 0.5f - 10.5f);
                    }
                }
            }
            if (hand != null)
            {
                float s = Save.D.rm ? 0f : Mathf.Sin(t * 2.6f);
                float arcY = Save.D.rm ? -44f : (-46f + 5f * (1f - s * s));
                hand.anchoredPosition = pill.anchoredPosition + new Vector2(68f * s, arcY);
                hand.localRotation = Save.D.rm ? Quaternion.identity : Quaternion.Euler(0f, 0f, -10f * s);
                if (track != null) track.anchoredPosition = pill.anchoredPosition + new Vector2(0f, -46f);
                if (chevL != null && chevR != null)
                {
                    float lP = Save.D.rm ? 0f : Mathf.Clamp01(-s);
                    float rP = Save.D.rm ? 0f : Mathf.Clamp01(s);
                    chevL.anchoredPosition = new Vector2(18f - 3f * lP, 0f);
                    chevR.anchoredPosition = new Vector2(-18f + 3f * rP, 0f);
                    if (chevLImg != null) chevLImg.color = Color.Lerp(C.Hex("#D97A2B"), C.Hex("#FF6A1A"), lP);
                    if (chevRImg != null) chevRImg.color = Color.Lerp(C.Hex("#D97A2B"), C.Hex("#FF6A1A"), rP);
                }
            }
        }

        public void Out()
        {
            if (outing) return;
            outing = true;
            UI.Run(OutRun());
        }

        IEnumerator OutRun()
        {
            var cg = GetComponent<CanvasGroup>();
            var pl = pill;
            yield return UI.Tween(0.25f, x => { if (cg != null) cg.alpha = 1f - x; if (pl != null) pl.localScale = Vector3.one * (1f - 0.1f * x); });
            if (this != null) Destroy(gameObject);
        }
    }

    // tutorial layer: soft circular spotlight dim, gold ring, hand, label. Follows a screen point cleanly at any resolution.
    public class Tutor : MonoBehaviour
    {
        RectTransform ring, hand; UnityEngine.UI.Text label;
        UnityEngine.UI.Image dimImg; Material dimMat;
        static readonly int PropHole = Shader.PropertyToID("_Hole");
        static readonly int PropRectSize = Shader.PropertyToID("_RectSize");
        public Func<Vector2?> target;
        public bool dim = true; public float radius = 40f;
        public bool noHand;          // U-256: ring only (lose card "still standing" ring)
        public bool labelBelow;      // U-292(1): the words go under the ring instead of over it
        public bool chipSpot;        // U-323: ring and hand on a booster chip as the forced first use has them, without its dim
        public float life = -1f;     // U-256: > 0 = destroy itself after this many unscaled seconds
        Texture2D ringTex, standTex;
        Sprite standSpr;
        bool standInit, customTarget;
        float customAnchorY = 0.72f;
        readonly List<Bounds> standBoxes = new List<Bounds>();
        readonly List<RectTransform> standRings = new List<RectTransform>();
        readonly List<Vector2> standCenters = new List<Vector2>();
        readonly List<float> standRadii = new List<float>();

        public static Tutor Make(string text, bool dim)
        {
            var r = UI.Full("tutor", UI.root); r.SetAsLastSibling();
            var t = r.gameObject.AddComponent<Tutor>(); t.dim = dim;

            t.dimImg = UI.Rect("dim", r, dim ? C.Dim : new Color(0, 0, 0, 0));
            UI.Stretch(t.dimImg.rectTransform);
            t.dimImg.raycastTarget = false;
            var sh = Shader.Find("CityBlast/TutorSpotlight") ?? Resources.Load<Shader>("Shaders/TutorSpotlight");
            if (sh != null)
            {
                t.dimMat = new Material(sh);
                t.dimImg.material = t.dimMat;
            }

            var ringI = UI.Img("ring", r, null, C.Ring);
            t.ringTex = RingTex();
            ringI.sprite = Sprite.Create(t.ringTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            ringI.raycastTarget = false; t.ring = ringI.rectTransform;
            var handI = UI.Img("hand", r, "ic-hand");
            handI.type = UnityEngine.UI.Image.Type.Simple; handI.preserveAspect = true; handI.raycastTarget = false;
            t.hand = handI.rectTransform; t.hand.sizeDelta = new Vector2(68, 68); t.hand.pivot = new Vector2(0.2f, 0.85f);
            // U-282 (UX 01/01 03:4x f): Rounded card font (Lilita One), gold-yellow with brown-red outline, 24 pt for tutorial callouts ("One more TNT!", etc.)
            t.label = UI.CardTxt("label", r, text, 24, C.Hex("#FFE038"), TextAnchor.MiddleCenter, C.Hex("#7E1E06"), 3.4f, 1.8f);
            t.label.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.label.verticalOverflow = VerticalWrapMode.Overflow;
            t.label.rectTransform.sizeDelta = new Vector2(300, 42);
            // F088: Keep tutorial visuals hidden on frame 0 until Update() positions them at target() so ring/hand/label never flash at screen center (0,0)
            t.dimImg.gameObject.SetActive(false);
            ringI.gameObject.SetActive(false);
            handI.gameObject.SetActive(false);
            t.label.gameObject.SetActive(false);
            return t;
        }

        void OnDestroy()
        {
            if (dimMat != null) { Destroy(dimMat); dimMat = null; }
            if (ring != null) { var im = ring.GetComponent<UnityEngine.UI.Image>(); if (im != null && im.sprite != null && im.sprite != standSpr) Destroy(im.sprite); }
            if (ringTex != null) { Destroy(ringTex); ringTex = null; }   // U-256: was left behind on every Make
            if (standSpr != null) { Destroy(standSpr); standSpr = null; }
            if (standTex != null) { Destroy(standTex); standTex = null; }
        }

        // U-268(c): Crisp compact gold-and-navy ring texture for Hold to See standing-building markers
        static Texture2D StandRingTex()
        {
            var t = new Texture2D(128, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[128 * 128];
            Color ink = C.Hex("#13203A");
            Color gold = C.Hex("#FFD83D");
            Color hi = C.Hex("#FFF7C2");
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 64f;
                    float outerMask = Mathf.Clamp01((0.94f - d) * 28f) * Mathf.Clamp01((d - 0.64f) * 28f);
                    float goldMask = Mathf.Clamp01((0.88f - d) * 32f) * Mathf.Clamp01((d - 0.70f) * 32f);
                    float hiMask = Mathf.Clamp01((0.83f - d) * 36f) * Mathf.Clamp01((d - 0.75f) * 36f);
                    Color c = Color.Lerp(ink, gold, goldMask);
                    c = Color.Lerp(c, hi, hiMask * 0.55f);
                    c.a = outerMask * 0.96f;
                    px[y * 128 + x] = c;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // U-276(1): Set a single custom world-space Bounds target for Hold to See (e.g. the exact damaged blue building on OOPS)
        public void SetCustomTarget(Bounds box)
        {
            SetCustomTargets(new List<Bounds> { box }, 0.72f);
        }

        // U-269: Set 1-N custom world-space Bounds targets using the exact U-268(c) compact gold-and-navy ring style
        public void SetCustomTargets(List<Bounds> boxes, float anchorY = 0.54f)
        {
            standInit = true;
            customTarget = true;
            customAnchorY = anchorY;
            for (int i = 1; i < standRings.Count; i++)
                if (standRings[i] != null) Destroy(standRings[i].gameObject);
            standBoxes.Clear();
            standRings.Clear();
            if (boxes == null || boxes.Count == 0) return;
            for (int i = 0; i < boxes.Count; i++) standBoxes.Add(boxes[i]);
            if (standTex == null) standTex = StandRingTex();
            if (standSpr == null) standSpr = Sprite.Create(standTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            var r0 = ring.GetComponent<UnityEngine.UI.Image>();
            if (r0 != null) { if (r0.sprite != null && r0.sprite != standSpr) Destroy(r0.sprite); r0.sprite = standSpr; r0.color = Color.white; }
            standRings.Add(ring);
            for (int i = 1; i < standBoxes.Count; i++)
            {
                var im = UI.Img("standRing" + i, transform, null, Color.white);
                im.sprite = standSpr; im.raycastTarget = false;
                standRings.Add(im.rectTransform);
            }
        }

        // U-268(c): Collect every still-standing building (same >=50% mass criterion as Game.StillStanding) so marker count always matches the Lose card text
        void InitStandingMarkers()
        {
            standInit = true;
            standBoxes.Clear();
            standRings.Clear();
            var sim = UnityEngine.Object.FindAnyObjectByType<Sim>();
            if (sim == null || sim.blocks == null || sim.L == null) return;
            var tot = new Dictionary<string, float>();
            var up = new Dictionary<string, float>();
            var boxes = new Dictionary<string, Bounds>();
            foreach (var b in sim.blocks)
            {
                if (b == null || b.anchor || b.keep || b.prop) continue;
                string id = b.d != null && b.d.bid != null ? b.d.bid : "";
                if (id.Length == 0) continue;
                float tv; tot.TryGetValue(id, out tv); tot[id] = tv + b.mass;
                if (b.dead || !sim.Standing(b)) continue;
                if (b.spawn.y - b.P.y > sim.L.standDrop && b.P.y < sim.L.groundY) continue;
                float uv; up.TryGetValue(id, out uv); up[id] = uv + b.mass;
                var bx = new Bounds(b.P, b.half * 2f);
                if (!boxes.TryGetValue(id, out var acc)) boxes[id] = bx;
                else { acc.Encapsulate(bx); boxes[id] = acc; }
            }
            foreach (var kv in up)
            {
                if (kv.Value < 0.5f * tot[kv.Key]) continue;
                if (boxes.TryGetValue(kv.Key, out var bx)) standBoxes.Add(bx);
            }
            if (standBoxes.Count == 0) return;

            standTex = StandRingTex();
            standSpr = Sprite.Create(standTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));
            var r0 = ring.GetComponent<UnityEngine.UI.Image>();
            if (r0 != null) { if (r0.sprite != null) Destroy(r0.sprite); r0.sprite = standSpr; r0.color = Color.white; }
            standRings.Add(ring);
            for (int i = 1; i < standBoxes.Count; i++)
            {
                var im = UI.Img("standRing" + i, transform, null, Color.white);
                im.sprite = standSpr; im.raycastTarget = false;
                standRings.Add(im.rectTransform);
            }
        }

        void UpdateStandingMarkers()
        {
            if (target != null) target();   // keep Game.seeRing.radius updated for bench compatibility
            hand.gameObject.SetActive(false);
            label.gameObject.SetActive(false);
            if (dimImg != null) dimImg.gameObject.SetActive(false);
            var cam = Camera.main;
            if (cam == null)
            {
                for (int i = 0; i < standRings.Count; i++) standRings[i].gameObject.SetActive(false);
                return;
            }
            standCenters.Clear();
            standRadii.Clear();
            float invScale = 1f / Mathf.Max(0.01f, UI.Scale);
            for (int i = 0; i < standBoxes.Count; i++)
            {
                var box = standBoxes[i];
                Vector2 lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue);
                bool ok = true;
                for (int c = 0; c < 8; c++)
                {
                    var w = new Vector3((c & 1) == 0 ? box.min.x : box.max.x, (c & 2) == 0 ? box.min.y : box.max.y, (c & 4) == 0 ? box.min.z : box.max.z);
                    var s = cam.WorldToScreenPoint(w);
                    if (s.z <= 0f) { ok = false; break; }
                    lo = Vector2.Min(lo, new Vector2(s.x, s.y));
                    hi = Vector2.Max(hi, new Vector2(s.x, s.y));
                }
                if (!ok) { standCenters.Add(Vector2.zero); standRadii.Add(-1f); continue; }
                Vector2 mid = new Vector2((lo.x + hi.x) * 0.5f, Mathf.Lerp(lo.y, hi.y, customTarget ? customAnchorY : 0.58f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, mid, null, out var p);
                Vector2 half = (hi - lo) * 0.5f * invScale;
                // Compact marker strictly inside each building's visible upper footprint so it never cuts across adjacent roofs
                float r = Mathf.Clamp(Mathf.Min(half.x, half.y) * 0.44f, 18f, 28f);
                standCenters.Add(p);
                standRadii.Add(r);
            }
            // Shrink neighboring markers slightly if two standing buildings sit very close in screen space
            for (int a = 0; a < standRadii.Count; a++)
            {
                if (standRadii[a] <= 0f) continue;
                for (int b = a + 1; b < standRadii.Count; b++)
                {
                    if (standRadii[b] <= 0f) continue;
                    float dist = Vector2.Distance(standCenters[a], standCenters[b]);
                    float maxSum = Mathf.Max(28f, dist - 6f);
                    float sum = standRadii[a] + standRadii[b];
                    if (sum > maxSum)
                    {
                        float k = maxSum / sum;
                        standRadii[a] = Mathf.Max(15f, standRadii[a] * k);
                        standRadii[b] = Mathf.Max(15f, standRadii[b] * k);
                    }
                }
            }
            float pul = (Save.D != null && Save.D.rm) ? 1f : (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            for (int i = 0; i < standRings.Count; i++)
            {
                bool on = i < standRadii.Count && standRadii[i] > 0f;
                standRings[i].gameObject.SetActive(on);
                if (!on) continue;
                standRings[i].anchoredPosition = standCenters[i];
                standRings[i].sizeDelta = Vector2.one * (standRadii[i] * 2f * pul);
            }
            if (standRadii.Count > 0 && standRadii[0] > 0f) radius = standRadii[0];
        }

        static Texture2D RingTex()
        {
            var t = new Texture2D(128, 128); var px = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = new Vector2(x - 63.5f, y - 63.5f).magnitude / 64f;
                    px[y * 128 + x] = new Color(1, 1, 1, Mathf.Clamp01(1f - Mathf.Abs(d - 0.86f) / 0.08f));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        public void SetText(string s) { label.text = s; label.font = UI.CardFontFor(s); if (box != null) FitBox(); }

        // U-292(3): the lesson words in a cream box with a gold rim, dark ink text in the card font (no white outlined
        // headline over the town). The box takes the label's place above the ring.
        RectTransform box;
        public void Boxed()
        {
            if (box != null || label == null) return;
            box = UI.Node("box", transform);
            var rim = UI.Img("rim", box, "ui-pill-cream", C.Gold); rim.raycastTarget = false; UI.Stretch(rim.rectTransform);
            var bg = UI.Img("bg", box, "ui-pill-cream", Color.white); bg.raycastTarget = false; UI.Stretch(bg.rectTransform);
            bg.rectTransform.offsetMin = new Vector2(3f, 3f); bg.rectTransform.offsetMax = new Vector2(-3f, -3f);
            foreach (var fx in label.GetComponents<UnityEngine.UI.BaseMeshEffect>()) Destroy(fx);
            label.rectTransform.SetParent(box, false);
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            label.rectTransform.anchoredPosition = Vector2.zero;
            label.color = C.Ink; label.fontSize = 22; label.horizontalOverflow = HorizontalWrapMode.Overflow;
            FitBox();
            box.gameObject.SetActive(false);
        }

        void FitBox()
        {
            label.font = UI.CardFontFor(label.text);
            float w = Mathf.Clamp(label.preferredWidth + 36f, 140f, Mathf.Max(160f, UI.Size.x - 24f));
            box.sizeDelta = new Vector2(w, 44f);
            label.rectTransform.sizeDelta = new Vector2(w - 20f, 40f);
        }

        void Update()
        {
            if (life > 0f)
            {
                life -= Time.unscaledDeltaTime;
                if (life <= 0f) { Destroy(gameObject); return; }
            }
            if (noHand && !dim)
            {
                if (!standInit) InitStandingMarkers();
                if (standRings.Count > 0) { UpdateStandingMarkers(); return; }
            }
            var sp = target != null ? target() : null;
            bool on = sp.HasValue;
            ring.gameObject.SetActive(on); hand.gameObject.SetActive(on && !noHand); label.gameObject.SetActive(on);
            if (box != null) box.gameObject.SetActive(on);
            if (dimImg != null) dimImg.gameObject.SetActive(on && dim);
            if (!on) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(UI.root, sp.Value, null, out var p);
            var size = UI.Size;
            float pul = (Save.D != null && Save.D.rm) ? 1f : (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
            float R = radius * pul;

            float press = Mathf.Repeat(Time.unscaledTime, 1.2f);
            float k = (Save.D != null && Save.D.rm) ? 1f : (press < 0.15f || (press > 0.3f && press < 0.45f) ? 0.85f : 1f);

            // U-77a / U-77c / F003 / U-304: flip hand vertically near bottom edge (BLAST! button) & horizontally near right edge (booster rail).
            // On "Tap BLAST!" (nearBottom && !dim), frame the outer BLAST capsule with the ring and touch the top-right rim so "BLAST!" is never covered.
            // On booster spotlight intros (L9 Ball, L19 Net, L31 Sky Strike), place the hand ABOVE the chip pointing down so it NEVER covers the red count badge, dock, or lower chip.
            bool nearBottom = (p.y - (-size.y * 0.5f)) < 96f;
            bool nearRight = (size.x * 0.5f - p.x) < 68f;
            bool isBlastCue = nearBottom && !dim && label != null && !string.IsNullOrEmpty(label.text) && label.text.IndexOf("BLAST", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isBoostSpot = (dim || chipSpot) && (p.y - (-size.y * 0.5f)) < 320f && Mathf.Abs(p.x) > size.x * 0.25f;
            if (isBlastCue)
            {
                float ks = Overlays.K1Scale();
                ring.anchoredPosition = p;
                ring.sizeDelta = new Vector2(188f * ks * pul, 88f * ks * pul);
                hand.anchoredPosition = p + new Vector2(62f * ks, 26f * ks);
                hand.localScale = new Vector3(-k, -k, 1f);
            }
            else if (isBoostSpot)
            {
                float ks = Overlays.K1Scale();
                bool onRight = p.x >= 0f;
                ring.anchoredPosition = p;
                ring.sizeDelta = Vector2.one * R * 2.2f;
                hand.anchoredPosition = p + new Vector2((onRight ? -8f : 8f) * ks, 28f * ks);
                hand.localScale = new Vector3(onRight ? -k : k, -k, 1f);
            }
            else
            {
                ring.anchoredPosition = p;
                ring.sizeDelta = Vector2.one * R * 2.2f;
                float ox = nearRight ? 6f : (nearBottom ? 6f : -10f);
                float oy = nearBottom ? 14f : -14f;
                hand.anchoredPosition = p + new Vector2(ox, oy);
                hand.localScale = new Vector3(nearRight ? -k : k, nearBottom ? -k : k, 1f);
            }

            // F004: keep >= 14 pt horizontal screen margin on boxed tutorial hints ("Double-tap the TNT!") so they never hug the left edge
            float halfW = Mathf.Max(0f, size.x * 0.5f - (box != null ? box.sizeDelta.x * 0.5f + 14f : 156f));
            float lx = Mathf.Clamp(p.x, -halfW, halfW);
            float ly = nearBottom ? p.y + (isBlastCue ? 104f : R + 68f) : p.y + R + 40f;
            if (labelBelow && !nearBottom) ly = p.y - R - 56f;   // U-292(1): words under the ring (an old TNT sits above it)
            if (box != null) box.anchoredPosition = new Vector2(lx, ly);
            else label.rectTransform.anchoredPosition = new Vector2(lx, ly);

            if (dimMat != null)
            {
                Vector2 holeCenter = p + size * 0.5f;
                dimMat.SetVector(PropRectSize, new Vector4(size.x, size.y, 0f, 0f));
                dimMat.SetVector(PropHole, new Vector4(holeCenter.x, holeCenter.y, R * 0.94f, 24f));
            }
        }

        public bool Inside(Vector2 screen)
        {
            var sp = target != null ? target() : null; if (!sp.HasValue) return false;
            return Vector2.Distance(screen, sp.Value) <= (radius + 16f) * UI.Scale;
        }
    }

    // ---------------------------------------------------------------- U-102 Step (4): Network-Agnostic Mock Ads Layer
    // Zero ad network SDKs, zero network branding. Delegates automatically to Services.Ads once a real SDK is wired;
    // in Editor & Development builds provides a Sandbox Ad preview modal + full cadence/guard logging:
    // - Rewarded (L5+): win_x2, lose_tnt, booster_free_<key> (1/level/type); stays available even after buying No Ads.
    // - Interstitial (L15+, POST-WIN ONLY — NEVER after Lose): skips when noAds, <L15, first 120s of session,
    //   before Boss, right after RV (<60s), <2 wins since last interstitial, or <90s cooldown.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class MockAds
    {
        public const int RewardedFromLevel = Economy.RvFromLevel;
        public const int InterstitialFromLevel = Economy.InterstitialFromLevel;
        public const float SessionGraceSec = Economy.AdSessionGraceSec;
        public const float InterstitialCooldownSec = Economy.AdInterstitialCooldownSec;
        public const float PostRewardedCooldownSec = Economy.AdPostRewardedCooldownSec;
        public const int WinsBetweenInterstitials = Economy.AdWinsBetweenInterstitials;

        static float sessionStart = -1f;
        static float lastIntTime = -999f;
        static float lastRvTime = -999f;
        static int winsSinceInt;
        static int intShownSession;
        static Game lastGameRef;
        static string lastIntDecision = "";
        static readonly HashSet<string> freeBoosterUsed = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sessionStart = -1f;
            lastIntTime = -999f;
            lastRvTime = -999f;
            rvBusySince = -1f;
            winsSinceInt = 0;
            intShownSession = 0;
            lastGameRef = null;
            lastIntDecision = "";
            freeBoosterUsed.Clear();
        }

        public static bool AllowMockAds { get { return Store.Sandbox; } }
        // U-265: the real network is asked only when the master switch is on (Services.RewardedOn, OFF by default)
        public static bool RealRewardedReady() { return Services.RewardedOn && Services.Ads != null && !(Services.Ads is StubAds) && Services.Ads.RewardedReady(); }
        // U-265: one rewarded ad at a time (a double tap on a reward button opened two ads = two rewards); freed by the answer,
        // or after RvBusyMaxSec if a network never answers
        public const float RvBusyMaxSec = 90f;
        static float rvBusySince = -1f;
        public static bool RewardedBusy { get { return rvBusySince >= 0f && Time.realtimeSinceStartup - rvBusySince < RvBusyMaxSec; } }
        public static bool RewardedAvailable() { return RealRewardedReady() || AllowMockAds; }
        public static bool UsingRealAdsSdk() { return Services.Ads != null && !(Services.Ads is StubAds); }

        public static int WinsSinceInterstitial { get { return winsSinceInt; } }
        public static int InterstitialShownCount { get { return intShownSession; } }
        public static string LastInterstitialDecision { get { return lastIntDecision; } }

        // Editor/QA test helper: simulates session age & resets cadence counters cleanly without waiting 2 real minutes
        public static void ResetSessionForTest(float fakeElapsedSec = 0f, int initialWinsSinceInt = 0)
        {
            float now = Time.realtimeSinceStartup;
            sessionStart = now - Mathf.Max(0f, fakeElapsedSec);
            lastIntTime = -999f;
            lastRvTime = -999f;
            winsSinceInt = Mathf.Max(0, initialWinsSinceInt);
            rvBusySince = -1f;
            intShownSession = 0;
            lastIntDecision = "";
            freeBoosterUsed.Clear();
        }

        static void EnsureSession()
        {
            if (sessionStart < 0f) sessionStart = Time.realtimeSinceStartup;
        }

        static void SyncCurrentRun()
        {
            var g = UnityEngine.Object.FindAnyObjectByType<Game>();
            if (g != lastGameRef)
            {
                lastGameRef = g;
                freeBoosterUsed.Clear();
            }
        }

        public static void RecordWin()
        {
            EnsureSession();
            winsSinceInt++;
            freeBoosterUsed.Clear();
        }

        public static bool CanClaimFreeBooster(string boosterKey)
        {
            if (string.IsNullOrEmpty(boosterKey) || !RewardedAvailable()) return false;
            SyncCurrentRun();
            if (lastGameRef != null) return !lastGameRef.RvBoosterUsed;   // U-147.7: shared per-try cap (max 1 booster RV per try)
            return freeBoosterUsed.Count == 0;
        }

        public static void MarkFreeBoosterClaimed(string boosterKey)
        {
            if (string.IsNullOrEmpty(boosterKey)) return;
            SyncCurrentRun();
            freeBoosterUsed.Add(boosterKey);
            if (lastGameRef != null) lastGameRef.MarkRvBoosterUsed();
        }

        public static void ShowRewarded(string placement, string rewardDesc, Action<bool> done)
        {
            // U-129a: one answer per ad, whatever the network's SDK sends (a second "completed" paid twice)
            if (RewardedBusy) { Services.Log("rv_busy:" + placement); return; }   // U-265: the open ad answers; this tap does nothing
            var answer = done; bool answered = false;
            rvBusySince = Time.realtimeSinceStartup;
            done = ok => { if (answered) return; answered = true; rvBusySince = -1f; if (answer != null) answer(ok); };
            EnsureSession();
            Services.Log("rv_tap:" + placement);
            Services.Analytics.Event("ad_rv_tap", new Dictionary<string, object> { { "placement", placement }, { "mock", !RealRewardedReady() } });

            if (RealRewardedReady())
            {
                Services.Ads.ShowRewarded(placement, ok =>
                {
                    if (ok)
                    {
                        lastRvTime = Time.realtimeSinceStartup;
                        Services.Log("rv_complete:" + placement);
                        Services.Analytics.Event("ad_rv_complete", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                        Services.Analytics.Event("ad_rv_reward", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                    }
                    else
                    {
                        Services.Log("rv_cancel:" + placement);
                        Services.Analytics.Event("ad_rv_cancel", new Dictionary<string, object> { { "placement", placement }, { "mock", false } });
                    }
                    done?.Invoke(ok);
                });
                return;
            }

            if (!AllowMockAds || UI.root == null)
            {
                Services.Log("rv_unavailable:" + placement);
                done?.Invoke(false);
                return;
            }

            // Sandbox Rewarded Ad Preview Modal (zero real network/SDK)
            var m = UI.Full("mockAdModal", UI.root); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.03f, 0.06f, 0.14f, 0.80f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332, 316));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · AD" : "TEST · SANDBOX AD", Vector2.zero, 260f, 68f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tagWrap = UI.Node("tagWrap", panel.transform);
            tagWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            var tagPill = UI.Img("tagPill", tagWrap, "ui-pill-hud-dark");
            tagPill.raycastTarget = false;
            UI.Place(tagPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236, 24));
            UI.FitSlice(tagPill);
            var tagTxt = UI.Txt("t", tagPill.transform, "REWARDED · " + (placement ?? "ad").ToUpperInvariant(), 11, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
            tagTxt.font = UI.bodyBold; tagTxt.resizeTextForBestFit = true; tagTxt.resizeTextMinSize = 9; tagTxt.resizeTextMaxSize = 11;
            UI.Stretch(tagTxt.rectTransform, 8f, 2f, 8f, 2f);

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(14, 14, 12, 12); bVlg.spacing = 8f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;

            var playWrap = UI.Node("playWrap", box.transform);
            playWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;
            var playBadge = UI.Img("playBadge", playWrap, "ui-btn-sq-navy");
            playBadge.raycastTarget = false;
            UI.Place(playBadge.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46));
            var playIc = UI.Img("ic", playBadge.transform, "ui-ic-white-play");
            playIc.type = UnityEngine.UI.Image.Type.Simple; playIc.preserveAspect = true; playIc.raycastTarget = false;
            UI.Stretch(playIc.rectTransform, 11f, 11f, 11f, 11f);

            var rewTxt = UI.Txt("rew", box.transform, rewardDesc ?? "Bonus Reward", 15, C.Ink, true, TextAnchor.MiddleCenter);
            rewTxt.font = UI.bodyBold; rewTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            rewTxt.gameObject.AddComponent<LayoutElement>().minHeight = 22f;

            var note = UI.Txt("note", panel.transform, "Mock ad preview — no real ad SDK attached.", 12, C.Hex("#6B4208"), false, TextAnchor.MiddleCenter);
            note.font = UI.bodyBold;
            note.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            var row = UI.Node("btns", panel.transform);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 10f; hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;

            var skipBtn = UI.Btn("skipAd", row, "ui-pill-ice", "SKIP", 16, () =>
            {
                Services.Log("rv_mock_skip:" + placement);
                Services.Analytics.Event("ad_rv_cancel", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                UnityEngine.Object.Destroy(m.gameObject);
                done?.Invoke(false);
            }, C.Ink, Color.clear);
            if (skipBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text st) st.font = UI.bodyBold;

            var okBtn = UI.Btn("completeAd", row, "ui-btn-green-rect", "COMPLETE AD", 15, () =>
            {
                lastRvTime = Time.realtimeSinceStartup;
                Services.Log("rv_mock_ok:" + placement);
                Services.Analytics.Event("ad_rv_complete", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                Services.Analytics.Event("ad_rv_reward", new Dictionary<string, object> { { "placement", placement }, { "mock", true } });
                UnityEngine.Object.Destroy(m.gameObject);
                done?.Invoke(true);
            }, Color.white, C.Hex("#135E24"));
            if (okBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ot) { ot.font = UI.bodyBold; UI.Stretch(ot.rectTransform, 6f, 6f, 6f, 3f); }

            UI.Run(UI.Tween(0.20f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }

        // POST-WIN Interstitial ONLY (never called after Lose!)
        public static void TryShowPostWinInterstitial(int levelN, string placement, bool watchedRvThisWin, Action onContinue)
        {
            EnsureSession();
            float now = Time.realtimeSinceStartup;

            if (Save.D.shop.noAds)
            {
                lastIntDecision = "skip:no_ads"; Services.Log("int_skip:no_ads");
                onContinue?.Invoke(); return;
            }
            if (levelN < InterstitialFromLevel)
            {
                lastIntDecision = "skip:below_L15"; Services.Log("int_skip:below_L15:" + levelN);
                onContinue?.Invoke(); return;
            }
            if (now - sessionStart < SessionGraceSec)
            {
                lastIntDecision = "skip:grace_120s"; Services.Log("int_skip:grace_120s");
                onContinue?.Invoke(); return;
            }
            var nextLi = App.I != null ? App.I.Info(levelN) : null;
            if (nextLi != null && nextLi.boss)
            {
                lastIntDecision = "skip:before_boss"; Services.Log("int_skip:before_boss");
                onContinue?.Invoke(); return;
            }
            if (watchedRvThisWin || (now - lastRvTime < PostRewardedCooldownSec))
            {
                lastIntDecision = "skip:after_rv"; Services.Log("int_skip:after_rv");
                onContinue?.Invoke(); return;
            }
            if (winsSinceInt < WinsBetweenInterstitials)
            {
                lastIntDecision = "skip:wins_lt_2"; Services.Log("int_skip:wins_lt_2:" + winsSinceInt);
                onContinue?.Invoke(); return;
            }
            if (now - lastIntTime < InterstitialCooldownSec)
            {
                lastIntDecision = "skip:cooldown_90s"; Services.Log("int_skip:cooldown_90s");
                onContinue?.Invoke(); return;
            }

            bool isMock = !UsingRealAdsSdk();
            if (isMock && (!AllowMockAds || UI.root == null))
            {
                lastIntDecision = "skip:no_sdk";
                Services.Log("int_skip:no_sdk");
                onContinue?.Invoke();
                return;
            }

            // All cadence guards passed: fire interstitial!
            winsSinceInt = 0;
            lastIntTime = now;
            intShownSession++;
            lastIntDecision = "shown:" + placement;
            Services.Ads?.ShowInterstitial(placement, levelN - 1);
            Services.Analytics.Event("ad_int_show", new Dictionary<string, object>
            {
                { "placement", placement }, { "level", levelN }, { "mock", isMock }
            });

            if (!isMock)
            {
                onContinue?.Invoke();
                return;
            }

            // Sandbox Interstitial Preview Modal (with Remove Ads upsell & instant Continue)
            var m = UI.Full("mockIntModal", UI.root); m.SetAsLastSibling();
            UI.Blocker(m, new Color(0.03f, 0.05f, 0.12f, 0.88f));
            var col = UI.SafeColumn("col", m, UI.MaxContentWidth);

            var panel = UI.Img("panel", col, "ui-panel-clean");
            UI.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(332, 336));
            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 52, 20);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            var csf = panel.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var rib = Screens.Ribbon(panel.transform, Store.TestStore ? "TEST STORE · AD" : "TEST · SANDBOX AD", Vector2.zero, 260f, 68f);
            rib.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rib.anchorMin = rib.anchorMax = new Vector2(0.5f, 1f);
            rib.pivot = new Vector2(0.5f, 0.5f);
            rib.anchoredPosition = new Vector2(0, 6f);

            var tagWrap = UI.Node("tagWrap", panel.transform);
            tagWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
            var tagPill = UI.Img("tagPill", tagWrap, "ui-pill-hud-dark");
            tagPill.raycastTarget = false;
            UI.Place(tagPill.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(256, 24));
            UI.FitSlice(tagPill);
            var tagTxt = UI.Txt("t", tagPill.transform, "INTERSTITIAL · POST-WIN · LV." + levelN, 11, C.Hex("#FFE27A"), true, TextAnchor.MiddleCenter);
            tagTxt.font = UI.bodyBold; tagTxt.resizeTextForBestFit = true; tagTxt.resizeTextMinSize = 9; tagTxt.resizeTextMaxSize = 11;
            UI.Stretch(tagTxt.rectTransform, 8f, 2f, 8f, 2f);

            var box = UI.Img("box", panel.transform, "ui-pill-ice");
            var bVlg = box.gameObject.AddComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(14, 14, 10, 10); bVlg.spacing = 6f;
            bVlg.childAlignment = TextAnchor.MiddleCenter;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;

            var desc = UI.Txt("desc", box.transform, "Full-screen ad break (mock)\nPost-win only from Lv.15+ (≥2 wins & ≥90s)\nNever shown after losing.", 13, C.Ink, true, TextAnchor.MiddleCenter);
            desc.font = UI.bodyBold; desc.horizontalOverflow = HorizontalWrapMode.Wrap; desc.lineSpacing = 1.12f;
            desc.gameObject.AddComponent<LayoutElement>().minHeight = 56f;

            var contWrap = UI.Node("contWrap", panel.transform);
            contWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;
            var contBtn = UI.Btn("closeInt", contWrap, "ui-btn-green-rect", "CLOSE & CONTINUE", 18, () =>
            {
                Services.Log("int_mock_close:" + placement);
                UnityEngine.Object.Destroy(m.gameObject);
                onContinue?.Invoke();
            }, Color.white, C.Hex("#135E24"));
            if (contBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text ct) { ct.font = UI.bodyBold; UI.Stretch(ct.rectTransform, 8f, 6f, 8f, 3f); }
            UI.Place((RectTransform)contBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(262, 52));

            if (Store.NoAdsForSale)   // U-228
            {
                var naDef = Iap.NoAds;
                string pStr = Store.Price(naDef.id);
                var naWrap = UI.Node("naWrap", panel.transform);
                naWrap.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;
                var naBtn = UI.Btn("removeAdsInt", naWrap, "ui-btn-gold-rect", "REMOVE ADS · " + pStr, 15, () =>
                {
                    Overlays.BuyInline(m, naDef.id, "REMOVE ADS", "Removes all interstitial ads forever\n(Rewarded bonuses stay free!)", () =>
                    {
                        UI.Toast("Remove Ads activated!");
                        if (m == null) return;   // already closed: the game has moved on
                        UnityEngine.Object.Destroy(m.gameObject);
                        onContinue?.Invoke();
                    });
                }, Color.white, C.Hex("#7D3B02"));
                if (naBtn.GetComponentInChildren<UnityEngine.UI.Text>() is UnityEngine.UI.Text nat) { nat.font = UI.bodyBold; UI.Stretch(nat.rectTransform, 8f, 4f, 8f, 2f); }
                UI.Place((RectTransform)naBtn.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(246, 40));
            }

            UI.Run(UI.Tween(0.20f, x => { if (panel != null) panel.transform.localScale = Vector3.one * UI.PopIn(x); }));
        }
    }

    // Re-invokes a layout callback whenever a watched SafeColumn RectTransform changes height or safe anchors (notch/resize)
    internal class RectHeightWatcher : MonoBehaviour
    {
        RectTransform target;
        Action onChange;
        float lastH = -1f, lastMinY = -1f, lastMaxY = -1f;

        public void Bind(RectTransform rt, Action cb)
        {
            target = rt;
            onChange = cb;
            if (rt != null)
            {
                lastH = rt.rect.height;
                lastMinY = rt.anchorMin.y;
                lastMaxY = rt.anchorMax.y;
            }
        }

        void LateUpdate()
        {
            if (target == null || onChange == null) return;
            float h = target.rect.height;
            float minY = target.anchorMin.y;
            float maxY = target.anchorMax.y;
            if (Mathf.Abs(h - lastH) > 1f || Mathf.Abs(minY - lastMinY) > 0.0005f || Mathf.Abs(maxY - lastMaxY) > 0.0005f)
            {
                lastH = h; lastMinY = minY; lastMaxY = maxY;
                onChange();
            }
        }
    }

    // F134: Ref-counted hide/restore for an underlying modal's card column (GetMore / MoreLives) while CoinShortage is stacked on top (including same-frame Daily Gift reopen)
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal class ModalHideBehind : MonoBehaviour
    {
        static readonly Dictionary<GameObject, int> hiddenCounts = new Dictionary<GameObject, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => hiddenCounts.Clear();

        GameObject hiddenTarget;
        Action restoreCb;

        public void Bind(GameObject target, Action onRestore = null)
        {
            if (target == null) return;
            int c;
            if (!hiddenCounts.TryGetValue(target, out c))
            {
                if (!target.activeSelf) return;
                target.SetActive(false);
                hiddenCounts[target] = 1;
            }
            else
            {
                hiddenCounts[target] = c + 1;
            }
            hiddenTarget = target;
            restoreCb = onRestore;
        }

        void OnDestroy()
        {
            if (hiddenTarget == null) return;
            var t = hiddenTarget;
            var cb = restoreCb;
            hiddenTarget = null;
            restoreCb = null;
            int c;
            if (hiddenCounts.TryGetValue(t, out c))
            {
                c--;
                if (c <= 0)
                {
                    hiddenCounts.Remove(t);
                    if (t != null)
                    {
                        t.SetActive(true);
                        cb?.Invoke();
                    }
                }
                else
                {
                    hiddenCounts[t] = c;
                }
            }
        }
    }
}
