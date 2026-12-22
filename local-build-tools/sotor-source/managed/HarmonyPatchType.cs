using System;
using System.Linq;
using Mono.Cecil;

static partial class Program
{
    private static ModuleDefinition ResolveHarmony(ModuleDefinition target, ReaderParameters readers) =>
        readers.AssemblyResolver.Resolve(target.AssemblyReferences.Single(reference => reference.Name == "0Harmony")).MainModule;

    private static TypeDefinition CreateHarmonyPatch(ModuleDefinition target, ModuleDefinition harmony, string ns,
        string name, MethodDefinition original)
    {
        bool overloaded = original.DeclaringType.Methods.Count(method => method.Name == original.Name) > 1;
        var signature = overloaded ? new[] { "System.Type", "System.String", "System.Type[]" }
            : new[] { "System.Type", "System.String" };
        var constructor = harmony.GetType("HarmonyLib.HarmonyPatch").Methods.Single(method => method.IsConstructor &&
            method.Parameters.Select(parameter => parameter.ParameterType.FullName).SequenceEqual(signature));
        var previous = target.GetType(ns + "." + name);
        if (previous != null)
            target.Types.Remove(previous);
        var patch = new TypeDefinition(ns, name, TypeAttributes.NotPublic | TypeAttributes.Abstract | TypeAttributes.Sealed,
            target.TypeSystem.Object);
        var attribute = new CustomAttribute(target.ImportReference(constructor));
        var systemType = target.ImportReference(constructor.Parameters[0].ParameterType);
        attribute.ConstructorArguments.Add(new CustomAttributeArgument(systemType, target.ImportReference(original.DeclaringType)));
        attribute.ConstructorArguments.Add(new CustomAttributeArgument(target.TypeSystem.String, original.Name));
        if (overloaded)
            attribute.ConstructorArguments.Add(new CustomAttributeArgument(new ArrayType(systemType), original.Parameters
                .Select(parameter => new CustomAttributeArgument(systemType, target.ImportReference(parameter.ParameterType))).ToArray()));
        patch.CustomAttributes.Add(attribute);
        target.Types.Add(patch);
        return patch;
    }
}
