using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.AkimboBridge;

internal static class BladeDancerCombat
{
    private sealed class Swing
    {
        internal bool Releasing;
    }

    private static readonly ConditionalWeakTable<object, Swing> Swings = new();
    private static Func<Mission, MissionBehavior> _findLogic;
    private static Action<MissionBehavior, Mission> _visit;
    private static Func<MissionBehavior, Agent, object> _lookup;
    private static AccessTools.FieldRef<object, int> _changing, _saving;
    private static AccessTools.FieldRef<object, bool> _ending, _active, _attached, _requested, _appliedLeft, _left, _pending;
    private static AccessTools.FieldRef<object, EquipmentIndex> _activeSlot;
    private static AccessTools.FieldRef<object, float> _nextSwitch;

    // Bind Akimbo's private reference type once. A typed dictionary enumerator avoids boxing every entry every frame.
    private static void BindStates<T>(Type logic) where T : class
    {
        var states = AccessTools.FieldRefAccess<object, Dictionary<Agent, T>>(
            RequireField(logic, "_states", typeof(Dictionary<Agent, T>)));
        _lookup = (instance, actor) => states(instance).TryGetValue(actor, out T state) ? state : null;
        _visit = (instance, mission) =>
        {
            foreach (var pair in states(instance))
                Track(mission, pair.Key, pair.Value);
        };
    }

    private static AccessTools.FieldRef<object, T> Bind<T>(Type owner, string name) =>
        AccessTools.FieldRefAccess<object, T>(RequireField(owner, name, typeof(T)));

    internal static void Install(Harmony harmony, Assembly akimbo)
    {
        Type logic = akimbo.GetType("AkimboMode.DualWieldLogic", throwOnError: true);
        Type state = logic.GetNestedType("State", BindingFlags.NonPublic) ??
            throw new MissingMemberException(logic.FullName, "State");
        _findLogic = (Func<Mission, MissionBehavior>)AccessTools.DeclaredMethod(typeof(BladeDancerCombat), nameof(FindLogic))
            .MakeGenericMethod(logic).CreateDelegate(typeof(Func<Mission, MissionBehavior>));

        AccessTools.DeclaredMethod(typeof(BladeDancerCombat), nameof(BindStates))
            .MakeGenericMethod(state).Invoke(null, new object[] { logic });
        _changing = Bind<int>(logic, "_changing");
        _ending = Bind<bool>(logic, "_ending");
        _saving = Bind<int>(logic, "_saving");
        _active = Bind<bool>(state, "Active");
        _attached = Bind<bool>(state, "PassiveAttached");
        _requested = Bind<bool>(state, "Requested");
        _activeSlot = Bind<EquipmentIndex>(state, "ActiveSlot");
        _nextSwitch = Bind<float>(state, "NextAutoSwitch");
        _appliedLeft = Bind<bool>(state, "AppliedLeft");
        _left = Bind<bool>(state, "Left");
        _pending = Bind<bool>(state, "Pending");

        var tick = AccessTools.DeclaredMethod(logic, nameof(MissionBehavior.OnPreMissionTick), new[] { typeof(float) });
        var wield = AccessTools.DeclaredMethod(typeof(Agent), nameof(Agent.TryToWieldWeaponInSlot),
            new[] { typeof(EquipmentIndex), typeof(Agent.WeaponWieldActionType), typeof(bool) });
        if (tick == null || wield == null)
            throw new MissingMethodException("Akimbo or Bannerlord weapon switching changed.");

        harmony.Patch(tick, prefix: new HarmonyMethod(typeof(BladeDancerCombat), nameof(QueueHandAfterSwing)));
        harmony.Patch(wield, prefix: new HarmonyMethod(typeof(BladeDancerCombat), nameof(KeepActiveBlade))
        {
            priority = Priority.First,
        });
    }

    private static MissionBehavior FindLogic<T>(Mission mission) where T : MissionBehavior => mission.GetMissionBehavior<T>();

    private static FieldInfo RequireField(Type type, string name, Type valueType)
    {
        FieldInfo field = AccessTools.DeclaredField(type, name);
        return field != null && valueType.IsAssignableFrom(field.FieldType)
            ? field : throw new MissingFieldException(type.FullName, name);
    }

    private static void QueueHandAfterSwing(MissionBehavior __instance, float __0)
    {
        Mission mission = __instance.Mission;
        if (mission == null || mission.Mode != MissionMode.Battle || __0 <= 0 ||
            !mission.AllowAiTicking || MBCommon.IsPaused || _ending(__instance) ||
            _saving(__instance) != 0)
            return;

        _visit(__instance, mission);
    }

    private static void Track(Mission mission, Agent actor, object state)
    {
        if (!SubModule.IsBladeDancer(actor) || actor.MountAgent != null || actor.IsUsingGameObject)
        {
            // Return to Akimbo's timed switching if the player takes over or the actor mounts.
            if (Swings.Remove(state))
                _nextSwitch(state) = mission.CurrentTime + 3f;
            return;
        }

        if (!_active(state) || !_requested(state))
        {
            Swings.Remove(state);
            return;
        }

        Swing swing = Swings.GetValue(state, _ => new Swing());
        if (!float.IsPositiveInfinity(_nextSwitch(state)))
            _nextSwitch(state) = float.PositiveInfinity;
        bool releasing = actor.GetCurrentActionStage(0) == Agent.ActionStage.AttackRelease ||
            actor.GetCurrentActionStage(1) == Agent.ActionStage.AttackRelease;
        if (releasing)
        {
            swing.Releasing = true;
            return;
        }

        if (!swing.Releasing)
            return;

        // Akimbo applies the requested hand when its own combat checks allow the swap.
        swing.Releasing = false;
        _left(state) = !_appliedLeft(state);
        _pending(state) = true;
    }

    private static bool KeepActiveBlade(Agent __instance, EquipmentIndex __0, bool __2)
    {
        Agent actor = __instance;
        if (__2 || actor?.Mission?.Mode != MissionMode.Battle || !SubModule.IsBladeDancer(actor) ||
            actor.MountAgent != null || actor.IsUsingGameObject || __0 == EquipmentIndex.None ||
            actor.GetPrimaryWieldedItemIndex() != __0)
            return true;

        MissionBehavior logic = _findLogic(actor.Mission);
        if (logic == null || _changing(logic) != 0 || _ending(logic))
            return true;

        object state = _lookup(logic, actor);
        // Even a repeat selection tears down the passive blade in Akimbo's equipment prefix.
        return state == null || !_active(state) || !_attached(state) ||
            !_requested(state) || _activeSlot(state) != __0;
    }
}
