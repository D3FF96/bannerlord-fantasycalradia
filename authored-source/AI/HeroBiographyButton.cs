using System;
using System.Runtime.CompilerServices;
using Bannerlord.UIExtenderEx;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;
using Bannerlord.UIExtenderEx.ViewModels;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal static class HeroBiographyButton
{
    internal static void Install()
    {
        if (AccessTools.TypeByName("Bannerlord.UIExtenderEx.UIExtender") == null)
            return;
        try
        {
            Enable();
        }
        catch (Exception ex)
        {
            Debug.Print("[Fantasy Calradia] Biography button unavailable: " + ex.Message);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Enable()
    {
        var ui = UIExtender.Create("FantasyCalradiaRaces");
        ui.Register(new[] { typeof(HeroBiographyPage), typeof(HeroBiographyPrefab) });
        ui.Enable();
    }
}

[ViewModelMixin]
public sealed class HeroBiographyPage : BaseViewModelMixin<EncyclopediaHeroPageVM>
{
    public HeroBiographyPage(EncyclopediaHeroPageVM vm) : base(vm) { }

    [DataSourceProperty]
    public bool CanEditFcBiography => HeroBiographies.CanEdit(ViewModel.Obj as Hero);

    [DataSourceProperty]
    public string FcBiographyLabel => new TextObject("{=fc_secession_bio_button}Edit AI biography").ToString();

    [DataSourceMethod]
    public void ExecuteEditFcBiography() => HeroBiographies.OpenEditor(ViewModel.Obj as Hero);
}

[PrefabExtension("EncyclopediaHeroPage", "descendant::RichTextWidget[@Text='@InformationText']")]
internal sealed class HeroBiographyPrefab : PrefabExtensionInsertPatch
{
    public override InsertType Type => InsertType.Append;
    public override int Index => 0;

    [PrefabExtensionText(false)]
    public string Button => """
        <ButtonWidget Id="FantasyCalradiaBiographyButton" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed"
                      SuggestedWidth="240" SuggestedHeight="42" HorizontalAlignment="Left"
                      MarginTop="14" MarginLeft="15" IsVisible="@CanEditFcBiography"
                      Command.Click="ExecuteEditFcBiography" Brush="ButtonBrush4"
                      DoNotPassEventsToChildren="true" UpdateChildrenStates="true">
          <Children>
            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent"
                        Brush="Popup.Button.Text" Text="@FcBiographyLabel" />
          </Children>
        </ButtonWidget>
        """;
}
