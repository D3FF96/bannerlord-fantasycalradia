using System;
using System.Globalization;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.CommonerDialogues;

internal sealed class CommonerConversations : CampaignBehaviorBase
{
    private const int Advance = 120;
    private const string ResidentConversation = "town_or_village_player";
    private const string Questions = "fc_commoner_questions";
    private const string Options = "fc_commoner_options";
    private const string LocalReply = "fc_commoner_local_reply";
    private const string WorkReply = "fc_commoner_work_reply";
    private const string OfferReply = "fc_commoner_offer_reply";
    private const string HireOptions = "fc_commoner_hire_options";
    private string _recruited = "";
    private readonly CompanionNames _names = new CompanionNames();

    private static readonly EquipmentIndex[] Clothing =
    {
        EquipmentIndex.Head, EquipmentIndex.Body, EquipmentIndex.Leg, EquipmentIndex.Gloves, EquipmentIndex.Cape
    };

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterDialogs);

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcCommonerRecruitedAppearanceKeys", ref _recruited);

    private void RegisterDialogs(CampaignGameStarter starter)
    {
        starter.AddPlayerLine("fc_commoner_questions", ResidentConversation, Questions,
            "{=fc_commoner_questions}May I ask you a few questions?", () => Speaker() != null, null);
        starter.AddDialogLine("fc_commoner_greet", Questions, Options,
            "{=fc_commoner_greet}Of course. What would you like to know?", () => Speaker() != null, null);
        starter.AddPlayerLine("fc_commoner_local", Options, LocalReply,
            "{=fc_commoner_local}What should I know about this place?", null, null);
        starter.AddPlayerLine("fc_commoner_work", Options, WorkReply,
            "{=fc_commoner_work}How do people make a living here?", null, null);
        starter.AddPlayerLine("fc_commoner_offer", Options, OfferReply,
            "{=fc_commoner_offer}Would you travel with my company?", () => Speaker() != null, null);
        starter.AddPlayerLine("fc_commoner_leave", Options, "close_window",
            "{=fc_commoner_leave}I'll let you get back to work.", null, null);

        starter.AddDialogLine("fc_commoner_local_battania", LocalReply, Options,
            "{=fc_commoner_local_battania}Look for a green lamp at dusk. The woodland wardens put them where they're expecting travellers.",
            () => LocalCulture() == "battania", null, priority: 110);
        starter.AddDialogLine("fc_commoner_local_nord", LocalReply, Options,
            "{=fc_commoner_local_nord}The tide keeps its own hours here. Ask who last sailed the channel before you hire a boat.",
            () => LocalCulture() == "nord", null, priority: 110);
        starter.AddDialogLine("fc_commoner_local_aserai", LocalReply, Options,
            "{=fc_commoner_local_aserai}Fill your water before you leave. The track is easy to follow, but the next well is farther than it looks.",
            () => LocalCulture() == "aserai", null, priority: 110);
        starter.AddDialogLine("fc_commoner_local_other", LocalReply, Options,
            "{=fc_commoner_local_other}If you've goods to sell, get to the road early. Most of the carts are gone by noon.", null, null);
        starter.AddDialogLine("fc_commoner_work_village", WorkReply, Options,
            "{=fc_commoner_work_village}A good season pays for seed, a sound roof and a little left over. A bad one pays for none of it.",
            () => Settlement.CurrentSettlement?.IsVillage == true, null, priority: 110);
        starter.AddDialogLine("fc_commoner_work_town", WorkReply, Options,
            "{=fc_commoner_work_town}Work comes in with the carts. Some of us can wait for a fair price. The rest sell before sundown.", null, null);

        starter.AddDialogLine("fc_commoner_already", OfferReply, Options,
            "{=fc_commoner_already}We've already made our agreement. I'll meet you with the company.",
            () => Offer() == Reply.AlreadyHired, null);
        starter.AddDialogLine("fc_commoner_full", OfferReply, Options,
            "{=fc_commoner_full}Your company has no room for another companion just now.",
            () => Offer() == Reply.NoRoom, null);
        starter.AddDialogLine("fc_commoner_family", OfferReply, Options,
            "{=fc_commoner_family}My family counts on me. I can't leave them to fend for themselves.",
            () => Offer() == Reply.Family, null);
        starter.AddDialogLine("fc_commoner_farm", OfferReply, Options,
            "{=fc_commoner_farm}The crops won't bring themselves in. I need to stay with the farm.",
            () => Offer() == Reply.Work && Settlement.CurrentSettlement?.IsVillage == true, null);
        starter.AddDialogLine("fc_commoner_shop", OfferReply, Options,
            "{=fc_commoner_shop}I've promised to finish a commission. Too many people are waiting on my work.",
            () => Offer() == Reply.Work && Settlement.CurrentSettlement?.IsTown == true, null);
        starter.AddDialogLine("fc_commoner_rooted", OfferReply, Options,
            "{=fc_commoner_rooted}Your life sounds full of stories. I think I'd rather hear them when you come back.",
            () => Offer() == Reply.Rooted, null);
        starter.AddDialogLine("fc_commoner_ready", OfferReply, HireOptions,
            "{=fc_commoner_ready}I've thought about leaving. Give me {FC_COMMONER_ADVANCE} denars for provisions and I'll come with you.",
            () =>
            {
                if (Offer() != Reply.Willing)
                    return false;
                MBTextManager.SetTextVariable("FC_COMMONER_ADVANCE", Advance);
                return true;
            }, null);
        starter.AddDialogLine("fc_commoner_unavailable", OfferReply, "close_window",
            "{=fc_commoner_unavailable}You'll have to excuse me.", null, null, priority: 80);

        starter.AddPlayerLine("fc_commoner_hire", HireOptions, "close_window",
            "{=fc_commoner_hire}Here is your advance. Welcome to the company.",
            () => Hero.MainHero?.Gold >= Advance, Hire);
        starter.AddPlayerLine("fc_commoner_cannot_pay", HireOptions, Options,
            "{=fc_commoner_cannot_pay}I can't spare the coin today.", () => Hero.MainHero?.Gold < Advance, null);
        starter.AddPlayerLine("fc_commoner_later", HireOptions, Options,
            "{=fc_commoner_later}I'll think it over.", null, null);
    }

    private enum Reply { Unavailable, AlreadyHired, NoRoom, Family, Work, Rooted, Willing }

    private static Agent Speaker()
    {
        Settlement place = Settlement.CurrentSettlement;
        if (Mission.Current == null || place == null || (!place.IsTown && !place.IsVillage) || place.IsUnderSiege)
            return null;

        Agent actor = Campaign.Current?.ConversationManager?.OneToOneConversationAgent as Agent;
        if (!(actor?.Character is CharacterObject person) || actor.Origin == null ||
            person.IsHero || person.Culture == null ||
            (person.Occupation != Occupation.Townsfolk && person.Occupation != Occupation.Villager))
            return null;

        var role = place.LocationComplex?.FindCharacter(actor);
        return IsResidentRole(role?.SpecialTargetTag) && actor.BodyPropertiesValue.Age >= 18f ? actor : null;
    }

    internal static bool IsResidentRole(string spawnTag) =>
        spawnTag == "npc_common" || spawnTag == "npc_common_limited" || spawnTag == "spawnpoint_cleaner";

    private static string LocalCulture() => Settlement.CurrentSettlement?.Culture?.StringId;

    private Reply Offer()
    {
        Agent actor = Speaker();
        if (actor == null || Hero.MainHero == null || Clan.PlayerClan == null || MobileParty.MainParty == null)
            return Reply.Unavailable;
        string key = AppearanceKey(actor, Settlement.CurrentSettlement);
        if (WasRecruited(key))
            return Reply.AlreadyHired;
        if (Clan.PlayerClan.Companions.Count >= Clan.PlayerClan.CompanionLimit ||
            MobileParty.MainParty.Party.NumberOfAllMembers >= MobileParty.MainParty.Party.PartySizeLimit)
            return Reply.NoRoom;

        return Disposition(key, Hero.MainHero.GetSkillValue(DefaultSkills.Charm));
    }

    private bool WasRecruited(string key) =>
        (_recruited ?? "").IndexOf("\n" + key + "\n", StringComparison.Ordinal) >= 0;

    private static string AppearanceKey(Agent agent, Settlement place)
    {
        StaticBodyProperties face = agent.BodyPropertiesValue.StaticProperties;
        return place.StringId + "/" + agent.Character.StringId + "/" +
               string.Join("-", new[] { face.KeyPart1, face.KeyPart2, face.KeyPart3, face.KeyPart4,
                   face.KeyPart5, face.KeyPart6, face.KeyPart7, face.KeyPart8 }
                   .Select(part => part.ToString("x16", CultureInfo.InvariantCulture)));
    }

    private static Reply Disposition(string key, int charm)
    {
        uint hash = 2166136261;
        foreach (char character in key)
            hash = unchecked((hash ^ character) * 16777619);
        int willingPercent = 35 + Math.Min(30, Math.Max(0, charm) / 5);
        if (hash % 100 < willingPercent)
            return Reply.Willing;
        return (Reply)((int)Reply.Family + (int)((hash / 100) % 3));
    }

    private void Hire()
    {
        Agent actor = Speaker();
        if (actor == null || Offer() != Reply.Willing || Hero.MainHero.Gold < Advance)
            return;

        var template = (CharacterObject)actor.Character;
        Settlement home = Settlement.CurrentSettlement;
        string key = AppearanceKey(actor, home);
        BodyProperties appearance = actor.BodyPropertiesValue;
        int age = Math.Max(18, (int)appearance.Age);
        Hero companion = HeroCreator.CreateSpecialHero(template, home, age: age);
        _names.Assign(companion, template, home);
        companion.StaticBodyProperties = appearance.StaticProperties;
        companion.Weight = appearance.Weight;
        companion.Build = appearance.Build;
        companion.CharacterObject.HiddenInEncyclopedia = false;
        if (actor.SpawnEquipment != null)
        {
            foreach (EquipmentIndex slot in Clothing)
            {
                EquipmentElement garment = actor.SpawnEquipment[slot];
                if (garment.Item != null)
                    companion.CivilianEquipment[slot] = garment;
            }
        }

        companion.SetNewOccupation(Occupation.Wanderer);
        companion.ChangeState(Hero.CharacterStates.Active);
        AddCompanionAction.Apply(Clan.PlayerClan, companion);
        AddHeroToPartyAction.Apply(companion, MobileParty.MainParty);
        GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, companion, Advance);
        _recruited = (_recruited ?? "") + "\n" + key + "\n";
    }
}
