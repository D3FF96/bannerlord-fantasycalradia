using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;

namespace FantasyCalradia.Battania;

internal static class RaceContactTemplates
{
    internal static readonly Dictionary<string, (string Male, string Female)> RaceTemplates = new Dictionary<string, (string, string)>
    {
        ["elf"] = ("fc_battania_elf_resident", "fc_battania_elf_resident_female"),
        ["high_elf"] = ("fc_district_ivory_notable_merchant_m", "fc_district_ivory_notable_merchant_f"),
        ["dark_elf"] = ("fc_district_nightcourt_notable_merchant_m", "fc_district_nightcourt_notable_merchant_f"),
        ["dwarf"] = ("fc_district_forge_notable_merchant_m", "fc_district_forge_notable_merchant_f"),
        ["orc"] = ("fc_district_legion_notable_merchant_m", "fc_district_legion_notable_merchant_f"),
        ["northern_orc"] = ("fc_district_frost_notable_merchant_m", "fc_district_frost_notable_merchant_f"),
        ["goblin"] = ("fc_district_steppe_notable_merchant_m", "fc_district_steppe_notable_merchant_f"),
        ["beastman"] = ("fc_askar_drylands_resident", "fc_askar_drylands_resident_female"),
        ["lizard"] = ("fc_district_shoal_notable_merchant_m", "fc_district_shoal_notable_merchant_f"),
        ["amber_demon"] = ("fc_district_amberroad_notable_merchant_m", "fc_district_amberroad_notable_merchant_f"),
    };

    internal static CharacterObject TemplateForRace(string race, bool female)
    {
        string code = race.StartsWith("fc_", StringComparison.Ordinal) ? race.Substring(3) : race;
        if (!RaceTemplates.TryGetValue(code, out var templates))
            return null;
        return District.FindTroop(female ? templates.Female : templates.Male);
    }

}
