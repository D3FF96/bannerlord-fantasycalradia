using System;
using System.Collections.Generic;
using System.Xml.Linq;
using FantasyCalradia.BattaniaScenes;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Battania;

public sealed class RacesSubModule : MBSubModuleBase
{
    private Harmony _harmony;
    private Dictionary<string, CourtyardLayout> _courtyards;
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _harmony = new Harmony("FantasyCalradia.Races");
        ExpandedDistricts.Load();
        foreach (var patch in new[] {
            typeof(ResidentsPatch), typeof(SilverleafTierPatch), typeof(DistrictTavernMercenaries),
            typeof(DistrictCaravanTemplate), typeof(ElfOutlaws), typeof(RaceSelectorLabels),
            typeof(DistrictAlleyGangs), typeof(DistrictNotableTemplates), typeof(Population),
            typeof(DistrictGuards), typeof(DistrictGuards.DisplayGuard), typeof(HomelandPolitics.DailyLoyalty),
            typeof(HomelandPolitics.LoyaltyBreakdown), typeof(MixedParentage.NewbornBody),
            typeof(MixedParentage.Delivery), typeof(TavernPopulation.Patrons),
            typeof(TavernPopulation.WandererPool), typeof(TavernPopulation.TavernWanderers)
        })
            _harmony.CreateClassProcessor(patch).Patch();
        ResidentsPatch.InstallPopulationReset(_harmony);
        ElfBackgrounds.Install(_harmony);
        try
        {
            using var stream = typeof(RacesSubModule).Assembly.GetManifestResourceStream("FantasyCalradia.Battania.Courtyards.xml");
            if (stream != null)
                _courtyards = CourtyardCatalog.Load(stream);
        }
        catch (Exception ex) { TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Courtyard layouts unavailable: " + ex.Message); }
    }

    protected override void OnGameStart(Game game, IGameStarter starter)
    {
        base.OnGameStart(game, starter);
        if (game.GameType is Campaign && starter is CampaignGameStarter campaign)
        {
            campaign.AddModel(new DistrictVolunteerModel());
            campaign.AddBehavior(new SilverleafRecruitment());
            campaign.AddBehavior(new PopulationMigration());
        }
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        CourtyardCatalog.Attach(_courtyards, mission);
    }

    protected override void OnSubModuleUnloaded()
    {
        _harmony.UnpatchAll(_harmony.Id);
        base.OnSubModuleUnloaded();
    }
}

