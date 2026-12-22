using System;
using System.Collections.Generic;
using System.Linq;
using FantasyCalradia.Roleplay;
using HarmonyLib;
using SOTOR.AbilitySystem.Rivals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const string CouncilAction = "fc_back_rebel_council";
    private List<string> _councilsPrepared = new List<string>();
    private List<string> _councilsBacked = new List<string>();
    private List<string> _councilsMustered = new List<string>();
    private List<string> _councilRulersEquipped = new List<string>();
    private List<string> _councilsJoinedInWar = new List<string>();
    private Kingdom _pendingAccession;
    private Hero _accessionLeader;
    private Clan _pendingRisingAlly;
    private Kingdom _pendingRisingEnemy;
    private bool _restoreCouncils;
    private string _audienceCity;
    private static bool _councilActionRegistered;

    private static void InstallCouncilPatches(Harmony harmony)
    {
        var leader = AccessTools.Method(typeof(RebellionsCampaignBehavior), "CreateRebelLeader",
            new[] { typeof(CharacterObject), typeof(Settlement) });
        var clan = AccessTools.Method(typeof(Clan), "CreateSettlementRebelClan",
            new[] { typeof(Settlement), typeof(Hero), typeof(int) });
        if (leader != null)
            harmony.Patch(leader, prefix: new HarmonyMethod(typeof(Independence), nameof(ChooseCouncilLeader)));
        if (clan != null)
            harmony.Patch(clan, postfix: new HarmonyMethod(typeof(Independence), nameof(SetCouncilHeraldry)));
    }

    private static bool ChooseCouncilLeader(Settlement __1, ref Hero __result)
    {
        if (_creatingTown == null || _creatingTown != __1 ||
            KaneronContact.CandidateForCouncil(_creatingRace, __1) is not Hero candidate)
            return true;

        candidate.SetNewOccupation(Occupation.Lord);
        __result = candidate;
        return false;
    }

    private static void SetCouncilHeraldry(Settlement __0, Clan __result)
    {
        if (_creatingTown != null && _creatingTown == __0 && __result != null)
            ApplyCouncilHeraldry(__result, _creatingRace);
    }

    private static (uint Background, uint Mark, int Icon) CouncilHeraldry(string race) => race switch
    {
        "elf" => (0xFF213330, 0xFFEFC990, 200),
        "fc_northern_orc" => (0xFF26406D, 0xFFCEDAE7, 401),
        "dwarf" => (0xFF453E38, 0xFFDCBB65, 300),
        "goblin" => (0xFF594012, 0xFFDFC36B, 104),
        "fc_high_elf" => (0xFFE7D3BA, 0xFF224277, 208),
        "orc" => (0xFF4F2212, 0xFFE6A57F, 309),
        "lizard" => (0xFF234942, 0xFFFFCF83, 206),
        "beastman" => (0xFF744C38, 0xFFFCDE90, 105),
        "fc_amber_demon" => (0xFF591645, 0xFFFFAD54, 402),
        "fc_dark_elf" => (0xFF332C4D, 0xFFD9D9D9, 406),
        _ => (0xFF192026, 0xFFF0E1CB, 210),
    };

    private static void ApplyCouncilHeraldry(Clan clan, string race)
    {
        var (background, mark, icon) = CouncilHeraldry(race);
        clan.Color = background;
        clan.Color2 = mark;
        clan.UpdateBannerColor(background, mark);
        clan.Banner = Banner.CreateOneColoredBannerWithOneIcon(background, mark, icon);
        if (clan.Kingdom is Kingdom kingdom && kingdom.RulingClan == clan)
        {
            AccessTools.PropertySetter(typeof(Kingdom), nameof(Kingdom.Color))?.Invoke(kingdom, new object[] { background });
            AccessTools.PropertySetter(typeof(Kingdom), nameof(Kingdom.Color2))?.Invoke(kingdom, new object[] { mark });
            AccessTools.PropertySetter(typeof(Kingdom), nameof(Kingdom.PrimaryBannerColor))?.Invoke(kingdom, new object[] { background });
            AccessTools.PropertySetter(typeof(Kingdom), nameof(Kingdom.SecondaryBannerColor))?.Invoke(kingdom, new object[] { mark });
            kingdom.Banner = new Banner(clan.Banner);
        }
    }

    private void SyncCouncils(IDataStore store)
    {
        store.SyncData("fcPreparedRebelCouncils", ref _councilsPrepared);
        store.SyncData("fcBackedRebelCouncils", ref _councilsBacked);
        store.SyncData("fcPendingRebelAccession", ref _pendingAccession);
        store.SyncData("fcRebelAccessionLeader", ref _accessionLeader);
        store.SyncData("fcMusteredRebelCouncils", ref _councilsMustered);
        store.SyncData("fcEquippedRebelLeaders", ref _councilRulersEquipped);
        store.SyncData("fcCouncilsJoinedInWar", ref _councilsJoinedInWar);
        store.SyncData("fcPendingRisingAlly", ref _pendingRisingAlly);
        store.SyncData("fcPendingRisingEnemy", ref _pendingRisingEnemy);
        _councilsPrepared ??= new List<string>();
        _councilsBacked ??= new List<string>();
        _councilsMustered ??= new List<string>();
        _councilRulersEquipped ??= new List<string>();
        _councilsJoinedInWar ??= new List<string>();
    }

    private Clan CouncilClan(Settlement town)
    {
        if (town?.IsTown != true || town.OwnerClan is not Clan clan || clan.IsEliminated ||
            clan == Clan.PlayerClan || Community(town) == null)
            return null;
        if (clan == _rebelClan && town.StringId == _townId)
            return clan;
        return clan.Kingdom is Kingdom kingdom && kingdom.RulingClan == clan && !kingdom.IsEliminated &&
            kingdom.StringId == "fc_free_" + town.StringId ? clan : null;
    }

    private void RestoreCouncils()
    {
        _restoreCouncils = false;
        foreach (var town in Settlement.All.Where(town => town.IsTown &&
            (town.StringId == _townId || town.OwnerClan?.Kingdom?.StringId == "fc_free_" + town.StringId)))
            if (CouncilClan(town) is Clan clan)
                PrepareCouncil(town, clan);
    }

    private void PrepareCouncil(Settlement town, Clan clan)
    {
        string key = town.StringId + "/" + clan.StringId;
        if (_councilsPrepared.Contains(key))
        {
            PrepareDefense(town, clan, key);
            return;
        }
        string race = Community(town);
        ApplyCouncilHeraldry(clan, race);

        Hero ruler = clan.Leader;
        if (!KaneronContact.Represents(ruler, race) && KaneronContact.CandidateForCouncil(race, town) is Hero candidate)
        {
            candidate.SetNewOccupation(Occupation.Lord);
            candidate.Clan = clan;
            // The former leader remains a member of the clan and keeps any existing party.
            clan.SetLeader(candidate);
            if (candidate.CurrentSettlement != town)
                EnterSettlementAction.ApplyForCharacterOnly(candidate, town);
            ruler = candidate;
        }
        if (ruler != null)
        {
            ruler.CharacterObject.HiddenInEncyclopedia = false;
            if (race == "elf" && KaneronContact.Represents(ruler, race))
                PrepareKaneron(ruler);
        }
        town.Party.SetVisualAsDirty();
        _councilsPrepared.Add(key);
        PrepareDefense(town, clan, key);
    }

    private void PrepareDefense(Settlement town, Clan clan, string key)
    {
        string race = Community(town);
        if (RebelDefense.For(race) is not RebelDefense defense)
            return;

        if (clan.Leader is Hero ruler && ruler.IsAlive && KaneronContact.Represents(ruler, race) &&
            !_councilRulersEquipped.Contains(ruler.StringId) && defense.Equip(ruler))
        {
            ruler.SetSkillValue(DefaultSkills.Throwing, Math.Max(135, ruler.GetSkillValue(DefaultSkills.Throwing)));
            ruler.SetSkillValue(DefaultSkills.Steward, Math.Max(140, ruler.GetSkillValue(DefaultSkills.Steward)));
            _councilRulersEquipped.Add(ruler.StringId);
        }
        if (!_councilsMustered.Contains(key) && defense.Muster(town, clan))
        {
            _councilsMustered.Add(key);
            WarMagic.Show(new TextObject("{=fc_secession_mustered}The council in {FC_TOWN} mustered its reserves and laid in supplies.")
                .SetTextVariable("FC_TOWN", town.Name));
        }
    }

    private static void PrepareKaneron(Hero ruler)
    {
        ruler.SetSkillValue(DefaultSkills.OneHanded, Math.Max(190, ruler.GetSkillValue(DefaultSkills.OneHanded)));
        ruler.SetSkillValue(DefaultSkills.Leadership, Math.Max(165, ruler.GetSkillValue(DefaultSkills.Leadership)));
        SotorRivalSeeder.GrantLoreToHero(ruler, "LoreOfBeasts", onlyAiSafe: true, casterLevel: 3, allowStrip: false);
    }

    private void RegisterCouncilAudience(CampaignGameStarter starter)
    {
        _restoreCouncils = true;
        foreach (var menu in new[] { "town", "town_outside", "join_siege_event" })
        {
            starter.AddGameMenuOption(menu, "fc_rebel_audience", "{=fc_secession_audience}Request an audience with {FC_COUNCIL_LEADER}",
                args =>
                {
                    args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
                    if (AudienceLeader(Settlement.CurrentSettlement) is not Hero leader)
                        return false;
                    MBTextManager.SetTextVariable("FC_COUNCIL_LEADER", leader.Name);
                    return true;
                }, _ => OpenCouncilAudience(), index: 10);
            starter.AddGameMenuOption(menu, "fc_rebel_gate_pact", "{=fc_secession_council_gate_pact}Join the council's defense",
                MilitaryPactOption, _ => ConfirmMilitaryPact(), index: 11);
        }

        starter.AddDialogLine("fc_rebel_greet", "start", "hero_main_options",
            "{=fc_secession_audience_greet}You asked to speak with the council. I speak for it. What do you offer?",
            () => CurrentAudience(Hero.OneToOneConversationHero), null, 130);
        starter.AddPlayerLine("fc_rebel_support", "hero_main_options", "fc_rebel_support_answer",
            "{=fc_secession_audience_support}I pledge my support to the council.",
            () => CurrentAudience(Hero.OneToOneConversationHero) && !_councilsBacked.Contains(Hero.OneToOneConversationHero.Clan.StringId),
            () => AudienceReply("back"), 120);
        starter.AddPlayerLine("fc_rebel_join", "hero_main_options", "fc_rebel_support_answer",
            "{=fc_secession_audience_join}I swear fealty. Accept my clan as your vassals.",
            () => CurrentAudience(Hero.OneToOneConversationHero) && CanAccede(Hero.OneToOneConversationHero.Clan.Kingdom),
            () => AudienceReply("join"), 120);
        starter.AddPlayerLine("fc_rebel_arm", "hero_main_options", "fc_rebel_support_answer",
            "{=fc_secession_audience_arm}I will fight alongside you. My clan declares war on {FC_ENEMY}.",
            () =>
            {
                var ruler = Hero.OneToOneConversationHero;
                var enemy = CurrentAudience(ruler) ? RisingEnemy(ruler.Clan) : null;
                if (!CanTakeArms(ruler?.Clan, enemy))
                    return false;
                MBTextManager.SetTextVariable("FC_ENEMY", enemy.Name);
                return true;
            }, () => AudienceReply("fight"), 120);
        starter.AddDialogLine("fc_rebel_support_answer", "fc_rebel_support_answer", "hero_main_options",
            "{FC_COUNCIL_ANSWER}", null, null, 120);

        if (!_councilActionRegistered)
        {
            var result = RoleplayBridge.Register(new ExternalActionSpec
            {
                Name = CouncilAction,
                SourceMod = Source,
                Description = "Accept a pledge, a military commitment during the uprising, or formal vassalage after independence.",
                WhenToEmit = new[] { "In an audience with the reigning rebel leader, the player explicitly pledges support, commits their clan to war on the council's side, or asks to join the independent state as a vassal, and the ruler explicitly agrees." },
                WhenNotToEmit = new[] { "A question, hypothetical bargain, threat, joke, refusal, any other NPC, or an offer the ruler does not accept." },
                Parameters = new[] { new ExternalActionParam("step", "back for a pledge, fight for entering the ongoing war, or join for vassalage. One step only.") },
                Guidance = context => Current?.AudienceGuidance(context),
                Execute = request => Current?.ApplyAudienceAction(request) ?? new ActionResult { Success = false },
            });
            _councilActionRegistered = result == ActionRegistrationResult.Registered;
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Rebel council action: " + result);
        }
    }

    private static Hero AvailableRuler(Clan clan) =>
        clan?.Leader is Hero hero && hero.Clan == clan && hero.IsAlive && !hero.IsDisabled &&
        !hero.IsPrisoner && hero.PartyBelongedTo?.MapEvent == null ? hero : null;

    private Hero AudienceLeader(Settlement town) => town != null &&
        town.Party.MapEvent == null && MobileParty.MainParty?.MapEvent == null &&
        Hero.MainHero?.IsPrisoner == false ? AvailableRuler(CouncilClan(town)) : null;

    private void OpenCouncilAudience()
    {
        var town = Settlement.CurrentSettlement;
        Hero leader = AudienceLeader(town);
        if (leader == null)
            return;

        _audienceCity = town.StringId;
        leader.SetHasMet();
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, MobileParty.MainParty.Party, noHorse: true, noWeapon: true),
            new ConversationCharacterData(leader.CharacterObject, town.Party, noHorse: true, noWeapon: true));
    }

    private bool CurrentAudience(Hero ruler) => ruler != null && _audienceCity != null &&
        Settlement.CurrentSettlement is Settlement town && town.StringId == _audienceCity && AudienceLeader(town) == ruler;

    private static bool CanAccede(Kingdom kingdom) => kingdom != null && !kingdom.IsEliminated &&
        Clan.PlayerClan is Clan clan && clan.Kingdom == null && clan.Tier >= 2 &&
        !FactionManager.IsAtWarAgainstFaction(clan, kingdom);

    private Kingdom RisingEnemy(Clan council) =>
        council != null && council == _rebelClan && council.Kingdom == null &&
        Town?.OwnerClan == council && _formerKingdom?.IsEliminated == false &&
        FactionManager.IsAtWarAgainstFaction(council, _formerKingdom) ? _formerKingdom : null;

    private bool CanTakeArms(Clan council, Kingdom enemy) => council != null && enemy != null &&
        Clan.PlayerClan is Clan player && player.Kingdom == null &&
        !FactionManager.IsAtWarAgainstFaction(player, council) &&
        !(_councilsJoinedInWar.Contains(council.StringId) && FactionManager.IsAtWarAgainstFaction(player, enemy));

    private bool MilitaryPactOption(MenuCallbackArgs args)
    {
        var town = Settlement.CurrentSettlement;
        var council = CouncilClan(town);
        var enemy = RisingEnemy(council);
        if (enemy == null || town.Party.MapEvent != null || MobileParty.MainParty?.MapEvent != null ||
            Hero.MainHero?.IsPrisoner != false)
            return false;

        args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
        args.IsEnabled = CanTakeArms(council, enemy) && _pendingRisingEnemy == null;
        if (!args.IsEnabled)
        {
            args.Tooltip = new TextObject(Clan.PlayerClan.Kingdom != null
                ? "{=fc_secession_gate_bound}Your clan serves another ruler. You can pledge military support when it is independent."
                : FactionManager.IsAtWarAgainstFaction(Clan.PlayerClan, council)
                    ? "{=fc_secession_gate_hostile}Your clan is at war with the council."
                    : "{=fc_secession_gate_already}Your clan has already agreed to fight for the council in this war.");
        }
        return true;
    }

    private void ConfirmMilitaryPact()
    {
        var council = CouncilClan(Settlement.CurrentSettlement);
        var enemy = RisingEnemy(council);
        if (!CanTakeArms(council, enemy) || _pendingRisingEnemy != null)
            return;

        var title = new TextObject("{=fc_secession_council_gate_pact}Join the council's defense");
        var terms = new TextObject("{=fc_secession_gate_confirm}Your clan will fight on the council's side against {FC_ENEMY}. If you are at peace with that kingdom, this declares war.")
            .SetTextVariable("FC_ENEMY", enemy.Name);
        InformationManager.ShowInquiry(new InquiryData(title.ToString(), terms.ToString(), true, true,
            new TextObject("{=fc_secession_gate_accept}Fight for the council").ToString(),
            new TextObject("{=fc_secession_bio_cancel}Cancel").ToString(),
            () => QueueMilitaryPact(council, enemy), null), true);
    }

    private bool QueueMilitaryPact(Clan council, Kingdom enemy)
    {
        if (_pendingRisingEnemy != null || enemy != RisingEnemy(council) || !CanTakeArms(council, enemy))
            return false;

        _pendingRisingAlly = council;
        _pendingRisingEnemy = enemy;
        return true;
    }

    private string AudienceGuidance(ActionGuidanceContext context)
    {
        Hero ruler = Hero.Find(context.Npc.NpcId);
        if (!CurrentAudience(ruler))
            return null;
        _councilSession = RoleplayBridge.OpenSessionId;
        _councilLine = context.PlayerMessage;
        Kingdom enemy = RisingEnemy(ruler.Clan);
        string military = CanTakeArms(ruler.Clan, enemy)
            ? " The player can enter the current war against " + enemy.Name +
              " on your side with their own clan. Name the opponent. Use step=fight only if they explicitly commit to enter the war and you accept."
            : "";
        return "You speak as leader of the rebel council. " +
            (CanAccede(ruler.Clan.Kingdom)
                ? "The player's eligible clan may formally become your vassal if the player explicitly swears fealty and you accept. Use fc_back_rebel_council with step=join."
                : "Formal vassalage requires a proclaimed independent state and an unaligned clan of tier 2 or higher at peace with that state. It is not currently available.") +
            military + " If the player explicitly pledges support and you accept, use fc_back_rebel_council with step=back. A pledge alone does not declare war.";
    }

    private string _councilSession;
    private string _councilLine;

    private ActionResult ApplyAudienceAction(ActionRequest request)
    {
        Hero ruler = Hero.Find(request.Facts.NpcId);
        if (!CurrentAudience(ruler) ||
            string.IsNullOrEmpty(_councilSession) || _councilSession != RoleplayBridge.OpenSessionId ||
            request.Parameters == null || !request.Parameters.TryGetValue("step", out string step) ||
            !IndependenceIntent.Allows(step + "_council", _councilLine))
            return new ActionResult { Success = false };
        return CouncilResponse(ruler, step);
    }

    private void AudienceReply(string step)
    {
        Hero ruler = Hero.OneToOneConversationHero;
        var response = CurrentAudience(ruler) ? CouncilResponse(ruler, step) : null;
        MBTextManager.SetTextVariable("FC_COUNCIL_ANSWER", response?.Message ?? "");
    }

    private ActionResult CouncilResponse(Hero ruler, string step)
    {
        if (step == "back")
        {
            var pledge = new TextObject("{=fc_secession_audience_pledge}I accepted the player's pledge of support for our council.");
            if (!_councilsBacked.Contains(ruler.Clan.StringId))
            {
                _councilsBacked.Add(ruler.Clan.StringId);
                RoleplayBridge.AddMemory(new MemoryEntry
                {
                    NpcId = ruler.StringId, Summary = pledge.ToString(), Kind = "Agreement", Private = true, SourceMod = Source,
                });
                ChangeRelationAction.ApplyPlayerRelation(ruler, 5);
            }
            return Reply(true, pledge);
        }
        if (step == "fight")
        {
            Kingdom enemy = RisingEnemy(ruler.Clan);
            if (!QueueMilitaryPact(ruler.Clan, enemy))
                return Reply(false, new TextObject("{=fc_secession_audience_cannot_arm}Only an unaligned clan can enter the council's ongoing rebellion war through this agreement."));
            return Reply(true, new TextObject("{=fc_secession_audience_arm_accepted}The council accepts. Your clan will enter the war against {FC_ENEMY} after the audience.")
                .SetTextVariable("FC_ENEMY", enemy.Name));
        }

        Kingdom state = ruler.Clan.Kingdom;
        if (step != "join" || !CanAccede(state) || _pendingAccession != null)
            return Reply(false, new TextObject("{=fc_secession_audience_cannot_join}Vassalage requires a proclaimed independent state and a clan of tier 2 or higher that serves no other ruler and is at peace with us."));
        _pendingAccession = state;
        _accessionLeader = ruler;
        return Reply(true, new TextObject("{=fc_secession_audience_oath}I accept your oath. Your clan will join us when we end this audience."));
    }

    private void ApplyPendingAccession()
    {
        if (!string.IsNullOrEmpty(RoleplayBridge.OpenSessionId))
            return;

        Kingdom state = _pendingAccession;
        Hero ruler = _accessionLeader;
        _pendingAccession = null;
        _accessionLeader = null;
        if (!CanAccede(state) || state.Leader != ruler || ruler?.IsAlive != true)
        {
            WarMagic.Show(new TextObject("{=fc_secession_audience_join_lapsed}The terms of vassalage changed. Ask the council for a new audience."));
            return;
        }

        ChangeKingdomAction.ApplyByJoinToKingdom(Clan.PlayerClan, state);
    }

    private void ApplyPendingMilitaryPact()
    {
        if (!string.IsNullOrEmpty(RoleplayBridge.OpenSessionId))
            return;

        Clan ally = _pendingRisingAlly;
        Kingdom enemy = _pendingRisingEnemy;
        _pendingRisingAlly = null;
        _pendingRisingEnemy = null;
        if (RisingEnemy(ally) != enemy || !CanTakeArms(ally, enemy))
        {
            WarMagic.Show(new TextObject("{=fc_secession_audience_arm_lapsed}The conditions for joining the rebellion war have changed."));
            return;
        }

        if (!FactionManager.IsAtWarAgainstFaction(Clan.PlayerClan, enemy))
            DeclareWarAction.ApplyByPlayerHostility(Clan.PlayerClan, enemy);
        if (!FactionManager.IsAtWarAgainstFaction(Clan.PlayerClan, enemy))
            return;

        if (!_councilsJoinedInWar.Contains(ally.StringId))
            _councilsJoinedInWar.Add(ally.StringId);
        var text = new TextObject("{=fc_secession_audience_armed}Your clan has joined the council's war against {FC_ENEMY}.")
            .SetTextVariable("FC_ENEMY", enemy.Name);
        if (ally.Leader is Hero ruler)
            RoleplayBridge.AddMemory(new MemoryEntry
            {
                NpcId = ruler.StringId, Summary = new TextObject("{=fc_secession_arm_memory}The player entered the war against {FC_ENEMY} on the council's side.")
                    .SetTextVariable("FC_ENEMY", enemy.Name).ToString(), Kind = "Agreement", Private = true, SourceMod = Source,
            });
        WarMagic.Show(text);
    }
}
