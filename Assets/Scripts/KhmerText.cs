using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

// TextMeshPro cannot shape Khmer (vowels before consonants, subscript
// consonants). This component lays the text out with UI Toolkit's Advanced

// Works with Screen Space - Overlay canvases. The text appears in Play mode.
// Needs Project Settings > UI Toolkit > Enable Advanced Text Generator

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
    [Tooltip("Keep every space as typed (otherwise several spaces show as one).")]
    [SerializeField] private bool keepSpaces = true;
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

    public Font Font
    {
        get => font;
        set
        {
            font = value;
            if (label != null && font != null)
                label.style.unityFontDefinition = FontDefinition.FromFont(font);
        }

        
    }

    public TextAnchor Alignment
    {
        get => alignment;
        set
        {
            alignment = value;
            if (label != null) label.style.unityTextAlign = value;
        }
    }
    
    private void OnEnable()
    {
        var raw = GetComponent<RawImage>();
        if (raw != null) raw.enabled = false;

        if (font == null) font = Resources.Load<Font>("Fonts/Battambang-Regular");

        TryAttach();
    }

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
        label.style.whiteSpace = keepSpaces
            ? (wrap ? WhiteSpace.PreWrap : WhiteSpace.Pre)
            : (wrap ? WhiteSpace.Normal : WhiteSpace.NoWrap);
        if (font != null) label.style.unityFontDefinition = FontDefinition.FromFont(font);
    }

    private void UpdateLayout()
    {
        if (label == null || label.panel == null) return;

        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;
        Rect screen = canvas.rootCanvas.pixelRect;
        if (screen.width <= 0f || screen.height <= 0f) return;

        var rt = (RectTransform)transform;
        rt.GetWorldCorners(corners);

        Camera cam = (canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? null
            : canvas.rootCanvas.worldCamera;

        Vector2 screenTopLeft = RectTransformUtility.WorldToScreenPoint(cam, corners[1]);
        Vector2 screenBottomRight = RectTransformUtility.WorldToScreenPoint(cam, corners[3]);

    
        // using the panel's own size so it matches whatever view draws it.
        Rect panelRect = label.panel.visualTree.layout;
        Vector2 topLeft, bottomRight;
        if (panelRect.width > 0f && panelRect.height > 0f &&
            !float.IsNaN(panelRect.width) && !float.IsNaN(panelRect.height))
        {
            float sx = panelRect.width / screen.width;
            float sy = panelRect.height / screen.height;
            topLeft = new Vector2(screenTopLeft.x * sx, (screen.height - screenTopLeft.y) * sy);
            bottomRight = new Vector2(screenBottomRight.x * sx, (screen.height - screenBottomRight.y) * sy);
        }
        else
        {
            topLeft = RuntimePanelUtils.ScreenToPanel(label.panel,
                new Vector2(screenTopLeft.x, screen.height - screenTopLeft.y));
            bottomRight = RuntimePanelUtils.ScreenToPanel(label.panel,
                new Vector2(screenBottomRight.x, screen.height - screenBottomRight.y));
        }

        float width = bottomRight.x - topLeft.x;
        float height = bottomRight.y - topLeft.y;
        if (width <= 0f || height <= 0f) return;

        label.style.left = topLeft.x;
        label.style.top = topLeft.y;
        label.style.width = width;
        label.style.height = height;

        float unitsToPanel = rt.rect.height > 0f ? height / rt.rect.height : 1f;
        label.style.fontSize = fontSize * unitsToPanel;
    }

    private static class SharedPanel
    {
        private const string HostName = "KhmerText Layer";

        private static GameObject host;
        private static UIDocument document;
        public static int Users;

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
            foreach (var old in Resources.FindObjectsOfTypeAll<UIDocument>())
                if (old != null && old.gameObject.name == "KhmerText Panel (hidden)")
                    DestroySafe(old.gameObject);

            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "KhmerTextPanelSettings";
            settings.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            settings.scaleMode = PanelScaleMode.ConstantPixelSize;
            settings.scale = 1f;
            settings.sortingOrder = 100;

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
