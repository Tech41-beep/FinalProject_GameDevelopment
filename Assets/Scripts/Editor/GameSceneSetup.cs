using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Khmer Quiz > Set Up Game Scene
//
// Builds the HUD into the open scene as real objects you can select, move
// and restyle in the Scene view and Inspector:
//
//   GameHUD (Canvas)
//     ScorePanel      Title, Value
//     QuestionPanel   QuestionText, AnswersText, FeedbackText
//     QuestionRecord  Title, Value, ProgressBar/Fill
//     Hearts          Heart1, Heart2, Heart3
//
// It also turns on the Advanced Text Generator (needed for Khmer), creates the
// answer gates under the GateQuestionManager, links the RandomQuestionManager,
// and saves the scene. Running it again keeps your existing HUD; use
// "Rebuild HUD" to replace it with a fresh one.
public static class GameSceneSetup
{
    private const string CardSpritePath = "Assets/Sprites/HUD/Card.png";
    private const string HeartSpritePath = "Assets/Sprites/HUD/Heart.png";

    private static readonly Color CardColor = new Color(0.06f, 0.09f, 0.16f, 0.78f);
    private static readonly Color Accent = new Color(1f, 0.8f, 0.25f, 1f);
    private static readonly Color HeartColor = new Color(0.95f, 0.25f, 0.33f, 1f);

    [MenuItem("Tools/Khmer Quiz/Set Up Game Scene")]
    public static void SetUp()
    {
        Run(false);
    }

    [MenuItem("Tools/Khmer Quiz/Rebuild HUD")]
    public static void RebuildHud()
    {
        if (!EditorUtility.DisplayDialog("Khmer Quiz",
                "Delete the GameHUD in this scene and build a new one?\nChanges you made to it will be lost.",
                "Rebuild", "Cancel"))
            return;

        Run(true);
    }

    private static void Run(bool rebuildHud)
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Khmer Quiz", "Stop Play mode first, then run this again.", "OK");
            return;
        }

        AssetDatabase.Refresh();
        var report = new System.Text.StringBuilder();

        report.AppendLine(EnableAdvancedText()
            ? "✓ Advanced Text Generator is on (Khmer shaping)."
            : "✗ Turn on Project Settings > UI Toolkit > Enable Advanced Text Generator.");

        var card = ImportSprite(CardSpritePath, new Vector4(22, 22, 22, 22));
        var heart = ImportSprite(HeartSpritePath, Vector4.zero);

        var scene = EditorSceneManager.GetActiveScene();

        // ----- HUD -----
        var hud = UnityEngine.Object.FindFirstObjectByType<GameHud>(FindObjectsInactive.Include);
        if (hud != null && rebuildHud)
        {
            Undo.DestroyObjectImmediate(hud.gameObject);
            hud = null;
        }

        if (hud == null)
        {
            hud = BuildHud(card, heart);
            Undo.RegisterCreatedObjectUndo(hud.gameObject, "Create GameHUD");
            report.AppendLine("✓ Built GameHUD: ScorePanel, QuestionPanel, QuestionRecord, Hearts.");
        }
        else
        {
            report.AppendLine("✓ GameHUD already in scene (kept your design).");
        }

        // ----- answer gates -----
        var gates = UnityEngine.Object.FindFirstObjectByType<GateQuestionManager>(FindObjectsInactive.Include);
        if (gates != null)
        {
            Undo.RegisterFullObjectHierarchyUndo(gates.gameObject, "Create Gates");
            gates.CreateGates();
            EditorUtility.SetDirty(gates);
            report.AppendLine("✓ Answer gates are in the scene under " + gates.name + ".");
        }
        else
        {
            report.AppendLine("✗ No GateQuestionManager in this scene.");
        }

        // ----- random question manager -----
        var random = UnityEngine.Object.FindFirstObjectByType<RandomQuestionManager>(FindObjectsInactive.Include);
        if (random != null && gates != null)
        {
            var so = new SerializedObject(random);
            var prop = so.FindProperty("multipleChoiceManager");
            if (prop != null && prop.objectReferenceValue == null)
            {
                prop.objectReferenceValue = gates;
                so.ApplyModifiedProperties();
            }
            report.AppendLine("✓ RandomQuestionManager linked.");
        }
        else if (random == null)
        {
            report.AppendLine("✗ No RandomQuestionManager in this scene.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = hud.gameObject;
        EditorGUIUtility.PingObject(hud.gameObject);

        report.AppendLine();
        report.AppendLine("Scene saved. Select GameHUD in the Hierarchy to edit the HUD.");

        Debug.Log("Khmer Quiz setup:\n" + report);
        EditorUtility.DisplayDialog("Khmer Quiz", report.ToString(), "OK");
    }

    // ---------- HUD builder ----------

    private static GameHud BuildHud(Sprite card, Sprite heart)
    {
        var root = new GameObject("GameHUD", typeof(RectTransform));
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var hud = root.AddComponent<GameHud>();

        // ScorePanel (top-left)
        var score = Panel("ScorePanel", root.transform, card, CardColor);
        Corner(score, new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(300f, 170f));
        Text("Title", score, "ពិន្ទុ", 34f, Accent, new Vector2(0f, 0.6f), new Vector2(1f, 1f));
        hud.scoreValue = Text("Value", score, "០", 84f, Color.white, new Vector2(0f, 0f), new Vector2(1f, 0.68f));

        // QuestionPanel (top-centre, between the side panels)
        var question = Panel("QuestionPanel", root.transform, card, CardColor);
        question.anchorMin = new Vector2(0f, 1f);
        question.anchorMax = new Vector2(1f, 1f);
        question.pivot = new Vector2(0.5f, 1f);
        question.offsetMin = new Vector2(348f, -234f);
        question.offsetMax = new Vector2(-348f, -24f);
        hud.questionPanel = question.gameObject;
        hud.questionText = Text("QuestionText", question, "ទន្លេអ្វីវែងជាងគេដែលហូរកាត់កម្ពុជា?",
            44f, Color.white, new Vector2(0f, 0.45f), new Vector2(1f, 1f));
        hud.answersText = Text("AnswersText", question, "ក. ទន្លេមេគង្គ      ខ. ទន្លេសាប      គ. ទន្លេបាសាក់",
            30f, Accent, new Vector2(0f, 0.2f), new Vector2(1f, 0.47f));
        hud.feedbackText = Text("FeedbackText", question, "ត្រឹមត្រូវ!",
            32f, hud.correctColor, new Vector2(0f, 0f), new Vector2(1f, 0.22f));

        // QuestionRecord (top-right): correct answers / target + progress bar
        var record = Panel("QuestionRecord", root.transform, card, CardColor);
        Corner(record, new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(300f, 120f));
        Text("Title", record, "ចម្លើយត្រូវ", 26f, Accent, new Vector2(0f, 0.62f), new Vector2(1f, 1f));
        hud.recordValue = Text("Value", record, "០ / ១៥", 44f, Color.white, new Vector2(0f, 0.2f), new Vector2(1f, 0.7f));

        var bar = Panel("ProgressBar", record, card, new Color(1f, 1f, 1f, 0.15f));
        bar.anchorMin = new Vector2(0f, 0f);
        bar.anchorMax = new Vector2(1f, 0f);
        bar.pivot = new Vector2(0.5f, 0f);
        bar.offsetMin = new Vector2(20f, 14f);
        bar.offsetMax = new Vector2(-20f, 24f);
        bar.GetComponent<Image>().pixelsPerUnitMultiplier = 4f;

        var fill = Panel("Fill", bar, card, Accent);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(0f, 1f);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().pixelsPerUnitMultiplier = 4f;
        hud.progressFill = fill;

        // Hearts (top-right, under QuestionRecord)
        var lives = Panel("Hearts", root.transform, card, CardColor);
        Corner(lives, new Vector2(1f, 1f), new Vector2(-24f, -24f - 120f - 14f), new Vector2(300f, 90f));
        var layout = lives.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 14f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        hud.heartsRow = lives;

        for (int i = 0; i < 3; i++)
        {
            var h = NewRect("Heart" + (i + 1), lives);
            h.sizeDelta = new Vector2(60f, 60f);
            var img = h.gameObject.AddComponent<Image>();
            img.sprite = heart;
            img.color = HeartColor;
            img.preserveAspect = true;
            img.raycastTarget = false;
        }

        return hud;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static RectTransform Panel(string name, Transform parent, Sprite sprite, Color color)
    {
        var r = NewRect(name, parent);
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        img.raycastTarget = false;
        return r;
    }

    private static void Corner(RectTransform r, Vector2 corner, Vector2 position, Vector2 size)
    {
        r.anchorMin = corner;
        r.anchorMax = corner;
        r.pivot = corner;
        r.anchoredPosition = position;
        r.sizeDelta = size;
    }

    private static KhmerText Text(string name, Transform parent, string text, float size, Color color,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        var r = NewRect(name, parent);
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.offsetMin = new Vector2(16f, 0f);
        r.offsetMax = new Vector2(-16f, 0f);

        var k = r.gameObject.AddComponent<KhmerText>();
        k.Text = text;
        k.FontSize = size;
        k.Color = color;
        return k;
    }

    // ---------- assets / settings ----------

    private static Sprite ImportSprite(string path, Vector4 border)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return null;

        if (importer.textureType != TextureImporterType.Sprite ||
            importer.spriteBorder != border ||
            importer.mipmapEnabled)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Unity has no public API for this setting yet, so set it by reflection.
    // Same as ticking Project Settings > UI Toolkit > Enable Advanced Text Generator.
    private static bool EnableAdvancedText()
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic |
                                 BindingFlags.Static | BindingFlags.Instance;

        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try { types = asm.GetTypes(); }
            catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }

            foreach (var type in types)
            {
                if (type.Name != "UIToolkitProjectSettings") continue;

                var prop = type.GetProperty("enableAdvancedText", all);
                if (prop == null || !prop.CanWrite) continue;

                try
                {
                    object target = null;
                    if (!prop.GetSetMethod(true).IsStatic)
                    {
                        var instanceProp = type.GetProperties(all)
                            .FirstOrDefault(p => p.PropertyType == type && p.GetGetMethod(true).IsStatic);
                        var instanceMethod = type.GetMethods(all)
                            .FirstOrDefault(m => m.ReturnType == type && m.IsStatic && m.GetParameters().Length == 0);
                        target = instanceProp != null ? instanceProp.GetValue(null)
                               : instanceMethod != null ? instanceMethod.Invoke(null, null)
                               : null;
                        if (target == null) continue;
                    }

                    prop.SetValue(target, true);
                    return Equals(prop.GetValue(target), true);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("Khmer Quiz setup: " + e.Message);
                }
            }
        }

        return false;
    }
}
