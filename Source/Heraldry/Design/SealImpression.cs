using System;

namespace Chinese_Name.Heraldry;

/// <summary>A single ink impression. Zero is the unprinted surface, other values are RGB.</summary>
internal sealed class SealImpression
{
    internal const int Size = PixelCanvas.Size * 2;
    private const uint Paper = 0xfff2d6;
    private readonly uint[] _pixels = new uint[Size * Size];
    private readonly PixelCanvas _motifs = new();
    internal uint Foreground { get; private set; }

    // Muted pigments. Keep palette IDs in the same order as existing packs and saves.
    private static readonly uint[] Inks =
    {
        0xc63825, 0xa62d28, 0xcb422e, 0xb7442a, 0xbb4e25, 0x995431,
        0xb73227, 0x963329, 0x397060, 0xb9291f, 0x266664, 0x305568,
        0xb13c2b, 0x274855, 0x303238, 0x52606a, 0x374043, 0x482d2a,
        0x2c2522, 0x962b29, 0x62394a, 0x832a37, 0xc12e2c, 0x525536
    };

    internal static bool IsRound(Frame frame) => frame is Frame.Mon or Frame.Knot or Frame.Roundshield
        or Frame.Solar or Frame.Lotus or Frame.Flower or Frame.Gear or Frame.Spiral;

    // The distance to the edge also controls wear, with more missing ink at the perimeter.
    private static double Depth(CrestDesign design, int x, int y, int count)
    {
        const double center = (Size - 1) * .5;
        double u = Math.Abs(x - center), v = Math.Abs(y - center);
        var frame = design.Frame;
        if (IsRound(frame)) return 27 - Math.Sqrt(u * u + v * v);
        double halfHeight = count == 2 ? 23 : 27;
        double radius = frame switch
        {
            Frame.Seal or Frame.Forge or Frame.Terrace => 2,
            Frame.Shield or Frame.Leaf or Frame.Beast or Frame.Wave => 10,
            _ => 6
        } + design.Trim % 3;
        double dx = u - 27 + radius, dy = v - halfHeight + radius;
        return radius - (dx > 0 && dy > 0 ? Math.Sqrt(dx * dx + dy * dy) : Math.Max(dx, dy));
    }

    private static uint Speckle(uint seed, int x, int y)
    {
        uint n = unchecked(seed ^ (uint)x * 0xc2b2ae35u ^ (uint)y * 0x9e3779b9u);
        n = unchecked((n ^ (n >> 16)) * 0x7feb352du);
        return n ^ (n >> 15);
    }

    // Thin ink picks up the paper colour. On transparent seals the lifted tone
    // keeps the lettering readable against the dark UI without a backing plate.
    private static uint Dilute(uint ink, uint parts)
    {
        uint Channel(int shift) => (((ink >> shift) & 255) * (8 - parts) + ((Paper >> shift) & 255) * parts) / 8;
        return Channel(16) << 16 | Channel(8) << 8 | Channel(0);
    }

    internal uint[] Draw(CrestDesign design, CrestFace face, int letters)
    {
        uint ink = Inks[(int)design.Palette];
        bool paper = face == CrestFace.Reverse, bare = face == CrestFace.Outline;
        uint faint = Dilute(ink, 3);
        Foreground = paper ? ink : bare ? Dilute(ink, 4) : Paper;
        uint[] motif = face == CrestFace.Pictorial ? _motifs.Draw(design) : null;
        // A change of pigment alone must not recut the stamp.
        uint seed = unchecked((uint)(design.GetHashCode() & ~(31 << 5)) * 0x85ebca6bu);
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            int i = y * Size + x;
            uint grain = Speckle(seed, x, y);
            uint patch = Speckle(seed, x / 3, y / 3);
            double depth = Depth(design, x, y, letters) + (int)(patch & 7) * .16 - .55;
            if (depth < 0 || depth < 1.4 && (grain & 7) == 0)
            {
                _pixels[i] = 0;
                continue;
            }

            if (motif != null && motif[(y / 2) * PixelCanvas.Size + x / 2] != 0)
            {
                _pixels[i] = Paper;
                continue;
            }
            if (bare)
            {
                _pixels[i] = depth < 2.8 ? Foreground : 0;
                continue;
            }
            uint pigment = paper && depth > 2.6 ? Paper : ink;
            if (pigment == Paper) _pixels[i] = Paper - (grain & 7) * 0x010101;
            else if ((grain & 255) == 0 || (patch & 63) == 23 && (grain & 3) == 0)
                _pixels[i] = faint;
            else _pixels[i] = pigment - ((grain & 15) + (patch & 7)) * 0x010101;
        }
        return _pixels;
    }
}
