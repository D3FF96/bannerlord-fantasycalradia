using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SOTOR.AbilitySystem;
using SOTOR.AbilitySystem.Missions;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Battania;

internal static class ApprenticeCasting
{
    // SOTOR 3.7.0 stores apprentice spells and Winds by index. The engine can reuse that index.
    private static readonly Dictionary<int, WeakReference<Agent>> Owners = new Dictionary<int, WeakReference<Agent>>();
    private static AccessTools.FieldRef<AgentComponent, Agent> _getAgent;

    internal static void Install(Harmony harmony)
    {
        Type caster = typeof(SotorApprenticeCaster);
        var loadout = AccessTools.Method(caster, "For", new[] { typeof(Agent) });
        if (loadout == null)
            return;

        harmony.Patch(AccessTools.Method(caster, nameof(SotorApprenticeCaster.Equip)),
            prefix: Patch(nameof(RegisterOwner)), postfix: Patch(nameof(ForgetFailedEquip)));
        harmony.Patch(AccessTools.Method(caster, nameof(SotorApprenticeCaster.Clear)), postfix: Patch(nameof(ClearOwners)));
        harmony.Patch(loadout, prefix: Patch(nameof(CheckOwner)));
        foreach (string method in new[]
                 {
                     nameof(SotorApprenticeWinds.IsTracked), nameof(SotorApprenticeWinds.Get),
                     nameof(SotorApprenticeWinds.Spend), nameof(SotorApprenticeWinds.NoteCannotAfford),
                 })
            harmony.Patch(AccessTools.Method(typeof(SotorApprenticeWinds), method), prefix: Patch(nameof(CheckOwner)));
        _getAgent = AccessTools.FieldRefAccess<AgentComponent, Agent>("Agent");
        harmony.Patch(AccessTools.Method(typeof(SotorDuelWizardAIComponent), nameof(SotorDuelWizardAIComponent.OnTick)),
            prefix: Patch(nameof(CanKeepCasting)));
    }

    private static HarmonyMethod Patch(string name) => new HarmonyMethod(typeof(ApprenticeCasting), name);

    private static void RegisterOwner(Agent __0)
    {
        if (__0 != null)
            Owners[__0.Index] = new WeakReference<Agent>(__0);
    }

    private static void ForgetFailedEquip(Agent __0, bool __result)
    {
        if (!__result && CheckOwner(__0))
            Owners.Remove(__0.Index);
    }

    private static void ClearOwners() => Owners.Clear();

    private static bool CheckOwner(Agent __0) =>
        __0 != null && Owners.TryGetValue(__0.Index, out var owner) && owner.TryGetTarget(out var agent) &&
        ReferenceEquals(__0, agent);

    private static bool CanKeepCasting(SotorDuelWizardAIComponent __instance)
    {
        Agent agent = _getAgent(__instance);
        if (!SotorApprenticeWinds.IsTracked(agent) || agent.GetComponent<AbilityComponent>() is not AbilityComponent spells ||
            spells.KnownAbilitySystem.Count == 0)
            return true;

        float winds = SotorApprenticeWinds.Get(agent);
        if (spells.KnownAbilitySystem.Any(ability => ability.Template.WindsOfMagicCost <= winds))
            return true;

        __instance.CurrentCastingBehavior?.Terminate();
        __instance.CurrentCastingBehavior?.TacticalBehavior?.Terminate();
        __instance.CurrentCastingBehavior = null;
        return false;
    }
}
