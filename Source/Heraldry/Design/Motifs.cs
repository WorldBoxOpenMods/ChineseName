using System;

namespace Chinese_Name.Heraldry;

internal sealed partial class PixelCanvas
{
    // A seven-bit half silhouette, mirrored around bit 6 (the centre of the badge).
    private void Sym(params int[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
            for (int x = 0; x <= 6; x++)
            {
                int bit = 64 >> x;
                if ((rows[i] & bit) == 0) continue;
                Pixel(x, i - rows.Length / 2, Cut);
                Pixel(-x, i - rows.Length / 2, Cut);
            }
    }

    private void Emblem(Motif motif)
    {
        const uint b = Cut, m = Cut, h = Cut, k = Solid;
        switch (motif)
        {
            case Motif.Sun:
                Ring(8, 6, 1, b); Disc(0, 0, 4, m); Disc(0, 0, 2, Solid); Disc(0, 0, 1, b); break;
            case Motif.Moon:
                Disc(-1, 0, 6, b); Disc(1, -2, 5, Solid); Gem(4, -2, 3, Solid, m, b); break;
            case Motif.Star:
                Sym(64, 64, 96, 96, 127, 126, 124, 120, 56, 28, 12, 4); Gem(0, 0, 2, k, h, b); break;
            case Motif.Comet:
                Path(m, -4, 0, 0, -4, 6, -6); Line(-3, 2, 6, -4, b); Line(-2, 4, 5, 0, h); Gem(-3, 3, 4, k, m, b); break;
            case Motif.Snow:
                for (int s = -1; s <= 1; s += 2)
                {
                    Line(0, 6 * s, 0, 0, b); Line(0, 0, 6 * s, 0, b);
                    for (int t = -1; t <= 1; t += 2)
                    {
                        Line(0, 0, s * 4, t * 4, m);
                        Path(b, 2 * s, 6 * t, 0, 4 * t, 0, 3 * t); Path(b, 6 * s, 2 * t, 4 * s, 0, 3 * s, 0);
                    }
                }
                Gem(0, 0, 2, Solid, h, b); break;
            case Motif.Flame:
                Sym(8, 24, 56, 113, 115, 123, 127, 127, 95, 79, 14, 6);
                Gem(0, 3, 3, k, h, b); break;
            case Motif.Bolt:
                for (int y = 0; y < 7; y++)
                {
                    Line(1 - y, -6 + y, 5 - y, -6 + y, b);
                    Line(1 - y / 2, y, 5 - y, y, m);
                }
                Line(-5, 0, 5, 0, b); break;
            case Motif.Cloud:
                Disc(0, -2, 3, b); Disc(-4, 0, 2, b); Disc(4, 0, 2, b); Rect(-4, 0, 4, 2, b);
                Path(h, -5, 4, 3, 4, 4, 5, 3, 6, 2, 6); break;
            case Motif.Mountain:
                for (int s = -1; s <= 1; s += 2)
                {
                    Path(b, 0, -5, 2 * s, -1, 3 * s, 4, 6 * s, 4, 5 * s, -1);
                    Line(0, -4, s, 4, m); Line(6 * s, -1, 6 * s, 4, b);
                }
                Rect(-5, 4, 5, 5, b); break;
            case Motif.River:
                for (int i = -1; i <= 1; i++) for (int j = 0; j < 2; j++)
                    Path(i == 0 ? b : m, -5, 3 * i + j, -3, 3 * i + j - 2, 2, 3 * i + j + 1, 5, 3 * i + j - 1);
                break;
            case Motif.Wave:
                Path(b, -6, 4, -3, 2, -2, -3, 0, -5, 4, -5, 6, -2, 3, -3, 1, -1, 2, 2, 5, 3);
                Path(m, -5, 5, 0, 3, 3, 4, 5, 4); Path(b, -4, 3, -1, 1, 0, -3, 3, -5); Disc(5, 0, 1, h); break;
            case Motif.Spring:
                Sym(64, 96, 112, 120, 124, 78, 70, 102, 62, 28);
                Line(-5, 6, 5, 6, h); break;
            case Motif.Tree:
                Sym(64, 112, 120, 124, 126, 94, 62, 110, 112, 96, 96, 120);
                Pixel(-3, -2, h); Pixel(2, -3, h); Pixel(3, 0, h); break;
            case Motif.Grove:
                for (int s = -1; s <= 1; s += 2)
                {
                    Disc(3 * s, -1, 3, b); Rect(3 * s, 1, 3 * s, 5, m); Line(1 * s, 5, 5 * s, 5, b);
                    Line(3 * s, 0, 5 * s, -2, k);
                }
                break;
            case Motif.Pine:
                Sym(64, 96, 112, 120, 96, 112, 124, 96, 120, 126, 64, 64, 112); break;
            case Motif.Leaf:
                Sym(64, 96, 112, 120, 124, 126, 78, 102, 52, 88, 96, 64, 64);
                Path(k, 0, -3, 0, 2, 3, 0); Line(-3, -1, 0, 1, k); break;
            case Motif.Bamboo:
                Rect(-1, -6, 0, 6, b); Rect(-2, -3, 1, -3, h); Rect(-2, 3, 1, 3, h);
                Path(m, 0, 0, 4, -4, 6, -4, 4, -2, 0, 0); Path(b, -1, 3, -5, 0, -6, -2, -4, -1, -1, 3);
                Line(1, 3, 5, 1, m); break;
            case Motif.Wheat:
                Rect(-1, 0, 1, 6, m); Gem(0, -4, 3, Solid, b, b);
                for (int s = -1; s <= 1; s += 2) for (int j = 0; j < 3; j++)
                {
                    int y = -4 + j * 3; Line(s * (3 + j), y, 2 * s, y + 2, b); Line(s * (4 + j), y, 2 * s, y + 3, m);
                }
                break;
            case Motif.Flower:
                Ring(8, 4, 2, b); Ring(8, 4, 0, h); Disc(0, 0, 3, Solid); Disc(0, 0, 2, m); break;
            case Motif.Plum:
                Ring(5, 4, 2, b); Disc(0, 0, 3, Solid); Ring(5, 2, 0, h); Disc(0, 0, 1, b); break;
            case Motif.Lotus:
                Sym(64, 96, 104, 60, 117, 87, 59, 125, 62, 112, 30); Gem(0, 0, 2, k, h, b); break;
            case Motif.Rose:
                Ring(5, 3, 3, m); Disc(0, 0, 4, k); Ring(5, 2, 1, b); Pixel(0, 0, h); break;
            case Motif.Lily:
                Sym(64, 96, 112, 96, 110, 119, 85, 72, 124, 96, 56, 76, 64); break;
            case Motif.Acorn:
                Sym(64, 96, 124, 126, 86, 0, 124, 124, 120, 112, 96, 64); break;
            case Motif.Bird:
                Sym(1, 3, 7, 78, 110, 124, 120, 112, 64, 96, 112, 40); break;
            case Motif.Eagle:
                Sym(1, 99, 119, 126, 95, 125, 54, 116, 104, 40, 108, 68, 64); break;
            case Motif.Dragon:
                Sym(2, 6, 13, 92, 126, 127, 54, 88, 112, 40, 112, 80, 32);
                Pixel(0, -2, h); break;
            case Motif.Horse:
                Path(b, -4, 5, -3, 1, 0, -2, -2, -1, -5, 2, -6, 0, -2, -5, -2, -6, 1, -5, 3, -4, 5, 0, 5, 4);
                for (int i = 0; i < 5; i++) Line(2 - i, 0 + i, 3, i, m);
                Rect(-2, -4, 2, -2, b); Rect(0, -2, 3, 0, b); Pixel(-1, -3, k);
                Rect(-4, 5, 5, 6, b); break;
            case Motif.Wolf:
                Sym(2, 6, 14, 94, 126, 62, 76, 100, 50, 104, 96, 64); break;
            case Motif.Paw:
                for (int s = -1; s <= 1; s += 2)
                {
                    Disc(2 * s, -4, 1, b); Disc(2 * s, -3, 1, b); Disc(5 * s, -1, 1, m); Disc(2 * s, 3, 2, b);
                }
                Disc(0, 2, 3, b); Gem(0, 2, 1, Solid, h, h); break;
            case Motif.Deer:
                Sym(1, 9, 9, 11, 14, 4, 106, 120, 112, 80, 96, 64, 64); break;
            case Motif.Bear:
                Sym(14, 31, 127, 126, 126, 110, 126, 126, 60, 88, 112); break;
            case Motif.Butterfly:
                Sym(17, 11, 7, 95, 127, 94, 120, 94, 110, 30, 12);
                for (int s = -1; s <= 1; s += 2) Disc(4 * s, -2, 1, h); break;
            case Motif.Fish:
                Disc(-1, 0, 4, b); Gem(-4, 0, 3, Solid, m, b);
                for (int i = 0; i < 4; i++) Line(3 + i, -i, 3 + i, i, m);
                Pixel(-3, -1, k); Line(0, -2, 0, 2, h); break;
            case Motif.Snake:
                Path(b, 5, -3, 1, -5, -4, -5, -5, -2, -3, 0, 3, 0, 5, 2, 3, 5, -4, 5);
                Path(m, -3, -4, -4, -2, -3, -1, 3, -1, 4, 2, 3, 4, -1, 4); Gem(3, -4, 2, h, b, k); break;
            case Motif.Shell:
                Sym(112, 124, 126, 119, 85, 85, 106, 106, 52, 120, 96, 112); break;
            case Motif.Hammer:
                for (int i = -1; i <= 1; i++) Line(-5 + i, 5, 2 + i, -2, i < 1 ? m : h);
                for (int i = -3; i <= 3; i++) for (int j = -2; j <= 2; j++)
                {
                    Pixel(1 + i - j, -2 + i + j, j < 0 ? b : j == 2 ? h : m);
                    Pixel(2 + i - j, -2 + i + j, j < 0 ? b : j == 2 ? h : m);
                }
                Line(-3, -3, 0, -6, k); Line(2, 2, 6, -2, k); Gem(1, -2, 2, k, h, b); break;
            case Motif.Anvil:
                Sym(124, 127, 126, 124, 120, 112, 96, 112, 124, 126); Line(-4, -2, 4, -2, k); break;
            case Motif.Sword:
                Sym(64, 96, 96, 96, 96, 96, 96, 72, 124, 64, 64, 96, 64);
                Line(0, -4, 0, 0, h); break;
            case Motif.Axe:
                Sym(64, 66, 70, 126, 126, 78, 70, 66, 64, 64, 64, 96); break;
            case Motif.Bow:
                Path(m, -4, -6, 2, -3, 4, 0, 2, 3, -4, 6, -4, -6); Line(-6, 0, 6, 0, b);
                Path(b, 3, -2, 6, 0, 3, 2); break;
            case Motif.Spear:
                Gem(0, -3, 4, k, m, b); Line(0, -5, 0, 6, b); Line(-2, 1, 2, 1, h); Rect(-1, 4, 1, 5, m); break;
            case Motif.Helm:
                Sym(112, 124, 126, 126, 127, 65, 95, 85, 85, 86, 76); break;
            case Motif.Shield:
                Sym(64, 112, 126, 94, 94, 94, 94, 110, 108, 120, 112, 64); break;
            case Motif.Crown:
                Sym(64, 97, 99, 119, 127, 62, 126, 124, 0, 124); Gem(0, 1, 2, k, h, b); break;
            case Motif.Tower:
                Sym(76, 76, 124, 120, 88, 120, 120, 120, 24, 28, 126); break;
            case Motif.Gate:
                Sym(64, 120, 127, 0, 124, 120, 56, 56, 24, 24, 28, 30); break;
            case Motif.Ship:
                Rect(0, -6, 0, 2, b);
                for (int i = 0; i < 6; i++) Line(-1 - i, -4 + i, -1, -4 + i, m);
                Path(b, 1, -4, 5, 1, 1, 1); Rect(-5, 3, 5, 4, b); Line(-3, 5, 3, 5, h); break;
            case Motif.Crystal:
                for (int y = -6; y <= 6; y++)
                {
                    int w = (6 - Math.Abs(y)) * 2 / 3;
                    Line(-w, y, 0, y, b); Line(0, y, w, y, y < 0 ? m : h);
                }
                Gem(0, 0, 2, Solid, h, b); break;
            case Motif.Ingot:
                Sym(1, 115, 127, 95, 62, 126, 124, 120); break;
            case Motif.Pearl:
                Disc(0, 0, 5, b); Disc(1, 1, 4, h); Disc(-1, -1, 3, m); Disc(-2, -2, 1, b); break;
            case Motif.Wheel:
                Disc(0, 0, 6, m); Disc(0, 0, 4, Solid); Line(0, -6, 0, 6, b); Line(-6, 0, 6, 0, b);
                Line(-4, -4, 4, 4, b); Line(4, -4, -4, 4, b); Gem(0, 0, 2, k, h, b); break;
            case Motif.Gear:
                Ring(8, 5, 1, b); Disc(0, 0, 5, m); Disc(0, 0, 3, Solid); Disc(0, 0, 1, b); break;
            case Motif.Lantern:
                Sym(112, 64, 124, 126, 86, 86, 86, 126, 124, 64, 112, 80); break;
            case Motif.Fan:
                Sym(112, 124, 127, 85, 85, 107, 106, 52, 56, 96, 64, 96); break;
            case Motif.Scroll:
                Rect(-5, -5, 5, 5, m); Rect(-4, -4, 4, 4, Solid); Line(-6, -5, 6, -5, b); Line(-6, 5, 6, 5, b);
                for (int j = -2; j <= 2; j += 2) Line(-2, j, 2, j, b); break;
            case Motif.Key:
                Disc(-3, -3, 3, b); Disc(-3, -3, 1, k); Line(-1, -1, 5, 5, m); Line(0, -1, 6, 5, b);
                Line(4, 4, 6, 2, b); Line(2, 2, 3, 1, b); break;
            case Motif.Bell:
                Sym(64, 96, 120, 120, 124, 124, 124, 126, 0, 127, 64, 64); break;
            case Motif.Compass:
                Sym(64, 64, 96, 104, 112, 127, 112, 104, 96, 64, 64); Gem(0, 0, 2, k, h, b); break;
            case Motif.Eye:
                Sym(112, 124, 30, 71, 99, 71, 30, 124, 112); break;
            case Motif.Knot:
                Sym(16, 56, 124, 108, 87, 59, 87, 108, 124, 56, 16); break;
            case Motif.Spiral:
                Path(b, -6, 4, -6, -2, -3, -5, 3, -5, 6, -2, 6, 3, 3, 6, -1, 6, -4, 3, -4, -1, -2, -3, 2, -3, 4, -1, 4, 2, 2, 4, 0, 4, -2, 2, -2, 0, 0, -1, 2, 0, 1, 2);
                break;
            case Motif.Cross:
                Sym(112, 112, 96, 96, 127, 127, 127, 96, 96, 112, 112); break;
            case Motif.Diamond:
                Gem(0, 0, 7, Solid, b, m); Gem(0, 0, 4, h, Solid, h); Gem(0, 0, 2, k, m, b); break;
            case Motif.Arrow:
                Sym(64, 96, 112, 120, 108, 100, 96, 64, 96, 112, 88, 8); break;
            case Motif.Trident:
                Sym(64, 100, 110, 70, 70, 70, 102, 60, 112, 64, 64, 64, 96); break;
            case Motif.Heart:
                Sym(28, 62, 127, 127, 127, 126, 124, 120, 112, 96, 64); Gem(0, 0, 2, Solid, h, b); break;
            case Motif.Cup:
                Sym(127, 121, 121, 127, 60, 112, 96, 64, 64, 120); break;
            case Motif.Feather:
                Path(m, -6, 6, 5, -5, 6, -5, 5, 0, -2, 4); Line(-4, 2, 0, -4, b);
                Line(-3, 2, 1, -4, b); Line(-1, 0, 3, -5, b); Line(-1, 3, 4, 0, b); break;
            case Motif.Wings:
                Sym(1, 3, 7, 15, 31, 62, 124, 56, 16); break;
            case Motif.Bones:
                for (int s = -1; s <= 1; s += 2)
                {
                    Line(s * -4, -4, s * 4, 4, b); Line(s * -4, -3, s * 4, 5, m);
                    Disc(s * 5, -4, 1, b); Disc(s * 4, -5, 1, b); Disc(s * 5, 4, 1, b); Disc(s * 4, 5, 1, b);
                }
                break;
            case Motif.Skull:
                Sym(112, 124, 126, 126, 126, 70, 70, 108, 56, 120, 104, 104); break;
        }
    }
}
