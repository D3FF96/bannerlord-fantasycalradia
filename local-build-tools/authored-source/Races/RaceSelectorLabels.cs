using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator;

namespace FantasyCalradia.Battania;

[HarmonyPatch]
internal static class RaceSelectorLabels
{
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(FaceGenVM), nameof(FaceGenVM.Refresh), new[] { typeof(bool) });
        yield return AccessTools.Method(typeof(FaceGenVM), nameof(FaceGenVM.RefreshValues), Type.EmptyTypes);
    }

    [HarmonyPostfix]
    private static void Label(FaceGenVM __instance)
    {
        string[] races = FaceGen.GetRaceNames();
        var choices = __instance.RaceSelector?.ItemList;
        if (races == null || choices == null || choices.Count != races.Length)
            return;

        for (int i = 0; i < races.Length; i++)
        {
            switch (races[i])
            {
                case "fc_northern_orc":
                    choices[i].StringItem = new TextObject("{=fc_northern_orc_title}Northern Orc").ToString();
                    break;
                case "fc_amber_demon":
                    choices[i].StringItem = new TextObject("{=fc_amber_demon_title}Amber Demon").ToString();
                    break;
                case "fc_high_elf":
                    choices[i].StringItem = new TextObject("{=fc_high_elf_title}High Elf").ToString();
                    break;
                case "fc_dark_elf":
                    choices[i].StringItem = new TextObject("{=fc_dark_elf_title}Dark Elf").ToString();
                    break;
            }
        }
    }
}
