using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.AkimboBridge;

public sealed class SubModule : MBSubModuleBase
{
    private const string HarmonyId = "FantasyCalradia.AkimboBridge";
    private Harmony _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        Type host = Type.GetType("AkimboMode.AkimboHost, AkimboMode", throwOnError: false);
        var target = host == null ? null : AccessTools.DeclaredMethod(host, "IsCompanion", new[] { typeof(Agent) });
        if (target == null || !target.IsStatic || target.ReturnType != typeof(bool))
        {
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Akimbo 1.1.0 AI hook not found. Blade Dancers will use native combat.");
            return;
        }

        _harmony = new Harmony(HarmonyId);
        try
        {
            _harmony.Patch(target, prefix: new HarmonyMethod(typeof(SubModule), nameof(AllowBladeDancer)),
                finalizer: new HarmonyMethod(typeof(SubModule), nameof(HandleUnavailableTeam)));
            BladeDancerCombat.Install(_harmony, host.Assembly);
            PlayerWeaponControl.Install(_harmony, host.Assembly);
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Akimbo AI enabled for Blade Dancers on both teams.");
        }
        catch (Exception exception)
        {
            _harmony.UnpatchAll(HarmonyId);
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Akimbo AI hook failed: " + exception);
        }
    }

    protected override void OnSubModuleUnloaded()
    {
        _harmony?.UnpatchAll(HarmonyId);
        base.OnSubModuleUnloaded();
    }

    private static readonly HashSet<string> BladeDancers = new HashSet<string>(StringComparer.Ordinal)
    {
        "fc_battania_elf_grove_blade_apprentice",
        "fc_battania_elf_grove_blade_dancer",
        "fc_battania_elf_silverleaf_candidate",
        "fc_battania_elf_silverleaf_blade_dancer",
        "fc_battania_elf_silverleaf_blade_master",
    };

    private static bool AllowBladeDancer(Agent __0, ref bool __result)
    {
        Mission mission = __0?.Mission;
        if (mission == null || (mission.Mode != MissionMode.Battle && mission.Mode != MissionMode.Deployment))
        {
            __result = false;
            return false;
        }

        Team actorTeam = __0.Team;
        Team playerTeam = mission.PlayerTeam;
        if (actorTeam?.IsValid != true || playerTeam?.IsValid != true ||
            actorTeam.Mission != mission || playerTeam.Mission != mission)
        {
            __result = false;
            return false;
        }

        if (!IsBladeDancer(__0))
            return true;
        __result = true;
        return false;
    }

    private static Exception HandleUnavailableTeam(Exception __exception, ref bool __result)
    {
        // The native team can be detached during a mission transition after the eligibility check.
        if (__exception is NullReferenceException &&
            __exception.TargetSite?.DeclaringType == typeof(Team) &&
            __exception.TargetSite.Name == nameof(Team.IsFriendOf))
        {
            __result = false;
            return null;
        }
        return __exception;
    }

    internal static bool IsBladeDancer(Agent actor) =>
        BladeDancers.Contains(actor?.Character?.StringId) && !GameNetwork.IsMultiplayerOrReplay &&
        actor.Team != null && actor.IsActive() && actor.IsHuman && actor.IsAIControlled &&
        actor.Monster != null && actor.Equipment != null;
}
