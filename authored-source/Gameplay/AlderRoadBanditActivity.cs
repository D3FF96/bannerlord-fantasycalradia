using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class AlderRoadBanditActivity : CampaignBehaviorBase
{
    private const float RoadRadiusSquared = 32 * 32;
    private const float PlayerRadiusSquared = 55 * 55;
    private const float AvoidPlayerRadiusSquared = 5 * 5;
    private const int MinimumCampaignDays = 4;
    private const int RetryDays = 7;
    private const int SuccessCooldownDays = 14;
    private const int WeeklyChance = 35;
    private int _nextAttemptDay = -1;

    public override void RegisterEvents() =>
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, TryIncreaseBanditActivity);

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcRoadsBanditsNextAttemptDay", ref _nextAttemptDay);

    private void TryIncreaseBanditActivity()
    {
        int day = (int)CampaignTime.Now.ToDays;
        if (day < _nextAttemptDay ||
            Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow < MinimumCampaignDays)
            return;

        MobileParty player = MobileParty.MainParty;
        if (player == null || !player.IsActive || Hero.MainHero == null || Hero.MainHero.IsPrisoner ||
            player.IsCurrentlyAtSea || player.MapEvent != null)
            return;

        Settlement glanys = Settlement.Find(District.Glanys);
        Settlement ardCaelin = Settlement.Find(District.ArdCaelin);
        Settlement hub = ClosestHub(player.GetPosition2D, glanys, ardCaelin);
        if (hub == null || hub.IsUnderSiege || hub.GetPosition2D.DistanceSquared(player.GetPosition2D) > PlayerRadiusSquared)
            return;

        CharacterObject reinforcement = District.FindTroop("fc_battania_elf_road_bandit_1");
        if (reinforcement == null)
            return;

        Vec2 playerPosition = player.GetPosition2D;
        Vec2 hubPosition = hub.GetPosition2D;
        MobileParty[] candidates = MobileParty.All.Where(party => IsCandidate(party, playerPosition, hubPosition))
            .OrderBy(party => hubPosition.DistanceSquared(party.GetPosition2D))
            .Take(2).ToArray();
        if (candidates.Length == 0)
            return;

        _nextAttemptDay = day + RetryDays;
        if (MBRandom.RandomInt(100) >= WeeklyChance)
            return;

        foreach (MobileParty party in candidates)
            party.MemberRoster.AddToCounts(reinforcement, MBRandom.RandomInt(3, 5));
        _nextAttemptDay = day + SuccessCooldownDays;

        var notice = new TextObject("{=fc_roads_bandit_surge}Road watch reports: bandit companies have grown near {FC_ROADS_TOWN}.");
        notice.SetTextVariable("FC_ROADS_TOWN", hub.Name);
        InformationManager.DisplayMessage(new InformationMessage(notice.ToString()));
    }

    private static Settlement ClosestHub(Vec2 player, Settlement glanys, Settlement ardCaelin)
    {
        if (glanys == null || ardCaelin == null)
            return glanys ?? ardCaelin;
        return glanys.GetPosition2D.DistanceSquared(player) <= ardCaelin.GetPosition2D.DistanceSquared(player)
            ? glanys
            : ardCaelin;
    }

    private static bool IsCandidate(MobileParty party, Vec2 player, Vec2 hub)
    {
        string culture = party.MapFaction?.Culture?.StringId;
        return party.IsActive && party.IsBandit && !Invasions.IsInvasionParty(party) &&
               !party.IsBanditBossParty && !party.IsCurrentlyAtSea &&
               party.MapEvent == null && party.CurrentSettlement == null &&
               (culture == "looters" || culture == "forest_bandits" || culture == "fc_battania_briar_gang") &&
               party.MemberRoster.TotalRegulars >= 3 && party.MemberRoster.TotalRegulars <= 24 &&
               hub.DistanceSquared(party.GetPosition2D) <= RoadRadiusSquared &&
               player.DistanceSquared(party.GetPosition2D) >= AvoidPlayerRadiusSquared;
    }
}
