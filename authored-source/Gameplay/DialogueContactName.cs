using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace FantasyCalradia.Battania;

internal static class DialogueContactName
{
    private static readonly Regex NamePattern = new Regex(@"^\p{Lu}[\p{L}\p{M}]*(?:[’' -][\p{L}\p{M}]+){0,6}$");
    private static readonly Regex Cyrillic = new Regex(@"^[а-яё]+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly string[] CaseEndings = { "", "а", "я", "у", "ю", "е", "и", "ы", "ой", "ей", "ом", "ем", "ою", "ею" };

    internal static string Clean(string name) => string.IsNullOrWhiteSpace(name) ? string.Empty
        : Regex.Replace(name.Normalize(NormalizationForm.FormKC).Trim(), @"\s+", " ");

    internal static bool IsValid(string name) => name.Length >= 2 && name.Length <= 72 && NamePattern.IsMatch(name);

    internal static bool HasQuote(string text, string quote) => !string.IsNullOrWhiteSpace(text) && quote.Length != 0 &&
        Regex.IsMatch(Clean(text), @"(?<![\p{L}\p{M}\p{N}’'_-])" + Regex.Escape(quote) + @"(?![\p{L}\p{M}\p{N}’'_-])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static bool Matches(string name, string spoken)
    {
        var left = name.Split(' ');
        var right = spoken.Split(' ');
        return left.Length == right.Length && left.Zip(right, SameWord).All(equal => equal);
    }

    private static bool SameWord(string left, string right)
    {
        if (left.Equals(right, StringComparison.OrdinalIgnoreCase))
            return true;
        if (!Cyrillic.IsMatch(left) || !Cyrillic.IsMatch(right))
            return false;

        left = left.ToLowerInvariant();
        right = right.ToLowerInvariant();
        int stem = 0;
        while (stem < left.Length && stem < right.Length && left[stem] == right[stem])
            stem++;
        return stem >= 3 && Math.Max(left.Length, right.Length) >= 4 &&
               CaseEndings.Contains(left.Substring(stem)) && CaseEndings.Contains(right.Substring(stem));
    }
}
