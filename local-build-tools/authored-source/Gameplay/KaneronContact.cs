using System;
using System.Collections.Generic;
using System.Linq;
using FantasyCalradia.Roleplay;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class KaneronContact : CampaignBehaviorBase
{
    private const string Source = "FantasyCalradiaRaces.Kaneron";
    private const string RememberAction = "fc_remember_kaneron";
    private const string TemplateId = "fc_battania_elf_alder_veteran";
    private static readonly KaneronFacts[] FactFlags = { KaneronFacts.Name, KaneronFacts.Epithet, KaneronFacts.Elf, KaneronFacts.Reclusive };
    private static bool _installed;
    private static bool _actionRegistered;
    private List<string> _heard = new List<string>();
    private Hero _kaneron;
    private string _pendingSession;
    private string _pendingListener;
    private KaneronFacts _pendingFacts;

    private static KaneronContact Current => Campaign.Current?.GetCampaignBehavior<KaneronContact>();

    internal static void Install()
    {
        if (_installed)
            return;

        var result = RoleplayBridge.Register(new ExternalActionSpec
        {
            Name = RememberAction,
            SourceMod = Source,
            Description = "Privately remember the player naming Kaneron. This never creates an NPC.",
            WhenToEmit = new[] { "The player identifies or mentions Kaneron the Darksplitter in ordinary conversation." },
            WhenNotToEmit = new[] { "Only the NPC or narration supplies that name, or the player names somebody else." },
            Guidance = facts => Current?.GuideInterpreter(facts),
            Execute = request => new ActionResult { Success = Current?.RememberPending(request.Facts.NpcId) == true },
        });
        _actionRegistered = result == ActionRegistrationResult.Registered;
        RoleplayBridge.Ended += OnConversationEnded;
        RoleplayBridge.RegisterSource(Network, facts => facts.IsPlayer || facts.SeenByOther ? null : Current?.Context(facts.HeroId));
        _installed = true;
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Kaneron dialogue action: " + result);
    }

    internal static void Uninstall()
    {
        if (!_installed)
            return;
        RoleplayBridge.Ended -= OnConversationEnded;
        if (_actionRegistered)
            RoleplayBridge.Unregister(RememberAction);
        RoleplayBridge.UnregisterSource(Network);
        _actionRegistered = false;
        _installed = false;
    }

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("fcKaneronHeardFacts", ref _heard);
        dataStore.SyncData("fcKaneronHero", ref _kaneron);
        SyncNetwork(dataStore);
        _heard ??= new List<string>();
    }

    private string GuideInterpreter(ActionGuidanceContext context)
    {
        _pendingSession = RoleplayBridge.OpenSessionId;
        _pendingListener = context.Npc.NpcId;
        _pendingFacts = KaneronMention.Read(context.PlayerMessage);
        return string.IsNullOrEmpty(_pendingSession) || NewFacts(_pendingListener, _pendingFacts) == KaneronFacts.None ? null
            : "The player just named Kaneron (Канэрон). Use [ACTION] type: " + RememberAction +
              " [/ACTION] to remember what was heard, even if this NPC has never heard of him. Make no claims of a meeting.";
    }

    private bool RememberPending(string npcId) =>
        !string.IsNullOrEmpty(_pendingSession) && _pendingSession == RoleplayBridge.OpenSessionId &&
        _pendingListener == npcId && Remember(npcId, _pendingFacts);

    private static void OnConversationEnded(ConversationLog log)
    {
        if (Current is not KaneronContact contact || log.SaveId != Campaign.Current.UniqueGameId)
            return;

        contact._pendingSession = null;
        contact.Listen(log);
        if (contact._kaneron?.StringId == log.NpcId)
            return;
        KaneronFacts facts = KaneronFacts.None;
        foreach (var line in log.Lines)
            if (line.IsPlayer && !line.IsNarration)
                facts |= KaneronMention.Read(line.Text);
        contact.Remember(log.NpcId, facts);
    }

    private bool Remember(string npcId, KaneronFacts facts)
    {
        if (_kaneron?.StringId == npcId || facts == KaneronFacts.None || string.IsNullOrEmpty(npcId) || npcId == Hero.MainHero?.StringId)
            return false;

        KaneronFacts newFacts = NewFacts(npcId, facts);
        if (newFacts == KaneronFacts.None)
            return true;

        bool first = _heard.Count == 0;
        var summary = new TextObject("{=fc_kaneron_heard}The player mentioned Kaneron. This is the player's account.");
        var detail = new List<TextObject> { summary };
        if ((newFacts & KaneronFacts.Epithet) != 0)
            detail.Add(new TextObject("{=fc_kaneron_heard_title}The player called him the Darksplitter."));
        if ((newFacts & KaneronFacts.Elf) != 0)
            detail.Add(new TextObject("{=fc_kaneron_heard_elf}The player described him as an elf."));
        if ((newFacts & KaneronFacts.Reclusive) != 0)
            detail.Add(new TextObject("{=fc_kaneron_heard_reclusive}According to the player, he keeps out of public view."));

        var result = RoleplayBridge.AddMemory(new MemoryEntry
        {
            NpcId = npcId,
            Kind = "Hearsay",
            Summary = string.Join(" ", detail.Select(text => text.ToString())),
            Private = true,
            SourceMod = Source,
        });
        if (result != MemoryResult.Added)
            return false;

        foreach (KaneronFacts fact in FactFlags)
            if ((newFacts & fact) != 0)
                _heard.Add(FactKey(npcId, fact));

        if (first)
            WarMagic.Show(new TextObject("{=fc_kaneron_lead}Ask two local notables about the resistance to find Kaneron."));
        return true;
    }

    private KaneronFacts NewFacts(string npcId, KaneronFacts facts)
    {
        foreach (KaneronFacts fact in FactFlags)
            if ((facts & fact) != 0 && _heard.Contains(FactKey(npcId, fact)))
                facts &= ~fact;
        return facts;
    }

    private static string FactKey(string npcId, KaneronFacts fact) => npcId + "/" + (int)fact;
}
