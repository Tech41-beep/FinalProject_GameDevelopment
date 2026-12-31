using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LanguageManager : MonoBehaviour
{
    [Header("Switch Pill Visuals")]
    public Image enButtonImage;
    public Image khButtonImage;
    public TMP_Text enButtonText;
    public TMP_Text khButtonText;

    [Header("Main Menu Text (TMP)")]
    public TMP_Text titleLine1TMP;
    public TMP_Text titleLine2TMP;
    public TMP_Text subtitleTMP;
    public TMP_Text playButtonTMP;
    public TMP_Text howToPlayButtonTMP;

    [Header("Khmer Font (.ttf)")]
    public Font khmerFont;
    
    private Color activeTextColor = new Color32(42, 91, 196, 255);   // #2A5BC4 Blue
    private Color inactiveTextColor = Color.white;                    // #FFFFFF White

    void Start()
    {
        string savedLang = PlayerPrefs.GetString("GameLang", "EN");
        SetLanguage(savedLang);
    }

    public void SelectEnglish() => SetLanguage("EN");
    public void SelectKhmer() => SetLanguage("KH");

    public void SetLanguage(string lang)
    {
        PlayerPrefs.SetString("GameLang", lang);
        PlayerPrefs.Save();

        bool isKhmer = (lang == "KH");

        // 1. Update Switch Pill Highlight & Colors
        if (enButtonImage != null) enButtonImage.color = isKhmer ? new Color(1, 1, 1, 0) : Color.white;
        if (khButtonImage != null) khButtonImage.color = isKhmer ? Color.white : new Color(1, 1, 1, 0);
        if (enButtonText != null) enButtonText.color = isKhmer ? inactiveTextColor : activeTextColor;
        if (khButtonText != null) khButtonText.color = isKhmer ? activeTextColor : inactiveTextColor;

        // 2. Swap English (TMP) <-> Khmer (KhmerText)
        ApplyLocalizedText(titleLine1TMP, isKhmer, "KHMER", "ល្បែងសំណួរ", 110f, new Color32(150, 235, 75, 255));
        ApplyLocalizedText(titleLine2TMP, isKhmer, "QUIZ RUNNER", "ខ្មែរ", 95f, new Color32(255, 185, 55, 255));
        ApplyLocalizedText(subtitleTMP, isKhmer, "Run to the right answer and learn about Cambodia!", "រត់ទៅរកចម្លើយដែលត្រឹមត្រូវ ហើយស្វែងយល់អំពីកម្ពុជា!", 32f, Color.white);
        if (isKhmer && subtitleTMP != null)
    subtitleTMP.GetComponent<KhmerText>().Alignment = TextAnchor.UpperCenter;
        ApplyLocalizedText(playButtonTMP, isKhmer, "PLAY", "ចាប់ផ្តើម", 58f, new Color32(255, 246, 225, 255));
        ApplyLocalizedText(howToPlayButtonTMP, isKhmer, "How To Play", "របៀបលេង", 42f, new Color32(255, 246, 225, 255));
    }

    private void ApplyLocalizedText(TMP_Text tmp, bool isKhmer, string enStr, string khStr, float khSize, Color khColor)
    {
        if (tmp == null) return;

        KhmerText khComponent = tmp.GetComponent<KhmerText>();
        if (khComponent == null)
        {
            khComponent = tmp.gameObject.AddComponent<KhmerText>();
        }

        if (khmerFont != null)
        {
            khComponent.Font = khmerFont;
        }

        if (isKhmer)
        {
            tmp.enabled = false;
            khComponent.enabled = true;
            khComponent.Text = khStr;
            khComponent.FontSize = khSize;
            khComponent.Color = khColor;
        }
        else
        {
            khComponent.enabled = false;
            tmp.enabled = true;
            tmp.text = enStr;
        }
    }
}
