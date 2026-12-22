using System;
using System.Collections.Generic;
using System.Linq;
using FantasyCalradia.Roleplay;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence : CampaignBehaviorBase
{
    private const string Source = "FantasyCalradiaRaces.Independence";
    private const string Council = "fc_independence_council";
    private const int SupportNeeded = 2;
    private const int RegardNeeded = 10;
    private const int CallPrice = 750;
    private const float LoyaltyThreshold = 45f;
    private static bool _templatesReady;
    private static Settlement _creatingTown;
    private static string _creatingRace;
    private static int _createdLeaders;
    private string _townId;
    private string _race;
    private Kingdom _formerKingdom;
    private Clan _rebelClan;
    private Hero _swornPatron;
    private List<string> _pledges = new List<string>();
    private bool _queued;
    private int _nextCallDay;

    private static Independence Current => Campaign.Current?.GetCampaignBehavior<Independence>();
    private Settlement Town => _townId == null ? null : Settlement.Find(_townId);
    private static int Day => (int)CampaignTime.Now.ToDays;

    internal static void Install(Harmony harmony)
    {
        var target = AccessTools.Method(typeof(RebellionsCampaignBehavior), "CreateRebelHeroInternal");
        if (target == null)
            return;
        harmony.Patch(target, prefix: new HarmonyMethod(typeof(Independence), nameof(ChooseRebelTemplate)),
            postfix: new HarmonyMethod(typeof(Independence), nameof(SetRebelOccupation)));
        var mapTick = AccessTools.Method(typeof(MapState), "OnTick", new[] { typeof(float) });
        if (mapTick != null)
            harmony.Patch(mapTick, postfix: new HarmonyMethod(typeof(Independence), nameof(StartOnMap)));
        InstallCouncilPatches(harmony);
        InstallSiegeLimits(harmony);
        _templatesReady = true;
    }

    private static void StartOnMap(MapState __instance)
    {
        if (__instance.IsSimulationActive || GameStateManager.Current?.ActiveState != __instance ||
            Campaign.Current?.SaveHandler.IsSaving != false ||
            Campaign.Current.ConversationManager.IsConversationInProgress || Current is not Independence movement)
            return;

        if (movement._restoreCouncils)
        {
            movement.RestoreCouncils();
            movement.CheckCouncilSieges();
        }
        if (movement._pendingAccession != null)
            movement.ApplyPendingAccession();
        if (movement._pendingRisingEnemy != null)
            movement.ApplyPendingMilitaryPact();
        if (movement._pendingCaptain != null)
            movement.ApplyPendingVolunteer();
        if (!__instance.AtMenu && movement._queued)
            movement.TryStartUprising();
        if (!__instance.AtMenu && movement._glanysVolunteerCouncil == null && movement._rebelClan != null)
            movement.TryMusterGlanysVolunteers();
    }

    private static void ChooseRebelTemplate(ref CharacterObject __0, Settlement __1)
    {
        if (_creatingTown == null || _creatingTown != __1)
            return;
        __0 = RaceContactTemplates.TemplateForRace(_creatingRace, _createdLeaders++ % 2 != 0) ?? __0;
    }

    private static void SetRebelOccupation(Settlement __1, Hero __result)
    {
        if (_creatingTown != null && __1 == _creatingTown)
            __result.SetNewOccupation(Occupation.Lord);
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Tick);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, CheckCouncilSieges);
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, TickGlanysVolunteers);
        CampaignEvents.SettlementEntered.AddNonSerializedListener(this, GlanysWatchVisit);
        CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, CheckGlanysDefenseQuests);
    }

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("fcIndependenceTown", ref _townId);
        dataStore.SyncData("fcIndependenceRace", ref _race);
        dataStore.SyncData("fcIndependenceFormerKingdom", ref _formerKingdom);
        dataStore.SyncData("fcIndependenceRebelClan", ref _rebelClan);
        dataStore.SyncData("fcIndependencePledges", ref _pledges);
        dataStore.SyncData("fcIndependenceQueued", ref _queued);
        dataStore.SyncData("fcIndependenceNextCall", ref _nextCallDay);
        dataStore.SyncData("fcIndependenceOrganizer", ref _organizer);
        dataStore.SyncData("fcIndependenceSwornPatron", ref _swornPatron);
        SyncCouncils(dataStore);
        SyncSiegeRelief(dataStore);
        SyncGlanysVolunteers(dataStore);
        SyncGlanysDefense(dataStore);
        _pledges ??= new List<string>();
    }

    private static string Community(Settlement town) => ExpandedDistricts.Find(town)?.Race ??
        (town?.StringId == District.Glanys || town?.StringId == District.ArdCaelin ? "elf" : null);

    private static bool CanOrganize(Settlement town) => _templatesReady && town?.IsTown == true &&
        !town.IsUnderSiege && town.Party.MapEvent == null && town.OwnerClan?.Kingdom is Kingdom kingdom &&
        !kingdom.IsEliminated && town.OwnerClan != Clan.PlayerClan && !town.OwnerClan.IsRebelClan &&
        town.Town.GarrisonParty != null && town.Culture?.RebelliousHeroTemplates?.Count > 0 &&
        !kingdom.StringId.StartsWith("fc_free_", StringComparison.Ordinal) && Community(town) is string race &&
        RaceContactTemplates.TemplateForRace(race, false) != null && RaceContactTemplates.TemplateForRace(race, true) != null;

    private bool IsOriginalTown(Settlement town) => CanOrganize(town) && town.OwnerClan.Kingdom == _formerKingdom;

    private void RegisterMenus(CampaignGameStarter starter)
    {
        RegisterCouncilAudience(starter);
        RegisterVolunteerDialogues(starter);
        RegisterGlanysDefense(starter);
        starter.AddPlayerLine("fc_network_back", "hero_main_options", "fc_network_decision",
            "{=fc_secession_seek}Will you pledge your support for the independence of {FC_CAUSE}?",
            () =>
            {
                var h = Hero.OneToOneConversationHero;
                if (_queued || _rebelClan != null || _townId == null || !KaneronContact.Represents(h, _race) ||
                    _pledges.Contains(h.StringId) || !IsOriginalTown(Town))
                    return false;
                MBTextManager.SetTextVariable("FC_CAUSE", Town.Name);
                return true;
            }, () =>
            {
                var h = Hero.OneToOneConversationHero;
                bool recorded = h != null && KaneronContact.Represents(h, _race) && RecordPledge(h.StringId).Success;
                MBTextManager.SetTextVariable("FC_DECISION", new TextObject(recorded
                    ? "{=fc_secession_word}You have my word. I shall answer for it at the council."
                    : "{=fc_secession_wait_word}I cannot give my word yet. We need trust between us, and I want my pledge entered in the council record."));
            }, 120);
        starter.AddDialogLine("fc_network_decision", "fc_network_decision", "hero_main_options",
            "{FC_DECISION}", null, null, 120);
        starter.AddGameMenuOption("town", "fc_open_independence", "{=fc_secession_open}Independence council", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
            Settlement town = Settlement.CurrentSettlement;
            return _townId == null ? CanOrganize(town) : town?.StringId == _townId;
        }, _ => GameMenu.SwitchToMenu(Council), index: 13);
        starter.AddGameMenu(Council, "{FC_COUNCIL_BRIEF}", _ => DescribeCouncil());
        starter.AddGameMenuOption(Council, "fc_prepare_independence", "{=fc_secession_begin}Organize a movement for independence",
            args => SubmenuOption(args, _townId == null && CanOrganize(Settlement.CurrentSettlement)), _ =>
            {
                if (Begin(Settlement.CurrentSettlement))
                    GameMenu.SwitchToMenu(Council);
            });
        starter.AddGameMenuOption(Council, "fc_print_independence", "{=fc_secession_call}Fund the council's public appeal (750 denars)", args =>
        {
            if (!AtOpenCouncil || !Support(out _, out _))
                return false;
            args.optionLeaveType = GameMenuOption.LeaveType.Trade;
            args.IsEnabled = CanMakeAppeal(Town);
            if (!args.IsEnabled)
                args.Tooltip = new TextObject("{=fc_secession_call_wait}An appeal costs 750 denars and can be made once every seven days.");
            return true;
        }, _ =>
        {
            if (AtOpenCouncil && Appeal(Town))
                GameMenu.SwitchToMenu(Council);
        });
        starter.AddGameMenuOption(Council, "fc_order_independence", "{=fc_secession_rise}Call for the city to rise after you leave",
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
                if (!AtOpenCouncil)
                    return false;
                args.IsEnabled = Ready(Town);
                if (!args.IsEnabled)
                    args.Tooltip = new TextObject("{=fc_secession_conditions}Two active supporters are needed, at least one of the local race, and loyalty must be 45 or lower.");
                return true;
            }, _ =>
            {
                if (AtOpenCouncil && Queue(Town))
                    GameMenu.SwitchToMenu(Council);
            });
        starter.AddGameMenuOption(Council, "fc_cancel_independence", "{=fc_secession_cancel}Set the plan aside",
            args => SubmenuOption(args, _townId != null && _rebelClan == null), _ =>
            {
                if (Cancel())
                    GameMenu.SwitchToMenu("town");
            });
        starter.AddGameMenuOption(Council, "fc_exit_independence", "{=fc_secession_return}Return to town", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Leave;
            return true;
        }, _ => GameMenu.SwitchToMenu("town"), isLeave: true);
    }

    private static bool SubmenuOption(MenuCallbackArgs args, bool show)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return show;
    }

    private bool Begin(Settlement town, string organizer = null)
    {
        if (_townId != null || !CanOrganize(town))
            return false;
        _townId = town.StringId;
        _race = Community(town);
        _formerKingdom = town.OwnerClan.Kingdom;
        _organizer = organizer;
        return true;
    }

    private bool AtOpenCouncil => !_queued && _rebelClan == null && _townId != null &&
        Settlement.CurrentSettlement is Settlement town && town.StringId == _townId && IsOriginalTown(town);

    private void DescribeCouncil()
    {
        MBTextManager.SetTextVariable("FC_COUNCIL_BRIEF", CouncilStatus(Settlement.CurrentSettlement));
    }

    private TextObject CouncilStatus(Settlement town)
    {
        Support(out int count, out int locals);
        var text = new TextObject(_townId == null
            ? "{=fc_secession_intro}Organize a movement in {FC_TOWN} and seek explicit support in private conversations."
            : _rebelClan != null
                ? "{=fc_secession_holding}The rebels hold {FC_TOWN}. If they survive the native rebellion phase, they can found a free state."
                : _queued
                    ? "{=fc_secession_queued}The council has accepted the signal. Leave {FC_TOWN} and return to the map."
                    : "{=fc_secession_status}Support in {FC_TOWN}: {FC_COUNT} of 2 pledges, {FC_LOCAL} from the local race. Loyalty is {FC_LOYALTY}. Ask trusted notables, local contacts or friendly foreign lords to back independence in conversation.");
        text.SetTextVariable("FC_TOWN", town?.Name ?? TextObject.GetEmpty()).SetTextVariable("FC_COUNT", count)
            .SetTextVariable("FC_LOCAL", locals).SetTextVariable("FC_LOYALTY", (town?.Town?.Loyalty ?? 0f).ToString("0.###"));
        int limit = RetaliationLimit(town, _formerKingdom);
        if (limit > 0)
            text = new TextObject("{=fc_secession_holding_limit}{FC_STATUS}\nThe former rulers can supply a siege of up to {FC_LIMIT} fighters during the uprising.")
                .SetTextVariable("FC_STATUS", text).SetTextVariable("FC_LIMIT", limit);
        if (_swornPatron?.IsAlive == true)
            return new TextObject("{=fc_secession_status_with_oath}{FC_STATUS}\nYour sworn lord: {FC_PATRON}.")
                .SetTextVariable("FC_STATUS", text).SetTextVariable("FC_PATRON", _swornPatron.Name);
        return text;
    }

    private bool MayPledge(Hero hero, Settlement town) => hero?.IsAlive == true && !hero.IsPlayerCompanion && !hero.IsPrisoner &&
        !hero.IsDisabled && hero != Hero.MainHero &&
        ((hero.CurrentSettlement == town && (hero.IsNotable || hero.Occupation == Occupation.Special)) ||
         KaneronContact.Represents(hero, Community(town)) ||
         (hero.Clan?.Leader == hero && HomelandPolitics.IsFoundingHouse(town, hero.Clan)) ||
         (hero.IsLord && hero.MapFaction is IFaction faction && faction != town.MapFaction && !faction.IsAtWarWith(Clan.PlayerClan.MapFaction))) &&
        Math.Max(hero.GetRelation(Hero.MainHero), RoleplayBridge.GetRegard(hero.StringId) ?? 0) >= RegardNeeded;

    private ActionResult RecordPledge(string npcId)
    {
        Settlement town = Town;
        if (_queued || _rebelClan != null || !IsOriginalTown(town) || !MayPledge(Hero.Find(npcId), town))
            return new ActionResult { Success = false };

        var pledge = new TextObject("{=fc_secession_pledge}I privately pledged support to the player for the independence of {FC_TOWN}.")
            .SetTextVariable("FC_TOWN", town.Name).ToString();
        if (!_pledges.Contains(npcId))
        {
            if (RoleplayBridge.AddMemory(new MemoryEntry { NpcId = npcId, Summary = pledge, Kind = "Agreement", Private = true, SourceMod = Source }) != MemoryResult.Added)
                return new ActionResult { Success = false };
            _pledges.Add(npcId);
        }
        return new ActionResult { Success = true, Message = pledge };
    }

    private bool Support(out int count, out int locals)
    {
        count = 0;
        locals = 0;
        if (string.IsNullOrEmpty(_race) || _pledges.Count == 0)
            return false;

        int raceIndex = FaceGen.GetRaceOrDefault(_race);
        foreach (var id in _pledges)
        {
            if (Hero.Find(id) is not Hero hero || !hero.IsAlive || hero.IsDisabled || hero.IsPrisoner)
                continue;
            count++;
            if (hero.CharacterObject.Race == raceIndex)
                locals++;
        }
        return count >= SupportNeeded && locals >= 1;
    }

    private bool CanMakeAppeal(Settlement town) => Day >= _nextCallDay && Hero.MainHero.Gold >= CallPrice && town.Town.Loyalty > LoyaltyThreshold;

    private bool Appeal(Settlement town)
    {
        if (_queued || _rebelClan != null || !IsOriginalTown(town) || !Support(out _, out _) || !CanMakeAppeal(town))
            return false;
        TaleWorlds.CampaignSystem.Actions.GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, town, CallPrice);
        town.Town.Loyalty = Math.Max(35f, town.Town.Loyalty - 8f);
        _nextCallDay = Day + 7;
        return true;
    }

    private bool Ready(Settlement town) => IsOriginalTown(town) && town.Town.Loyalty <= LoyaltyThreshold && Support(out _, out _);

    private bool Queue(Settlement town)
    {
        if (_queued || _rebelClan != null || !Ready(town))
            return false;
        _queued = true;
        return true;
    }

    private bool Cancel()
    {
        if (_townId == null || _rebelClan != null)
            return false;
        Reset();
        return true;
    }

    private void Tick()
    {
        if (_townId == null)
            return;
        if (_rebelClan != null)
        {
            if (Town is Settlement held && CouncilClan(held) == _rebelClan)
                PrepareDefense(held, _rebelClan, held.StringId + "/" + _rebelClan.StringId);
            TryFoundKingdom(Town);
            return;
        }
        if (_queued)
            TryStartUprising();
        else if (Town?.OwnerClan?.Kingdom != _formerKingdom)
            Reset();
    }

    private void TryStartUprising()
    {
        if (!_queued || Campaign.Current.ConversationManager.IsConversationInProgress)
            return;

        Settlement town = Town;
        if (town?.OwnerClan?.Kingdom != _formerKingdom)
        {
            WarMagic.Show(new TextObject("{=fc_secession_control_lost}The council withdrew the signal because control of {FC_TOWN} changed.")
                .SetTextVariable("FC_TOWN", town?.Name ?? TextObject.GetEmpty()));
            Reset();
            return;
        }
        if (town == null || Settlement.CurrentSettlement == town)
            return;

        if (!CanOrganize(town) || !Support(out _, out _))
        {
            _queued = false;
            WarMagic.Show(new TextObject("{=fc_secession_delayed}The council withdrew the signal in {FC_TOWN}. Check the city's situation and the available supporters.")
                .SetTextVariable("FC_TOWN", town.Name));
            return;
        }

        // Loyalty was checked when the council accepted the signal.
        var native = Campaign.Current.GetCampaignBehavior<RebellionsCampaignBehavior>();
        _queued = false;
        if (native == null)
        {
            ShowStartFailure(town);
            return;
        }
        _creatingTown = town;
        _creatingRace = _race;
        _createdLeaders = 0;
        try
        {
            native.StartRebellionEvent(town);
        }
        catch (Exception ex)
        {
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Could not start uprising in " + town.StringId + ": " + ex);
        }
        finally
        {
            _creatingTown = null;
            _creatingRace = null;
            if (town.OwnerClan?.IsRebelClan == true && town.OwnerClan.Kingdom == null)
                _rebelClan = town.OwnerClan;
        }
        if (_rebelClan == null)
            ShowStartFailure(town);
        else
        {
            PrepareCouncil(town, _rebelClan);
            WarMagic.Show(new TextObject("{=fc_secession_risen}The uprising has begun. The rebels now hold {FC_TOWN}.")
                .SetTextVariable("FC_TOWN", town.Name));
        }
    }

    private static void ShowStartFailure(Settlement town) =>
        WarMagic.Show(new TextObject("{=fc_secession_start_failed}The uprising in {FC_TOWN} did not start. The council's signal has been cleared.")
            .SetTextVariable("FC_TOWN", town.Name));

    private void TryFoundKingdom(Settlement town)
    {
        if (town == null || town.OwnerClan != _rebelClan || _rebelClan.IsEliminated || _rebelClan.Kingdom != null)
        {
            Reset();
            return;
        }
        if (_rebelClan.IsRebelClan || _rebelClan.Leader?.IsAlive != true || town.Party.MapEvent != null || town.IsUnderSiege)
            return;

        var title = new TextObject("{=fc_secession_state}Free State of {FC_TOWN}").SetTextVariable("FC_TOWN", town.Name);
        var history = new TextObject("{=fc_secession_history}Founded after the uprising for independence in {FC_TOWN}.").SetTextVariable("FC_TOWN", town.Name);
        PrepareCouncil(town, _rebelClan);
        Campaign.Current.KingdomManager.CreateKingdom(title, title, town.Culture, _rebelClan,
            formalName: title, encyclopediaText: history, stringId: "fc_free_" + town.StringId,
            banner: new Banner(_rebelClan.Banner), primaryBannerColor: _rebelClan.Color, secondaryBannerColor: _rebelClan.Color2);
        BeginRecognitionRelief(town);
        WarMagic.Show(new TextObject("{=fc_secession_founded}The council has proclaimed independence in {FC_TOWN}.").SetTextVariable("FC_TOWN", town.Name));
        Reset();
    }

    private void Reset()
    {
        _townId = null;
        _organizer = null;
        _race = null;
        _formerKingdom = null;
        _rebelClan = null;
        _pledges.Clear();
        _queued = false;
        _nextCallDay = 0;
    }
}
