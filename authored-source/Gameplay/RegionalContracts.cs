using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class RegionalContracts : CampaignBehaviorBase
{
    private const int RequiredRelation = 20;
    private const int Price = 4500;
    private const int WeeklyChance = 25;

    private static readonly (string town, string recruit, string text)[] LegacyContracts =
    {
        ("town_A7", "fc_askar_mirage_candidate",
            "{=fc_races_contract_askar}Hire a Mirage Oath Candidate ({FC_RACE_OATH_PRICE} denars)"),
        ("town_S5", "fc_tyal_oath_candidate",
            "{=fc_races_contract_tyal}Hire a Deep Forge Oath Candidate ({FC_RACE_OATH_PRICE} denars)"),
        ("town_WSE_V010_R08", "fc_hafsvar_storm_candidate",
            "{=fc_races_contract_hafsvar}Hire a Storm Oath Candidate ({FC_RACE_OATH_PRICE} denars)"),
    };

    private int _week = -1;
    private int _offers;
    private int ContractCount => LegacyContracts.Length + ExpandedDistricts.Contracts.Count;

    private (string town, string recruit, string text) Contract(int offer)
    {
        if (offer < LegacyContracts.Length)
            return LegacyContracts[offer];

        var (town, area, label) = ExpandedDistricts.Contracts[offer - LegacyContracts.Length];
        return (town, area.Troop("oath", ((_week + offer) & 1) != 0), label);
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, RollOffers);
    }

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("fcRegionalContractWeek", ref _week);
        dataStore.SyncData("fcRegionalContractOffers", ref _offers);
    }

    private void RegisterMenus(CampaignGameStarter starter)
    {
        RollOffers();
        for (int i = 0; i < ContractCount; i++)
        {
            int offer = i;
            var (town, recruit, text) = Contract(offer);
            string menuId = offer < LegacyContracts.Length ? recruit + "_hire" : "fc_regional_oath_" + town;
            starter.AddGameMenuOption("town", menuId, text,
                args => ShowOffer(args, offer), _ => Hire(offer));
        }
    }

    private void RollOffers()
    {
        int week = (int)(Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow /
                         CampaignTime.DaysInWeek);
        if (week == _week)
            return;

        _week = week;
        _offers = 0;
        for (int i = 0; i < ContractCount; i++)
            if (MBRandom.RandomInt(100) < WeeklyChance)
                _offers |= 1 << i;
    }

    private bool CanConsult(Settlement town, int offer) =>
        (_offers & (1 << offer)) != 0 && town?.StringId == Contract(offer).town && !town.IsUnderSiege &&
        town.MapFaction != null && Hero.MainHero != null && MobileParty.MainParty != null &&
        !FactionManager.IsAtWarAgainstFaction(town.MapFaction, Hero.MainHero.MapFaction) &&
        town.Notables.Any(notable => Hero.MainHero.GetRelation(notable) >= RequiredRelation);

    private static TextObject BlockedReason()
    {
        if (Hero.MainHero.Gold < Price)
            return new TextObject("{=fc_battania_rare_gold}You do not have enough denars.");

        PartyBase party = MobileParty.MainParty.Party;
        return party.NumberOfAllMembers >= party.PartySizeLimit
            ? new TextObject("{=fc_battania_rare_space}Your party is full.")
            : null;
    }

    private bool ShowOffer(MenuCallbackArgs args, int offer)
    {
        if (!CanConsult(Settlement.CurrentSettlement, offer) || District.FindTroop(Contract(offer).recruit) == null)
            return false;

        MBTextManager.SetTextVariable("FC_RACE_OATH_PRICE", Price);
        args.optionLeaveType = GameMenuOption.LeaveType.Recruit;
        var reason = BlockedReason();
        if (reason != null)
        {
            args.IsEnabled = false;
            args.Tooltip = reason;
        }
        return true;
    }

    private void Hire(int offer)
    {
        var town = Settlement.CurrentSettlement;
        if (!CanConsult(town, offer) || BlockedReason() != null)
            return;
        var recruit = District.FindTroop(Contract(offer).recruit);
        if (recruit == null)
            return;

        GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, town, Price);
        MobileParty.MainParty.MemberRoster.AddToCounts(recruit, 1);
        _offers &= ~(1 << offer);
        GameMenu.SwitchToMenu("town");
    }
}
