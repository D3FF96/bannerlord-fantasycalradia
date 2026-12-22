using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

internal static class TyalDistrict
{
    private const string Town = "town_S5";
    private const string Soveyno = "village_WSE_V08_town_S5";
    private const string Culture = "sturgia";
    private const int ResidentPercent = 35;
    private const int RecruitPercent = 30;

    internal static string VolunteerId(string settlementId, string cultureId, uint notableSeed)
    {
        if (cultureId != Culture || notableSeed % 100 >= RecruitPercent)
            return null;
        if (settlementId == Soveyno)
            return "fc_tyal_house_pledge";
        if (settlementId != Town)
            return null;
        return (notableSeed / 100 & 1) == 0 ? "fc_tyal_forge_hand" : "fc_tyal_forge_runner";
    }

    internal static CharacterObject SelectResident(Settlement settlement, CharacterObject original, bool village, bool female)
    {
        if (village || settlement?.StringId != Town || settlement.Culture?.StringId != Culture ||
            MBRandom.RandomInt(100) >= ResidentPercent)
            return original;

        return District.FindTroop(female ? "fc_tyal_artisan_female" : "fc_tyal_smith") ?? original;
    }
}
