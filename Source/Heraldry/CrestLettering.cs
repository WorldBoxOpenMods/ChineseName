using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Chinese_Name.Heraldry;

/// <summary>Read a batch of glyph masks from a dedicated dynamic font, independent of the game UI's atlas.</summary>
internal sealed class CrestLettering
{
    private const int Size = SealImpression.Size;
    private const int Em = 40;
    private const int Limit = 512;
    private readonly Dictionary<char, Glyph> _cache = new();
    private readonly HashSet<char> _pending = new();
    private Font _font;
    private Texture2D _copy;
    private bool _unavailable;

    private sealed class Glyph
    {
        internal int Width, Height;
        internal byte[] Coverage;
    }

    internal void Request(string text)
    {
        foreach (char c in text)
            if (!_cache.ContainsKey(c)) _pending.Add(c);
    }

    internal void Load()
    {
        if (_unavailable || _pending.Count == 0) return;
        try
        {
            if (_font == null)
                _font = Font.CreateDynamicFontFromOSFont(new[] { "Noto Serif CJK SC", "Songti SC", "SimSun",
                    "Noto Sans CJK SC", "Microsoft YaHei", "PingFang SC", "WenQuanYi Zen Hei", "Arial" }, Em);
            if (_font == null) throw new InvalidOperationException("No font available");
            var text = new StringBuilder(_pending.Count);
            foreach (char c in _pending) text.Append(c);
            _font.RequestCharactersInTexture(text.ToString(), Em, FontStyle.Bold);
            var atlas = _font.material.mainTexture;
            // Unity only updates the GPU side of dynamic font textures, even when isReadable is true.
            if (_copy == null || _copy.width != atlas.width || _copy.height != atlas.height)
            {
                if (_copy != null) Object.Destroy(_copy);
                _copy = new Texture2D(atlas.width, atlas.height, TextureFormat.RGBA32, false)
                    { hideFlags = HideFlags.HideAndDontSave };
            }
            var old = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(atlas.width, atlas.height, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(atlas, rt);
                RenderTexture.active = rt;
                _copy.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
            }
            finally
            {
                RenderTexture.active = old;
                RenderTexture.ReleaseTemporary(rt);
            }
            foreach (char c in _pending)
                _cache[c] = _font.GetCharacterInfo(c, out var info, Em, FontStyle.Bold) ? Read(info) : null;
        }
        catch (Exception error)
        {
            _unavailable = true;
            Debug.LogWarning("ChineseName: using pictorial crests because lettering is unavailable. " + error.Message);
        }
        finally { _pending.Clear(); }
    }

    // The UV axes can be flipped or rotated by the font packer. Crop blank bearings
    // so the visible strokes, rather than the baseline, are centred on the badge.
    private Glyph Read(CharacterInfo info)
    {
        int w = info.glyphWidth, h = info.glyphHeight;
        if (w <= 0 || h <= 0 || w > 2 * Em || h > 2 * Em) return null;
        var start = info.uvBottomLeft;
        var right = (info.uvBottomRight - start) / w;
        var up = (info.uvTopLeft - start) / h;
        var source = _copy.GetRawTextureData<Color32>();
        int stride = _copy.width, rows = _copy.height;
        var mask = new byte[w * h];
        int left = w, bottom = h, top = -1, end = -1;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            var uv = start + right * (x + .5f) + up * (y + .5f);
            byte a = source[(int)(uv.y * rows) * stride + (int)(uv.x * stride)].a;
            mask[y * w + x] = a;
            if (a < 24) continue;
            left = Math.Min(left, x);
            end = Math.Max(end, x);
            bottom = Math.Min(bottom, y);
            top = Math.Max(top, y);
        }
        if (top < 0) return null;
        var g = new Glyph { Width = end - left + 1, Height = top - bottom + 1 };
        g.Coverage = new byte[g.Width * g.Height];
        for (int y = 0; y < g.Height; y++)
            Array.Copy(mask, (bottom + y) * w + left, g.Coverage, y * g.Width, g.Width);
        return g;
    }

    internal bool Supports(string text)
    {
        if (text.Length == 0) return false;
        foreach (char c in text)
            if (!_cache.TryGetValue(c, out var glyph) || glyph == null) return false;
        return true;
    }

    internal void Draw(Color32[] pixels, string text, Frame frame, uint ink)
    {
        var color = new Color32((byte)(ink >> 16), (byte)(ink >> 8), (byte)ink, 255);
        for (int i = 0; i < text.Length; i++)
        {
            var g = _cache[text[i]];
            var cell = Inscription.Cell(frame, text.Length, i);
            int width = Math.Min(cell.Width, (int)Math.Round((double)cell.Height * g.Width / g.Height));
            int height = Math.Min(cell.Height, (int)Math.Round((double)cell.Width * g.Height / g.Width *
                (text.Length == 2 ? 1.55 : 1)));
            int x0 = (Size - width) / 2 + cell.X, y0 = (Size - height) / 2 + cell.Y;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int coverage = 0;
                for (int j = 0; j < 3; j++)
                for (int k = 0; k < 3; k++)
                {
                    int sx = (6 * x + 2 * k + 1) * g.Width / (6 * width);
                    int sy = (6 * y + 2 * j + 1) * g.Height / (6 * height);
                    coverage += g.Coverage[sy * g.Width + sx];
                }
                if (coverage == 0) continue;
                int index = (y0 + y) * Size + x0 + x;
                float amount = coverage / (9 * 195f);
                pixels[index] = pixels[index].a == 0
                    ? new Color32(color.r, color.g, color.b, (byte)Math.Min(255, 255 * amount))
                    : Color32.Lerp(pixels[index], color, amount);
            }
        }
    }

    internal void FinishBatch()
    {
        if (_cache.Count > Limit) _cache.Clear();
    }

    internal void Clear()
    {
        _cache.Clear();
        _pending.Clear();
        if (_font != null) Object.Destroy(_font);
        if (_copy != null) Object.Destroy(_copy);
        _font = null;
        _copy = null;
        _unavailable = false;
    }
}
