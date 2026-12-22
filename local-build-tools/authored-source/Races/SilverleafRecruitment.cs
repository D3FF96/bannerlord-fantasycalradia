using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class SilverleafRecruitment : CampaignBehaviorBase
{
    private const string ScoutId = "fc_battania_elf_silverleaf_scout";
    private const string BladeId = "fc_battania_elf_silverleaf_candidate";
    private const string MenuId = "town";
    private const int Price = 4500;
    private const int RequiredRelation = 20;
    private const int WeeklyOfferPercent = 25;

    private int _lastRolledWeek = -1;
    private bool _offerAvailable;

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, RollOffer);
    }

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("silverleafLastRolledWeek", ref _lastRolledWeek);
        dataStore.SyncData("silverleafOfferAvailable", ref _offerAvailable);
    }

    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        RollOffer();
        starter.AddGameMenuOption(MenuId, "fc_battania_silverleaf_contract",
            "{=fc_battania_rare_hire}Hire a Silverleaf Scout ({FC_SILVERLEAF_PRICE} denars)",
            args => OfferCondition(args, ScoutId), _ => Hire(ScoutId), index: 5);
        starter.AddGameMenuOption(MenuId, "fc_battania_silverleaf_blade_contract",
            "{=fc_battania_rare_blade_hire}Hire a Silverleaf Blade Candidate ({FC_SILVERLEAF_PRICE} denars)",
            args => OfferCondition(args, BladeId), _ => Hire(BladeId), index: 6);
    }

    private void RollOffer()
    {
        CampaignTime start = Campaign.Current.Models.CampaignTimeModel.CampaignStartTime;
        int week = (int)(start.ElapsedDaysUntilNow / CampaignTime.DaysInWeek);
        if (week == _lastRolledWeek)
            return;

        _lastRolledWeek = week;
        _offerAvailable = MBRandom.RandomInt(100) < WeeklyOfferPercent;
    }

    private bool CanSeeOffer(Settlement town)
    {
        return _offerAvailable && District.IsTown(town) &&
               town.MapFaction?.StringId == "battania" && !town.IsUnderSiege &&
               !FactionManager.IsAtWarAgainstFaction(town.MapFaction, Hero.MainHero.MapFaction) &&
               town.Notables.Any(notable => Hero.MainHero.GetRelation(notable) >= RequiredRelation);
    }

    private static TextObject GetBlockedReason()
    {
        if (Hero.MainHero.Gold < Price)
            return new TextObject("{=fc_battania_rare_gold}You do not have enough denars.");
        PartyBase party = MobileParty.MainParty.Party;
        if (party.NumberOfAllMembers >= party.PartySizeLimit)
            return new TextObject("{=fc_battania_rare_space}Your party is full.");
        return null;
    }

    private bool OfferCondition(MenuCallbackArgs args, string troopId)
    {
        if (!CanSeeOffer(Settlement.CurrentSettlement) || District.FindTroop(troopId) == null)
            return false;

        MBTextManager.SetTextVariable("FC_SILVERLEAF_PRICE", Price);
        args.optionLeaveType = GameMenuOption.LeaveType.Recruit;
        TextObject reason = GetBlockedReason();
        if (reason != null)
        {
            args.IsEnabled = false;
            args.Tooltip = reason;
        }
        return true;
    }

    private void Hire(string troopId)
    {
        Settlement town = Settlement.CurrentSettlement;
        CharacterObject recruit = District.FindTroop(troopId);
        if (recruit == null || !CanSeeOffer(town) || GetBlockedReason() != null)
            return;

        GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, town, Price);
        MobileParty.MainParty.MemberRoster.AddToCounts(recruit, 1);
        _offerAvailable = false;
        GameMenu.SwitchToMenu(MenuId);
    }
}

[HarmonyPatch(typeof(CharacterObject), nameof(CharacterObject.Tier), MethodType.Getter)]
internal static class SilverleafTierPatch
{
    private static void Postfix(CharacterObject __instance, ref int __result)
    {
        if (__instance.StringId == "fc_battania_elf_silverleaf_champion" ||
            __instance.StringId == "fc_battania_elf_silverleaf_blade_master" ||
            __instance.StringId == "fc_askar_mirage_master" ||
            __instance.StringId == "fc_tyal_oath_master" ||
            __instance.StringId == "fc_hafsvar_storm_master" ||
            IsDistrictOathKeeper(__instance.StringId))
            __result = 7;
    }

    internal static bool IsDistrictOathKeeper(string id) =>
        id != null && id.StartsWith("fc_district_", System.StringComparison.Ordinal) &&
        (id.EndsWith("_oath_keeper_m", System.StringComparison.Ordinal) ||
         id.EndsWith("_oath_keeper_f", System.StringComparison.Ordinal));
}
