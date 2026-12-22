using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const string DefenseMenu = "fc_glanys_defense";
    internal const int WatchAssignment = 2;
    private List<string> _glanysOfficerIds = new List<string>();
    private int _glanysDefenseCompleted;

    internal static readonly (string Name, bool Female, string Title, string Briefing, string Item, int Amount, int Garrison, int Militia)[]
        DefenseAssignments =
        {
            ("{=fc_secession_defense_quartermaster}Quartermaster Maerla", true,
                "{=fc_secession_defense_grain_title}Bread for the watch",
                "{=fc_secession_defense_grain_brief}Bring 35 sacks of grain to Quartermaster Maerla at the Glanys defense headquarters. The stores will feed 65 new garrison soldiers and 40 militia fighters.", "grain", 35, 65, 40),
            ("{=fc_secession_defense_armorer}Armorer Daeren", false,
                "{=fc_secession_defense_wood_title}Shields for the wall",
                "{=fc_secession_defense_wood_brief}Bring 24 bundles of hardwood to Armorer Daeren at the Glanys defense headquarters. His workshops will equip 95 garrison soldiers and 40 militia fighters.", "hardwood", 24, 95, 40),
            ("{=fc_secession_defense_marshal}Watch Marshal Selwyn", true,
                "{=fc_secession_defense_watch_title}Rally the village watches",
                "{=fc_secession_defense_watch_brief}Enter any two of the three marked villages and relay Selwyn's call. Return to the Glanys defense headquarters to muster 80 garrison soldiers and 70 militia fighters.", null, 0, 80, 70),
        };

    private void SyncGlanysDefense(IDataStore store)
    {
        store.SyncData("fcGlanysDefenseOfficers", ref _glanysOfficerIds);
        store.SyncData("fcGlanysDefenseCompleted", ref _glanysDefenseCompleted);
        _glanysOfficerIds ??= new List<string>();
    }

    private Clan GlanysDefenseCouncil()
    {
        Settlement town = VolunteerTown;
        return town == null ? null : CouncilClan(town);
    }

    private bool CanMeetGlanysOfficers()
    {
        Settlement town = Settlement.CurrentSettlement;
        Clan council = town == VolunteerTown ? GlanysDefenseCouncil() : null;
        return council != null && town.Party.MapEvent == null && MobileParty.MainParty?.MapEvent == null &&
            Hero.MainHero?.IsPrisoner == false && !Hero.MainHero.MapFaction.IsAtWarWith(council.MapFaction);
    }

    private void RegisterGlanysDefense(CampaignGameStarter starter)
    {
        starter.AddGameMenuOption("town", "fc_glanys_open_defense",
            "{=fc_secession_defense_menu}Visit the defense headquarters",
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
                return CanMeetGlanysOfficers();
            }, _ => GameMenu.SwitchToMenu(DefenseMenu), index: 12);
        starter.AddGameMenu(DefenseMenu,
            "{=fc_secession_defense_scene}The city council is recruiting soldiers and preparing the defenses of Glanys.", _ => { });
        for (int i = 0; i < DefenseAssignments.Length; i++)
        {
            int slot = i;
            starter.AddGameMenuOption(DefenseMenu, "fc_glanys_officer_" + slot, "{FC_DEFENSE_OFFICER}",
                args =>
                {
                    if (!CanMeetGlanysOfficers())
                        return false;
                    MBTextManager.SetTextVariable("FC_DEFENSE_OFFICER", new TextObject(DefenseAssignments[slot].Name));
                    args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
                    return true;
                }, _ => MeetGlanysOfficer(slot));
        }
        starter.AddGameMenuOption(DefenseMenu, "fc_glanys_defense_leave", "{=fc_secession_defense_leave}Return to town",
            args => { args.optionLeaveType = GameMenuOption.LeaveType.Leave; return true; },
            _ => GameMenu.SwitchToMenu("town"), isLeave: true);

        starter.AddDialogLine("fc_glanys_defense_greet", "start", "fc_glanys_defense_options",
            "{=fc_secession_defense_greet}You came to help with the defense of Glanys? Tell me what you need.",
            () => TalkingGlanysOfficer() >= 0, null, 150);
        starter.AddPlayerLine("fc_glanys_defense_terms", "fc_glanys_defense_options", "fc_glanys_defense_terms_reply",
            "{=fc_secession_defense_ask}What help do you need?",
            DescribeAssignment, null, 120);
        starter.AddDialogLine("fc_glanys_defense_terms_reply", "fc_glanys_defense_terms_reply", "fc_glanys_defense_options",
            "{FC_DEFENSE_BRIEF}", DescribeAssignment, null, 120);
        starter.AddPlayerLine("fc_glanys_defense_accept", "fc_glanys_defense_options", "fc_glanys_defense_answer",
            "{=fc_secession_defense_accept}I'll see to it.",
            () => TalkingGlanysOfficer() is int slot && slot >= 0 && !DefenseCompleted(slot) && ActiveDefenseQuest(slot) == null,
            AcceptDefenseAssignment, 120);
        starter.AddPlayerLine("fc_glanys_defense_finish", "fc_glanys_defense_options", "fc_glanys_defense_answer",
            "{=fc_secession_defense_finish}I've done what you asked. The city can muster the fighters.",
            () => TalkingGlanysOfficer() is int slot && slot >= 0 && ActiveDefenseQuest(slot) != null,
            TurnInDefenseAssignment, 120,
            clickableConditionDelegate: (out TextObject explanation) =>
                CanDeliverDefenseAssignment(ActiveDefenseQuest(TalkingGlanysOfficer()), out explanation));
        starter.AddDialogLine("fc_glanys_defense_answer", "fc_glanys_defense_answer", "fc_glanys_defense_options",
            "{FC_DEFENSE_ANSWER}", null, null, 120);
        starter.AddPlayerLine("fc_glanys_defense_goodbye", "fc_glanys_defense_options", "close_window",
            "{=fc_secession_defense_goodbye}I'll be on my way.", null, null, 10);
    }

    private void MeetGlanysOfficer(int slot)
    {
        if (!CanMeetGlanysOfficers())
            return;
        Settlement town = Settlement.CurrentSettlement;
        while (_glanysOfficerIds.Count <= slot)
            _glanysOfficerIds.Add("");
        Hero officer = string.IsNullOrEmpty(_glanysOfficerIds[slot]) ? null : Hero.Find(_glanysOfficerIds[slot]);
        if (officer == null || !officer.IsAlive || officer.IsDisabled)
        {
            var assignment = DefenseAssignments[slot];
            var template = RaceContactTemplates.TemplateForRace("elf", assignment.Female);
            if (template == null)
                return;
            officer = HeroCreator.CreateSpecialHero(template, town, age: 38);
            var name = new TextObject(assignment.Name);
            officer.SetName(name, name);
            officer.SetNewOccupation(Occupation.Special);
            officer.ChangeState(Hero.CharacterStates.Active);
            officer.CharacterObject.HiddenInEncyclopedia = false;
            EnterSettlementAction.ApplyForCharacterOnly(officer, town);
            _glanysOfficerIds[slot] = officer.StringId;
        }
        if (officer.IsPrisoner || officer.CurrentSettlement != town)
            return;
        officer.SetHasMet();
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, MobileParty.MainParty.Party, noHorse: true, noWeapon: true),
            new ConversationCharacterData(officer.CharacterObject, town.Party, noHorse: true, noWeapon: true));
    }

    private int TalkingGlanysOfficer() =>
        CanMeetGlanysOfficers() && Hero.OneToOneConversationHero is Hero hero
            ? _glanysOfficerIds.IndexOf(hero.StringId) : -1;

    private bool DefenseCompleted(int slot) => (_glanysDefenseCompleted & (1 << slot)) != 0;

    private static GlanysDefenseQuest ActiveDefenseQuest(int slot) => slot < 0 ? null :
        Campaign.Current.QuestManager.Quests.OfType<GlanysDefenseQuest>().FirstOrDefault(q => q.IsOngoing && q.Assignment == slot);

    private bool DescribeAssignment()
    {
        int slot = TalkingGlanysOfficer();
        if (slot < 0)
            return false;
        MBTextManager.SetTextVariable("FC_DEFENSE_BRIEF", new TextObject(DefenseCompleted(slot)
            ? "{=fc_secession_defense_already}Your recruits are already with the city's defenders."
            : DefenseAssignments[slot].Briefing));
        return true;
    }

    private void AcceptDefenseAssignment()
    {
        int slot = TalkingGlanysOfficer();
        if (slot < 0 || DefenseCompleted(slot) || ActiveDefenseQuest(slot) != null || GlanysDefenseCouncil() is not Clan council)
            return;
        new GlanysDefenseQuest(slot, council).StartQuest();
        MBTextManager.SetTextVariable("FC_DEFENSE_ANSWER",
            new TextObject("{=fc_secession_defense_accepted}Good. Come back here when the work is done."));
    }

    private static ItemObject DefenseSupply(int slot) => DefenseAssignments[slot].Item is string id
        ? MBObjectManager.Instance?.GetObject<ItemObject>(id) : null;

    private bool CanDeliverDefenseAssignment(GlanysDefenseQuest quest, out TextObject explanation)
    {
        explanation = new TextObject("{=fc_secession_defense_blocked}The city cannot muster fighters right now.");
        if (quest == null || !quest.IsOngoing || DefenseCompleted(quest.Assignment) || quest.Council != GlanysDefenseCouncil() ||
            VolunteerTown?.Town?.GarrisonParty is not MobileParty garrison || garrison.MapEvent != null)
            return false;
        if (quest.Assignment == WatchAssignment)
        {
            explanation = new TextObject("{=fc_secession_defense_watch_check}Visit two villages first. Watches pledged: {FC_WATCHES}/{FC_REQUIRED}.")
                .SetTextVariable("FC_WATCHES", quest.WatchProgress).SetTextVariable("FC_REQUIRED", GlanysDefenseQuest.RequiredVillages);
            return quest.WatchProgress >= GlanysDefenseQuest.RequiredVillages;
        }

        var assignment = DefenseAssignments[quest.Assignment];
        var item = DefenseSupply(quest.Assignment);
        if (item == null)
            return false;
        explanation = new TextObject("{=fc_secession_defense_need_supply}Bring {FC_AMOUNT} units of {FC_SUPPLY}.")
            .SetTextVariable("FC_AMOUNT", assignment.Amount).SetTextVariable("FC_SUPPLY", item.Name);
        return MobileParty.MainParty.ItemRoster.GetItemNumber(item) >= assignment.Amount;
    }

    private void TurnInDefenseAssignment()
    {
        int slot = TalkingGlanysOfficer();
        var quest = ActiveDefenseQuest(slot);
        if (!CanDeliverDefenseAssignment(quest, out TextObject explanation))
        {
            MBTextManager.SetTextVariable("FC_DEFENSE_ANSWER", explanation);
            return;
        }
        var assignment = DefenseAssignments[slot];
        var town = VolunteerTown;
        var defense = RebelDefense.For("elf");
        if (defense == null || !defense.TryPlanTownReinforcement(town, assignment.Garrison, out int garrison, out var recruits))
        {
            MBTextManager.SetTextVariable("FC_DEFENSE_ANSWER",
                new TextObject("{=fc_secession_defense_blocked}The city cannot muster fighters right now."));
            return;
        }

        if (slot != WatchAssignment)
            MobileParty.MainParty.ItemRoster.AddToCounts(DefenseSupply(slot), -assignment.Amount);
        if (slot == 0)
            town.Town.FoodStocks = Math.Min(town.Town.FoodStocksUpperLimit(), town.Town.FoodStocks + assignment.Amount);

        var roster = town.Town.GarrisonParty.MemberRoster;
        foreach (var recruit in recruits)
            if (recruit.Count > 0)
                roster.AddToCounts(recruit.Troop, recruit.Count);
        int militia = assignment.Militia + assignment.Garrison - garrison;
        town.Militia += militia;
        _glanysDefenseCompleted |= 1 << slot;
        quest.Reinforced(garrison, militia);
        MBTextManager.SetTextVariable("FC_DEFENSE_ANSWER", new TextObject(
            "{=fc_secession_defense_success}The fighters are reporting to their posts. You have the city's thanks."));
    }

    private void GlanysWatchVisit(MobileParty party, Settlement village, Hero hero)
    {
        if (party == null || party != MobileParty.MainParty || village?.IsVillage != true || village.Party.MapEvent != null ||
            Hero.MainHero?.IsPrisoner != false || ActiveDefenseQuest(WatchAssignment) is not GlanysDefenseQuest quest ||
            quest.Council != GlanysDefenseCouncil())
            return;
        quest.RecordWatchVisit(village);
    }

    private void CheckGlanysDefenseQuests()
    {
        Clan council = GlanysDefenseCouncil();
        foreach (var quest in Campaign.Current.QuestManager.Quests.OfType<GlanysDefenseQuest>()
                     .Where(q => q.IsOngoing && q.Council != council).ToArray())
            quest.CompleteQuestWithCancel(new TextObject(
                "{=fc_secession_defense_cancelled}The council has lost Glanys. The defense assignment was cancelled."));
    }
}
