using System;
using System.Text.RegularExpressions;
using FantasyCalradia.Roleplay;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const string VolunteerAction = "fc_glanys_enlist_company";
    private static bool _volunteerActionRegistered;
    private string _volunteerSession;
    private string _volunteerSpeaker;
    private string _volunteerLine;

    private Volunteer TalkingVolunteer(out Hero captain)
    {
        captain = Hero.OneToOneConversationHero;
        var company = VolunteerFor(captain);
        return company != null && ActiveVolunteerQuest(captain) != null ? company : null;
    }

    private void RegisterVolunteerDialogues(CampaignGameStarter starter)
    {
        starter.AddPlayerLine("fc_glanys_company_terms", "hero_main_options", "fc_glanys_company_terms_reply",
            "{=fc_secession_ally_terms_ask}What would it take to get you to defend Glanys?",
            () => TalkingVolunteer(out _) != null, () =>
            {
                var company = TalkingVolunteer(out _);
                MBTextManager.SetTextVariable("FC_VOLUNTEER_TERMS", company == null
                    ? TextObject.GetEmpty()
                    : new TextObject(company.Terms));
            }, 120);
        starter.AddDialogLine("fc_glanys_company_terms_reply", "fc_glanys_company_terms_reply", "hero_main_options",
            "{FC_VOLUNTEER_TERMS}", null, null, 120);

        starter.AddPlayerLine("fc_glanys_company_negotiate", "hero_main_options", "fc_glanys_company_answer",
            "{=fc_secession_ally_negotiate}Stand with Glanys. Hear what I can promise your people.",
            () => TalkingVolunteer(out _) != null, () => ReplyToVolunteer(fund: false), 120,
            clickableConditionDelegate: (out TextObject explanation) =>
            {
                var company = TalkingVolunteer(out Hero captain);
                explanation = company == null ? TextObject.GetEmpty() :
                    new TextObject("{=fc_secession_ally_check}Requires {FC_SKILL} {FC_THRESHOLD} or trust {FC_TRUST}.")
                        .SetTextVariable("FC_SKILL", company.Skill().Name)
                        .SetTextVariable("FC_THRESHOLD", company.Threshold)
                        .SetTextVariable("FC_TRUST", VolunteerTrust);
                if (company != null && !CanSpeakForGlanys(captain))
                    explanation = new TextObject("{=fc_secession_ally_peace_check}You must be able to speak to the captain and be at peace with the council and this company.");
                return _pendingCaptain == null && CanOfferVolunteerTerms(captain, company, fund: false);
            });
        starter.AddPlayerLine("fc_glanys_company_fund", "hero_main_options", "fc_glanys_company_answer",
            "{=fc_secession_ally_fund}Take {FC_PRICE} denars for supplies and bring your company to Glanys.",
            () =>
            {
                if (TalkingVolunteer(out _) is not Volunteer company)
                    return false;
                MBTextManager.SetTextVariable("FC_PRICE", company.Price);
                return true;
            }, () => ReplyToVolunteer(fund: true), 120,
            clickableConditionDelegate: (out TextObject explanation) =>
            {
                var company = TalkingVolunteer(out Hero captain);
                explanation = new TextObject(company != null && !CanSpeakForGlanys(captain)
                    ? "{=fc_secession_ally_peace_check}You must be able to speak to the captain and be at peace with the council and this company."
                    : "{=fc_secession_ally_need_gold}You do not have enough gold for the company's supplies.");
                return _pendingCaptain == null && CanOfferVolunteerTerms(captain, company, fund: true);
            });
        starter.AddDialogLine("fc_glanys_company_answer", "fc_glanys_company_answer", "hero_main_options",
            "{FC_VOLUNTEER_ANSWER}", null, null, 120);
    }

    private void ReplyToVolunteer(bool fund)
    {
        var company = TalkingVolunteer(out Hero captain);
        var text = QueueVolunteer(captain, company, fund)
            ? new TextObject("{=fc_secession_ally_accepted}You have my word. Once we finish here, my company will march to Glanys.")
            : new TextObject("{=fc_secession_ally_refused}I cannot commit my company on those terms.");
        MBTextManager.SetTextVariable("FC_VOLUNTEER_ANSWER", text);
    }

    private static void InstallVolunteerAction()
    {
        if (_volunteerActionRegistered)
            return;

        var result = RoleplayBridge.Register(new ExternalActionSpec
        {
            Name = VolunteerAction,
            SourceMod = Source,
            Description = "Confirm that a neutral Glanys company captain has agreed to defend the council after the player's direct invitation.",
            WhenToEmit = new[] { "The player explicitly asks this captain to defend Glanys or join the rebellion and the eligible captain actually agrees." },
            WhenNotToEmit = new[] { "The player asks about prices, quotes someone else, makes a threat, is considering a hypothetical, or the captain does not agree. Never spend the player's gold through this action." },
            Parameters = Array.Empty<ExternalActionParam>(),
            Guidance = context => Current?.VolunteerGuidance(context),
            Execute = request => Current?.ApplyVolunteerRequest(request) ?? new ActionResult { Success = false },
        });
        _volunteerActionRegistered = result == ActionRegistrationResult.Registered;
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Glanys volunteers dialogue action: " + result);
    }

    private string VolunteerGuidance(ActionGuidanceContext context)
    {
        Hero captain = Hero.Find(context.Npc.NpcId);
        var company = VolunteerFor(captain);
        if (company == null || ActiveVolunteerQuest(captain) == null)
            return null;

        _volunteerSession = RoleplayBridge.OpenSessionId;
        _volunteerSpeaker = captain.StringId;
        _volunteerLine = context.PlayerMessage;
        string offers = CanOfferVolunteerTerms(captain, company, fund: false)
            ? " If the player explicitly invites you to defend Glanys and you agree, emit fc_glanys_enlist_company."
            : " The game has not found sufficient trust or the relevant skill to accept an appeal yet. You can explain the terms and listen, but cannot promise that your company has joined.";
        return "You command a neutral elven company. Your position in your own words: " + new TextObject(company.Terms) +
            offers + " Supplies can be funded through the game's ordinary dialogue choice. Do not claim that anyone has paid or that your troops have moved.";
    }

    private ActionResult ApplyVolunteerRequest(ActionRequest request)
    {
        if (string.IsNullOrEmpty(_volunteerSession) || _volunteerSession != RoleplayBridge.OpenSessionId ||
            _volunteerSpeaker != request.Facts.NpcId || !IsVolunteerInvitation(_volunteerLine))
            return new ActionResult { Success = false };

        Hero captain = Hero.Find(_volunteerSpeaker);
        bool queued = QueueVolunteer(captain, VolunteerFor(captain), fund: false);
        return Reply(queued, new TextObject(queued
            ? "{=fc_secession_ally_accepted}You have my word. Once we finish here, my company will march to Glanys."
            : "{=fc_secession_ally_refused}I cannot commit my company on those terms."));
    }

    private static bool IsVolunteerInvitation(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return false;
        const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
        line = Regex.Replace(line, "[«“\"][^»”\"\r\n]*[»”\"]", " ");
        const string caution = @"\b(?:если|допустим|представим|не\s+(?:надо|нужно|защищ\p{L}*|защити\p{L}*|присоедин\p{L}*|поддерж\p{L}*|помог\p{L}*|вста\p{L}*)|if|suppose|what if|do not|don['’]t)\b";
        const string cause = @"\b(?:гланис\p{L}*|совет\p{L}*|восстан\p{L}*|glanys|council|uprising|rebellion)\b";
        const string ask = @"\b(?:присоединяй(?:ся|тесь)|присоединитесь|защити(?:те)?|встань(?:те)?|поддержи(?:те)?|помоги(?:те)?|(?:прошу(?:\s+(?:вас|тебя))?|(?:не\s+)?могли\s+бы\s+вы)\s+(?:присоединиться|защитить|защищать|встать|поддержать|помочь)|bring\s+your\s+company|join|defend|march|stand\s+with)\b";
        return !Regex.IsMatch(line, caution, options) && Regex.IsMatch(line, cause, options) &&
            Regex.IsMatch(line, ask, options);
    }
}
