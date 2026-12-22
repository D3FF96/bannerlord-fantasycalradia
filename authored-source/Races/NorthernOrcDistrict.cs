using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal static class NorthernOrcDistrict
{
    private const string Hafsvar = "town_WSE_V010_R08";
    private const string Lodby = "village_WSE_V010_R08_1";
    private const string Asholm = "village_WSE_V010_R08_3";

    internal static int ResidentPercent(string settlement, string culture, bool village)
    {
        if (culture != "nord")
            return 0;
        if (village)
            return settlement == Lodby || settlement == Asholm ? 60 : 0;
        return settlement == Hafsvar ? 45 : 0;
    }

    internal static string VolunteerId(string settlement, string culture, uint seed)
    {
        if (seed % 100 >= 35 || (ResidentPercent(settlement, culture, false) == 0 && ResidentPercent(settlement, culture, true) == 0))
            return null;
        if (settlement == Asholm && seed % 100 < 12)
            return "fc_hafsvar_house_pledge";
        return (seed / 100 & 1) == 0 ? "fc_hafsvar_deckhand" : "fc_hafsvar_shore_runner";
    }

    internal static CharacterObject SelectResident(Settlement settlement, CharacterObject original, bool village, bool female)
    {
        int chance = ResidentPercent(settlement?.StringId, settlement?.Culture?.StringId, village);
        if (chance == 0 || MBRandom.RandomInt(100) >= chance)
            return original;
        string role = village ? "fc_hafsvar_shore_worker" : "fc_hafsvar_dock_worker";
        return District.FindTroop(female ? role + "_female" : role) ?? original;
    }
}
