using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

static partial class Program
{
    private const string Tooltip = "TaleWorlds.Core.ViewModelCollection.Information.TooltipProperty";
    private const string Perk = "TaleWorlds.CampaignSystem.CharacterDevelopment.PerkObject";
    private const string Mission = "TaleWorlds.MountAndBlade.Mission";
    private const string CraftingPopup = "TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign.WeaponClassSelectionPopupVM";

    private static int Main(string[] args)
    {
        if (args.Length < 3 || args[1] is not ("audit" or "sotor" or "sotor-loot" or "female-roster" or "autotrader" or "face-retouch" or "mpi-governors" or "homestead-culture" or "bannerslide-defaults" or "hotbutter-scenes" or "soldier-healing" or "champions-log"))
            throw new ArgumentException("Use: <game path> audit <module DLLs...>, sotor-loot <compatible DLL> <rewards DLL> <output DLL>, bannerslide-defaults <original DLL> <appearance.json> <output DLL>, or <sotor|female-roster|autotrader|face-retouch|mpi-governors|homestead-culture|hotbutter-scenes|soldier-healing|champions-log> <original DLL> <output DLL>.");

        string game = Path.GetFullPath(args[0]);
        using var resolver = new DefaultAssemblyResolver();
        string bin = Path.Combine(game, "bin", "Win64_Shipping_Client");
        string modules = Path.Combine(game, "Modules");
        resolver.AddSearchDirectory(bin);
        // Resolve the collection's Harmony before any bundled copy supplied by a gameplay mod.
        resolver.AddSearchDirectory(Path.Combine(modules, "Bannerlord.Harmony", "bin", "Win64_Shipping_Client"));
        foreach (string folder in Directory.EnumerateDirectories(modules).OrderBy(path => path))
            resolver.AddSearchDirectory(Path.Combine(folder, "bin", "Win64_Shipping_Client"));

        var readers = new ReaderParameters { AssemblyResolver = resolver, InMemory = true };
        if (args[1] == "bannerslide-defaults")
        {
            if (args.Length != 5 || Path.GetFullPath(args[2]).Equals(Path.GetFullPath(args[4]), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Specify the BannerSlide DLL, appearance.json and a separate output DLL.");
            ConfigureBannerSlide(readers, args[2], args[3], args[4]);
            return 0;
        }
        if (args[1] == "sotor-loot")
        {
            if (args.Length != 5 || Path.GetFullPath(args[2]).Equals(Path.GetFullPath(args[4]), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Specify the compatible SOTOR DLL, the compiled rewards source and a separate output DLL.");
            AddSotorRelicLoot(readers, args[2], args[3], args[4]);
            return 0;
        }
        if (args[1] is "sotor" or "female-roster" or "autotrader" or "face-retouch" or "mpi-governors" or "homestead-culture" or "hotbutter-scenes" or "soldier-healing" or "champions-log")
        {
            if (args.Length != 4 || Path.GetFullPath(args[2]).Equals(Path.GetFullPath(args[3]), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Specify a separate candidate output DLL for validation.");
            if (args[1] == "female-roster")
                AdaptFemaleRosterRepair(readers, args[2], args[3]);
            else if (args[1] == "autotrader")
                ProtectSpellbooks(readers, args[2], args[3]);
            else if (args[1] == "face-retouch")
                PreserveFantasyMorphs(readers, bin, args[2], args[3]);
            else if (args[1] == "mpi-governors")
                AdaptMpiGovernors(readers, bin, args[2], args[3]);
            else if (args[1] == "homestead-culture")
                AdaptHomesteadCulture(readers, bin, args[2], args[3]);
            else if (args[1] == "hotbutter-scenes")
                AdaptHotButterScenes(readers, bin, args[2], args[3]);
            else if (args[1] == "soldier-healing")
                AdaptSoldierHealing(readers, bin, args[2], args[3]);
            else if (args[1] == "champions-log")
                RedirectChampionsLog(readers, args[2], args[3]);
            else
                AdaptSotor(readers, bin, args[2], args[3]);
            return 0;
        }
        int errors = 0;
        foreach (string path in args.Skip(2))
        {
            using var assembly = AssemblyDefinition.ReadAssembly(path, readers);
            errors += Audit(assembly.MainModule);
        }
        return errors == 0 ? 0 : 1;
    }

    private static int Audit(ModuleDefinition module)
    {
        var references = new HashSet<string>();
        var failures = new HashSet<string>();
        foreach (var method in module.GetAllTypes().SelectMany(type => type.Methods).Where(method => method.HasBody))
        foreach (var instruction in method.Body.Instructions)
        {
            if (instruction.Operand is not MemberReference member)
                continue;
            string scope = (member is TypeReference type ? type : member.DeclaringType)?.Scope?.Name;
            if (scope == null || !new[] { "TaleWorlds.", "SandBox", "StoryMode", "NavalDLC", "0Harmony" }
                .Any(prefix => scope.StartsWith(prefix, StringComparison.Ordinal)))
                continue;
            if (!references.Add(member.FullName))
                continue;

            try
            {
                if (member.Resolve() == null)
                    failures.Add($"{method.DeclaringType.Name}.{method.Name}: {member.FullName}");
            }
            catch (AssemblyResolutionException)
            {
                failures.Add($"{method.DeclaringType.Name}.{method.Name}: missing assembly {scope}");
            }
        }
        foreach (string issue in failures.OrderBy(text => text))
            Console.WriteLine(issue);
        Console.WriteLine($"{module.Name}: {references.Count} game and Harmony references, {failures.Count} unresolved");
        return failures.Count;
    }

    private static void AdaptFemaleRosterRepair(ReaderParameters readers, string source, string destination)
    {
        using var mod = AssemblyDefinition.ReadAssembly(source, readers);
        if (mod.Name.Name != "FemaleTroopsAndBandits" || mod.Name.Version != new Version(1, 0, 4, 0))
            throw new InvalidDataException("Expected Female Troops and Bandits 1.0.4.");

        var repair = mod.MainModule.GetType("FemaleTroopsAndBandits.FemaleTroopSaveRepair")
            .Methods.Single(method => method.Name == "RepairRoster");
        repair.Body.SimplifyMacros();
        var calls = repair.Body.Instructions.Where(instruction => instruction.OpCode == OpCodes.Callvirt &&
            instruction.Operand is MethodReference method &&
            method.DeclaringType.FullName == "TaleWorlds.CampaignSystem.Roster.TroopRoster" &&
            method.Name == "AddToCounts" && method.Parameters.Count == 7).ToArray();
        if (calls.Length != 2)
            throw new InvalidDataException("Expected one removal and one insertion in RepairRoster.");

        var removalXp = calls[0].Previous.Previous.Previous;
        var insertionXp = calls[1].Previous.Previous.Previous;
        if (removalXp.OpCode != OpCodes.Neg || removalXp.Previous.OpCode != OpCodes.Ldloc ||
            insertionXp.OpCode != OpCodes.Ldloc || removalXp.Previous.Operand != insertionXp.Operand ||
            calls[0].Previous.OpCode != OpCodes.Ldc_I4 || !Equals(calls[0].Previous.Operand, -1) ||
            calls[0].Previous.Previous.OpCode != OpCodes.Ldc_I4 || !Equals(calls[0].Previous.Previous.Operand, 1))
            throw new InvalidDataException("Unexpected experience arguments in RepairRoster.");

        // The entire old stack is removed. Recalculating its XP dereferences the unloaded upgrade tree.
        // The subsequent insertion still receives the saved XP when a valid replacement is available.
        removalXp.Previous.OpCode = OpCodes.Ldc_I4_0;
        removalXp.Previous.Operand = null;
        removalXp.OpCode = OpCodes.Nop;
        removalXp.Operand = null;
        repair.Body.OptimizeMacros();
        mod.Write(destination);
        Console.WriteLine("Disabled XP recalculation only for the removed stack in RepairRoster.");
    }

    private static void AdaptSotor(ReaderParameters readers, string bin, string source, string destination)
    {
        using var mod = AssemblyDefinition.ReadAssembly(source, readers);
        if (mod.Name.Name != "SOTOR")
            throw new InvalidDataException("The input must be the SOTOR release assembly.");

        using var view = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.Core.ViewModelCollection.dll"), readers);
        using var campaign = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.CampaignSystem.dll"), readers);
        using var campaignView = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.CampaignSystem.ViewModelCollection.dll"), readers);
        using var mission = ModuleDefinition.ReadModule(Path.Combine(bin, "TaleWorlds.MountAndBlade.dll"), readers);
        int tooltips = AdaptCalls(mod.MainModule, view.GetType(Tooltip), ".ctor", 5, 6);
        int perks = AdaptCalls(mod.MainModule, campaign.GetType(Perk), "Initialize", 14, 16);
        int summons = AdaptCalls(mod.MainModule, mission.GetType(Mission), "SpawnAgent", 2, 4);
        if (tooltips != 3 || perks == 0 || summons != 2)
            throw new InvalidDataException($"Unexpected SOTOR call sites: {tooltips} tooltips, {perks} perks, {summons} summons.");
        AdaptCraftingPopupHook(mod.MainModule, campaignView.GetType(CraftingPopup));
        Console.WriteLine($"Adapted {tooltips} tooltips, {perks} perk definitions, {summons} agent spawns and the crafting popup hook.");
        mod.Write(destination);
    }

    private static void AdaptCraftingPopupHook(ModuleDefinition mod, TypeDefinition popup)
    {
        var patch = mod.GetType("SOTOR.AbilitySystem.SotorHideCraftingTemplatesPatch");
        var attribute = patch.CustomAttributes.Single(item => item.AttributeType.FullName == "HarmonyLib.HarmonyPatch");
        var args = attribute.ConstructorArguments;
        var originalArguments = (CustomAttributeArgument[])args[2].Value;
        if (((TypeReference)args[0].Value).FullName != popup.FullName || originalArguments.Length != 4 ||
            ((TypeReference)originalArguments[0].Value).Name != "ICraftingCampaignBehavior")
            throw new InvalidDataException("Unexpected SOTOR crafting popup hook.");

        var prefix = patch.Methods.Single(method => method.Name == "Prefix");
        var target = popup.Methods.Single(method => method.IsConstructor && method.Parameters.Count == 4 &&
            method.Parameters[0].Name == prefix.Parameters[0].Name &&
            method.Parameters[0].ParameterType.FullName == prefix.Parameters[0].ParameterType.FullName);
        var elementType = ((ArrayType)args[2].Type).ElementType;
        args[2] = new CustomAttributeArgument(args[2].Type, target.Parameters.Select(parameter =>
            new CustomAttributeArgument(elementType, mod.ImportReference(parameter.ParameterType))).ToArray());
    }

    private static int AdaptCalls(ModuleDefinition mod, TypeDefinition owner, string member, int oldCount, int newCount)
    {
        int count = 0;
        foreach (var method in mod.GetAllTypes().SelectMany(type => type.Methods).Where(method => method.HasBody))
        {
            var calls = method.Body.Instructions.Where(i => i.Operand is MethodReference reference &&
                reference.DeclaringType.FullName == owner.FullName && reference.Name == member &&
                reference.Parameters.Count == oldCount).ToArray();
            if (calls.Length == 0)
                continue;

            method.Body.SimplifyMacros();
            var il = method.Body.GetILProcessor();
            foreach (var instruction in calls)
            {
                var old = (MethodReference)instruction.Operand;
                var newMethod = owner.Methods.Single(candidate => candidate.Name == old.Name &&
                    candidate.ReturnType.FullName == old.ReturnType.FullName && candidate.HasThis == old.HasThis &&
                    candidate.Parameters.Count == newCount &&
                    candidate.Parameters.Take(oldCount).Select(p => p.ParameterType.FullName)
                        .SequenceEqual(old.Parameters.Select(p => p.ParameterType.FullName)));
                var defaults = newMethod.Parameters.Skip(oldCount).Select(LoadDefault).ToArray();
                var newCall = Instruction.Create(instruction.OpCode, mod.ImportReference(newMethod));
                // Preserve branch and exception targets pointing at the original call instruction.
                instruction.OpCode = defaults[0].OpCode;
                instruction.Operand = defaults[0].Operand;
                Instruction previous = instruction;
                foreach (Instruction next in defaults.Skip(1).Append(newCall))
                {
                    il.InsertAfter(previous, next);
                    previous = next;
                }
                count++;
            }
            method.Body.OptimizeMacros();
        }
        return count;
    }

    private static Instruction LoadDefault(ParameterDefinition parameter)
    {
        if (!parameter.IsOptional || !parameter.HasConstant)
            throw new InvalidDataException($"The new API argument {parameter.Name} has no default value.");
        if (parameter.Constant == null && !parameter.ParameterType.IsValueType)
            return Instruction.Create(OpCodes.Ldnull);
        if (parameter.ParameterType.Resolve()?.IsEnum == true && parameter.Constant is int value)
            return Instruction.Create(OpCodes.Ldc_I4, value);
        throw new InvalidDataException($"Unsupported API default: {parameter.Name} = {parameter.Constant}");
    }
}
