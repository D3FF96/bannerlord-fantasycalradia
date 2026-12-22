using System;
using System.Linq;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.CommonerDialogues;

internal sealed class CompanionNames
{
    private readonly XElement _pools;

    internal CompanionNames()
    {
        using var stream = typeof(CompanionNames).Assembly.GetManifestResourceStream("FantasyCalradia.CommonerDialogues.Names.xml");
        _pools = stream == null ? new XElement("Names") : XElement.Load(stream);
    }

    internal void Assign(Hero hero, CharacterObject original, Settlement home)
    {
        string[] races = FaceGen.GetRaceNames();
        int index = original.Race;
        if (races == null || index < 0 || index >= races.Length || races[index] == "human")
            return; // HeroCreator already chooses a human name from the source culture.

        string[] pool = GetPool(races[index], original.Culture?.StringId ?? home.Culture?.StringId, original.IsFemale);
        if (pool.Length == 0)
            return;

        var first = new TextObject(pool[MBRandom.RandomInt(pool.Length)]);
        var full = new TextObject("{=fc_commoner_name_home}{FIRST} of {HOME}");
        full.SetTextVariable("FIRST", first);
        full.SetTextVariable("HOME", home.Name);
        hero.SetName(full, first);
    }

    internal string[] GetPool(string race, string culture, bool female)
    {
        switch (race)
        {
            case "fc_northern_orc": race = "orc"; break;
            case "fc_amber_demon": race = "demon"; break;
        }
        if (culture == "empire_w" || culture == "empire_s")
            culture = "empire";

        string sex = female ? "female" : "male";
        var exact = _pools.Elements("Pool").FirstOrDefault(pool =>
            (string)pool.Attribute("race") == race && (string)pool.Attribute("culture") == culture);
        var fallback = _pools.Elements("Pool").Where(pool => (string)pool.Attribute("race") == race);
        var entries = exact == null ? fallback.SelectMany(pool => pool.Elements(sex)) : exact.Elements(sex);
        return entries.Select(entry => entry.Value).ToArray();
    }
}
