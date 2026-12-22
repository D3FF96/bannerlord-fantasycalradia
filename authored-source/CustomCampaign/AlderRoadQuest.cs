using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using static FantasyCalradia.CustomCampaign.ChapterText;

namespace FantasyCalradia.CustomCampaign;

internal enum ChapterStage
{
    Commission,
    Records,
    Forester,
    Council,
    Closed
}

[Flags]
internal enum RoadClue
{
    Tally = 1,
    Watch = 2,
    Seal = 4,
    All = Tally | Watch | Seal
}

internal enum RoadEnding
{
    Workshops = 1,
    Watch = 2,
    SharedRoad = 3
}

internal sealed class ChapterProgress
{
    [SaveableField(1)] private int _stage;
    [SaveableField(2)] private int _clues;
    [SaveableField(3)] private int _ending;
    [SaveableField(4)] private bool _protectedWitness;

    internal ChapterStage Stage => (ChapterStage)_stage;
    internal bool ProtectedWitness => _protectedWitness;
    internal RoadEnding Ending => (RoadEnding)_ending;
    internal bool Has(RoadClue clue) => ((RoadClue)_clues & clue) == clue;

    internal bool Accept()
    {
        if (Stage != ChapterStage.Commission)
            return false;
        _stage = (int)ChapterStage.Records;
        return true;
    }

    internal bool CanRecord(RoadClue clue) =>
        Stage == ChapterStage.Records &&
        (clue == RoadClue.Tally || clue == RoadClue.Watch || clue == RoadClue.Seal) &&
        !Has(clue) && (clue == RoadClue.Tally || Has(RoadClue.Tally));

    internal bool Record(RoadClue clue)
    {
        if (!CanRecord(clue))
            return false;
        _clues |= (int)clue;
        if (Has(RoadClue.All))
            _stage = (int)ChapterStage.Forester;
        return true;
    }

    internal bool ReceiveLedger(bool protectWitness)
    {
        if (Stage != ChapterStage.Forester)
            return false;
        _protectedWitness = protectWitness;
        _stage = (int)ChapterStage.Council;
        return true;
    }

    internal bool Resolve(RoadEnding ending)
    {
        if (Stage != ChapterStage.Council ||
            (ending != RoadEnding.Workshops && ending != RoadEnding.Watch && ending != RoadEnding.SharedRoad))
            return false;
        _ending = (int)ending;
        _stage = (int)ChapterStage.Closed;
        return true;
    }
}

internal static class RoadSites
{
    internal const string Glanys = "town_B2";
    internal const string Lithrig = "village_B2_2";
    internal const string Aster = "castle_B7";
    internal const string Pendraic = "castle_B4";

    internal static string For(RoadClue clue) => clue switch
    {
        RoadClue.Tally => Lithrig,
        RoadClue.Watch => Aster,
        RoadClue.Seal => Pendraic,
        _ => throw new ArgumentOutOfRangeException(nameof(clue))
    };

    internal static bool CanEnter(Settlement site) => site?.MapFaction != null && Hero.MainHero?.MapFaction != null &&
        !site.IsUnderSiege && (!site.IsVillage || !site.IsRaided) &&
        !FactionManager.IsAtWarAgainstFaction(site.MapFaction, Hero.MainHero.MapFaction);

    internal static bool IsAt(string id) =>
        Settlement.CurrentSettlement?.StringId == id && CanEnter(Settlement.CurrentSettlement);

    internal static Settlement CouncilSite
    {
        get
        {
            Settlement glanys = Settlement.Find(Glanys);
            if (CanEnter(glanys))
                return glanys;

            var available = Settlement.All.Where(place => place.IsTown && CanEnter(place));
            return glanys == null ? available.FirstOrDefault() :
                available.OrderBy(town => town.GetPosition2D.DistanceSquared(glanys.GetPosition2D)).FirstOrDefault();
        }
    }
}

internal sealed class AlderRoadQuest : QuestBase
{
    private const string QuestId = "fc_open_roads_alder_convoy";
    [SaveableField(1)] private ChapterProgress _progress;
    [SaveableField(2)] private bool _woodland;

    internal AlderRoadQuest(bool woodland) : base(QuestId, null, CampaignTime.Never, 0)
    {
        _progress = new ChapterProgress();
        _woodland = woodland;
        InitializeQuestOnCreation();
    }

    public override TextObject Title => T("title");
    public override bool IsRemainingTimeHidden => true;
    // Story chapters are not settlement issues. Without this, QuestManager cancels the quest on load.
    public override string SpecialQuestType => "OpenRoads";
    internal ChapterProgress Progress => _progress;
    internal bool IsWoodland => _woodland;

    protected override void SetDialogs() { }
    protected override void InitializeQuestOnGameLoad() { }

    protected override void OnStartQuest()
    {
        AddLog(T(_woodland ? "log_start_elf" : "log_start_traveler"));
        UpdateMarkers();
    }

    protected override void DailyTick() => UpdateMarkers();

    internal void Accept()
    {
        if (!IsOngoing || !_progress.Accept())
            return;
        AddLog(T("log_accept"));
        UpdateMarkers();
    }

    internal void Record(RoadClue clue, bool copy)
    {
        if (!IsOngoing || !_progress.Record(clue))
            return;

        string line = (clue, copy) switch
        {
            (RoadClue.Tally, false) => "log_tally",
            (RoadClue.Tally, true) => "log_tally_copy",
            (RoadClue.Watch, false) => "log_watch",
            (RoadClue.Watch, true) => "log_watch_copy",
            (RoadClue.Seal, false) => "log_seal",
            _ => "log_seal_copy"
        };
        AddLog(T(line));
        if (_progress.Stage == ChapterStage.Forester)
            AddLog(T("log_forester"));
        UpdateMarkers();
    }

    internal void ReceiveLedger(bool protectWitness)
    {
        if (!IsOngoing || !_progress.ReceiveLedger(protectWitness))
            return;
        AddLog(T(protectWitness ? "log_ledger_sealed" : "log_ledger_open"));
        UpdateMarkers();
    }

    internal void Resolve(RoadEnding ending)
    {
        if (!IsOngoing || !_progress.Resolve(ending))
            return;

        var reward = ending switch
        {
            RoadEnding.Workshops => (650, RoadSites.Glanys, "end_workshops"),
            RoadEnding.Watch => (400, RoadSites.Aster, "end_watch"),
            _ => (500, RoadSites.Lithrig, "end_split")
        };
        GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, reward.Item1);
        Settlement beneficiary = Settlement.Find(reward.Item2);
        Hero representative = beneficiary?.Notables?.FirstOrDefault(hero => hero.IsAlive && !hero.IsPrisoner)
                              ?? beneficiary?.OwnerClan?.Leader;
        if (representative != null && representative != Hero.MainHero && representative.IsAlive && !representative.IsPrisoner)
            ChangeRelationAction.ApplyPlayerRelation(representative, 3, affectRelatives: false);
        AddLog(T(reward.Item3));
        AddLog(T(_progress.ProtectedWitness ? "end_names_withheld" : "end_names_published"));
        CompleteQuestWithSuccess();
    }

    private void UpdateMarkers()
    {
        Settlement fallback = RoadSites.CouncilSite;
        var targets = _progress.Stage switch
        {
            ChapterStage.Records when !_progress.Has(RoadClue.Tally) => new[] { AccessibleOrFallback(RoadSites.Lithrig, fallback) },
            ChapterStage.Records => new[]
            {
                _progress.Has(RoadClue.Watch) ? null : AccessibleOrFallback(RoadSites.Aster, fallback),
                _progress.Has(RoadClue.Seal) ? null : AccessibleOrFallback(RoadSites.Pendraic, fallback)
            },
            ChapterStage.Forester => new[] { AccessibleOrFallback(RoadSites.Lithrig, fallback) },
            _ => new[] { fallback }
        };
        var tracked = Campaign.Current.QuestManager.GetAllTrackedObjectsOfAQuest(this).OfType<Settlement>().ToArray();
        foreach (Settlement place in tracked.Where(place => !targets.Contains(place)))
            RemoveTrackedObject(place);
        foreach (Settlement place in targets.Where(place => place != null).Distinct().Where(place => !tracked.Contains(place)))
            AddTrackedObject(place);
    }

    private static Settlement AccessibleOrFallback(string id, Settlement fallback)
    {
        Settlement place = Settlement.Find(id);
        return RoadSites.CanEnter(place) ? place : fallback;
    }
}

public sealed class CampaignSaveTypes : SaveableTypeDefiner
{
    public CampaignSaveTypes() : base(2_067_380_000) { }

    protected override void DefineClassTypes()
    {
        AddClassDefinition(typeof(AlderRoadQuest), 1);
        AddClassDefinition(typeof(ChapterProgress), 2);
    }
}
