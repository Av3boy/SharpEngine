using Texture = SharpEngine.Core.Components.Properties.Textures.Texture;

using Silk.NET.OpenGL;

using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace SharpEngine.Core.UI.Text.Glyphs;

/// <summary>
///     Provides extension methods for glyph atlas operations.
/// </summary>
public static class GlyphAtlasExtensions
{
    /// <summary>
    /// Builds a runtime RGBA texture for the atlas and returns a Texture instance.
    /// Glyph bitmaps are assumed to be single-channel grayscale stored in _glyphBitmaps entries.
    /// </summary>
    public static Texture BuildRuntimeTexture(this GlyphAtlas atlas, GL gl)
    {
        // Create RGBA buffer
        var rgba = new byte[atlas.Width * atlas.Height * 4];

        foreach (var kv in atlas.GetGlyphEntries())
        {
            var rect = kv.Rect;
            var pixels = kv.Pixels; // grayscale length == rect.Width*rect.Height

            if (rect == null || pixels == null)
                continue;

            for (int y = 0; y < rect.Value.Height; y++)
            {
                for (int x = 0; x < rect.Value.Width; x++)
                {
                    int srcIdx = (y * rect.Value.Width) + x;
                    int dstIdx = (((rect.Value.Y + y) * atlas.Width) + (rect.Value.X + x)) * 4;
                    byte v = pixels[srcIdx];
                    rgba[dstIdx + 0] = v;
                    rgba[dstIdx + 1] = v;
                    rgba[dstIdx + 2] = v;
                    rgba[dstIdx + 3] = 255;
                }
            }
        }

        var tex = new Texture(gl, rgba, atlas.Width, atlas.Height, path: "<glyph-atlas>");
        return tex;
    }

    record struct GlyphEntry(string Key, System.Drawing.Rectangle? Rect, byte[]? Pixels);

    private static IEnumerable<GlyphEntry> GetGlyphEntries(this GlyphAtlas atlas)
    {
        // Reflection-ish access to private fields (avoid changing GlyphAtlas public API in this iteration)
        var t = atlas.GetType();
        var uvField = t.GetField("_uvRects", BindingFlags.NonPublic | BindingFlags.Instance);
        var bmpField = t.GetField("_glyphBitmaps", BindingFlags.NonPublic | BindingFlags.Instance);

        var uv = (IDictionary?)uvField?.GetValue(atlas);
        var bmp = (IDictionary?)bmpField?.GetValue(atlas);

        if (bmp == null)
            yield break;

        foreach (DictionaryEntry de in bmp)
        {
            var name = (string)de.Key;
            var rect = (System.Drawing.Rectangle?)uv?[name];
            var pixels = (byte[]?)bmp?[name];

            yield return new GlyphEntry(name, rect, pixels);
        }
    }
}
