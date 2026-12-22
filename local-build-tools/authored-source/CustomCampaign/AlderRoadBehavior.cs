using System;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using static FantasyCalradia.CustomCampaign.ChapterText;

namespace FantasyCalradia.CustomCampaign;

internal sealed class AlderRoadBehavior : CampaignBehaviorBase
{
    private const string Docket = "fc_open_roads_docket";
    private const string Joiner = "fc_open_roads_brenn";
    private const string Warden = "fc_open_roads_niara";
    private const string Carter = "fc_open_roads_eira";
    private const string Forester = "fc_open_roads_kairen";
    private const int StoryPriority = 210;

    private AlderRoadQuest _quest;
    private ChapterProgress Progress => _quest?.Progress;
    private ChapterStage? Stage => Progress?.Stage;

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterChapter);
        CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this, Begin);
    }

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcOpenRoadsAlderQuest", ref _quest);

    private void Begin(int stage)
    {
        if (stage != 8 || _quest != null || Hero.MainHero == null || MobileParty.MainParty == null)
            return;

        int elf = FaceGen.GetRaceOrDefault("elf");
        bool woodland = elf >= 0 && elf != FaceGen.GetRaceOrDefault("human") &&
            CharacterObject.PlayerCharacter.Race == elf && CharacterObject.PlayerCharacter.Culture?.StringId == "battania";
        DisableUnusedStoryCharacters();
        Settlement glanys = Settlement.Find(RoadSites.Glanys);
        if (glanys?.GatePosition.IsValid() == true)
        {
            MobileParty.MainParty.Position = glanys.GatePosition;
            MobileParty.MainParty.SetMoveModeHold();
            MobileParty.MainParty.Party.SetVisualAsDirty();
            (GameStateManager.Current.ActiveState as MapState)?.Handler?.TeleportCameraToMainParty();
        }

        _quest = new AlderRoadQuest(woodland);
        _quest.StartQuest();
        Tell(woodland ? "arrival_elf" : "arrival_traveler");
    }

    private static void DisableUnusedStoryCharacters()
    {
        foreach (Hero hero in new[]
        {
            StoryModeHeroes.ElderBrother, StoryModeHeroes.LittleBrother, StoryModeHeroes.LittleSister,
            StoryModeHeroes.Radagos, StoryModeHeroes.RadagosHenchman, StoryModeHeroes.Tacitus,
            StoryModeHeroes.ImperialMentor, StoryModeHeroes.AntiImperialMentor
        })
        {
            if (hero != null && hero.IsAlive && !hero.IsDisabled)
                DisableHeroAction.Apply(hero);
        }
    }

    private void RegisterChapter(CampaignGameStarter starter)
    {
        Option(starter, "town", "visit_workshop", () => Council && Stage == ChapterStage.Commission,
            () => SpeakTo(Joiner, OpenDocket));
        Option(starter, "town", "visit_warden", () => RoadSites.IsAt(RoadSites.Glanys) &&
            (Stage == ChapterStage.Commission || Stage == ChapterStage.Records || Stage == ChapterStage.Forester),
            () => SpeakTo(Warden, () => Tell("warden")));
        Option(starter, "town", "visit_docket", () => Council && Stage.HasValue, OpenDocket);
        Option(starter, "town", "visit_council", () => Council && Stage == ChapterStage.Council,
            () => SpeakTo(Joiner, OpenDocket));
        Option(starter, "village", "visit_carter", () => RoadSites.IsAt(RoadSites.Lithrig) && CanRecord(RoadClue.Tally),
            () => SpeakTo(Carter, () => RecordAndTell(RoadClue.Tally, "carter")));
        Option(starter, "village", "inspect_tally", () => RoadSites.IsAt(RoadSites.Lithrig) && CanRecord(RoadClue.Tally),
            () => RecordAndTell(RoadClue.Tally, "log_tally"));
        Option(starter, "castle", "inspect_watch", () => RoadSites.IsAt(RoadSites.Aster) && CanRecord(RoadClue.Watch),
            () => RecordAndTell(RoadClue.Watch, "log_watch"));
        Option(starter, "castle", "inspect_seal", () => RoadSites.IsAt(RoadSites.Pendraic) && CanRecord(RoadClue.Seal),
            () => RecordAndTell(RoadClue.Seal, "log_seal"));
        Option(starter, "village", "visit_forester", () => RoadSites.IsAt(RoadSites.Lithrig) && Stage == ChapterStage.Forester,
            () => SpeakTo(Forester, OpenDocket));
        Option(starter, "village", "visit_forester_note", () => RoadSites.IsAt(RoadSites.Lithrig) &&
            Stage == ChapterStage.Forester && FindContact(Forester) == null, OpenDocket);

        starter.AddGameMenu(Docket, "{FC_OPEN_ROADS_DOCKET}", _ => SetDocket());
        Option(starter, Docket, "accept", () => Council && Stage == ChapterStage.Commission, () => AcceptAndReturn());
        AddCopy(starter, "copy_tally", RoadClue.Tally);
        AddCopy(starter, "copy_watch", RoadClue.Watch);
        AddCopy(starter, "copy_seal", RoadClue.Seal);
        Option(starter, Docket, "seal_names", CanUseForesterNote, () => LedgerAndReturn(true));
        Option(starter, Docket, "publish_names", CanUseForesterNote, () => LedgerAndReturn(false));
        Option(starter, Docket, "choose_workshops", () => Council && Stage == ChapterStage.Council,
            () => EndAtDocket(RoadEnding.Workshops));
        Option(starter, Docket, "choose_watch", () => Council && Stage == ChapterStage.Council,
            () => EndAtDocket(RoadEnding.Watch));
        Option(starter, Docket, "choose_split", () => Council && Stage == ChapterStage.Council,
            () => EndAtDocket(RoadEnding.SharedRoad));
        starter.AddGameMenuOption(Docket, Docket + "_back", Raw("return"),
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.Leave;
                return true;
            }, _ => ReturnToSettlement(), isLeave: true);

        RegisterDialogues(starter);
    }

    private static bool Council => Settlement.CurrentSettlement != null && Settlement.CurrentSettlement == RoadSites.CouncilSite;

    private bool CanRecord(RoadClue clue) => Progress?.CanRecord(clue) == true;
    private bool CanUseForesterNote() => Stage == ChapterStage.Forester &&
        ((RoadSites.IsAt(RoadSites.Lithrig) && FindContact(Forester) == null) ||
         (Council && !RoadSites.CanEnter(Settlement.Find(RoadSites.Lithrig))));

    private static void Option(CampaignGameStarter starter, string menu, string line, Func<bool> show, Action action) =>
        starter.AddGameMenuOption(menu, "fc_open_roads_" + line, Raw(line), args =>
        {
            args.optionLeaveType = GameMenuOption.LeaveType.Mission;
            return show();
        }, _ =>
        {
            if (show())
                action();
        }, index: 4);

    private void AddCopy(CampaignGameStarter starter, string line, RoadClue clue) =>
        Option(starter, Docket, line, () => Council && CanRecord(clue) && !RoadSites.CanEnter(Settlement.Find(RoadSites.For(clue))),
            () =>
            {
                _quest.Record(clue, copy: true);
                ReturnToSettlement();
            });

    private void AcceptAndReturn()
    {
        _quest.Accept();
        ReturnToSettlement();
    }

    private void LedgerAndReturn(bool protectWitness)
    {
        _quest.ReceiveLedger(protectWitness);
        ReturnToSettlement();
    }

    private void EndAtDocket(RoadEnding ending)
    {
        _quest.Resolve(ending);
        ReturnToSettlement();
    }

    private void RecordAndTell(RoadClue clue, string line)
    {
        _quest.Record(clue, copy: false);
        Tell(line);
    }

    private void SetDocket()
    {
        string line = Stage switch
        {
            ChapterStage.Commission when _quest.IsWoodland => "commission_elf",
            ChapterStage.Commission => "commission_traveler",
            ChapterStage.Records when !Progress.Has(RoadClue.Tally) => "docket_tally",
            ChapterStage.Records when Progress.Has(RoadClue.Watch) => "docket_seal_left",
            ChapterStage.Records when Progress.Has(RoadClue.Seal) => "docket_watch_left",
            ChapterStage.Records => "docket_castles",
            ChapterStage.Forester when CanUseForesterNote() => "forester_note",
            ChapterStage.Forester => "docket_forester",
            ChapterStage.Council => "council",
            ChapterStage.Closed => Progress.Ending switch
            {
                RoadEnding.Workshops => "end_workshops",
                RoadEnding.Watch => "end_watch",
                _ => "end_split"
            },
            _ => "start_hint"
        };
        TextObject text = T(line);
        if (Stage == ChapterStage.Closed)
        {
            text = T("closed_summary");
            text.SetTextVariable("FC_ENDING", T(line));
            text.SetTextVariable("FC_WITNESS", T(Progress.ProtectedWitness ? "end_names_withheld" : "end_names_published"));
            string patron = Progress.Ending switch
            {
                RoadEnding.Workshops => "patron_workshops",
                RoadEnding.Watch => "patron_watch",
                _ => "patron_split"
            };
            text.SetTextVariable("FC_PATRON", T(patron));
        }
        MBTextManager.SetTextVariable("FC_OPEN_ROADS_DOCKET", text);
    }

    private void RegisterDialogues(CampaignGameStarter starter)
    {
        Voice(starter, "brenn_elf", "brenn_offer", "commission_elf",
            () => TalkingTo(Joiner) && Council && Stage == ChapterStage.Commission && _quest.IsWoodland);
        Voice(starter, "brenn_traveler", "brenn_offer", "commission_traveler",
            () => TalkingTo(Joiner) && Council && Stage == ChapterStage.Commission && !_quest.IsWoodland);
        Answer(starter, "brenn_accept", "brenn_offer", "brenn_accept_reply", "accept", () => _quest.Accept());
        Answer(starter, "brenn_later", "brenn_offer", "close_window", "later");
        Reply(starter, "brenn_accept_reply", "accept_reply");

        Voice(starter, "niara", "niara_questions", "warden",
            () => TalkingTo(Warden) && RoadSites.IsAt(RoadSites.Glanys));
        Answer(starter, "niara_seal", "niara_questions", "niara_seal_reply", "ask_seal");
        Answer(starter, "niara_leave", "niara_questions", "close_window", "thank_you");
        Reply(starter, "niara_seal_reply", "warden_seal");

        Voice(starter, "eira", "eira_questions", "carter",
            () => TalkingTo(Carter) && RoadSites.IsAt(RoadSites.Lithrig) && CanRecord(RoadClue.Tally));
        Answer(starter, "eira_record", "eira_questions", "eira_record_reply", "record_tally", () => _quest.Record(RoadClue.Tally, copy: false));
        Answer(starter, "eira_leave", "eira_questions", "close_window", "later");
        Reply(starter, "eira_record_reply", "carter_reply");

        Voice(starter, "kairen", "kairen_choice", "forester",
            () => TalkingTo(Forester) && RoadSites.IsAt(RoadSites.Lithrig) && Stage == ChapterStage.Forester);
        Answer(starter, "kairen_seal", "kairen_choice", "kairen_seal_reply", "seal_names", () => _quest.ReceiveLedger(true));
        Answer(starter, "kairen_publish", "kairen_choice", "kairen_open_reply", "publish_names", () => _quest.ReceiveLedger(false));
        Answer(starter, "kairen_later", "kairen_choice", "close_window", "later");
        Reply(starter, "kairen_seal_reply", "forester_sealed");
        Reply(starter, "kairen_open_reply", "forester_opened");

        Voice(starter, "council", "council_choice", "council",
            () => TalkingTo(Joiner) && Council && Stage == ChapterStage.Council);
        Answer(starter, "council_workshops", "council_choice", "council_workshops_reply", "choose_workshops",
            () => _quest.Resolve(RoadEnding.Workshops));
        Answer(starter, "council_watch", "council_choice", "council_watch_reply", "choose_watch",
            () => _quest.Resolve(RoadEnding.Watch));
        Answer(starter, "council_split", "council_choice", "council_split_reply", "choose_split",
            () => _quest.Resolve(RoadEnding.SharedRoad));
        Answer(starter, "council_later", "council_choice", "close_window", "later");
        Reply(starter, "council_workshops_reply", "end_workshops");
        Reply(starter, "council_watch_reply", "end_watch");
        Reply(starter, "council_split_reply", "end_split");
    }

    private static string DialogId(string id) => id == "close_window" || id == "start" ? id : "fc_open_roads_dialog_" + id;

    private static void Voice(CampaignGameStarter starter, string id, string next, string line, Func<bool> show) =>
        starter.AddDialogLine(DialogId(id), "start", DialogId(next), Raw(line), () => show(), null, StoryPriority);

    private static void Reply(CampaignGameStarter starter, string state, string line) =>
        starter.AddDialogLine(DialogId(state + "_line"), DialogId(state), "close_window", Raw(line), null, null, StoryPriority);

    private static void Answer(CampaignGameStarter starter, string id, string state, string next, string line, Action chosen = null) =>
        starter.AddPlayerLine(DialogId(id), DialogId(state), DialogId(next), Raw(line), null,
            chosen == null ? null : () => chosen(), StoryPriority);

    private static bool TalkingTo(string id) => CharacterObject.OneToOneConversationCharacter?.StringId == id;

    private static CharacterObject FindContact(string id) => MBObjectManager.Instance.GetObject<CharacterObject>(id);

    private static void SpeakTo(string id, Action fallback)
    {
        CharacterObject contact = FindContact(id);
        if (contact == null)
        {
            fallback();
            return;
        }
        CampaignMapConversation.OpenConversation(
            new ConversationCharacterData(CharacterObject.PlayerCharacter, noHorse: true, noWeapon: true),
            new ConversationCharacterData(contact, noHorse: true, noWeapon: true, isCivilianEquipmentRequiredForLeader: true));
    }

    private static void Tell(string id) =>
        InformationManager.DisplayMessage(new InformationMessage(T(id).ToString()));

    private static void OpenDocket() => GameMenu.SwitchToMenu(Docket);

    private static void ReturnToSettlement() =>
        GameMenu.SwitchToMenu(Settlement.CurrentSettlement?.IsVillage == true ? "village" : "town");
}
