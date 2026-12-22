using System;
using HarmonyLib;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(GuardsCampaignBehavior), "AddGuardsFromGarrison")]
internal static class DistrictGuards
{
    internal sealed class GuardDetail
    {
        internal readonly CharacterObject Human;
        internal readonly CharacterObject LocalMan;
        internal readonly CharacterObject LocalWoman;
        internal readonly bool Independent;
        internal int Posts;

        internal GuardDetail(CharacterObject human, CharacterObject man, CharacterObject woman, bool independent)
        {
            Human = human;
            LocalMan = man;
            LocalWoman = woman;
            Independent = independent;
        }
    }

    [ThreadStatic]
    private static GuardDetail _detail;

    private static void Prefix(Settlement settlement, out GuardDetail __state)
    {
        __state = _detail;
        _detail = null;
        CharacterObject humanGuard = settlement?.Culture?.Guard;
        if (!Population.IsHuman(humanGuard))
            return;

        var homeland = HomelandPolitics.Independent(settlement);
        string area = homeland?.District ?? ExpandedDistricts.Find(settlement)?.Id;
        bool woodland = homeland != null ? homeland.District == "woodland" : settlement.Culture.StringId == "battania" &&
            (District.IsTown(settlement) || District.Castles.Contains(settlement.StringId));
        if (area == null && !woodland)
            return;

        string maleId = woodland ? "fc_battania_elf_gate_guard" : $"fc_district_{area}_watch_m";
        string femaleId = woodland ? "fc_battania_elf_gate_guard_female" : $"fc_district_{area}_watch_f";
        CharacterObject localMan = District.FindTroop(maleId);
        CharacterObject localWoman = District.FindTroop(femaleId);
        if (localMan == null || localWoman == null || localMan.Race != localWoman.Race ||
            Population.IsHuman(localMan))
            return;
        _detail = new GuardDetail(humanGuard, localMan, localWoman, homeland != null);
    }

    private static void Finalizer(GuardDetail __state) => _detail = __state;

    // Keep at least one human ahead of each local guard. Even a two-post scene is mixed.
    // In a full group of five, one local woman and one local man are on duty.
    internal static int CommunityPost(int post) =>
        post % 5 == 1 ? 1 : post % 5 == 4 ? 2 : 0;

    [HarmonyPatch(typeof(GuardsCampaignBehavior), "PrepareGuardAgentDataFromGarrison")]
    internal static class DisplayGuard
    {
        private static void Prefix(ref CharacterObject guardRosterElement)
        {
            var detail = _detail;
            if (detail == null)
                return;
            int post = detail.Posts++;
            int duty = detail.Independent ? (HomelandPolitics.IsCommunitySlot(post, independent: true) ? (post / 2 & 1) + 1 : 0)
                : CommunityPost(post);
            if (duty != 0)
                guardRosterElement = duty == 1 ? detail.LocalWoman : detail.LocalMan;
            else if (!Population.IsHuman(guardRosterElement))
                guardRosterElement = detail.Human;
        }
    }
}
