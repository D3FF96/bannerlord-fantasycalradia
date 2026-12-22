using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal sealed partial class Invasions
{
    // Independent clans are map factions. Never flag them as ordinary bandit factions:
    // that would let native bandit generation create parties outside an incursion.
    private Clan _eventClan;
    private List<string> _conflicts = new List<string>();
    private bool _needsMigration;

    private static bool IsHost(Clan clan, int kind) =>
        (kind == Ash || kind == Dead) && clan != null && !clan.IsEliminated &&
        clan.Kingdom == null && clan != Clan.PlayerClan && clan.StringId == CommanderClanId(kind);

    private void ResumeHost()
    {
        if (_siteId == null || _cleared || Day >= _endDay) return;
        try
        {
            if (_eventClan == null) _eventClan = _commander?.Clan;
            if (!IsHost(_eventClan, _kind)) return;
            _needsMigration = false;
            string prefix = CurrentPrefix;
            foreach (var party in MobileParty.All)
            {
                if (!party.IsActive || !party.StringId.StartsWith(prefix, StringComparison.Ordinal) ||
                    party.ActualClan == _eventClan || party.ActualClan?.IsBanditFaction != true) continue;
                if (party.MapEvent != null) { _needsMigration = true; continue; }
                party.ActualClan = _eventClan;
                party.Party.SetVisualAsDirty();
            }
            EngageNeighbours();
            Settlement.Find(_siteId)?.Party.SetVisualAsDirty();
        }
        catch (Exception ex) { TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Host restore: " + ex); }
    }

    private void EngageNeighbours()
    {
        if (!IsHost(_eventClan, _kind)) return;
        IFaction player = Clan.PlayerClan?.MapFaction;
        IFaction local = _defendingRealm?.IsEliminated == false ? _defendingRealm :
            (_patronTownId == null ? null : Settlement.Find(_patronTownId)?.MapFaction);
        ReleaseOldStances(Key(player), Key(local));
        Engage(player);
        if (local != player) Engage(local);
    }

    private static string Key(IFaction faction) => faction == null ? null :
        (faction is Kingdom ? "k/" : "c/") + faction.StringId;

    private void Engage(IFaction other)
    {
        if (other == null || other == _eventClan || other.IsEliminated ||
            !FactionManager.IsNeutralWithFaction(_eventClan, other)) return;
        string key = Key(other);
        if (!_conflicts.Contains(key)) _conflicts.Add(key);
        FactionManager.DeclareWar(_eventClan, other);
    }

    // If a player changes allegiance, keep their old enemy only if it still rules the target town.
    internal static bool RetainConflict(string key, string player, string local) =>
        key != null && (key == player || key == local);

    private void ReleaseOldStances(string player, string local)
    {
        for (int i = _conflicts.Count - 1; i >= 0; i--)
        {
            string key = _conflicts[i];
            if (RetainConflict(key, player, local)) continue;
            if (!IsHost(_eventClan, _kind)) break;
            string id = key.Substring(2);
            IFaction other = key.StartsWith("k/", StringComparison.Ordinal)
                ? (IFaction)Kingdom.All.FirstOrDefault(k => k.StringId == id)
                : Clan.All.FirstOrDefault(c => c.StringId == id);
            if (other != null && !other.IsEliminated &&
                FactionManager.IsAtWarAgainstFaction(_eventClan, other))
                FactionManager.SetNeutral(_eventClan, other);
            _conflicts.RemoveAt(i);
        }
    }

    private void DisbandHost()
    {
        ReleaseOldStances(null, null);
        _conflicts.Clear();
        _eventClan = null;
        _needsMigration = false;
    }

    internal static int MarkerKind(Settlement site)
    {
        if (site?.IsHideout != true) return Blight(site);
        var active = Current;
        return active != null && !active._cleared && active._siteId == site.StringId ? active._kind : 0;
    }

    private MapEvent _sealBattle;
    private int _brokenSeals;

    internal static void BreakSeal(int kind)
    {
        if (BattleKind() != kind) return;
        var active = Current;
        if (active._sealBattle != MapEvent.PlayerMapEvent)
        {
            active._sealBattle = MapEvent.PlayerMapEvent;
            active._brokenSeals = 0;
        }
        active._brokenSeals = Math.Min(2, active._brokenSeals + 1);
    }

    internal static int BattleKind()
    {
        var active = Current;
        if (active == null || active._cleared || active._armyId == null) return 0;
        var battle = MapEvent.PlayerMapEvent;
        if (battle?.IsFieldBattle != true || battle.IsNavalMapEvent || battle.PlayerSide == BattleSideEnum.None) return 0;
        var enemies = battle.PlayerSide == BattleSideEnum.Attacker ? battle.DefenderSide : battle.AttackerSide;
        return enemies.Parties.Any(p => p.Party?.MobileParty?.StringId == active._armyId) ? active._kind : 0;
    }
}
