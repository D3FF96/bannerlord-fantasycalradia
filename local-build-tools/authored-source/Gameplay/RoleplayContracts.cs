using System;
using System.Collections.Generic;

namespace FantasyCalradia.Roleplay;

internal enum ActionRegistrationResult { Registered, RejectedInvalid, RejectedDuplicate }
internal enum MemoryResult { Added, RejectedInvalid, RejectedUnknownHero, RejectedNoStore }
internal enum CharacterTextSection { Appearance, Backstory, Private }

internal sealed class VerbFacts { internal string NpcId { get; set; } }
internal sealed class ResolvedEntity { internal string Id { get; set; } internal string Name { get; set; } }
internal sealed class ActionGuidanceContext
{
    internal VerbFacts Npc { get; set; }
    internal string PlayerMessage { get; set; }
    internal IReadOnlyList<ResolvedEntity> MentionedSettlements { get; set; }
}
internal sealed class ActionRequest
{
    internal VerbFacts Facts { get; set; }
    internal IReadOnlyDictionary<string, string> Parameters { get; set; }
}
internal sealed class ActionResult
{
    internal bool Success { get; set; }
    internal string Message { get; set; }
}
internal sealed class ExternalActionParam
{
    internal string Name { get; }
    internal string Meaning { get; }
    internal ExternalActionParam(string name, string meaning) { Name = name; Meaning = meaning; }
}
internal sealed class ExternalActionSpec
{
    internal string Name { get; set; }
    internal string SourceMod { get; set; }
    internal string Description { get; set; }
    internal IReadOnlyList<string> WhenToEmit { get; set; }
    internal IReadOnlyList<string> WhenNotToEmit { get; set; }
    internal IReadOnlyList<ExternalActionParam> Parameters { get; set; }
    internal Func<VerbFacts, bool> IsEligible { get; set; }
    internal Func<VerbFacts, string> TeachingText { get; set; }
    internal Func<ActionGuidanceContext, string> Guidance { get; set; }
    internal Func<ActionRequest, ActionResult> Execute { get; set; }
}
internal sealed class MemoryEntry
{
    internal string NpcId { get; set; }
    internal string Summary { get; set; }
    internal string Kind { get; set; }
    internal string SourceMod { get; set; }
    internal bool Private { get; set; }
}
internal sealed class CharacterTextFacts
{
    internal string HeroId { get; set; }
    internal bool IsPlayer { get; set; }
    internal bool SeenByOther { get; set; }
}
internal sealed class CharacterTextEntry
{
    internal string Text { get; set; }
    internal CharacterTextSection Section { get; set; }
    internal bool Lean { get; set; }
}
internal sealed class TranscriptLine
{
    internal string Text { get; set; }
    internal string SpeakerId { get; set; }
    internal bool IsPlayer { get; set; }
    internal bool IsNarration { get; set; }
}
internal sealed class ConversationLog
{
    internal string NpcId { get; set; }
    internal string SaveId { get; set; }
    internal IReadOnlyList<TranscriptLine> Lines { get; set; }
}

internal sealed class WorldEvent
{
    internal string Id { get; set; }
    internal string SourceMod { get; set; }
    internal string Summary { get; set; }
    internal int Magnitude { get; set; }
    internal List<string> FactionIds { get; set; }
    internal List<string> HeroIds { get; set; }
    internal List<string> ActorHeroIds { get; set; }
    internal string PlaceId { get; set; }
}

internal interface IRoleplayService
{
    string OpenSessionId { get; }
    int? Regard(string heroId);
    MemoryResult AddMemory(MemoryEntry entry);
    ActionRegistrationResult RegisterAction(ExternalActionSpec action);
    void UnregisterAction(string action);
    void RegisterText(string source, Func<CharacterTextFacts, IEnumerable<CharacterTextEntry>> text);
    void UnregisterText(string source);
    bool HasBiography(string heroId);
    void RecordWorldEvent(WorldEvent entry);
}

internal static class RoleplayBridge
{
    internal static IRoleplayService Service { get; set; }
    internal static string OpenSessionId => Service?.OpenSessionId;
    internal static int? GetRegard(string id) => Service?.Regard(id);
    // Native pledges and oaths continue to work when the optional AI integration is absent.
    internal static MemoryResult AddMemory(MemoryEntry entry) => Service?.AddMemory(entry) ?? MemoryResult.Added;
    internal static ActionRegistrationResult Register(ExternalActionSpec action) =>
        Service?.RegisterAction(action) ?? ActionRegistrationResult.RejectedInvalid;
    internal static void Unregister(string action) => Service?.UnregisterAction(action);
    internal static void RegisterSource(string id, Func<CharacterTextFacts, IEnumerable<CharacterTextEntry>> text) =>
        Service?.RegisterText(id, text);
    internal static void UnregisterSource(string id) => Service?.UnregisterText(id);
    internal static bool HasBiography(string id) => Service?.HasBiography(id) == true;
    internal static void Record(WorldEvent entry) => Service?.RecordWorldEvent(entry);
    internal static event Action<ConversationLog> Ended;
    internal static void Publish(ConversationLog log) => Ended?.Invoke(log);
}

