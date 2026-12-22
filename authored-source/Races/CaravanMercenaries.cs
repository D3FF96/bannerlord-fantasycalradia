using HarmonyLib;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(RecruitmentCampaignBehavior), "UpdateCurrentMercenaryTroopAndCount")]
internal static class DistrictTavernMercenaries
{
    private static readonly Dictionary<string, string[]> LocalMercenaries = new Dictionary<string, string[]>
    {
        ["town_A7"] = new[] { "fc_askar_escort", "fc_askar_escort", "fc_amber_demon_traveller" },
        ["town_S5"] = new[] { "fc_tyal_escort" },
        ["town_WSE_V010_R08"] = new[] { "fc_hafsvar_escort", "fc_hafsvar_escort", "fc_new_race_lizard_trial" },
    };

    private static bool Prefix(RecruitmentCampaignBehavior __instance, Town town, bool forceUpdate)
    {
        var settlement = town?.Settlement;
        if (settlement == null)
            return true;

        string[] local;
        if (District.IsTown(settlement))
            local = new[] { "fc_battania_elf_road_watch", "fc_battania_elf_road_rider" };
        else if (ExpandedDistricts.Find(settlement) is ExpandedDistricts.Area district &&
                 (!LocalMercenaries.TryGetValue(settlement.StringId, out local) || MBRandom.RandomInt(2) == 0))
            local = new[] { district.Troop("escort", false), district.Troop("escort", true) };
        else if (!LocalMercenaries.TryGetValue(settlement.StringId, out local))
            return true;

        var offer = __instance.GetMercenaryData(town);
        if ((!forceUpdate && offer.HasAvailableMercenary()) || MBRandom.RandomFloat >= 0.5f)
            return true;

        string id = local[MBRandom.RandomInt(local.Length)];
        CharacterObject recruit = District.FindTroop(id);
        if (recruit == null)
            return true;

        offer.ChangeMercenaryType(recruit, MBRandom.RandomInt(2, 5));
        return false;
    }
}

[HarmonyPatch(typeof(CaravanPartyComponent), nameof(CaravanPartyComponent.CreateCaravanParty))]
internal static class DistrictCaravanTemplate
{
    private static void Prefix(Settlement spawnSettlement, ref PartyTemplateObject templateObject, bool isElite)
    {
        if (spawnSettlement == null || templateObject == null || templateObject.ShipHulls.Count > 0)
            return;

        string id = spawnSettlement.StringId switch
        {
            "town_A7" => "fc_askar_caravan",
            "town_S5" => "fc_tyal_caravan",
            "town_WSE_V010_R08" => "fc_hafsvar_caravan",
            _ when District.IsTown(spawnSettlement) => "fc_battania_tywal_caravan",
            _ => ExpandedDistricts.Find(spawnSettlement) is ExpandedDistricts.Area district
                ? $"fc_district_{district.Id}_caravan" : null
        };
        if (id == null)
            return;
        if (isElite)
            id += "_elite";
        templateObject = MBObjectManager.Instance.GetObject<PartyTemplateObject>(id) ?? templateObject;
    }
}
