using System;
using System.Linq;
using FantasyCalradia.Roleplay;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const string DialogueAction = "fc_manage_independence";
    private static bool _registered;
    private string _organizer;
    private string _session;
    private string _speaker;
    private string _playerLine;
    private string _lastCauseLine;
    private string[] _namedTowns = Array.Empty<string>();

    internal static void InstallAction()
    {
        if (_registered)
            return;

        var result = RoleplayBridge.Register(new ExternalActionSpec
        {
            Name = DialogueAction,
            SourceMod = Source,
            Description = "Privately handle a concrete step in an independence plot requested by the player.",
            WhenToEmit = new[]
            {
                "The player explicitly asks to organize a movement and this NPC agrees, or this NPC unequivocally pledges their own support.",
                "The player explicitly commits 750 denars, orders the signal, or calls off the plot, and this NPC acknowledges and accepts the order.",
                "The player asks an organizer or supporter for the actual status of the movement.",
                "A pledged clan leader accepts the player's explicit personal oath of fealty.",
            },
            WhenNotToEmit = new[] { "Speculation, conditional bargains, an NPC suggestion the player has not accepted, or a request about a different plot." },
            Parameters = new[]
            {
                new ExternalActionParam("step", "plan, support, finance, signal, cancel, status or swear. Use at most one step per reply."),
                new ExternalActionParam("town", "For plan only: the exact spoken city name in the player's request, without a preposition. May be empty when meeting in that city."),
            },
            Guidance = context => Current?.ExplainDialogue(context),
            Execute = request => Current?.ApplyDialogue(request) ?? new ActionResult { Success = false },
        });
        _registered = result == ActionRegistrationResult.Registered;
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Independence dialogue action: " + result);
        InstallVolunteerAction();
    }

    internal static void UninstallAction()
    {
        if (_registered)
            RoleplayBridge.Unregister(DialogueAction);
        if (_councilActionRegistered)
            RoleplayBridge.Unregister(CouncilAction);
        if (_volunteerActionRegistered)
            RoleplayBridge.Unregister(VolunteerAction);
        _registered = false;
        _councilActionRegistered = false;
        _volunteerActionRegistered = false;
    }

    private string ExplainDialogue(ActionGuidanceContext context)
    {
        string session = RoleplayBridge.OpenSessionId;
        if (_session != session || _speaker != context.Npc.NpcId)
            _lastCauseLine = null;
        _session = session;
        _speaker = context.Npc.NpcId;
        _playerLine = context.PlayerMessage;
        _namedTowns = Array.Empty<string>();
        if (_session == null || string.IsNullOrEmpty(_speaker) || string.IsNullOrWhiteSpace(_playerLine))
            return null;
        if (IndependenceIntent.MentionsCause(_playerLine))
            _lastCauseLine = _playerLine;
        if (IndependenceIntent.Allows("swear", _playerLine) && _pledges.Contains(_speaker))
        {
            _lastCauseLine ??= _playerLine;
            return "The player offers a personal oath of fealty. If you are the head of your clan and accept this oath, use fc_manage_independence with step=swear. This is a bond with your person.";
        }
        if (_lastCauseLine == null)
            return null;

        if (context.MentionedSettlements != null)
            _namedTowns = context.MentionedSettlements.Where(place => !string.IsNullOrEmpty(place.Id) &&
                DialogueContactName.HasQuote(_playerLine, DialogueContactName.Clean(place.Name)))
                .Select(place => place.Id).Where(id => Settlement.Find(id)?.IsTown == true).Distinct().ToArray();

        if (_townId == null)
            return "When the player asks you to start organizing an independence movement and you agree, use fc_manage_independence with step=plan and the city they named. Planning does not start the uprising.";

        Settlement town = Town;
        Hero speaker = Hero.Find(_speaker);
        if (town == null || speaker == null)
            return null;
        if (CanDirect(speaker))
            return "The independence plot concerns " + town.Name + ". Use fc_manage_independence for a requested status, an explicit payment of 750 denars, a clear order to signal the uprising or call it off, or for your first pledge. Let the game confirm the result.";
        if (!_queued && _rebelClan == null && MayPledge(speaker, town))
            return "If you freely pledge your own support for independence of " + town.Name + ", use fc_manage_independence with step=support.";
        return null;
    }

    private ActionResult ApplyDialogue(ActionRequest request)
    {
        string npcId = request.Facts.NpcId;
        if (_session == null || _session != RoleplayBridge.OpenSessionId || _speaker != npcId || _lastCauseLine == null ||
            request.Parameters == null || !request.Parameters.TryGetValue("step", out string proposed) ||
            string.IsNullOrWhiteSpace(proposed) || Hero.Find(npcId) is not Hero speaker || speaker == Hero.MainHero ||
            !speaker.IsAlive || speaker.IsDisabled || speaker.IsPrisoner || Hero.MainHero?.IsPrisoner != false)
            return new ActionResult { Success = false };

        string step = proposed.Trim().ToLowerInvariant();
        if (!IndependenceIntent.Allows(step, _playerLine))
            return new ActionResult { Success = false };

        if (step == "plan")
            return PlanFromDialogue(request, speaker);

        Settlement town = Town;
        if (town == null)
            return Reply(false, new TextObject("{=fc_secession_no_plan}There is no independence movement to act for yet."));
        if (_namedTowns.Length != 0 && !_namedTowns.Contains(town.StringId))
            return Reply(false, new TextObject("{=fc_secession_different_town}The current movement concerns {FC_TOWN}. No action was taken for a different city.")
                .SetTextVariable("FC_TOWN", town.Name));
        if (step == "support")
            return RecordPledge(npcId);
        if (!CanDirect(speaker))
            return Reply(false, new TextObject("{=fc_secession_not_member}Give that instruction to an organizer or a pledged supporter."));

        switch (step)
        {
            case "status":
                return Reply(true, CouncilStatus(town));
            case "finance":
                if (!Appeal(town))
                    return Reply(false, new TextObject("{=fc_secession_finance_blocked}No payment was taken. An appeal needs two supporters, including one from the local race, 750 denars, loyalty above 45 and seven days since any previous appeal."));
                return Reply(true, new TextObject("{=fc_secession_financed}The council in {FC_TOWN} received 750 denars for its appeal. City loyalty is now {FC_LOYALTY}.")
                    .SetTextVariable("FC_TOWN", town.Name).SetTextVariable("FC_LOYALTY", (int)town.Town.Loyalty));
            case "signal":
                return Queue(town) ? Reply(true, CouncilStatus(town))
                    : Reply(false, new TextObject("{=fc_secession_signal_blocked}No signal was sent. Check the existing order, supporters, city loyalty and control of the city."));
            case "cancel":
                return Cancel() ? Reply(true, new TextObject("{=fc_secession_called_off}The council stood down. Any pending signal has been withdrawn."))
                    : Reply(false, new TextObject("{=fc_secession_started}The city has already risen. The preparations can no longer be called off."));
            case "swear":
                return SwearFealty(speaker, town);
            default:
                return new ActionResult { Success = false };
        }
    }

    private ActionResult PlanFromDialogue(ActionRequest request, Hero speaker)
    {
        if (_townId != null)
            return Reply(false, new TextObject("{=fc_secession_already}A movement is already organized in {FC_TOWN}.")
                .SetTextVariable("FC_TOWN", Town?.Name ?? TextObject.GetEmpty()));

        request.Parameters.TryGetValue("town", out string quotedTown);
        string quote = DialogueContactName.Clean(quotedTown);
        Settlement town = quote.Length == 0 ? Settlement.CurrentSettlement ?? speaker.CurrentSettlement : FindQuotedTown(quote);
        if (!CanOrganize(town))
            return Reply(false, new TextObject("{=fc_secession_town_missing}Name a city with a local independence movement that can be organized."));
        if (!MayPledge(speaker, town) || !Begin(town, speaker.StringId))
            return Reply(false, new TextObject("{=fc_secession_trust_needed}You need someone with a stake in the city, or a friendly foreign lord, who trusts you enough to organize it."));

        var plan = new TextObject("{=fc_secession_plan_memory}I privately agreed to organize a movement for independence in {FC_TOWN} with the player. We still have to secure pledges.")
            .SetTextVariable("FC_TOWN", town.Name);
        RoleplayBridge.AddMemory(new MemoryEntry { NpcId = speaker.StringId, Summary = plan.ToString(), Kind = "Agreement", Private = true, SourceMod = Source });
        return Reply(true, new TextObject("{=fc_secession_plan_success}The movement in {FC_TOWN} is organized. You can now seek personal pledges in conversation.")
            .SetTextVariable("FC_TOWN", town.Name));
    }

    private Settlement FindQuotedTown(string quote)
    {
        if (quote.Length > 72 || (!DialogueContactName.HasQuote(_playerLine, quote) && !DialogueContactName.HasQuote(_lastCauseLine, quote)))
            return null;
        var matches = Settlement.All.Where(town => town.IsTown &&
            DialogueContactName.Matches(DialogueContactName.Clean(town.Name?.ToString()), quote)).Take(2).ToArray();
        return matches.Length == 1 ? matches[0] : null;
    }

    private bool CanDirect(Hero speaker) => speaker.StringId == _organizer || _pledges.Contains(speaker.StringId);

    private ActionResult SwearFealty(Hero speaker, Settlement town)
    {
        if (_swornPatron == speaker)
            return Reply(true, new TextObject("{=fc_secession_oath_already}Your oath to {FC_PATRON} is already in force.")
                .SetTextVariable("FC_PATRON", speaker.Name));
        if (_swornPatron?.IsAlive == true || speaker.Clan?.Leader != speaker || !_pledges.Contains(speaker.StringId))
            return Reply(false, new TextObject("{=fc_secession_oath_denied}A pledged clan leader can accept your personal oath if you are free of a living patron's oath."));

        var oath = new TextObject("{=fc_secession_oath_memory}I accepted the player's personal oath of loyalty while we worked for the independence of {FC_TOWN}.")
            .SetTextVariable("FC_TOWN", town.Name);
        if (RoleplayBridge.AddMemory(new MemoryEntry { NpcId = speaker.StringId, Summary = oath.ToString(), Kind = "Agreement", Private = true, SourceMod = Source }) != MemoryResult.Added)
            return new ActionResult { Success = false };

        _swornPatron = speaker;
        ChangeRelationAction.ApplyRelationChangeBetweenHeroes(Hero.MainHero, speaker, 5);
        return Reply(true, new TextObject("{=fc_secession_oath_accepted}{FC_PATRON} has accepted your personal oath of fealty.")
            .SetTextVariable("FC_PATRON", speaker.Name));
    }

    private static ActionResult Reply(bool success, TextObject text) => new ActionResult { Success = success, Message = text.ToString() };
}
