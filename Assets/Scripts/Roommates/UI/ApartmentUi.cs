using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal static class ApartmentUi
{
    public static readonly Color Ink = new Color32(27, 38, 39, 255);
    public static readonly Color Panel = new Color32(38, 51, 51, 255);
    public static readonly Color Paper = new Color32(250, 243, 229, 255);
    public static readonly Color Muted = new Color32(187, 204, 197, 255);
    public static readonly Color Mint = new Color32(163, 218, 191, 255);
    public static readonly Color Gold = new Color32(246, 202, 141, 255);

    private static Sprite roundedSprite;
    private static TMP_FontAsset headingFont;
    private static bool loadedHeading;

    public static void StyleText(TMP_Text text, Color color, bool heading = false)
    {
        text.color = color;
        text.raycastTarget = false;
        if (!heading) return;

        if (!loadedHeading)
        {
            loadedHeading = true;
            var sourceFont = Resources.Load<Font>("font");
            if (sourceFont)
            {
                headingFont = TMP_FontAsset.CreateFontAsset(sourceFont);
                if (headingFont && TMP_Settings.defaultFontAsset)
                    headingFont.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
            }
        }

        if (headingFont) text.font = headingFont;
        text.fontStyle |= FontStyles.Bold;
    }

    public static void Round(Image image, Color color)
    {
        if (!roundedSprite) roundedSprite = CreateRoundedSprite();
        image.sprite = roundedSprite;
        image.type = Image.Type.Sliced;
        image.color = color;
    }

    private static Sprite CreateRoundedSprite()
    {
        const int size = 40;
        const int radius = 12;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float edgeX = Mathf.Max(0f, Mathf.Abs(x + 0.5f - size / 2f) - (size / 2f - radius));
                float edgeY = Mathf.Max(0f, Mathf.Abs(y + 0.5f - size / 2f) - (size / 2f - radius));
                float alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(edgeX * edgeX + edgeY * edgeY));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f),
            100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }
}
