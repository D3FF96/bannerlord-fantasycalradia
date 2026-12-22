using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

static partial class Program
{
    private static void AdaptHomesteadCulture(ReaderParameters readers, string bin, string source, string destination)
    {
        const string settlement = "TaleWorlds.CampaignSystem.Settlements.Settlement";
        const string culture = "TaleWorlds.CampaignSystem.CultureObject";
        using var mod = AssemblyDefinition.ReadAssembly(source, readers);
        if (mod.Name.Name != "HomesteadsReloaded")
            throw new InvalidDataException("Expected the Homesteads Reloaded assembly.");
        using var campaign = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.CampaignSystem.dll"), readers);
        var cultureField = campaign.GetType(settlement).Fields.Single(field =>
            field.IsPublic && field.Name == "Culture" && field.FieldType.FullName == culture);
        var chosenCulture = mod.MainModule.ImportReference(cultureField);
        var populate = mod.MainModule.GetType("Homesteads.Models.HomesteadSettlementBuilder").Methods.Single(method =>
            method.IsStatic && method.Name == "PopulateVillageLandowners" && method.Parameters.Count == 1 &&
            method.Parameters[0].ParameterType.FullName == settlement);

        var store = populate.Body.Instructions.Single(instruction => instruction.OpCode == OpCodes.Stfld &&
            instruction.Operand is FieldReference field && field.Name == "playerCulture" &&
            field.FieldType.FullName == culture);
        if (populate.Body.Instructions.Any(instruction => instruction.Operand is FieldReference member &&
            member.FullName == chosenCulture.FullName))
            throw new InvalidDataException("Homestead landowners already check the settlement culture.");

        // The stack already holds the closure and the player's culture. Keep
        // the original fallback when a settlement has no culture yet.
        populate.Body.SimplifyMacros();
        var local = new VariableDefinition(chosenCulture.FieldType);
        populate.Body.Variables.Add(local);
        var selectCulture = Instruction.Create(OpCodes.Ldarg_0);
        var preferSettlement = Instruction.Create(OpCodes.Stloc, local);
        var processor = populate.Body.GetILProcessor();
        foreach (var instruction in populate.Body.Instructions.Where(instruction => instruction.Operand == store))
            instruction.Operand = selectCulture;
        foreach (var instruction in new[]
        {
            selectCulture,
            Instruction.Create(OpCodes.Ldfld, chosenCulture),
            Instruction.Create(OpCodes.Dup),
            Instruction.Create(OpCodes.Brtrue, preferSettlement),
            Instruction.Create(OpCodes.Pop),
            Instruction.Create(OpCodes.Br, store),
            preferSettlement,
            Instruction.Create(OpCodes.Pop),
            Instruction.Create(OpCodes.Ldloc, local),
        })
            processor.InsertBefore(store, instruction);
        populate.Body.OptimizeMacros();

        mod.Write(destination);
        Console.WriteLine("Homesteads: new village landowners use the settlement's chosen culture.");
    }
}
