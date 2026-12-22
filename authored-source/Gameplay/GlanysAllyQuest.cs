using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace FantasyCalradia.Battania;

internal sealed class GlanysAllyQuest : QuestBase
{
    [SaveableField(1)] private Hero _captain;
    [SaveableField(2)] private Settlement _musterSite;

    internal GlanysAllyQuest(Hero captain, Settlement musterSite)
        : base("fc_glanys_ally_" + captain.StringId, null, CampaignTime.DaysFromNow(16f), 0)
    {
        _captain = captain;
        _musterSite = musterSite;
        InitializeQuestOnCreation();
    }

    public override string SpecialQuestType => "FantasyCalradiaGlanysAlly";
    public override bool IsRemainingTimeHidden => false;
    public override TextObject Title =>
        new TextObject("{=fc_secession_ally_title}Rally supporters: {FC_CAPTAIN}")
            .SetTextVariable("FC_CAPTAIN", _captain?.Name ?? TextObject.GetEmpty());

    internal Hero Captain => _captain;

    protected override void SetDialogs() { }
    protected override void InitializeQuestOnGameLoad() => UpdateMarkers();
    protected override void DailyTick() => UpdateMarkers();

    protected override void OnStartQuest()
    {
        AddLog(new TextObject("{=fc_secession_ally_log}A neutral elven company led by {FC_CAPTAIN} is waiting near {FC_SITE}. Speak to the captain and secure a commitment to defend Glanys before the company leaves.")
            .SetTextVariable("FC_CAPTAIN", _captain.Name)
            .SetTextVariable("FC_SITE", _musterSite.Name));
        UpdateMarkers();
    }

    internal void Recruited(int strength)
    {
        AddLog(new TextObject("{=fc_secession_ally_log_joined}{FC_CAPTAIN} pledged a company of {FC_STRENGTH} fighters to the defense of Glanys.")
            .SetTextVariable("FC_CAPTAIN", _captain.Name)
            .SetTextVariable("FC_STRENGTH", strength));
        CompleteQuestWithSuccess();
    }

    private void UpdateMarkers()
    {
        var target = _captain?.PartyBelongedTo;
        var tracked = Campaign.Current.QuestManager.GetAllTrackedObjectsOfAQuest(this);
        foreach (var old in tracked.Where(marker => marker != target).ToArray())
            RemoveTrackedObject(old);
        if (target?.IsActive == true && !tracked.Contains(target))
            AddTrackedObject(target);
    }
}

public sealed class GlanysUprisingSaveTypes : SaveableTypeDefiner
{
    public GlanysUprisingSaveTypes() : base(2_067_380_100) { }
    protected override void DefineClassTypes()
    {
        AddClassDefinition(typeof(GlanysAllyQuest), 1);
        AddClassDefinition(typeof(GlanysDefenseQuest), 2);
    }
}
