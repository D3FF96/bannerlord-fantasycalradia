using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace FantasyCalradia.Battania;

internal static class TavernPopulation
{
    private const int WanderersPerTown = 2;

    [HarmonyPatch(typeof(CommonTownsfolkCampaignBehavior), "AddPeopleToTownTavern")]
    internal static class Patrons
    {
        private static void Prefix(ref Dictionary<string, int> unusedUsablePointCount)
        {
            if (!unusedUsablePointCount.TryGetValue("npc_common", out int points) || points <= 4)
                return;

            var tavernPoints = new Dictionary<string, int>(unusedUsablePointCount, unusedUsablePointCount.Comparer);
            tavernPoints["npc_common"] = Math.Max(4, Math.Min(14, (2 * points + 2) / 3));
            unusedUsablePointCount = tavernPoints;
        }
    }

    [HarmonyPatch(typeof(CompanionsCampaignBehavior), "get__desiredTotalCompanionCount")]
    internal static class WandererPool
    {
        [HarmonyPriority(Priority.Last)]
        private static void Postfix(ref float __result) =>
            __result = Math.Min(__result, WanderersPerTown * Town.AllTowns.Count);
    }

    [HarmonyPatch(typeof(DefaultHeroAgentLocationModel), nameof(DefaultHeroAgentLocationModel.GetLocationForHero))]
    internal static class TavernWanderers
    {
        private static void Postfix(Hero hero, Settlement settlement, ref Location __result)
        {
            if (__result?.StringId != "tavern" || !IsFreeWanderer(hero))
                return;

            var available = settlement.HeroesWithoutParty.Where(IsFreeWanderer)
                .OrderByDescending(wanderer => wanderer.HasMet)
                .ThenBy(wanderer => wanderer.StringId, StringComparer.Ordinal)
                .Take(WanderersPerTown);
            if (!available.Contains(hero))
                __result = null;
        }

        private static bool IsFreeWanderer(Hero hero) =>
            hero != null && hero.IsAlive && hero.IsWanderer && hero.CompanionOf == null && hero.Clan == null;
    }
}
