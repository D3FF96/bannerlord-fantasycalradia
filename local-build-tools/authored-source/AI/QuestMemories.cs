using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CalradiaRemembers;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class QuestMemories : CampaignBehaviorBase
{
    private const string Source = "FantasyCalradiaRaces/QuestMemories";
    private const int MaxRemembered = 512;
    private static readonly Regex HeroLink = new Regex(
        "<a\\b[^>]*style=\"Link\\.Hero\"[^>]*href=\"event:([^\"<>]+)\"",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex Markup = new Regex("<[^<>]+>");
    private static readonly Regex WhiteSpace = new Regex("\\s+");
    private static EventInfo _fourberieEvent;
    private static Delegate _fourberieListener;
    private delegate bool HeroLookup(string key, out Hero hero);
    private static HeroLookup _fourberieHero;

    private List<string> _entries = new List<string>();
    private HashSet<string> _written;
    private static QuestMemories Current => Campaign.Current?.GetCampaignBehavior<QuestMemories>();

    public override void RegisterEvents()
    {
        CampaignEvents.QuestLogAddedEvent.AddNonSerializedListener(this, OnQuestLogAdded);
        CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, OnQuestCompleted);
        CampaignEvents.AlleyOwnerChanged.AddNonSerializedListener(this, OnAlleyOwnerChanged);
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => InstallFourberie());
    }

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("fcQuestMemoryEntries", ref _entries);
        _entries ??= new List<string>();
        _written = new HashSet<string>(_entries, StringComparer.Ordinal);
    }

    private HashSet<string> Written => _written ??= new HashSet<string>(_entries, StringComparer.Ordinal);

    private bool Commit(string key, Func<bool> write)
    {
        if (Written.Contains(key) || !write()) return false;
        Written.Add(key);
        _entries.Add(key);
        if (_entries.Count > MaxRemembered)
        {
            Written.Remove(_entries[0]);
            _entries.RemoveAt(0);
        }
        return true;
    }

    private static string Plain(string text) => WhiteSpace.Replace(Markup.Replace(text ?? "", " "), " ").Trim();
    private static string Clip(string text, int limit) => text.Length <= limit ? text : text.Substring(0, limit - 1) + "…";

    // Match a complete word or name, including Cyrillic letters and combining marks.
    internal static bool Mentions(string text, string name)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(name) ||
            text.IndexOf(name, StringComparison.OrdinalIgnoreCase) < 0) return false;
        return Regex.IsMatch(text, @"(?<![\p{L}\p{M}\p{N}\p{Pc}-])" + Regex.Escape(name) + @"(?![\p{L}\p{M}\p{N}\p{Pc}-])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static List<Hero> ResolveHeroes(IEnumerable<string> lines)
    {
        var heroes = Hero.AllAliveHeroes.Where(h => !string.IsNullOrEmpty(h.StringId)).ToArray();
        var links = new HashSet<string>(StringComparer.Ordinal);
        var text = new StringBuilder();
        foreach (string line in lines)
        {
            foreach (Match match in HeroLink.Matches(line))
                links.Add(match.Groups[1].Value);
            text.AppendLine(Plain(line));
        }
        string journal = text.ToString();
        var linked = heroes.Where(h => h != Hero.MainHero && links.Count > 0 && links.Contains(h.EncyclopediaLink)).ToList();
        var unique = heroes.Select(h => (Hero: h, Name: Plain(h.Name?.ToString())))
            .Where(item => item.Name.Length >= 4)
            .GroupBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() == 1)
            .Select(group => group.First())
            .Where(item => Mentions(journal, item.Name))
            .OrderByDescending(item => item.Name.Length)
            .ToArray();
        foreach (var item in unique)
        {
            if (item.Hero == Hero.MainHero || linked.Contains(item.Hero)) continue;
            // Do not link a short name embedded in another identified person's full name.
            if (unique.Any(other => other.Name.Length > item.Name.Length &&
                                   Mentions(other.Name, item.Name) &&
                                   !Mentions(Regex.Replace(journal, Regex.Escape(other.Name), " ",
                                                           RegexOptions.IgnoreCase | RegexOptions.CultureInvariant), item.Name)))
                continue;
            linked.Add(item.Hero);
        }
        return linked.Take(8).ToList();
    }

    private static string StableKey(string text)
    {
        using var sha = SHA256.Create();
        return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(text)));
    }

    private static bool HasOwnMemoryRoute(QuestBase quest) =>
        quest.GetType().Assembly.GetName().Name is "CalradiaRemembers" or "Fourberie";

    private void OnQuestLogAdded(QuestBase quest, bool hidePopup)
    {
        if (quest == null || HasOwnMemoryRoute(quest) || quest.IsFinalized) return;
        var last = quest.JournalEntries.LastOrDefault();
        if (last == null) return;
        Guard(() => RecordQuest(quest, new[] { last }, null));
    }

    private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails outcome)
    {
        if (quest == null || HasOwnMemoryRoute(quest) || outcome == QuestBase.QuestCompleteDetails.Invalid) return;
        Guard(() => RecordQuest(quest, quest.JournalEntries.ToArray(), outcome));
    }

    private static TextObject Outcome(QuestBase.QuestCompleteDetails? detail) => new TextObject(detail switch
    {
        null => "{=fc_qmem_progress}The player progressed the quest",
        QuestBase.QuestCompleteDetails.Success => "{=fc_qmem_success}The player completed the quest",
        QuestBase.QuestCompleteDetails.Cancel => "{=fc_qmem_cancel}The quest was cancelled",
        QuestBase.QuestCompleteDetails.Timeout => "{=fc_qmem_timeout}The quest expired",
        QuestBase.QuestCompleteDetails.FailWithBetrayal => "{=fc_qmem_betrayal}The quest ended in betrayal",
        _ => "{=fc_qmem_failed}The quest failed"
    });

    private void RecordQuest(QuestBase quest, IReadOnlyList<JournalLog> logs, QuestBase.QuestCompleteDetails? detail)
    {
        if (logs.Count == 0 || Hero.MainHero == null) return;
        var recent = logs.Count > 20 ? logs.Take(2).Concat(logs.Skip(logs.Count - 18)).ToArray() : logs.ToArray();
        string title = Clip(Plain(quest.Title?.ToString()), 95);
        var names = ResolveHeroes(recent.Select(log => log.LogText?.ToString() ?? ""));
        if (names.Count == 0) return;

        string summary = new TextObject("{=fc_qmem_quest}Quest journal: {FC_PHASE} «{FC_QUEST}». People named in the record: {FC_NAMES}.")
            .SetTextVariable("FC_PHASE", Outcome(detail))
            .SetTextVariable("FC_QUEST", title)
            .SetTextVariable("FC_NAMES", Clip(string.Join(", ", names.Select(h => Plain(h.Name?.ToString()))), 155))
            .ToString();

        string baseKey = quest.StringId + "/" + (detail?.ToString() ?? "progress") + "/" +
                         (int)(quest.JournalEntries.FirstOrDefault() ?? logs[0]).LogTime.ToDays;
        // A mention is hearsay. It does not prove that the named hero witnessed a quest objective.
        foreach (var hero in names)
        {
            if (hero == quest.QuestGiver) continue;
            var mention = new TextObject("{=fc_qmem_mention}The journal says that {FC_PHASE} «{FC_QUEST}». Your name, {FC_PERSON}, is mentioned in the record. You learned this from the journal.")
                .SetTextVariable("FC_PHASE", Outcome(detail))
                .SetTextVariable("FC_PERSON", hero.Name)
                .SetTextVariable("FC_QUEST", title).ToString();
            Commit(StableKey(baseKey + "/mention/" + hero.StringId), () => AddMemory(hero, mention));
        }

        if (quest.QuestGiver is Hero giver && giver.IsAlive && giver != Hero.MainHero)
        {
            string excerpt = Clip(Plain(recent[recent.Length - 1].LogText?.ToString()), 125);
            Commit(StableKey(baseKey + "/giver/" + giver.StringId + "/" + string.Join(",", names.Select(hero => hero.StringId))), () =>
                AddMemory(giver, summary + " " + excerpt));
        }
    }

    private void OnAlleyOwnerChanged(Alley alley, Hero oldOwner, Hero newOwner)
    {
        if (Hero.MainHero == null || oldOwner == null || oldOwner == Hero.MainHero || newOwner != Hero.MainHero)
            return;

        Guard(() =>
        {
            string summary = new TextObject("{=fc_qmem_alley}The player took control of the alley {FC_ALLEY} in {FC_TOWN}, previously held by {FC_PERSON}.")
                .SetTextVariable("FC_ALLEY", alley?.Name ?? new TextObject("—"))
                .SetTextVariable("FC_TOWN", alley?.Settlement?.Name ?? new TextObject("—"))
                .SetTextVariable("FC_PERSON", oldOwner.Name).ToString();
            Commit(StableKey("alley/" + alley?.Settlement?.StringId + "/" + alley?.Tag + "/" + oldOwner.StringId + "/" + Day),
                () => AddMemory(oldOwner, summary));
        });
    }

    private static int Day => (int)CampaignTime.Now.ToDays;

    private static void Guard(Action record)
    {
        try { record(); }
        catch (Exception ex) { TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Quest memory: " + ex.Message); }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool AddMemory(Hero owner, string summary) =>
        owner?.IsAlive == true && CrNpcMemory.AddMemory(new CrMemoryEntry
        {
            NpcId = owner.StringId,
            Kind = "Hearsay",
            Summary = Clip(summary, 420),
            Private = true,
            SourceMod = Source
        }) == MemoryResult.Added;

    internal static void InstallFourberie()
    {
        if (_fourberieListener != null) return;
        Guard(() =>
        {
            var evt = AccessTools.TypeByName("Fourberie.FourberieEvents")?.GetEvent("OnSchemeEnded");
            if (evt?.EventHandlerType == null) return;
            var handler = AccessTools.Method(typeof(QuestMemories), nameof(OnFourberieSchemeEnded));
            var listener = Delegate.CreateDelegate(evt.EventHandlerType, handler, false);
            if (listener == null) return;
            var lookupType = AccessTools.TypeByName("Fourberie.StringDicoHelper");
            var lookup = lookupType == null ? null : AccessTools.Method(lookupType, "TryGetHeroDico");
            if (lookup != null) _fourberieHero = Delegate.CreateDelegate(typeof(HeroLookup), lookup, false) as HeroLookup;
            evt.AddEventHandler(null, listener);
            _fourberieEvent = evt;
            _fourberieListener = listener;
        });
    }

    internal static void UninstallFourberie()
    {
        if (_fourberieListener != null)
            Guard(() => _fourberieEvent?.RemoveEventHandler(null, _fourberieListener));
        _fourberieListener = null;
        _fourberieEvent = null;
        _fourberieHero = null;
    }

    private static void OnFourberieSchemeEnded(string kind, Clan actor, Clan target, Hero namedHero,
        bool succeeded, bool discovered, string outcome, int amount)
    {
        if (namedHero == null || Hero.MainHero == null || !succeeded) return;
        bool contract = outcome == "giver_paid" && (kind == "contract_murder_giver" || kind == "contract_destabilize_giver");
        if (!contract && actor != Clan.PlayerClan) return;
        Current?.RecordScheme(kind, namedHero, discovered, contract);
    }

    private void RecordScheme(string kind, Hero target, bool discovered, bool contract)
    {
        Guard(() =>
        {
            string format = kind switch
            {
                "contract_murder_giver" => "{=fc_qmem_contract_murder}The player completed a contract against {FC_PERSON}, who was the target.",
                "contract_destabilize_giver" => "{=fc_qmem_contract_scheme}The player completed a contract to undermine {FC_PERSON}.",
                "murder" or "stealth_murder" => "{=fc_qmem_murder}The player carried out an assassination against {FC_PERSON}.",
                "kidnap" => "{=fc_qmem_kidnap}The player orchestrated the capture of {FC_PERSON}.",
                "poison" => "{=fc_qmem_poison}The player carried out a poisoning scheme against {FC_PERSON}.",
                "blackmail" => "{=fc_qmem_blackmail}The player blackmailed {FC_PERSON}.",
                "defame" or "scandal" or "stealth_scandal" => "{=fc_qmem_scandal}The player successfully spread damaging allegations about {FC_PERSON}.",
                "stealth_prison_break_escaped" => "{=fc_qmem_escape}The player helped {FC_PERSON} escape captivity.",
                _ => null
            };
            if (format == null) return;
            string summary = new TextObject(format).SetTextVariable("FC_PERSON", target.Name).ToString();
            string key = StableKey("fourberie/" + kind + "/" + target.StringId + "/" + Day);

            Hero payer = null;
            if (contract) _fourberieHero?.Invoke("contractGiver", out payer);
            if (payer != null)
                Commit(key + "/payer/" + payer.StringId, () => AddMemory(payer, summary));
            if (target != Hero.MainHero && (kind == "stealth_prison_break_escaped" || (!contract && discovered)))
                Commit(key + "/target/" + target.StringId, () => AddMemory(target, summary));

            // Record the deed for the player without making a secret scheme a general rumor.
            Commit(key + "/private", () => RecordPrivateDeed(key, summary));
        });
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RecordPrivateDeed(string key, string summary)
    {
        string player = Hero.MainHero.StringId;
        FeedResult result = Feed.Record(new ExternalWorldEvent
        {
            Id = "fcqmem/" + key,
            SourceMod = Source,
            Summary = Clip(summary, 220),
            Magnitude = 35,
            Lifetime = ExternalEventLifetime.Deed,
            ActorHeroIds = new List<string> { player },
            KnownOnlyToThoseInvolved = true,
            KnownToHeroIds = new List<string> { player }
        });
        return result == FeedResult.Recorded || result == FeedResult.RejectedDuplicate;
    }
}
