using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.OrderOfBattle;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(OrderOfBattleVM), "GetAgentTooltip")]
internal static class FormationBannerTooltip
{
    private static readonly HashSet<string> ReportedBanners = new HashSet<string>();

    private static bool Prefix(Agent __0, TextObject ____bannerText, ref List<TooltipProperty> __result)
    {
        ItemObject item = __0?.FormationBanner;
        if (!(item?.ItemComponent is BannerComponent banner) || banner.BannerEffect != null)
            return true;

        if (ReportedBanners.Add(item.StringId))
            TaleWorlds.Library.Debug.Print($"[Fantasy Calradia] Formation banner has no loaded effect: {item.StringId}.");

        __result = FormatWithoutEffect(__0.Name, item.Name, ____bannerText);
        return false;
    }

    private static List<TooltipProperty> FormatWithoutEffect(string captain, TextObject banner, TextObject label)
    {
        var result = new List<TooltipProperty>
        {
            new TooltipProperty(captain, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.Title),
        };
        if (!TextObject.IsNullOrEmpty(banner))
            result.Add(new TooltipProperty(label.ToString(), banner.ToString(), 0));
        return result;
    }
}
