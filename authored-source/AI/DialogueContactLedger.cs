using System;
using System.Collections.Generic;
using System.Linq;
using CalradiaRemembers;
using NpcMemoryService.Core.Extension;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class DialogueContactLedger : CampaignBehaviorBase
{
    private const string Source = "FantasyCalradiaRaces.DialogueContacts";
    private const string RememberAction = "fc_remember_contact";
    private const int ContactLimit = 48;
    private static bool _installed;
    private static bool _actionRegistered;
    private readonly List<Contact> _contacts = new List<Contact>();
    private List<string> _listeners = new List<string>();
    private List<string> _saved = new List<string>();
    private readonly List<(string Speaker, Draft Contact)> _pendingReplies = new List<(string, Draft)>();
    private string _session;
    private string _speaker;
    private string _playerLine;

    private static DialogueContactLedger Current => Campaign.Current?.GetCampaignBehavior<DialogueContactLedger>();

    internal static void Install()
    {
        if (_installed)
            return;

        var result = CrActions.Register(new ExternalActionSpec
        {
            Name = RememberAction,
            SourceMod = Source,
            Description = "Remember a newly named third person as a private contact after an actual mention.",
            WhenToEmit = new[] { "The player names a distinct new person, or the NPC introduces one by name in their actual spoken reply." },
            WhenNotToEmit = new[] { "The name belongs to an existing hero, place, faction, or the current speaker, or appears only in narration, a joke or a hypothetical example." },
            Parameters = new[]
            {
                new ExternalActionParam("name", "The person's name in its natural form, preserving the original language."),
                new ExternalActionParam("quote", "The exact spoken form of the name in this turn, including any case ending."),
                new ExternalActionParam("speaker", "player or npc, whichever actually said the name."),
                new ExternalActionParam("role", "If stated: scribe, courier, veteran, merchant, healer, artisan or scout; otherwise unknown."),
                new ExternalActionParam("race", "If stated: human, elf, high_elf, dark_elf, dwarf, orc, northern_orc, goblin, beastman, lizard or amber_demon; otherwise unknown."),
                new ExternalActionParam("sex", "If indicated by the spoken introduction: female, male or unknown."),
                new ExternalActionParam("town", "The name of a real town explicitly connected to the person, or an empty value."),
            },
            Guidance = context => Current?.CaptureTurn(context),
            Execute = request => new ActionResult { Success = Current?.RememberProposal(request) == true },
        });
        _actionRegistered = result == ActionRegistrationResult.Registered;
        CrConversation.Ended += OnConversationEnded;
        _installed = true;
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Named contacts dialogue action: " + result);
    }

    internal static void Uninstall()
    {
        if (!_installed)
            return;
        CrConversation.Ended -= OnConversationEnded;
        if (_actionRegistered)
            CrActions.Unregister(RememberAction);
        _actionRegistered = false;
        _installed = false;
    }

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);

    public override void SyncData(IDataStore dataStore)
    {
        if (dataStore.IsSaving)
            _saved = _contacts.Select(contact => contact.Save()).ToList();
        dataStore.SyncData("fcDialogueContactRecords", ref _saved);
        dataStore.SyncData("fcDialogueContactListeners", ref _listeners);
        if (!dataStore.IsLoading)
            return;

        _contacts.Clear();
        _listeners ??= new List<string>();
        foreach (string row in _saved ?? Enumerable.Empty<string>())
            if (Contact.Read(row) is Contact contact)
                _contacts.Add(contact);
    }

    private string CaptureTurn(ActionGuidanceContext context)
    {
        string id = CrConversation.OpenSessionId;
        if (string.IsNullOrEmpty(id))
            return null;
        if (_session != id)
            _pendingReplies.Clear();
        _session = id;
        _speaker = context.Npc.NpcId;
        _playerLine = context.PlayerMessage;

        return "For a distinctly introduced new person, use fc_remember_contact with the exact spoken name. " +
               "Do not invent a person or a name to use the action. The action only records the mention.";
    }

    private bool RememberProposal(ActionRequest request)
    {
        if (_session == null || _session != CrConversation.OpenSessionId || _speaker != request.Facts.NpcId ||
            Draft.Read(request.Parameters) is not Draft draft)
            return false;

        if (DialogueContactName.HasQuote(_playerLine, draft.Quote))
            return Record(_speaker, draft, _playerLine, introducedByNpc: false);

        if (!draft.FromNpc || _pendingReplies.Count >= 12)
            return false;

        _pendingReplies.Add((_speaker, draft));
        return true;
    }

    private static void OnConversationEnded(CrConversationLog log)
    {
        if (Current is not DialogueContactLedger ledger || log.SaveId != Campaign.Current.UniqueGameId || log.SessionId != ledger._session)
            return;

        var pending = ledger._pendingReplies.ToArray();
        ledger._pendingReplies.Clear();
        ledger._session = null;
        ledger._playerLine = null;
        foreach (var reply in pending)
        {
            var spoken = log.Lines.LastOrDefault(line => !line.IsPlayer && !line.IsNarration && line.SpeakerId == reply.Speaker &&
                DialogueContactName.HasQuote(line.Text, reply.Contact.Quote));
            if (spoken != null)
                ledger.Record(reply.Speaker, reply.Contact, spoken.Text, introducedByNpc: true);
        }
    }

    private bool Record(string listener, Draft draft, string evidence, bool introducedByNpc)
    {
        if (string.IsNullOrEmpty(listener) || listener == Hero.MainHero?.StringId || IsPlaceOrFaction(draft.Name) || KaneronContact.Reserved(draft.Name))
            return false;

        var (contact, ambiguous) = FindContact(draft.Name);
        if (ambiguous)
            return false;
        bool newContact = contact == null;
        if (newContact)
        {
            if (_contacts.Count >= ContactLimit || IsExistingHero(draft.Name))
                return false;
            var town = MeetingTown(draft.Town, evidence);
            if (town == null)
                return false;
            contact = new Contact(draft.Name, draft.Role, draft.Race, draft.Female, town.StringId);
        }

        string memoryKey = listener + "/" + contact.Name;
        if (!_listeners.Contains(memoryKey))
        {
            var text = new TextObject(introducedByNpc
                ? "{=fc_contacts_npc_memory}I mentioned {FC_CONTACT} to the player during our conversation."
                : "{=fc_contacts_player_memory}The player mentioned someone named {FC_CONTACT}. I know this from the player's account.")
                .SetTextVariable("FC_CONTACT", contact.Name);
            string summary = text.ToString();
            if (Roles.TryGetValue(contact.Role, out string role))
                summary += " " + new TextObject("{=fc_contacts_heard_role}The occupation mentioned was {FC_ROLE}.")
                    .SetTextVariable("FC_ROLE", new TextObject(role)).ToString();
            if (CrNpcMemory.AddMemory(new CrMemoryEntry
                {
                    NpcId = listener, Kind = "Hearsay", Summary = summary, Private = true, SourceMod = Source,
                }) != MemoryResult.Added)
                return false;
            _listeners.Add(memoryKey);
        }

        if (newContact)
        {
            _contacts.Add(contact);
            WarMagic.Show(new TextObject("{=fc_contacts_lead}New contact: {FC_CONTACT}. Look for the meeting option in {FC_TOWN}.")
                .SetTextVariable("FC_CONTACT", contact.Name).SetTextVariable("FC_TOWN", Settlement.Find(contact.TownId).Name));
        }
        return true;
    }

    private (Contact Contact, bool Ambiguous) FindContact(string name)
    {
        var exact = _contacts.FirstOrDefault(contact => string.Equals(contact.Name, name, StringComparison.OrdinalIgnoreCase));
        if (exact != null)
            return (exact, false);
        var matches = _contacts.Where(contact => DialogueContactName.Matches(contact.Name, name) ||
            (!name.Contains(" ") && DialogueContactName.Matches(contact.FirstName, name))).Take(2).ToArray();
        return (matches.Length == 1 ? matches[0] : null, matches.Length > 1);
    }

    private static bool IsExistingHero(string name) => Hero.AllAliveHeroes.Concat(Hero.DeadOrDisabledHeroes).Any(hero =>
        DialogueContactName.Matches(DialogueContactName.Clean(hero.Name?.ToString()), name) ||
        (!name.Contains(" ") && DialogueContactName.Matches(DialogueContactName.Clean(hero.FirstName?.ToString()), name)));

    private static bool IsPlaceOrFaction(string name) =>
        Settlement.All.Any(town => DialogueContactName.Matches(DialogueContactName.Clean(town.Name?.ToString()), name)) ||
        Kingdom.All.Any(kingdom => DialogueContactName.Matches(DialogueContactName.Clean(kingdom.Name?.ToString()), name)) ||
        Clan.All.Any(clan => DialogueContactName.Matches(DialogueContactName.Clean(clan.Name?.ToString()), name));

    private static bool IsSafeTown(Settlement town) => town?.IsTown == true && !town.IsUnderSiege &&
        Hero.MainHero?.IsPrisoner == false && Clan.PlayerClan != null && !town.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction);

    private static Settlement MeetingTown(string namedTown, string evidence)
    {
        if (DialogueContactName.HasQuote(evidence, namedTown))
        {
            Settlement named = Settlement.All.FirstOrDefault(town => IsSafeTown(town) &&
                DialogueContactName.Matches(DialogueContactName.Clean(town.Name?.ToString()), namedTown));
            if (named != null)
                return named;
        }

        if (IsSafeTown(Settlement.CurrentSettlement))
            return Settlement.CurrentSettlement;
        var playerPosition = TaleWorlds.CampaignSystem.Party.MobileParty.MainParty.GetPosition2D;
        return Settlement.All.Where(IsSafeTown).OrderBy(town => town.GetPosition2D.DistanceSquared(playerPosition)).FirstOrDefault();
    }

    private sealed class Draft
    {
        internal string Name;
        internal string Quote;
        internal string Role;
        internal string Race;
        internal bool Female;
        internal bool FromNpc;
        internal string Town;

        internal static Draft Read(IReadOnlyDictionary<string, string> input)
        {
            if (input == null)
                return null;
            string Param(string key) => input.TryGetValue(key, out string value) ? value?.Trim() ?? "" : "";
            string name = DialogueContactName.Clean(Param("name"));
            string quote = DialogueContactName.Clean(Param("quote"));
            if (!DialogueContactName.IsValid(name) || quote.Length == 0 ||
                !DialogueContactName.IsValid(char.ToUpperInvariant(quote[0]) + quote.Substring(1)) ||
                !DialogueContactName.Matches(name, quote) || KaneronMention.Read(name + " " + quote) != KaneronFacts.None)
                return null;

            string race = Param("race").ToLowerInvariant();
            return new Draft
            {
                Name = name, Quote = quote, Role = RoleCode(Param("role")),
                Race = RaceContactTemplates.RaceTemplates.ContainsKey(race) ? race : "human", Female = Param("sex").Equals("female", StringComparison.OrdinalIgnoreCase),
                FromNpc = Param("speaker").Equals("npc", StringComparison.OrdinalIgnoreCase), Town = DialogueContactName.Clean(Param("town")),
            };
        }
    }

    private sealed class Contact
    {
        internal readonly string Name;
        internal readonly string Role;
        internal readonly string Race;
        internal readonly bool Female;
        internal readonly string TownId;
        internal string HeroId;
        internal string FirstName => Name.Split(' ')[0];

        internal Contact(string name, string role, string race, bool female, string townId)
        {
            Name = name;
            Role = role;
            Race = race;
            Female = female;
            TownId = townId;
        }

        internal string Save() => string.Join("\t", Name, Role, Race, Female ? "F" : "M", TownId, HeroId ?? "");

        internal static Contact Read(string row)
        {
            var fields = row?.Split('\t');
            if (fields?.Length != 6 || !DialogueContactName.IsValid(fields[0]) || string.IsNullOrWhiteSpace(fields[4]))
                return null;
            return new Contact(fields[0], fields[1], fields[2], fields[3] == "F", fields[4])
            {
                HeroId = fields[5].Length != 0 ? fields[5] : null,
            };
        }
    }
}
