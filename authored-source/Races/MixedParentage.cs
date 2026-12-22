using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal static class MixedParentage
{
    private static readonly MethodInfo SilentAssert = AccessTools.Method(typeof(TaleWorlds.Library.Debug),
        nameof(TaleWorlds.Library.Debug.SilentAssert), new[] { typeof(bool), typeof(string), typeof(bool), typeof(string), typeof(string), typeof(int) });

    [HarmonyPatch(typeof(HeroCreator), nameof(HeroCreator.DeliverOffSpring))]
    internal static class Delivery
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> source)
        {
            var instructions = source.ToList();
            int assertion = instructions.FindIndex(instruction => instruction.Calls(SilentAssert));
            if (assertion < 2 || !instructions[assertion - 1].LoadsConstant(272) ||
                !instructions[assertion - 2].LoadsConstant(nameof(HeroCreator.DeliverOffSpring)) ||
                instructions.Count(instruction => instruction.Calls(SilentAssert)) != 1)
                throw new InvalidOperationException("Bannerlord delivery assertion has moved. Review mixed-race births for this version.");

            var mother = new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instructions[assertion]).MoveBlocksFrom(instructions[assertion]);
            instructions.Insert(assertion, mother);
            instructions.Insert(assertion + 1, new CodeInstruction(OpCodes.Ldarg_1));
            instructions[assertion + 2].operand = AccessTools.Method(typeof(MixedParentage), nameof(ValidateParents));
            return instructions;
        }
    }

    [HarmonyPatch(typeof(DefaultHeroCreationModel), nameof(DefaultHeroCreationModel.GetStaticBodyProperties))]
    internal static class NewbornBody
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> source)
        {
            var instructions = source.ToList();
            var calls = instructions.Where(instruction => instruction.operand is MethodInfo method &&
                method.DeclaringType == typeof(BodyProperties) && method.Name == nameof(BodyProperties.GetRandomBodyProperties)).ToArray();
            if (calls.Length != 2 || calls.Any(call => ((MethodInfo)call.operand).GetParameters().Length != 10))
                throw new InvalidOperationException("Bannerlord face generation has changed. Review mixed-race births for this version.");

            var nativeParents = calls[0];
            instructions.Insert(instructions.IndexOf(nativeParents),
                new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(nativeParents).MoveBlocksFrom(nativeParents));
            nativeParents.operand = AccessTools.Method(typeof(MixedParentage), nameof(GenerateNewbornBody));
            return instructions;
        }
    }

    private static bool IsMixed(int motherRace, int fatherRace) => motherRace >= 0 && fatherRace >= 0 && motherRace != fatherRace;

    private static void ValidateParents(bool sameRace, string message, bool getDump, string file, string method, int line,
        Hero mother, Hero father)
    {
        if (!sameRace && IsMixed(mother.CharacterObject.Race, father.CharacterObject.Race))
            return;
        TaleWorlds.Library.Debug.SilentAssert(sameRace, message, getDump, file, method, line);
    }

    internal static int MatchingParent(int childRace, bool female, int motherRace, int fatherRace)
    {
        if (childRace == motherRace && (female || childRace != fatherRace))
            return 0;
        return childRace == fatherRace ? 1 : -1;
    }

    private static BodyProperties GenerateNewbornBody(int nativeRace, bool female, BodyProperties motherBody,
        BodyProperties fatherBody, int cover, int seed, string hair, string beard, string tattoos, float variation, Hero child)
    {
        int motherRace = child.Mother.CharacterObject.Race;
        int fatherRace = child.Father.CharacterObject.Race;
        if (!IsMixed(motherRace, fatherRace))
            return BodyProperties.GetRandomBodyProperties(nativeRace, female, motherBody, fatherBody, cover, seed, hair, beard, tattoos, variation);

        var character = child.CharacterObject;
        int race = character.Race;
        int parent = MatchingParent(race, female, motherRace, fatherRace);
        var minimum = parent == 0 ? motherBody : parent == 1 ? fatherBody : character.GetBodyPropertiesMin(returnBaseValue: true);
        var maximum = parent >= 0 ? minimum : character.GetBodyPropertiesMax(returnBaseValue: true);
        var range = character.BodyPropertyRange;
        return BodyProperties.GetRandomBodyProperties(race, female, minimum, maximum, cover, seed,
            range.HairTags, range.BeardTags, range.TattooTags, variation);
    }
}
