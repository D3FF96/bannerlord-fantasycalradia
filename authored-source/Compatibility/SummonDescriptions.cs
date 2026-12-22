using System;
using HarmonyLib;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal static class SummonDescriptions
{
    internal static bool TryInstall(Harmony harmony)
    {
        Type template = AccessTools.TypeByName("SOTOR.AbilitySystem.AbilityTemplate");
        if (template == null)
            return false;

        var description = AccessTools.PropertyGetter(template, "TooltipDescription");
        if (description?.ReturnType != typeof(string))
            return false;

        harmony.Patch(description, postfix: new HarmonyMethod(typeof(SummonDescriptions), nameof(Localize)));
        return true;
    }

    private static void Localize(ref string __result)
    {
        switch (__result)
        {
            case "Raise six skeleton warriors to fight for you.":
                __result = new TextObject("{=fc_invasion_summon_skeletons}Raise six skeleton warriors to fight for you.").ToString();
                break;
            case "Raise nine grave guards to fight for you.":
                __result = new TextObject("{=fc_invasion_summon_guards}Raise nine grave guards to fight for you.").ToString();
                break;
        }
    }
}
