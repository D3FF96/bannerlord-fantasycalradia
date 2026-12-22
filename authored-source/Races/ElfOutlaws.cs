using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

[HarmonyPatch]
internal static class ElfOutlaws
{
    private static System.Reflection.MethodBase[] TargetMethods() => new[]
    {
        AccessTools.Method(typeof(BanditPartyComponent), nameof(BanditPartyComponent.CreateLooterParty)),
        AccessTools.Method(typeof(BanditPartyComponent), nameof(BanditPartyComponent.CreateBanditParty))
    };

    [HarmonyPostfix]
    private static void AddElves(MobileParty __result, PartyTemplateObject pt)
    {
        string template = pt?.StringId;
        if (__result == null || template == null)
            return;
        var district = ExpandedDistricts.FindBandits(__result, template);
        if (district == null && template != "looters_template" && template != "forest_bandits_template")
            return;

        TroopRoster roster = __result.MemberRoster;
        foreach (TroopRosterElement entry in roster.GetTroopRoster().ToArray())
        {
            string current = entry.Character.StringId;
            bool female = current.StartsWith("ftr_", StringComparison.Ordinal);
            int rank = district == null ? 0 : ExpandedDistricts.RankFromBandit(template, female ? current.Substring(4) : current);
            string id = rank == 0 ? Variant(template, current) : district.Troop("outlaw_" + rank, female);
            if (id == null)
                continue;

            CharacterObject replacement = District.FindTroop(id);
            if (replacement == null)
                continue;

            int converted = RollConverted(
                entry.Number - entry.WoundedNumber, rank != 0 ? 22 : template == "looters_template" ? 12 : 24,
                () => MBRandom.RandomInt(100));
            if (converted > 0)
            {
                roster.AddToCounts(replacement, converted);
                roster.AddToCounts(entry.Character, -converted, removeDepleted: true);
            }
        }
    }

    internal static string Variant(string template, string character)
    {
        bool female = character.StartsWith("ftr_", StringComparison.Ordinal);
        string plain = female ? character.Substring(4) : character;
        string suffix = female ? "_female" : "";
        if (template == "looters_template" && plain == "looter")
            return "fc_battania_elf_road_bandit_1" + suffix;
        if (template != "forest_bandits_template")
            return null;
        switch (plain)
        {
            case "forest_bandits_bandit":
                return "fc_battania_elf_forest_bandit_2" + suffix;
            case "forest_bandits_raider":
                return "fc_battania_elf_forest_bandit_3" + suffix;
            case "forest_bandits_chief":
                return "fc_battania_elf_forest_bandit_4" + suffix;
            default:
                return null;
        }
    }

    internal static int RollConverted(int members, int chance, Func<int> nextRoll)
    {
        int converted = 0;
        for (int i = 0; i < members; i++)
            if (nextRoll() < chance)
                converted++;
        return converted;
    }
}
