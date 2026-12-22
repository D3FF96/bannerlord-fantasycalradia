using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace FantasyCalradia.Battania;

internal sealed class RebelDefense
{
    private static readonly Dictionary<string, RebelDefense> Profiles = new Dictionary<string, RebelDefense>();
    private readonly int _garrison, _militia, _fieldParty;
    private readonly (string Id, int Share)[] _troops;
    private readonly XElement _battle, _civilian;
    internal int RetaliationLimit { get; }

    private RebelDefense(XElement data)
    {
        _garrison = (int)data.Attribute("garrison");
        _militia = (int)data.Attribute("militia");
        _fieldParty = (int)data.Attribute("field_party");
        RetaliationLimit = (int?)data.Attribute("retaliation_limit") ?? 0;
        _troops = data.Elements("Troop").Select(node => ((string)node.Attribute("id"), (int)node.Attribute("share"))).ToArray();
        _battle = data.Element("Battle");
        _civilian = data.Element("Civilian");
    }

    internal static void Load(XElement data)
    {
        Profiles.Clear();
        foreach (var node in data.Elements("CouncilDefense"))
            Profiles.Add((string)node.Attribute("race"), new RebelDefense(node));
    }

    internal static RebelDefense For(string race) => race != null && Profiles.TryGetValue(race, out var profile) ? profile : null;

    internal bool Muster(Settlement town, Clan clan)
    {
        var garrison = town.Town.GarrisonParty;
        if (garrison == null || town.Party.MapEvent != null || garrison.MapEvent != null ||
            clan.Leader?.IsAlive != true)
            return false;

        var troops = ResolveTroops();
        if (troops == null)
            return false;

        Fill(garrison, _garrison, troops);
        town.Militia = Math.Max(town.Militia, _militia);
        town.Town.FoodStocks = Math.Max(town.Town.FoodStocks, town.Town.FoodStocksUpperLimit() * 0.75f);
        clan.Leader.ChangeHeroGold(Math.Max(0, 35000 - clan.Leader.Gold));
        foreach (var warParty in clan.WarPartyComponents.Where(component => component.MobileParty?.IsLordParty == true &&
            component.MobileParty.IsActive && component.MobileParty.MapEvent == null).Take(3))
        {
            var party = warParty.MobileParty;
            Fill(party, _fieldParty, troops);
            var grain = MBObjectManager.Instance.GetObject<ItemObject>("grain");
            if (grain != null)
            {
                int packs = Math.Max(0, 35 - party.ItemRoster.GetItemNumber(grain));
                if (packs > 0)
                    party.ItemRoster.AddToCounts(grain, packs);
            }
        }
        return true;
    }

    private (CharacterObject Troop, int Share)[] ResolveTroops()
    {
        var troops = _troops.Select(entry => (Troop: District.FindTroop(entry.Id), entry.Share)).ToArray();
        return troops.Length > 0 && troops.All(entry => entry.Troop != null && !entry.Troop.IsHero) ? troops : null;
    }

    internal bool MusterVolunteerCompany(MobileParty party, int target)
    {
        var troops = ResolveTroops();
        if (troops == null)
            return false;
        Fill(party, target, troops);
        var grain = MBObjectManager.Instance.GetObject<ItemObject>("grain");
        int packs = grain == null ? 0 : 130 - party.ItemRoster.GetItemNumber(grain);
        if (packs > 0)
            party.ItemRoster.AddToCounts(grain, packs);
        return true;
    }

    internal bool TryPlanTownReinforcement(Settlement town, int troops, out int garrisonCount,
        out (CharacterObject Troop, int Count)[] recruits)
    {
        garrisonCount = 0;
        recruits = null;
        var garrison = town?.Town?.GarrisonParty;
        if (garrison == null || town.Party.MapEvent != null || garrison.MapEvent != null)
            return false;

        var roster = ResolveTroops();
        if (roster == null)
            return false;
        garrisonCount = ReinforcementCount(garrison.MemberRoster.TotalManCount + troops,
            garrison.Party.PartySizeLimit, garrison.MemberRoster.TotalManCount);
        var allotment = Allocate(garrisonCount, roster.Select(entry => entry.Share).ToArray());
        recruits = roster.Select((entry, index) => (entry.Troop, allotment[index])).ToArray();
        return true;
    }

    private static int ReinforcementCount(int target, int capacity, int members) =>
        Math.Max(0, Math.Min(target, capacity) - members);

    private static int[] Allocate(int count, int[] weights)
    {
        int total = weights.Sum();
        var shares = new int[weights.Length];
        int cumulative = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            int previous = cumulative;
            cumulative += weights[i];
            shares[i] = count * cumulative / total - count * previous / total;
        }
        return shares;
    }

    private static void Fill(MobileParty party, int target, (CharacterObject Troop, int Share)[] troops)
    {
        var roster = party.MemberRoster;
        int count = ReinforcementCount(target, party.Party.PartySizeLimit, roster.TotalManCount);
        if (count == 0)
            return;

        var allotment = Allocate(count, troops.Select(entry => entry.Share).ToArray());
        for (int i = 0; i < troops.Length; i++)
            if (allotment[i] > 0)
                roster.AddToCounts(troops[i].Troop, allotment[i]);
    }

    internal bool Equip(Hero ruler)
    {
        var battle = EquipmentFor(_battle, Equipment.EquipmentType.Battle);
        var civilian = EquipmentFor(_civilian, Equipment.EquipmentType.Civilian);
        if (battle == null || civilian == null)
            return false;

        EquipmentHelper.AssignHeroEquipmentFromEquipment(ruler, battle);
        EquipmentHelper.AssignHeroEquipmentFromEquipment(ruler, civilian);
        return true;
    }

    private static Equipment EquipmentFor(XElement outfit, Equipment.EquipmentType type)
    {
        if (outfit == null)
            return null;

        var equipment = new Equipment(type);
        foreach (var part in outfit.Elements("Item"))
        {
            var item = MBObjectManager.Instance.GetObject<ItemObject>((string)part.Attribute("id"));
            if (item == null)
                return null;
            equipment[(EquipmentIndex)Enum.Parse(typeof(EquipmentIndex), (string)part.Attribute("slot"))] = new EquipmentElement(item);
        }
        return equipment;
    }
}
