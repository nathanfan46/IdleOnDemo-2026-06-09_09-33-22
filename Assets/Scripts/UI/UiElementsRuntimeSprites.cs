using System.Collections.Generic;
using UnityEngine;

public static class UiElementsRuntimeSprites
{
    static readonly Dictionary<string, Rect> SpriteRects = new()
    {
        ["ui_elements_4"] = new Rect(66f, 322f, 20f, 20f),
        ["ui_elements_20"] = new Rect(67f, 299f, 18f, 18f),
        ["ui_elements_27"] = new Rect(1f, 281f, 22f, 22f),
        ["ui_elements_70"] = new Rect(66f, 140f, 20f, 16f),
    };

    static Dictionary<string, Sprite> cache;

    public static Sprite Get(string spriteName)
    {
        EnsureLoaded();
        if (cache != null && cache.TryGetValue(spriteName, out Sprite sprite))
            return sprite;

        // HUD theme sprites may load a frame after AFK UI is built.
        cache = null;
        EnsureLoaded();
        return cache != null && cache.TryGetValue(spriteName, out sprite) ? sprite : null;
    }

    static void EnsureLoaded()
    {
        if (cache != null)
            return;

        cache = new Dictionary<string, Sprite>();

        foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
        {
            if (sprite == null || !SpriteRects.ContainsKey(sprite.name))
                continue;

            cache[sprite.name] = sprite;
        }

        Sprite seed = FindSeedSprite();
        if (seed == null)
        {
            Debug.LogWarning("UiElementsRuntimeSprites: no ui_elements seed sprite loaded yet.");
            return;
        }

        Texture2D texture = seed.texture;
        float pixelsPerUnit = seed.pixelsPerUnit;
        Vector2 pivot = Vector2.zero;

        foreach (var entry in SpriteRects)
        {
            if (cache.ContainsKey(entry.Key))
                continue;

            cache[entry.Key] = Sprite.Create(
                texture,
                entry.Value,
                pivot,
                pixelsPerUnit,
                0,
                SpriteMeshType.FullRect);
        }
    }

    static Sprite FindSeedSprite()
    {
        foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
        {
            if (sprite == null)
                continue;

            if (sprite.name == "ui_elements_96" || sprite.name == "ui_elements_70")
                return sprite;
        }

        return null;
    }
}
