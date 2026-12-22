using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

// A text component for Canvas UI that draws Khmer correctly.
//
// TextMeshPro cannot shape Khmer (vowels before consonants, subscript
// consonants). This component lays the text out with UI Toolkit's Advanced
// Text Generator instead, and draws it exactly over this object's rectangle.
// Use it like a normal text object: move and resize it in the Scene view, and
// set the text, size and colour in the Inspector. Hiding the object (or a
// parent) hides the text.
//
// Works with Screen Space - Overlay canvases. The text appears in Play mode.
// Needs Project Settings > UI Toolkit > Enable Advanced Text Generator
// (Tools > Khmer Quiz > Set Up Game Scene turns it on).
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class KhmerText : MonoBehaviour
{
    [TextArea(1, 4)]
    [SerializeField] private string text = "ខ្មែរ";
    [Tooltip("Size in Canvas units, like a normal UI text.")]
    [SerializeField] private float fontSize = 36f;
    [SerializeField] private Color color = Color.white;
    [SerializeField] private TextAnchor alignment = TextAnchor.MiddleCenter;
    [SerializeField] private bool wrap = true;
    [Tooltip("Leave empty to use Resources/Fonts/Battambang-Regular.")]
    [SerializeField] private Font font;

    private Label label;
    private readonly Vector3[] corners = new Vector3[4];

    public string Text
    {
        get => text;
        set
        {
            text = value ?? "";
            if (label != null) label.text = text;
        }
    }

    public Color Color
    {
        get => color;
        set
        {
            color = value;
            if (label != null) label.style.color = value;
        }
    }

    public float FontSize
    {
        get => fontSize;
        set
        {
            fontSize = value;
            UpdateLayout();
        }
    }

    private void OnEnable()
    {
        // Older versions drew into a RawImage on this object; hide it.
        var raw = GetComponent<RawImage>();
        if (raw != null) raw.enabled = false;

        if (font == null) font = Resources.Load<Font>("Fonts/Battambang-Regular");

        TryAttach();
    }

    // Adds this text's label to the shared panel. The panel may not be ready
    // on the first frame, so this is retried every frame until it works.
    private void TryAttach()
    {
        if (label != null) return;

        var root = SharedPanel.Root;
        if (root == null) return;

        label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.style.position = Position.Absolute;
        label.style.marginLeft = 0;
        label.style.marginRight = 0;
        label.style.marginTop = 0;
        label.style.marginBottom = 0;
        label.style.paddingLeft = 0;
        label.style.paddingRight = 0;
        label.style.paddingTop = 0;
        label.style.paddingBottom = 0;
        label.style.unityTextGenerator = TextGeneratorType.Advanced;
        root.Add(label);
        SharedPanel.Users++;

        ApplyStyle();
        UpdateLayout();
    }

    private void OnDisable()
    {
        if (label == null) return;
        label.RemoveFromHierarchy();
        label = null;
        SharedPanel.Release();
    }

    private void OnValidate()
    {
        ApplyStyle();
    }

    private void LateUpdate()
    {
        TryAttach();
        UpdateLayout();
    }

    private void ApplyStyle()
    {
        if (label == null) return;

        label.text = text;
        label.style.color = color;
        label.style.unityTextAlign = alignment;
        label.style.whiteSpace = wrap ? WhiteSpace.Normal : WhiteSpace.NoWrap;
        if (font != null) label.style.unityFontDefinition = FontDefinition.FromFont(font);
    }

    // Puts the label over this object's rectangle on screen.
    private void UpdateLayout()
    {
        if (label == null || label.panel == null) return;

        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;
        Rect screen = canvas.rootCanvas.pixelRect;
        if (screen.width <= 0f || screen.height <= 0f) return;

        var rt = (RectTransform)transform;
        rt.GetWorldCorners(corners); // overlay canvas: world = screen pixels

        // Screen pixels (origin bottom-left) -> panel units (origin top-left),
        // using the panel's own size so it matches whatever view draws it.
        Rect panelRect = label.panel.visualTree.layout;
        Vector2 topLeft, bottomRight;
        if (panelRect.width > 0f && panelRect.height > 0f &&
            !float.IsNaN(panelRect.width) && !float.IsNaN(panelRect.height))
        {
            float sx = panelRect.width / screen.width;
            float sy = panelRect.height / screen.height;
            topLeft = new Vector2(corners[1].x * sx, (screen.height - corners[1].y) * sy);
            bottomRight = new Vector2(corners[3].x * sx, (screen.height - corners[3].y) * sy);
        }
        else
        {
            topLeft = RuntimePanelUtils.ScreenToPanel(label.panel,
                new Vector2(corners[1].x, screen.height - corners[1].y));
            bottomRight = RuntimePanelUtils.ScreenToPanel(label.panel,
                new Vector2(corners[3].x, screen.height - corners[3].y));
        }

        float width = bottomRight.x - topLeft.x;
        float height = bottomRight.y - topLeft.y;
        if (width <= 0f || height <= 0f) return;

        label.style.left = topLeft.x;
        label.style.top = topLeft.y;
        label.style.width = width;
        label.style.height = height;

        // Canvas units -> panel units (includes Canvas scaling and any
        // scale animation on this object).
        float unitsToPanel = rt.rect.height > 0f ? height / rt.rect.height : 1f;
        label.style.fontSize = fontSize * unitsToPanel;
    }

    // One full-screen UI Toolkit panel shared by every KhmerText.
    private static class SharedPanel
    {
        private const string HostName = "KhmerText Layer";

        private static GameObject host;
        private static UIDocument document;
        public static int Users;

        // Null until the panel is ready (usually the first frame).
        public static VisualElement Root
        {
            get
            {
                if (document == null) Create();
                if (document == null) return null;

                var root = document.rootVisualElement;
                if (root == null) return null;

                if (!configured)
                {
                    root.pickingMode = PickingMode.Ignore;
                    root.style.position = Position.Absolute;
                    root.style.left = 0;
                    root.style.top = 0;
                    root.style.right = 0;
                    root.style.bottom = 0;
                    root.style.unityTextGenerator = TextGeneratorType.Advanced;
                    configured = true;
                }
                return root;
            }
        }

        private static bool configured;

        private static void Create()
        {
            // Remove hidden panels made by an earlier version of this script.
            foreach (var old in Resources.FindObjectsOfTypeAll<UIDocument>())
                if (old != null && old.gameObject.name == "KhmerText Panel (hidden)")
                    DestroySafe(old.gameObject);

            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "KhmerTextPanelSettings";
            settings.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = 1f;
            settings.sortingOrder = 100;

            // A normal object in the scene (UI Toolkit does not start panels
            // on hidden objects). It is removed with the scene.
            host = new GameObject(HostName);
            document = host.AddComponent<UIDocument>();
            document.panelSettings = settings;

            configured = false;
            Users = 0;
        }

        public static void Release()
        {
            Users = Mathf.Max(0, Users - 1);
            if (Users > 0 || host == null) return;

            var settings = document != null ? document.panelSettings : null;
            DestroySafe(host);
            if (settings != null)
            {
                DestroySafe(settings.themeStyleSheet);
                DestroySafe(settings);
            }
            host = null;
            document = null;
            configured = false;
        }

        private static void DestroySafe(Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Object.Destroy(obj);
            else Object.DestroyImmediate(obj);
        }
    }
}
