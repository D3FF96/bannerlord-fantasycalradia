using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TaleWorlds.CampaignSystem.Party;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(PlayerIsAtSeaTag), nameof(PlayerIsAtSeaTag.IsApplicableTo))]
internal static class SeaConversationGuard
{
    private static bool Prefix(CharacterObject __0, ref bool __result)
    {
        Hero player = Campaign.Current == null ? null : Hero.MainHero;
        Hero speaker = __0?.HeroObject;
        MobileParty playerParty = ConversationParty(player);
        __result = playerParty?.IsCurrentlyAtSea == true && speaker != null &&
            ConversationParty(speaker) != playerParty;
        return false;
    }

    private static MobileParty ConversationParty(Hero hero) => hero == null ? null : hero.IsPrisoner
        ? hero.PartyBelongedToAsPrisoner?.MobileParty
        : hero.PartyBelongedTo;
}
