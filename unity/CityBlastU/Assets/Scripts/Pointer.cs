// One pointer API over both Unity input back ends: the Input System package (ENABLE_INPUT_SYSTEM) or the old Input
// Manager (ENABLE_LEGACY_INPUT_MANAGER). Whichever the project's Player setting "Active Input Handling" enables compiles.
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
#endif

namespace CityBlast
{
    public struct Pt { public int id; public Vector2 pos; public bool began, ended; }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public static class Pointer
    {
        static readonly List<Pt> list = new List<Pt>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { list.Clear(); lastBack = -9f;
#if ENABLE_INPUT_SYSTEM
            enhanced = false; backHooked = false; backEvt = false;
#endif
 }
#if ENABLE_INPUT_SYSTEM
        static bool enhanced;
#endif

        // touches (or the mouse's left button as id 0), screen pixels, origin bottom-left
        public static List<Pt> Read()
        {
            list.Clear();
#if ENABLE_INPUT_SYSTEM
            if (!enhanced) { EnhancedTouchSupport.Enable(); enhanced = true; }
            foreach (var t in ETouch.activeTouches)
                list.Add(new Pt { id = t.touchId, pos = t.screenPosition, began = t.phase == UnityEngine.InputSystem.TouchPhase.Began,
                    ended = t.phase == UnityEngine.InputSystem.TouchPhase.Ended || t.phase == UnityEngine.InputSystem.TouchPhase.Canceled });
            if (list.Count == 0 && Mouse.current != null)
            {
                var m = Mouse.current;
                if (m.leftButton.isPressed || m.leftButton.wasReleasedThisFrame)
                    list.Add(new Pt { id = -1, pos = m.position.ReadValue(), began = m.leftButton.wasPressedThisFrame, ended = m.leftButton.wasReleasedThisFrame });
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i);
                list.Add(new Pt { id = t.fingerId, pos = t.position, began = t.phase == UnityEngine.TouchPhase.Began,
                    ended = t.phase == UnityEngine.TouchPhase.Ended || t.phase == UnityEngine.TouchPhase.Canceled });
            }
            if (list.Count == 0 && (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0)))
                list.Add(new Pt { id = -1, pos = Input.mousePosition, began = Input.GetMouseButtonDown(0), ended = Input.GetMouseButtonUp(0) });
#endif
            return list;
        }

        public static float Wheel()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.scroll.ReadValue().y / 120f : 0f;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.mouseScrollDelta.y;
#else
            return 0f;
#endif
        }

        // U-300(2): the Android Back button this frame (both input back ends report it as Escape). Not a debug key: every build.
        // U-344(1) (build 109, round 2: the first Back after opening the app did nothing, 4/4 cards, the second one worked): on Android
        // the Input System's keyboard only appears with the first key event, and the first wasPressedThisFrame read of a control
        // compares this frame's end state with the last frame's (ButtonControl's own remark), so a Back tap (down and up in the same
        // frame) on the new device was missed once. Now a press also comes from the event stream (InputSystem.onEvent sees each
        // key-down before it is written into the state) and, with Active Input Handling "Both" (this project), from the old Input
        // Manager. One Back per 0.3 s: two back ends (or a key repeat) reporting the same press never close two cards.
        static float lastBack = -9f;
        public static bool Back()
        {
            bool hit = false;
#if ENABLE_INPUT_SYSTEM
            HookBack();
            var kb = Keyboard.current; if (kb != null && kb.escapeKey.wasPressedThisFrame) hit = true;
            if (backEvt) { backEvt = false; hit = true; }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape)) hit = true;
#endif
            if (!hit) return false;
            float t = Time.unscaledTime;
            if (t - lastBack < 0.3f) return false;
            lastBack = t; return true;
        }
#if ENABLE_INPUT_SYSTEM
        static bool backHooked, backEvt;
        static readonly System.Action<UnityEngine.InputSystem.LowLevel.InputEventPtr, InputDevice> backCb = OnBackEvent;
        static void HookBack()
        {
            if (backHooked) return;
            backHooked = true;
            InputSystem.onEvent -= backCb;   // the same delegate: never twice, even when statics outlive a Play session
            InputSystem.onEvent += backCb;
        }
        // before the event is applied: Escape down in the event while the key is still up in the state = a new press
        static void OnBackEvent(UnityEngine.InputSystem.LowLevel.InputEventPtr e, InputDevice d)
        {
            var kb = d as Keyboard; if (kb == null) return;
#if UNITY_EDITOR
            // Escape typed in another Editor window (Scene, Console) is an editor update, not the game's
            if ((UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType & UnityEngine.InputSystem.LowLevel.InputUpdateType.Editor) != 0) return;
#endif
            if (!e.IsA<UnityEngine.InputSystem.LowLevel.StateEvent>() && !e.IsA<UnityEngine.InputSystem.LowLevel.DeltaStateEvent>()) return;
            float v;
            if (kb.escapeKey.ReadValueFromEvent(e, out v) && v >= 0.5f && !kb.escapeKey.isPressed) backEvt = true;
        }
#endif

        public static bool Key(string k)   // keys pressed this frame: "b" BLAST, "r" retry, "n" next, "1".."5" (and "7") levels, "j" bond mode, "f1" overlay
        {
            // U-240(5): debug and bench keys only in the Editor and Development builds (an iPad keyboard must not restart a level)
            // (runtime check: the DEVELOPMENT_BUILD define is deprecated in Unity 6 and warns at compile)
            if (!Application.isEditor && !Debug.isDebugBuild) return false;
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current; if (kb == null) return false;
            switch (k)
            {
                case "b": return kb.bKey.wasPressedThisFrame;
                case "space": return kb.spaceKey.wasPressedThisFrame;
                case "r": return kb.rKey.wasPressedThisFrame;
                case "n": return kb.nKey.wasPressedThisFrame;
                case "j": return kb.jKey.wasPressedThisFrame;
                case "1": return kb.digit1Key.wasPressedThisFrame;
                case "2": return kb.digit2Key.wasPressedThisFrame;
                case "3": return kb.digit3Key.wasPressedThisFrame;
                case "4": return kb.digit4Key.wasPressedThisFrame;
                case "5": return kb.digit5Key.wasPressedThisFrame;
                case "7": return kb.digit7Key.wasPressedThisFrame;
                case "f1": return kb.f1Key.wasPressedThisFrame;
                case "p": return kb.pKey.wasPressedThisFrame;
            }
            return false;
#elif ENABLE_LEGACY_INPUT_MANAGER
            switch (k)
            {
                case "b": return Input.GetKeyDown(KeyCode.B);
                case "space": return Input.GetKeyDown(KeyCode.Space);
                case "r": return Input.GetKeyDown(KeyCode.R);
                case "n": return Input.GetKeyDown(KeyCode.N);
                case "j": return Input.GetKeyDown(KeyCode.J);
                case "1": return Input.GetKeyDown(KeyCode.Alpha1);
                case "2": return Input.GetKeyDown(KeyCode.Alpha2);
                case "3": return Input.GetKeyDown(KeyCode.Alpha3);
                case "4": return Input.GetKeyDown(KeyCode.Alpha4);
                case "5": return Input.GetKeyDown(KeyCode.Alpha5);
                case "7": return Input.GetKeyDown(KeyCode.Alpha7);
                case "f1": return Input.GetKeyDown(KeyCode.F1);
                case "p": return Input.GetKeyDown(KeyCode.P);
            }
            return false;
#else
            return false;
#endif
        }
    }
}
