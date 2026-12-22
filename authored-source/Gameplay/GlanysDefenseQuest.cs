using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace FantasyCalradia.Battania;

internal sealed class GlanysDefenseQuest : QuestBase
{
    [SaveableField(1)] private int _assignment;
    [SaveableField(2)] private int _visited;
    [SaveableField(3)] private Clan _council;

    internal static readonly string[] WatchVillages = { "village_B2_2", "village_B2_1", "village_B2_3" };
    internal const int RequiredVillages = 2;

    internal GlanysDefenseQuest(int assignment, Clan council)
        : base("fc_glanys_defense_" + assignment, null, CampaignTime.Never, 0)
    {
        _assignment = assignment;
        _council = council;
        InitializeQuestOnCreation();
    }

    public override string SpecialQuestType => "FantasyCalradiaGlanysDefense";
    public override bool IsRemainingTimeHidden => true;
    public override TextObject Title => new TextObject(Independence.DefenseAssignments[_assignment].Title);
    internal int Assignment => _assignment;
    internal Clan Council => _council;
    internal int WatchProgress => WatchVillages.Where((_, index) => (_visited & (1 << index)) != 0).Count();

    protected override void SetDialogs() { }
    protected override void InitializeQuestOnGameLoad() => UpdateMarkers();
    protected override void DailyTick() => UpdateMarkers();

    protected override void OnStartQuest()
    {
        AddLog(new TextObject(Independence.DefenseAssignments[_assignment].Briefing));
        UpdateMarkers();
    }

    internal void RecordWatchVisit(Settlement village)
    {
        int index = Array.IndexOf(WatchVillages, village?.StringId);
        if (index < 0 || WatchProgress >= RequiredVillages || (_visited & (1 << index)) != 0)
            return;
        _visited |= 1 << index;
        AddLog(new TextObject("{=fc_secession_defense_watch_log}The watch at {FC_VILLAGE} agreed to send fighters. Watches pledged: {FC_WATCHES}/{FC_REQUIRED}.")
            .SetTextVariable("FC_VILLAGE", village.Name)
            .SetTextVariable("FC_WATCHES", WatchProgress)
            .SetTextVariable("FC_REQUIRED", RequiredVillages));
        UpdateMarkers();
    }

    internal void Reinforced(int garrison, int militia)
    {
        AddLog(new TextObject("{=fc_secession_defense_reward}Glanys received {FC_GARRISON} garrison soldiers and {FC_MILITIA} militia fighters.")
            .SetTextVariable("FC_GARRISON", garrison)
            .SetTextVariable("FC_MILITIA", militia));
        CompleteQuestWithSuccess();
    }

    private void UpdateMarkers()
    {
        var destinations = _assignment == Independence.WatchAssignment && WatchProgress < RequiredVillages
            ? WatchVillages.Where((_, index) => (_visited & (1 << index)) == 0)
            : new[] { District.Glanys };
        var wanted = destinations.Select(Settlement.Find).Where(place => place != null).ToArray();
        var tracked = Campaign.Current.QuestManager.GetAllTrackedObjectsOfAQuest(this);
        foreach (var old in tracked.Where(marker => !wanted.Contains(marker)).ToArray())
            RemoveTrackedObject(old);
        foreach (var place in wanted.Where(place => !tracked.Contains(place)))
            AddTrackedObject(place);
    }
}
