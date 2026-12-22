using HarmonyLib;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem.Party;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(MobilePartyVisual), "AddMobileIconComponents")]
internal static class PartyMapIcon
{
    private static bool Prefix(PartyBase __0) => !HasStaleRosterTotal(__0);

    internal static bool HasStaleRosterTotal(PartyBase party)
    {
        var roster = party?.MemberRoster;

        // The native renderer tries slot zero when the cached total is positive.
        // An empty roster may still report that total while the party is being updated.
        return roster != null && roster.Count == 0 && roster.TotalManCount > 0 &&
               party.LeaderHero == null;
    }
}
