using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FantasyCalradia.Roleplay;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class KaneronContact
{
    private const string Network = "FantasyCalradiaRaces.Resistance";
    private const string Menu = "fc_resistance";
    private sealed class Story
    {
        internal readonly string Race;
        internal readonly bool Female;
        internal readonly int Age;
        internal readonly string Name, Given, Past, Mandate, First, Second;
        internal Story(XElement e)
        {
            Race = (string)e.Attribute("race");
            Age = (int)e.Attribute("age");
            Female = (bool)e.Attribute("female");
            Name = (string)e.Attribute("name");
            Given = (string)e.Attribute("given");
            Past = (string)e.Attribute("past");
            Mandate = (string)e.Attribute("mandate");
            First = (string)e.Attribute("first");
            Second = (string)e.Attribute("second");
        }
    }

    private static readonly Dictionary<string, Story> Stories = new Dictionary<string, Story>();
    private static readonly Dictionary<string, string> Seats = new Dictionary<string, string>();
    private static readonly List<string> ReservedNames = new List<string>();
    private List<string> _sources = new List<string>();
    private List<string> _places = new List<string>();
    private readonly Dictionary<string, Hero> _leaders = new Dictionary<string, Hero>();

    internal static void LoadStories(XElement root)
    {
        Stories.Clear();
        Seats.Clear();
        ReservedNames.Clear();
        foreach (var e in root.Elements("Resistance"))
        {
            var story = new Story(e);
            Stories.Add(story.Race, story);
            ReservedNames.Add(story.Given);
        }
        foreach (var e in root.Elements("Homeland"))
            Seats.Add((string)e.Attribute("town"), (string)e.Attribute("race"));
    }

    internal static bool Reserved(string name) => ReservedNames.Any(given =>
        DialogueContactName.Matches(new TextObject(given).ToString(), name.Split(' ')[0]) ||
        DialogueContactName.Matches(given.Substring(given.IndexOf('}') + 1), name.Split(' ')[0]));

    private void SyncNetwork(IDataStore store)
    {
        store.SyncData("fcResistanceSources", ref _sources);
        store.SyncData("fcResistancePlaces", ref _places);
        _sources ??= new List<string>();
        _places ??= new List<string>();
        // Keep the original saved Hero reference, including its conversations and renames.
        foreach (string race in Stories.Keys)
        {
            if (race == "elf")
                continue;
            _leaders.TryGetValue(race, out Hero leader);
            store.SyncData("fcResistanceLeader_" + race, ref leader);
            _leaders[race] = leader;
        }
    }

    private Hero Leader(string race) => race == "elf" ? _kaneron : _leaders.TryGetValue(race, out Hero hero) ? hero : null;
    internal static bool Represents(Hero hero, string race) => hero != null && race != null && Current?.Leader(race) == hero;
    internal static Hero CandidateForCouncil(string race, Settlement town)
    {
        if (race == null || town == null || Current is not KaneronContact contact ||
            !Stories.TryGetValue(race, out var story))
            return null;
        Hero hero = contact.Leader(race) ?? contact.CreateLeader(story, town);
        return hero?.IsAlive == true && !hero.IsDisabled && !hero.IsPrisoner && !hero.IsPlayerCompanion &&
            hero.Clan == null && hero.PartyBelongedTo == null ? hero : null;
    }

    internal static string DefaultBiography(Hero hero)
    {
        var contact = Current;
        var story = contact == null ? null : Stories.Values.FirstOrDefault(s => contact.Leader(s.Race) == hero);
        return story == null ? null : new TextObject("{=fc_secession_bio_default_secret}{FC_PAST} In confidence: {FC_MANDATE}")
            .SetTextVariable("FC_PAST", new TextObject(story.Past))
            .SetTextVariable("FC_MANDATE", new TextObject(story.Mandate)).ToString();
    }
    private static Story ForTown(Settlement town) => town != null && Seats.TryGetValue(town.StringId, out string race)
        && Stories.TryGetValue(race, out var story) ? story : null;
    private static Story Local => ForTown(Settlement.CurrentSettlement);
    private int Count(Story s) => Leader(s.Race) != null ? 2 : _sources.Count(k => k.StartsWith(s.Race + "/", StringComparison.Ordinal));
    private Settlement Rendezvous(Story s)
    {
        if (Leader(s.Race) is Hero leader)
            return leader.CurrentSettlement;
        if (s.Race == "elf")
            return Settlement.Find(District.Glanys);
        string row = _places.FirstOrDefault(k => k.StartsWith(s.Race + "/", StringComparison.Ordinal));
        return row == null ? null : Settlement.Find(row.Substring(s.Race.Length + 1));
    }

    private bool CanTell(Story s, Hero h, Settlement town) => s != null && h != null && town != null &&
        h.IsNotable && h.CurrentSettlement == town && h.IsAlive && !h.IsPrisoner && !h.IsDisabled &&
        h != Hero.MainHero && !town.IsUnderSiege && Count(s) < 2 && !_sources.Contains(s.Race + "/" + h.StringId);

    private Hero Witness(Story s, Settlement town) => s == null || town == null ? null :
        town.Notables.FirstOrDefault(h => CanTell(s, h, town));

    private static string Plain(string key) => new TextObject(key).ToString();
    private string Clue(Story s) => Count(s) == 0 ? s.First : s.Second;
    private CharacterTextEntry[] Context(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;
        foreach (Story s in Stories.Values)
            if (Leader(s.Race)?.StringId == id)
                return RoleplayBridge.HasBiography(id) ? null : new[]
                {
                    new CharacterTextEntry { Section = CharacterTextSection.Backstory, Lean = true, Text = Plain(s.Past) },
                    new CharacterTextEntry { Section = CharacterTextSection.Private, Lean = true,
                        Text = "True even if once denied. Reveal only in confidence. " + Plain(s.Mandate) }
                };
        var h = Hero.Find(id);
        var town = h?.CurrentSettlement;
        var local = ForTown(town);
        if (!CanTell(local, h, town))
            return null;
        return new[] { new CharacterTextEntry { Section = CharacterTextSection.Private, Lean = true,
            Text = "If asked about the local resistance, tell this rumour in your own words, keeping the key detail: " + Plain(Clue(local)) } };
    }

    internal static bool Inquiry(string line) => !string.IsNullOrWhiteSpace(line) &&
        Regex.IsMatch(line, @"\b(сопротивлени\w*|подполь\w*|повстан\w*|независимост\w*|восстани\w*|resistance|underground|independence|rebels|uprising)\b", RegexOptions.IgnoreCase) &&
        Regex.IsMatch(line, @"\?|\b(расскаж\w*|слыш\w*|слух\w*|кто|ищу|знаешь|знаете|tell|heard|who|rumou?rs?)\b", RegexOptions.IgnoreCase);

    internal static bool Echo(string line, string clue)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;
        // A refusal, silence or a witness interjection alone must not count as a lead.
        var text = line.ToLowerInvariant();
        return Regex.Matches(clue.ToLowerInvariant(), @"\p{L}{5,}").Cast<Match>()
            .Select(m => m.Value.Substring(0, 5)).Distinct().Count(stem => Regex.IsMatch(text, @"\b" + stem)) >= 2;
    }

    private void Listen(ConversationLog log)
    {
        Hero h = Hero.Find(log.NpcId);
        Settlement town = h?.CurrentSettlement;
        Story s = ForTown(town);
        if (!CanTell(s, h, town))
            return;
        bool asked = false;
        foreach (var line in log.Lines)
        {
            if (line.IsNarration)
                continue;
            if (line.IsPlayer)
                asked = Inquiry(line.Text);
            else if (asked && line.SpeakerId == h.StringId && Echo(line.Text, Plain(Clue(s))))
            {
                Learn(s, h, town);
                break;
            }
        }
    }

    private void Learn(Story s, Hero h, Settlement town)
    {
        if (!CanTell(s, h, town) || ForTown(town) != s)
            return;
        _sources.Add(s.Race + "/" + h.StringId);
        if (Count(s) == 2)
            _places.Add(s.Race + "/" + town.StringId);
        WarMagic.Show(Status(s));
    }

    private TextObject Status(Story s)
    {
        if (s == null)
            return TextObject.GetEmpty();
        if (Count(s) < 2)
            return new TextObject("{=fc_secession_trail}Ask two different local notables about the resistance. Accounts heard: {FC_COUNT}/2.")
                .SetTextVariable("FC_COUNT", Count(s));
        var town = Rendezvous(s);
        if (town == null || Leader(s.Race)?.IsAlive == false)
            return new TextObject("{=fc_secession_absent}The contact is unavailable.");
        return new TextObject("{=fc_secession_found}The two accounts lead to {FC_NAME}. A private meeting is possible in {FC_TOWN}.")
            .SetTextVariable("FC_NAME", Leader(s.Race)?.Name ?? new TextObject(s.Name)).SetTextVariable("FC_TOWN", town.Name);
    }

    private void RegisterMenus(CampaignGameStarter starter)
    {
        starter.AddGameMenuOption("town", "fc_kaneron_meet", "{=fc_secession_private}Meet {FC_CONTACT_NAME} in private",
            args => _kaneron != null && Local?.Race == "elf" && MeetingOption(args), _ => Meet(), index: 11);
        starter.AddGameMenuOption("town", "fc_network_open", "{=fc_secession_rumours}Rumours of the resistance", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
            return Local != null && !(_kaneron != null && Local.Race == "elf" && CanMeet(Local, Settlement.CurrentSettlement));
        }, _ => Open(), index: 11);
        starter.AddGameMenu(Menu, "{FC_NETWORK_TEXT}", _ => { });
        starter.AddGameMenuOption(Menu, "fc_network_ask", "{=fc_secession_witness}Ask {FC_WITNESS} in confidence", args =>
        {
            Hero h = Witness(Local, Settlement.CurrentSettlement);
            if (h == null)
                return false;
            MBTextManager.SetTextVariable("FC_WITNESS", h.Name);
            args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
            return true;
        }, _ =>
        {
            var s = Local;
            var town = Settlement.CurrentSettlement;
            var h = Witness(s, town);
            if (h == null)
                return;
            var quote = new TextObject("{=fc_secession_account}{FC_WITNESS}: “{FC_QUOTE}”\n\n{FC_TRAIL}")
                .SetTextVariable("FC_WITNESS", h.Name).SetTextVariable("FC_QUOTE", new TextObject(Clue(s)));
            Learn(s, h, town);
            Open(quote.SetTextVariable("FC_TRAIL", Status(s)));
        });
        starter.AddGameMenuOption(Menu, "fc_network_meet", "{=fc_secession_private}Meet {FC_CONTACT_NAME} in private",
            args => MeetingOption(args), _ => Meet());
        starter.AddGameMenuOption(Menu, "fc_network_exit", "{=fc_secession_return}Return to town", args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Leave;
            return true;
        }, _ => GameMenu.SwitchToMenu("town"), isLeave: true);
        starter.AddDialogLine("fc_network_greeting", "start", "hero_main_options",
            "{=fc_secession_greeting}You found me. Before I say more, tell me what freedom means to you.",
            () => Hero.OneToOneConversationHero is Hero hero && Stories.Keys.Any(race => Leader(race) == hero), null, 115);
    }

    private void Open(TextObject text = null)
    {
        MBTextManager.SetTextVariable("FC_NETWORK_TEXT", text ?? Status(Local));
        GameMenu.SwitchToMenu(Menu);
    }

    private bool MeetingOption(MenuCallbackArgs args)
    {
        var s = Local;
        if (!CanMeet(s, Settlement.CurrentSettlement))
            return false;
        args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
        MBTextManager.SetTextVariable("FC_CONTACT_NAME", Leader(s.Race)?.Name ?? new TextObject(s.Name));
        return true;
    }

    private bool CanMeet(Story s, Settlement town)
    {
        if (s == null || town == null || town.IsUnderSiege || Hero.MainHero?.IsPrisoner != false ||
            Count(s) < 2 || Rendezvous(s) != town)
            return false;
        Hero h = Leader(s.Race);
        return h == null || (h.IsAlive && !h.IsDisabled && !h.IsPrisoner && !h.IsPlayerCompanion && h.PartyBelongedTo == null);
    }

    private Hero CreateLeader(Story s, Settlement town)
    {
        var template = s.Race == "elf" ? District.FindTroop(TemplateId) : RaceContactTemplates.TemplateForRace(s.Race, s.Female);
        if (template == null)
            return null;

        var hero = HeroCreator.CreateSpecialHero(template, town, age: s.Age);
        if (s.Race == "elf")
            _kaneron = hero;
        else
            _leaders[s.Race] = hero;
        if (s.Race == "elf")
            hero.SetName(new TextObject("{=fc_kaneron_full_name}Kaneron the Darksplitter"), new TextObject("{=fc_kaneron_first_name}Kaneron"));
        else
            hero.SetName(new TextObject(s.Name), new TextObject(s.Given));
        hero.SetNewOccupation(Occupation.Special);
        hero.ChangeState(Hero.CharacterStates.Active);
        hero.CharacterObject.HiddenInEncyclopedia = false;
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Resistance contact: " + s.Race + " " + hero.StringId);
        return hero;
    }

    private void Meet()
    {
        Story s = Local;
        Settlement town = Settlement.CurrentSettlement;
        if (!CanMeet(s, town))
            return;
        Hero h = Leader(s.Race) ?? CreateLeader(s, town);
        if (h == null)
        {
            WarMagic.Show(new TextObject("{=fc_secession_absent}The contact is unavailable."));
            return;
        }
        if (h.CurrentSettlement != town)
            EnterSettlementAction.ApplyForCharacterOnly(h, town);
        h.SetHasMet();
        GameMenu.SwitchToMenu("town");
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, MobileParty.MainParty.Party, noHorse: true, noWeapon: true),
            new ConversationCharacterData(h.CharacterObject, town.Party, noHorse: true, noWeapon: true));
    }
}
