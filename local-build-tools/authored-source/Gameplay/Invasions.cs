using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal sealed partial class Invasions : CampaignBehaviorBase
{
    private const int EarliestDay = 7;
    private const int RetryDays = 7;
    private const int ChancePercent = 45;
    private const int DurationDays = 20;
    private const int ReinforcementDay = 8;
    private const int ReinforcementBounty = 3000;
    private const int FirstRecoveryDays = 10;
    private const int RecoveryDays = 22;
    private const int ScheduleVersion = 3;
    private const int Ash = 1;
    private const int Dead = 2;
    private const string PartyPrefix = "fc_incursion_";
    private const int AshBounty = 12000;
    private const int DeadBounty = 10000;
    private const string ReportMenu = "fc_invasion_scout_report";

    private static readonly (string Id, int Count)[] AshRoster =
    {
        ("fc_invasion_ash_thrall", 4), ("fc_invasion_ash_pike", 3), ("fc_invasion_ash_archer", 2),
        ("fc_invasion_ash_guard", 2), ("fc_invasion_ash_cleaver", 1), ("fc_invasion_ash_sentry", 1),
        ("fc_invasion_ash_warder", 1), ("fc_invasion_ash_executioner", 1), ("fc_invasion_ash_marksman", 1),
        ("fc_invasion_ash_acolyte", 2),
        ("fc_invasion_ash_marshal", 1)
    };

    private static readonly (string Id, int Count)[] DeadRoster =
    {
        ("fc_invasion_dead_husk", 5), ("fc_invasion_dead_pike", 4), ("fc_invasion_dead_archer", 3),
        ("fc_invasion_dead_blade", 3), ("fc_invasion_dead_shield", 2), ("fc_invasion_dead_marksman", 2),
        ("fc_invasion_dead_reaver", 2), ("fc_invasion_dead_ward", 1), ("fc_invasion_dead_watcher", 1),
        ("fc_invasion_dead_headsman", 1), ("fc_invasion_dead_scribe", 2), ("fc_invasion_dead_seneschal", 1)
    };

    private string _siteId;
    private int _kind;
    private int _previousKind;
    private int _sequence;
    private int _endDay;
    private int _nextAttempt;
    private bool _cleared;
    private bool _siteWasVisible;
    private int _scheduleVersion;
    private int _seenKinds;
    private int _missedRolls;
    private string _lastSiteId;
    private string _lastStartIssue;
    private string _armyId;
    private Hero _commander;
    private int _defectedKinds;
    private int _safeConductKinds;
    private string _patronTownId;
    private bool _reinforced;

    private MobileParty Army => _armyId == null ? null : MobileParty.All.FirstOrDefault(party => party.StringId == _armyId);
    private int Bounty => (_kind == Ash ? AshBounty : DeadBounty) + (_reinforced ? ReinforcementBounty : 0);

    private static int Day => (int)CampaignTime.Now.ToDays;
    private static int AgeDays => (int)Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow;
    // Town and village economy getters run frequently. Do not scan all campaign behaviours per getter.
    private static readonly ConditionalWeakTable<Campaign, Invasions> Instances =
        new ConditionalWeakTable<Campaign, Invasions>();
    private static Invasions Current
    {
        get
        {
            var campaign = Campaign.Current;
            if (campaign == null || campaign.CampaignBehaviorManager == null) return null;
            return Instances.TryGetValue(campaign, out var value) ? value : null;
        }
    }
    internal static bool IsInvasionParty(MobileParty party) =>
        party?.StringId.StartsWith(PartyPrefix, StringComparison.Ordinal) == true;

    public override void RegisterEvents()
    {
        if (Campaign.Current != null)
        {
            Instances.Remove(Campaign.Current);
            Instances.Add(Campaign.Current, this);
        }
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Tick);
        CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, (clan, oldRealm, newRealm, detail, notify) =>
        {
            if (_siteId != null && !_cleared && clan == Clan.PlayerClan && Day < _endDay)
                EngageNeighbours();
        });
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterInvasionMenus);
        CampaignEvents.OnHideoutBattleCompletedEvent.AddNonSerializedListener(this, OnBattleCompleted);
        CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnFieldBattleCompleted);
        CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnFieldBattleCompleted);
        CampaignEvents.IsSettlementBusyEvent.AddNonSerializedListener(this, MarkSiteBusy);
    }

    public override void SyncData(IDataStore dataStore)
    {
        SyncFront(dataStore);
        dataStore.SyncData("fcInvasionFaction", ref _eventClan);
        dataStore.SyncData("fcInvasionWars", ref _conflicts);
        _conflicts ??= new List<string>();
        dataStore.SyncData("fcInvasionsSite", ref _siteId);
        dataStore.SyncData("fcInvasionsKind", ref _kind);
        dataStore.SyncData("fcInvasionsPreviousKind", ref _previousKind);
        dataStore.SyncData("fcInvasionsSequence", ref _sequence);
        dataStore.SyncData("fcInvasionsEnd", ref _endDay);
        dataStore.SyncData("fcInvasionsNext", ref _nextAttempt);
        dataStore.SyncData("fcInvasionsCleared", ref _cleared);
        dataStore.SyncData("fcInvasionsSiteWasVisible", ref _siteWasVisible);
        dataStore.SyncData("fcInvasionsScheduleVersion", ref _scheduleVersion);
        dataStore.SyncData("fcInvasionsSeenKinds", ref _seenKinds);
        dataStore.SyncData("fcInvasionsMissedRolls", ref _missedRolls);
        dataStore.SyncData("fcInvasionsLastSite", ref _lastSiteId);
        dataStore.SyncData("fcInvasionArmy", ref _armyId);
        dataStore.SyncData("fcInvasionCommander", ref _commander);
        dataStore.SyncData("fcInvasionDefectedKinds", ref _defectedKinds);
        dataStore.SyncData("fcInvasionSafeConductKinds", ref _safeConductKinds);
        dataStore.SyncData("fcInvasionPatronTown", ref _patronTownId);
        dataStore.SyncData("fcInvasionReinforced", ref _reinforced);
    }

    private void Tick()
    {
        if (_scheduleVersion < ScheduleVersion)
        {
            _seenKinds |= _previousKind;
            if (_siteId == null && _seenKinds == 0)
                _nextAttempt = 0;
            _scheduleVersion = ScheduleVersion;
        }

        if (_siteId != null)
        {
            Settlement site = Settlement.Find(_siteId);
            MobileParty army = Army;
            bool lostHost = _armyId == null ? site?.Hideout?.IsInfested != true : site == null || army?.IsActive != true;
            if (_cleared || Day >= _endDay || lostHost)
                TryEnd(site);
            else
            {
                if (_needsMigration) ResumeHost();
                else EngageNeighbours();
                if (army?.MapEvent == null && _patronTownId != null)
                {
                    try { AdvanceFront(site); }
                    catch (Exception ex) { TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion front: " + ex); }
                }
                if (!_reinforced && Day >= _endDay - DurationDays + ReinforcementDay)
                    ReinforceArmy(site, army);
            }
            return;
        }

        if (Day < _nextAttempt || AgeDays < EarliestDay || !CanStart())
            return;

        if (!ShouldAttempt(_seenKinds, _missedRolls, MBRandom.RandomInt(100)))
        {
            _missedRolls++;
            _nextAttempt = Day + RetryDays;
            return;
        }

        int kind = _previousKind == Dead ? Ash : Dead;
        _nextAttempt = Day + 1;
        if (!TryStart(kind, nearPlayer: _seenKinds == 0) && kind == Dead && FindRoster(DeadRoster) == null)
            TryStart(Ash, nearPlayer: _seenKinds == 0);
    }

    internal static bool ShouldAttempt(int seenKinds, int missedRolls, int roll) =>
        seenKinds != (Ash | Dead) || missedRolls >= 2 || roll < ChancePercent;

    private static bool CanStart()
    {
        MobileParty player = MobileParty.MainParty;
        return player != null && player.IsActive && !player.IsCurrentlyAtSea && player.MapEvent == null &&
               Hero.MainHero != null && !Hero.MainHero.IsPrisoner;
    }

    private void MarkSiteBusy(Settlement site, object asker, ref int priority)
    {
        if (asker != this && _siteId != null && site?.StringId == _siteId)
            priority = Math.Max(priority, 100);
    }

    private static (CharacterObject Troop, int Count)[] FindRoster((string Id, int Count)[] source)
    {
        var roster = source.Select(troop => (Troop: District.FindTroop(troop.Id), troop.Count)).ToArray();
        return roster.Any(entry => entry.Troop == null) ? null : roster;
    }

    private (Settlement Site, Settlement Town)[] FindSites()
    {
        var hostClans = Clan.BanditFactions.Where(clan => clan.Culture != null && !clan.HasNavalNavigationCapability)
            .GroupBy(clan => clan.Culture).ToDictionary(group => group.Key, group => group.First());
        var playerPosition = MobileParty.MainParty.GetPosition2D;
        var towns = Settlement.All.Where(town => town.IsTown && !town.IsUnderSiege &&
            town.OwnerClan?.Kingdom?.IsEliminated == false && town.OwnerClan.Kingdom.Fiefs.Count > 1).ToArray();
        if (towns.Length == 0) towns = Settlement.All.Where(town => town.IsTown && !town.IsUnderSiege).ToArray();
        return Hideout.All.Select(hideout => hideout.Settlement)
            .Where(site => site.StringId.StartsWith("hideout_", StringComparison.Ordinal) &&
                site.StringId != "hideout_forest_18" && site.Party.MapEvent == null &&
                TextObject.IsNullOrEmpty(site.Party.CustomName) && !site.IsSettlementBusy(this) &&
                !site.Parties.Any(party => !party.IsBanditBossParty) && !site.Hideout.IsInfested && site.GatePosition.IsValid() &&
                site != Settlement.CurrentSettlement && site.Party != PlayerEncounter.EncounteredParty &&
                hostClans.ContainsKey(site.Culture) && site.GetPosition2D.DistanceSquared(playerPosition) > 10 * 10)
            .Select(site => (Site: site, Town: towns
                .OrderBy(town => town.GetPosition2D.DistanceSquared(site.GetPosition2D)).FirstOrDefault()))
            .Where(pair => pair.Town != null)
            .OrderBy(pair => pair.Site.StringId == _lastSiteId)
            .ThenBy(pair => pair.Site.GetPosition2D.DistanceSquared(playerPosition))
            .ToArray();
    }

    private bool StartIssue(string issue)
    {
        if (_lastStartIssue != issue)
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion postponed: " + issue);
        _lastStartIssue = issue;
        return false;
    }

    private bool TryStart(int kind, bool nearPlayer)
    {
        if (_siteId != null || !CanStart())
            return false;
        var roster = FindRoster(kind == Ash ? AshRoster : DeadRoster);
        if (roster == null)
            return StartIssue(kind == Dead ? "undead roster unavailable" : "demon roster unavailable");

        var candidates = FindSites();
        if (candidates.Length == 0)
            return StartIssue("no empty land hideout with a usable gate");

        var target = candidates[nearPlayer ? 0 : MBRandom.RandomInt(Math.Min(5, candidates.Length))];
        Settlement selected = target.Site;
        int defenders = Math.Max(2, Campaign.Current.Models.BanditDensityModel.NumberOfMinimumBanditPartiesInAHideoutToInfestIt);
        if (defenders > 8)
            return StartIssue("the active bandit model needs more than eight defenders");

        ClearFront();
        _defendingRealm = target.Town.OwnerClan?.Kingdom;
        _sequence++;
        _siteId = selected.StringId;
        _patronTownId = target.Town.StringId;
        _siteWasVisible = selected.IsVisible;
        _kind = kind;
        _endDay = Day + DurationDays;
        _reinforced = false;
        var spawned = new List<MobileParty>();
        try
        {
            _commander = EnsureCommander(kind, target.Town);
            Clan host = _commander?.Clan;
            if (!IsHost(host, kind))
                throw new InvalidOperationException("Independent invasion faction unavailable.");
            _eventClan = host;
            selected.Party.SetCustomName(SiteName(kind));
            selected.Hideout.ResetNextPossibleAttackTime();
            for (int i = 0; i < defenders; i++)
            {
                MobileParty guard = CreateParty(selected, host, "guard_" + i, spawned);
                foreach (var entry in roster.Take(roster.Length - 1))
                    guard.MemberRoster.AddToCounts(entry.Troop, Math.Max(1, (entry.Count + defenders - 1) / defenders));
                EnterSettlementAction.ApplyForParty(guard, selected);
                guard.SetMoveModeHold();
                guard.Ai.DisableAi();
            }

            MobileParty army = CreateParty(selected, host, "army", spawned);
            _armyId = army.StringId;
            AddHeroToPartyAction.Apply(_commander, army, showNotification: false);
            int scale = Math.Min(5, 2 + AgeDays / 70);
            foreach (var entry in roster)
                army.MemberRoster.AddToCounts(entry.Troop, entry.Count * scale);
            CharacterObject mage = District.FindTroop(kind == Ash ? "fc_invasion_ash_hexer" : "fc_invasion_dead_bone_reader");
            army.MemberRoster.AddToCounts(mage, AgeDays < 100 ? 1 : 2);
            army.SetMoveModeHold();
            army.Ai.DisableAi();

            int patrolCount = Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow >= 90 ? 2 : 1;
            for (int i = 0; i < patrolCount; i++)
            {
                MobileParty patrol = CreateParty(selected, host, "patrol_" + i, spawned);
                foreach (var entry in roster.Take(roster.Length - 1))
                    patrol.MemberRoster.AddToCounts(entry.Troop, entry.Count + 1);
                patrol.Aggressiveness = 0.8f;
                patrol.InitializePartyTrade(5 * patrol.MemberRoster.TotalManCount);
                ItemObject grain = MBObjectManager.Instance.GetObject<ItemObject>("grain");
                if (grain != null)
                    patrol.ItemRoster.AddToCounts(grain, Math.Max(5, patrol.MemberRoster.TotalManCount / 3));
                patrol.SetMovePatrolAroundSettlement(selected, MobileParty.NavigationType.Default, isTargetingPort: false);
            }
            EngageNeighbours();
            selected.IsVisible = true;
            selected.Party.SetVisualAsDirty();
        }
        catch (Exception exception)
        {
            foreach (MobileParty party in spawned.Where(party => party.IsActive))
                Remove(party);
            ClearFront();
            DisbandHost();
            RestoreSite(selected);
            _siteId = null;
            _patronTownId = null;
            _armyId = null;
            _commander = null;
            _kind = 0;
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion setup failed: " + exception);
            return false;
        }

        _previousKind = kind;
        _seenKinds |= kind;
        _missedRolls = 0;
        _lastSiteId = selected.StringId;
        _lastStartIssue = null;
        TaleWorlds.Library.Debug.Print($"[Fantasy Calradia] Invasion started on day {AgeDays}: {_siteId}, kind {kind}.");
        var notice = new TextObject(kind == Ash
            ? "{=fc_invasion_ash_start}Scouts near {FC_TOWN} have spotted an Ash Legion breach. Its warbands are on the move."
            : "{=fc_invasion_dead_start}The dead are rising near {FC_TOWN}. A grave beacon is sending warbands into the countryside.");
        notice.SetTextVariable("FC_TOWN", target.Town.Name);
        Announce(notice);
        InvasionRemembering.Report(this, "started", 75, notice);
        return true;
    }

    private MobileParty CreateParty(Settlement site, Clan host, string role, ICollection<MobileParty> spawned, bool isBoss = false)
    {
        MobileParty party = BanditPartyComponent.CreateBanditParty(CurrentPrefix + role, host, site.Hideout, isBoss, null, site.GatePosition);
        spawned.Add(party);
        party.Party.SetCustomName(new TextObject(_kind == Ash
            ? "{=fc_invasion_ash_party}Ash Legion Warband"
            : "{=fc_invasion_dead_party}Grave Host Warband"));
        return party;
    }

    private string CurrentPrefix => PartyPrefix + _sequence + "_";

    private static TextObject SiteName(int kind) => new TextObject(kind == Ash
        ? "{=fc_invasion_ash_site}Ash Legion Breach"
        : "{=fc_invasion_dead_site}Grave Beacon");

    private void ReinforceArmy(Settlement site, MobileParty army)
    {
        if (site == null || army == null || army.MapEvent != null || site.Party.MapEvent != null ||
            site == Settlement.CurrentSettlement || PlayerEncounter.EncounteredParty == army.Party)
            return;

        var recruits = _kind == Ash
            ? new[] { ("fc_invasion_ash_pike", 6), ("fc_invasion_ash_warder", 4), ("fc_invasion_ash_hexer", 1) }
            : new[] { ("fc_invasion_dead_shield", 6), ("fc_invasion_dead_reaver", 4), ("fc_invasion_dead_bone_reader", 1) };
        var roster = FindRoster(recruits);
        if (roster == null)
            return;

        foreach (var entry in roster)
            army.MemberRoster.AddToCounts(entry.Troop, entry.Count);
        _reinforced = true;
        army.Party.SetVisualAsDirty();
        Announce(new TextObject("{=fc_invasion_reinforced}Reinforcements reached {FC_SITE}. The bounty has risen to {FC_BOUNTY} denars.")
            .SetTextVariable("FC_SITE", SiteName(_kind)).SetTextVariable("FC_BOUNTY", Bounty));
        TaleWorlds.Library.Debug.Print($"[Fantasy Calradia] Invasion {_sequence} reinforced at {_siteId} on day {AgeDays}.");
    }

    private void OnBattleCompleted(BattleSideEnum side, HideoutEventComponent battle,
        HideoutEventComponent.HideoutBattleEndState outcome)
    {
        if (_siteId == null || _armyId != null || _cleared || battle?.MapEventSettlement?.StringId != _siteId ||
            side != BattleSideEnum.Attacker || side != battle.MapEvent.PlayerSide ||
            !battle.MapEvent.HasWinner || battle.MapEvent.WinningSide != side ||
            (outcome != HideoutEventComponent.HideoutBattleEndState.Victory &&
             outcome != HideoutEventComponent.HideoutBattleEndState.SendTroops))
            return;

        GiveBounty();
    }

    private void OnFieldBattleCompleted(MapEvent battle)
    {
        if (_cleared || _armyId == null || !battle.IsPlayerMapEvent || !battle.HasWinner ||
            battle.WinningSide != battle.PlayerSide)
            return;
        MapEventSide enemies = battle.GetMapEventSide(battle.PlayerSide == BattleSideEnum.Attacker
            ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
        if (enemies.Parties.Any(entry => entry.Party?.MobileParty?.StringId == _armyId))
            GiveBounty(battle == _sealBattle ? _brokenSeals * 1200 : 0);
    }

    private void GiveBounty(int bonus = 0)
    {
        _cleared = true;
        Settlement.Find(_siteId)?.Party.SetVisualAsDirty();
        foreach (var row in _held) DirtyFief(Holding(row));
        ItemObject reagent = MBObjectManager.Instance.GetObject<ItemObject>(_kind == Ash
            ? "fc_sotor_polar_ember" : "fc_sotor_dawn_ink");
        if (reagent != null)
            MobileParty.MainParty.ItemRoster.AddToCounts(reagent, 2);
        Clan.PlayerClan.AddRenown(8);
        GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, Bounty + bonus);
        TextObject notice = new TextObject(_kind == Ash
            ? "{=fc_invasion_ash_clear}The Ash Legion breach has been sealed."
            : "{=fc_invasion_dead_clear}The grave beacon has fallen silent.");
        Announce(notice);
        InvasionRemembering.Report(this, "defeated", 80, notice, Hero.MainHero);
    }

    private void TryEnd(Settlement site)
    {
        MobileParty[] parties = MobileParty.All.Where(party =>
            party.IsActive && party.StringId.StartsWith(CurrentPrefix, StringComparison.Ordinal)).ToArray();
        if (site?.Party.MapEvent != null || (site != null && Settlement.CurrentSettlement == site) ||
            parties.Any(party => party.MapEvent != null || PlayerEncounter.EncounteredParty == party.Party))
            return;

        // Never change a fief mid-siege, during a raid, or while the player is inside.
        if (!ResolveHoldings(true))
        {
            foreach (var row in _held) DirtyFief(Holding(row));
            return;
        }
        ClearFront();
        foreach (MobileParty party in parties)
            Remove(party);
        if (site != null)
            RestoreSite(site);
        DisbandHost();
        if (!_cleared)
            Announce(new TextObject("{=fc_invasion_fade}The source of the invasion has gone dormant."));
        _siteId = null;
        _patronTownId = null;
        _armyId = null;
        _commander = null;
        _kind = 0;
        _cleared = false;
        _reinforced = false;
        _nextAttempt = Day + (_seenKinds == (Ash | Dead) ? RecoveryDays : FirstRecoveryDays);
    }

    private static void Remove(MobileParty party)
    {
        if (party.CurrentSettlement != null)
            LeaveSettlementAction.ApplyForParty(party);
        DestroyPartyAction.Apply(null, party);
    }

    private void RestoreSite(Settlement site)
    {
        site.Party.SetCustomName(null);
        if (site.Hideout?.IsInfested != true)
            site.IsVisible = _siteWasVisible;
        site.Party.SetVisualAsDirty();
    }

    private static void Announce(TextObject message) =>
        InformationManager.DisplayMessage(new InformationMessage(message.ToString()));

    private bool AtActiveSite =>
        !_cleared && _armyId != null && _siteId != null && Settlement.CurrentSettlement?.StringId == _siteId;

    private void RegisterInvasionMenus(CampaignGameStarter starter)
    {
        Instances.Remove(Campaign.Current);
        Instances.Add(Campaign.Current, this);
        ResumeHost();
        foreach (var row in _held) DirtyFief(Holding(row));
        starter.AddGameMenuOption("town", "fc_invasion_read_report", "{=fc_invasion_read_report}Read the scouts' invasion report",
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
                return ReportAvailable && Settlement.CurrentSettlement?.IsTown == true;
            }, _ => GameMenu.SwitchToMenu(ReportMenu), index: 10);
        starter.AddGameMenu(ReportMenu, "{FC_INVASION_REPORT}", _ => DescribeReport());
        starter.AddGameMenuOption(ReportMenu, "fc_invasion_report_leave", "{=fc_invasion_report_leave}Return to town",
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.Leave;
                return true;
            }, _ => GameMenu.SwitchToMenu("town"), isLeave: true);
        starter.AddGameMenuOption("hideout_place", "fc_invasion_assault",
            "{=fc_invasion_assault}Challenge the invasion army ({FC_COUNT} fighters)",
            ChallengeCondition, _ => Challenge(), index: 0);
        starter.AddGameMenuOption("hideout_place", "fc_invasion_parley",
            "{=fc_invasion_parley}Request a truce to speak with {FC_COMMANDER}",
            ParleyCondition, _ => SpeakToCommander(), index: 1);
        RegisterCommanderDialogue(starter);
        InvasionRemembering.TryInstall();
    }

    private bool ReportAvailable => !_cleared && Day < _endDay && _patronTownId != null && Army?.IsActive == true;

    private void DescribeReport()
    {
        var site = _siteId == null ? null : Settlement.Find(_siteId);
        var town = _patronTownId == null ? null : Settlement.Find(_patronTownId);
        if (!ReportAvailable || site == null || town == null)
        {
            MBTextManager.SetTextVariable("FC_INVASION_REPORT", new TextObject("{=fc_invasion_report_stale}The scouts have no current sighting."));
            return;
        }

        TextObject report = new TextObject("{=fc_invasion_report}The scouts located {FC_SITE}. Bearing from {FC_TOWN}: {FC_BEARING}. Banner – {FC_HOST}. Commander – {FC_LEADER}. The army has {FC_COUNT} fighters ready for battle. The site may stay active for up to {FC_DAYS} more days. The current bounty is {FC_BOUNTY} denars and two relics. {FC_FRONT}");
        report.SetTextVariable("FC_SITE", SiteName(_kind)).SetTextVariable("FC_TOWN", town.Name)
            .SetTextVariable("FC_BEARING", Bearing(site.GetPosition2D - town.GetPosition2D))
            .SetTextVariable("FC_HOST", Army.MapFaction?.Name ?? SiteName(_kind))
            .SetTextVariable("FC_LEADER", _commander?.Name ?? new TextObject("?"))
            .SetTextVariable("FC_COUNT", Army.MemberRoster.TotalHealthyCount).SetTextVariable("FC_DAYS", _endDay - Day)
            .SetTextVariable("FC_BOUNTY", Bounty);
        report.SetTextVariable("FC_FRONT", FrontStatus());
        MBTextManager.SetTextVariable("FC_INVASION_REPORT", report);
    }

    private static TextObject Bearing(Vec2 offset)
    {
        int octant = (int)Math.Round(Math.Atan2(offset.Y, offset.X) / (Math.PI / 4));
        return new TextObject(((octant + 8) % 8) switch
        {
            0 => "{=fc_invasion_east}east",
            1 => "{=fc_invasion_northeast}northeast",
            2 => "{=fc_invasion_north}north",
            3 => "{=fc_invasion_northwest}northwest",
            4 => "{=fc_invasion_west}west",
            5 => "{=fc_invasion_southwest}southwest",
            6 => "{=fc_invasion_south}south",
            _ => "{=fc_invasion_southeast}southeast",
        });
    }

    private bool ChallengeCondition(MenuCallbackArgs args)
    {
        MobileParty army = Army;
        if (!AtActiveSite || army?.IsActive != true || army.MapEvent != null)
            return false;
        MBTextManager.SetTextVariable("FC_COUNT", army.MemberRoster.TotalHealthyCount);
        args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
        args.IsEnabled = !Hero.MainHero.IsWounded && MobileParty.MainParty.MemberRoster.TotalHealthyCount > 1;
        if (!args.IsEnabled)
            args.Tooltip = new TextObject("{=fc_invasion_assault_disabled}You must be fit to fight and have at least one able soldier.");
        return true;
    }

    private void Challenge()
    {
        if (!AtActiveSite || Army is not MobileParty army || army.MapEvent != null ||
            Hero.MainHero.IsWounded || MobileParty.MainParty.MemberRoster.TotalHealthyCount < 2)
            return;
        PlayerEncounter.RestartPlayerEncounter(army.Party, MobileParty.MainParty.Party);
        PlayerEncounter.StartBattle();
        GameMenu.ActivateGameMenu("encounter");
    }

    private bool ParleyCondition(MenuCallbackArgs args)
    {
        if (!AtActiveSite || !CommanderCanTalk)
            return false;
        MBTextManager.SetTextVariable("FC_COMMANDER", _commander.Name);
        args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
        return true;
    }

    internal static void InstallMenus(Harmony harmony)
    {
        Type type = typeof(HideoutCampaignBehavior);
        foreach (string method in new[]
                 {
                     "game_menu_hideout_sneak_in_on_condition", "game_menu_assault_hideout_parties_on_condition",
                     "game_menu_send_troops_hideout_on_condition", "game_menu_wait_until_nightfall_on_condition",
                 })
        {
            var original = AccessTools.Method(type, method);
            if (original != null)
                harmony.Patch(original, postfix: new HarmonyMethod(typeof(Invasions), nameof(HideNormalOptions)));
        }
        var initializer = AccessTools.Method(type, "game_menu_hideout_place_on_init");
        if (initializer != null)
            harmony.Patch(initializer, postfix: new HarmonyMethod(typeof(Invasions), nameof(DescribeArmy)));
    }

    private static void HideNormalOptions(ref bool __result)
    {
        if (Current?.AtActiveSite == true)
            __result = false;
    }

    private static void DescribeArmy()
    {
        Invasions active = Current;
        if (active?.AtActiveSite != true)
            return;
        TextObject text = new TextObject(active._kind == Ash
            ? "{=fc_invasion_ash_brief}Fire flickers where the veil is torn. The Ash Legion fields {FC_COUNT} fighters. The bounty for breaking its army is {FC_BOUNTY} denars and two relics."
            : "{=fc_invasion_dead_brief}A bell tolls beneath the earth. The Grave Host fields {FC_COUNT} fighters. The bounty for breaking its army is {FC_BOUNTY} denars and two relics.");
        text.SetTextVariable("FC_COUNT", active.Army?.MemberRoster.TotalHealthyCount ?? 0);
        text.SetTextVariable("FC_BOUNTY", active.Bounty);
        MBTextManager.SetTextVariable("HIDEOUT_TEXT", text);
    }

    [CommandLineFunctionality.CommandLineArgumentFunction("invasion", "fc")]
    public static string ConsoleInvasion(List<string> args)
    {
        Invasions active = Current;
        if (active == null)
            return "Open a campaign first.";
        string option = args.Count == 1 ? args[0].ToLowerInvariant() : "";
        if (option == "status")
        {
            if (active._siteId != null)
                return $"{SiteName(active._kind)} ({active._siteId}): {Math.Max(0, active._endDay - Day)} days left. " +
                       $"Army: {active.Army?.MemberRoster.TotalHealthyCount ?? 0}; commander: {active._commander?.Name}; faction: {active.Army?.MapFaction?.StringId}. {active.FrontStatus()}";
            string sites = CanStart() ? active.FindSites().Length.ToString() : "unavailable while at sea, in battle or captive";
            return $"Campaign day {AgeDays}. Earliest start: day {EarliestDay}. Retry in {Math.Max(0, active._nextAttempt - Day)} days. " +
                   $"Available sites: {sites}. Undead roster: {(FindRoster(DeadRoster) != null ? "ready" : "missing")}." +
                   (active._lastStartIssue == null ? "" : $" Last delay: {active._lastStartIssue}.");
        }
        if ((option == "demon" || option == "undead") && Game.Current?.CheatMode == true)
            return active.TryStart(option == "demon" ? Ash : Dead, nearPlayer: true)
                ? "Invasion started." : "No free hideout, invasion already active, or roster unavailable.";
        return "fc.invasion status | demon | undead (starting one requires cheat mode).";
    }

    [HarmonyPatch(typeof(BanditSpawnCampaignBehavior), "CheckForSpawningBanditBoss")]
    internal static class NativeBoss
    {
        private static bool Prefix(Settlement settlement) =>
            settlement == null || Current?._siteId != settlement.StringId;
    }
}
