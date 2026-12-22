using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Map.DistanceCache;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace FantasyCalradia.NavigationTools
{
    public static class NavigationCommands
    {
        private static bool IsMapReady =>
            Campaign.Current?.MapSceneWrapper != null &&
            GameStateManager.Current?.ActiveState is MapState &&
            MobileParty.MainParty != null;

        [CommandLineFunctionality.CommandLineArgumentFunction("position", "fcw")]
        public static string Position(List<string> args)
        {
            if (args.Count != 0)
                return "Usage: fcw.position";
            if (!IsMapReady)
                return "Open the campaign map first.";

            var position = MobileParty.MainParty.Position;
            var face = Campaign.Current.MapSceneWrapper.GetFaceIndex(in position);
            string xy = string.Format(CultureInfo.InvariantCulture, "X {0:F3}, Y {1:F3}",
                position.ToVec2().X, position.ToVec2().Y);
            return $"{xy}; face {face.FaceIndex}; terrain {face.FaceGroupIndex}; " +
                $"map faces {Campaign.Current.MapSceneWrapper.GetNumberOfNavigationMeshFaces()}";
        }

        [CommandLineFunctionality.CommandLineArgumentFunction("export_distance_cache", "fcw")]
        public static string ExportDistanceCache(List<string> args)
        {
            if (args.Count != 1 ||
                !Enum.TryParse(args[0], true, out MobileParty.NavigationType type) ||
                !new[] { "Default", "Naval", "All" }.Contains(args[0], StringComparer.OrdinalIgnoreCase))
                return "Usage: fcw.export_distance_cache Default|Naval|All";
            if (!IsMapReady)
                return "Open the campaign map and pause a test Sandbox first.";
            if (Campaign.Current.Models.MapDistanceModel.GetType().FullName !=
                "NavalDLC.GameComponents.NavalDLCMapDistanceModel")
                return "The active campaign is not using the War Sails distance model.";

            var invalidLocations = new List<string>();
            var scene = Campaign.Current.MapSceneWrapper;
            foreach (Settlement settlement in Settlement.All)
            {
                if (type != MobileParty.NavigationType.Naval)
                {
                    var gate = settlement.GatePosition;
                    if (!scene.GetFaceIndex(in gate).IsValid())
                        invalidLocations.Add(settlement.StringId + " gate");
                }
                if (type != MobileParty.NavigationType.Default && settlement.HasPort)
                {
                    var port = settlement.PortPosition;
                    if (!scene.GetFaceIndex(in port).IsValid())
                        invalidLocations.Add(settlement.StringId + " port");
                }
            }
            if (invalidLocations.Count != 0)
                return $"Export stopped before pathfinding. Invalid faces ({invalidLocations.Count}): " +
                    string.Join(", ", invalidLocations.Take(12));

            try
            {
                var cache = new SandBoxNavigationCache(type);
                cache.GetSceneXmlCrcValues(out uint sceneCrc, out uint meshCrc);
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Mount and Blade II Bannerlord", "FantasyCalradiaDistanceCaches",
                    $"{sceneCrc:X8}-{meshCrc:X8}",
                    DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture));
                string target = Path.Combine(directory, $"settlements_distance_cache_{type}.bin");
                cache.GenerateCacheData();
                Directory.CreateDirectory(directory);
                cache.Serialize(target);
                return $"Wrote {type} cache: {target}";
            }
            catch (Exception error)
            {
                return $"Cache export failed: {error.Message}";
            }
        }
    }
}
