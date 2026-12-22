using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal sealed class TownRelief : CampaignBehaviorBase
{
    private const int GrainCost = 12;
    private const int CooldownDays = 7;
    private int _nextReliefDay = -1;

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcTownReliefNextDay", ref _nextReliefDay);

    private void RegisterMenus(CampaignGameStarter starter) =>
        starter.AddGameMenuOption("town", "fc_roads_relief",
            "{=fc_roads_relief}Open a relief stall ({FC_RELIEF_GRAIN} sacks of grain)",
            ReliefCondition, _ => DeliverRelief(), index: 6);

    private Town TownInDistress()
    {
        Settlement place = Settlement.CurrentSettlement;
        if (place?.IsTown != true || Hero.MainHero == null || place.MapFaction == null || place.IsUnderSiege ||
            CampaignTime.Now.ToDays < _nextReliefDay ||
            FactionManager.IsAtWarAgainstFaction(place.MapFaction, Hero.MainHero.MapFaction))
            return null;

        Town town = place.Town;
        return town.InRebelliousState || (town.Loyalty < 28f && town.Security < 45f) ? town : null;
    }

    private static ItemObject Grain => MBObjectManager.Instance?.GetObject<ItemObject>("grain");
    private static ItemRoster Supplies => MobileParty.MainParty?.ItemRoster;

    private bool ReliefCondition(MenuCallbackArgs args)
    {
        ItemObject grain = Grain;
        ItemRoster supplies = Supplies;
        if (TownInDistress() == null || grain == null || supplies == null)
            return false;

        args.optionLeaveType = GameMenuOption.LeaveType.Trade;
        MBTextManager.SetTextVariable("FC_RELIEF_GRAIN", GrainCost);
        if (supplies.GetItemNumber(grain) < GrainCost)
        {
            args.IsEnabled = false;
            args.Tooltip = new TextObject("{=fc_roads_relief_missing}The town is close to revolt. Bring grain for the relief stall.");
        }
        return true;
    }

    private void DeliverRelief()
    {
        Town town = TownInDistress();
        ItemObject grain = Grain;
        ItemRoster supplies = Supplies;
        if (town == null || grain == null || supplies == null || supplies.GetItemNumber(grain) < GrainCost)
            return;

        supplies.AddToCounts(grain, -GrainCost);
        town.Loyalty = System.Math.Min(100f, town.Loyalty + 3f);
        _nextReliefDay = (int)CampaignTime.Now.ToDays + CooldownDays;
        InformationManager.DisplayMessage(new InformationMessage(
            new TextObject("{=fc_roads_relief_done}The grain went to the residents. Town loyalty has risen by 3.").ToString()));
        GameMenu.SwitchToMenu("town");
    }
}
