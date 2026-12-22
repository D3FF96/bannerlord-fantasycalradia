using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using FantasyCalradia.BattaniaScenes;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal static class District
{
    internal const string RegularRecruit = "fc_battania_elf_volunteer";
    internal const string EliteRecruit = "fc_battania_elf_oath_candidate";
    internal const string Glanys = "town_B2";
    internal const string ArdCaelin = "town_WSE_V011_B01";

    internal static readonly HashSet<string> RegularSettlements = new HashSet<string>
    {
        Glanys, "village_B2_1", "village_B2_2", "village_B2_3", "village_WSE_V0122_B2_4",
        ArdCaelin, "village_WSE_V011_B01_1", "village_WSE_V011_B01_2", "village_WSE_V011_B01_3"
    };

    internal static readonly HashSet<string> EliteVillages = new HashSet<string>
    {
        "castle_village_B7_1", "castle_village_B7_2", "castle_village_B4_1", "castle_village_B4_2"
    };

    internal static readonly HashSet<string> Castles = new HashSet<string> { "castle_B7", "castle_B4" };

    internal static bool IsTown(Settlement settlement) =>
        settlement?.StringId == Glanys || settlement?.StringId == ArdCaelin;

    internal static bool Contains(Settlement settlement) => settlement != null &&
        (RegularSettlements.Contains(settlement.StringId) || EliteVillages.Contains(settlement.StringId) ||
         Castles.Contains(settlement.StringId));

    internal static Settlement SceneSettlement => PlayerEncounter.LocationEncounter?.Settlement;

    internal static CharacterObject FindTroop(string id) => MBObjectManager.Instance.GetObject<CharacterObject>(id);
}

internal sealed class DistrictVolunteerModel : VolunteerModel
{
    public override int MaxVolunteerTier => BaseModel.MaxVolunteerTier;

    public override int MaximumIndexHeroCanRecruitFromHero(Hero buyerHero, Hero sellerHero, int useValueAsRelation = -101) =>
        BaseModel.MaximumIndexHeroCanRecruitFromHero(buyerHero, sellerHero, useValueAsRelation);

    public override int MaximumIndexGarrisonCanRecruitFromHero(Settlement settlement, Hero sellerHero) =>
        BaseModel.MaximumIndexGarrisonCanRecruitFromHero(settlement, sellerHero);

    public override float GetDailyVolunteerProductionProbability(Hero hero, int index, Settlement settlement) =>
        BaseModel.GetDailyVolunteerProductionProbability(hero, index, settlement);

    public override bool CanHaveRecruits(Hero hero) => BaseModel.CanHaveRecruits(hero);

    public override CharacterObject GetBasicVolunteer(Hero hero)
    {
        var town = hero?.CurrentSettlement;
        if (town == null)
            return BaseModel.GetBasicVolunteer(hero);
        var home = HomelandPolitics.Independent(town);
        if (home != null)
            return HomelandPolitics.FreeRecruit(hero, home) ?? BaseModel.GetBasicVolunteer(hero);
        string id = town.StringId;
        string culture = hero.Culture?.StringId;
        uint seed = unchecked((uint)hero.RandomValue);
        string recruit = null;
        if (culture == "battania")
        {
            string variant = (seed & 1) == 0 ? "_female" : "";
            if (hero.IsRuralNotable && District.EliteVillages.Contains(id))
                recruit = District.EliteRecruit + variant;
            else if (District.RegularSettlements.Contains(id))
                recruit = District.RegularRecruit + variant;
        }
        recruit ??= AskarDistrict.VolunteerId(id, culture, seed) ??
                    TyalDistrict.VolunteerId(id, culture, seed) ??
                    NorthernOrcDistrict.VolunteerId(id, culture, seed) ??
                    ExpandedDistricts.VolunteerId(hero, seed);
        // Most settlements cannot offer a regional volunteer. Only rank actual candidates.
        return (recruit != null && Population.CanSupplyLocalVolunteers(hero) ? District.FindTroop(recruit) : null)
               ?? BaseModel.GetBasicVolunteer(hero);
    }
}

[HarmonyPatch]
internal static class ResidentsPatch
{
    private static int _residentIndex;

    internal static void InstallPopulationReset(Harmony harmony)
    {
        foreach (var factory in new[] { typeof(CommonTownsfolkCampaignBehavior), typeof(CommonVillagersCampaignBehavior) })
        {
            var start = AccessTools.DeclaredMethod(factory, "LocationCharactersAreReadyToSpawn");
            if (start != null)
                harmony.Patch(start, prefix: new HarmonyMethod(typeof(ResidentsPatch), nameof(ResetPopulation)));
        }
    }

    private static void ResetPopulation() => _residentIndex = 0;
    private static readonly string[] TownFactories =
    {
        "CreateTownsMan", "CreateTownsManForTavern", "CreateTownsWomanForTavern",
        "CreateTownsManCarryingStuff", "CreateTownsWoman", "CreateTownsWomanCarryingStuff", "CreateBroomsWoman"
    };

    private static readonly string[] VillageFactories =
    {
        "CreateVillageMan", "CreateVillageManCarryingStuff", "CreateVillageWoman", "CreateVillageWomanCarryingStuff"
    };

    private static readonly Dictionary<MethodInfo, MethodInfo> Replacements = new Dictionary<MethodInfo, MethodInfo>
    {
        [AccessTools.PropertyGetter(typeof(CultureObject), nameof(CultureObject.Townsman))] =
            AccessTools.Method(typeof(ResidentsPatch), nameof(Townsman)),
        [AccessTools.PropertyGetter(typeof(CultureObject), nameof(CultureObject.Townswoman))] =
            AccessTools.Method(typeof(ResidentsPatch), nameof(Townswoman)),
        [AccessTools.PropertyGetter(typeof(CultureObject), nameof(CultureObject.Villager))] =
            AccessTools.Method(typeof(ResidentsPatch), nameof(Villager)),
        [AccessTools.PropertyGetter(typeof(CultureObject), nameof(CultureObject.VillageWoman))] =
            AccessTools.Method(typeof(ResidentsPatch), nameof(VillageWoman))
    };

    private static IEnumerable<MethodBase> TargetMethods() =>
        TownFactories.Select(name => AccessTools.Method(typeof(CommonTownsfolkCampaignBehavior), name))
            .Concat(VillageFactories.Select(name => AccessTools.Method(typeof(CommonVillagersCampaignBehavior), name)));

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt && instruction.operand is MethodInfo getter &&
                Replacements.TryGetValue(getter, out MethodInfo replacement))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = replacement;
            }
            yield return instruction;
        }
    }

    private static CharacterObject Townsman(CultureObject culture) =>
        Select(culture, culture.Townsman, "fc_battania_elf_resident", village: false, female: false);

    private static CharacterObject Townswoman(CultureObject culture) =>
        Select(culture, culture.Townswoman, "fc_battania_elf_resident_female", village: false, female: true);

    private static CharacterObject Villager(CultureObject culture) =>
        Select(culture, culture.Villager, "fc_battania_elf_woodlander", village: true, female: false);

    private static CharacterObject VillageWoman(CultureObject culture) =>
        Select(culture, culture.VillageWoman, "fc_battania_elf_woodlander_female", village: true, female: true);

    private static CharacterObject Select(CultureObject culture, CharacterObject original, string id, bool village, bool female)
    {
        Settlement settlement = District.SceneSettlement;
        if (settlement == null || culture.StringId != settlement.Culture?.StringId)
            return original;
        var home = HomelandPolitics.Independent(settlement);
        if (!HomelandPolitics.IsCommunitySlot(_residentIndex++, home != null))
            return original;
        if (home != null)
            return HomelandPolitics.FreeResident(settlement, home, female) ?? original;
        if (culture.StringId == "battania" && District.Contains(settlement))
            return District.FindTroop(id) ?? original;
        var local = ExpandedDistricts.Resident(settlement, original, village, female);
        if (local != original)
            return local;
        switch (culture.StringId)
        {
            case "aserai": return AskarDistrict.SelectResident(settlement, original, village, female);
            case "sturgia": return TyalDistrict.SelectResident(settlement, original, village, female);
            case "nord": return NorthernOrcDistrict.SelectResident(settlement, original, village, female);
            default: return original;
        }
    }
}

