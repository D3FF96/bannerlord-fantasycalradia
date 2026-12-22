using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace FantasyCalradia.Battania;

[HarmonyPatch(typeof(BasicCharacterObject), nameof(BasicCharacterObject.Deserialize))]
internal static class Population
{
    private static readonly Dictionary<string, string> OriginalRaces = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly Dictionary<string, string> NobleRaces = ReadNobleRaces();

    private static Dictionary<string, string> ReadNobleRaces()
    {
        using var stream = typeof(Population).Assembly.GetManifestResourceStream("FantasyCalradia.Battania.NobleRaces.xml");
        return stream == null
            ? new Dictionary<string, string>(StringComparer.Ordinal)
            : XElement.Load(stream).Elements("Noble").ToDictionary(
                node => (string)node.Attribute("id"), node => (string)node.Attribute("race"), StringComparer.Ordinal);
    }

    private static void Postfix(BasicCharacterObject __instance, XmlNode node)
    {
        if (!(__instance is CharacterObject))
            return;

        if (NobleRaces.TryGetValue(__instance.StringId, out string nobleRace))
        {
            string[] names = FaceGen.GetRaceNames();
            int nobleIndex = names == null ? -1 : Array.IndexOf(names, nobleRace);
            if (nobleIndex >= 0)
            {
                __instance.Race = nobleIndex;
                OriginalRaces[__instance.StringId] = nobleRace;
                return;
            }
        }
        string race = node.Attributes?["race"]?.Value;
        if (string.IsNullOrEmpty(race))
        {
            race = "human";
            __instance.Race = FaceGen.GetRaceOrDefault(race);
        }
        OriginalRaces[__instance.StringId] = race;
    }

    internal static bool IsHuman(CharacterObject character) =>
        character != null && character.Race == FaceGen.GetRaceOrDefault("human");

    internal static bool IsCommunitySlot(int index) => index >= 0 && (index % 5 == 2 || index % 5 == 4);

    internal static bool CanSupplyLocalVolunteers(Hero hero) => IsCommunitySlot(RecruiterIndex(hero));

    internal static int RecruiterIndex(Hero hero)
    {
        var settlement = hero?.CurrentSettlement;
        if (settlement == null)
            return -1;

        // All volunteer slots for a single notable draw from the same basic troop.
        // Compute the rank in the same stable order without an allocation and sort per request.
        int index = 0;
        bool found = false;
        int key = hero.RandomValue;
        var notables = settlement.Notables;
        for (int i = 0; i < notables.Count; i++)
        {
            var candidate = notables[i];
            if (!candidate.CanHaveRecruits)
                continue;
            if (candidate == hero)
            {
                found = true;
                continue;
            }
            int other = candidate.RandomValue;
            if (other < key || (other == key && string.CompareOrdinal(candidate.StringId, hero.StringId) < 0))
                index++;
        }
        return found ? index : -1;
    }

    internal static void RepairSavedRaces(CampaignGameStarter starter)
    {
        string[] races = FaceGen.GetRaceNames();
        if (races == null || Array.IndexOf(races, "human") < 0)
        {
            TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Population migration stopped: the human skin is unavailable.");
            return;
        }
        int changed = 0;
        foreach (Hero hero in Hero.AllAliveHeroes)
        {
            CharacterObject character = hero.CharacterObject;
            if (character == null || hero == Hero.MainHero)
                continue;

            CharacterObject source = character.OriginalCharacter ?? character;
            bool authoredNoble = NobleRaces.TryGetValue(hero.StringId, out string raceName);
            if (!authoredNoble && (!OriginalRaces.TryGetValue(source.StringId, out raceName) ||
                (!character.IsOriginalCharacter && hero.Mother != null && hero.Father != null)))
                continue;

            int race = Array.IndexOf(races, raceName);
            if (race < 0 || character.Race == race)
                continue;

            character.Race = race;
            BodyProperties baseline = source.GetBodyPropertiesMin(true);
            if (character.IsOriginalCharacter && baseline.KeyPart1 != 0)
                hero.StaticBodyProperties = baseline.StaticProperties;
            changed++;
        }
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Restored declared races from NPC data: " + changed);
        int notables = Settlement.All.Sum(EnsureLocalQuestGivers);
        TaleWorlds.Library.Debug.Print("[Fantasy Calradia] Assigned local races to existing quest givers: " + notables);
    }

    internal static int QuestGiverTarget(int residents) =>
        residents < 2 ? 0 : Math.Max(1, residents * 2 / 5);

    private static bool CanGiveLocalQuest(Hero hero) =>
        hero.Occupation == Occupation.Merchant || hero.Occupation == Occupation.Artisan ||
        hero.Occupation == Occupation.Headman || hero.Occupation == Occupation.RuralNotable;

    internal static void OnDailySettlement(Settlement settlement) => EnsureLocalQuestGivers(settlement);

    private static int EnsureLocalQuestGivers(Settlement settlement)
    {
        if (settlement == null || (!settlement.IsTown && !settlement.IsVillage))
            return 0;
        if (HomelandPolitics.Independent(settlement) != null)
            return 0;
        string race = ExpandedDistricts.Find(settlement)?.Race;
        if (race == null && District.Contains(settlement) && settlement.Culture?.StringId == "battania")
            race = "elf";
        if (race == null)
            return 0;
        string[] names = FaceGen.GetRaceNames();
        int localRace = names == null ? -1 : Array.IndexOf(names, race);
        int human = names == null ? -1 : Array.IndexOf(names, "human");
        if (human < 0 || localRace < 0 || localRace == human)
            return 0;

        int residents = 0, local = 0, humanResidents = 0;
        var notables = settlement.Notables;
        for (int i = 0; i < notables.Count; i++)
        {
            Hero hero = notables[i];
            if (!hero.IsAlive || hero.CharacterObject == null)
                continue;
            residents++;
            if (hero.CharacterObject.Race == human)
                humanResidents++;
            else if (hero.CharacterObject.Race == localRace && hero != Hero.MainHero &&
                     hero.Culture == settlement.Culture && CanGiveLocalQuest(hero))
                local++;
        }
        int seats = Math.Min(QuestGiverTarget(residents) - local, humanResidents - (residents + 1) / 2);
        if (seats <= 0)
            return 0;

        var selected = notables.Where(hero => hero.IsAlive && hero.CharacterObject?.Race == human &&
            hero != Hero.MainHero && hero.Culture == settlement.Culture && CanGiveLocalQuest(hero))
            .OrderBy(hero => hero.StringId, StringComparer.Ordinal).Take(seats).ToList();
        foreach (Hero hero in selected)
            hero.CharacterObject.Race = localRace;
        return selected.Count;
    }
}

internal sealed class PopulationMigration : CampaignBehaviorBase
{
    internal readonly Dictionary<string, List<Settlement>> BanditTowns = new Dictionary<string, List<Settlement>>();

    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Population.RepairSavedRaces);
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, HomelandPolitics.ApplyOptionalOutfits);
        CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, Population.OnDailySettlement);
    }

    public override void SyncData(IDataStore dataStore) { }
}
