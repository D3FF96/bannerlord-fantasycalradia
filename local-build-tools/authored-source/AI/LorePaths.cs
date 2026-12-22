using System;
using System.IO;
using CalradiaRemembers;
using HarmonyLib;

namespace FantasyCalradia.AI;

internal static class LorePaths
{
    private static string _stockFolder;
    private static string _loreFolder;

    internal static void Install(Harmony harmony)
    {
        try
        {
            _stockFolder = ModuleDataFolder(typeof(CrConversation).Assembly.Location);
            _loreFolder = Path.Combine(ModuleDataFolder(typeof(LorePaths).Assembly.Location), "Lore");
            var loader = AccessTools.TypeByName("CalradiaRemembers.Mapping.NarrativeLoader");
            var target = loader == null ? null : AccessTools.Method(loader, "ResolveCustomFirst", new[] { typeof(string) });
            if (target != null && target.ReturnType == typeof(string))
                harmony.Patch(target, postfix: new HarmonyMethod(typeof(LorePaths), nameof(Resolve)));
        }
        catch (Exception ex)
        {
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Lore integration unavailable: " + ex.Message);
        }
    }

    private static string ModuleDataFolder(string assemblyPath)
    {
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(assemblyPath), "..", "..", "ModuleData"));
    }

    private static void Resolve(string __0, ref string __result)
    {
        __result = SelectPath(__0, __result, _stockFolder, _loreFolder);
    }

    // Existing custom overrides take precedence. Only the four shipped lore files
    // are eligible for replacement of Calradia Remembers' own defaults.
    internal static string SelectPath(string name, string resolved, string stockFolder, string loreFolder)
    {
        if (name != "world.txt" && name != "races.json" &&
            name != "cultural_traditions.json" && name != "post_history_instructions.txt")
            return resolved;
        if (string.IsNullOrEmpty(resolved) || !string.Equals(
            Path.GetFullPath(resolved), Path.GetFullPath(Path.Combine(stockFolder, name)), StringComparison.OrdinalIgnoreCase))
            return resolved;
        string candidate = Path.Combine(loreFolder, name);
        return File.Exists(candidate) ? candidate : resolved;
    }
}
