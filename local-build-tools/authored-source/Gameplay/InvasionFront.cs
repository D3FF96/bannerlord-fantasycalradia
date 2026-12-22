using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal sealed partial class Invasions
{
    // One front per incursion. Record the original clan before any ownership callbacks fire.
    // Only built-in save types, so older campaigns can enter the new phase on the next day.
    private Kingdom _defendingRealm;
    private List<string> _held = new List<string>(); // settlement | former clan | occupation day
    private string _objective, _columnId;
    private int _waves, _pressure, _nextWave, _marchDay;
    private const int GateRadius = 4;
    private const int RitualGoal = 100;

    private void SyncFront(IDataStore store)
    {
        store.SyncData("fcFrontRealm", ref _defendingRealm);
        store.SyncData("fcFrontFiefs", ref _held);
        store.SyncData("fcFrontTarget", ref _objective);
        store.SyncData("fcFrontColumn", ref _columnId);
        store.SyncData("fcFrontWaves", ref _waves);
        store.SyncData("fcFrontPressure", ref _pressure);
        store.SyncData("fcFrontNext", ref _nextWave);
        store.SyncData("fcFrontMarch", ref _marchDay);
        _held ??= new List<string>();
    }

    private void ClearFront()
    {
        _sealBattle = null;
        _brokenSeals = 0;
        _held.Clear();
        _defendingRealm = null;
        _columnId = _objective = null;
        _pressure = _waves = _nextWave = _marchDay = 0;
    }

    private Settlement Objective => _objective == null ? null : Settlement.Find(_objective);
    private static Settlement Holding(string row) => Settlement.Find(row.Split('|')[0]);
    private bool Ours(Settlement site) => _eventClan != null && site?.OwnerClan == _eventClan;
    private static bool InUse(Settlement site) => site == null || site == Settlement.CurrentSettlement ||
        site.Party == PlayerEncounter.EncounteredParty || site.Party.MapEvent != null ||
        site.IsUnderSiege || site.Parties.Any(p => p.IsMainParty || p.MapEvent != null);

    private bool CanMarch(Settlement s) =>
        _defendingRealm != null && _defendingRealm.Fiefs.Count > 1 &&
        s?.IsFortification == true && s.IsActive && s.Town != null && !s.Town.IsOwnerUnassigned &&
        s.OwnerClan?.Kingdom == _defendingRealm && s.OwnerClan?.Leader?.IsAlive == true &&
        s.OwnerClan != _eventClan && !s.OwnerClan.IsRebelClan && s.GatePosition.IsValid() &&
        !InUse(s) && !s.IsSettlementBusy(this) &&
        s.BoundVillages.All(v => !v.Settlement.IsUnderRaid && !InUse(v.Settlement));

    internal static int Advance(int kind, int healthy, int garrison, int militia, int lords)
    {
        if (healthy < 18 || lords > 0) return 0;
        // Fortified places resist fire. Living militia slow the dead more than the Legion.
        int resistance = kind == Ash ? garrison * 2 + militia : garrison + militia * 2;
        return Math.Max(0, Math.Min(38, 22 + healthy / 4 - resistance / 29));
    }

    internal static int BlightStage(int days) => days < 0 ? 0 : days < 3 ? 1 : days < 6 ? 2 : 3;

    private int Severity(Settlement s)
    {
        if (_held == null || _held.Count == 0 || _cleared || Day >= _endDay) return 0;
        if (s?.IsVillage == true) s = s.Village.Bound;
        if (!Ours(s)) return 0;
        foreach (var row in _held)
            if (row.StartsWith(s.StringId + "|", StringComparison.Ordinal))
                return BlightStage(Math.Max(0, Day - int.Parse(row.Split('|')[2])));
        return 0;
    }

    internal static int StreetStage(Settlement s) => Current?.Severity(s) ?? 0;

    internal static int Blight(Settlement s)
    {
        var current = Current;
        return current != null && current.Severity(s) > 0 ? current._kind : 0;
    }

    private void DirtyFief(Settlement s)
    {
        if (s == null) return;
        s.Party.SetVisualAsDirty();
        foreach (var village in s.BoundVillages) village.Settlement.Party.SetVisualAsDirty();
    }

    private void FrontNews(Settlement s, string phase, string message)
    {
        var news = new TextObject(message).SetTextVariable("FC_FIEF", s.Name);
        Announce(news);
        InvasionRemembering.Report(this, phase + "_" + _waves + "_" + s.StringId, 72, news, place: s);
    }

    private void SendColumn(Settlement site)
    {
        if (_defendingRealm == null || _defendingRealm.IsEliminated || _waves >= 2 ||
            Day < _nextWave || _endDay - Day < 5 || site.Party.MapEvent != null || InUse(site)) return;
        var target = _held.Count == 0 ? null : Settlement.Find(_patronTownId);
        if (!CanMarch(target) || target.GetPosition2D.DistanceSquared(site.GetPosition2D) > 95 * 95)
            target = Settlement.All.Where(s => s.IsFortification &&
                      s.GetPosition2D.DistanceSquared(site.GetPosition2D) <= 95 * 95 && CanMarch(s))
                .OrderBy(s => s.GetPosition2D.DistanceSquared(site.GetPosition2D) + (s.IsTown ? 625 : 0))
                .FirstOrDefault();
        if (target == null) return;
        var troops = FindRoster(_kind == Ash ? AshRoster : DeadRoster);
        if (troops == null) return;
        var created = new List<MobileParty>();
        try
        {
            var column = CreateParty(site, _eventClan, "ritual_" + (_waves + 1), created);
            foreach (var t in troops)
                column.MemberRoster.AddToCounts(t.Troop, t.Count * (_kind == Ash ? 4 : 3));
            column.Party.SetCustomName(new TextObject(_kind == Ash
                ? "{=fc_invasion_fire_column}Ash Legion • Cinder Procession"
                : "{=fc_invasion_bone_column}Grave Host • Funeral Procession"));
            var food = MBObjectManager.Instance.GetObject<ItemObject>("grain");
            if (food != null) column.ItemRoster.AddToCounts(food, 110);
            column.InitializePartyTrade(500);
            column.Ai.SetDoNotMakeNewDecisions(true);
            column.SetMoveGoToPoint(target.GatePosition, MobileParty.NavigationType.Default);
            _columnId = column.StringId;
            _objective = target.StringId;
            _pressure = 0;
            _waves++;
            _marchDay = Day;
        }
        catch
        {
            foreach (var p in created) if (p.IsActive && p.MapEvent == null) Remove(p);
            throw;
        }
        FrontNews(target, "march", "{=fc_invasion_march}A ritual procession is marching on {FC_FIEF}. Intercept it, station a lord inside or destroy the source before the gates fall.");
    }

    private void StopColumn(MobileParty column, Settlement target, bool won)
    {
        _columnId = _objective = null;
        _nextWave = Day + 3;
        _pressure = 0;
        if (column?.IsActive == true && column.ActualClan == _eventClan && column.MapEvent == null)
        {
            column.Ai.SetDoNotMakeNewDecisions(false);
            column.SetMovePatrolAroundSettlement(won ? target : Settlement.Find(_siteId),
                MobileParty.NavigationType.Default, isTargetingPort: false);
        }
        if (!won && target != null)
            FrontNews(target, "repelled", "{=fc_invasion_repelled}The ritual against {FC_FIEF} has failed. The defenders still hold the gates.");
    }

    private void AdvanceFront(Settlement site)
    {
        if (!IsHost(_eventClan, _kind) || site == null || _commander?.IsAlive != true ||
            _commander.Clan != _eventClan || _commander.IsPrisoner) return;
        _defendingRealm ??= Settlement.Find(_patronTownId)?.OwnerClan?.Kingdom;
        if (_nextWave == 0) _nextWave = Math.Max(Day, _endDay - DurationDays + 2);
        ResolveHoldings(false);
        if (_objective == null) { SendColumn(site); return; }
        var target = Objective;
        var column = MobileParty.All.FirstOrDefault(p => p.StringId == _columnId && p.IsActive);
        if (column != null && (column.MapEvent != null || PlayerEncounter.EncounteredParty == column.Party)) return;
        if (target == null || column == null || column.ActualClan != _eventClan || column.IsCurrentlyAtSea ||
            target.OwnerClan?.Kingdom != _defendingRealm || Ours(target) || Day - _marchDay > 10 ||
            column.MemberRoster.TotalHealthyCount < 18)
        {
            StopColumn(column, target, Ours(target));
            return;
        }
        if (column.Position.DistanceSquared(target.GatePosition) > GateRadius * GateRadius)
        {
            column.SetMoveGoToPoint(target.GatePosition, MobileParty.NavigationType.Default);
            return;
        }
        column.SetMoveModeHold();
        if (!CanMarch(target)) return;
        int progress = Advance(_kind, column.MemberRoster.TotalHealthyCount,
            target.Town.GarrisonParty?.MemberRoster.TotalHealthyCount ?? 0, (int)target.Militia,
            target.Parties.Count(p => p.IsLordParty && p.ActualClan != _eventClan));
        if (progress == 0) return;
        _pressure = Math.Min(RitualGoal, _pressure + progress);
        if (_pressure < RitualGoal) return;
        if (!FactionManager.IsAtWarAgainstFaction(_eventClan, target.MapFaction)) return;
        string row = target.StringId + "|" + target.OwnerClan.StringId + "|" + Day;
        _held.Add(row);
        try { ChangeOwnerOfSettlementAction.ApplyByDefault(_commander, target); }
        finally
        {
            if (!Ours(target)) _held.Remove(row);
            else { DirtyFief(target); StopColumn(column, target, true); }
        }
        if (Ours(target))
            FrontNews(target, "occupied", _kind == Ash
                ? "{=fc_invasion_fire_take}The Ash Legion has taken {FC_FIEF}. Ash blights the surrounding villages. Retake the walls or seal the breach."
                : "{=fc_invasion_dead_take}The Grave Host has taken {FC_FIEF}. The death knell spreads fear through the villages. Retake the walls or silence the beacon.");
    }

    // 0 = forget a recaptured holding, 1 = wait, 2 = hand back.
    internal static int Disposition(bool stillOurs, bool ending, bool unsafeToTransfer) =>
        !stillOurs ? 0 : ending && !unsafeToTransfer ? 2 : 1;

    private bool ResolveHoldings(bool ending)
    {
        for (int i = _held.Count - 1; i >= 0; i--)
        {
            string row = _held[i];
            var s = Holding(row);
            bool ours = Ours(s);
            int action = Disposition(ours, ending, ours && ending &&
                (InUse(s) || s.BoundVillages.Any(v => InUse(v.Settlement) || v.Settlement.IsUnderRaid)));
            if (action == 1) continue;
            if (action == 2)
            {
                string oldId = row.Split('|')[1];
                var clan = Clan.All.FirstOrDefault(c => c.StringId == oldId && !c.IsEliminated && c.Leader?.IsAlive == true);
                if (clan == null && _defendingRealm?.IsEliminated == false) clan = _defendingRealm.RulingClan;
                if (clan == null)
                    clan = Settlement.All.Where(t => t.IsTown && t.OwnerClan != _eventClan &&
                        t.OwnerClan?.Kingdom?.IsEliminated == false && t.OwnerClan.Leader?.IsAlive == true)
                        .OrderBy(t => t.GetPosition2D.DistanceSquared(s.GetPosition2D)).FirstOrDefault()?.OwnerClan;
                if (clan == null || clan == _eventClan || clan.Leader?.IsAlive != true) continue;
                try { ChangeOwnerOfSettlementAction.ApplyByDefault(clan.Leader, s); }
                catch (Exception ex) { TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Fief restoration: " + ex); }
                if (Ours(s)) continue;
            }
            _held.RemoveAt(i);
            DirtyFief(s);
            if (s != null) FrontNews(s, "free", "{=fc_invasion_liberated}The curse on {FC_FIEF} and its villages has lifted. Recovery can begin.");
        }
        return _held.Count == 0;
    }

    private string FrontStatus()
    {
        string names = string.Join(", ", _held.Select(Holding).Where(Ours).Select(s => s.Name + " [" + Severity(s) + "/3]"));
        return new TextObject("{=fc_invasion_front_report}Ritual target – {FC_TARGET}. Progress – {FC_PROGRESS}%. Cursed fiefs and severity – {FC_CURSED}.")
            .SetTextVariable("FC_TARGET", Objective?.Name ?? new TextObject("—"))
            .SetTextVariable("FC_PROGRESS", Math.Min(RitualGoal, _pressure))
            .SetTextVariable("FC_CURSED", names.Length == 0 ? "—" : names).ToString();
    }

    // Work on daily changes and their tooltip counterparts. Never overwrite the base values.
    internal static float CurseDelta(int kind, int stage, string stat)
    {
        if (stage < 1 || stage > 3 || (kind != Ash && kind != Dead)) return 0;
        switch (stat)
        {
            case "ProsperityChange": return (kind == Ash ? -2f : -.8f) * stage;
            case "SecurityChange": return (kind == Ash ? -.35f : -.9f) * stage;
            case "HearthChange": return (kind == Ash ? -.3f : -.2f) * stage;
            default: return 0;
        }
    }

    internal static void InstallBlight(Harmony harmony)
    {
        foreach (var stat in new[] { "ProsperityChange", "SecurityChange", "HearthChange" })
        {
            var type = stat == "HearthChange" ? typeof(Village) : typeof(Town);
            var daily = AccessTools.PropertyGetter(type, stat);
            var tooltip = AccessTools.PropertyGetter(type, stat + "Explanation");
            if (daily == null || tooltip == null) continue;
            harmony.Patch(daily, postfix: new HarmonyMethod(typeof(Invasions), nameof(DailyCurse)));
            harmony.Patch(tooltip, postfix: new HarmonyMethod(typeof(Invasions), nameof(CurseExplanation)));
        }
    }

    private static float Penalty(object instance, string stat, out int kind)
    {
        kind = 0;
        var active = Current;
        if (active?._held == null || active._held.Count == 0) return 0;
        kind = active._kind;
        var s = (instance as SettlementComponent)?.Settlement;
        int stage = active.Severity(s);
        if (stage == 0) return 0;
        return CurseDelta(kind, stage, stat.Substring(4).Replace("Explanation", ""));
    }

    private static void DailyCurse(object __instance, System.Reflection.MethodBase __originalMethod, ref float __result)
    {
        __result += Penalty(__instance, __originalMethod.Name, out _);
    }

    private static void CurseExplanation(object __instance, System.Reflection.MethodBase __originalMethod, ref ExplainedNumber __result)
    {
        float change = Penalty(__instance, __originalMethod.Name, out int kind);
        if (change != 0)
            __result.Add(change, new TextObject(kind == Ash ? "{=fc_invasion_ash_blight}Ashfall" : "{=fc_invasion_grave_blight}Death knell"));
    }
}
