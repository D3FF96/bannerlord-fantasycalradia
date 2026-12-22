using System;
using System.Linq;
using System.Xml.Linq;
using HarmonyLib;
using SandBox;
using StoryMode;
using StoryMode.View;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.CustomCampaign;

public sealed class SubModule : MBSubModuleBase
{
    private Harmony _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _harmony = new Harmony("FantasyCalradia.CustomCampaign");
        _harmony.CreateClassProcessor(typeof(OpenRoadsMode.StoryStarter)).Patch();
        _harmony.CreateClassProcessor(typeof(OpenRoadsMode.StoryModuleActivation)).Patch();
    }

    protected override void OnBeforeInitialModuleScreenSetAsRoot()
    {
        base.OnBeforeInitialModuleScreenSetAsRoot();
        if (Module.CurrentModule.GetInitialStateOptionWithId(OpenRoadsMode.Id) == null)
            Module.CurrentModule.AddInitialStateOption(CreateStartOption());

        var oldPrologue = AccessTools.TypeByName("FantasyCalradia.Battania.AlderRoadPrologue");
        var register = oldPrologue == null ? null : AccessTools.DeclaredMethod(oldPrologue, "RegisterMenus");
        if (register != null && Harmony.GetPatchInfo(register)?.Owners.Contains(_harmony.Id) != true)
            _harmony.Patch(register, prefix: new HarmonyMethod(typeof(OpenRoadsMode), nameof(OpenRoadsMode.UseOldPrologue)));
        BrothelSequence.Install(_harmony);
    }

    internal static InitialStateOption CreateStartOption() => new InitialStateOption(
        OpenRoadsMode.Id, ChapterText.T("start_button"), 4, OpenRoadsMode.Start,
        () => (false, TextObject.GetEmpty()), ChapterText.T("start_hint"));

    protected override void OnGameStart(Game game, IGameStarter starter)
    {
        base.OnGameStart(game, starter);
        if (game.GameType is Campaign campaign && OpenRoadsMode.IsSelected(campaign) &&
            starter is CampaignGameStarter campaignStarter)
            campaignStarter.AddBehavior(new AlderRoadBehavior());
    }

    protected override void OnSubModuleUnloaded()
    {
        _harmony?.UnpatchAll(_harmony.Id);
        base.OnSubModuleUnloaded();
    }
}

internal static class OpenRoadsMode
{
    internal const string Id = "fc_open_roads_campaign";

    [ThreadStatic]
    private static SandBoxGameManager _startingManager;

    internal static void Start()
    {
        var manager = new SandBoxGameManager(CreateCampaign);
        _startingManager = manager;
        try
        {
            MBGameManager.StartNewGame(manager);
        }
        finally
        {
            _startingManager = null;
        }
    }

    internal static CampaignStoryMode CreateCampaign() => new CampaignStoryMode(CampaignGameMode.Campaign, NewStartData());

    internal static AdvancedStartOptionsData NewStartData()
    {
        var data = new AdvancedStartOptionsData();
        data.AddData(new AdvancedStartData<bool>(Id, "FantasyCalradia", true));
        return data;
    }

    internal static bool IsSelected(Campaign campaign) => campaign is CampaignStoryMode &&
        campaign.AdvancedStartData?.GetValue<bool>(Id) == true;

    internal static bool UseOldPrologue() => !IsSelected(Campaign.Current);

    [HarmonyPatch(typeof(StoryModeViewSubModule), "OnBeforeGameStart")]
    internal static class StoryModuleActivation
    {
        // The native menu sets its own story flag before the same synchronous
        // callback. The separate Open Roads menu must keep StoryMode active too.
        private static bool Prefix(MBGameManager mbGameManager) =>
            _startingManager == null || !ReferenceEquals(_startingManager, mbGameManager);
    }

    [HarmonyPatch(typeof(StoryModeSubModule), "InitializeGameStarter")]
    internal static class StoryStarter
    {
        private static bool Prefix(Game game)
        {
            if (!(game.GameType is CampaignStoryMode campaign) || !IsSelected(campaign))
                return true;

            campaign.AddCampaignEventReceiver(StoryModeEvents.Instance);
            campaign.StoryMode.MainStoryLine.TutorialPhase.CompleteTutorial(false);
            return false;
        }
    }
}

internal static class ChapterText
{
    private static readonly System.Collections.Generic.Dictionary<string, string> English = ReadEnglish();

    private static System.Collections.Generic.Dictionary<string, string> ReadEnglish()
    {
        using var stream = typeof(ChapterText).Assembly.GetManifestResourceStream("FantasyCalradia.CustomCampaign.ChapterText.xml");
        if (stream == null)
            throw new InvalidOperationException("The Open Roads chapter text is missing.");
        return XElement.Load(stream).Elements("line").ToDictionary(line => (string)line.Attribute("id"), line => line.Value);
    }

    internal static string Raw(string id) => "{=fc_open_roads_" + id + "}" + English[id];
    internal static TextObject T(string id) => new TextObject(Raw(id));
}
