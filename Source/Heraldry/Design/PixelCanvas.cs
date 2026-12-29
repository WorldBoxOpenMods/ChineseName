using System;

namespace Chinese_Name.Heraldry;

/// <summary>Coordinates are relative to the centre, with positive Y down. Output starts at the bottom left.</summary>
internal sealed partial class PixelCanvas
{
    internal const int Size = 29;
    private const int H = Size / 2;
    internal readonly uint[] Pixels = new uint[Size * Size];
    private bool _flip;
    private const uint Cut = 1, Solid = 0;

    private void Pixel(int x, int y, uint color)
    {
        if (_flip) x = -x;
        if (x >= -H && x <= H && y >= -H && y <= H) Pixels[(H - y) * Size + H + x] = color;
    }

    private void Line(int x, int y, int endX, int endY, uint c)
    {
        int dx = Math.Abs(endX - x), dy = -Math.Abs(endY - y);
        int sx = x < endX ? 1 : -1, sy = y < endY ? 1 : -1, error = dx + dy;
        while (true)
        {
            Pixel(x, y, c);
            if (x == endX && y == endY) break;
            int next = error * 2;
            if (next >= dy) { error += dy; x += sx; }
            if (next <= dx) { error += dx; y += sy; }
        }
    }

    private void Path(uint c, params int[] points)
    {
        for (int i = 2; i < points.Length; i += 2)
            Line(points[i - 2], points[i - 1], points[i], points[i + 1], c);
    }

    private void Rect(int x1, int y1, int x2, int y2, uint color)
    {
        for (int y = y1; y <= y2; y++) Line(x1, y, x2, y, color);
    }

    private void Disc(int x, int y, int radius, uint c)
    {
        for (int i = -radius; i <= radius; i++)
            for (int j = -radius; j <= radius; j++)
                if (i * i + j * j <= radius * radius + radius / 2) Pixel(x + i, y + j, c);
    }

    private void Gem(int x, int y, int radius, uint edge, uint fill, uint shine)
    {
        for (int i = -radius; i <= radius; i++)
            for (int j = -radius; j <= radius; j++)
            {
                int distance = Math.Abs(i) + Math.Abs(j);
                if (distance <= radius) Pixel(x + i, y + j, distance == radius ? edge : j < 0 ? shine : fill);
            }
        Pixel(x, y, shine);
    }

    private void Ring(int count, int distance, int radius, uint color)
    {
        for (int i = 0; i < count; i++)
        {
            double theta = i * 2 * Math.PI / count;
            Disc((int)Math.Round(Math.Sin(theta) * distance), (int)Math.Round(Math.Cos(theta) * distance), radius, color);
        }
    }

    internal uint[] Draw(CrestDesign design)
    {
        Array.Clear(Pixels, 0, Pixels.Length);
        _flip = design.Mirror;
        Emblem(design.Motif);
        return Pixels;
    }
}
