using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Text.Json;
using Mono.Cecil;
using Mono.Cecil.Cil;

static partial class Program
{
    private static void ConfigureBannerSlide(ReaderParameters readers, string source, string config, string output)
    {
        using var mod = AssemblyDefinition.ReadAssembly(source, readers);
        if (mod.Name.Name != "BannerSlide" || mod.Name.Version != new Version(1, 0, 0, 0))
            throw new InvalidDataException("Unexpected BannerSlide assembly.");

        using var json = JsonDocument.Parse(File.ReadAllText(config));
        var settings = json.RootElement.GetProperty("banner_slide");
        var settingsConstructor = mod.MainModule.GetType("BannerSlide.Settings.BannerSlideSettings")
            .Methods.Single(method => method.IsConstructor && !method.IsStatic && !method.HasParameters);
        var resolverConstructor = mod.MainModule.GetType("BannerSlide.Core.ArchetypeResolver")
            .Methods.Single(method => method.IsConstructor && method.IsStatic);
        var shared = FindWeightBuffer(settingsConstructor, "_cachedWeights");
        if (shared != FindWeightBuffer(resolverConstructor, "DefaultWeights"))
            throw new InvalidDataException("Expected a shared BannerSlide weight buffer.");
        SetWeightBuffer(shared, settings.GetProperty("default_weights"));
        SetWeightBuffer(FindWeightBuffer(resolverConstructor, "MartialWeights"), settings.GetProperty("martial_weights"));
        SetWeightBuffer(FindWeightBuffer(resolverConstructor, "NobleCourtWeights"), settings.GetProperty("noble_weights"));
        SetPhysicsDefault(settingsConstructor, "EnableSoftBodyPhysics", settings.GetProperty("soft_body_physics").GetBoolean());
        SetPhysicsDefault(settingsConstructor, "EnablePhysicsInMenusAndFaceGen", settings.GetProperty("physics_in_menus").GetBoolean());

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
        mod.Write(output);
        Console.WriteLine("BannerSlide: configured three NPC weight distributions and two physics defaults.");
    }

    private static Instruction FindFieldStore(MethodDefinition method, string name, OpCode opcode) =>
        method.Body.Instructions.Single(instruction => instruction.OpCode == opcode &&
            instruction.Operand is FieldReference field && field.Name == name);

    private static FieldDefinition FindWeightBuffer(MethodDefinition method, string name)
    {
        var store = FindFieldStore(method, name, method.IsStatic ? OpCodes.Stsfld : OpCodes.Stfld);
        var call = store.Previous;
        var token = call.Previous;
        if (call.OpCode != OpCodes.Call || call.Operand is not MethodReference helper ||
            helper.DeclaringType.FullName != "System.Runtime.CompilerServices.RuntimeHelpers" ||
            helper.Name != "InitializeArray" || token.OpCode != OpCodes.Ldtoken ||
            token.Operand is not FieldDefinition field || field.InitialValue.Length != 6 * sizeof(int))
            throw new InvalidDataException($"Unsupported BannerSlide initializer layout for {name}.");
        return field;
    }

    private static void SetWeightBuffer(FieldDefinition field, JsonElement config)
    {
        int[] values = config.EnumerateArray().Select(value => value.GetInt32()).ToArray();
        if (values.Length != 6 || values.Any(value => value < 0 || value > 100) || values.Sum() != 100)
            throw new InvalidDataException("Expected six nonnegative BannerSlide weights summing to 100.");

        var buffer = new byte[values.Length * sizeof(int)];
        for (int index = 0; index < values.Length; index++)
            BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(index * sizeof(int), sizeof(int)), values[index]);
        field.InitialValue = buffer;
    }

    private static void SetPhysicsDefault(MethodDefinition constructor, string property, bool enabled)
    {
        var value = FindFieldStore(constructor, $"<{property}>k__BackingField", OpCodes.Stfld).Previous;
        if (value.OpCode != OpCodes.Ldc_I4_0 && value.OpCode != OpCodes.Ldc_I4_1)
            throw new InvalidDataException($"Unsupported BannerSlide assignment for {property}.");
        value.OpCode = enabled ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0;
    }
}
