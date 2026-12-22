using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(ConversationManager), nameof(ConversationManager.OpenMapConversation))]
internal static class MapConversationGuard
{
    private const string MeetingMenu = "encounter_meeting";
    private static PlayerEncounter _invalidEncounter;

    private static bool Prefix(ConversationCharacterData __0, ConversationCharacterData __1)
    {
        if (__0.Character != null && __1.Character != null)
            return true;

        Campaign campaign = Campaign.Current;
        if (campaign == null)
            return false;

        string partyId = __1.Party?.MobileParty?.StringId ?? __1.Party?.Settlement?.StringId ?? "(none)";
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Map conversation skipped for party " + partyId +
            (__1.Character == null ? ": missing speaker." : ": missing player character."));
        if (campaign.CurrentConversationContext == ConversationContext.PartyEncounter &&
            campaign.CurrentMenuContext?.GameMenu?.StringId == MeetingMenu)
            _invalidEncounter = PlayerEncounter.Current;
        return false;
    }

    internal static void CloseInvalidEncounter()
    {
        if (_invalidEncounter == null)
            return;

        Campaign campaign = Campaign.Current;
        if (campaign == null || !ReferenceEquals(PlayerEncounter.Current, _invalidEncounter) ||
            campaign.ConversationManager.IsConversationInProgress)
        {
            _invalidEncounter = null;
            return;
        }
        if (GameStateManager.Current?.ActiveState is not MapState || campaign.SaveHandler.IsSaving)
            return;

        _invalidEncounter = null;
        if (campaign.CurrentMenuContext?.GameMenu?.StringId != MeetingMenu)
            return;

        // A meeting can be opened from GameMenu.RunOnInit. Exit only after its initialization has returned.
        MobileParty.MainParty?.SetMoveModeHold();
        PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
        WarMagic.Show(new TextObject("{=fc_map_meeting_no_speaker}The party had no one available to speak. The encounter ended."));
    }
}
