using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Shared Khmer TextMeshPro font. Built once at runtime from
// Assets/Resources/Fonts/Battambang-Regular.ttf as a dynamic atlas, and
// registered as a global TMP fallback so any text can render Khmer.
public static class KhmerFont
{
    private static TMP_FontAsset asset;

    public static TMP_FontAsset Get(Font preferredSource = null)
    {
        if (asset != null) return asset;

        Font source = preferredSource != null
            ? preferredSource
            : Resources.Load<Font>("Fonts/Battambang-Regular");

        if (source == null)
        {
            Debug.LogWarning(
                "KhmerFont: Put Battambang-Regular.ttf in Assets/Resources/Fonts.");
            return null;
        }

        asset = TMP_FontAsset.CreateFontAsset(
            source, 90, 9, GlyphRenderMode.SDFAA,
            1024, 1024, AtlasPopulationMode.Dynamic, true);

        var fallbacks = TMP_Settings.fallbackFontAssets;
        if (fallbacks != null && !fallbacks.Contains(asset))
            fallbacks.Add(asset);

        return asset;
    }

    public static bool HasKhmer(TMP_FontAsset font)
    {
        return font != null && font.HasCharacter('\u1780', false, true);
    }
}
