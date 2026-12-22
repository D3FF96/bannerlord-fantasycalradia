using System;
using System.IO;
using Mono.Cecil;

static partial class Program
{
    private static void AdaptHotButterScenes(ReaderParameters readers, string bin, string source, string destination)
    {
        _ = bin;
        using var hotButter = AssemblyDefinition.ReadAssembly(source, readers);
        if (hotButter.Name.Name != "HotButter" || hotButter.Name.Version != new Version(1, 0, 0, 0))
            throw new InvalidDataException("Unexpected Hot Butter assembly.");

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        hotButter.Write(destination);
        Console.WriteLine("Hot Butter: scene notifications stay enabled. Missing facegen actions are supplied in Native action sets.");
    }
}
