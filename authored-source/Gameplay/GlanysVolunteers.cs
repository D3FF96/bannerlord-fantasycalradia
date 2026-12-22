using System;
using System.Collections.Generic;
using System.Linq;
using FantasyCalradia.Roleplay;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed partial class Independence
{
    private const int VolunteerTrust = 15;
    private Clan _glanysVolunteerCouncil;
    private Kingdom _glanysVolunteerEnemy;
    private List<string> _glanysCaptains = new List<string>();
    private List<string> _glanysCommitted = new List<string>();
    private Hero _pendingCaptain;
    private bool _pendingCaptainPayment;

    private sealed class Volunteer
    {
        internal readonly string Id, Site, Name, House, Terms;
        internal readonly bool Female;
        internal readonly Func<SkillObject> Skill;
        internal readonly int Threshold, Price, Strength;

        internal Volunteer(string id, string site, string name, string house, string terms,
            bool female, Func<SkillObject> skill, int threshold, int price, int strength)
        {
            Id = id;
            Site = site;
            Name = name;
            House = house;
            Terms = terms;
            Female = female;
            Skill = skill;
            Threshold = threshold;
            Price = price;
            Strength = strength;
        }
    }

    private static readonly Volunteer[] GlanysCompanies =
    {
        new Volunteer("lithrig", "village_B2_2", "{=fc_secession_ally_lithrig_name}Maelin of Lithrig",
            "{=fc_secession_ally_lithrig_house}Wardens of Lithrig",
            "{=fc_secession_ally_lithrig_terms}My archers will hold the river road if the council promises shelter to the families of both peoples. I need to trust the one who gives me that word.",
            true, () => DefaultSkills.Charm, 75, 4_000, 112),
        new Volunteer("tywal", "village_B2_1", "{=fc_secession_ally_tywal_name}Tavren Alder-Shield",
            "{=fc_secession_ally_tywal_house}Shields of the Tywal",
            "{=fc_secession_ally_tywal_terms}My shield line can hold the causeway. Show me a plan for the retreat and the relief of the watch, or fund the food and carts we will need to hold it.",
            false, () => DefaultSkills.Leadership, 90, 5_000, 125),
        new Volunteer("aster", "village_B2_3", "{=fc_secession_ally_aster_name}Eirwen of the Ashen Ford",
            "{=fc_secession_ally_aster_house}Company of the Ashen Ford",
            "{=fc_secession_ally_aster_terms}My veterans have seen too many promises die at a closed gate. Show that you can keep a company fed, or pay for a reserve now.",
            true, () => DefaultSkills.Steward, 90, 6_000, 135),
    };

    private Settlement VolunteerTown => Settlement.Find(District.Glanys);
    private bool HoldsGlanys(Settlement town) => _glanysVolunteerCouncil != null &&
        town?.OwnerClan == _glanysVolunteerCouncil && !_glanysVolunteerCouncil.IsEliminated &&
        (_glanysVolunteerCouncil.Kingdom == null || CouncilClan(town) == _glanysVolunteerCouncil);

    private void SyncGlanysVolunteers(IDataStore store)
    {
        store.SyncData("fcGlanysVolunteerCouncil", ref _glanysVolunteerCouncil);
        store.SyncData("fcGlanysVolunteerEnemy", ref _glanysVolunteerEnemy);
        store.SyncData("fcGlanysCaptains", ref _glanysCaptains);
        store.SyncData("fcGlanysCommitted", ref _glanysCommitted);
        store.SyncData("fcGlanysPendingCaptain", ref _pendingCaptain);
        store.SyncData("fcGlanysPendingCaptainPayment", ref _pendingCaptainPayment);
        _glanysCaptains ??= new List<string>();
        _glanysCommitted ??= new List<string>();
    }

    private void TryMusterGlanysVolunteers()
    {
        if (_glanysVolunteerCouncil != null || _rebelClan == null || _townId != District.Glanys || _race != "elf" ||
            Town is not Settlement town || town.OwnerClan != _rebelClan || town.Party.MapEvent != null)
            return;

        RebelDefense defense = RebelDefense.For("elf");
        if (defense == null)
            return;

        _glanysVolunteerCouncil = _rebelClan;
        _glanysVolunteerEnemy = _formerKingdom;
        foreach (Volunteer company in GlanysCompanies)
        {
            try
            {
                MusterCompany(town, defense, company);
            }
            catch (Exception ex)
            {
                TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Could not muster the Glanys company " + company.Id + ": " + ex);
            }
        }
        if (_glanysCaptains.Count > 0)
            WarMagic.Show(new TextObject("{=fc_secession_ally_news}Elven companies have gathered near Glanys. The council needs you to win their captains over. See the quest journal."));
    }

    private void MusterCompany(Settlement town, RebelDefense defense, Volunteer company)
    {
        var anchor = Settlement.Find(company.Site);
        var template = District.FindTroop(company.Female ? "fc_battania_elf_lithrig_blade" : "fc_battania_elf_alder_veteran");
        if (anchor?.IsVillage != true || template == null)
            return;

        Clan clan = Clan.CreateClan("fc_volunteer_" + company.Id);
        var house = new TextObject(company.House);
        clan.ChangeClanName(house, house);
        clan.Culture = town.Culture;
        clan.IsNoble = true;
        clan.SetInitialHomeSettlement(town);
        ApplyCouncilHeraldry(clan, "elf");
        clan.AddRenown(1850);

        Hero captain = HeroCreator.CreateSpecialHero(template, town, faction: clan, age: 37);
        var name = new TextObject(company.Name);
        captain.SetName(name, name);
        captain.SetNewOccupation(Occupation.Lord);
        captain.ChangeState(Hero.CharacterStates.Active);
        captain.CharacterObject.HiddenInEncyclopedia = false;
        clan.SetLeader(captain);
        captain.SetSkillValue(DefaultSkills.Steward, 185);
        captain.SetSkillValue(DefaultSkills.Leadership, 160);
        captain.ChangeHeroGold(18000);

        MobileParty party = MobilePartyHelper.SpawnLordParty(captain, anchor.GatePosition, 1.6f);
        if (party == null)
            return;
        if (!defense.MusterVolunteerCompany(party, company.Strength))
            return;
        party.Ai.SetDoNotMakeNewDecisions(true);
        party.SetMoveModeHold();

        _glanysCaptains.Add(captain.StringId);
        new GlanysAllyQuest(captain, anchor).StartQuest();
    }

    private Volunteer VolunteerFor(Hero captain) => captain?.Clan is Clan clan && _glanysCaptains.Contains(captain.StringId)
        ? GlanysCompanies.FirstOrDefault(company => clan.StringId.StartsWith("fc_volunteer_" + company.Id, StringComparison.Ordinal))
        : null;

    private static GlanysAllyQuest ActiveVolunteerQuest(Hero captain) =>
        Campaign.Current.QuestManager.Quests.OfType<GlanysAllyQuest>().FirstOrDefault(q => q.IsOngoing && q.Captain == captain);

    private bool CanSpeakForGlanys(Hero captain) =>
        captain?.Clan != null && captain.Clan.Kingdom == null && captain.IsAlive && !captain.IsDisabled && !captain.IsPrisoner &&
        captain.Clan.Leader == captain && captain.PartyBelongedTo is MobileParty party &&
        party.IsActive && party.MapEvent == null && party.BesiegerCamp == null && party.Army == null && party.LeaderHero == captain &&
        Hero.MainHero?.IsPrisoner == false && HoldsGlanys(VolunteerTown) &&
        !Hero.MainHero.MapFaction.IsAtWarWith(_glanysVolunteerCouncil.MapFaction) &&
        !Hero.MainHero.MapFaction.IsAtWarWith(captain.MapFaction);

    private static bool MeetsVolunteerCheck(int skill, int required, int relation, int regard) =>
        skill >= required || Math.Max(relation, regard) >= VolunteerTrust;

    private static bool CanPersuadeCaptain(Hero captain, Volunteer company) =>
        MeetsVolunteerCheck(Hero.MainHero.GetSkillValue(company.Skill()), company.Threshold,
            captain.GetRelation(Hero.MainHero), RoleplayBridge.GetRegard(captain.StringId) ?? 0);

    private bool CanOfferVolunteerTerms(Hero captain, Volunteer company, bool fund) =>
        company != null && CanSpeakForGlanys(captain) && ActiveVolunteerQuest(captain) != null &&
        !_glanysCommitted.Contains(captain.StringId) && (fund
            ? Hero.MainHero.Gold >= company.Price : CanPersuadeCaptain(captain, company));

    private bool QueueVolunteer(Hero captain, Volunteer company, bool fund)
    {
        if (_pendingCaptain != null || !CanOfferVolunteerTerms(captain, company, fund))
            return false;
        _pendingCaptain = captain;
        _pendingCaptainPayment = fund;
        return true;
    }

    private void ApplyPendingVolunteer()
    {
        if (_pendingCaptain == null || !string.IsNullOrEmpty(RoleplayBridge.OpenSessionId) ||
            PlayerEncounter.EncounteredMobileParty == _pendingCaptain.PartyBelongedTo && PlayerEncounter.Current != null)
            return;

        Hero captain = _pendingCaptain;
        bool pay = _pendingCaptainPayment;
        _pendingCaptain = null;
        _pendingCaptainPayment = false;
        Volunteer company = VolunteerFor(captain);
        if (!CanOfferVolunteerTerms(captain, company, pay) || ActiveVolunteerQuest(captain) is not GlanysAllyQuest quest ||
            !SendToGlanys(captain, VolunteerTown))
        {
            WarMagic.Show(new TextObject("{=fc_secession_ally_lapsed}The company can no longer act on that agreement."));
            return;
        }

        _glanysCommitted.Add(captain.StringId);
        if (pay)
            GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, captain, company.Price);
        quest.Recruited(captain.PartyBelongedTo.MemberRoster.TotalManCount);
        RoleplayBridge.AddMemory(new MemoryEntry
        {
            NpcId = captain.StringId,
            Kind = "Agreement",
            Summary = new TextObject("{=fc_secession_ally_memory}I committed my company to defending Glanys after speaking with the player. My soldiers serve the council.")
                .ToString(),
            SourceMod = Source,
            Private = true,
        });
    }

    private bool SendToGlanys(Hero captain, Settlement town)
    {
        Clan clan = captain.Clan;
        if (clan == null || captain.PartyBelongedTo is not MobileParty party || !party.IsActive ||
            party.MapEvent != null || party.BesiegerCamp != null || party.Army != null || party.LeaderHero != captain)
            return false;

        if (_glanysVolunteerCouncil.Kingdom is Kingdom kingdom)
        {
            if (clan.Kingdom == null)
                ChangeKingdomAction.ApplyByJoinToKingdom(clan, kingdom);
            if (clan.Kingdom == kingdom && party.Ai.DoNotMakeNewDecisions)
                party.Ai.SetDoNotMakeNewDecisions(false);
            return clan.Kingdom == kingdom;
        }
        if (clan.Kingdom != null)
            return false;
        if (_glanysVolunteerEnemy?.IsEliminated == false &&
            _glanysVolunteerCouncil.IsAtWarWith(_glanysVolunteerEnemy) && !clan.IsAtWarWith(_glanysVolunteerEnemy))
        {
            DeclareWarAction.ApplyByCallToWarAgreement(clan, _glanysVolunteerEnemy);
            if (!clan.IsAtWarWith(_glanysVolunteerEnemy))
                return false;
        }

        // Nearby allied companies can support the native defense without joining an AI army.
        if (party.Food > 0 && (party.DefaultBehavior != AiBehavior.DefendSettlement || party.TargetSettlement != town))
            party.SetMoveDefendSettlement(town, isTargetingPort: false, MobileParty.NavigationType.Default);
        if (party.Ai.DoNotMakeNewDecisions != (party.Food > 0))
            party.Ai.SetDoNotMakeNewDecisions(party.Food > 0);
        return true;
    }

    private void TickGlanysVolunteers()
    {
        if (_glanysVolunteerCouncil == null)
            return;

        Settlement town = VolunteerTown;
        bool holdsTown = HoldsGlanys(town);
        foreach (var id in _glanysCaptains)
        {
            Hero captain = Hero.Find(id);
            if (captain == null)
                continue;
            bool committed = _glanysCommitted.Contains(id);
            var quest = ActiveVolunteerQuest(captain);
            if (holdsTown && committed && captain.IsAlive && !captain.IsPrisoner)
                SendToGlanys(captain, town);
            else if (!holdsTown || quest == null || !captain.IsAlive)
            {
                if (quest != null)
                    quest.CompleteQuestWithCancel(new TextObject(holdsTown
                        ? "{=fc_secession_ally_unavailable}The captain can no longer lead this company."
                        : "{=fc_secession_ally_lost}Glanys has fallen and the council can no longer rally this company."));
                if (captain.PartyBelongedTo is MobileParty party && party.LeaderHero == captain && party.Ai.DoNotMakeNewDecisions)
                    party.Ai.SetDoNotMakeNewDecisions(false);
            }
        }
    }
}
