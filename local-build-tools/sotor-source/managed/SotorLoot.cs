using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

static partial class Program
{
    private static void AddSotorRelicLoot(ReaderParameters readers, string source, string rewardsPath, string destination)
    {
        using var assembly = AssemblyDefinition.ReadAssembly(source, readers);
        using var rewards = ModuleDefinition.ReadModule(rewardsPath, readers);
        var module = assembly.MainModule;
        var loot = module.GetType("SOTOR.CampaignBehaviors.SotorMagicLootBehavior");
        var method = loot.Methods.Single(item => item.Name == "OnPlayerBattleEnded");
        var army = loot.Fields.Single(field => field.Name == "_initialEnemyArmy");
        var valueOwner = module.GetType("SOTOR.Items.SotorEnchantmentHelper");
        var value = valueOwner.Methods.Single(item => item.Name == "EnchantedValue");
        var markup = value.Body.Instructions.Single(ins => ins.OpCode == OpCodes.Ldc_R4 && (float)ins.Operand == 0.5f);
        if (assembly.Name.Name != "SOTOR" || loot.Methods.Any(item => item.Name == "AwardRelic") || Audit(module) != 0)
            throw new InvalidDataException("Expected the compatible SOTOR DLL without the relic changes.");

        method.Body.SimplifyMacros();
        var code = method.Body.Instructions;
        var shareStore = code.Single(ins => ins.Operand is MethodReference member &&
            member.Name == "GetPlayerBattleContributionRate").Next.Next.Next;
        var rosterStore = code.Single(ins => ins.Operand is MethodReference member &&
            member.Name == "get_ItemRoster" && member.DeclaringType.Name == "PartyBase").Next;
        if (shareStore.OpCode != OpCodes.Stloc || ((VariableDefinition)shareStore.Operand).VariableType.FullName != "System.Single" ||
            rosterStore.OpCode != OpCodes.Stloc || ((VariableDefinition)rosterStore.Operand).VariableType.Name != "ItemRoster")
            throw new InvalidDataException("Unexpected SOTOR damage share or loot roster store.");

        var rewardType = rewards.GetType("FantasyCalradia.RelicRewards");
        var selector = CopyRelicMethod(rewardType.Methods.Single(item => item.Name == "SelectTier"), loot);
        var award = CopyRelicMethod(rewardType.Methods.Single(item => item.Name == "AwardRelic"), loot, selector);
        var il = method.Body.GetILProcessor();
        var anchor = rosterStore;
        foreach (var instruction in new[] {
            Instruction.Create(OpCodes.Ldloc, (VariableDefinition)rosterStore.Operand),
            Instruction.Create(OpCodes.Ldarg_0),
            Instruction.Create(OpCodes.Ldfld, army),
            Instruction.Create(OpCodes.Ldloc, (VariableDefinition)shareStore.Operand),
            Instruction.Create(OpCodes.Call, award)
        })
        {
            il.InsertAfter(anchor, instruction);
            anchor = instruction;
        }
        method.Body.OptimizeMacros();
        markup.Operand = 0.25f;
        valueOwner.Fields.Single(field => field.Name == "ValuePerEnchant").Constant = 0.25f;
        if (Audit(module) != 0 || module.AssemblyReferences.Any(reference => reference.Name == "RelicRewards"))
            throw new InvalidDataException("The merged SOTOR DLL has unresolved references.");
        assembly.Write(destination);
    }

    private static MethodDefinition CopyRelicMethod(MethodDefinition source, TypeDefinition owner, MethodDefinition selector = null)
    {
        var module = owner.Module;
        var method = new MethodDefinition(source.Name, MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig,
            module.ImportReference(source.ReturnType));
        owner.Methods.Add(method);
        foreach (var parameter in source.Parameters)
            method.Parameters.Add(new ParameterDefinition(parameter.Name, parameter.Attributes, module.ImportReference(parameter.ParameterType)));
        foreach (var local in source.Body.Variables)
            method.Body.Variables.Add(new VariableDefinition(module.ImportReference(local.VariableType)));
        method.Body.InitLocals = source.Body.InitLocals;
        method.Body.MaxStackSize = source.Body.MaxStackSize;

        var instructions = new Dictionary<Instruction, Instruction>();
        foreach (var original in source.Body.Instructions)
        {
            var copy = Instruction.Create(OpCodes.Nop);
            copy.OpCode = original.OpCode;
            instructions.Add(original, copy);
            method.Body.Instructions.Add(copy);
        }
        foreach (var pair in instructions)
        {
            pair.Value.Operand = pair.Key.Operand switch
            {
                Instruction target => instructions[target],
                Instruction[] targets => targets.Select(target => instructions[target]).ToArray(),
                VariableDefinition variable => method.Body.Variables[variable.Index],
                ParameterDefinition parameter => method.Parameters[parameter.Index],
                TypeReference type => module.ImportReference(type),
                MethodReference call when call.DeclaringType.FullName == source.DeclaringType.FullName =>
                    selector != null && selector.Name == call.Name ? selector : throw new InvalidDataException(call.FullName),
                MethodReference call => module.ImportReference(call),
                _ => pair.Key.Operand
            };
        }
        foreach (var clause in source.Body.ExceptionHandlers)
        {
            if (clause.HandlerType != ExceptionHandlerType.Finally)
                throw new InvalidDataException("Unexpected handler in the relic reward source.");
            method.Body.ExceptionHandlers.Add(new ExceptionHandler(clause.HandlerType)
            {
                TryStart = instructions[clause.TryStart],
                TryEnd = instructions[clause.TryEnd],
                HandlerStart = instructions[clause.HandlerStart],
                HandlerEnd = instructions[clause.HandlerEnd]
            });
        }
        return method;
    }
}
