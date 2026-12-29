using System;
using System.Globalization;
using System.Text;

namespace Chinese_Name.Heraldry;

internal enum CrestFace { Letter, Reverse, Outline, Pictorial }

internal static class Inscription
{
    // Keep the original variation, palette and motif bits intact.
    internal static CrestFace Face(int variant) => (CrestFace)((variant >> 28) & 3);

    internal static int SetFace(int variant, CrestFace face) =>
        (variant & ~(3 << 28)) | ((int)face << 28);

    // The complete surname stays in the row title. Never split a surrogate pair for a monogram.
    internal static string ShortName(string surname, bool compact)
    {
        if (string.IsNullOrWhiteSpace(surname)) return "";
        foreach (char c in surname)
            if (char.IsSurrogate(c)) return "";
        var letters = new StringBuilder(4);
        bool initials = false;
        bool wordStart = true;
        foreach (char ch in surname.Normalize(NormalizationForm.FormC))
        {
            if (!char.IsLetterOrDigit(ch))
            {
                wordStart = true;
                continue;
            }
            if (letters.Length == 0) initials = IsAlphabetic(ch);
            if (initials && !wordStart) continue;
            letters.Append(initials ? char.ToUpperInvariant(ch) : ch);
            if (compact || initials && letters.Length == 2) break;
            if (letters.Length > 4) return letters[0].ToString();
            wordStart = false;
        }
        return letters.ToString();
    }

    private static bool IsAlphabetic(char c) =>
        char.GetUnicodeCategory(c) is UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter
            or UnicodeCategory.TitlecaseLetter || c is >= '\u0590' and <= '\u0dff';

    // The stamp reads left to right. Reserve extra space at the corners of round impressions.
    internal static (int X, int Y, int Width, int Height) Cell(Frame frame, int count, int i)
    {
        bool round = SealImpression.IsRound(frame);
        int x = round ? 10 : 12;
        int w = round ? 18 : 22;
        int single = round ? 36 : 44;
        return count switch
        {
            1 => (0, 0, single, single),
            2 => (i == 0 ? -x : x, 0, w, round ? 31 : 38),
            3 when i == 0 => (0, x, w + 3, w),
            3 => (i == 1 ? -x : x, -x, w, w),
            _ => (i % 2 == 0 ? -x : x, i < 2 ? x : -x, w, w)
        };
    }
}
