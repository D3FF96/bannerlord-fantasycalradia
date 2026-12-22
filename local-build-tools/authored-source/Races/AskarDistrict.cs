using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal static class AskarDistrict
{
    private const string Town = "town_A7";
    private const string BaitHatif = "village_A7_2";
    private const string Mabwaz = "village_A7_3";

    private static bool IsDistrictVillage(string settlementId) => settlementId == BaitHatif || settlementId == Mabwaz;

    internal static int ResidentPercent(string settlementId, string cultureId, bool village)
    {
        if (cultureId != "aserai")
            return 0;
        if (village)
            return IsDistrictVillage(settlementId) ? 55 : 0;
        return settlementId == Town ? 40 : 0;
    }

    internal static string VolunteerId(string settlementId, string cultureId, uint notableSeed)
    {
        if (cultureId != "aserai" || (settlementId != Town && !IsDistrictVillage(settlementId)) || notableSeed % 100 >= 35)
            return null;

        if (settlementId == BaitHatif && notableSeed % 100 < 10)
            return "fc_askar_house_pledge";
        return (notableSeed / 100 & 1) == 0 ? "fc_askar_pathwatch_recruit" : "fc_askar_pathwatch_recruit_female";
    }

    internal static CharacterObject SelectResident(Settlement settlement, CharacterObject original, bool village, bool female)
    {
        int percent = ResidentPercent(settlement?.StringId, settlement?.Culture?.StringId, village);
        if (percent == 0 || MBRandom.RandomInt(100) >= percent)
            return original;
        string id = village ? "fc_askar_drylands_villager" : "fc_askar_drylands_resident";
        return District.FindTroop(female ? id + "_female" : id) ?? original;
    }
}
