using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.CommonerDialogues;

public sealed class SubModule : MBSubModuleBase
{
    protected override void OnGameStart(Game game, IGameStarter gameStarter)
    {
        base.OnGameStart(game, gameStarter);
        if (game.GameType is Campaign campaign && campaign.GameMode == CampaignGameMode.Campaign &&
            gameStarter is CampaignGameStarter starter)
            starter.AddBehavior(new CommonerConversations());
    }
}
