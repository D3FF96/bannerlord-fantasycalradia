using System.Xml.Linq;
using FantasyCalradia.Battania;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Compatibility;

public sealed class SubModule : MBSubModuleBase
{
    private Harmony _harmony;
    private readonly FrameIntervals _frames = new FrameIntervals();
    private bool _summonDescriptionsInstalled;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _harmony = new Harmony("FantasyCalradia.Compatibility");
        using var stream = typeof(SubModule).Assembly.GetManifestResourceStream("FantasyCalradia.Compatibility.Visuals.xml");
        if (stream != null)
            VisualPerformance.Read(XElement.Load(stream));
        VisualPerformance.Install(_harmony);
        foreach (var patch in new[] {
            typeof(AlleyRetreat), typeof(PartyMapIcon), typeof(EncounterPartyPortrait),
            typeof(MapConversationGuard), typeof(SeaConversationGuard), typeof(FormationBannerTooltip)
        })
            _harmony.CreateClassProcessor(patch).Patch();
    }

    protected override void OnBeforeInitialModuleScreenSetAsRoot()
    {
        base.OnBeforeInitialModuleScreenSetAsRoot();
        VisualPerformance.Prepare();
    }
    protected override void OnApplicationTick(float dt)
    {
        base.OnApplicationTick(dt);
        MapConversationGuard.CloseInvalidEncounter();
        _frames.Sample();
    }
    protected override void OnGameStart(Game game, IGameStarter starter)
    {
        base.OnGameStart(game, starter);
        if (game.GameType is Campaign && !_summonDescriptionsInstalled)
            _summonDescriptionsInstalled = SummonDescriptions.TryInstall(_harmony);
    }
    protected override void OnSubModuleUnloaded()
    {
        _harmony.UnpatchAll(_harmony.Id);
        base.OnSubModuleUnloaded();
    }
}

