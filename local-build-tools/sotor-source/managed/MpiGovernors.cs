using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static partial class Program
{
    private static void AdaptMpiGovernors(ReaderParameters readers, string bin, string source, string destination)
    {
        using var mod = AssemblyDefinition.ReadAssembly(source, readers);
        if (mod.Name.Name != "MorePersonalInteractions")
            throw new InvalidDataException("Expected the More Personal Interactions assembly.");
        using var manager = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.ModuleManager.dll"), readers);
        var active = manager.GetType("TaleWorlds.ModuleManager.ModuleHelper").Methods.Single(method =>
            method.IsStatic && method.IsPublic && method.Name == "IsModuleActive" &&
            method.Parameters.Count == 1 && method.Parameters[0].ParameterType.FullName == "System.String");
        var isModuleActive = mod.MainModule.ImportReference(active);

        var run = mod.MainModule.GetType("MorePersonalInteractions.MPIGovernorAdministrationManager")
            .Methods.Single(method => method.Name == "ExecuteAutonomousAction" &&
                method.Parameters.Count == 2 && method.ReturnType.FullName == "System.Boolean");
        // Verify the exact switch layout before using the author's action priorities.
        var expect = new[] { "TryFoodProcurement", "TryConstructionLabor", "TryTraining", "TryRecruitment", "TryTownIssues", "TryVillageIssues" };
        var branch = run.Body.Instructions.Single(instruction => instruction.OpCode == OpCodes.Switch);
        var targets = (Instruction[])branch.Operand;
        if (targets.Length != expect.Length || !targets.Select((target, index) =>
            FirstAction(target, expect) == expect[index]).All(matches => matches))
            throw new InvalidDataException("Unexpected autonomous governor action table.");
        if (run.Body.Instructions.Any(instruction => instruction.Operand is MethodReference member &&
            member.FullName == isModuleActive.FullName))
            throw new InvalidDataException("The selected assembly already guards governor automation.");

        // Existing save settings and player-directed orders are preserved.
        // Responsibility is assigned at execution time when the companion mod is loaded.
        var processor = run.Body.GetILProcessor();
        var start = run.Body.Instructions[0];
        var delegateGarrison = Instruction.Create(OpCodes.Ldstr, "ImprovedGarrisons");
        var disabled = Instruction.Create(OpCodes.Ldc_I4_0);
        var guard = new[]
        {
            Instruction.Create(OpCodes.Ldstr, "GovernorsHandleIssues"),
            Instruction.Create(OpCodes.Call, isModuleActive),
            Instruction.Create(OpCodes.Brfalse, delegateGarrison),
            Instruction.Create(OpCodes.Ldarg_2),
            Instruction.Create(OpCodes.Ldc_I4_1),
            Instruction.Create(OpCodes.Beq, disabled),
            Instruction.Create(OpCodes.Ldarg_2),
            Instruction.Create(OpCodes.Ldc_I4_4),
            Instruction.Create(OpCodes.Beq, disabled),
            Instruction.Create(OpCodes.Ldarg_2),
            Instruction.Create(OpCodes.Ldc_I4_5),
            Instruction.Create(OpCodes.Beq, disabled),
            delegateGarrison,
            Instruction.Create(OpCodes.Call, isModuleActive),
            Instruction.Create(OpCodes.Brfalse, start),
            Instruction.Create(OpCodes.Ldarg_2),
            Instruction.Create(OpCodes.Ldc_I4_2),
            Instruction.Create(OpCodes.Beq, disabled),
            Instruction.Create(OpCodes.Ldarg_2),
            Instruction.Create(OpCodes.Ldc_I4_3),
            Instruction.Create(OpCodes.Bne_Un, start),
            disabled,
            Instruction.Create(OpCodes.Ret),
        };
        foreach (var instruction in guard)
            processor.InsertBefore(start, instruction);

        mod.Write(destination);
        Console.WriteLine("MPI: five autonomous governor actions deferred to Governors Handle Issues and Improved Garrisons.");
    }

    private static string FirstAction(Instruction target, string[] actions)
    {
        for (var instruction = target; instruction != null && instruction.OpCode != OpCodes.Ret; instruction = instruction.Next)
            if (instruction.Operand is MethodReference method && actions.Contains(method.Name))
                return method.Name;
        return null;
    }
}
