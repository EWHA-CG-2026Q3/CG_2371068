using UnityEngine;
using UnityEngine.InputSystem;

namespace SilentPavilion.Final
{
    public sealed class FinalNameTag : MonoBehaviour
    {
        public string caption;
        public Vector3 offset = Vector3.up;
        public bool localOffset;
        static bool shown;
        static int activeTags;
        static InputAction toggle;
        static GUIStyle style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState()
        {
            shown = false;
            activeTags = 0;
            toggle?.Dispose();
            toggle = null;
            style = null;
        }

        void OnEnable()
        {
            if (activeTags++ != 0) return;
            toggle = new InputAction("Toggle grading labels", InputActionType.Button, "<Keyboard>/l");
            toggle.performed += FlipLabels;
            toggle.Enable();
        }

        void OnDisable()
        {
            if (--activeTags != 0) return;
            toggle.Dispose();
            toggle = null;
        }

        static void FlipLabels(InputAction.CallbackContext context) => shown = !shown;

        void OnGUI()
        {
            if (!shown || Event.current.type != EventType.Repaint) return;
            Camera camera = Camera.main;
            if (camera == null) return;
            Vector3 p = camera.WorldToScreenPoint(localOffset ? transform.TransformPoint(offset) : transform.position + offset);
            if (p.z < .19f || p.z > 16 || p.x < 0 || p.x > Screen.width || p.y < 0 || p.y > Screen.height) return;
            if (style == null)
            {
                var font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR" }, 15);
                style = new GUIStyle(GUI.skin.box) { font = font, fontSize = 15, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(9, 9, 3, 3) };
                style.normal.textColor = new Color(.93f, .91f, .83f);
            }
            Vector2 size = style.CalcSize(new GUIContent(caption));
            GUI.Box(new Rect(Mathf.Clamp(p.x - size.x / 2, 0, Mathf.Max(0, Screen.width - size.x)),
                Screen.height - p.y, size.x, size.y), caption, style);
        }
    }
}
