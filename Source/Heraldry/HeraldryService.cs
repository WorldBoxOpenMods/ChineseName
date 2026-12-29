using System;
using System.Collections.Generic;
using Chinese_Name.Naming;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Chinese_Name.Heraldry;

/// <summary>Runtime heraldry. Call on the game thread. Atlas sprites belong to ChineseName.</summary>
public static class HeraldryService
{
    private const int Pitch = 64, Columns = 8, PageSize = Columns * Columns, Capacity = 256;
    private const int Size = SealImpression.Size;
    private static readonly CrestLettering Lettering = new();
    private static readonly Texture2D[] Pages = new Texture2D[Capacity / PageSize];
    private static readonly HashSet<Slot> Pending = new();
    private static readonly HashSet<Texture2D> Changed = new();
    private static readonly SealImpression CanvasBuffer = new();
    private static readonly Color32[] Colors = new Color32[Size * Size];
    private static readonly Dictionary<(CrestDesign Design, string Text, CrestFace Face), Slot> Sprites = new();
    private static readonly Dictionary<Image, Slot> Images = new();
    private static readonly Dictionary<Image, (string Surname, HeraldryProfile Profile)> WorldImages = new();
    private static readonly HashSet<Slot> Visible = new();
    private static readonly List<Image> Stale = new();
    private static long _clock;

    private sealed class Slot
    {
        internal int Index;
        internal long LastUse;
        internal Sprite Sprite;
        internal (CrestDesign Design, string Text, CrestFace Face) Key;
    }

    /// <summary>For immediate use. Use Bind for a persistent UI image. Do not destroy returned sprites.</summary>
    public static Sprite GetSurnameCrest(string surname, string style, int variant = 0)
    {
        if (string.IsNullOrWhiteSpace(surname)) return null;
        var profile = style != null && style.Contains(":") ? NamingApi.Current.DescribePackage(style)?.Heraldry : null;
        var slot = Get(surname, profile ?? new HeraldryProfile { Style = style }, variant);
        Flush();
        return slot?.Sprite;
    }

    /// <summary>Bind a UI image. Calling with a blank surname releases its previous emblem.</summary>
    public static void Bind(Image image, string surname, HeraldryProfile profile, int variant = 0)
    {
        if (image == null) return;
        WorldImages.Remove(image);
        Images.Remove(image);
        if (Images.Count >= Capacity) Prune();
        var slot = string.IsNullOrWhiteSpace(surname) ? null :
            Get(surname, profile, variant, image.rectTransform.rect.width is > 0 and <= 16);
        if (slot != null) Images[image] = slot;
        image.sprite = slot?.Sprite;
        image.enabled = slot != null;
        image.preserveAspect = true;
    }

    internal static void BindWorld(Image image, string surname, HeraldryProfile profile)
    {
        Bind(image, surname, profile, CrestCatalog.Variant(surname));
        if (!string.IsNullOrEmpty(surname)) WorldImages[image] = (surname, profile);
    }

    internal static void SetVariant(string surname, int variant)
    {
        CrestCatalog.Customize(surname, variant);
        Prune();
        foreach (var image in new List<Image>(WorldImages.Keys))
        {
            var entry = WorldImages[image];
            if (entry.Surname == surname) BindWorld(image, surname, entry.Profile);
        }
    }

    private static Slot Get(string surname, HeraldryProfile profile, int variant, bool compact = false)
    {
        var design = CrestDesign.Create(surname, profile, variant);
        var face = Inscription.Face(variant);
        var text = face == CrestFace.Pictorial ? "" : Inscription.ShortName(surname, compact);
        var key = (design, text, face);
        if (Sprites.TryGetValue(key, out var slot))
        {
            slot.LastUse = ++_clock;
            return slot;
        }

        if (Sprites.Count == Capacity)
        {
            Prune();
            foreach (var candidate in Sprites.Values)
                if (!Visible.Contains(candidate) && (slot == null || candidate.LastUse < slot.LastUse)) slot = candidate;
            if (slot == null) return null;
            Sprites.Remove(slot.Key);
            Object.Destroy(slot.Sprite);
        }
        else slot = new Slot { Index = Sprites.Count };

        var page = Pages[slot.Index / PageSize] ??= new Texture2D(Pitch * Columns, Pitch * Columns,
            TextureFormat.RGBA32, false)
        {
            name = "ChineseName.Heraldry",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        int x = slot.Index % Columns * Pitch + 3, y = slot.Index / Columns % Columns * Pitch + 3;
        slot.Sprite = Sprite.Create(page, new Rect(x, y, Size, Size), new Vector2(.5f, .5f),
            200, 0, SpriteMeshType.FullRect);
        slot.Sprite.name = "ChineseName.Crest." + design.GetHashCode() + "." + face + "." + text;
        slot.Key = key;
        slot.LastUse = ++_clock;
        Sprites.Add(key, slot);
        if (Pending.Count == 0) Canvas.willRenderCanvases += Flush;
        Pending.Add(slot);
        return slot;
    }

    private static void Prune()
    {
        Visible.Clear();
        foreach (var pair in Images)
        {
            if (pair.Key == null || pair.Key.sprite != pair.Value.Sprite || !pair.Key.isActiveAndEnabled)
                Stale.Add(pair.Key);
            else Visible.Add(pair.Value);
        }
        foreach (var image in Stale)
        {
            Images.Remove(image);
            WorldImages.Remove(image);
        }
        Stale.Clear();
    }

    private static void Paint(Slot slot)
    {
        var (design, text, face) = slot.Key;
        bool typed = Lettering.Supports(text);
        var pixels = CanvasBuffer.Draw(design, typed ? face : CrestFace.Pictorial, text.Length);
        for (int i = 0; i < pixels.Length; i++)
        {
            uint rgb = pixels[i];
            Colors[i] = rgb == 0 ? default : new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
        if (typed) Lettering.Draw(Colors, text, design.Frame, CanvasBuffer.Foreground);
        var rect = slot.Sprite.rect;
        slot.Sprite.texture.SetPixels32((int)rect.x, (int)rect.y, Size, Size, Colors);
        Changed.Add(slot.Sprite.texture);
    }

    // One font readback per batch of new characters and one upload per affected page.
    private static void Flush()
    {
        if (Pending.Count == 0) return;
        Canvas.willRenderCanvases -= Flush;
        foreach (var slot in Pending) Lettering.Request(slot.Key.Text);
        Lettering.Load();
        foreach (var slot in Pending) Paint(slot);
        foreach (var page in Changed) page.Apply(false, false);
        Changed.Clear();
        Pending.Clear();
        Lettering.FinishBatch();
    }

    internal static void Clear()
    {
        FamilyCrests.Clear();
        Canvas.willRenderCanvases -= Flush;
        Pending.Clear();
        Changed.Clear();
        Lettering.Clear();
        foreach (var slot in Sprites.Values) Object.Destroy(slot.Sprite);
        foreach (var page in Pages)
            if (page != null) Object.Destroy(page);
        Array.Clear(Pages, 0, Pages.Length);
        Sprites.Clear();
        Images.Clear();
        WorldImages.Clear();
        Visible.Clear();
        _clock = 0;
    }
}
