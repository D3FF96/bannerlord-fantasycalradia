using HarmonyLib;
using NavalDLC.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.NavigationTools
{
    public sealed class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "FantasyCalradia.NavigationTools";
        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            _harmony = new Harmony(HarmonyId);
            _harmony.CreateClassProcessor(typeof(NavalBanditSafeZonePatch)).Patch();
        }

        protected override void OnSubModuleUnloaded()
        {
            _harmony?.UnpatchAll(HarmonyId);
            base.OnSubModuleUnloaded();
        }
    }

    [HarmonyPatch(typeof(NavalDLCBanditDensityModel), nameof(NavalDLCBanditDensityModel.IsPositionInsideNavalSafeZone))]
    internal static class NavalBanditSafeZonePatch
    {
        private static bool Prefix(CampaignVec2 position, ref bool __result)
        {
            if (!position.IsValid() || position.IsOnLand)
                return true;

            // A valid sea face can be outside the naval entrance cache on an expanded map.
            var face = position.Face;
            var mapDistance = Campaign.Current.Models.MapDistanceModel;
            if (face.IsValid() && mapDistance.GetClosestEntranceToFace(face, MobileParty.NavigationType.Naval).Item1 != null)
                return true;

            __result = false;
            return false;
        }
    }
}
