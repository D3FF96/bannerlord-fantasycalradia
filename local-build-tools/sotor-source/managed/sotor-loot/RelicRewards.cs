using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia
{
    internal static class RelicRewards
    {
        internal static void AwardRelic(ItemRoster roster, Dictionary<CharacterObject, int> enemyArmy, float sharePercent)
        {
            int troops = 0;
            int veterans = 0;
            int elites = 0;
            int lords = 0;
            foreach (var group in enemyArmy)
            {
                if (group.Key.IsHero)
                {
                    if (group.Key.HeroObject?.IsLord == true)
                        lords += group.Value;
                    continue;
                }

                troops += group.Value;
                if (group.Key.Tier >= 5)
                    elites += group.Value;
                else if (group.Key.Tier >= 3)
                    veterans += group.Value;
            }

            int tier = SelectTier(troops, veterans, elites, lords, sharePercent, MBRandom.RandomFloatNormal);
            if (tier == 0)
                return;

            string itemId;
            switch (tier)
            {
                case 3:
                    itemId = MBRandom.RandomInt(2) == 0 ? "fc_sotor_polar_ember" : "fc_sotor_oathstone_heart";
                    break;
                case 2:
                    itemId = MBRandom.RandomInt(2) == 0 ? "fc_sotor_etched_amber" : "fc_sotor_dawn_ink";
                    break;
                default:
                    itemId = MBRandom.RandomInt(2) == 0 ? "fc_sotor_ward_scrap" : "fc_sotor_glimmer_chip";
                    break;
            }

            ItemObject relic = MBObjectManager.Instance.GetObject<ItemObject>(itemId);
            if (relic != null)
                roster.AddToCounts(relic, 1);
        }

        internal static int SelectTier(int troops, int veterans, int elites, int lords, float sharePercent, float roll)
        {
            float share = Math.Min(1f, sharePercent / 100f);
            if (share < 0.1f || !(roll >= 0f && roll < 1f))
                return 0;

            float score = (troops + 1.5f * veterans + 4f * elites + 15f * lords) * share;
            if (lords > 0 && elites * share >= 12f && score >= 180f && roll < 0.08f * share)
                return 3;
            if ((veterans + elites) * share >= 8f && score >= 55f && roll < 0.18f * share)
                return 2;
            return score >= 6f && roll < 0.30f * share ? 1 : 0;
        }
    }
}
