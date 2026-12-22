using System;
using HarmonyLib;
using NpcMemoryService.Core.Prompts;

namespace FantasyCalradia.Battania;

internal static class DialogueIntent
{
    internal const string ExtractionRules =
        "\nFANTASY CALRADIA — INTENT AND ACTIONS\n" +
        "Use the latest player's words, who said them, the context and the NPC's actual reply. " +
        "In Russian, read indirect wording, negation, quotation, jokes and sarcasm in context. " +
        "A compliment, teasing, a pet name, or adult flirtation is social interest. It is not consent, an agreement, or an order. " +
        "A boast, curse, or warning of a danger from someone else is not automatically a threat from the speaker. " +
        "A demand backed by an intended consequence is a threat or leverage; it is not acceptance, a declaration of war, or a completed attack. " +
        "Do not record a hypothetical deal, invitation, quoted order, or future promise as a completed deed. " +
        "For mixed signals, keep each intent separate. Only emit an existing tag when the plain meaning of this reply meets that tag's documented conditions. " +
        "If unclear, leave the mechanical tag out. Keep the existing output schema and format.\n";

    internal static void Install(Harmony harmony)
    {
        if (AccessTools.TypeByName("CalradiaRemembers.CrActions") == null)
            return;
        try
        {
            InstallForRemembers(harmony);
        }
        catch (Exception ex)
        {
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Dialogue intent integration unavailable: " + ex.Message);
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void InstallForRemembers(Harmony harmony)
    {
        var prefix = AccessTools.Method(typeof(ActionInterpreterPromptBuilder),
            nameof(ActionInterpreterPromptBuilder.StablePrefixFor), new[] { typeof(LeanPromptLevel) });
        var single = AccessTools.Method(typeof(SingleCallExtractionPromptBuilder),
            nameof(SingleCallExtractionPromptBuilder.Build), new[] { typeof(string) });
        var patch = new HarmonyMethod(typeof(DialogueIntent), nameof(AppendExtractionRules));
        if (prefix != null) harmony.Patch(prefix, postfix: patch);
        if (single != null) harmony.Patch(single, postfix: patch);
    }

    private static void AppendExtractionRules(ref string __result)
    {
        __result += ExtractionRules;
    }
}
