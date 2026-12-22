using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal static class ExpandedDistricts
{
    private const float BanditRadius = 60f;

    internal sealed class Area
    {
        internal string Id { get; }
        internal string Culture { get; }
        internal string Race { get; }
        internal string BanditTemplate { get; }

        internal Area(XElement data)
        {
            Id = (string)data.Attribute("id");
            Culture = (string)data.Attribute("culture");
            Race = (string)data.Attribute("race");
            BanditTemplate = (string)data.Attribute("bandits");
        }

        internal string Troop(string role, bool female) => $"fc_district_{Id}_{role}_{(female ? "f" : "m")}";
    }

    private static readonly Dictionary<string, Area> Areas = new Dictionary<string, Area>(StringComparer.Ordinal);
    private static readonly Dictionary<string, Area> Towns = new Dictionary<string, Area>(StringComparer.Ordinal);
    private static readonly HashSet<string> BanditTemplates = new HashSet<string>(StringComparer.Ordinal);
    private static readonly List<(string town, Area area, string label)> Offers = new List<(string, Area, string)>();
    internal static IReadOnlyList<(string town, Area area, string label)> Contracts => Offers;

    internal static void Load()
    {
        Areas.Clear();
        Towns.Clear();
        BanditTemplates.Clear();
        Offers.Clear();
        using (var stream = typeof(ExpandedDistricts).Assembly.GetManifestResourceStream("FantasyCalradia.Battania.RaceDistricts.xml"))
        {
            if (stream == null)
                return;

            XElement data = XElement.Load(stream);
            HomelandPolitics.Load(data);
            foreach (XElement element in data.Elements("District"))
            {
                var area = new Area(element);
                BanditTemplates.Add(area.BanditTemplate);
                foreach (XElement town in element.Elements("Town"))
                {
                    string id = (string)town.Attribute("id");
                    Towns.Add(id, area);
                    Areas.Add(id, area);
                    string contract = (string)town.Attribute("contract");
                    if (contract != null)
                        Offers.Add((id, area, contract));
                    foreach (XElement village in town.Elements("Village"))
                        Areas.Add((string)village.Attribute("id"), area);
                }
            }
        }
    }

    internal static Area Find(Settlement settlement)
    {
        if (settlement != null && Areas.TryGetValue(settlement.StringId, out var area) &&
            settlement.Culture?.StringId == area.Culture)
            return area;
        return null;
    }

    internal static string VolunteerId(Hero hero, uint seed)
    {
        var area = Find(hero?.CurrentSettlement);
        if (area == null || hero.Culture?.StringId != area.Culture || seed % 100 >= 56)
            return null;
        string role = hero.CurrentSettlement.IsVillage && seed % 100 < 13 ? "house" : "recruit";
        return area.Troop(role, (seed / 100 & 1) != 0);
    }

    internal static CharacterObject Resident(Settlement settlement, CharacterObject original, bool village, bool female)
    {
        var area = Find(settlement);
        if (area == null)
            return original;
        return District.FindTroop(area.Troop(village ? "villager" : "townsfolk", female)) ?? original;
    }

    internal static Area FindBandits(MobileParty party, string template)
    {
        if (!BanditTemplates.Contains(template))
            return null;
        // Preserve the original settlement order for ties. Never keep settlement objects across saves.
        var cache = Campaign.Current?.GetCampaignBehavior<PopulationMigration>()?.BanditTowns;
        if (cache == null || !cache.TryGetValue(template, out var candidates))
        {
            candidates = new List<Settlement>();
            foreach (Settlement town in Settlement.All)
                if (town.IsTown && Towns.TryGetValue(town.StringId, out var area) && area.BanditTemplate == template)
                    candidates.Add(town);
            if (cache != null && candidates.Count > 0)
                cache[template] = candidates;
        }
        float nearest = BanditRadius * BanditRadius;
        Area selected = null;
        var origin = party.GetPosition2D;
        foreach (Settlement town in candidates)
        {
            float distance = town.GetPosition2D.DistanceSquared(origin);
            if (distance < nearest)
            {
                nearest = distance;
                selected = Towns[town.StringId];
            }
        }
        return selected;
    }

    internal static int RankFromBandit(string template, string character)
    {
        if (template == "looters_template")
            return character == "looter" ? 2 : 0;
        if (template != "sea_raiders_template" && template != "southern_pirates_template" &&
            template != "desert_bandits_template" && template != "mountain_bandits_template" &&
            template != "steppe_bandits_template")
            return 0;

        string prefix = template.Substring(0, template.Length - "template".Length);
        if (!character.StartsWith(prefix, StringComparison.Ordinal))
            return 0;
        switch (character.Substring(prefix.Length))
        {
            case "bandit": return 2;
            case "raider": return 3;
            case "chief": return 4;
            default: return 0;
        }
    }
}

[HarmonyPatch(typeof(AlleyCampaignBehavior), "AddCharacterToAlley")]
internal static class DistrictAlleyGangs
{
    private static void Prefix(ref CharacterObject character, Alley alley)
    {
        if (character == null || character.IsHero || alley?.Owner == null || alley.Owner == Hero.MainHero)
            return;

        var settlement = alley.Settlement;
        var district = ExpandedDistricts.Find(settlement);
        bool woodland = District.IsTown(settlement);
        if ((district == null && !woodland) || MBRandom.RandomInt(100) >= 40)
            return;

        string id = character.StringId;
        if (id.StartsWith("ftr_", StringComparison.Ordinal))
            id = id.Substring(4);
        if (id != "gangster_1" && id != "gangster_2" && id != "gangster_3")
            return;

        int rank = id[id.Length - 1] - '0';
        bool female = MBRandom.RandomInt(2) == 1;
        string replacement = woodland ? $"fc_district_woodland_thug_{rank}_{(female ? "f" : "m")}" :
            district.Troop("thug_" + rank, female);
        character = District.FindTroop(replacement) ?? character;
    }
}

[HarmonyPatch(typeof(DefaultHeroCreationModel), nameof(DefaultHeroCreationModel.GetRandomTemplateByOccupation))]
internal static class DistrictNotableTemplates
{
    private static void Postfix(Occupation occupation, Settlement settlement, ref CharacterObject __result)
    {
        var area = ExpandedDistricts.Find(settlement);
        var home = HomelandPolitics.Independent(settlement);
        string areaId = home?.District ?? area?.Id;
        if (areaId == null && District.Contains(settlement) && settlement.Culture?.StringId == "battania")
            areaId = "woodland";
        if (areaId == null || __result == null)
            return;

        string role;
        switch (occupation)
        {
            case Occupation.Artisan: role = "artisan"; break;
            case Occupation.GangLeader: role = "gangleader"; break;
            case Occupation.Merchant: role = "merchant"; break;
            case Occupation.Headman: role = "headman"; break;
            case Occupation.RuralNotable: role = "ruralnotable"; break;
            default: return;
        }

        int roll = settlement.RandomIntWithSeed((uint)settlement.Notables.Count, 0, 100);
        int residents = settlement.Notables.Count;
        int fantasy = settlement.Notables.Count(hero => !Population.IsHuman(hero.CharacterObject));
        if (home != null)
        {
            int race = FaceGen.GetRaceOrDefault(home.Race);
            int sameRace = settlement.Notables.Count(hero => hero.CharacterObject?.Race == race);
            if (sameRace >= (3 * (residents + 1) + 2) / 4)
                return;
        }
        else if (roll >= 40 || (fantasy + 1) * 2 > residents + 1)
            return;

        bool female = (roll & 1) != 0;
        __result = District.FindTroop($"fc_district_{areaId}_notable_{role}_{(female ? "f" : "m")}") ??
            (home == null ? null : District.FindTroop($"fc_district_{areaId}_notable_{role}_m")) ?? __result;
    }
}
