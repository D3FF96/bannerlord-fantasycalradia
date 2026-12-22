using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

static partial class Program
{
    private static void PreserveFantasyMorphs(ReaderParameters readers, string bin, string source, string destination)
    {
        using var module = AssemblyDefinition.ReadAssembly(source, readers).MainModule;
        if (module.Assembly.Name.Name != "ICanFixHer")
            throw new InvalidDataException("Expected I Can Fix Her (Face).");

        var type = module.GetType("ICanFixHer.FaceBeautifier");
        var retouch = type.Methods.Single(method => method.Name == "BeautifyHero" && method.Parameters.Count == 4);
        if (type.Methods.Any(method => method.Name == "IsFantasyMorphProtected"))
        {
            module.Write(destination);
            return;
        }

        using var core = AssemblyDefinition.ReadAssembly(Path.Combine(bin, "TaleWorlds.Core.dll"), readers);
        var raceByName = core.MainModule.GetType("TaleWorlds.Core.FaceGen").Methods.Single(method =>
            method.Name == "GetRaceOrDefault" && method.Parameters.Count == 1 &&
            method.Parameters[0].ParameterType.MetadataType == MetadataType.String);
        var stringType = module.TypeSystem.String;
        var equality = new MethodReference("op_Equality", module.TypeSystem.Boolean, stringType);
        equality.Parameters.Add(new ParameterDefinition(stringType));
        equality.Parameters.Add(new ParameterDefinition(stringType));
        var isProtected = new MethodDefinition("IsFantasyMorphProtected", MethodAttributes.Private | MethodAttributes.Static,
            module.TypeSystem.Boolean);
        isProtected.Parameters.Add(new ParameterDefinition("isHuman", ParameterAttributes.None, module.TypeSystem.Boolean));
        isProtected.Parameters.Add(new ParameterDefinition("sliderId", ParameterAttributes.None, stringType));
        type.Methods.Add(isProtected);
        var filter = isProtected.Body.GetILProcessor();
        var allowed = Instruction.Create(OpCodes.Ldc_I4_0);
        filter.Emit(OpCodes.Ldarg_0);
        filter.Emit(OpCodes.Brtrue, allowed);
        foreach (string slider in new[]
        {
            "eye_inner_corner_height", "eye_outer_corner_height", "eyelid_up_position",
            "brow_middle_height", "brow_outer_height", "brow_inner_height"
        })
        {
            filter.Emit(OpCodes.Ldarg_1);
            filter.Emit(OpCodes.Ldstr, slider);
            filter.Emit(OpCodes.Call, equality);
            filter.Emit(OpCodes.Brtrue, allowed);
        }
        filter.Emit(OpCodes.Ldc_I4_1);
        filter.Emit(OpCodes.Ret);
        filter.Append(allowed);
        filter.Emit(OpCodes.Ret);

        retouch.Body.SimplifyMacros();
        var instructions = retouch.Body.Instructions.ToArray();
        var getters = instructions.Select(ins => ins.Operand).OfType<MethodReference>().ToArray();
        var character = getters.First(method => method.DeclaringType.FullName == "TaleWorlds.CampaignSystem.Hero" &&
                                               method.Name == "get_CharacterObject");
        var race = getters.Single(method => method.DeclaringType.FullName == "TaleWorlds.Core.BasicCharacterObject" &&
                                            method.Name == "get_Race");
        var apply = instructions.Single(ins => ins.Operand is MethodReference method && method.Name == "ApplyStarterRules");
        var excluded = instructions.Single(ins => ins.Operand is FieldReference field && field.Name == "ExcludedSliderIds");
        var contains = excluded.Next.Next;
        if (apply.Next.OpCode != OpCodes.Stloc || excluded.Next.OpCode != OpCodes.Ldloc ||
            contains.Operand is not MethodReference lookup || lookup.Name != "Contains")
            throw new InvalidDataException("I Can Fix Her's post-processing loop has changed.");

        var isHuman = new VariableDefinition(module.TypeSystem.Boolean);
        retouch.Body.Variables.Add(isHuman);
        var il = retouch.Body.GetILProcessor();
        var initialized = apply.Next.Next;
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Callvirt, character));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Brfalse, initialized));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Ldarg_0));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Callvirt, character));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Callvirt, race));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Ldstr, "human"));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Call, module.ImportReference(raceByName)));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Ceq));
        il.InsertBefore(initialized, Instruction.Create(OpCodes.Stloc, isHuman));

        // The donor already restores excluded sliders to their original values after applying corrections.
        // Apply the same restoration to protected non-human morphs, for both individual and bulk edits.
        var restoreTest = contains.Next;
        il.InsertBefore(restoreTest, Instruction.Create(OpCodes.Ldloc, isHuman));
        il.InsertBefore(restoreTest, Instruction.Create(OpCodes.Ldloc, (VariableDefinition)excluded.Next.Operand));
        il.InsertBefore(restoreTest, Instruction.Create(OpCodes.Call, isProtected));
        il.InsertBefore(restoreTest, Instruction.Create(OpCodes.Or));
        retouch.Body.OptimizeMacros();
        module.Write(destination);
    }
}
