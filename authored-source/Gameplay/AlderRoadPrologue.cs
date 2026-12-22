using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FantasyCalradia.Battania;

internal sealed class AlderRoadPrologue : CampaignBehaviorBase
{
    private const string Lithrig = "village_B2_2";
    private const string Aster = "castle_B7";
    private const string Pendraic = "castle_B4";
    private const string LedgerMenu = "fc_roads_ledger_menu";
    private const int VillageLead = 1;
    private const int AsterReport = 2;
    private const int PendraicRecord = 4;
    private const int AllEvidence = VillageLead | AsterReport | PendraicRecord;

    private bool _accepted;
    private int _evidence;
    private int _outcome;

    public override void RegisterEvents() =>
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, RegisterMenus);

    public override void SyncData(IDataStore dataStore)
    {
        dataStore.SyncData("fcRoadsAccepted", ref _accepted);
        dataStore.SyncData("fcRoadsEvidence", ref _evidence);
        dataStore.SyncData("fcRoadsOutcome", ref _outcome);
    }

    private void RegisterMenus(CampaignGameStarter starter)
    {
        starter.AddGameMenuOption("town", "fc_roads_open",
            "{=fc_roads_open}Ask about the missing timber convoy",
            args => ShowOption(args, CanVisit(District.Glanys)), _ => GameMenu.SwitchToMenu(LedgerMenu), index: 4);
        starter.AddGameMenuOption("village", "fc_roads_inspect",
            "{=fc_roads_inspect}Check the timber tallies",
            args => ShowOption(args, CanInvestigate(Lithrig, VillageLead)),
            _ => RecordEvidence(Lithrig, VillageLead, "{=fc_roads_lithrig_note}The tally marks name the road repair fund. A carter remembers a seal from Pendraic. The watch at Aster saw the convoy turn."),
            index: 3);
        starter.AddGameMenuOption("castle", "fc_roads_aster_report",
            "{=fc_roads_aster_report}Read the road watch's report",
            args => ShowOption(args, CanInvestigate(Aster, AsterReport)),
            _ => RecordEvidence(Aster, AsterReport, "{=fc_roads_aster_note}Aster's watch logged the turn. The carters followed the old forester willingly."),
            index: 3);
        starter.AddGameMenuOption("castle", "fc_roads_pendraic_record",
            "{=fc_roads_pendraic_record}Check Pendraic's seal register",
            args => ShowOption(args, CanInvestigate(Pendraic, PendraicRecord)),
            _ => RecordEvidence(Pendraic, PendraicRecord, "{=fc_roads_pendraic_note}The old forester signed for the seal himself. His account of the road debt was filed three times."),
            index: 3);

        starter.AddGameMenu(LedgerMenu, "{FC_ROADS_LEDGER_TEXT}", _ => SetLedgerText());
        starter.AddGameMenuOption(LedgerMenu, "fc_roads_accept", "{=fc_roads_accept}Take the master's commission",
            args => ShowOption(args, CanVisit(District.Glanys) && !_accepted), _ =>
            {
                if (CanVisit(District.Glanys) && !_accepted)
                {
                    _accepted = true;
                    Tell("{=fc_roads_accepted}The Alder Road Convoy. Start with the tally marks at Lithrig Grove.");
                }
                GameMenu.SwitchToMenu("town");
            });
        starter.AddGameMenuOption(LedgerMenu, "fc_roads_market", "{=fc_roads_market}Send timber to the workshops under the original contract",
            args => ShowOption(args, CanResolve()), _ => Resolve(1, 650, District.Glanys));
        starter.AddGameMenuOption(LedgerMenu, "fc_roads_watch", "{=fc_roads_watch}Give the debt ledger to the road watch",
            args => ShowOption(args, CanResolve()), _ => Resolve(2, 400, Aster));
        starter.AddGameMenuOption(LedgerMenu, "fc_roads_split", "{=fc_roads_split}Split the shipment and pay for the road repair",
            args => ShowOption(args, CanResolve()), _ => Resolve(3, 500, Lithrig));
        starter.AddGameMenuOption(LedgerMenu, "fc_roads_back", "{=fc_roads_back}Return to town",
            args =>
            {
                args.optionLeaveType = GameMenuOption.LeaveType.Leave;
                return true;
            }, _ => GameMenu.SwitchToMenu("town"), isLeave: true);
    }

    private static bool ShowOption(MenuCallbackArgs args, bool show)
    {
        args.optionLeaveType = GameMenuOption.LeaveType.Mission;
        return show;
    }

    private static bool CanVisit(string id)
    {
        Settlement place = Settlement.CurrentSettlement;
        return place?.StringId == id && Hero.MainHero != null && place.MapFaction != null &&
               !place.IsUnderSiege && !FactionManager.IsAtWarAgainstFaction(place.MapFaction, Hero.MainHero.MapFaction);
    }

    private bool CanInvestigate(string id, int clue) =>
        CanVisit(id) && _accepted && _outcome == 0 && (_evidence & clue) == 0 &&
        (clue == VillageLead || (_evidence & VillageLead) != 0);

    private bool CanResolve() => CanVisit(District.Glanys) && _accepted && _outcome == 0 && _evidence == AllEvidence;

    private void RecordEvidence(string id, int clue, string message)
    {
        if (!CanInvestigate(id, clue))
            return;

        _evidence |= clue;
        Tell(message);
        if (_evidence == AllEvidence)
            Tell("{=fc_roads_all_notes}The records agree. Return to the workshop in Glanys-on-Tywal.");
    }

    private void SetLedgerText()
    {
        string text = _outcome switch
        {
            1 => "{=fc_roads_end_market}The timber reached the workshops. The master has paid you, and the repair debt is still on the books.",
            2 => "{=fc_roads_end_watch}The watch took copies of the ledger. The master released the carters while the debt was heard.",
            3 => "{=fc_roads_end_split}Lithrig kept timber for its road. The workshops took the rest and paid the balance into the repair fund.",
            _ when !_accepted => "{=fc_roads_intro}A joiner in Glanys paid for a load of yew, but the carters never arrived. An elven warden asks you to check Lithrig's tally marks before the road is closed.",
            _ when (_evidence & VillageLead) == 0 => "{=fc_roads_next_lithrig}Follow the convoy's route to Lithrig Grove and check the timber tallies.",
            _ when _evidence != AllEvidence => "{=fc_roads_next_castles}Compare the road watch's report at Aster Watch with the seal register at Pendraic Gate.",
            _ => "{=fc_roads_resolution}The carters are safe. The old forester diverted the load to settle a winter repair debt. He left an account of both contracts. The joiner will settle today if you decide where the timber and the ledger go."
        };
        MBTextManager.SetTextVariable("FC_ROADS_LEDGER_TEXT", new TextObject(text));
    }

    private void Resolve(int outcome, int denars, string beneficiaryId)
    {
        if (!CanResolve())
            return;

        _outcome = outcome;
        GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, denars);
        Settlement beneficiary = Settlement.Find(beneficiaryId);
        Hero representative = beneficiary?.Notables?.FirstOrDefault(hero => hero.IsAlive && !hero.IsPrisoner)
                              ?? beneficiary?.OwnerClan?.Leader;
        if (representative != null && representative != Hero.MainHero && representative.IsAlive)
            ChangeRelationAction.ApplyPlayerRelation(representative, 3, affectRelatives: false);
        GameMenu.SwitchToMenu(LedgerMenu);
    }

    private static void Tell(string text) => InformationManager.DisplayMessage(new InformationMessage(new TextObject(text).ToString()));
}
