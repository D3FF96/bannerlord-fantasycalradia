using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Conversation;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Overlay;

namespace FantasyCalradia.Battania;

[HarmonyPatch]
internal static class EncounterPartyPortrait
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        Type type = typeof(GameMenuPartyItemVM);
        yield return AccessTools.Constructor(type,
            new[] { typeof(Action<GameMenuPartyItemVM>), typeof(PartyBase), typeof(bool) });
        yield return AccessTools.Method(type, nameof(GameMenuPartyItemVM.RefreshVisual));
        yield return AccessTools.Method(type, "OnPlayerCharacterChangedEvent");
        yield return AccessTools.Method(type, "GetEncyclopediaPageLink");
        yield return AccessTools.Constructor(typeof(ConversationAggressivePartyItemVM),
            new[] { typeof(MobileParty), typeof(CharacterObject) });
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var nativeLookup = AccessTools.Method(typeof(PartyBaseHelper), nameof(PartyBaseHelper.GetVisualPartyLeader));
        var uiLookup = AccessTools.Method(typeof(CampaignUIHelper), nameof(CampaignUIHelper.GetVisualPartyLeader));
        var safeLookup = AccessTools.Method(typeof(EncounterPartyPortrait), nameof(FindVisualLeader));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(nativeLookup) || instruction.Calls(uiLookup))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = safeLookup;
            }
            yield return instruction;
        }
    }

    private static CharacterObject FindVisualLeader(PartyBase party) =>
        party?.MemberRoster?.Count > 0 ? PartyBaseHelper.GetVisualPartyLeader(party) : party?.LeaderHero?.CharacterObject;
}
