using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static partial class Program
{
    private static void AdaptSoldierHealing(ReaderParameters readers, string bin, string source, string destination)
    {
        using var soldier = AssemblyDefinition.ReadAssembly(source, readers);
        if (soldier.Name.Name != "ServeAsSoldier.v1.5.7" || soldier.Name.Version != new Version(1, 5, 7, 6))
            throw new InvalidDataException("Expected Serve as Soldier 1.5.7.6.");
        using var campaign = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.CampaignSystem.dll"), readers);
        var skillHelper = campaign.GetType("Helpers.SkillHelper");
        var addPartyBonus = skillHelper.Methods.Single(method => method.Name == "AddSkillBonusForParty");
        var originalLookup = skillHelper.Methods.Single(method => method.Name == "GetEffectivePartyLeaderForSkill");
        int calls = addPartyBonus.Body.Instructions.Count(instruction => instruction.OpCode == OpCodes.Call &&
            instruction.Operand is MethodReference called && called.FullName == originalLookup.FullName);
        if (calls != 1)
            throw new InvalidDataException("Expected one ordinary leader fallback call in the party skill calculation.");

        var target = soldier.MainModule;
        var harmony = ResolveHarmony(target, readers);
        var patch = CreateHarmonyPatch(target, harmony, "ServeAsSoldier.Patches", "FantasyCalradiaPartySkillCompatibility", addPartyBonus);
        var safeLookup = AddSafeLeaderLookup(target, patch, campaign, originalLookup);
        var replacer = target.ImportReference(harmony.GetType("HarmonyLib.Transpilers").Methods
            .Single(method => method.Name == "MethodReplacer" && method.Parameters.Count == 3));
        var replacement = new MethodDefinition("Transpiler", MethodAttributes.Public | MethodAttributes.Static,
            replacer.ReturnType);
        replacement.Parameters.Add(new ParameterDefinition("instructions", ParameterAttributes.None, replacer.Parameters[0].ParameterType));
        patch.Methods.Add(replacement);
        // Resolve both non-generic method tokens to the MethodBase accepted by Harmony.
        var framework = target.TypeSystem.CoreLibrary;
        var methodBase = new TypeReference("System.Reflection", "MethodBase", target, framework);
        var getMethod = new MethodReference("GetMethodFromHandle", methodBase, methodBase);
        getMethod.Parameters.Add(new ParameterDefinition(new TypeReference("System", "RuntimeMethodHandle", target, framework, true)));
        var il = replacement.Body.GetILProcessor();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldtoken, target.ImportReference(originalLookup));
        il.Emit(OpCodes.Call, getMethod);
        il.Emit(OpCodes.Ldtoken, safeLookup);
        il.Emit(OpCodes.Call, getMethod);
        il.Emit(OpCodes.Call, replacer);
        il.Emit(OpCodes.Ret);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        soldier.Write(destination);
        Console.WriteLine("Serve as Soldier: guard the engine's first-troop fallback used by party skill bonuses.");
    }

    private static MethodDefinition AddSafeLeaderLookup(ModuleDefinition target, TypeDefinition patch,
        ModuleDefinition campaign, MethodDefinition original)
    {
        var party = campaign.GetType("TaleWorlds.CampaignSystem.Party.PartyBase");
        var roster = campaign.GetType("TaleWorlds.CampaignSystem.Roster.TroopRoster");
        var hero = campaign.GetType("TaleWorlds.CampaignSystem.Hero");
        var method = new MethodDefinition("GetEffectiveLeaderSafely", MethodAttributes.Private | MethodAttributes.Static,
            target.ImportReference(original.ReturnType));
        method.Parameters.Add(new ParameterDefinition(target.ImportReference(party)));
        patch.Methods.Add(method);
        method.Body.InitLocals = true;
        var members = new VariableDefinition(target.ImportReference(roster));
        var result = new VariableDefinition(method.ReturnType);
        method.Body.Variables.Add(members);
        method.Body.Variables.Add(result);
        var il = method.Body.GetILProcessor();
        var leaderCharacter = il.Create(OpCodes.Callvirt, target.ImportReference(hero.Methods.Single(m => m.Name == "get_CharacterObject")));
        var noCharacter = il.Create(OpCodes.Ldnull);
        var readFirst = il.Create(OpCodes.Ldloc, members);
        var catchIndex = il.Create(OpCodes.Pop);
        var completed = il.Create(OpCodes.Ldloc, result);

        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Brfalse_S, noCharacter);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Callvirt, target.ImportReference(party.Methods.Single(m => m.Name == "get_LeaderHero")));
        il.Emit(OpCodes.Dup);
        il.Emit(OpCodes.Brtrue_S, leaderCharacter);
        il.Emit(OpCodes.Pop);
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Callvirt, target.ImportReference(party.Methods.Single(m => m.Name == "get_MemberRoster")));
        il.Emit(OpCodes.Stloc, members);
        il.Emit(OpCodes.Ldloc, members);
        il.Emit(OpCodes.Brfalse_S, noCharacter);
        foreach (var getter in new[] { "get_TotalManCount", "get_Count" })
        {
            il.Emit(OpCodes.Ldloc, members);
            il.Emit(OpCodes.Callvirt, target.ImportReference(roster.Methods.Single(m => m.Name == getter)));
            il.Emit(OpCodes.Ldc_I4_0);
            il.Emit(OpCodes.Ble_S, noCharacter);
        }
        il.Append(readFirst);
        il.Emit(OpCodes.Ldc_I4_0);
        il.Emit(OpCodes.Callvirt, target.ImportReference(roster.Methods.Single(m => m.Name == "GetCharacterAtIndex")));
        il.Emit(OpCodes.Stloc, result);
        il.Emit(OpCodes.Leave_S, completed);
        il.Append(catchIndex);
        il.Emit(OpCodes.Ldnull);
        il.Emit(OpCodes.Stloc, result);
        il.Emit(OpCodes.Leave_S, completed);
        il.Append(completed);
        il.Emit(OpCodes.Ret);
        il.Append(noCharacter);
        il.Emit(OpCodes.Ret);
        il.Append(leaderCharacter);
        il.Emit(OpCodes.Ret);
        method.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch)
        {
            CatchType = new TypeReference("System", "IndexOutOfRangeException", target, target.TypeSystem.CoreLibrary),
            TryStart = readFirst,
            TryEnd = catchIndex,
            HandlerStart = catchIndex,
            HandlerEnd = completed,
        });
        return method;
    }
}
