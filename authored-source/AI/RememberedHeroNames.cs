using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CalradiaRemembers;
using CalradiaRemembers.Behaviors;
using CalradiaRemembers.Chat;
using HarmonyLib;
using NpcMemoryService.Core.Models;
using TaleWorlds.CampaignSystem;

namespace FantasyCalradia.Battania;

internal sealed class RememberedHeroNames : CampaignBehaviorBase
{
    private List<string> _renamed = new List<string>();
    private static RememberedHeroNames Current => Campaign.Current?.GetCampaignBehavior<RememberedHeroNames>();

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);

    public override void SyncData(IDataStore dataStore) =>
        dataStore.SyncData("fcCrRenamedHeroes", ref _renamed);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnSessionLaunched(CampaignGameStarter starter)
    {
        _renamed ??= new List<string>();
        var store = Campaign.Current?.GetCampaignBehavior<NpcMemoryCampaignBehavior>()?.Store;
        if (store == null)
            return;

        foreach (Hero hero in Hero.AllAliveHeroes)
        {
            var profile = store.Get(hero.StringId);
            if (profile != null && UpdateProfileName(profile, hero.Name?.ToString()))
                Remember(hero.StringId);
        }

        CrCharacterText.RegisterSource("FantasyCalradiaRaces.Names", facts =>
            !facts.IsPlayer && !facts.SeenByOther && Current?._renamed.Contains(facts.HeroId) == true
                ? new[]
                {
                    new CrCharacterTextEntry
                    {
                        Section = CrCharacterTextSection.Backstory,
                        ShowInPanel = false,
                        Lean = true,
                        Text = "Use the current name in your identity when speaking of yourself today. " +
                               "An earlier name used for you in older memories or backstory belongs to your past."
                    }
                }
                : null);
    }

    private void Remember(string id)
    {
        if (!_renamed.Contains(id))
            _renamed.Add(id);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void OnHeroRenamed(Hero hero)
    {
        var memory = Campaign.Current?.GetCampaignBehavior<NpcMemoryCampaignBehavior>();
        var profile = memory?.Store.Get(hero.StringId);
        if (profile == null)
            return;

        string name = hero.Name?.ToString();
        if (!UpdateProfileName(profile, name))
            return;

        Remember(hero.StringId);
        var chat = ChatManager.ActiveViewModel;
        if (chat != null && ReferenceEquals(ChatHeroField.ForChat?.GetValue(chat), hero))
            chat.SetNpcName(name);
    }

    private static bool UpdateProfileName(NpcProfile profile, string name)
    {
        if (profile == null || string.IsNullOrWhiteSpace(name) ||
            string.Equals(profile.Name, name, StringComparison.Ordinal))
            return false;
        profile.Name = name;
        return true;
    }

    private static class ChatHeroField
    {
        internal static readonly System.Reflection.FieldInfo ForChat = AccessTools.Field(typeof(ChatViewModel), "_npcHero");
    }

    [HarmonyPatch(typeof(Hero), nameof(Hero.SetName))]
    internal static class RenamePatch
    {
        private static void Postfix(Hero __instance)
        {
            if (!string.IsNullOrEmpty(__instance.StringId))
                Current?.OnHeroRenamed(__instance);
        }
    }
}
