using CalradiaRemembers;
using FantasyCalradia.Battania;
using FantasyCalradia.Roleplay;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.AI;

public sealed class SubModule : MBSubModuleBase
{
    private Harmony _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        RoleplayBridge.Service = new CalradiaRemembersService();
        CrConversation.Ended += CalradiaRemembersService.OnConversationEnded;
        _harmony = new Harmony("FantasyCalradia.AI");
        _harmony.CreateClassProcessor(typeof(RememberedHeroNames.RenamePatch)).Patch();
        DialogueIntent.Install(_harmony);
        LorePaths.Install(_harmony);
        HeroBiographyButton.Install();
    }

    protected override void OnGameStart(Game game, IGameStarter starter)
    {
        base.OnGameStart(game, starter);
        if (game.GameType is not Campaign current || starter is not CampaignGameStarter campaign)
            return;
        campaign.AddBehavior(new RememberedHeroNames());
        campaign.AddBehavior(new HeroBiographies());
        campaign.AddBehavior(new QuestMemories());
        if (current.GameMode == CampaignGameMode.Campaign)
        {
            campaign.AddBehavior(new DialogueContactLedger());
            DialogueContactLedger.Install();
            // The gameplay module may be started before or after this module's OnGameStart.
            KaneronContact.Install();
            Independence.InstallAction();
        }
    }

    protected override void OnSubModuleUnloaded()
    {
        KaneronContact.Uninstall();
        Independence.UninstallAction();
        Invasions.UninstallRoleplay();
        DialogueContactLedger.Uninstall();
        HeroBiographies.Uninstall();
        QuestMemories.UninstallFourberie();
        CrConversation.Ended -= CalradiaRemembersService.OnConversationEnded;
        RoleplayBridge.Service = null;
        _harmony.UnpatchAll(_harmony.Id);
        base.OnSubModuleUnloaded();
    }
}

