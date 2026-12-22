using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class KingdomWars : CampaignBehaviorBase
{
    private bool _ready;

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => _ready = true);
        CampaignEvents.WarDeclared.AddNonSerializedListener(this, OnWarDeclared);
    }

    public override void SyncData(IDataStore dataStore) { }

    private void OnWarDeclared(IFaction attacker, IFaction defender, DeclareWarAction.DeclareWarDetail detail)
    {
        if (!_ready || !(attacker is Kingdom) || !(defender is Kingdom))
            return;

        TaleWorlds.Library.Debug.Print($"[Fantasy Calradia] War declared: {attacker.StringId} -> {defender.StringId} ({detail}).");
        if (attacker == Hero.MainHero?.MapFaction || defender == Hero.MainHero?.MapFaction)
            return;

        var notice = new TextObject("{=fc_kingdom_war_notice}{ATTACKER} has declared war on {DEFENDER}.");
        notice.SetTextVariable("ATTACKER", attacker.Name);
        notice.SetTextVariable("DEFENDER", defender.Name);
        InformationManager.DisplayMessage(new InformationMessage(notice.ToString()));
    }

    [CommandLineFunctionality.CommandLineArgumentFunction("wars", "fc")]
    public static string ConsoleWars(List<string> args)
    {
        if (Campaign.Current?.LogEntryHistory == null)
            return "Open a campaign first.";

        var current = new List<string>();
        Kingdom[] kingdoms = Kingdom.All.Where(kingdom => !kingdom.IsEliminated).ToArray();
        for (int i = 0; i < kingdoms.Length; i++)
        {
            Kingdom first = kingdoms[i];
            foreach (Kingdom second in kingdoms.Skip(i + 1).Where(first.IsAtWarWith))
                current.Add($"{first.Name} / {second.Name}");
        }

        string[] recent = Campaign.Current.LogEntryHistory.GameActionLogs.OfType<DeclareWarLogEntry>()
            .Where(entry => entry.Faction1 is Kingdom && entry.Faction2 is Kingdom)
            .OrderByDescending(entry => entry.GameTime.ToDays)
            .Take(6)
            .Select(entry => new TextObject("{=fc_kingdom_war_entry}{ATTACKER} → {DEFENDER} ({DAYS}d ago)")
                .SetTextVariable("ATTACKER", entry.Faction1.Name).SetTextVariable("DEFENDER", entry.Faction2.Name)
                .SetTextVariable("DAYS", Math.Max(0, (int)entry.GameTime.ElapsedDaysUntilNow)).ToString())
            .ToArray();
        string active = new TextObject("{=fc_kingdom_war_active}Active interstate wars").ToString();
        string history = new TextObject("{=fc_kingdom_war_recent}Recent declarations").ToString();
        string none = new TextObject("{=fc_kingdom_war_none}None").ToString();
        return $"{active} ({current.Count}): {(current.Count == 0 ? none : string.Join(", ", current))}\n" +
               $"{history}: {(recent.Length == 0 ? none : string.Join(", ", recent))}";
    }
}
