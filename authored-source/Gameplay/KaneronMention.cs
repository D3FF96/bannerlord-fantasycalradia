using System;
using System.Text.RegularExpressions;

namespace FantasyCalradia.Battania;

[Flags]
internal enum KaneronFacts
{
    None = 0,
    Name = 1,
    Epithet = 2,
    Elf = 4,
    Reclusive = 8,
}

internal static class KaneronMention
{
    private const string NamePattern = @"(?<![\p{L}\p{N}_])(?:кан[эе]рон(?:а|у|ом|е)?|kaneron)(?![\p{L}\p{N}_])";
    private static readonly char[] SentenceBreaks = { '.', '!', '?', '\r', '\n' };
    private static readonly Regex Name = Pattern(NamePattern);
    private static readonly Regex Epithet = Pattern(NamePattern + @"[\s,–—-]+(?:рассекающ(?:ий|его|ему|им|ем)\s+тьму|(?:the\s+)?darksplitter)\b");
    private static readonly Regex Elf = Pattern(@"(?:" + NamePattern + @"[\s,–—-]+|\b(?:он|это|этот)\s+)(?:лесной\s+)?эльф\b|\b(?:kaneron|he)\s+is\s+an?\s+(?:wood\s+)?elf\b");
    private static readonly Regex Reclusive = Pattern(@"(?:не\s+показывается\s+на\s+публике|избегает\s+публичности|avoids?\s+publicity|never\s+appears?\s+in\s+public)");

    private static Regex Pattern(string expression) =>
        new Regex(expression, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static KaneronFacts Read(string playerLine)
    {
        if (string.IsNullOrWhiteSpace(playerLine) || !Name.IsMatch(playerLine))
            return KaneronFacts.None;

        KaneronFacts facts = KaneronFacts.Name;
        foreach (string sentence in playerLine.Split(SentenceBreaks, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Name.IsMatch(sentence))
                continue;
            if (Epithet.IsMatch(sentence))
                facts |= KaneronFacts.Epithet;
            if (Elf.IsMatch(sentence))
                facts |= KaneronFacts.Elf;
            if (Reclusive.IsMatch(sentence))
                facts |= KaneronFacts.Reclusive;
        }
        return facts;
    }
}
