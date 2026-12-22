using System;
using System.Collections.Generic;
using System.Linq;
using CalradiaRemembers;
using NpcMemoryService.Core.Actions;
using FantasyCalradia.Battania;
using R = FantasyCalradia.Roleplay;
using N = NpcMemoryService.Core.Extension;

namespace FantasyCalradia.AI;

internal sealed class CalradiaRemembersService : R.IRoleplayService
{
    public string OpenSessionId => CrConversation.OpenSessionId;
    public int? Regard(string id) => CrNpcMemory.GetRegard(id);
    public bool HasBiography(string id) => HeroBiographies.ForHero(id) != null;

    public R.MemoryResult AddMemory(R.MemoryEntry entry) =>
        CrNpcMemory.AddMemory(new CrMemoryEntry
        {
            NpcId = entry.NpcId, Kind = entry.Kind, Summary = entry.Summary,
            SourceMod = entry.SourceMod, Private = entry.Private,
        }) == MemoryResult.Added ? R.MemoryResult.Added : R.MemoryResult.RejectedNoStore;

    public R.ActionRegistrationResult RegisterAction(R.ExternalActionSpec action)
    {
        var result = CrActions.Register(new ExternalActionSpec
        {
            Name = action.Name,
            SourceMod = action.SourceMod,
            Description = action.Description,
            WhenToEmit = action.WhenToEmit,
            WhenNotToEmit = action.WhenNotToEmit,
            Parameters = action.Parameters?.Select(p => new ExternalActionParam(p.Name, p.Meaning)).ToArray(),
            IsEligible = action.IsEligible == null ? null : facts => action.IsEligible(new R.VerbFacts { NpcId = facts.NpcId }),
            TeachingText = action.TeachingText == null ? null : facts => action.TeachingText(new R.VerbFacts { NpcId = facts.NpcId }),
            Guidance = action.Guidance == null ? null : context => action.Guidance(new R.ActionGuidanceContext
            {
                Npc = new R.VerbFacts { NpcId = context.Npc.NpcId },
                PlayerMessage = context.PlayerMessage,
                MentionedSettlements = context.MentionedSettlements?.Select(place =>
                    new R.ResolvedEntity { Id = place.Id, Name = place.Name }).ToArray(),
            }),
            Execute = request =>
            {
                var response = action.Execute(new R.ActionRequest
                {
                    Facts = new R.VerbFacts { NpcId = request.Facts.NpcId },
                    Parameters = request.Parameters,
                });
                return response == null ? new N.ActionResult { Success = false } :
                    new N.ActionResult { Success = response.Success, Message = response.Message };
            },
        });
        return result == ActionRegistrationResult.Registered ? R.ActionRegistrationResult.Registered :
            result == ActionRegistrationResult.RejectedDuplicate ? R.ActionRegistrationResult.RejectedDuplicate :
            R.ActionRegistrationResult.RejectedInvalid;
    }

    public void RecordWorldEvent(R.WorldEvent entry) => Feed.Record(new ExternalWorldEvent
    {
        Id = entry.Id, SourceMod = entry.SourceMod, Summary = entry.Summary, Magnitude = entry.Magnitude,
        FactionIds = entry.FactionIds, HeroIds = entry.HeroIds, ActorHeroIds = entry.ActorHeroIds,
        PlaceId = entry.PlaceId, Lifetime = ExternalEventLifetime.Rumor,
    });

    public void UnregisterAction(string action) => CrActions.Unregister(action);
    public void RegisterText(string source, Func<R.CharacterTextFacts, IEnumerable<R.CharacterTextEntry>> text) =>
        CrCharacterText.RegisterSource(source, facts => text(new R.CharacterTextFacts
        {
            HeroId = facts.HeroId, IsPlayer = facts.IsPlayer, SeenByOther = facts.SeenByOther,
        })?.Select(entry => new CrCharacterTextEntry
        {
            Text = entry.Text, Lean = entry.Lean,
            Section = (CrCharacterTextSection)Enum.Parse(typeof(CrCharacterTextSection), entry.Section.ToString()),
        }).ToArray());

    public void UnregisterText(string source) => CrCharacterText.UnregisterSource(source);

    internal static void OnConversationEnded(CrConversationLog log) =>
        R.RoleplayBridge.Publish(new R.ConversationLog
        {
            NpcId = log.NpcId, SaveId = log.SaveId,
            Lines = log.Lines.Select(line => new R.TranscriptLine
            {
                Text = line.Text, SpeakerId = line.SpeakerId, IsPlayer = line.IsPlayer, IsNarration = line.IsNarration,
            }).ToArray(),
        });
}

