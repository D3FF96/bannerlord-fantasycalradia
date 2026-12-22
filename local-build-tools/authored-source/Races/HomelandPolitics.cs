using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal static class HomelandPolitics
{
    private const string FreeStatePrefix = "fc_free_";
    private const float ProtestThreshold = 45f;
    private static readonly Dictionary<string, Homeland> Seats = new Dictionary<string, Homeland>(StringComparer.Ordinal);

    internal sealed class Homeland
    {
        internal string Owner { get; }
        internal string Race { get; }
        internal string District { get; }
        internal string MaleRecruit { get; }
        internal string FemaleRecruit { get; }
        internal string ModularCape { get; }

        internal Homeland(XElement element)
        {
            Owner = (string)element.Attribute("owner");
            Race = (string)element.Attribute("race");
            District = (string)element.Attribute("district");
            MaleRecruit = (string)element.Attribute("male_recruit");
            FemaleRecruit = (string)element.Attribute("female_recruit");
            ModularCape = (string)element.Attribute("modular_cape");
        }
    }

    internal static void Load(XElement data)
    {
        Seats.Clear();
        foreach (XElement seat in data.Elements("Homeland"))
            Seats.Add((string)seat.Attribute("town"), new Homeland(seat));
    }

    private static Homeland ForTown(string id) => id != null && Seats.TryGetValue(id, out var home) ? home : null;

    internal static bool IsFoundingHouse(Settlement town, Clan clan) =>
        clan != null && ForTown(town?.StringId)?.Owner == clan.StringId;

    internal static Homeland Independent(Settlement settlement)
    {
        if (settlement?.IsVillage == true)
            settlement = settlement.Village.Bound;
        if (settlement == null || (!settlement.IsTown && !settlement.IsCastle))
            return null;
        string id = (settlement?.OwnerClan?.Kingdom ?? settlement?.MapFaction as Kingdom)?.StringId;
        return id != null && id.StartsWith(FreeStatePrefix, StringComparison.Ordinal) ? ForTown(id.Substring(FreeStatePrefix.Length)) : null;
    }

    internal static bool IsCommunitySlot(int index, bool independent) => index >= 0 &&
        (independent ? (index & 3) != 3 : Population.IsCommunitySlot(index));

    internal static CharacterObject FreeRecruit(Hero hero, Homeland home)
    {
        if (home == null || !IsCommunitySlot(Population.RecruiterIndex(hero), independent: true))
            return null;
        return District.FindTroop((hero.RandomValue & 1) == 0 ? home.FemaleRecruit : home.MaleRecruit);
    }

    internal static CharacterObject FreeResident(Settlement settlement, Homeland home, bool female)
    {
        string occupation = settlement.IsVillage ? "villager" : "townsfolk";
        string id = home.District == "woodland" ?
            "fc_battania_elf_" + (settlement.IsVillage ? "woodlander" : "resident") + (female ? "_female" : "") :
            $"fc_district_{home.District}_{occupation}_{(female ? "f" : "m")}";
        return District.FindTroop("fc_free_civil_" + home.District + (female ? "_f" : "_m")) ?? District.FindTroop(id);
    }

    internal static void ApplyOptionalOutfits(CampaignGameStarter starter)
    {
        var styles = Seats.Values.Where(seat => !string.IsNullOrEmpty(seat.ModularCape))
            .GroupBy(seat => seat.District).ToDictionary(group => group.Key, group => group.First().ModularCape);
        foreach (var character in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>())
        {
            if (!character.StringId.StartsWith("fc_free_civil_", StringComparison.Ordinal))
                continue;
            string district = character.StringId.Substring("fc_free_civil_".Length);
            int suffix = district.LastIndexOf('_');
            if (suffix < 0 || !styles.TryGetValue(district.Substring(0, suffix), out string itemId))
                continue;
            var item = MBObjectManager.Instance.GetObject<ItemObject>(itemId);
            if (item?.Type == ItemObject.ItemTypeEnum.Cape)
                foreach (var equipment in character.BattleEquipments.Concat(character.CivilianEquipments))
                    equipment[EquipmentIndex.Cape] = new EquipmentElement(item);
        }
    }

    internal static float LoyaltyAdjustment(float loyalty, float daily, bool displaced) =>
        !displaced || loyalty <= ProtestThreshold ? 0f : Math.Min(-2f, -1f - daily);

    private static float Displacement(Town town, float daily)
    {
        var home = ForTown(town?.Settlement?.StringId);
        var owner = town?.Settlement?.OwnerClan;
        if (home == null || owner == null || owner.StringId == home.Owner || owner.IsRebelClan ||
            Independent(town.Settlement)?.Race == home.Race)
            return 0f;
        return LoyaltyAdjustment(town.Loyalty, daily, displaced: true);
    }

    [HarmonyPatch(typeof(Town), "DailyTick")]
    internal static class DailyLoyalty
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var original = AccessTools.PropertyGetter(typeof(Town), nameof(Town.LoyaltyChange));
            var adjusted = AccessTools.Method(typeof(DailyLoyalty), nameof(Calculate));
            foreach (var instruction in instructions)
            {
                if (instruction.Calls(original))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = adjusted;
                }
                yield return instruction;
            }
        }

        private static float Calculate(Town town)
        {
            float daily = town.LoyaltyChange;
            return daily + Displacement(town, daily);
        }
    }

    [HarmonyPatch(typeof(Town), nameof(Town.LoyaltyChangeExplanation), MethodType.Getter)]
    internal static class LoyaltyBreakdown
    {
        private static void Postfix(Town __instance, ref ExplainedNumber __result)
        {
            float delta = Displacement(__instance, __result.ResultNumber);
            if (delta != 0f)
                __result.Add(delta, new TextObject("{=fc_secession_displaced_house}The founding house has lost the city"));
        }
    }
}
