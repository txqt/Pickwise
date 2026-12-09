using Avalonia.Media.Imaging;
using Pickwise;
using Pickwise.Models;
using Pickwise.Services;
using Pickwise.ViewModels;
using System.Diagnostics;
using System.Text.Json;

var session = new ChampionSelectSession(
    LocalPlayerCellId: 2,
    Actions:
    [
        [new ChampionSelectAction(1, 1, "pick", 0, false, true)],
        [new ChampionSelectAction(2, 2, "ban", 0, false, true)],
        [new ChampionSelectAction(3, 2, "pick", 0, false, false)]
    ],
    MyTeam: [],
    TheirTeam: [],
    Bans: new ChampionSelectBans([103], [12]),
    BenchChampionIds: [45, 67],
    BenchEnabled: true,
    AllowRerolling: true,
    AllowSubsetChampionPicks: false);

Assert(session.CurrentAction("ban")?.Id == 2, "finds active local ban action");
Assert(session.CurrentAction("pick") is null, "ignores inactive pick action");
Assert(session.OpenAction("pick")?.Id == 3, "finds open local pick action for declare");
Assert(session.BannedChampionIds.SetEquals([103, 12]), "combines team bans");
Assert(session.BenchChampionIds!.SequenceEqual([45, 67]), "loads ARAM bench champion ids");
AssertSessionLoadsCurrentBenchShape();
AssertSessionFallsBackToLegacyBenchIds();
AssertChampionCatalogSearchWorks();
AssertGameModeCatalogWorks();
AssertChampionRoleFilterWorks();
AssertAramChampionSelectionUsesCardAndBenchLists();
AssertCustomRandomSrUsesRandomCardUi();
AssertFiveVFiveSingleClickDeclaresChampionOnly();
AssertFiveVFiveDoubleClickPicksChampion();
AssertFiveVFiveBanPhaseCanDeclareChampion();
AssertBanWarningUsesAllyHovers();
AssertChampionSelectTimelineLabels();
AssertChampionSelectTimerAndPickrate();
AssertChampionSelectLoadoutCommandsCallLcu();
AssertMatchDetailDeltasUseRecentAverage();
AssertStartWithWindowsPersistsAndRegisters();
AssertFavoritesSortFirst();
AssertQuickBansRespectAvailability();
AssertTradeCommandsCallLcu();
AssertMatchAwardsRankAllPlayers();
AssertCurrentSummonerProfileOpensAndBackReturnsHome();
AssertArenaMatchDetailGroupsByPlacementTeams();
AssertProfileMatchDetailExpandsOneAtATime();
AssertLobbyRendersFromSnapshot();
AssertLobbyPayloadLoadsEmbeddedMembers();
AssertSwiftplayLobbyPayloadLoadsSlotsAndRestrictions();
AssertNoLobbyDoesNotBreakReadyScreen();
AssertLobbyMemberProfileUsesSharedProfile();
AssertRankedFailureStillOpensProfile();
AssertAddFriendUsesRiotId();
AssertAddFriendDisabledWithoutRiotIdOrForLocalPlayer();
AssertExistingLobbyShowsGlobalLobbyButton();
AssertActiveGameNavigationWorks();
AssertPickrateUsesMatchHistoryPerks();
AssertAugmentPickrateUsesCurrentSummonerAramMayhemMatches();
AssertAramMayhemChampionSelectShowsAugmentPickrate();
AssertAramMayhemLobbyShowsChampionHistory();
AssertAramMayhemHomeUsesParticipantsFromCurrentMatches();
AssertAramMayhemAugmentCatalogFailureDoesNotRetryUntilRestart();
AssertAramMayhemAugmentMarkupFormatsMultipliers();
AssertAramMayhemAugmentDescriptionParsesAramMayhemPage();
AssertStableAramMayhemAugmentsDoNotReplaceRows();
AssertSwiftplayRestrictionBlocksMatchmaking();
AssertBlankLobbyMemberNameCanUseProfileData();
AssertPollingPolicyUsesScreenAndPhase();
AssertReadyCheckAlertTransitionsDoNotSpam();
AssertDiagnosticInfoLoggingIsOptIn();
AssertPreferencesSaveRoundTrips();
AssertLobbyRowsAreReused();
AssertLobbyRowsUpdateInPlace();
AssertSummonerIconLoadsAreDeduped();
AssertLcuModeCapabilitiesDriveModeList();
AssertGameModeSetupUsesWhitelistedCommands();
AssertLanePreferencesCanBeSaved();
AssertQuickplaySetupIsDetectOnly();
AssertQuickplayEditorSurvivesUnchangedPoll();
AssertQuickplayEditorFiltersByActiveLane();
AssertQuickplaySlotsCanBeSavedWithRecommendedRunes();
AssertQuickplaySpellSettingsOverrideSavedSlots();
AssertCustomLobbyUsesModeCommand();
AssertBotModesUseOwnGroup();
AssertLeaveLobbyCallsLcu();
AssertCreateLobbyRefreshesSnapshotImmediately();
AssertModeScreenNavigationWorks();
AssertGameModeIconCachePathWorks();
AssertLoLClassicQueueFixture();
AssertGameflowClassicFixture();
AssertAuthoritativeChampionPools();
AssertLcuLockfileParserWorks();
AssertSessionTrackerCountsMatchesAfterStart();
AssertChampionSelectShowsMasteryAndRank();
AssertClientRestartResetsScreenAndRecovers();
AssertPostGameRecapOpensProfile();
AssertQueueTimerTracksSearchAndHistory();
AssertProfileFiltersAndExportsMatches();
AssertLocalizationTranslatesAndFallsBack();
AssertLcuEventStreamParsesEvents();
AssertConstructorDoesNotBlockOnSlowLcu();
Console.WriteLine("Pickwise self-checks passed.");

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new Exception(message);
    }
}

static void WaitUntil(Func<bool> condition, string message)
{
    var deadline = DateTime.UtcNow.AddSeconds(2);
    while (!condition() && DateTime.UtcNow < deadline)
    {
        Thread.Sleep(20);
    }

    Assert(condition(), message);
}

static void AssertConstructorDoesNotBlockOnSlowLcu()
{
    var stopwatch = Stopwatch.StartNew();
    _ = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog());
    stopwatch.Stop();
    Assert(stopwatch.ElapsedMilliseconds < 200, "MainViewModel constructor blocks on LCU polling");
}

static void AssertChampionCatalogSearchWorks()
{
    var catalog = new ChampionCatalog();
    Assert(catalog.All.Count > 100, "catalog loads champion list");
    Assert(catalog.Search("ahri").Any(champion => champion.Name == "Ahri" && champion.ChampionId == 103), "finds Ahri by lowercase name");
    Assert(catalog.Search("AAT").Any(champion => champion.Name == "Aatrox" && champion.ChampionId == 266), "search is case-insensitive");
    Assert(catalog.All.Any(champion => champion.ChampionId == 62 && champion.ImageFileName == "MonkeyKing.png"), "catalog keeps Data Dragon image names");
    Assert(catalog.All.Any(champion => champion.Name == "Ahri" && champion.Tags.Contains("Mage")), "catalog loads Data Dragon tags");
    Assert(catalog.Filter("", "Marksman").All(champion => champion.Tags.Contains("Marksman")), "role filter returns only matching champions");
    Assert(catalog.Filter("cait", "Marksman").Any(champion => champion.Name == "Caitlyn"), "search combines with role filter");
    Assert(!catalog.Filter("cait", "Mage").Any(champion => champion.Name == "Caitlyn"), "role filter excludes search matches in other roles");
}

static void AssertSessionLoadsCurrentBenchShape()
{
    const string json = """
        {
          "localPlayerCellId": 1,
          "actions": [],
          "myTeam": [],
          "theirTeam": [],
          "bans": { "myTeamBans": [], "theirTeamBans": [] },
          "benchChampions": [
            { "championId": 105 },
            { "championId": 711 }
          ],
          "benchEnabled": true,
          "allowRerolling": false,
          "allowSubsetChampionPicks": true
        }
        """;

    var parsed = JsonSerializer.Deserialize<ChampionSelectSession>(json)!;
    Assert(parsed.AvailableBenchChampionIds.SequenceEqual([105, 711]), "loads current LCU benchChampions shape");
}

static void AssertSessionFallsBackToLegacyBenchIds()
{
    var session = new ChampionSelectSession(
        LocalPlayerCellId: 1,
        Actions: [],
        MyTeam: [],
        TheirTeam: [],
        Bans: new ChampionSelectBans([], []),
        BenchChampionIds: [45, 67],
        BenchEnabled: true,
        AllowRerolling: false,
        AllowSubsetChampionPicks: false);

    Assert(session.AvailableBenchChampionIds.SequenceEqual([45, 67]), "loads legacy benchChampionIds shape");
}

static void AssertGameModeCatalogWorks()
{
    var catalog = new GameModeCatalog();
    Assert(catalog.All.Any(mode => mode.Name == "Normal Draft 5v5" && mode.QueueId == 400), "catalog contains Normal Draft 5v5 queue");
    Assert(catalog.All.Any(mode => mode.Name == "ARAM" && mode.QueueId == 450), "catalog contains ARAM queue");
    Assert(catalog.All.Any(mode => mode.Name == "ARAM Mayhem" && mode.QueueId == 2400), "catalog contains ARAM Mayhem queue");
}

static void AssertChampionRoleFilterWorks()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog());
    Assert(viewModel.SelectedChampionRole.Name == "All", "role filter defaults to All");

    viewModel.ChampionSearch = "cait";
    viewModel.SelectChampionRoleCommand.Execute(viewModel.ChampionRoles.Single(role => role.Name == "Marksman"));
    Assert(viewModel.Champions.Any(champion => champion.Name == "Caitlyn"), "role icon filter includes matching marksmen");

    viewModel.SelectChampionRoleCommand.Execute(viewModel.ChampionRoles.Single(role => role.Name == "Mage"));
    Assert(!viewModel.Champions.Any(champion => champion.Name == "Caitlyn"), "role icon filter excludes champions outside selected role");
}

static void AssertAramChampionSelectionUsesCardAndBenchLists()
{
    var lcu = new AramLcuClient(localChampionId: 0);
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog());
    WaitUntil(() => viewModel.IsAramChampionSelect && viewModel.IsRandomCardChampionSelect && viewModel.Champions.Count == 0, "ARAM snapshot arrives");

    Assert(viewModel.IsAramChampionSelect, "ARAM snapshot switches to ARAM champion select");
    Assert(viewModel.Champions.Count == 0, "ARAM does not use the 5v5 champion grid");
    Assert(viewModel.AramAvailableChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([103, 222, 145]), "ARAM shows all available card champions");
    Assert(viewModel.AramBenchChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([222, 145]), "ARAM shows bench whenever LCU returns bench ids");

    viewModel.PickAramChampionTileCommand.Execute(viewModel.AramAvailableChampions[0]);
    Assert(lcu.PickedChampionId == 103, "single-clicking an ARAM card picks it");

    viewModel.SelectedChampionTile = viewModel.AramAvailableChampions[1];
    Assert(viewModel.CanPickAramChampion, "selecting an ARAM card enables Pick Card");

    var selectedViewModel = new MainViewModel(new AramLcuClient(localChampionId: 103), new LocalDiagnosticLog());
    WaitUntil(() => selectedViewModel.IsAramChampionSelect && selectedViewModel.IsRandomCardChampionSelect, "selected ARAM snapshot arrives");
    Assert(selectedViewModel.AramAvailableChampions.Count == 0, "ARAM cards disappear after a champion is selected");
    Assert(selectedViewModel.AramBenchChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([222, 145]), "bench stays visible after a champion is selected");

    var selectedLcu = new AramLcuClient(localChampionId: 103);
    var swapViewModel = new MainViewModel(selectedLcu, new LocalDiagnosticLog());
    WaitUntil(() => swapViewModel.IsAramChampionSelect && swapViewModel.IsRandomCardChampionSelect, "bench ARAM snapshot arrives");
    swapViewModel.SwapBenchChampionTileCommand.Execute(swapViewModel.AramBenchChampions[0]);
    Assert(selectedLcu.SwappedChampionId == 222, "single-clicking an ARAM bench champion swaps it");

    swapViewModel.SelectedChampionTile = swapViewModel.AramBenchChampions[1];
    Assert(!swapViewModel.CanPickAramChampion, "selecting a bench champion does not enable Pick Card");
    Assert(swapViewModel.CanSwapBenchChampion, "selecting a bench champion enables Swap Bench");
}

static void AssertCustomRandomSrUsesRandomCardUi()
{
    var lcu = new AramLcuClient(localChampionId: 0, queueId: 0, gameMode: "CLASSIC");
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog());
    Thread.Sleep(100);

    Assert(!viewModel.IsAramChampionSelect, "custom random SR is not labeled ARAM");
    Assert(viewModel.IsRandomCardChampionSelect, "custom random SR uses random-card champion select");
    Assert(viewModel.RandomCardChampionSelectLabel == "Random Pick", "custom random SR gets generic random pick label");
    Assert(viewModel.Champions.Count == 0, "custom random SR does not use the 5v5 champion grid");
    Assert(viewModel.AramAvailableChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([103, 222, 145]), "custom random SR shows available card champions");
    Assert(viewModel.AramBenchChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([222, 145]), "custom random SR shows bench champions");

    viewModel.PickAramChampionTileCommand.Execute(viewModel.AramAvailableChampions[0]);
    Assert(lcu.PickedChampionId == 103, "single-clicking a custom random card picks it");

    viewModel.SwapBenchChampionTileCommand.Execute(viewModel.AramBenchChampions[0]);
    Assert(lcu.SwappedChampionId == 222, "single-clicking a custom random bench champion swaps it");
}

static void AssertFiveVFiveSingleClickDeclaresChampionOnly()
{
    var lcu = new FiveVFiveLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog());
    Thread.Sleep(100);

    var ahri = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);
    viewModel.SelectedChampionTile = ahri;
    Thread.Sleep(100);

    Assert(lcu.DeclaredChampionId == 103, "single-clicking a 5v5 champion declares it");
    Assert(lcu.PickedChampionId is null, "single-clicking a 5v5 champion does not lock pick");
    Assert(lcu.BannedChampionId is null, "single-clicking a 5v5 champion does not ban");
    Assert(viewModel.LastCommandResult == "Champion declared", "single-click declare reports success");

    viewModel.PickCommand.Execute(null);
    Thread.Sleep(100);
    Assert(lcu.PickedChampionId == 103, "Pick button still submits pick");

    viewModel.BanCommand.Execute(null);
    Thread.Sleep(100);
    Assert(lcu.BannedChampionId == 103, "Ban button still submits ban");
}

static void AssertFiveVFiveDoubleClickPicksChampion()
{
    var lcu = new FiveVFiveLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    var ahri = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);
    viewModel.PickChampionTileCommand.Execute(ahri);
    Thread.Sleep(100);

    Assert(lcu.PickedChampionId == 103, "double-clicking a 5v5 champion submits pick");
}

static void AssertFiveVFiveBanPhaseCanDeclareChampion()
{
    var lcu = new FiveVFiveLcuClient(localPickInProgress: false, localBanInProgress: true, pickable: [103]);
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectedChampionTile = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);
    Thread.Sleep(100);

    Assert(viewModel.ChampionSelectTimeline == "Banning", "test snapshot is in ban phase");
    Assert(lcu.DeclaredChampionId == 103, "single-clicking during ban phase declares hovered champion");
}


static void AssertBanWarningUsesAllyHovers()
{
    var viewModel = new MainViewModel(new FiveVFiveLcuClient(allyChampionId: 103, pickable: []), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectedChampionTile = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);
    Assert(viewModel.HasBanWarning, "shows ban warning for ally-hovered champion");

    viewModel.SelectedChampionTile = viewModel.Champions.First(tile => tile.Champion.ChampionId != 103);
    Assert(!viewModel.HasBanWarning, "does not warn when selected champion is not ally-hovered");
}

static void AssertChampionSelectTimelineLabels()
{
    Assert(TimelineFor(new FiveVFiveLcuClient(localBanInProgress: true)) == "Banning", "timeline labels ban phase");
    Assert(TimelineFor(new FiveVFiveLcuClient(localPickInProgress: true, localBanInProgress: false, localChampionId: 0)) == "Declaring", "timeline labels declare phase");
    Assert(TimelineFor(new FiveVFiveLcuClient(localPickInProgress: true, localBanInProgress: false, localChampionId: 103)) == "Picking", "timeline labels pick phase");
    Assert(TimelineFor(new FiveVFiveLcuClient(completed: true)) == "Completed", "timeline labels completed phase");
    Assert(TimelineFor(new FiveVFiveLcuClient(localPickInProgress: false, localBanInProgress: false)) == "Waiting", "timeline labels waiting phase");

    var planning = new ChampionSelectSession(
        0,
        [[new ChampionSelectAction(0, 0, "ban", 0, false, true)], [new ChampionSelectAction(1, 0, "pick", 0, false, false)]],
        [], [], new ChampionSelectBans([], []), null, false, false, false)
    {
        Timer = new ChampionSelectTimer("PLANNING")
    };
    Assert(TimelineForSnapshot(planning) == "Declaring", "planning phase with open pick is declare phase");
}

static void AssertChampionSelectTimerAndPickrate()
{
    Assert(MainViewModel.FormatChampionSelectTimeLeft((ChampionSelectSession?)null) == "", "champion select timer hides without a session");
    Assert(MainViewModel.FormatChampionSelectTimeLeft(0) == "", "champion select timer hides at zero");
    Assert(MainViewModel.FormatChampionSelectTimeLeft(1_000) == "0:01", "champion select timer shows whole seconds");
    Assert(MainViewModel.FormatChampionSelectTimeLeft(90_000) == "1:30", "champion select timer formats minutes and seconds");
    Assert(MainViewModel.FormatChampionSelectTimeLeft(125_500) == "2:06", "champion select timer rounds partial seconds up");

    var session = new ChampionSelectSession(
        0,
        [[new ChampionSelectAction(0, 0, "ban", 0, false, true)]],
        [], [], new ChampionSelectBans([], []), null, false, false, false)
    {
        Timer = new ChampionSelectTimer("BAN_PICK", 45_000)
    };
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, new(AppPhase.ChampionSelect, null, null, session, null, null, [], [103], [], [], "select"));
    Assert(viewModel.ChampionSelectTimeLeft == "0:45", "champion select timer reads the LCU adjusted time left");
    Assert(viewModel.HasChampionSelectTimeLeft, "champion select timer is visible when the LCU provides a timer");

    var matches = new[]
    {
        new MatchHistoryEntry(103, "Ahri", "CLASSIC", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", PerkIds: [8128, 8005]),
        new MatchHistoryEntry(103, "Ahri", "CLASSIC", false, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", PerkIds: [8128])
    };
    SetPrivateField(viewModel, "_currentSummonerMatchSample", matches);
    viewModel.SelectedChampionTile = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);

    Assert(viewModel.IsChampionPickratePanelVisible, "5v5 champion select shows the Pickrate Sample panel");
    Assert(viewModel.ChampionPickrateStats.Count == 2, "Pickrate Sample lists each sampled rune once");
    Assert(viewModel.ChampionPickrateStats[0].Id == 8128, "Pickrate Sample ranks the most common rune first");
    Assert(viewModel.ChampionPickrateStats[0].Picks == 2, "Pickrate Sample counts rune appearances");
    Assert(viewModel.ChampionPickrateTitle.Contains("Ahri"), "Pickrate Sample title names the selected champion");
    Assert(viewModel.ChampionPickrateStats[0].Text.Contains("sampled matches"), "Pickrate Sample stays popularity-only");

    viewModel.SelectedChampionTile = null;
    Assert(!viewModel.IsChampionPickratePanelVisible, "Pickrate Sample panel hides without a selected champion");
}

static string TimelineFor(ILcuClient lcu)
{
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);
    return viewModel.ChampionSelectTimeline;
}

static void AssertFavoritesSortFirst()
{
    var viewModel = new MainViewModel(new FiveVFiveLcuClient(pickable: []), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    var originalCount = viewModel.Champions.Count;
    var favorite = viewModel.Champions[1];
    viewModel.SelectedChampionTile = favorite;
    viewModel.ToggleFavoriteCommand.Execute(null);

    Assert(viewModel.Champions[0] == favorite, "favorites sort before non-favorites");
    Assert(viewModel.Champions.Count == originalCount, "favorites do not hide non-favorites");
}

static void AssertQuickBansRespectAvailability()
{
    var viewModel = new MainViewModel(new FiveVFiveLcuClient(localBanInProgress: true, pickable: [103, 222], disabled: [222]), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectedChampionTile = viewModel.Champions.Single(tile => tile.Champion.ChampionId == 103);
    viewModel.ToggleQuickBanCommand.Execute(null);
    viewModel.SelectedChampionTile = viewModel.Champions.SingleOrDefault(tile => tile.Champion.ChampionId == 222);
    if (viewModel.SelectedChampionTile is not null)
    {
        viewModel.ToggleQuickBanCommand.Execute(null);
    }

    Assert(viewModel.QuickBanChampions.Select(tile => tile.Champion.ChampionId).SequenceEqual([103]), "quick bans only show available champions");
}

static void AssertTradeCommandsCallLcu()
{
    var lcu = new FiveVFiveLcuClient(trades: [new ChampionTradeRequest(7, "AVAILABLE", 2, 103)]);
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.AcceptTradeCommand.Execute(viewModel.TradeRequests[0]);
    viewModel.DeclineTradeCommand.Execute(viewModel.TradeRequests[0]);
    Thread.Sleep(100);

    Assert(lcu.AcceptedTradeId == 7, "accept trade calls LCU with trade id");
    Assert(lcu.DeclinedTradeId == 7, "decline trade calls LCU with trade id");
}

static void AssertChampionSelectLoadoutCommandsCallLcu()
{
    var lcu = new FiveVFiveLcuClient(runePages: [new RunePage(11, "Domination", true), new RunePage(22, "Resolve", false)]);
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.Phase == AppPhase.ChampionSelect, "champion select snapshot applies");
    WaitUntil(() => viewModel.HasRunePages, "rune pages load during champion select");
    viewModel.SelectedChampionSpell1 = viewModel.SummonerSpellOptions.Single(spell => spell.Id == 14);
    viewModel.SelectedChampionSpell2 = viewModel.SummonerSpellOptions.Single(spell => spell.Id == 4);
    Assert(viewModel.CanApplySummonerSpells, "spell apply is enabled with two distinct spells");
    viewModel.ApplySummonerSpellsCommand.Execute(null);
    WaitUntil(() => lcu.AppliedSpell1 == 14, "apply spells calls LCU");
    Assert(lcu.AppliedSpell2 == 4, "apply spells sends both spell ids");
    var page = viewModel.RunePages.Single(candidate => !candidate.IsCurrentPage);
    Assert(viewModel.CanApplyRunePage(page), "non-current rune page can be applied");
    viewModel.ApplyRunePageCommand.Execute(page);
    WaitUntil(() => lcu.SelectedRunePageId == page.Id, "apply rune page calls LCU");
    WaitUntil(() => viewModel.RunePages.Single(candidate => candidate.Id == page.Id).IsCurrentPage, "applied rune page becomes current");
    Assert(!viewModel.CanApplyRunePage(viewModel.RunePages.Single(candidate => candidate.Id == page.Id)), "current rune page is not re-applied");
}

static void AssertMatchDetailDeltasUseRecentAverage()
{
    var first = new MatchHistoryEntry(103, "Ahri", "CLASSIC", true, 10, 2, 5, 200, 12000, 20000, 1, 4, 14, [], "30:00", "Recent");
    var second = new MatchHistoryEntry(103, "Ahri", "CLASSIC", false, 2, 8, 2, 100, 8000, 10000, 1, 4, 14, [], "30:00", "Recent");
    var averages = MatchAverageCalculator.Average([first, second]);
    Assert(Math.Abs(averages.Kda - 4) < 0.0001, "recent KDA average uses each match ratio");
    Assert(averages.CreepScore == 150 && averages.GoldEarned == 10000 && averages.DamageDealt == 15000, "recent averages cover CS, gold, and damage");
    var deltas = MatchAverageCalculator.Deltas(first, averages);
    Assert(deltas.Count == 4, "match detail exposes four metric deltas");
    var kda = deltas.Single(delta => delta.Label == "KDA");
    Assert(kda.IsHigher && kda.DeltaText == "+3.50", "KDA delta compares against the recent average");
    Assert(kda.DisplayText.Contains("vs your avg 4.00"), "delta text names the recent average");
    Assert(deltas.Single(delta => delta.Label == "CS").Delta == 50, "CS delta compares against the recent average");
    Assert(deltas.Single(delta => delta.Label == "Gold").Delta == 2000, "gold delta compares against the recent average");
    Assert(deltas.Single(delta => delta.Label == "Damage").Delta == 5000, "damage delta compares against the recent average");
    var detail = ProfileMatchViewModel.From(first, new Dictionary<int, ChampionTileViewModel>(), [], averages);
    Assert(detail.HasDeltas && detail.Deltas.Count == 4, "match detail view model carries the deltas");
    Assert(MatchAverageCalculator.Deltas(first, new MatchAverages(0, 0, 0, 0, 0)).Count == 0, "no delta without a sample");
}

static void AssertStartWithWindowsPersistsAndRegisters()
{
    var store = TempPreferences();
    var startup = new FakeStartupRegistration();
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), store, startup);
    Assert(!viewModel.StartWithWindows, "start with Windows defaults off");
    viewModel.StartWithWindows = true;
    Assert(startup.Enabled && startup.ApplyCount == 1, "enabling start with Windows registers startup");
    Assert(store.Load().StartWithWindows, "enabled start with Windows persists as a local preference");
    Assert(viewModel.LastCommandResult == "Start with Windows enabled", "enabling start with Windows reports success");
    viewModel.StartWithWindows = false;
    Assert(!startup.Enabled && startup.ApplyCount == 2, "disabling start with Windows unregisters startup");
    Assert(!store.Load().StartWithWindows, "disabled start with Windows persists as a local preference");
}

static void AssertMatchAwardsRankAllPlayers()
{
    var participants = MatchHistoryTestData.ProfileMatchParticipants();
    var awards = MatchAwardScorer.Score(participants);

    Assert(awards.Count == 10, "match awards rank every participant");
    Assert(awards[0].Kind == "MVP" && awards[0].Rank == 1, "top score is MVP");
    Assert(awards[1].Kind == "SVP" && awards[1].Rank == 2, "second score is SVP");
    Assert(awards[2].Kind == "Top 3" && awards[2].Rank == 3, "third score is Top 3");
    Assert(awards.Last().Kind == "Top 10" && awards.Last().Rank == 10, "last participant is Top 10");
    Assert(awards.Zip(awards.Skip(1)).All(pair => pair.First.Score >= pair.Second.Score), "match awards are sorted by score");
    var tile = new ChampionTileViewModel(new Champion(awards[0].Player.ChampionId, "Icon Champ", "", [], ""));
    tile.Icon = TinyBitmap();
    var awardViewModel = MatchAwardViewModel.From(awards[0], new Dictionary<int, ChampionTileViewModel> { [tile.Champion.ChampionId] = tile });
    Assert(awardViewModel.HasChampionIcon, "match detail award exposes champion avatar");
    Assert(MatchAwardScorer.Score([]).Count == 0, "empty match participants do not create awards");
    Assert(MatchAwardScorer.Score([participants[0]]).Count == 0, "single participant does not create MVP");
    Assert(MatchAwardScorer.Score([participants[0] with { TeamId = 0 }]).Count == 0, "missing team data does not create awards");
}

static void AssertCurrentSummonerProfileOpensAndBackReturnsHome()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(hasLobby: false), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.OpenCurrentSummonerProfileCommand.Execute(null);
    Thread.Sleep(100);

    Assert(viewModel.IsProfileScreen, "current summoner click opens profile screen");
    Assert(viewModel.SelectedProfile?.Name == "Local#NA1", "current summoner profile uses current summoner data");
    Assert(viewModel.ProfileMatches.Count == 2, "current summoner profile loads match history");
    Assert(viewModel.ProfileMatches[0].Champion == "Ahri", "match history resolves champion name");
    Assert(viewModel.ProfileMatches[0].EconomyLine.Contains("CS 184"), "match history shows creep score");
    Assert(viewModel.ProfileMatches[0].CombatLine.Contains("Damage 28,600"), "match history shows champion damage");
    Assert(viewModel.ProfileMatches[0].Items.Any(item => item.Id == 6655), "match history shows item ids");
    Assert(viewModel.ProfileMatches[0].ViewerAward?.Kind == "MVP", "match history row exposes viewer award badge");
    Assert(viewModel.ProfileMatches[0].Awards.Count == 10, "match detail contains every ranked participant");
    Assert(viewModel.ProfileMatches[0].Awards[0].Team == "Team 100", "match detail rank includes team");
    Assert(viewModel.ProfileMatches[0].Awards[0].Result == "Win", "match detail rank includes result");
    Assert(viewModel.ProfileMatches[0].AwardGroups.Select(group => group.Title).SequenceEqual(["Teammates", "Enemies"]), "match detail splits awards by side");
    Assert(viewModel.ProfileMatches[0].AwardGroups.Sum(group => group.Awards.Count) == 10, "match detail side split keeps every participant");

    viewModel.BackCommand.Execute(null);
    Assert(viewModel.IsHomeScreen, "profile back returns home");
}

static void AssertProfileMatchDetailExpandsOneAtATime()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(hasLobby: false), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.OpenCurrentSummonerProfileCommand.Execute(null);
    Thread.Sleep(100);
    var first = viewModel.ProfileMatches[0];
    var second = viewModel.ProfileMatches[1];

    viewModel.ToggleProfileMatchCommand.Execute(first);
    Assert(first.IsExpanded, "clicking match opens match detail");
    Assert(!second.IsExpanded, "other match stays collapsed");
    viewModel.OpenProfileMatchDetailCommand.Execute(first);
    Assert(viewModel.IsProfileMatchDetailOpen, "detail button opens match detail overlay");
    Assert(viewModel.ProfileMatchDetail?.Awards.Count == 10, "match detail overlay shows ranked participants");
    viewModel.CloseProfileMatchDetailCommand.Execute(null);
    Assert(!viewModel.IsProfileMatchDetailOpen, "match detail overlay closes");

    viewModel.ToggleProfileMatchCommand.Execute(second);
    Assert(!first.IsExpanded, "opening another match closes previous detail");
    Assert(second.IsExpanded, "second match opens detail");

    viewModel.ToggleProfileMatchCommand.Execute(second);
    Assert(!second.IsExpanded, "clicking open match closes detail");
}

static void AssertArenaMatchDetailGroupsByPlacementTeams()
{
    var entry = new MatchHistoryEntry(
        103,
        "Ahri",
        "Arena",
        true,
        7,
        2,
        11,
        184,
        12400,
        28600,
        2,
        4,
        14,
        [],
        "15:00",
        "Recent",
        Participants:
        [
            new("local-puuid", "Local#NA1", 1, true, 103, "Champion 103", 7, 2, 11, 184, 12400, 28600, 2, 1),
            new("mate", "Mate", 1, true, 22, "Champion 22", 4, 4, 10, 160, 10300, 18000, 1, 1),
            new("enemy-a", "Enemy A", 2, false, 64, "Champion 64", 10, 5, 6, 210, 13800, 31200, 3, 2),
            new("enemy-b", "Enemy B", 2, false, 16, "Champion 16", 1, 7, 18, 44, 7800, 9200, 1, 2)
        ]);

    var viewModel = ProfileMatchViewModel.From(entry, new Dictionary<int, ChampionTileViewModel>(), []);

    Assert(viewModel.IsArena, "Arena match detail detects Arena queue");
    Assert(viewModel.AwardGroups.Select(group => group.Title).SequenceEqual(["Rank 1 - Team 1", "Rank 2 - Team 2"]), "Arena match detail groups by placement team");
    Assert(viewModel.AwardGroups.All(group => group.Awards.Count == 2), "Arena match detail keeps duo teams together");
}

static void AssertLobbyRendersFromSnapshot()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(viewModel.CurrentLobby == "Normal Draft 5v5 - 2 members", "ready screen renders lobby queue and member count");
    Assert(viewModel.LobbyMembers.Count == 2, "ready screen renders lobby members");
    Assert(viewModel.LobbyMembers[0].Name == "Local#NA1", "lobby member row shows Riot ID");
    Assert(viewModel.LobbyMembers[0].Badges.Contains("You"), "lobby member row marks local player");
    Assert(viewModel.LobbyMembers[0].Badges.Contains("Leader"), "lobby member row marks leader");
}

static void AssertLobbyPayloadLoadsEmbeddedMembers()
{
    const string json = """
        {
          "gameConfig": { "queueId": 400, "gameMode": "CLASSIC" },
          "members": [
            {
              "summonerId": 1,
              "summonerName": "Local",
              "gameName": "Local",
              "tagLine": "NA1",
              "isLeader": true,
              "teamPosition": "middle"
            }
          ]
        }
        """;

    var lobby = JsonSerializer.Deserialize<LobbyState>(json)!;
    Assert(lobby.Members?.Single().Name == "Local#NA1", "lobby payload loads embedded members");
}

static void AssertSwiftplayLobbyPayloadLoadsSlotsAndRestrictions()
{
    const string json = """
        {
          "canStartActivity": true,
          "gameConfig": { "queueId": 480, "gameMode": "SWIFTPLAY", "showQuickPlaySlotSelection": true },
          "members": [
            {
              "summonerId": 1,
              "summonerName": "",
              "summonerIconId": 7147,
              "isLeader": true,
              "ready": true,
              "playerSlots": [
                { "championId": 64, "positionPreference": "JUNGLE" },
                { "championId": 86, "positionPreference": "TOP" }
              ]
            }
          ],
          "restrictions": [
            { "restrictionCode": "QPPlayerScarcePositionCoverageRestriction" }
          ]
        }
        """;

    var lobby = JsonSerializer.Deserialize<LobbyState>(json)!;
    Assert(lobby.IsSwiftplay, "Swiftplay lobby payload is detected");
    Assert(lobby.BlocksSwiftplayMatchmaking, "Swiftplay restrictions block matchmaking");
    Assert(lobby.Members?.Single().PlayerSlots?.Select(slot => slot.PositionPreference).SequenceEqual(["JUNGLE", "TOP"]) == true,
        "Swiftplay lobby payload loads player slots");
    var enriched = lobby.Members!.Single().WithProfile(new SummonerProfile(1, "Local", "Local", "NA1", 616, 7147, "local-puuid"));
    Assert(enriched.Name == "Local#NA1", "blank lobby member can be enriched from profile data");
}

static void AssertNoLobbyDoesNotBreakReadyScreen()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectModeGroupCommand.Execute("ARAM");
    Assert(viewModel.IsReadyScreen, "ready screen opens without lobby");
    Assert(viewModel.CurrentLobby == "No lobby", "missing lobby shows no lobby");
    Assert(viewModel.LobbyMembers.Count == 0, "missing lobby has no members");
    Assert(!viewModel.HasGameModeSetup, "missing lobby has no generated game mode setup");
}

static void AssertLobbyMemberProfileUsesSharedProfile()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.CheckProfileCommand.Execute(viewModel.LobbyMembers[1]);
    Thread.Sleep(100);

    Assert(viewModel.IsProfileScreen, "lobby member check profile opens profile screen");
    Assert(viewModel.SelectedProfile?.Name == "Friend#EUW", "lobby member profile loads selected member");
    Assert(viewModel.SelectedProfile?.Ranked.Contains("GOLD") == true, "lobby member profile includes ranked summary");
    Assert(viewModel.ProfileMatches.Count == 2, "lobby member profile includes match history");
}

static void AssertRankedFailureStillOpensProfile()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(rankedFails: true), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.CheckProfileCommand.Execute(viewModel.LobbyMembers[1]);
    Thread.Sleep(100);

    Assert(viewModel.IsProfileScreen, "ranked failure still opens profile screen");
    Assert(viewModel.SelectedProfile?.Name == "Friend#EUW", "ranked failure keeps basic profile");
    Assert(viewModel.SelectedProfile?.Ranked == "Ranked unavailable", "ranked failure uses fallback text");
}

static void AssertAddFriendUsesRiotId()
{
    var lcu = new ProfileLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.AddFriendCommand.Execute(viewModel.LobbyMembers[1]);
    Thread.Sleep(100);

    Assert(lcu.FriendRequest == "Friend#EUW", "add friend sends Riot ID to LCU");
}

static void AssertAddFriendDisabledWithoutRiotIdOrForLocalPlayer()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(!viewModel.LobbyMembers[0].CanAddFriend, "add friend is disabled for local player");
    Assert(!new LobbyMemberViewModel(new LobbyMember(9, "NoTag", "NoTag", null, null, null, null, null, false, false, null, null, null), false).CanAddFriend,
        "add friend is disabled without Riot ID");
}

static void AssertExistingLobbyShowsGlobalLobbyButton()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(viewModel.IsHomeScreen, "existing lobby does not force ready screen");
    Assert(viewModel.HasCurrentLobby, "existing lobby shows global lobby button");
    viewModel.OpenCurrentLobbyCommand.Execute(null);
    Assert(viewModel.IsReadyScreen, "global lobby button opens ready screen");
}

static void AssertSwiftplayRestrictionBlocksMatchmaking()
{
    var lcu = new SwiftplayLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.CurrentLobby.StartsWith("Swiftplay", StringComparison.Ordinal), "Swiftplay lobby snapshot loads");

    viewModel.StartMatchmakingCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.StartedMatchmaking == false, "Swiftplay restriction prevents matchmaking call");
    Assert(viewModel.LastCommandResult.Contains("Swiftplay needs valid Quickplay champion/position slots"), "Swiftplay restriction is readable");
}

static void AssertBlankLobbyMemberNameCanUseProfileData()
{
    var viewModel = new MainViewModel(new SwiftplayLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(viewModel.CurrentLobby == "Swiftplay - 1 member", "Swiftplay lobby uses catalog label");
    Assert(viewModel.LobbyMembers[0].Name == "Local#NA1", "blank lobby member name uses enriched profile data");
    Assert(viewModel.LobbyMembers[0].IconId == 7147, "lobby member keeps summoner icon id");
    Assert(viewModel.LobbyMembers[0].Position == "JUNGLE, TOP", "Swiftplay row shows slot positions");
}

static void AssertPollingPolicyUsesScreenAndPhase()
{
    Assert(MainViewModel.PollingDelayFor(AppPhase.WaitingForLeagueClient, "Home", false) == TimeSpan.FromSeconds(3), "waiting polls every 3s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.Error, "Home", false) == TimeSpan.FromSeconds(3), "error polls every 3s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.Connected, "Home", false) == TimeSpan.FromSeconds(8), "connected home without lobby polls every 8s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.Connected, "Ready", true) == TimeSpan.FromSeconds(2), "ready lobby polls every 2s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.ReadyCheck, "Ready", true) == TimeSpan.FromSeconds(1), "ready check polls every 1s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.ChampionSelect, "ChampionSelect", false) == TimeSpan.FromSeconds(1), "champion select polls every 1s");
    Assert(MainViewModel.PollingDelayFor(AppPhase.ReadyCheck, "Profile", true) == TimeSpan.FromSeconds(1), "profile over ready check keeps urgent polling");
    Assert(MainViewModel.PollingDelayFor(AppPhase.ChampionSelect, "Profile", true) == TimeSpan.FromSeconds(1), "profile over champion select keeps urgent polling");
    Assert(MainViewModel.PollingDelayFor(AppPhase.Connected, "Profile", true) == TimeSpan.FromSeconds(8), "profile over non-urgent phase polls every 8s");
}

static void AssertReadyCheckAlertTransitionsDoNotSpam()
{
    Assert(App.ShouldShowReadyCheckAlert(AppPhase.Connected, AppPhase.ReadyCheck), "entering ready check triggers alert");
    Assert(!App.ShouldShowReadyCheckAlert(AppPhase.ReadyCheck, AppPhase.ReadyCheck), "polling during ready check does not repeat alert");
    Assert(App.ShouldClearReadyCheckAlert(AppPhase.ReadyCheck, AppPhase.ChampionSelect), "leaving ready check clears alert");
    Assert(!App.ShouldClearReadyCheckAlert(AppPhase.ChampionSelect, AppPhase.ChampionSelect), "non-ready transitions do not clear alert repeatedly");
}

static void AssertDiagnosticInfoLoggingIsOptIn()
{
    Assert(!LocalDiagnosticLog.IsInfoEnabled(null), "diagnostic info logging defaults off");
    Assert(!LocalDiagnosticLog.IsInfoEnabled("true"), "diagnostic info logging only accepts explicit opt-in");
    Assert(LocalDiagnosticLog.IsInfoEnabled("1"), "diagnostic info logging accepts env opt-in");
}

static void AssertPreferencesSaveRoundTrips()
{
    var path = Path.Combine(Path.GetTempPath(), $"pickwise-prefs-{Guid.NewGuid():N}.json");
    try
    {
        var store = new ChampionPreferenceStore(path);
        store.Save(new ChampionPreferences { Favorites = [103], QuickplaySpell1 = 6 });
        Assert(store.Load().Favorites.SequenceEqual([103]), "preferences round-trip through disk");
        Assert(!File.Exists(path + ".tmp"), "preference save leaves no temp file behind");
    }
    finally
    {
        File.Delete(path);
    }
}

static void AssertLobbyRowsAreReused()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, LobbySnapshot(ready: false, leader: true, iconId: 12, position: "top"));
    var row = viewModel.LobbyMembers[0];
    row.Icon = TinyBitmap();

    ApplySnapshot(viewModel, LobbySnapshot(ready: false, leader: true, iconId: 12, position: "top"));

    Assert(ReferenceEquals(row, viewModel.LobbyMembers[0]), "same lobby member reuses row view model");
    Assert(viewModel.LobbyMembers[0].Icon is not null, "reused lobby row keeps loaded icon");
}

static void AssertLobbyRowsUpdateInPlace()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, LobbySnapshot(ready: false, leader: false, iconId: 12, position: "top"));
    var row = viewModel.LobbyMembers[0];

    ApplySnapshot(viewModel, LobbySnapshot(ready: true, leader: true, iconId: 12, position: "middle"));

    Assert(ReferenceEquals(row, viewModel.LobbyMembers[0]), "changed lobby member data updates existing row");
    Assert(viewModel.LobbyMembers[0].Badges.Contains("Leader"), "updated row shows leader badge");
    Assert(viewModel.LobbyMembers[0].Badges.Contains("Ready"), "updated row shows ready badge");
    Assert(viewModel.LobbyMembers[0].Position == "middle", "updated row shows new position");
}

static void AssertSummonerIconLoadsAreDeduped()
{
    var requests = 0;
    var gate = new TaskCompletionSource();
    var cache = new SummonerIconCache(new LocalDiagnosticLog(), async (_, _) =>
    {
        requests++;
        await gate.Task;
        return null;
    });

    var first = cache.LoadAsync(7, CancellationToken.None);
    var second = cache.LoadAsync(7, CancellationToken.None);
    Assert(requests == 1, "same summoner icon only starts one load");
    gate.SetResult();
    Task.WaitAll(first, second);
}

static void AssertLcuModeCapabilitiesDriveModeList()
{
    var viewModel = new MainViewModel(new ModeAwareLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(viewModel.ModeGroups.Contains("Summoner's Rift"), "LCU modes include Summoner's Rift group");
    Assert(viewModel.ModeGroups.Contains("ARAM"), "LCU modes include ARAM group");
    Assert(viewModel.ModeGroups.Contains("TFT"), "LCU modes include TFT group");
    Assert(viewModel.ModeGroups.Contains("Custom"), "LCU modes include Custom group");
    Assert(!viewModel.VisibleModeGroups.Contains("Summoner's Rift"), "home secondary modes exclude featured Summoner's Rift card");
    Assert(!viewModel.VisibleModeGroups.Contains("ARAM"), "home secondary modes exclude featured ARAM card");
    Assert(viewModel.VisibleModeGroups.Contains("TFT"), "home secondary modes keep non-featured groups");
    viewModel.SelectModeGroupCommand.Execute("TFT");
    Assert(viewModel.GameModes.Any(mode => mode.IsTft), "TFT group shows TFT queues");
}

static void AssertLanePreferencesCanBeSaved()
{
    var lcu = new ModeAwareLcuClient(ModeAwareLcuClient.LaneLobby());
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.HasGameModeSetup, "lane lobby shows position selector");

    Assert(viewModel.IsPositionSelectorVisible, "lane lobby shows position selector");
    var setup = viewModel.GameModeSetupSections.Single();
    Assert(setup.Fields.Count(field => field.IsSelect) == 2, "lane setup generates lane select fields");
    Assert(setup.Actions.Single().CommandId == GameModeSetupCommandId.SaveLanePreferences, "lane setup uses lane command id");
    Assert(viewModel.SelectedPrimaryPosition == "TOP", "primary lane hydrates from lobby");
    Assert(viewModel.SelectedSecondaryPosition == "JUNGLE", "secondary lane hydrates from lobby");

    viewModel.SelectedPrimaryPosition = "MIDDLE";
    viewModel.SelectedSecondaryPosition = "UTILITY";
    viewModel.SavePositionsCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.SavedPositions == "MIDDLE/UTILITY", "save lane calls LCU position endpoint");
}

static void AssertQuickplaySetupIsDetectOnly()
{
    var viewModel = new MainViewModel(new ModeAwareLcuClient(ModeAwareLcuClient.QuickplayLobby()), new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.HasGameModeSetup, "quickplay lobby shows setup status");

    Assert(viewModel.IsQuickplaySetupVisible, "quickplay lobby shows setup status");
    Assert(viewModel.HasGameModeSetup, "quickplay lobby shows generated setup");
    var setup = viewModel.GameModeSetupSections.Single();
    Assert(setup.Fields.Any(field => field.IsText), "quickplay setup generates status text");
    Assert(setup.Fields.Any(field => field.IsRowList), "quickplay setup generates slot rows");
    Assert(setup.Fields.Any(field => field.IsToggle), "quickplay setup generates spell override toggle");
    Assert(setup.Fields.Count(field => field.IsSelect) == 2, "quickplay setup generates spell selects");
    Assert(setup.Actions.Any(action => action.CommandId == GameModeSetupCommandId.SaveQuickplaySlots), "quickplay setup uses quickplay command id");
    Assert(setup.Actions.Any(action => action.CommandId == GameModeSetupCommandId.SaveQuickplaySpellSettings), "quickplay setup uses spell settings command id");
    Assert(viewModel.LobbySetupStatus.Contains("Complete champion and lane setup in League Client"), "quickplay setup is detect-only");
    Assert(viewModel.QuickplaySlots.Count == 2, "quickplay slots are shown");
    Assert(viewModel.QuickplaySlots[0].Champion == "Lee Sin", "quickplay slot shows champion name");
    Assert(viewModel.QuickplaySlots[0].Position == "JUNGLE", "quickplay slot shows lane");
}

static void AssertGameModeSetupUsesWhitelistedCommands()
{
    Assert(GameModeSetupActionViewModel.IsWhitelisted(GameModeSetupCommandId.SaveLanePreferences), "lane setup command is whitelisted");
    Assert(GameModeSetupActionViewModel.IsWhitelisted(GameModeSetupCommandId.OpenQuickplaySlot), "open quickplay slot command is whitelisted");
    Assert(GameModeSetupActionViewModel.IsWhitelisted(GameModeSetupCommandId.SaveQuickplaySlots), "save quickplay slots command is whitelisted");
    Assert(GameModeSetupActionViewModel.IsWhitelisted(GameModeSetupCommandId.SaveQuickplaySpellSettings), "save quickplay spell settings command is whitelisted");
    Assert(!GameModeSetupActionViewModel.IsWhitelisted((GameModeSetupCommandId)999), "unknown setup command is rejected");
}

static void AssertQuickplayEditorSurvivesUnchangedPoll()
{
    var viewModel = new MainViewModel(new ModeAwareLcuClient(ModeAwareLcuClient.QuickplayLobby()), new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.QuickplaySlots.Count == 2, "quickplay slots load before editing");

    var slot = viewModel.QuickplaySlots[1];
    slot.SelectedChampionTile = viewModel.QuickplayChampionOptions.Single(champion => champion.Champion.ChampionId == 103);
    slot.SelectedPosition = "MIDDLE";
    ApplySnapshot(viewModel, ModeAwareLcuClient.QuickplayLobby());

    Assert(ReferenceEquals(slot, viewModel.QuickplaySlots[1]), "unchanged quickplay poll reuses editor row");
    Assert(viewModel.QuickplaySlots[1].SelectedChampionTile?.Champion.ChampionId == 103, "unchanged quickplay poll keeps pending champion selection");
    Assert(viewModel.QuickplaySlots[1].SelectedPosition == "MIDDLE", "unchanged quickplay poll keeps pending lane selection");
}

static void AssertQuickplayEditorFiltersByActiveLane()
{
    var lcu = new ModeAwareLcuClient(ModeAwareLcuClient.QuickplayLobby());
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.QuickplaySlots.Count == 2, "quickplay slots load before opening editor");

    var slot = viewModel.QuickplaySlots[1];
    viewModel.OpenQuickplaySlotCommand.Execute(slot);
    slot.SelectedPosition = "MIDDLE";

    Assert(viewModel.IsQuickplayEditorOpen, "quickplay slot opens editor");
    Assert(viewModel.ActiveQuickplaySlot == slot && slot.IsActive, "quickplay editor focuses clicked slot");
    Assert(viewModel.QuickplayChampions.Any(champion => champion.Champion.ChampionId == 103), "middle quickplay filter includes Ahri");
    Assert(viewModel.QuickplayChampions.All(champion => champion.Champion.ChampionId != 86), "middle quickplay filter excludes Garen");

    viewModel.SelectQuickplayChampionRoleCommand.Execute(viewModel.QuickplayChampionRoles.Single(role => role.Name == "Mage"));
    Assert(viewModel.QuickplayChampionRoles.Single(role => role.Name == "Mage").IsSelected, "quickplay role icon filter marks selected role");
    Assert(viewModel.QuickplayChampions.All(champion => champion.Champion.Tags.Contains("Mage")), "quickplay role icon filter narrows champion list");

    var ahri = viewModel.QuickplayChampions.Single(champion => champion.Champion.ChampionId == 103);
    viewModel.SelectQuickplayChampionCommand.Execute(ahri);
    Assert(slot.SelectedChampionTile == ahri, "quickplay champion picker updates active slot");
    Assert(lcu.SavedQuickplaySlots is null, "quickplay picker waits for explicit save");
}

static void AssertQuickplaySlotsCanBeSavedWithRecommendedRunes()
{
    var lcu = new ModeAwareLcuClient(ModeAwareLcuClient.QuickplayLobby());
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.QuickplaySlots.Count == 2, "quickplay slots load before saving");

    viewModel.QuickplaySlots[0].SelectedChampionTile = viewModel.QuickplayChampionOptions.Single(champion => champion.Champion.ChampionId == 64);
    viewModel.QuickplaySlots[0].SelectedPosition = "JUNGLE";
    viewModel.QuickplaySlots[1].SelectedChampionTile = viewModel.QuickplayChampionOptions.Single(champion => champion.Champion.ChampionId == 103);
    viewModel.QuickplaySlots[1].SelectedPosition = "MIDDLE";
    viewModel.SaveQuickplaySlotsCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.SavedQuickplaySlots?.Count == 2, "quickplay save puts both slots");
    Assert(lcu.RequestedPerks == "103/MIDDLE", "changed quickplay slot fetches recommended runes");
    Assert(lcu.SavedQuickplaySlots![0].SkinId == 64004, "unchanged quickplay slot preserves skin");
    Assert(lcu.SavedQuickplaySlots[0].Spell1 == 11UL && lcu.SavedQuickplaySlots[0].Spell2 == 4UL, "unchanged quickplay slot preserves spells");
    Assert(lcu.SavedQuickplaySlots[1].ChampionId == 103, "changed quickplay slot saves new champion");
    Assert(lcu.SavedQuickplaySlots[1].PositionPreference == "MIDDLE", "changed quickplay slot saves new lane");
    Assert(lcu.SavedQuickplaySlots[1].Perks == "{\"perkIds\":[8112],\"perkStyle\":8100,\"perkSubStyle\":8000}", "changed quickplay slot uses recommended runes");
    Assert(lcu.SavedQuickplaySlots[1].SkinId == 103000, "changed quickplay slot uses base skin");
    Assert(lcu.SavedQuickplaySlots[1].Spell1 == 14UL && lcu.SavedQuickplaySlots[1].Spell2 == 4UL, "non-jungle quickplay slot defaults to ignite flash");
}

static void AssertQuickplaySpellSettingsOverrideSavedSlots()
{
    var lcu = new ModeAwareLcuClient(ModeAwareLcuClient.QuickplayLobby());
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.QuickplaySlots.Count == 2, "quickplay slots load before spell settings save");

    viewModel.OpenSettingsCommand.Execute(null);
    viewModel.OverrideQuickplaySpells = true;
    viewModel.SelectedQuickplaySpell1 = viewModel.SummonerSpellOptions.Single(spell => spell.Id == 6UL);
    viewModel.SelectedQuickplaySpell2 = viewModel.SummonerSpellOptions.Single(spell => spell.Id == 4UL);
    viewModel.SaveSettingsCommand.Execute(null);
    viewModel.SaveQuickplaySlotsCommand.Execute(null);
    Thread.Sleep(100);

    Assert(!viewModel.IsSettingsOpen, "saving settings closes settings modal");
    Assert(lcu.SavedQuickplaySlots?.Count == 2, "quickplay spell override saves slots");
    Assert(lcu.SavedQuickplaySlots!.All(slot => slot.Spell1 == 6UL && slot.Spell2 == 4UL), "quickplay spell override replaces spells on every slot");
}

static void AssertCustomLobbyUsesModeCommand()
{
    var lcu = new ModeAwareLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectModeGroupCommand.Execute("Custom");
    viewModel.SelectedGameMode = viewModel.GameModes.Single(mode => mode.QueueId == 3110);
    viewModel.CreateLobbyCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.CreatedMode?.QueueId == 3110 && lcu.CreatedMode.IsCustom, "custom queue creates lobby with mode metadata");
}

static void AssertBotModesUseOwnGroup()
{
    var bot = new GameMode("Easy Bot", 880, Category: "VersusAi", GameModeCode: "SWIFTPLAY", Type: "RIOTSCRIPT_BOT");
    Assert(bot.DisplayGroup == "Co-op vs AI", "bot queues use their own group");
}

static void AssertLeaveLobbyCallsLcu()
{
    var lcu = new ModeAwareLcuClient(ModeAwareLcuClient.LaneLobby());
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    Assert(viewModel.CanLeaveLobby, "lobby enables leave command");
    viewModel.LeaveLobbyCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.LeftLobby, "leave lobby command calls LCU");
    Assert(viewModel.IsHomeScreen, "leave lobby returns to home screen");
}

static void AssertCreateLobbyRefreshesSnapshotImmediately()
{
    var lcu = new ModeAwareLcuClient();
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());
    Thread.Sleep(100);

    viewModel.SelectedGameMode = viewModel.GameModes.First(mode => mode.QueueId == 400);
    viewModel.CreateLobbyCommand.Execute(null);
    Thread.Sleep(100);

    Assert(lcu.SnapshotRequests >= 2, "create lobby refreshes snapshot immediately");
}

static LcuSnapshot LobbySnapshot(bool ready, bool leader, int iconId, string position)
{
    var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, iconId, "local-puuid");
    var lobby = new LobbyState(true, new LobbyGameConfig(400, "CLASSIC", false), null, null);
    LobbyMember[] members =
    [
        new(1, "Local", "Local", "NA1", "local-puuid", iconId, iconId, 30, leader, ready, position, null, null)
    ];

    return new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, members, [], [], [], "connected");
}

static void ApplySnapshot(MainViewModel viewModel, LcuSnapshot snapshot) =>
    typeof(MainViewModel).GetMethod("Apply", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .Invoke(viewModel, [snapshot]);

static Bitmap TinyBitmap() =>
    (Bitmap)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Bitmap));

static ChampionPreferenceStore TempPreferences() =>
    new(Path.Combine(Path.GetTempPath(), $"pickwise-test-{Guid.NewGuid():N}.json"));

static void AssertModeScreenNavigationWorks()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog());
    Assert(viewModel.IsHomeScreen, "starts on home screen");
    Assert(viewModel.SelectedGameMode?.Name == "Normal Draft 5v5", "Summoner's Rift defaults to 5v5 queue");
    Assert(viewModel.GameModes.Any(mode => mode.Name == "Swiftplay" && mode.QueueId == 480), "Summoner's Rift shows Swiftplay queue");

    viewModel.SelectModeGroupCommand.Execute("ARAM");
    Assert(viewModel.IsReadyScreen, "mode group selection opens ready screen");
    Assert(viewModel.GameModes.Count == 2, "ARAM group shows ARAM queues");
    Assert(viewModel.GameModes.All(mode => mode.QueueId is 450 or 2400), "ARAM group excludes Summoner's Rift queues");
    ApplySnapshot(viewModel, new(AppPhase.Connected, null, null, null, null, null, [], [], [], [], "connected"));
    Assert(viewModel.IsReadyScreen, "no-lobby polling does not reset chosen mode screen");

    viewModel.BackCommand.Execute(null);
    Assert(viewModel.IsHomeScreen, "back returns home outside forced LCU phases");

    viewModel.Phase = AppPhase.ReadyCheck;
    Assert(viewModel.IsReadyScreen, "ready check phase opens ready screen");
    Assert(!viewModel.IsFiveVFiveChampionSelectActionBarVisible, "champion select action bar stays hidden during ready check");
    viewModel.BackCommand.Execute(null);
    Assert(viewModel.IsReadyScreen, "back stays on ready screen during ready check");

    viewModel.Phase = AppPhase.ChampionSelect;
    Assert(viewModel.IsChampionSelectScreen, "champion select phase opens champion select screen");
    Assert(viewModel.IsFiveVFiveChampionSelectActionBarVisible, "champion select action bar appears during five-v-five champion select");
}

static void AssertActiveGameNavigationWorks()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    var activeGame = new ActiveGameState(
        new LiveGameStats("ARAM", 125, "Howling Abyss"),
        new LiveActivePlayer("Local", new LiveChampionStats(9), 1234, new LiveFullRunes([new LiveRune(8005, "Press the Attack")], new LiveRune(8128, "Dark Harvest"))),
        [
            new LivePlayer("Local", "Ahri", "ORDER", 9, new LiveScores(3, 1, 4, 42), []),
            new LivePlayer("Enemy", "Lux", "CHAOS", 8, new LiveScores(2, 2, 5, 38), [])
        ]);

    ApplySnapshot(viewModel, new(AppPhase.ActiveGame, null, null, null, new GameflowSession(null) { Phase = "InProgress" }, null, [], [], [], [], "in game", activeGame));
    Assert(viewModel.IsActiveGameScreen, "active game phase opens active game screen");
    Assert(viewModel.StatusCtaTitle == "Active Game", "active game has top status CTA");
    Assert(viewModel.ActiveGameTeammates.Count == 1, "active game groups local team");
    Assert(viewModel.ActiveGameEnemies.Count == 1, "active game groups enemy team");

    viewModel.OpenCurrentSummonerProfileCommand.Execute(null);
    viewModel.Screen = "Profile";
    ApplySnapshot(viewModel, new(AppPhase.ActiveGame, null, null, null, new GameflowSession(null) { Phase = "InProgress" }, null, [], [], [], [], "in game", activeGame));
    Assert(viewModel.IsProfileScreen, "active game polling does not pull user back from profile");
    viewModel.OpenStatusCommand.Execute(null);
    Assert(viewModel.IsActiveGameScreen, "status CTA returns to active game");
}

static void AssertPickrateUsesMatchHistoryPerks()
{
    var matches = new[]
    {
        new MatchHistoryEntry(103, "Ahri", "ARAM", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", PerkIds: [8128, 8005]),
        new MatchHistoryEntry(103, "Ahri", "ARAM", false, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", PerkIds: [8128]),
        new MatchHistoryEntry(238, "Zed", "ARAM", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", PerkIds: [8112])
    };
    var stats = MatchPickrateCalculator.FromPerks(matches, 103);
    Assert(stats[0].Id == 8128, "pickrate ranks common perks for the requested champion");
    Assert(stats.First(stat => stat.Id == 8128).Picks == 2, "pickrate counts perk appearances");
    Assert(stats.First(stat => stat.Id == 8128).Total == 2, "pickrate uses requested champion matches as denominator");
    Assert(stats.All(stat => stat.Id != 8112), "pickrate does not mix in another champion's rune sample");
}

static void AssertAugmentPickrateUsesCurrentSummonerAramMayhemMatches()
{
    var matches = new[]
    {
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11, 22, 11]),
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", false, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11, 33]),
        new MatchHistoryEntry(103, "Ahri", "ARAM", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [44]),
        new MatchHistoryEntry(238, "Zed", "ARAM Mayhem", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [55])
    };
    var stats = MatchPickrateCalculator.FromAugments(matches, 103);
    Assert(stats[0].Id == 11, "augment pickrate ranks common augments for requested ARAM Mayhem champion");
    Assert(stats.First(stat => stat.Id == 11).Picks == 2, "augment pickrate deduplicates one augment per match");
    Assert(stats.First(stat => stat.Id == 11).Total == 2, "augment pickrate denominator uses champion ARAM Mayhem matches with augment data");
    Assert(stats.All(stat => stat.Id is not 44 and not 55), "augment pickrate excludes other queues and champions");
}

static void AssertAramMayhemChampionSelectShowsAugmentPickrate()
{
    var matches = new[]
    {
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11, 22]),
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", false, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11])
    };
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, new AramLcuClient(localChampionId: 103, queueId: 2400, puuid: "local-puuid").GetSnapshotAsync(CancellationToken.None).Result);
    SetPrivateField(viewModel, "_currentSummonerMatchSample", matches);
    InvokePrivate(viewModel, "RefreshAramMayhemAugmentStats");

    Assert(viewModel.IsAramMayhemAugmentPanelVisible, "ARAM Mayhem selected champion shows augment sample panel");
    Assert(viewModel.AramMayhemAugmentStats[0].Id == 11, "ARAM Mayhem selected champion shows popular augment stats");

    SetPrivateField(viewModel, "_currentSummonerMatchSample", Array.Empty<MatchHistoryEntry>());
    SetPrivateField(viewModel, "_currentSummonerMatchSampleLoading", false);
    InvokePrivate(viewModel, "RefreshAramMayhemAugmentStats");
    Assert(viewModel.HasNoAramMayhemAugmentStats, "ARAM Mayhem selected champion shows empty augment sample state");
}

static void AssertAramMayhemLobbyShowsChampionHistory()
{
    var matches = new[]
    {
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11, 22]),
        new MatchHistoryEntry(103, "Ahri", "ARAM Mayhem", false, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [11]),
        new MatchHistoryEntry(222, "Jinx", "ARAM Mayhem", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [33]),
        new MatchHistoryEntry(238, "Zed", "ARAM", true, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", "Recent", AugmentIds: [44])
    };
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, AramMayhemLobbySnapshot());
    viewModel.OpenCurrentLobbyCommand.Execute(null);
    SetPrivateField(viewModel, "_currentSummonerMatchSample", matches);
    InvokePrivate(viewModel, "RefreshAramMayhemLobbyHistory");

    Assert(viewModel.IsAramMayhemLobbyHistoryVisible, "ARAM Mayhem lobby shows history panel");
    Assert(viewModel.IsAramMayhemChampionPoolSegment, "ARAM Mayhem lobby defaults to Champion Pool segment");
    Assert(viewModel.AramMayhemChampionSamples.Select(sample => sample.Champion.Champion.ChampionId).SequenceEqual([103, 222]), "ARAM Mayhem lobby groups champion history");
    Assert(viewModel.SelectedAramMayhemChampionSample?.Champion.Champion.ChampionId == 103, "ARAM Mayhem lobby selects most sampled champion");
    Assert(viewModel.AramMayhemLobbyAugmentStats[0].Id == 11, "ARAM Mayhem lobby shows augment stats for selected champion");
    Assert(viewModel.AramMayhemLobbyAugmentStats[0].Name.Length > 0, "ARAM Mayhem lobby shows augment names");

    viewModel.SelectAramMayhemChampionSampleCommand.Execute(viewModel.AramMayhemChampionSamples[1]);
    Assert(viewModel.SelectedAramMayhemChampionSample?.Champion.Champion.ChampionId == 222, "ARAM Mayhem lobby lets player select another sampled champion");
    Assert(viewModel.IsAramMayhemAugmentsSegment, "selecting a champion opens Augments segment");
    Assert(viewModel.AramMayhemLobbyAugmentStats[0].Id == 33, "ARAM Mayhem lobby refreshes augment stats after champion selection");
    viewModel.SelectAramMayhemLobbySegmentCommand.Execute("Champion Pool");
    Assert(viewModel.IsAramMayhemChampionPoolSegment, "ARAM Mayhem lobby can return to Champion Pool segment");

    ApplySnapshot(viewModel, ModeAwareLcuClient.LaneLobby());
    Assert(!viewModel.IsAramMayhemLobbyHistoryVisible, "non-ARAM Mayhem lobby hides history panel");
}

static void AssertAramMayhemHomeUsesParticipantsFromCurrentMatches()
{
    var matches = new[]
    {
        new MatchHistoryEntry(
            103,
            "Ahri",
            "ARAM Mayhem",
            true,
            1,
            1,
            1,
            10,
            1000,
            1000,
            1,
            4,
            14,
            [],
            "10:00",
            "Recent",
            Participants:
            [
                new("local-puuid", "Local#NA1", 1, true, 103, "Champion 103", 1, 1, 1, 10, 1000, 1000, 1, 1, [11, 22]),
                new("seen-player", "Seen Player", 2, false, 222, "Champion 222", 2, 2, 2, 20, 2000, 2000, 1, 2, [33]),
                new("seen-1", "Seen 1", 3, false, 1, "Champion 1", 1, 1, 1, 10, 1000, 1000, 1, 3, [34]),
                new("seen-2", "Seen 2", 4, false, 2, "Champion 2", 1, 1, 1, 10, 1000, 1000, 1, 4, [35]),
                new("seen-3", "Seen 3", 5, false, 3, "Champion 3", 1, 1, 1, 10, 1000, 1000, 1, 5, [36]),
                new("seen-4", "Seen 4", 6, false, 4, "Champion 4", 1, 1, 1, 10, 1000, 1000, 1, 6, [37]),
                new("seen-5", "Seen 5", 7, false, 5, "Champion 5", 1, 1, 1, 10, 1000, 1000, 1, 7, [38]),
                new("seen-6", "Seen 6", 8, false, 6, "Champion 6", 1, 1, 1, 10, 1000, 1000, 1, 8, [39]),
                new("seen-7", "Seen 7", 9, false, 7, "Champion 7", 1, 1, 1, 10, 1000, 1000, 1, 9, [40]),
                new("seen-8", "Seen 8", 10, false, 8, "Champion 8", 1, 1, 1, 10, 1000, 1000, 1, 10, [41]),
                new("seen-9", "Seen 9", 11, false, 9, "Champion 9", 1, 1, 1, 10, 1000, 1000, 1, 11, [42]),
                new("seen-10", "Seen 10", 12, false, 10, "Champion 10", 1, 1, 1, 10, 1000, 1000, 1, 12, [43]),
                new("seen-11", "Seen 11", 13, false, 11, "Champion 11", 1, 1, 1, 10, 1000, 1000, 1, 13, [45])
            ]),
        new MatchHistoryEntry(
            238,
            "Zed",
            "ARAM",
            true,
            1,
            1,
            1,
            10,
            1000,
            1000,
            1,
            4,
            14,
            [],
            "10:00",
            "Recent",
            Participants:
            [
                new("ignored", "Ignored", 1, true, 238, "Champion 238", 1, 1, 1, 10, 1000, 1000, 1, 1, [44])
            ])
    };
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    SetPrivateField(viewModel, "_currentSummonerMatchSample", matches);
    InvokePrivate(viewModel, "RefreshAramMayhemGlobalStats");

    Assert(viewModel.AramMayhemGlobalChampionStats.Count == 13, "ARAM Mayhem home champion tier does not cap participant champions");
    Assert(viewModel.AramMayhemGlobalChampionStats.Select(stat => stat.Champion.Champion.ChampionId).Contains(222), "ARAM Mayhem home champion tier counts participants from current player's matches");
    Assert(viewModel.AramMayhemGlobalAugmentStats.Any(stat => stat.Id == 11), "ARAM Mayhem home augment tier uses participant augments");

    viewModel.SelectAramMayhemGlobalChampionCommand.Execute(viewModel.AramMayhemGlobalChampionStats.Single(stat => stat.Champion.Champion.ChampionId == 222));
    Assert(viewModel.AramMayhemGlobalAugmentStats.Single().Id == 33, "ARAM Mayhem home champion selection filters augment tier");
}

static void AssertAramMayhemAugmentCatalogFailureDoesNotRetryUntilRestart()
{
    var matches = new[]
    {
        new MatchHistoryEntry(
            103,
            "Ahri",
            "ARAM Mayhem",
            true,
            1,
            1,
            1,
            10,
            1000,
            1000,
            1,
            4,
            14,
            [],
            "10:00",
            "Recent",
            Participants:
            [
                new("local-puuid", "Local#NA1", 1, true, 103, "Champion 103", 1, 1, 1, 10, 1000, 1000, 1, 1, [999999])
            ])
    };
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    SetPrivateField(viewModel, "_aramMayhemAugmentCatalogLoadAttempted", true);
    SetPrivateField(viewModel, "_currentSummonerMatchSample", matches);

    InvokePrivate(viewModel, "RefreshAramMayhemGlobalStats");

    Assert(viewModel.AramMayhemGlobalAugmentStats.Single().Name == "Augment 999999", "ARAM Mayhem augment catalog failure keeps fallback names");
    Assert(!GetPrivateField<bool>(viewModel, "_aramMayhemAugmentCatalogLoading"), "ARAM Mayhem augment catalog failure does not retry until restart");
}

static void AssertAramMayhemAugmentMarkupFormatsMultipliers()
{
    var values = new Dictionary<string, double[]>
    {
        ["PercentPen"] = [0.15000000596046448],
        ["CooldownRefund"] = [1.25]
    };

    var thread = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "CleanMarkup",
        "Gain @PercentPen*100@% <armorPen>%i:scaleAPen% Armor Penetration</armorPen> and <magicPen>%i:scaleMPen% Magic Penetration</magicPen>.",
        values);
    var mystic = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "CleanMarkup",
        "{{ Item_Keyword_OnHit }} reduce cooldowns by @CooldownRefund@ seconds and @Missing@.",
        values);
    var purist = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "CleanMarkup",
        "Convert all of your bonus attack speed[/stat] into ability haste[/stat] at a rate of 0.65 ability haste[/stat] per 1% bonus attack speed[/stat].",
        values);
    var scopier = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "KnownDescription",
        "Scopier Weapons");
    var iconKey = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "IconKey",
        "/lol-game-data/assets/ASSETS/UX/Cherry/Augments/Icons/MysticPunch_small.png");

    Assert(thread == "Gain 15% Armor Penetration and Magic Penetration.", "ARAM Mayhem augment markup formats multiplier placeholders");
    Assert(mystic == "On-hit effects reduce cooldowns by 1.25 seconds and .", "ARAM Mayhem augment markup formats simple placeholders and removes missing values");
    Assert(purist == "Convert all of your bonus attack speed into ability haste at a rate of 0.65 ability haste per 1% bonus attack speed.", "ARAM Mayhem augment markup removes stat closing tags");
    Assert(scopier == "Gain Attack Range.", "ARAM Mayhem augment markup has fallback for known missing detail rows");
    Assert(iconKey == "mysticpunch", "ARAM Mayhem augment details can match by icon filename");
}

static void AssertAramMayhemAugmentDescriptionParsesAramMayhemPage()
{
    var html = """
        <astro-island props="{&quot;description&quot;:[0,&quot;&lt;font color=#F0C200&gt;QUEST:&lt;/font&gt; Hit enemy Champions with your chosen ability the required number of times.&lt;br&gt;&lt;br&gt;&lt;font color=#F0C200&gt;REWARD:&lt;/font&gt; Fire additional missiles per Quest Level.&quot;]}"></astro-island>
        """;
    var description = InvokeStaticPrivate<string>(
        typeof(AramMayhemAugmentCatalog),
        "DescriptionFromAramMayhemPage",
        html);

    Assert(description.Contains("QUEST:"), "ARAMMayhem fallback keeps font text");
    Assert(description.Contains("REWARD:"), "ARAMMayhem fallback keeps reward text");
    Assert(!description.Contains("<font"), "ARAMMayhem fallback removes escaped HTML tags");
    Assert(!description.Contains("<br>"), "ARAMMayhem fallback removes escaped line break tags");
}

static void AssertStableAramMayhemAugmentsDoNotReplaceRows()
{
    IReadOnlyList<AramMayhemAugmentSampleViewModel> current =
    [
        new(1, "Blade Waltz", 2, 4),
        new(2, "Mystic Punch", 1, 4)
    ];
    IReadOnlyList<AramMayhemAugmentSampleViewModel> same =
    [
        new(1, "Blade Waltz", 2, 4),
        new(2, "Mystic Punch", 1, 4)
    ];
    IReadOnlyList<AramMayhemAugmentSampleViewModel> renamed =
    [
        new(1, "Blade Waltz", 2, 4),
        new(2, "Augment 2", 1, 4)
    ];

    var stable = InvokeStaticPrivate<IReadOnlyList<AramMayhemAugmentSampleViewModel>>(
        typeof(MainViewModel),
        "StableAugmentStats",
        current,
        same);
    var changed = InvokeStaticPrivate<IReadOnlyList<AramMayhemAugmentSampleViewModel>>(
        typeof(MainViewModel),
        "StableAugmentStats",
        current,
        renamed);

    Assert(ReferenceEquals(stable, current), "unchanged ARAM Mayhem augment polling preserves hovered rows");
    Assert(ReferenceEquals(changed, renamed), "changed ARAM Mayhem augment polling replaces rows");
}

static LcuSnapshot AramMayhemLobbySnapshot()
{
    var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
    var local = new LobbyMember(1, "Local", "Local", "NA1", "local-puuid", 11, 11, 30, true, true, null, null, null);
    var lobby = new LobbyState(true, new LobbyGameConfig(2400, "ARAM"), [local], null)
    {
        LocalMember = local
    };
    return new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, [local], [], [], [], "connected");
}

static void SetPrivateField(object target, string name, object value) =>
    target.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .SetValue(target, value);

static T GetPrivateField<T>(object target, string name) =>
    (T)target.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .GetValue(target)!;

static void InvokePrivate(object target, string name) =>
    target.GetType().GetMethod(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .Invoke(target, []);

static T InvokeStaticPrivate<T>(Type type, string name, params object[] parameters) =>
    (T)type.GetMethod(name, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!
        .Invoke(null, parameters)!;

static void AssertGameModeIconCachePathWorks()
{
    Assert(GameModeIconCache.CacheDirectory.Contains("game-mode-icons"), "game mode icons use their own cache directory");
    Assert(GameModeIconCache.LcuCacheKey(453, "JADE", "/lol-game-data/assets/jade.png")
        != GameModeIconCache.LcuCacheKey(11, "CLASSIC", "/lol-game-data/assets/jade.png"), "LCU map icon cache separates map and mode");
}

static string TimelineForSnapshot(ChampionSelectSession session)
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, new(AppPhase.ChampionSelect, null, null, session, null, null, [], [103], [], [], "select"));
    return viewModel.ChampionSelectTimeline;
}

static void AssertLoLClassicQueueFixture()
{
    var queue = JsonSerializer.Deserialize<LcuQueue>("""
        {
          "id": 4310,
          "name": "",
          "shortName": "Classic",
          "category": "PvP",
          "gameSelectModeGroup": "kJade",
          "gameMode": "JADE",
          "type": "NORMAL",
          "mapId": 453,
          "showPositionSelector": true,
          "hidePlayerPosition": true,
          "isEnabled": true,
          "isVisible": true,
          "queueAvailability": "Available",
          "maximumParticipantListSize": 5,
          "areFreeChampionsAllowed": true
        }
        """)!.ToGameMode();

    Assert(queue.Name == "LoL Classic" && queue.Label == "LoL Classic", "4310 gets stable LoL Classic label");
    Assert(queue.DisplayGroup == "LoL Classic" && queue.MapId == 453 && queue.GameModeCode == "JADE", "4310 gets its own mode group and map");
    Assert(!queue.ShowPositionSelector && queue.HidePlayerPosition, "4310 respects hidden position metadata");

    var runtimeQueue = new GameMode("Classic runtime", 3262, ModeGroup: "kJade", GameModeCode: "JADE", MapId: 453);
    Assert(!runtimeQueue.IsLoLClassic && runtimeQueue.IsJadeMode && runtimeQueue.Label == "Classic runtime", "runtime Classic queue keeps its own label");
}

static void AssertGameflowClassicFixture()
{
    var session = JsonSerializer.Deserialize<GameflowSession>("""
        {
          "phase": "ChampSelect",
          "gameData": {
            "queue": { "id": 4310, "queueId": 4310, "gameMode": "JADE", "mapId": 453 },
            "map": { "id": 453, "name": "LoL Classic", "gameMode": "JADE", "assets": [{ "name": "game-select-icon-default", "path": "/lol-game-data/assets/jade.png" }] },
            "properties": { "suppressRunesMasteriesPerks": true }
          }
        }
        """)!;

    Assert(session.MapId == 453 && session.GameMode == "JADE", "gameflow parses Jade map metadata");
    Assert(session.SuppressRunesMasteriesPerks, "gameflow parses rune suppression property");
    Assert(session.GameData!.Map!.Assets!.DefaultIconPath == "/lol-game-data/assets/jade.png", "gameflow parses map assets");
    var map = JsonSerializer.Deserialize<GameModeMapMetadata>("""
        { "mapId": 453, "gameMode": "JADE", "assets": { "game-select-icon-default": "/lol-game-data/assets/jade.png" } }
        """)!;
    Assert(map.DefaultIconPath == "/lol-game-data/assets/jade.png", "map metadata parses LCU asset map shape");
}

static void AssertAuthoritativeChampionPools()
{
    var session = new ChampionSelectSession(
        1,
        [[new ChampionSelectAction(1, 1, "ban", 0, false, true)]],
        [new ChampionSelectPlayer(1, 0, 1, "middle")],
        [],
        new ChampionSelectBans([], []),
        null,
        false,
        false,
        false);
    var availability = new ChampionSelectAvailability(
        [103, 222], [222], [], new HashSet<int>([103]), ChampionAvailabilityStatus.Ready);
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    ApplySnapshot(viewModel, new(AppPhase.ChampionSelect, null, null, session,
        new GameflowSession(new GameflowGameData(new GameflowQueue(400, 400, "CLASSIC"))), null,
        [], [], [], [], "Champion select", ChampionAvailability: availability));

    Assert(viewModel.Champions.Count == 0, "ban pool excludes champions not in bannable/account-eligible intersection");
    Assert(!viewModel.CanChampionCommand, "ban command stays disabled when selected champion is absent");

    var unavailable = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    var classicSession = session with
    {
        Actions = [[new ChampionSelectAction(1, 1, "pick", 0, false, true)]]
    };
    ApplySnapshot(unavailable, new(AppPhase.ChampionSelect, null, null, classicSession,
        new GameflowSession(new GameflowGameData(new GameflowQueue(4310, 4310, "JADE"))), null,
        [], [], [], [], "Champion pool unavailable"));
    Assert(unavailable.Champions.Count == 0 && !unavailable.CanChampionCommand, "LoL Classic never falls back to full catalog");
}

static void AssertLcuLockfileParserWorks()
{
    var connection = LcuConnection.TryParse("LeagueClient:13968:55888:secret:https");
    Assert(connection is not null, "parses valid LCU lockfile");
    Assert(connection!.BaseUri.ToString() == "https://127.0.0.1:55888/", "uses lockfile port");
    Assert(connection.Authorization.Scheme == "Basic", "uses basic auth");
    Assert(LcuConnection.TryParse("bad") is null, "rejects invalid lockfile");
}

static void AssertSessionTrackerCountsMatchesAfterStart()
{
    var start = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    var tracker = new SessionTracker(start);
    MatchHistoryEntry Match(string playedAt, bool win) =>
        new(103, "Ahri", "CLASSIC", win, 1, 1, 1, 10, 1000, 1000, 1, 4, 14, [], "10:00", playedAt);

    tracker.Observe([Match("2025-12-31T20:00:00Z", true), Match("2026-01-01T11:59:00Z", false)]);
    Assert(tracker.Matches == 0, "session tracker ignores matches played before the session started");

    tracker.Observe([Match("2026-01-01T12:05:00Z", true), Match("2025-12-31T20:00:00Z", true)]);
    Assert(tracker.Matches == 1 && tracker.Wins == 1, "session tracker counts a new match once");
    Assert(tracker.Streak == 1, "session tracker reports the newest win streak");

    tracker.Observe([Match("2026-01-01T12:10:00Z", false), Match("2026-01-01T12:05:00Z", true)]);
    Assert(tracker.Matches == 2 && tracker.Losses == 1, "session tracker counts a new loss");
    Assert(tracker.Streak == -1, "session tracker streak follows the newest result");
    var summary = tracker.Summary(start.AddHours(1));
    Assert(summary.Contains("2 matches") && summary.Contains("1W 1L") && summary.Contains("1h 00m"), "session summary shows tallies and duration");
}

static void AssertChampionSelectShowsMasteryAndRank()
{
    var lcu = new FiveVFiveLcuClient(
        localChampionId: 103,
        mastery: new ChampionMastery(103, 7, 245300),
        ranked: new RankedSummary("RANKED_SOLO_5x5: GOLD II - 44 LP"));
    var viewModel = new MainViewModel(lcu, new LocalDiagnosticLog(), TempPreferences());

    WaitUntil(() => viewModel.ChampionMasteryText.Contains("Mastery 7"), "champion mastery loads during champion select");
    Assert(viewModel.ChampionMasteryText.Contains("245,300"), "champion mastery shows points");
    WaitUntil(() => viewModel.HasChampionSelectRank, "ranked summary loads during champion select");
    Assert(viewModel.ChampionSelectRank.Contains("GOLD II"), "champion select shows the current rank");
}

static void AssertClientRestartResetsScreenAndRecovers()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    var session = new ChampionSelectSession(
        0,
        [[new ChampionSelectAction(0, 0, "pick", 0, false, true)]],
        [], [], new ChampionSelectBans([], []), null, false, false, false);
    ApplySnapshot(viewModel, new LcuSnapshot(AppPhase.ChampionSelect, null, null, session, null, null, [], [103], [], [], "select"));
    Assert(viewModel.IsChampionSelectScreen, "champion select opens before the client disconnects");

    ApplySnapshot(viewModel, new LcuSnapshot(AppPhase.WaitingForLeagueClient, null, null, null, null, null, [], [], [], [], "Waiting for League Client"));
    Assert(viewModel.IsHomeScreen, "client disconnect returns home instead of keeping a stale screen");

    ApplySnapshot(viewModel, new LcuSnapshot(AppPhase.Connected, new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid"), null, null, null, null, [], [], [], [], "Connected"));
    Assert(viewModel.Phase == AppPhase.Connected, "client reconnect recovers without an app restart");
    Assert(viewModel.IsHomeScreen, "reconnected client stays on a valid screen");
}

static void AssertPostGameRecapOpensProfile()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(hasLobby: false), new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.Phase == AppPhase.Connected, "connected snapshot applies before the game");
    var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
    var activeGame = new ActiveGameState(
        new LiveGameStats("CLASSIC", 125, "Summoner's Rift"),
        new LiveActivePlayer("Local", new LiveChampionStats(9), 1234, null),
        []);

    ApplySnapshot(viewModel, new(AppPhase.ActiveGame, summoner, null, null, new GameflowSession(null) { Phase = "InProgress" }, null, [], [], [], [], "in game", activeGame));
    Assert(viewModel.IsActiveGameScreen, "active game opens before the recap");

    ApplySnapshot(viewModel, new(AppPhase.Connected, summoner, null, null, null, null, [], [], [], [], "Connected"));
    WaitUntil(() => viewModel.IsProfileScreen, "post-game recap opens the current summoner profile");
    Assert(viewModel.IsPostGameRecapVisible, "post-game recap banner is visible");
    Assert(viewModel.ProfileMatches.Count > 0, "post-game recap shows the latest matches");

    viewModel.BackCommand.Execute(null);
    Assert(!viewModel.IsPostGameRecapVisible, "leaving the recap clears the banner");
}

static void AssertQueueTimerTracksSearchAndHistory()
{
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
    var lobby = new LobbyState(true, new LobbyGameConfig(450, "ARAM", false), null, null);

    ApplySnapshot(viewModel, new(AppPhase.Connected, summoner, null, null, null, lobby, [], [], [], [], "connected", Matchmaking: new MatchmakingState("Searching", 83, 120, true)));
    Assert(viewModel.IsQueueActive, "queue timer starts while matchmaking searches");
    Assert(viewModel.QueueTimeText == "1:23", "queue timer uses the LCU time in queue");
    Assert(viewModel.QueueEstimateText.Contains("2:00"), "queue timer shows the LCU estimate");

    ApplySnapshot(viewModel, new(AppPhase.Connected, summoner, null, null, null, lobby, [], [], [], [], "connected", Matchmaking: new MatchmakingState("Invalid", 0, 0, false)));
    Assert(!viewModel.IsQueueActive, "queue timer stops when matchmaking ends");
    Assert(viewModel.HasQueueHistory, "queue history keeps the finished search");
    Assert(viewModel.QueueHistoryItems[0].StartsWith("ARAM"), "queue history names the mode");
    Assert(MainViewModel.FormatQueueTime(TimeSpan.FromSeconds(65)) == "1:05", "queue time formats minutes and seconds");
}

static void AssertProfileFiltersAndExportsMatches()
{
    var viewModel = new MainViewModel(new ProfileLcuClient(hasLobby: false), new LocalDiagnosticLog(), TempPreferences());
    WaitUntil(() => viewModel.Phase == AppPhase.Connected, "connected snapshot applies before profile filter");
    viewModel.OpenCurrentSummonerProfileCommand.Execute(null);
    WaitUntil(() => viewModel.ProfileMatches.Count == 2, "profile loads matches before filtering");

    Assert(viewModel.ProfileQueues.SequenceEqual(["All", "Normal Draft", "Ranked Solo/Duo"]), "profile queues list is built from match history");
    viewModel.ProfileChampionFilter = "ahri";
    Assert(viewModel.ProfileMatches.Count == 1 && viewModel.ProfileMatches[0].Champion == "Ahri", "champion filter narrows matches case-insensitively");
    viewModel.ProfileChampionFilter = "";
    viewModel.ProfileQueueFilter = "Normal Draft";
    Assert(viewModel.ProfileMatches.Count == 1 && viewModel.ProfileMatches[0].Queue == "Normal Draft", "queue filter narrows matches");
    viewModel.ProfileQueueFilter = "All";

    viewModel.ExportProfileMatchesCommand.Execute(null);
    Assert(File.Exists(viewModel.LastExportPath), "export writes a CSV file");
    var lines = File.ReadAllLines(viewModel.LastExportPath);
    Assert(lines.Length == 3 && lines[0] == MatchHistoryCsv.Header, "export contains a header and one row per match");
    Assert(lines[1].Contains("Ahri"), "export row contains the champion");
    File.Delete(viewModel.LastExportPath);

    var escaped = MatchHistoryCsv.Build([new MatchHistoryEntry(103, "Ahri, the Fox", "ARAM", true, 1, 2, 3, 4, 5, 6, 7, 8, 9, [], "10:00", "Recent")]);
    Assert(escaped.Contains("\"Ahri, the Fox\""), "CSV escapes values with commas");
}

static void AssertLocalizationTranslatesAndFallsBack()
{
    Assert(Localization.Translate("Accept", Localization.English) == "Accept", "english localization returns the english string");
    Assert(Localization.Translate("Accept", Localization.Vietnamese) == "Chấp nhận", "vietnamese localization translates known keys");
    Assert(Localization.Translate("Missing", Localization.Vietnamese) == "Missing", "unknown keys fall back to the key");
    Assert(Localization.Normalize("VI") == Localization.Vietnamese && Localization.Normalize(null) == Localization.English, "language codes are normalized");
    Assert(Localization.Keys.All(key => Localization.Translate(key, Localization.Vietnamese).Length > 0), "every localized key has a vietnamese string");

    var store = TempPreferences();
    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), store);
    Assert(viewModel.SelectedLanguageCode == Localization.English, "language defaults to english");
    viewModel.SelectedLanguage = "Tiếng Việt";
    Assert(viewModel.SelectedLanguageCode == Localization.Vietnamese, "selecting vietnamese switches the language code");
    Assert(store.Load().Language == Localization.Vietnamese, "language persists as a local preference");
}

static void AssertLcuEventStreamParsesEvents()
{
    Assert(LcuEventStream.SubscribeAll == "[5,\"OnJsonApiEvent\"]", "event stream subscribes to all LCU events");
    Assert(LcuEventStream.IsLcuEvent("[8,\"OnJsonApiEvent\",{\"uri\":\"/lol-gameflow/v1/session\",\"eventType\":\"Update\",\"data\":{}}]"), "event stream recognizes LCU events");
    Assert(!LcuEventStream.IsLcuEvent("[5,\"OnJsonApiEvent\"]"), "event stream ignores subscription echoes");
    Assert(!LcuEventStream.IsLcuEvent("not json"), "event stream ignores malformed messages");
    var connection = new LcuConnection(new Uri("https://127.0.0.1:55888/"), new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", "x"));
    Assert(LcuEventStream.WebSocketUri(connection).ToString() == "wss://127.0.0.1:55888/", "event stream uses the LCU websocket scheme");

    var viewModel = new MainViewModel(new SlowLcuClient(), new LocalDiagnosticLog(), TempPreferences());
    viewModel.RequestRefresh();
    viewModel.RequestRefresh();
    var signal = (TaskCompletionSource)typeof(MainViewModel)
        .GetField("_refreshSignal", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .GetValue(viewModel)!;
    Assert(signal.Task.IsCompleted, "refresh request wakes the poll loop");
}

sealed class FakeStartupRegistration : IStartupRegistration
{
    public bool Enabled { get; private set; }
    public int ApplyCount { get; private set; }

    public bool IsEnabled() => Enabled;

    public bool TryApply(bool enabled, string? executablePath, Action<string, Exception>? onError = null)
    {
        Enabled = enabled;
        ApplyCount++;
        return true;
    }

    public string? ResolveExecutablePath() => @"C:\Pickwise\Pickwise.exe";
}

sealed class ModeAwareLcuClient(LcuSnapshot? snapshot = null) : ILcuClient
{
    public GameMode? CreatedMode { get; private set; }
    public string? SavedPositions { get; private set; }
    public bool LeftLobby { get; private set; }
    public int SnapshotRequests { get; private set; }
    public string? RequestedPerks { get; private set; }
    public IReadOnlyList<LobbyPlayerSlot>? SavedQuickplaySlots { get; private set; }

    public Task<IReadOnlyList<GameMode>> GetQueuesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<GameMode>>(
        [
            new("Normal Draft", 400, ShowPositionSelector: true, PickMode: "TeamBuilderDraftPickStrategy"),
            new("Swiftplay", 480, GameModeCode: "SWIFTPLAY", Type: "SWIFTPLAY", ShowQuickPlaySlotSelection: true),
            new("ARAM", 450, ModeGroup: "kARAM", GameModeCode: "ARAM", Type: "ARAM_UNRANKED_5x5", MapId: 12),
            new("TFT Normal", 1090, ModeGroup: "kTeamfightTactics", GameModeCode: "TFT", Type: "NORMAL_TFT", MapId: 22),
            new("Custom Draft", 3110, Category: "Custom", ModeGroup: "kAlternativeLeagueGameModes", IsCustom: true, ShowPositionSelector: true, GameTypeConfig: GameType()),
            new("Hidden", 9999)
        ]);

    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        SnapshotRequests++;
        return Task.FromResult(snapshot ?? new LcuSnapshot(AppPhase.Connected, new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid"), null, null, null, null, [], [], [], [], "connected"));
    }

    public Task CreateLobbyAsync(GameMode mode, CancellationToken cancellationToken)
    {
        CreatedMode = mode;
        return Task.CompletedTask;
    }

    public Task UpdatePositionPreferencesAsync(string first, string second, CancellationToken cancellationToken)
    {
        SavedPositions = $"{first}/{second}";
        return Task.CompletedTask;
    }

    public Task LeaveLobbyAsync(CancellationToken cancellationToken)
    {
        LeftLobby = true;
        return Task.CompletedTask;
    }

    public Task<string?> GetQuickplayPerksAsync(int championId, string position, CancellationToken cancellationToken)
    {
        RequestedPerks = $"{championId}/{position}";
        return Task.FromResult<string?>("{\"perkIds\":[8112],\"perkStyle\":8100,\"perkSubStyle\":8000}");
    }

    public Task UpdateQuickplaySlotsAsync(IReadOnlyList<LobbyPlayerSlot> slots, CancellationToken cancellationToken)
    {
        SavedQuickplaySlots = slots;
        return Task.CompletedTask;
    }

    public static LcuSnapshot LaneLobby()
    {
        var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
        var local = new LobbyMember(1, "Local", "Local", "NA1", "local-puuid", 11, 11, 30, true, true, null, "TOP", [], "JUNGLE");
        var lobby = new LobbyState(true, new LobbyGameConfig(400, "CLASSIC", ShowPositionSelector: true), [local], null)
        {
            LocalMember = local
        };
        return new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, [local], [], [], [], "connected");
    }

    public static LcuSnapshot QuickplayLobby()
    {
        var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
        var local = new LobbyMember(
            1,
            "Local",
            "Local",
            "NA1",
            "local-puuid",
            11,
            11,
            30,
            true,
            true,
            null,
            "",
            [new LobbyPlayerSlot(64, "JUNGLE", 64004, "{\"old\":true}", 11, 4), new LobbyPlayerSlot(86, "TOP", 86000, "{\"old\":true}", 14, 4)]);
        var lobby = new LobbyState(false, new LobbyGameConfig(480, "SWIFTPLAY", ShowQuickPlaySlotSelection: true), [local], [new LobbyRestriction("QPPlayerScarcePositionCoverageRestriction")])
        {
            LocalMember = local,
            ScarcePositions = ["UTILITY"]
        };
        return new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, [local], [], [], [], "connected");
    }

    private static LcuGameTypeConfig GameType() =>
        new(18, "", 0, false, false, false, false, false, false, false, false, false, false, false, false, 0, 0, 0, "TeamBuilderDraftPickStrategy", "", null, null);

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<SummonerProfile?>(null);
    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<RankedSummary?>(null);
    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
}

sealed class ProfileLcuClient(bool rankedFails = false, bool hasLobby = true) : ILcuClient
{
    public string? FriendRequest { get; private set; }

    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
        var lobby = hasLobby ? new LobbyState(true, new LobbyGameConfig(400, "CLASSIC", false), null, null) : null;
        LobbyMember[] members =
        [
            new(1, "Local", "Local", "NA1", "local-puuid", 11, 11, 30, true, true, "middle", null, null),
            new(2, "Friend", "Friend", "EUW", "friend-puuid", 12, 12, 55, false, true, "top", null, null)
        ];

        return Task.FromResult(new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, hasLobby ? members : [], [], [], [], "connected"));
    }

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) =>
        Task.FromResult<SummonerProfile?>(summonerId == 2
            ? new SummonerProfile(2, "Friend", "Friend", "EUW", 55, 12, "friend-puuid")
            : null);

    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken)
    {
        if (rankedFails)
        {
            throw new InvalidOperationException("ranked down");
        }

        return Task.FromResult<RankedSummary?>(new RankedSummary("RANKED_SOLO_5x5: GOLD II - 44 LP"));
    }

    public Task<IReadOnlyList<MatchHistoryEntry>> GetMatchHistoryAsync(string puuid, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MatchHistoryEntry>>(
        [
            new(103, "Champion 103", "Ranked Solo/Duo", true, 7, 2, 11, 184, 12400, 28600, 2, 14, 4, [6655, 3020, 4645], "31:05", "Recent", MatchHistoryTestData.ProfileMatchParticipants()),
            new(64, "Champion 64", "Normal Draft", false, 3, 6, 8, 142, 9400, 15100, 1, 11, 4, [6630, 3047], "26:18", "Earlier")
        ]);

    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken)
    {
        FriendRequest = $"{member.GameName}#{member.TagLine}";
        return Task.CompletedTask;
    }

    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
}

sealed class SwiftplayLcuClient : ILcuClient
{
    public bool StartedMatchmaking { get; private set; }

    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 616, 7147, "local-puuid");
        var lobby = new LobbyState(
            true,
            new LobbyGameConfig(480, "SWIFTPLAY", ShowQuickPlaySlotSelection: true),
            null,
            [new LobbyRestriction("QPPlayerScarcePositionCoverageRestriction")]);
        LobbyMember[] members =
        [
            new(
                1,
                "",
                "Local",
                "NA1",
                "local-puuid",
                7147,
                null,
                616,
                true,
                true,
                null,
                "",
                [new LobbyPlayerSlot(64, "JUNGLE"), new LobbyPlayerSlot(86, "TOP")])
        ];

        return Task.FromResult(new LcuSnapshot(AppPhase.Connected, summoner, null, null, null, lobby, members, [], [], [], "connected"));
    }

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) =>
        Task.FromResult<SummonerProfile?>(new SummonerProfile(summonerId, "Local", "Local", "NA1", 616, 7147, "local-puuid"));
    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<RankedSummary?>(null);
    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken)
    {
        StartedMatchmaking = true;
        return Task.CompletedTask;
    }
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
}

sealed class SlowLcuClient : ILcuClient
{
    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        Thread.Sleep(1_000);
        return Task.FromResult(new LcuSnapshot(AppPhase.WaitingForLeagueClient, null, null, null, null, null, [], [], [], [], "slow"));
    }

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<SummonerProfile?>(null);
    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<RankedSummary?>(null);
    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
}

sealed class FiveVFiveLcuClient(
    int localChampionId = 0,
    int allyChampionId = 0,
    bool localPickInProgress = true,
    bool localBanInProgress = false,
    bool completed = false,
    IReadOnlyList<int>? pickable = null,
    IReadOnlyList<int>? disabled = null,
    IReadOnlyList<ChampionTradeRequest>? trades = null,
    IReadOnlyList<RunePage>? runePages = null,
    ChampionMastery? mastery = null,
    RankedSummary? ranked = null) : ILcuClient
{
    public int? DeclaredChampionId { get; private set; }
    public int? PickedChampionId { get; private set; }
    public int? BannedChampionId { get; private set; }
    public int? AcceptedTradeId { get; private set; }
    public int? DeclinedTradeId { get; private set; }
    public int? AppliedSpell1 { get; private set; }
    public int? AppliedSpell2 { get; private set; }
    public long? SelectedRunePageId { get; private set; }

    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var session = new ChampionSelectSession(
            LocalPlayerCellId: 1,
            Actions:
            [
                [new ChampionSelectAction(1, 1, "pick", localChampionId, completed, localPickInProgress)],
                [new ChampionSelectAction(2, 1, "ban", 0, completed, localBanInProgress)]
            ],
            MyTeam: [new ChampionSelectPlayer(1, localChampionId, 1, "middle"), new ChampionSelectPlayer(2, allyChampionId, 2, "top")],
            TheirTeam: [],
            Bans: new ChampionSelectBans([], []),
            BenchChampionIds: null,
            BenchEnabled: false,
            AllowRerolling: false,
            AllowSubsetChampionPicks: false);
        var gameflow = new GameflowSession(new GameflowGameData(new GameflowQueue(400, 400, "CLASSIC")));
        var summoner = new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, "local-puuid");
        return Task.FromResult(new LcuSnapshot(AppPhase.ChampionSelect, summoner, null, session, gameflow, null, [], pickable ?? [103], disabled ?? [], trades ?? [], "5v5"));
    }

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<SummonerProfile?>(null);
    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult(ranked);
    public Task<ChampionMastery?> GetChampionMasteryAsync(int championId, CancellationToken cancellationToken) => Task.FromResult(mastery);
    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken)
    {
        DeclaredChampionId = championId;
        return Task.CompletedTask;
    }
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken)
    {
        PickedChampionId = championId;
        return Task.CompletedTask;
    }
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken)
    {
        BannedChampionId = championId;
        return Task.CompletedTask;
    }
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task<IReadOnlyList<RunePage>> GetRunePagesAsync(CancellationToken cancellationToken) =>
        Task.FromResult(runePages ?? []);
    public Task ApplySummonerSpellsAsync(int spell1Id, int spell2Id, CancellationToken cancellationToken)
    {
        AppliedSpell1 = spell1Id;
        AppliedSpell2 = spell2Id;
        return Task.CompletedTask;
    }
    public Task SelectRunePageAsync(long pageId, CancellationToken cancellationToken)
    {
        SelectedRunePageId = pageId;
        return Task.CompletedTask;
    }
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken)
    {
        AcceptedTradeId = tradeId;
        return Task.CompletedTask;
    }
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken)
    {
        DeclinedTradeId = tradeId;
        return Task.CompletedTask;
    }
}

sealed class AramLcuClient(
    int localChampionId,
    int queueId = 450,
    string gameMode = "ARAM",
    IReadOnlyList<MatchHistoryEntry>? matchHistory = null,
    string? puuid = null) : ILcuClient
{
    public int? PickedChampionId { get; private set; }
    public int? SwappedChampionId { get; private set; }

    public Task<LcuSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        var session = new ChampionSelectSession(
            LocalPlayerCellId: 1,
            Actions:
            [
                [new ChampionSelectAction(1, 1, "pick", 0, false, true)]
            ],
            MyTeam: [new ChampionSelectPlayer(1, localChampionId, 1, "")],
            TheirTeam: [],
            Bans: new ChampionSelectBans([], []),
            BenchChampionIds: null,
            BenchEnabled: true,
            AllowRerolling: false,
            AllowSubsetChampionPicks: true)
        {
            BenchChampions = [new ChampionSelectBenchChampion(222), new ChampionSelectBenchChampion(145)]
        };
        var gameflow = new GameflowSession(new GameflowGameData(new GameflowQueue(queueId, queueId, gameMode)));
        var summoner = puuid is null ? null : new CurrentSummoner(1, "Local", "Local", "NA1", 30, 11, puuid);
        return Task.FromResult(new LcuSnapshot(AppPhase.ChampionSelect, summoner, null, session, gameflow, null, [], [103, 222, 145], [], [], "aram"));
    }

    public Task<IReadOnlyList<MatchHistoryEntry>> GetMatchHistoryAsync(string puuid, CancellationToken cancellationToken) =>
        Task.FromResult(matchHistory ?? []);

    public Task<SummonerProfile?> GetSummonerProfileAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<SummonerProfile?>(null);
    public Task<RankedSummary?> GetRankedSummaryAsync(long summonerId, CancellationToken cancellationToken) => Task.FromResult<RankedSummary?>(null);
    public Task SendFriendRequestAsync(LobbyMember member, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task AcceptReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineReadyCheckAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CreateLobbyAsync(int queueId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StartMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task CancelMatchmakingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclareChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task PickChampionAsync(int championId, CancellationToken cancellationToken)
    {
        PickedChampionId = championId;
        return Task.CompletedTask;
    }
    public Task BanChampionAsync(int championId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task SwapBenchChampionAsync(int championId, CancellationToken cancellationToken)
    {
        SwappedChampionId = championId;
        return Task.CompletedTask;
    }
    public Task AcceptTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task DeclineTradeAsync(int tradeId, CancellationToken cancellationToken) => Task.CompletedTask;
}

static class MatchHistoryTestData
{
    public static IReadOnlyList<MatchParticipantPerformance> ProfileMatchParticipants() =>
    [
        new("local-puuid", "Local#NA1", 100, true, 103, "Champion 103", 7, 2, 11, 184, 12400, 28600, 2),
        new("ally", "Ally", 100, true, 22, "Champion 22", 4, 4, 10, 160, 10300, 18000, 1),
        new("enemy-carry", "Enemy#EUW", 200, false, 64, "Champion 64", 10, 5, 6, 210, 13800, 31200, 3),
        new("enemy", "Enemy Support", 200, false, 16, "Champion 16", 1, 7, 18, 44, 7800, 9200, 1),
        new("ally-2", "Ally 2", 100, true, 12, "Champion 12", 5, 5, 7, 120, 9200, 14500, 1),
        new("ally-3", "Ally 3", 100, true, 25, "Champion 25", 2, 3, 14, 35, 8200, 10200, 1),
        new("ally-4", "Ally 4", 100, true, 51, "Champion 51", 6, 6, 4, 175, 11000, 16800, 2),
        new("enemy-2", "Enemy 2", 200, false, 99, "Champion 99", 4, 6, 9, 148, 9600, 17800, 1),
        new("enemy-3", "Enemy 3", 200, false, 43, "Champion 43", 2, 4, 13, 28, 7600, 8100, 1),
        new("enemy-4", "Enemy 4", 200, false, 67, "Champion 67", 3, 8, 5, 132, 8400, 12100, 1)
    ];
}
