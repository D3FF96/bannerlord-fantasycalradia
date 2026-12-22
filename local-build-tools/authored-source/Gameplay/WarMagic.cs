using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SOTOR;
using SOTOR.AbilitySystem;
using SOTOR.AbilitySystem.Missions;
using SOTOR.AbilitySystem.Rivals;
using SOTOR.Extensions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Battania;

internal sealed class WarMagic : CampaignBehaviorBase
{
    internal const int LessonPrice = 600;
    private const int ContractPrice = 2800;
    private const int RegionalLessonPrice = 1500;
    private const int RegionalLessonRelation = 15;
    private const int CourseSlots = 5;
    private const string Dart = "Dart";
    private const string Ward = "WardOfArrows";
    private const string ContractPrefix = "fc_warmage_";

    private static readonly Dictionary<string, string> Tutors = new Dictionary<string, string>
    {
        ["aserai"] = "lord_3_2",
        ["battania"] = "lord_5_3",
        ["empire"] = "lord_1_2",
        ["khuzait"] = "lord_6_2",
        ["nord"] = "lord_7_2",
        ["sturgia"] = "lord_2_2",
        ["vlandia"] = "lord_4_2",
    };

    private static readonly Dictionary<string, Trad> Schools = new Dictionary<string, Trad>
    {
        ["aserai"] = Trad.Fire,
        ["battania"] = Trad.Beasts,
        ["empire"] = Trad.Light,
        ["khuzait"] = Trad.Heavens,
        ["nord"] = Trad.Heavens,
        ["sturgia"] = Trad.Metal,
        ["vlandia"] = Trad.Light,
    };

    private static readonly Dictionary<Trad, string> RegionalLessons = new Dictionary<Trad, string>
    {
        [Trad.Fire] = "CinderBlast",
        [Trad.Beasts] = "AmberSpear",
        [Trad.Light] = "ShemGaze",
        [Trad.Heavens] = "WindBlast",
        [Trad.Metal] = "GleamingArrow",
    };

    private int _lastContractWeek = -1;

    internal static void Configure()
    {
        if (!SotorSettings.EnableRivalCasters)
        {
            SotorSettings.EnableRivalCasters = true;
            SotorSettings.RivalCasterLordShare = 8;
            SotorSettings.RivalCasterWandererShare = 10;
            SotorSettings.RivalMemberOnlyLoreClanChance = 2;
        }
        SotorSettings.EnableCompanionSpellcasters = true;
    }

    internal static void Install(Harmony harmony)
    {
        ApprenticeCasting.Install(harmony);
        var type = AccessTools.TypeByName("SOTOR.AbilitySystem.Rivals.SotorCultureTraditions");
        var tradition = type == null ? null : AccessTools.Method(type, "TraditionFor", new[] { typeof(CultureObject) });
        if (tradition != null)
            harmony.Patch(tradition, postfix: new HarmonyMethod(typeof(WarMagic), nameof(RegionalSchool)));
    }

    private static void RegionalSchool(CultureObject __0, ref Trad __result)
    {
        if (__0 != null && Schools.TryGetValue(__0.StringId, out Trad school) &&
            !SotorRivalOverrides.IsMundaneCulture(__0))
        {
            Trad pinned = SotorRivalOverrides.CultureTraditionPin(__0);
            __result = pinned == Trad.None ? school : pinned;
        }
    }

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);
        CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, TryAssignMage);
    }

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcWarMagicLastContractWeek", ref _lastContractWeek);

    private void RegisterMenus(CampaignGameStarter starter)
    {
        foreach (Hero lord in Hero.AllAliveHeroes.Where(candidate => Tutors.ContainsValue(candidate.StringId)))
        {
            Clan clan = lord.Clan;
            if (clan == null || clan == Clan.PlayerClan || SotorRivalOverrides.IsMundaneClan(clan) ||
                SotorRivalOverrides.IsMundaneCulture(clan.Culture) || SotorRivalOverrides.LordCasterPin(lord) == false)
                continue;
            string lore = SotorRivalSeeder.SeededLoreFor(lord, clan);
            if (lore != null)
                SotorRivalSeeder.GrantLoreToHero(lord, lore, onlyAiSafe: true, casterLevel: 3, allowStrip: false);
        }
        starter.AddGameMenuOption("town", "fc_magic_open_book",
            "{=fc_invasion_open_book}Open the spellbook", args => MagicOption(args), _ => OpenBook(), index: 6);
        starter.AddGameMenuOption("town", "fc_magic_intro",
            "{=fc_invasion_magic_intro}Study the first spells ({FC_LESSON_PRICE} denars)",
            LessonCondition, _ => BuyLesson(), index: 7);
        starter.AddGameMenuOption("town", "fc_magic_hire",
            "{=fc_invasion_magic_hire}Hire {FC_MAGE} ({FC_MAGE_PRICE} denars)",
            ContractCondition, _ => HireMage(), index: 8);
        starter.AddGameMenuOption("town", "fc_magic_regional_lesson",
            "{=fc_invasion_magic_regional}Study {FC_REGIONAL_SPELL} ({FC_REGIONAL_PRICE} denars)",
            RegionalLessonCondition, _ => BuyRegionalLesson(), index: 9);
    }

    private static bool MagicOption(MenuCallbackArgs args)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        return Hero.MainHero?.GetExtendedInfo() != null;
    }

    private static void OpenBook()
    {
        var manager = Game.Current.GameStateManager;
        manager.PushState(manager.CreateState<SotorSpellBookState>(), 0);
    }

    private static bool NeedsLesson()
    {
        var info = Hero.MainHero?.GetExtendedInfo();
        return info != null && (!info.HasSpell(Dart) || !info.HasSpell(Ward)) &&
               AbilityFactory.GetTemplate(Dart) != null && AbilityFactory.GetTemplate(Ward) != null;
    }

    private static bool LessonCondition(MenuCallbackArgs args)
    {
        if (!NeedsLesson() || !MagicOption(args))
            return false;
        MBTextManager.SetTextVariable("FC_LESSON_PRICE", LessonPrice);
        args.IsEnabled = Hero.MainHero.Gold >= LessonPrice;
        if (!args.IsEnabled)
            args.Tooltip = new TextObject("{=fc_invasion_magic_gold}You do not have enough denars.");
        return true;
    }

    private static void BuyLesson()
    {
        if (!NeedsLesson() || Hero.MainHero.Gold < LessonPrice || Settlement.CurrentSettlement?.IsTown != true)
            return;

        Hero hero = Hero.MainHero;
        var info = hero.GetExtendedInfo();
        GiveGoldAction.ApplyForCharacterToSettlement(hero, Settlement.CurrentSettlement, LessonPrice);
        hero.AddAttribute("AbilityUser");
        hero.AddAttribute("SpellCaster");
        info.AddLore("MinorMagic");
        foreach (string spellId in new[] { Dart, Ward })
        {
            if (!info.HasSpell(spellId))
                info.AddSpell(spellId);
            hero.AddAbility(spellId);
            if (info.SelectedAbilities.Count < CourseSlots)
                info.AddSelectedAbility(spellId);
        }
        Show(new TextObject("{=fc_invasion_magic_learned}First spells learned. In the spellbook, equip your spells and confirm. In battle hold Q to use the wheel, or press Page Up and Page Down to cycle."));
        OpenBook();
    }

    private static AbilityTemplate RegionalLesson(Settlement town, Hero hero)
    {
        var info = hero?.GetExtendedInfo();
        if (town?.IsTown != true || town.IsUnderSiege || info == null || !info.HasSpell(Dart) || !info.HasSpell(Ward) ||
            town.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction) || town.Culture == null ||
            SotorRivalOverrides.IsMundaneCulture(town.Culture) || !Schools.TryGetValue(town.Culture.StringId, out Trad school))
            return null;

        Trad pinned = SotorRivalOverrides.CultureTraditionPin(town.Culture);
        return RegionalLessons.TryGetValue(pinned == Trad.None ? school : pinned, out string spellId) &&
               !info.HasSpell(spellId) ? AbilityFactory.GetTemplate(spellId) : null;
    }

    private static TextObject LessonRequirement(Settlement town, Hero hero)
    {
        if (SotorSpellcraftHelper.GetCastingLevel(hero) < SpellCastingLevel.Entry)
            return new TextObject("{=fc_invasion_magic_regional_skill}Reach the Entry casting level first.");
        if (!town.Notables.Any(notable => notable.GetRelation(hero) >= RegionalLessonRelation))
            return new TextObject("{=fc_invasion_magic_regional_relation}You need {FC_RELATION} relation with a notable in this town.")
                .SetTextVariable("FC_RELATION", RegionalLessonRelation);
        return hero.Gold < RegionalLessonPrice
            ? new TextObject("{=fc_invasion_magic_gold}You do not have enough denars.") : null;
    }

    private static bool RegionalLessonCondition(MenuCallbackArgs args)
    {
        Settlement town = Settlement.CurrentSettlement;
        Hero hero = Hero.MainHero;
        AbilityTemplate lesson = RegionalLesson(town, hero);
        if (lesson == null)
            return false;

        args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
        args.Tooltip = LessonRequirement(town, hero);
        args.IsEnabled = args.Tooltip == null;
        MBTextManager.SetTextVariable("FC_REGIONAL_SPELL", new TextObject(lesson.Name));
        MBTextManager.SetTextVariable("FC_REGIONAL_PRICE", RegionalLessonPrice);
        return true;
    }

    private static void BuyRegionalLesson()
    {
        Settlement town = Settlement.CurrentSettlement;
        Hero hero = Hero.MainHero;
        AbilityTemplate lesson = RegionalLesson(town, hero);
        if (lesson == null || LessonRequirement(town, hero) != null)
            return;

        var info = hero.GetExtendedInfo();
        GiveGoldAction.ApplyForCharacterToSettlement(hero, town, RegionalLessonPrice);
        info.AddLore(lesson.BelongsToLoreID);
        info.AddSpell(lesson.StringID);
        hero.AddAbility(lesson.StringID);
        if (info.SelectedAbilities.Count < CourseSlots)
            info.AddSelectedAbility(lesson.StringID);
        Show(new TextObject("{=fc_invasion_magic_regional_learned}You learned {FC_SPELL}. You can equip it in the spellbook.")
            .SetTextVariable("FC_SPELL", new TextObject(lesson.Name)));
        OpenBook();
    }

    private static int Day =>
        (int)Campaign.Current.Models.CampaignTimeModel.CampaignStartTime.ElapsedDaysUntilNow;

    private static int Week => Day / 7;

    private CharacterObject AvailableMage(Settlement town)
    {
        if (town?.IsTown != true || town.IsUnderSiege || _lastContractWeek == Week ||
            town.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction) ||
            !town.Notables.Any(notable => notable.GetRelation(Hero.MainHero) >= 15))
            return null;

        // A rotating offer is stable across reloads, and remains local to the town.
        int slot = town.StringId.Aggregate(Week, (sum, letter) => (sum * 31 + letter) % 97);
        return slot % 4 == 0 ? District.FindTroop(ContractPrefix + town.Culture.StringId) : null;
    }

    private bool ContractCondition(MenuCallbackArgs args)
    {
        CharacterObject mage = AvailableMage(Settlement.CurrentSettlement);
        if (mage == null)
            return false;
        MBTextManager.SetTextVariable("FC_MAGE", mage.Name);
        MBTextManager.SetTextVariable("FC_MAGE_PRICE", ContractPrice);
        args.optionLeaveType = GameMenuOption.LeaveType.Recruit;
        args.IsEnabled = Hero.MainHero.Gold >= ContractPrice && HasPartyRoom();
        if (!args.IsEnabled)
            args.Tooltip = new TextObject(Hero.MainHero.Gold < ContractPrice
                ? "{=fc_invasion_magic_gold}You do not have enough denars."
                : "{=fc_invasion_magic_space}Your party is full.");
        return true;
    }

    private static bool HasPartyRoom() =>
        MobileParty.MainParty.Party.NumberOfAllMembers < MobileParty.MainParty.Party.PartySizeLimit;

    private void HireMage()
    {
        Settlement town = Settlement.CurrentSettlement;
        CharacterObject mage = AvailableMage(town);
        if (mage == null || Hero.MainHero.Gold < ContractPrice || !HasPartyRoom())
            return;
        GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, town, ContractPrice);
        MobileParty.MainParty.MemberRoster.AddToCounts(mage, 1);
        _lastContractWeek = Week;
        GameMenu.SwitchToMenu("town");
    }

    private static void TryAssignMage(MobileParty party)
    {
        if (!party.IsLordParty || party.IsMainParty || party.IsDisbanding || party.MapEvent != null ||
            party.IsCurrentlyAtSea || Day < 10)
            return;
        Hero lord = party.LeaderHero;
        if (lord?.Clan?.Kingdom == null || lord.Clan == Clan.PlayerClan ||
            party.Party.NumberOfAllMembers < 45 || party.Party.NumberOfAllMembers >= party.Party.PartySizeLimit ||
            !lord.IsAbilityUser() || party.MemberRoster.GetTroopRoster()
                .Any(element => element.Character.StringId.StartsWith(ContractPrefix, StringComparison.Ordinal)) ||
            MBRandom.RandomInt(100) >= 3)
            return;
        CharacterObject mage = District.FindTroop(ContractPrefix + lord.Clan.Culture.StringId);
        if (mage != null)
            party.MemberRoster.AddToCounts(mage, 1);
    }

    private static bool IsMage(Hero hero) =>
        hero != null && hero.IsAlive && !hero.IsDisabled && hero.IsAbilityUser() &&
        SotorRivalSeeder.SocialTradition(hero) != Trad.None;

    internal static Hero TutorFor(string culture)
    {
        if (!Tutors.TryGetValue(culture, out string id))
            return null;
        return Hero.AllAliveHeroes.FirstOrDefault(hero => hero.StringId == id && IsMage(hero)) ??
               Hero.AllAliveHeroes.FirstOrDefault(hero => hero.Culture?.StringId == culture && hero.IsLord &&
                                                        hero.Clan != Clan.PlayerClan && IsMage(hero));
    }

    internal static void Show(TextObject text) =>
        InformationManager.DisplayMessage(new InformationMessage(text.ToString()));

    internal sealed class BattleCasting : MissionLogic
    {
        private readonly Dictionary<string, Hero> _tutors = new Dictionary<string, Hero>();

        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            SotorApprenticeCaster.Clear();
            SotorApprenticeWinds.Clear();
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (agent.Character == null || agent.Character.IsHero || !agent.IsAIControlled || !agent.IsHuman)
                return;
            string id = agent.Character.StringId;
            bool regionalMage = id.StartsWith(ContractPrefix, StringComparison.Ordinal);
            if (!regionalMage && id != "fc_invasion_ash_hexer" && id != "fc_invasion_dead_bone_reader")
                return;
            if (Mission.GetMissionBehavior<AbilityManagerMissionLogic>() == null)
                return;
            if (!_tutors.TryGetValue(id, out Hero tutor))
            {
                tutor = regionalMage ? TutorFor(agent.Character.Culture.StringId) : Invasions.CommanderForMage(id);
                _tutors[id] = tutor;
            }
            if (tutor != null && agent.GetComponent<AbilityComponent>() == null)
                SotorApprenticeCaster.Equip(agent, tutor);
        }

        public override void OnMissionTick(float dt)
        {
            int direction = Input.IsKeyPressed(InputKey.PageUp) ? -1 : Input.IsKeyPressed(InputKey.PageDown) ? 1 : 0;
            if (direction == 0)
                return;
            Agent player = Mission.MainAgent;
            if (player == null || !player.IsActive() || !player.IsPlayerControlled || Mission.IsOrderMenuOpen ||
                Mission.GetMissionBehavior<AbilityManagerMissionLogic>()?.CurrentState != AbilityModeState.Off)
                return;
            if (TaleWorlds.ScreenSystem.ScreenManager.GetMouseVisibility())
                return;

            var spells = player.GetComponent<AbilityComponent>();
            if (spells == null || spells.KnownAbilitySystem.Count < 2)
            {
                Show(new TextObject("{=fc_invasion_magic_need_slots}Equip at least two spells in the spellbook to switch between them."));
                return;
            }
            int count = spells.KnownAbilitySystem.Count;
            int current = spells.KnownAbilitySystem.IndexOf(spells.CurrentAbility);
            spells.SelectAbility(current < 0 ? 0 : (current + direction + count) % count);
            Show(new TextObject("{=fc_invasion_magic_selected}Selected spell: {FC_SPELL}")
                .SetTextVariable("FC_SPELL", new TextObject(spells.CurrentAbility.Template.Name)));
        }
    }
}
