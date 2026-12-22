using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using FantasyCalradia.Roleplay;
using HarmonyLib;
using SOTOR.AbilitySystem.Rivals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Invasions
{
    private const int DefectionPrice = 4500;
    private const int DefectionRelation = 20;

    private bool CommanderCanTalk =>
        _commander != null && _commander.IsAlive && !_commander.IsPrisoner &&
        _commander.Clan != Clan.PlayerClan && Army?.IsActive == true && Army.MapEvent == null;

    private static string CommanderClanId(int kind) => kind == Ash ? "fc_ash_legion" : "fc_grave_host";

    internal static Hero CommanderForMage(string troopId)
    {
        int kind = troopId == "fc_invasion_ash_hexer" ? Ash : Dead;
        var active = Current;
        if (active?._kind == kind && active._commander?.IsAlive == true)
            return active._commander;
        string clanId = CommanderClanId(kind);
        Hero commander = Clan.All.FirstOrDefault(clan => clan.StringId == clanId)?.Leader;
        return commander?.IsAlive == true ? commander : null;
    }

    private static Hero EnsureCommander(int kind, Settlement home, bool replace = false)
    {
        string clanId = CommanderClanId(kind);
        Clan clan = Clan.All.FirstOrDefault(entry => entry.StringId == clanId);
        if (clan != null && !IsHost(clan, kind)) return null;
        Hero former = clan?.Leader;
        if (!replace && former != null && former.IsAlive && !former.IsPrisoner && former.Clan == clan)
        {
            PrepareCommander(former, kind);
            return former;
        }

        CharacterObject template = District.FindTroop(kind == Ash ? "fc_invasion_lord_zarek" : "fc_invasion_lord_maresh");
        if (template == null || home == null)
            return null;
        bool newClan = clan == null;
        if (newClan)
        {
            clan = Clan.CreateClan(clanId);
            TextObject name = new TextObject(kind == Ash
                ? "{=fc_invasion_ash_clan}Ash Legion" : "{=fc_invasion_dead_clan}Grave Host");
            clan.ChangeClanName(name, name);
            clan.Culture = template.Culture;
            clan.Color = kind == Ash ? 0xFF742922u : 0xFF343E50u;
            clan.Color2 = kind == Ash ? 0xFFD8A15Fu : 0xFFADB8CAu;
            clan.Banner = Banner.CreateOneColoredBannerWithOneIcon(clan.Color, clan.Color2, -1);
        }

        Hero leader = HeroCreator.CreateSpecialHero(template, home, faction: clan, age: 38);
        TextObject title = newClan ? template.Name : new TextObject(kind == Ash
            ? "{=fc_invasion_ash_successor}Keeper of the Broken Seal"
            : "{=fc_invasion_dead_successor}Keeper of the Silent Crypt");
        leader.SetName(title, title);
        leader.SetNewOccupation(Occupation.Lord);
        leader.ChangeState(Hero.CharacterStates.Active);
        clan.SetLeader(leader);
        if (newClan)
            clan.SetInitialHomeSettlement(home);
        PrepareCommander(leader, kind);
        return leader;
    }

    private static void PrepareCommander(Hero lord, int kind) =>
        SotorRivalSeeder.GrantLoreToHero(lord, kind == Ash ? "LoreOfFire" : "LoreOfNecromancy",
                                       onlyAiSafe: true, casterLevel: 3, allowStrip: false);

    private void SpeakToCommander()
    {
        if (!AtActiveSite || !CommanderCanTalk)
            return;
        Hero lord = _commander;
        lord.SetHasMet();
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, MobileParty.MainParty.Party,
                                          noHorse: true, noWeapon: true),
            new ConversationCharacterData(lord.CharacterObject, Army.Party, noHorse: true, noWeapon: true));
    }

    private void RegisterCommanderDialogue(CampaignGameStarter starter)
    {
        const string greeting = "hero_main_options";
        starter.AddDialogLine("fc_invasion_commander_greet", "start", greeting,
            "{=fc_invasion_commander_greet}You came under truce. Speak your piece before it ends.",
            SpeakingToCommander, null, 115);
        starter.AddPlayerLine("fc_invasion_commander_offer", greeting, "fc_invasion_commander_accept",
            "{=fc_invasion_commander_offer}Leave this host and ride with my company.",
            () => CanDefect(Hero.OneToOneConversationHero?.StringId), null, 115);
        starter.AddDialogLine("fc_invasion_commander_accept", "fc_invasion_commander_accept", "close_window",
            "{=fc_invasion_commander_accept}I have heard enough promises on this side of the veil. I will take your offer and join your company.",
            null, () => Defect(Hero.OneToOneConversationHero?.StringId), 115);
        starter.AddPlayerLine("fc_invasion_commander_requirements", greeting, "fc_invasion_commander_refuse",
            "{=fc_invasion_commander_terms}What would it take to get you to desert?",
            SpeakingToCommander, null, 105);
        starter.AddDialogLine("fc_invasion_commander_refuse", "fc_invasion_commander_refuse", greeting,
            "{=fc_invasion_commander_refuse}Earn my trust (20 relation) and set aside 4,500 denars for safe passage. You will need room for me in your company.",
            null, null, 105);
        starter.AddPlayerLine("fc_invasion_commander_safe_conduct", greeting, "fc_invasion_commander_conduct_reply",
            "{=fc_invasion_commander_conduct}I can offer safe conduct to you and anyone who lays down their arms. You have my word. (Charm 70)",
            CanOfferSafeConduct, OfferSafeConduct, 104);
        starter.AddDialogLine("fc_invasion_commander_conduct_reply", "fc_invasion_commander_conduct_reply", greeting,
            "{=fc_invasion_commander_conduct_reply}I know the weight of an oath. I shall remember that you gave me yours.",
            null, null, 104);
        starter.AddPlayerLine("fc_invasion_commander_leave", greeting, "close_window",
            "{=fc_invasion_commander_leave}The parley is over.", SpeakingToCommander, null, 105);
    }

    private bool SpeakingToCommander() => AtActiveSite && CommanderCanTalk && Hero.OneToOneConversationHero == _commander;

    private bool CanOfferSafeConduct() => SpeakingToCommander() && (_safeConductKinds & _kind) == 0 &&
                                         Hero.MainHero.GetSkillValue(DefaultSkills.Charm) >= 70 &&
                                         _commander.GetRelation(Hero.MainHero) < DefectionRelation;

    private void OfferSafeConduct()
    {
        if (!CanOfferSafeConduct())
            return;
        _safeConductKinds |= _kind;
        ChangeRelationAction.ApplyPlayerRelation(_commander, DefectionRelation);
    }

    private bool CanDefect(string id) =>
        AtActiveSite && CommanderCanTalk && id == _commander.StringId && (_defectedKinds & _kind) == 0 &&
        _commander.GetRelation(Hero.MainHero) >= DefectionRelation && Hero.MainHero.Gold >= DefectionPrice &&
        Clan.PlayerClan.Companions.Count < Clan.PlayerClan.CompanionLimit &&
        MobileParty.MainParty.Party.NumberOfAllMembers < MobileParty.MainParty.Party.PartySizeLimit;

    private bool Defect(string id)
    {
        if (!CanDefect(id))
            return false;
        Hero former = _commander;
        Hero successor = EnsureCommander(_kind, former.Clan.HomeSettlement ?? former.BornSettlement, replace: true);
        if (successor == null)
            return false;

        AddHeroToPartyAction.Apply(successor, Army, showNotification: false);
        former.SetNewOccupation(Occupation.Wanderer);
        AddCompanionAction.Apply(Clan.PlayerClan, former);
        AddHeroToPartyAction.Apply(former, MobileParty.MainParty);
        GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, former, DefectionPrice);
        _commander = successor;
        _defectedKinds |= _kind;
        var notice = new TextObject("{=fc_invasion_defection_news}{FC_COMMANDER} deserted the invasion army and now rides with {FC_PLAYER}.");
        notice.SetTextVariable("FC_COMMANDER", former.Name);
        notice.SetTextVariable("FC_PLAYER", Hero.MainHero.Name);
        InvasionRemembering.Report(this, "defection", 60, notice, former);
        return true;
    }

    internal static void UninstallRoleplay() => InvasionRemembering.Uninstall();

    private static class InvasionRemembering
    {
        private static bool _installed;
        internal static void Uninstall()
        {
            if (_installed)
                RoleplayBridge.Unregister("fc_invasion_defect");
            _installed = false;
        }


        internal static void Report(Invasions invasion, string phase, int magnitude, TextObject news, Hero actor = null, Settlement place = null)
        {
            if (RoleplayBridge.Service == null)
                return;
            try
            {
                Record(invasion, phase, magnitude, news, actor, place);
            }
            catch (Exception exception)
            {
                TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion news: " + exception.Message);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Record(Invasions invasion, string phase, int magnitude, TextObject news, Hero actor, Settlement place)
        {
            Settlement town = place ?? (invasion._patronTownId == null ? null : Settlement.Find(invasion._patronTownId));
            RoleplayBridge.Record(new WorldEvent
            {
                Id = invasion.CurrentPrefix + phase,
                SourceMod = "FantasyCalradiaRaces",
                Summary = news.ToString(),
                Magnitude = magnitude,
                FactionIds = town?.MapFaction is Kingdom kingdom ? new List<string> { kingdom.StringId } : null,
                HeroIds = invasion._commander == null ? null : new List<string> { invasion._commander.StringId },
                ActorHeroIds = actor == null ? null : new List<string> { actor.StringId },
                PlaceId = town?.StringId ?? invasion._siteId,
            });
        }

        internal static void TryInstall()
        {
            if (_installed || RoleplayBridge.Service == null)
                return;
            try
            {
                Install();
                _installed = true;
            }
            catch (Exception exception)
            {
                TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion dialogue integration: " + exception.Message);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Install()
        {
            var result = RoleplayBridge.Register(new ExternalActionSpec
            {
                Name = "fc_invasion_defect",
                SourceMod = "FantasyCalradiaRaces",
                Description = "An invasion commander defects in person and joins the player's company.",
                WhenToEmit = new[] { "The active invasion commander unequivocally accepts immediate defection." },
                WhenNotToEmit = new[] { "Terms are only being discussed, or no defection is available." },
                IsEligible = facts => Current?.CanDefect(facts.NpcId) == true,
                TeachingText = _ => "The player can safely take you into their company now. The cost is 4500 denars.",
                Execute = request =>
                {
                    bool joined = Current?.Defect(request.Facts.NpcId) == true;
                    return new ActionResult
                    {
                        Success = joined,
                        Message = joined ? "The commander joined the player's company; a successor leads the host."
                            : "The defection could not take place; the host and the player's party are unchanged.",
                    };
                }
            });
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Invasion dialogue action: " + result);
        }
    }
}
