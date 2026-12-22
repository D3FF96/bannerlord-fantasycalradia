using System;
using System.Collections.Generic;
using System.Linq;
using CalradiaRemembers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class DialogueContactLedger
{
    private const string Menu = "fc_dialogue_contacts";
    private const int PageSize = 6;
    private int _page;

    private static readonly Dictionary<string, string> Roles = new Dictionary<string, string>
    {
        ["scribe"] = "{=fc_contacts_role_scribe}scribe",
        ["courier"] = "{=fc_contacts_role_courier}courier",
        ["veteran"] = "{=fc_contacts_role_veteran}veteran",
        ["merchant"] = "{=fc_contacts_role_merchant}merchant",
        ["healer"] = "{=fc_contacts_role_healer}healer",
        ["artisan"] = "{=fc_contacts_role_artisan}artisan",
        ["scout"] = "{=fc_contacts_role_scout}scout",
    };

    private static string RoleCode(string word)
    {
        string code = word.ToLowerInvariant();
        return Roles.ContainsKey(code) ? code : "";
    }

    private void RegisterMenus(CampaignGameStarter starter)
    {
        starter.AddGameMenuOption("town", "fc_dialogue_open_contacts", "{=fc_contacts_open}Contacts from conversations", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
            return _contacts.Count != 0;
        }, _ => OpenPage(0), index: 12);
        starter.AddGameMenu(Menu, "{=fc_contacts_heading}Your contacts. Choose a meeting when you are in the listed town.", _ => { });
        for (int i = 0; i < PageSize; i++)
        {
            int slot = i;
            string variable = "FC_CONTACT_CHOICE_" + slot;
            starter.AddGameMenuOption(Menu, "fc_dialogue_contact_" + slot, "{" + variable + "}",
                args => DescribeChoice(args, slot, variable), _ => Meet(ContactAt(slot)));
        }
        starter.AddGameMenuOption(Menu, "fc_dialogue_previous", "{=fc_contacts_previous}Previous contacts",
            args => SubmenuOption(args, _page > 0), _ => OpenPage(_page - 1));
        starter.AddGameMenuOption(Menu, "fc_dialogue_next", "{=fc_contacts_next}More contacts",
            args => SubmenuOption(args, (_page + 1) * PageSize < _contacts.Count), _ => OpenPage(_page + 1));
        starter.AddGameMenuOption(Menu, "fc_dialogue_return", "{=fc_contacts_return}Return to town", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Leave;
            return true;
        }, _ => GameMenu.SwitchToMenu("town"), isLeave: true);
        starter.AddDialogLine("fc_dialogue_contact_greet", "start", "hero_main_options",
            "{=fc_contacts_greet}You asked to see me. What would you like to discuss?", () =>
                Hero.OneToOneConversationHero is Hero hero && _contacts.Any(contact => contact.HeroId == hero.StringId), null, 115);
    }

    private static bool SubmenuOption(MenuCallbackArgs args, bool show)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return show;
    }

    private void OpenPage(int page)
    {
        _page = page;
        GameMenu.SwitchToMenu(Menu);
    }

    private Contact ContactAt(int slot)
    {
        string townId = Settlement.CurrentSettlement?.StringId;
        return _contacts.OrderByDescending(contact => contact.TownId == townId)
            .ThenBy(contact => contact.Name, StringComparer.CurrentCultureIgnoreCase).Skip(_page * PageSize + slot).FirstOrDefault();
    }

    private bool DescribeChoice(MenuCallbackArgs args, int slot, string variable)
    {
        Contact contact = ContactAt(slot);
        Settlement town = contact == null ? null : Settlement.Find(contact.TownId);
        if (town == null)
            return false;

        MBTextManager.SetTextVariable(variable,
            new TextObject("{=fc_contacts_meet}Meet {FC_CONTACT} in {FC_TOWN}")
                .SetTextVariable("FC_CONTACT", contact.Name).SetTextVariable("FC_TOWN", town.Name));
        args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
        args.IsEnabled = CanMeet(contact, town);
        if (!args.IsEnabled)
            args.Tooltip = new TextObject("{=fc_contacts_unavailable}The meeting is currently unavailable. You must be in the contact's town and able to meet them there.");
        return true;
    }

    private static bool CanMeet(Contact contact, Settlement town)
    {
        if (town == null || town != Settlement.CurrentSettlement || !IsSafeTown(town))
            return false;
        return contact.HeroId == null || (Hero.Find(contact.HeroId) is Hero known && known.IsAlive && !known.IsDisabled &&
               !known.IsPrisoner && known.CurrentSettlement == town);
    }

    private static CharacterObject ChooseTemplate(Contact contact, Settlement town)
    {
        if (RaceContactTemplates.RaceTemplates.TryGetValue(contact.Race, out var templates))
            return District.FindTroop(contact.Female ? templates.Female : templates.Male);
        return contact.Female ? town.Culture?.Townswoman : town.Culture?.Townsman;
    }

    private static void Meet(Contact contact)
    {
        Settlement town = contact != null ? Settlement.Find(contact.TownId) : null;
        if (!CanMeet(contact, town))
            return;

        Hero hero = contact.HeroId == null ? CreateContact(contact, town) : Hero.Find(contact.HeroId);
        if (hero == null)
        {
            WarMagic.Show(new TextObject("{=fc_contacts_missing_template}This contact could not be created."));
            return;
        }

        hero.SetHasMet();
        GameMenu.SwitchToMenu("town");
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, MobileParty.MainParty.Party, noHorse: true, noWeapon: true),
            new ConversationCharacterData(hero.CharacterObject, town.Party, noHorse: true, noWeapon: true));
    }

    private static Hero CreateContact(Contact contact, Settlement town)
    {
        var template = ChooseTemplate(contact, town);
        if (template == null)
            return null;

        Hero hero = HeroCreator.CreateSpecialHero(template, town, age: contact.Role == "veteran" ? 39 : 30);
        contact.HeroId = hero.StringId;
        hero.SetName(new TextObject(contact.Name), new TextObject(contact.FirstName));
        hero.SetNewOccupation(Occupation.Special);
        hero.ChangeState(Hero.CharacterStates.Active);
        hero.CharacterObject.HiddenInEncyclopedia = false;
        EnterSettlementAction.ApplyForCharacterOnly(hero, town);
        string summary = new TextObject("{=fc_contacts_self_memory}I agreed to meet the player in {FC_TOWN} and hear why they sought me out.")
            .SetTextVariable("FC_TOWN", town.Name).ToString();
        if (Roles.TryGetValue(contact.Role, out string role))
            summary += " " + new TextObject("{=fc_contacts_self_role}My occupation is {FC_ROLE}.")
                .SetTextVariable("FC_ROLE", new TextObject(role)).ToString();
        CrNpcMemory.AddMemory(new CrMemoryEntry { NpcId = hero.StringId, Kind = "Agreement", Summary = summary, Private = true, SourceMod = Source });
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Named contact created at the player's request: " + hero.StringId);
        return hero;
    }
}
