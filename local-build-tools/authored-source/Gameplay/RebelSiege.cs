using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const int RecognitionReliefDays = 7;
    private string _reliefTownId;
    private Kingdom _reliefEnemy;
    private int _reliefEnds;

    private void SyncSiegeRelief(IDataStore store)
    {
        store.SyncData("fcSiegeReliefTown", ref _reliefTownId);
        store.SyncData("fcSiegeReliefEnemy", ref _reliefEnemy);
        store.SyncData("fcSiegeReliefEnds", ref _reliefEnds);
    }

    private static void InstallSiegeLimits(Harmony harmony)
    {
        var type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CampaignBehaviors.AiBehaviors.AiMilitaryBehavior");
        var suitable = type == null ? null : AccessTools.Method(type, "CheckIfSettlementIsSuitableForMilitaryAction",
            new[] { typeof(Settlement), typeof(MobileParty), typeof(Army.ArmyTypes), typeof(bool) });
        if (suitable != null)
            harmony.Patch(suitable, postfix: new HarmonyMethod(typeof(Independence), nameof(LimitSiegeTarget)));
        var assault = AccessTools.Method(typeof(BesiegerCamp), "StartingAssaultOnBesiegedSettlementIsLogical", Type.EmptyTypes);
        if (assault != null)
            harmony.Patch(assault, postfix: new HarmonyMethod(typeof(Independence), nameof(LimitSiegeAssault)));
    }

    private static void LimitSiegeTarget(Settlement __0, MobileParty __1, Army.ArmyTypes __2, ref bool __result)
    {
        if (!__result || __2 != Army.ArmyTypes.Besieger || __1?.IsMainParty != false)
            return;

        int limit = Current?.RetaliationLimit(__0, __1.MapFaction) ?? 0;
        if (limit > 0 && BeyondRetaliationLimit(limit, MarchingStrength(__1)))
            __result = false;
    }

    private static void LimitSiegeAssault(BesiegerCamp __instance, ref bool __result)
    {
        if (!__result || __instance.LeaderParty is not MobileParty leader || leader.IsMainParty)
            return;

        var siege = __instance.SiegeEvent;
        int limit = Current?.RetaliationLimit(siege.BesiegedSettlement, leader.MapFaction) ?? 0;
        if (limit > 0 && !siege.IsPlayerSiegeEvent &&
            BeyondRetaliationLimit(limit, CampStrength(leader, __instance.GetInvolvedPartiesForEventType(MapEvent.BattleTypes.Siege))))
            __result = false;
    }

    private static bool BeyondRetaliationLimit(int limit, int fighters) => limit > 0 && fighters > limit;

    private static int MarchingStrength(MobileParty party) =>
        party.Army?.TotalManCount ?? party.MemberRoster.TotalManCount;

    private static int CampStrength(MobileParty leader, System.Collections.Generic.IEnumerable<PartyBase> parties) =>
        Math.Max(MarchingStrength(leader), parties.Sum(party => party.MemberRoster.TotalManCount));

    private int RetaliationLimit(Settlement town, IFaction attacker)
    {
        if (attacker == null || town?.IsTown != true || town.OwnerClan == null)
            return 0;

        bool uprising = _rebelClan != null && town.StringId == _townId && town.OwnerClan == _rebelClan &&
            _rebelClan.Kingdom == null && attacker == _formerKingdom;
        bool relief = attacker == _reliefEnemy && town.StringId == _reliefTownId && Day < _reliefEnds &&
            town.OwnerClan.Kingdom?.StringId == "fc_free_" + town.StringId && town.OwnerClan.Kingdom.RulingClan == town.OwnerClan;
        return uprising || relief ? RebelDefense.For(Community(town))?.RetaliationLimit ?? 0 : 0;
    }

    private void CheckRetaliation(Settlement town)
    {
        if (town?.SiegeEvent is not { } siege || town.Party.MapEvent != null ||
            siege.BesiegerCamp.LeaderParty is not MobileParty leader || leader.IsMainParty ||
            leader.BesiegedSettlement != town)
            return;

        int limit = RetaliationLimit(town, leader.MapFaction);
        if (limit == 0 || leader.MapEvent != null || siege.IsPlayerSiegeEvent)
            return;

        var parties = siege.BesiegerCamp.GetInvolvedPartiesForEventType(MapEvent.BattleTypes.Siege).ToArray();
        if (parties.Any(party => party == PartyBase.MainParty || party.MapEvent != null) ||
            !BeyondRetaliationLimit(limit, CampStrength(leader, parties)))
            return;

        LiftSiegeAction.GetGameAction(leader);
        if (town.SiegeEvent == siege)
            return;
        leader.SetMoveModeHold();
        leader.Ai.RethinkAtNextHourlyTick = true;
        WarMagic.Show(new TextObject("{=fc_secession_siege_supply}The army outside {FC_TOWN} could not supply a siege of that size and lifted its camp. Smaller detachments can still attack.")
            .SetTextVariable("FC_TOWN", town.Name));
    }

    private void CheckCouncilSieges()
    {
        if (Campaign.Current.ConversationManager.IsConversationInProgress)
            return;

        if (_rebelClan != null)
            CheckRetaliation(Town);
        if (_reliefTownId != null && Day < _reliefEnds)
            CheckRetaliation(Settlement.Find(_reliefTownId));
    }

    private void BeginRecognitionRelief(Settlement town)
    {
        if ((RebelDefense.For(Community(town))?.RetaliationLimit ?? 0) <= 0)
            return;

        _reliefTownId = town.StringId;
        _reliefEnemy = _formerKingdom;
        _reliefEnds = Day + RecognitionReliefDays;
    }
}
