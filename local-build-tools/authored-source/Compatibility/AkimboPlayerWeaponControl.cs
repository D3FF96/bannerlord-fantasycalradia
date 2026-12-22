using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Localization;
using TaleWorlds.Library;

namespace FantasyCalradia.AkimboBridge;

internal static class PlayerWeaponControl
{
    private static Type _dualType;
    private static FieldInfo _dualController;
    private static MethodInfo _getState;
    private static MethodInfo _setMode;
    private static MethodInfo _switchHand;
    [ThreadStatic] private static bool _restoringShield;

    internal static void Install(Harmony harmony, Assembly akimbo)
    {
        var controls = akimbo.GetType("AkimboMode.AkimboMissionControls", throwOnError: true);
        _dualType = akimbo.GetType("AkimboMode.DualWieldLogic", throwOnError: true);
        _dualController = AccessTools.DeclaredField(controls, "_dual");
        _getState = AccessTools.DeclaredMethod(_dualType, "TryGetState");
        _setMode = AccessTools.DeclaredMethod(_dualType, "SetDesired");
        _switchHand = AccessTools.DeclaredMethod(_dualType, "ToggleHand");
        harmony.Patch(AccessTools.DeclaredMethod(controls, "OnMissionTick"),
            prefix: new HarmonyMethod(typeof(PlayerWeaponControl), nameof(PlayerTick)));
        harmony.Patch(AccessTools.DeclaredMethod(typeof(Agent), nameof(Agent.TryToWieldWeaponInSlot),
                new[] { typeof(EquipmentIndex), typeof(Agent.WeaponWieldActionType), typeof(bool) }),
            prefix: new HarmonyMethod(typeof(PlayerWeaponControl), nameof(ShieldSelected)) { priority = Priority.First });
    }

    private static bool PlayerTick(MissionLogic __instance)
    {
        if (!Input.IsKeyPressed(InputKey.LeftAlt) || !Input.IsKeyDown(InputKey.LeftControl))
            return false;

        var mission = __instance.Mission;
        Agent actor = mission?.MainAgent;
        if (actor == null || !actor.IsActive() || actor.IsAIControlled ||
            mission.Mode != MissionMode.Battle || GameNetwork.IsMultiplayerOrReplay || MBCommon.IsPaused ||
            MissionState.Current?.Paused == true || !mission.AllowAiTicking)
            return false;

        object dual = _dualController.GetValue(__instance);
        if (dual == null)
            return false;

        bool enabled = IsEnabled(dual, actor);
        if (enabled && Input.IsKeyDown(InputKey.LeftShift))
        {
            _switchHand.Invoke(dual, new object[] { actor });
            return false;
        }

        if (!(bool)_setMode.Invoke(dual, new object[] { actor, !enabled }) && !enabled)
            InformationManager.DisplayMessage(new InformationMessage(
                new TextObject("{=fc_akimbo_player_pair}Equip two compatible melee weapons to use dual wielding.").ToString()));
        return false;
    }

    private static bool IsEnabled(object controller, Agent actor)
    {
        var query = new object[] { actor, false, false, false, false };
        _getState.Invoke(controller, query);
        return (bool)query[1] || (bool)query[2] || (bool)query[4];
    }

    private static void ShieldSelected(Agent __instance, EquipmentIndex __0)
    {
        var mission = __instance.Mission;
        if (_restoringShield || mission?.MainAgent != __instance || __instance.IsAIControlled ||
            __instance.Equipment == null || (int)__0 < 0 || (int)__0 >= 4 || !__instance.Equipment[__0].IsShield())
            return;

        var controller = mission.MissionBehaviors.FirstOrDefault(behavior => _dualType.IsInstanceOfType(behavior));
        if (controller == null || !IsEnabled(controller, __instance))
            return;

        _restoringShield = true;
        try
        {
            _setMode.Invoke(controller, new object[] { __instance, false });
        }
        finally
        {
            _restoringShield = false;
        }
    }
}
