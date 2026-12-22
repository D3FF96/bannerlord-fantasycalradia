using System;
using System.Collections.Generic;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Library;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(MissionAlleyHandler), "EndFightIfPlayerIsFarAwayOrNearGuard")]
internal static class AlleyRetreat
{
    private static readonly AccessTools.FieldRef<Vec3> FightPosition =
        AccessTools.StaticFieldRefAccess<Vec3>(AccessTools.DeclaredField(typeof(MissionAlleyHandler), "_fightPosition"));
    private static readonly AccessTools.FieldRef<List<Agent>> Guards =
        AccessTools.StaticFieldRefAccess<List<Agent>>(AccessTools.DeclaredField(typeof(MissionAlleyHandler), "_guardAgents"));
    private static readonly Action<MissionAlleyHandler> EndFight =
        AccessTools.MethodDelegate<Action<MissionAlleyHandler>>(
            AccessTools.DeclaredMethod(typeof(MissionAlleyHandler), "EndFight"), virtualCall: false);

    private static bool Prefix(MissionAlleyHandler __instance)
    {
        var player = __instance.Mission.MainAgent;
        Vec3 center = FightPosition();
        var fight = __instance.Mission.GetMissionBehavior<MissionFightHandler>();
        if (player == null || center == Vec3.Invalid || fight?.IsThereActiveFight() != true)
            return true;

        Vec3 position = player.Position;
        float distance = (position - center).Length;
        bool nearGuard = distance >= 15f && IsNearAgent(Guards(), position, 7f);
        bool enemiesClose = nearGuard && IsNearAgent(fight.OpponentSideAgents, position, 9f);
        if (ShouldEnd(distance, nearGuard, enemiesClose))
            EndFight(__instance);
        return false;
    }

    internal static bool ShouldEnd(float distance, bool nearGuard, bool enemiesClose) =>
        distance >= 35f || (distance >= 15f && nearGuard && !enemiesClose);

    private static bool IsNearAgent(IReadOnlyList<Agent> agents, Vec3 position, float radius)
    {
        if (agents == null)
            return false;

        for (int i = 0; i < agents.Count; i++)
            if (agents[i].IsActive() && (position - agents[i].Position).Length <= radius)
                return true;
        return false;
    }
}
