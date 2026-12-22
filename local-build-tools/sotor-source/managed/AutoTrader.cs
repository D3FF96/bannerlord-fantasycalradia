using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static partial class Program
{
    private static void ProtectSpellbooks(ReaderParameters readers, string source, string destination)
    {
        const string spellbookPrefix = "sotor_book_";
        using var module = AssemblyDefinition.ReadAssembly(source, readers).MainModule;
        if (module.Assembly.Name.Name != "AutoTrader")
            throw new InvalidDataException("Expected AutoTrader Redux.");

        var connector = module.GetType("AutoTrader.AutoTraderLogicConnector");
        var locked = connector.Methods.Single(method => method.Name == "IsItemLocked" && !method.HasParameters);
        var roster = connector.Fields.Single(field => field.Name == "_currentItemRosterElement");
        var original = locked.Body.Instructions.ToArray();
        if (original.Any(instruction => Equals(instruction.Operand, spellbookPrefix)))
        {
            module.Write(destination);
            return;
        }

        var equipment = original.Select(i => i.Operand).OfType<MethodReference>()
            .Single(method => method.DeclaringType.FullName == roster.FieldType.FullName &&
                              method.Name == "get_EquipmentElement");
        var keyBuilder = original.Select(i => i.Operand).OfType<MethodReference>()
            .Single(method => method.Name == "GetElementKey");
        var keyMethod = keyBuilder.Resolve();
        var item = keyMethod.Body.Instructions.Select(i => i.Operand).OfType<MethodReference>()
            .First(method => method.Name == "get_Item" && method.DeclaringType.FullName == "TaleWorlds.Core.EquipmentElement");
        var stringId = keyMethod.Body.Instructions.Select(i => i.Operand).OfType<MethodReference>()
            .First(method => method.Name == "get_StringId" && method.DeclaringType.FullName == "TaleWorlds.ObjectSystem.MBObjectBase");
        var stringType = module.TypeSystem.String;
        var comparison = new TypeReference("System", "StringComparison", module, stringType.Scope, true);
        var startsWith = new MethodReference("StartsWith", module.TypeSystem.Boolean, stringType) { HasThis = true };
        startsWith.Parameters.Add(new ParameterDefinition(stringType));
        startsWith.Parameters.Add(new ParameterDefinition(comparison));

        var equipmentLocal = new VariableDefinition(equipment.ReturnType);
        var itemLocal = new VariableDefinition(item.ReturnType);
        locked.Body.Variables.Add(equipmentLocal);
        locked.Body.Variables.Add(itemLocal);
        var il = locked.Body.GetILProcessor();
        // AutoTrader already checks this method before every sale from the party or hold.
        // Test the actual item's ID so another item's modifier cannot masquerade as a spellbook.
        foreach (var instruction in new[]
        {
            Instruction.Create(OpCodes.Ldarg_0),
            Instruction.Create(OpCodes.Ldflda, roster),
            Instruction.Create(OpCodes.Call, equipment),
            Instruction.Create(OpCodes.Stloc, equipmentLocal),
            Instruction.Create(OpCodes.Ldloca, equipmentLocal),
            Instruction.Create(OpCodes.Call, item),
            Instruction.Create(OpCodes.Stloc, itemLocal),
            Instruction.Create(OpCodes.Ldloc, itemLocal),
            Instruction.Create(OpCodes.Brfalse, original[0]),
            Instruction.Create(OpCodes.Ldloc, itemLocal),
            Instruction.Create(OpCodes.Callvirt, stringId),
            Instruction.Create(OpCodes.Ldstr, spellbookPrefix),
            Instruction.Create(OpCodes.Ldc_I4, (int)StringComparison.Ordinal),
            Instruction.Create(OpCodes.Callvirt, startsWith),
            Instruction.Create(OpCodes.Brfalse, original[0]),
            Instruction.Create(OpCodes.Ldc_I4_1),
            Instruction.Create(OpCodes.Ret)
        })
            il.InsertBefore(original[0], instruction);

        module.Write(destination);
    }
}
