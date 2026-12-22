using System.Xml.Linq;
using FantasyCalradia.Roleplay;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Battania;

// Keep this assembly name for the existing rebellion quest save definitions.
public sealed class GameplaySubModule : MBSubModuleBase
{
    private Harmony _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _harmony = new Harmony("FantasyCalradia.Gameplay");
        using var resource = typeof(GameplaySubModule).Assembly.GetManifestResourceStream("FantasyCalradia.Gameplay.Districts.xml");
        if (resource != null)
        {
            XElement data = XElement.Load(resource);
            KaneronContact.LoadStories(data);
            RebelDefense.Load(data);
        }
        _harmony.CreateClassProcessor(typeof(Invasions.NativeBoss)).Patch();
        Invasions.InstallMenus(_harmony);
        Invasions.InstallBlight(_harmony);
        BreachScenery.Install(_harmony);
        Independence.Install(_harmony);
        WarMagic.Install(_harmony);
    }

    protected override void OnGameStart(Game game, IGameStarter starter)
    {
        base.OnGameStart(game, starter);
        if (game.GameType is not Campaign current || starter is not CampaignGameStarter campaign)
            return;
        campaign.AddBehavior(new RegionalContracts());
        if (current.GameMode != CampaignGameMode.Campaign)
            return;
        campaign.AddBehavior(new KaneronContact());
        campaign.AddBehavior(new Independence());
        if (RoleplayBridge.Service != null)
        {
            KaneronContact.Install();
            Independence.InstallAction();
        }
        WarMagic.Configure();
        campaign.AddBehavior(new WarMagic());
        if (game.GameManager.GetType() == typeof(SandBox.SandBoxGameManager))
            campaign.AddBehavior(new AlderRoadPrologue());
        campaign.AddBehavior(new AlderRoadBanditActivity());
        campaign.AddBehavior(new TownRelief());
        campaign.AddBehavior(new Invasions());
        campaign.AddBehavior(new KingdomWars());
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        if (Campaign.Current != null)
        {
            BreachScenery.Attach(mission);
            mission.AddMissionBehavior(new WarMagic.BattleCasting());
        }
    }

    protected override void OnSubModuleUnloaded()
    {
        KaneronContact.Uninstall();
        Independence.UninstallAction();
        Invasions.UninstallRoleplay();
        _harmony.UnpatchAll(_harmony.Id);
        base.OnSubModuleUnloaded();
    }
}

