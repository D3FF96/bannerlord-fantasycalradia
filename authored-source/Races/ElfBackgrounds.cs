using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

[HarmonyPatch]
internal static class ElfBackgrounds
{
    private const string Resource = "FantasyCalradia.Battania.ElfBackgrounds.xml";
    private const string Prefix = "fc_battania_background_";
    private static XElement _branch;

    internal static void Install(Harmony harmony)
    {
        using (var stream = typeof(ElfBackgrounds).Assembly.GetManifestResourceStream(Resource))
        {
            if (stream == null)
                return;
            _branch = XElement.Load(stream);
        }
        harmony.CreateClassProcessor(typeof(ElfBackgrounds)).Patch();
    }

    private static bool IsForestElf(CharacterCreationManager manager)
    {
        if (manager.CharacterCreationContent.SelectedCulture?.StringId != (string)_branch.Attribute("culture"))
            return false;

        int elf = FaceGen.GetRaceOrDefault((string)_branch.Attribute("race"));
        int human = FaceGen.GetRaceOrDefault("human");
        return elf >= 0 && elf != human && CharacterObject.PlayerCharacter?.Race == elf;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CharacterCreationManager), nameof(CharacterCreationManager.StartNarrativeStage))]
    private static void PrepareBranch(CharacterCreationManager __instance)
    {
        bool forestElf = IsForestElf(__instance);
        bool resetSelections = false;
        foreach (XElement stage in _branch.Elements("Stage"))
        {
            var menu = __instance.GetNarrativeMenuWithId((string)stage.Attribute("id"));
            if (menu == null)
                continue;

            if (forestElf)
                AddBranchOptions(menu, stage, __instance.CharacterCreationContent);

            bool hasElfOptions = menu.CharacterCreationMenuOptions.Any(IsElfOption);
            if (hasElfOptions && __instance.SelectedOptions.TryGetValue(menu, out var selected) &&
                IsElfOption(selected) != forestElf)
                resetSelections = true;
        }

        if (resetSelections)
        {
            __instance.ResetMenuOptions();
            __instance.CharacterCreationContent.SelectedTitleType = __instance.CharacterCreationContent.DefaultSelectedTitleType;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(CharacterCreationManager), nameof(CharacterCreationManager.GetSuitableNarrativeMenuOptions))]
    private static void ChooseBranch(CharacterCreationManager __instance, ref IEnumerable<NarrativeMenuOption> __result)
    {
        if (!IsForestElf(__instance) || !__instance.CurrentMenu.CharacterCreationMenuOptions.Any(IsElfOption))
            return;

        var options = __result.ToArray();
        var forestOptions = options.Where(IsElfOption).ToArray();
        __result = forestOptions.Length == 0 ? options : forestOptions;
    }

    private static bool IsElfOption(NarrativeMenuOption option) => option.StringId.StartsWith(Prefix, StringComparison.Ordinal);

    private static void AddBranchOptions(NarrativeMenu menu, XElement stage, CharacterCreationContent content)
    {
        if (menu.CharacterCreationMenuOptions.Any(IsElfOption))
            return;

        // Install the entire stage together so an unsupported menu keeps its normal options.
        var choices = new List<NarrativeMenuOption>();
        foreach (XElement entry in stage.Elements("Choice"))
        {
            string donorId = (string)entry.Attribute("preview");
            var donor = menu.CharacterCreationMenuOptions.FirstOrDefault(option => option.StringId == donorId);
            var skills = entry.Elements("Skill").Select(skill => MBObjectManager.Instance.GetObject<SkillObject>(skill.Value)).ToArray();
            var attribute = MBObjectManager.Instance.GetObject<CharacterAttribute>((string)entry.Attribute("attribute"));
            if (donor == null || skills.Length != 2 || skills.Any(skill => skill == null) || attribute == null)
            {
                Debug.Print($"[Fantasy Calradia] Skipping elf backgrounds for {menu.StringId}: missing template or skill ({donorId}).");
                return;
            }

            choices.Add(CreateOption(entry, donor, content, skills, attribute, (int)stage.Attribute("renown")));
        }

        foreach (NarrativeMenuOption choice in choices)
            menu.AddNarrativeMenuOption(choice);
    }

    private static NarrativeMenuOption CreateOption(XElement entry, NarrativeMenuOption donor,
        CharacterCreationContent content, SkillObject[] skills, CharacterAttribute attribute, int renown)
    {
        return new NarrativeMenuOption((string)entry.Attribute("id"), new TextObject(entry.Element("Name").Value),
            new TextObject(entry.Element("Description").Value), args =>
            {
                args.SetAffectedSkills(skills);
                args.SetFocusToSkills(content.FocusToAdd);
                args.SetLevelToSkills(content.SkillLevelToAdd);
                args.SetLevelToAttribute(attribute, content.AttributeLevelToAdd);
                args.SetRenownToAdd(renown);
            }, IsForestElf, donor.OnSelect, donor.OnConsequence);
    }
}
