using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static partial class Program
{
    private static void RedirectChampionsLog(ReaderParameters readers, string source, string destination)
    {
        using var assembly = AssemblyDefinition.ReadAssembly(source, readers);
        var module = assembly.MainModule;
        var logger = module.GetType("ChampionsRelics.ModLogger");
        if (assembly.Name.Name != "ChampionsRelics" || logger == null)
            throw new InvalidDataException("Expected the Champion's Relics logger.");

        var constructor = logger.Methods.Single(method => method.Name == ".cctor");
        var initialize = logger.Methods.Single(method => method.Name == "Initialize");
        var originalPath = constructor.Body.Instructions.Single(instruction =>
            instruction.Operand is MethodReference method && method.DeclaringType.FullName == "TaleWorlds.Library.BasePath" &&
            method.Name == "get_Name");
        var directoryName = originalPath.Next;
        var logExists = initialize.Body.Instructions.Single(instruction =>
            instruction.Operand is MethodReference method && method.DeclaringType.FullName == "System.IO.File" &&
            method.Name == "Exists");

        if (!Equals(directoryName.Operand, "Modules") || !Equals(directoryName.Next.Operand, "ChampionsRelics") ||
            !Equals(directoryName.Next.Next.Operand, "ChampionsRelics_Log.txt") ||
            directoryName.Next.Next.Next.Operand is not MethodReference combine || combine.Name != "Combine" ||
            combine.DeclaringType.FullName != "System.IO.Path" || combine.Parameters.Count != 4 ||
            logExists.Previous.OpCode != OpCodes.Ldsfld || logExists.Previous.Operand is not FieldReference field || field.Name != "LogPath")
            throw new InvalidDataException("Unexpected Champion's Relics log path layout.");

        var environment = new TypeReference("System", "Environment", module, module.TypeSystem.CoreLibrary);
        var specialFolder = new TypeReference("", "SpecialFolder", module, environment.Scope) { DeclaringType = environment, IsValueType = true };
        var folderPath = new MethodReference("GetFolderPath", module.TypeSystem.String, environment);
        folderPath.Parameters.Add(new ParameterDefinition(specialFolder));
        var pathIl = constructor.Body.GetILProcessor();
        originalPath.OpCode = OpCodes.Ldc_I4;
        originalPath.Operand = (int)Environment.SpecialFolder.LocalApplicationData;
        pathIl.InsertAfter(originalPath, pathIl.Create(OpCodes.Call, folderPath));
        directoryName.Operand = "Mount and Blade II Bannerlord";

        var directory = new TypeReference("System.IO", "Directory", module, combine.DeclaringType.Scope);
        var directoryInfo = new TypeReference("System.IO", "DirectoryInfo", module, directory.Scope);
        var getDirectory = new MethodReference("GetDirectoryName", module.TypeSystem.String, combine.DeclaringType);
        getDirectory.Parameters.Add(new ParameterDefinition(module.TypeSystem.String));
        var createDirectory = new MethodReference("CreateDirectory", directoryInfo, directory);
        createDirectory.Parameters.Add(new ParameterDefinition(module.TypeSystem.String));

        // Leave the original path on the stack for File.Exists and create its parent inside the existing try block.
        var initIl = initialize.Body.GetILProcessor();
        foreach (var instruction in new[]
                 {
                     initIl.Create(OpCodes.Dup), initIl.Create(OpCodes.Call, getDirectory),
                     initIl.Create(OpCodes.Call, createDirectory), initIl.Create(OpCodes.Pop),
                 })
            initIl.InsertBefore(logExists, instruction);
        initialize.Body.MaxStackSize = Math.Max(initialize.Body.MaxStackSize, 2);

        assembly.Write(destination);
        Console.WriteLine("Champion's Relics now writes its session log under LocalApplicationData.");
    }
}
