using System.Text.Json.Serialization;
using System.Text.Json;
using System.Globalization;

namespace Pickwise.Models;

public sealed record LcuSnapshot(
    AppPhase Phase,
    CurrentSummoner? Summoner,
    ReadyCheckState? ReadyCheck,
    ChampionSelectSession? ChampionSelect,
    GameflowSession? Gameflow,
    LobbyState? Lobby,
    IReadOnlyList<LobbyMember> LobbyMembers,
    IReadOnlyList<int> PickableChampionIds,
    IReadOnlyList<int> DisabledChampionIds,
    IReadOnlyList<ChampionTradeRequest> TradeRequests,
    string Message,
    ActiveGameState? ActiveGame = null,
    ChampionSelectAvailability? ChampionAvailability = null,
    MatchmakingState? Matchmaking = null);

public enum ChampionAvailabilityStatus
{
    Ready,
    Unavailable
}

public sealed record ChampionSelectAvailability(
    IReadOnlyList<int> PickableChampionIds,
    IReadOnlyList<int> BannableChampionIds,
    IReadOnlyList<int> DisabledChampionIds,
    IReadOnlySet<int> AccountEligibleChampionIds,
    ChampionAvailabilityStatus Status,
    ChampionAvailabilityStatus BannableStatus = ChampionAvailabilityStatus.Ready,
    string? ErrorMessage = null,
    IReadOnlyDictionary<int, int>? ActionChampionIds = null)
{
    public bool IsReady => Status == ChampionAvailabilityStatus.Ready;
    public bool IsBannableReady => IsReady && BannableStatus == ChampionAvailabilityStatus.Ready;

    public static ChampionSelectAvailability Unavailable(string message) =>
        new([], [], [], new HashSet<int>(), ChampionAvailabilityStatus.Unavailable, ChampionAvailabilityStatus.Unavailable, message);
}

public sealed record CurrentSummoner(
    [property: JsonPropertyName("summonerId")] long? SummonerId,
    [property: JsonPropertyName("displayName")] string? DisplayName,
    [property: JsonPropertyName("gameName")] string? GameName,
    [property: JsonPropertyName("tagLine")] string? TagLine,
    [property: JsonPropertyName("summonerLevel")] long? SummonerLevel,
    [property: JsonPropertyName("profileIconId")] int? ProfileIconId,
    [property: JsonPropertyName("puuid")] string? Puuid)
{
    public string Name => !string.IsNullOrWhiteSpace(GameName)
        ? $"{GameName}#{TagLine}"
        : DisplayName ?? "Unknown summoner";
}

public sealed record LobbyState(
    [property: JsonPropertyName("canStartActivity")] bool CanStartActivity,
    [property: JsonPropertyName("gameConfig")] LobbyGameConfig? GameConfig,
    [property: JsonPropertyName("members")] List<LobbyMember>? Members,
    [property: JsonPropertyName("restrictions")] List<LobbyRestriction>? Restrictions)
{
    [JsonPropertyName("localMember")]
    public LobbyMember? LocalMember { get; init; }

    [JsonPropertyName("scarcePositions")]
    public List<string>? ScarcePositions { get; init; }

    [JsonPropertyName("warnings")]
    public List<LobbyRestriction>? Warnings { get; init; }

    public bool IsSwiftplay => GameConfig?.QueueId == 480
        || string.Equals(GameConfig?.GameMode, "SWIFTPLAY", StringComparison.OrdinalIgnoreCase);

    public bool BlocksSwiftplayMatchmaking => GameConfig?.ShowQuickPlaySlotSelection == true
        && (CanStartActivity == false || Restrictions is { Count: > 0 });
}

public sealed record LobbyGameConfig(
    [property: JsonPropertyName("queueId")] int? QueueId,
    [property: JsonPropertyName("gameMode")] string? GameMode,
    [property: JsonPropertyName("showPositionSelector")] bool ShowPositionSelector = false,
    [property: JsonPropertyName("showQuickPlaySlotSelection")] bool ShowQuickPlaySlotSelection = false,
    [property: JsonPropertyName("isCustom")] bool IsCustom = false);

public sealed record LobbyRestriction(
    [property: JsonPropertyName("restrictionCode")] string? RestrictionCode);

public sealed record LobbyPlayerSlot(
    [property: JsonPropertyName("championId")] int ChampionId,
    [property: JsonPropertyName("positionPreference")] string? PositionPreference,
    [property: JsonPropertyName("skinId")] int SkinId = 0,
    [property: JsonPropertyName("perks")] string? Perks = "",
    [property: JsonPropertyName("spell1")] ulong Spell1 = 0,
    [property: JsonPropertyName("spell2")] ulong Spell2 = 0);

public sealed record LobbyMember(
    [property: JsonPropertyName("summonerId")] long? SummonerId,
    [property: JsonPropertyName("summonerName")] string? SummonerName,
    [property: JsonPropertyName("gameName")] string? GameName,
    [property: JsonPropertyName("tagLine")] string? TagLine,
    [property: JsonPropertyName("puuid")] string? Puuid,
    [property: JsonPropertyName("summonerIconId")] int? SummonerIconId,
    [property: JsonPropertyName("profileIconId")] int? ProfileIconId,
    [property: JsonPropertyName("summonerLevel")] long? SummonerLevel,
    [property: JsonPropertyName("isLeader")] bool IsLeader,
    [property: JsonPropertyName("ready")] bool Ready,
    [property: JsonPropertyName("teamPosition")] string? TeamPosition,
    [property: JsonPropertyName("firstPositionPreference")] string? FirstPositionPreference,
    [property: JsonPropertyName("playerSlots")] List<LobbyPlayerSlot>? PlayerSlots,
    [property: JsonPropertyName("secondPositionPreference")] string? SecondPositionPreference = null,
    [property: JsonPropertyName("thirdPositionPreference")] string? ThirdPositionPreference = null,
    [property: JsonPropertyName("fourthPositionPreference")] string? FourthPositionPreference = null,
    [property: JsonPropertyName("fifthPositionPreference")] string? FifthPositionPreference = null)
{
    public string Name => !string.IsNullOrWhiteSpace(GameName)
        ? string.IsNullOrWhiteSpace(TagLine) ? GameName! : $"{GameName}#{TagLine}"
        : SummonerName ?? "Unknown summoner";

    public string Position => !string.IsNullOrWhiteSpace(TeamPosition)
        ? TeamPosition!
        : string.Join(", ", new[] { FirstPositionPreference, SecondPositionPreference }
            .Where(position => !string.IsNullOrWhiteSpace(position)));

    public int? IconId => ProfileIconId ?? SummonerIconId;

    public bool NeedsProfileEnrichment => string.IsNullOrWhiteSpace(GameName)
        && string.IsNullOrWhiteSpace(SummonerName)
        && SummonerId is not null;

    public LobbyMember WithProfile(SummonerProfile profile) =>
        this with
        {
            SummonerName = profile.DisplayName ?? SummonerName,
            GameName = profile.GameName ?? GameName,
            TagLine = profile.TagLine ?? TagLine,
            ProfileIconId = profile.ProfileIconId ?? ProfileIconId,
            SummonerLevel = profile.SummonerLevel ?? SummonerLevel,
            Puuid = profile.Puuid ?? Puuid
        };
}

public sealed record SummonerProfile(
    [property: JsonPropertyName("summonerId")] long? SummonerId,
    [property: JsonPropertyName("displayName")] string? DisplayName,
    [property: JsonPropertyName("gameName")] string? GameName,
    [property: JsonPropertyName("tagLine")] string? TagLine,
    [property: JsonPropertyName("summonerLevel")] long? SummonerLevel,
    [property: JsonPropertyName("profileIconId")] int? ProfileIconId,
    [property: JsonPropertyName("puuid")] string? Puuid)
{
    public string Name => !string.IsNullOrWhiteSpace(GameName)
        ? string.IsNullOrWhiteSpace(TagLine) ? GameName! : $"{GameName}#{TagLine}"
        : DisplayName ?? "Unknown summoner";

    public static SummonerProfile FromCurrent(CurrentSummoner summoner) =>
        new(summoner.SummonerId, summoner.DisplayName, summoner.GameName, summoner.TagLine, summoner.SummonerLevel, summoner.ProfileIconId, summoner.Puuid);

    public static SummonerProfile FromLobbyMember(LobbyMember member) =>
        new(member.SummonerId, member.SummonerName, member.GameName, member.TagLine, member.SummonerLevel, member.ProfileIconId ?? member.SummonerIconId, member.Puuid);
}

public sealed record RankedSummary(string Text);

public sealed record MatchmakingState(
    [property: JsonPropertyName("searchState")] string? SearchState,
    [property: JsonPropertyName("timeInQueue")] double TimeInQueue,
    [property: JsonPropertyName("estimatedQueueTime")] double EstimatedQueueTime,
    [property: JsonPropertyName("isCurrentlyInQueue")] bool IsCurrentlyInQueue)
{
    public bool IsSearching => IsCurrentlyInQueue
        || string.Equals(SearchState, "Searching", StringComparison.OrdinalIgnoreCase);

    public TimeSpan Elapsed => TimeSpan.FromSeconds(Math.Max(0, TimeInQueue));

    public TimeSpan? Estimate => EstimatedQueueTime > 0
        ? TimeSpan.FromSeconds(EstimatedQueueTime)
        : null;
}

public sealed record ChampionMastery(
    [property: JsonPropertyName("championId")] int ChampionId,
    [property: JsonPropertyName("championLevel")] int ChampionLevel,
    [property: JsonPropertyName("championPoints")] int ChampionPoints,
    [property: JsonPropertyName("lastPlayTime")] long LastPlayTime = 0)
{
    public string Text => ChampionLevel <= 0
        ? "Mastery unavailable"
        : $"Mastery {ChampionLevel} · {ChampionPoints:N0} pts";
}

public sealed record MatchHistoryEntry(
    int ChampionId,
    string Champion,
    string Queue,
    bool Win,
    int Kills,
    int Deaths,
    int Assists,
    int CreepScore,
    int GoldEarned,
    int DamageDealt,
    int LargestMultiKill,
    int Spell1Id,
    int Spell2Id,
    IReadOnlyList<int> ItemIds,
    string Duration,
    string PlayedAt,
    IReadOnlyList<MatchParticipantPerformance>? Participants = null,
    IReadOnlyList<int>? PerkIds = null,
    IReadOnlyList<int>? AugmentIds = null);

public sealed record MatchPickrateStat(int Id, string Name, int Picks, int Total)
{
    public double Rate => Total == 0 ? 0 : Picks / (double)Total;
    public string Text => $"{Name}: picked in {Rate:P0} of sampled matches ({Picks}/{Total})";
}

public static class MatchPickrateCalculator
{
    public static IReadOnlyList<MatchPickrateStat> FromPerks(IReadOnlyList<MatchHistoryEntry> matches, int championId) =>
        matches
            .Where(match => match.ChampionId == championId)
            .SelectMany(match => (match.PerkIds ?? []).Distinct())
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Take(5)
            .Select(group => new MatchPickrateStat(group.Key, $"Rune {group.Key}", group.Count(), matches.Count(match => match.ChampionId == championId)))
            .ToList();

    public static IReadOnlyList<MatchPickrateStat> FromAugments(IReadOnlyList<MatchHistoryEntry> matches, int championId)
    {
        var championMatches = matches
            .Where(match => match.ChampionId == championId
                && string.Equals(match.Queue, "ARAM Mayhem", StringComparison.OrdinalIgnoreCase)
                && match.AugmentIds is { Count: > 0 })
            .ToList();

        return championMatches
            .SelectMany(match => match.AugmentIds!.Distinct())
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Take(5)
            .Select(group => new MatchPickrateStat(group.Key, $"Augment {group.Key}", group.Count(), championMatches.Count))
            .ToList();
    }
}

public sealed record MatchParticipantPerformance(
    string PlayerKey,
    string PlayerName,
    int TeamId,
    bool Win,
    int ChampionId,
    string Champion,
    int Kills,
    int Deaths,
    int Assists,
    int CreepScore,
    int GoldEarned,
    int DamageDealt,
    int LargestMultiKill,
    int Placement = 0,
    IReadOnlyList<int>? AugmentIds = null);

public sealed record MatchAward(
    string Kind,
    int Rank,
    MatchParticipantPerformance Player,
    int Score,
    string Reason);

public static class MatchAwardScorer
{
    public static IReadOnlyList<MatchAward> Score(IReadOnlyList<MatchParticipantPerformance> participants)
    {
        if (participants.Count < 2 || participants.Any(participant => participant.TeamId == 0))
        {
            return [];
        }

        return participants
            .OrderByDescending(Score)
            .ThenBy(participant => participant.Deaths)
            .Select((participant, index) => Award(participant, index + 1))
            .ToList();
    }

    private static MatchAward Award(MatchParticipantPerformance player, int rank)
    {
        var kind = rank switch
        {
            1 => "MVP",
            2 => "SVP",
            _ => $"Top {rank}"
        };
        return new MatchAward(kind, rank, player, Score(player), $"{player.Kills}/{player.Deaths}/{player.Assists} - {player.DamageDealt:N0} damage");
    }

    private static int Score(MatchParticipantPerformance player) =>
        (player.Kills * 300)
        + (player.Assists * 150)
        + (player.DamageDealt / 100)
        + (player.GoldEarned / 100)
        + (player.CreepScore * 4)
        + (player.LargestMultiKill * 250)
        - (player.Deaths * 250);
}

public sealed record ReadyCheckState(
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("playerResponse")] string? PlayerResponse)
{
    public bool NeedsResponse => string.Equals(State, "InProgress", StringComparison.OrdinalIgnoreCase)
        && string.Equals(PlayerResponse, "None", StringComparison.OrdinalIgnoreCase);
}

public sealed record ChampionSelectSession(
    [property: JsonPropertyName("localPlayerCellId")] int LocalPlayerCellId,
    [property: JsonPropertyName("actions")] List<List<ChampionSelectAction>> Actions,
    [property: JsonPropertyName("myTeam")] List<ChampionSelectPlayer> MyTeam,
    [property: JsonPropertyName("theirTeam")] List<ChampionSelectPlayer> TheirTeam,
    [property: JsonPropertyName("bans")] ChampionSelectBans? Bans,
    [property: JsonPropertyName("benchChampionIds")] List<int>? BenchChampionIds,
    [property: JsonPropertyName("benchEnabled")] bool BenchEnabled,
    [property: JsonPropertyName("allowRerolling")] bool AllowRerolling,
    [property: JsonPropertyName("allowSubsetChampionPicks")] bool AllowSubsetChampionPicks)
{
    [JsonPropertyName("benchChampions")]
    public List<ChampionSelectBenchChampion>? BenchChampions { get; init; }

    [JsonPropertyName("timer")]
    public ChampionSelectTimer? Timer { get; init; }

    public bool IsPlanning => string.Equals(Timer?.Phase, "PLANNING", StringComparison.OrdinalIgnoreCase);

    public ChampionSelectPlayer? LocalPlayer => MyTeam.FirstOrDefault(player => player.CellId == LocalPlayerCellId);

    public IReadOnlyList<int> AvailableBenchChampionIds => BenchChampions is { Count: > 0 }
        ? BenchChampions.Select(champion => champion.ChampionId).Where(championId => championId > 0).ToList()
        : BenchChampionIds ?? [];

    public IReadOnlySet<int> BannedChampionIds => (Bans?.MyTeamBans ?? [])
        .Concat(Bans?.TheirTeamBans ?? [])
        .Where(championId => championId > 0)
        .ToHashSet();

    public IReadOnlySet<int> AllyHoveredChampionIds => MyTeam
        .Where(player => player.CellId != LocalPlayerCellId && player.ChampionId > 0)
        .Select(player => player.ChampionId)
        .Concat(Actions
            .SelectMany(group => group)
            .Where(action =>
                action.ActorCellId != LocalPlayerCellId
                && action.ChampionId > 0
                && !action.Completed
                && string.Equals(action.Type, "pick", StringComparison.OrdinalIgnoreCase))
            .Select(action => action.ChampionId))
        .ToHashSet();

    public ChampionSelectAction? CurrentAction(string type) => Actions
        .SelectMany(group => group)
        .FirstOrDefault(action =>
            action.ActorCellId == LocalPlayerCellId
            && action.IsInProgress
            && !action.Completed
            && string.Equals(action.Type, type, StringComparison.OrdinalIgnoreCase));

    public ChampionSelectAction? CurrentLocalAction() => Actions
        .SelectMany(group => group)
        .Where(action =>
            action.ActorCellId == LocalPlayerCellId
            && action.IsInProgress
            && !action.Completed)
        .LastOrDefault();

    public ChampionSelectAction? OpenAction(string type) => Actions
        .SelectMany(group => group)
        .FirstOrDefault(action =>
            action.ActorCellId == LocalPlayerCellId
            && !action.Completed
            && string.Equals(action.Type, type, StringComparison.OrdinalIgnoreCase));
}

public sealed record ChampionSelectBans(
    [property: JsonPropertyName("myTeamBans")] List<int> MyTeamBans,
    [property: JsonPropertyName("theirTeamBans")] List<int> TheirTeamBans);

public sealed record ChampionSelectBenchChampion(
    [property: JsonPropertyName("championId")] int ChampionId);

public sealed record ChampionSelectAction(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("actorCellId")] int ActorCellId,
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("championId")] int ChampionId,
    [property: JsonPropertyName("completed")] bool Completed,
    [property: JsonPropertyName("isInProgress")] bool IsInProgress);

public sealed record ChampionSelectTimer(
    [property: JsonPropertyName("phase")] string? Phase,
    [property: JsonPropertyName("adjustedTimeLeftInPhase")] long AdjustedTimeLeftInPhase = 0,
    [property: JsonPropertyName("totalTimeInPhase")] long TotalTimeInPhase = 0);

public sealed record ChampionSelectPlayer(
    [property: JsonPropertyName("cellId")] int CellId,
    [property: JsonPropertyName("championId")] int ChampionId,
    [property: JsonPropertyName("summonerId")] long SummonerId,
    [property: JsonPropertyName("assignedPosition")] string? AssignedPosition);

public sealed record ChampionTradeRequest(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("cellId")] int CellId,
    [property: JsonPropertyName("championId")] int ChampionId)
{
    public bool IsPending => string.Equals(State, "AVAILABLE", StringComparison.OrdinalIgnoreCase)
        || string.Equals(State, "RECEIVED", StringComparison.OrdinalIgnoreCase)
        || string.Equals(State, "SENT", StringComparison.OrdinalIgnoreCase);
}

public sealed record GameflowSession(
    [property: JsonPropertyName("gameData")] GameflowGameData? GameData)
{
    [JsonPropertyName("phase")]
    public string? Phase { get; init; }

    [JsonPropertyName("properties")]
    public GameflowProperties? Properties { get; init; }

    public int? MapId => GameData?.Map?.Id ?? GameData?.Map?.MapId ?? GameData?.Queue?.MapId;
    public string? GameMode => GameData?.Queue?.GameMode ?? GameData?.Map?.GameMode;
    public bool SuppressRunesMasteriesPerks =>
        Properties?.SuppressRunesMasteriesPerks == true || GameData?.Properties?.SuppressRunesMasteriesPerks == true;
}

public sealed record GameflowGameData(
    [property: JsonPropertyName("queue")] GameflowQueue? Queue)
{
    [JsonPropertyName("map")]
    public GameflowMap? Map { get; init; }

    [JsonPropertyName("properties")]
    public GameflowProperties? Properties { get; init; }
}

public sealed record GameflowQueue(
    [property: JsonPropertyName("id")] int? Id,
    [property: JsonPropertyName("queueId")] int? QueueId,
    [property: JsonPropertyName("gameMode")] string? GameMode)
{
    [JsonPropertyName("mapId")]
    public int? MapId { get; init; }
}

public sealed record GameflowMap(
    [property: JsonPropertyName("id")] int? Id,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("gameMode")] string? GameMode,
    [property: JsonPropertyName("assets")] GameModeMapAssetCollection? Assets,
    [property: JsonPropertyName("mapId")] int? MapId = null);

public sealed record GameflowProperties(
    [property: JsonPropertyName("suppressRunesMasteriesPerks")] bool SuppressRunesMasteriesPerks);

public sealed record ActiveGameState(
    LiveGameStats? Stats,
    LiveActivePlayer? ActivePlayer,
    IReadOnlyList<LivePlayer> Players);

public sealed record LiveGameStats(
    [property: JsonPropertyName("gameMode")] string? GameMode,
    [property: JsonPropertyName("gameTime")] double GameTime,
    [property: JsonPropertyName("mapName")] string? MapName);

public sealed record LiveActivePlayer(
    [property: JsonPropertyName("summonerName")] string? SummonerName,
    [property: JsonPropertyName("championStats")] LiveChampionStats? ChampionStats,
    [property: JsonPropertyName("currentGold")] double CurrentGold,
    [property: JsonPropertyName("fullRunes")] LiveFullRunes? FullRunes);

public sealed record LiveChampionStats(
    [property: JsonPropertyName("level")] int Level);

public sealed record LiveFullRunes(
    [property: JsonPropertyName("generalRunes")] List<LiveRune>? GeneralRunes,
    [property: JsonPropertyName("keystone")] LiveRune? Keystone);

public sealed record LiveRune(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("displayName")] string? DisplayName);

public sealed record LivePlayer(
    [property: JsonPropertyName("summonerName")] string? SummonerName,
    [property: JsonPropertyName("championName")] string? ChampionName,
    [property: JsonPropertyName("team")] string? Team,
    [property: JsonPropertyName("level")] int Level,
    [property: JsonPropertyName("scores")] LiveScores? Scores,
    [property: JsonPropertyName("items")] List<LiveItem>? Items);

public sealed record LiveScores(
    [property: JsonPropertyName("kills")] int Kills,
    [property: JsonPropertyName("deaths")] int Deaths,
    [property: JsonPropertyName("assists")] int Assists,
    [property: JsonPropertyName("creepScore")] int CreepScore);

public sealed record LiveItem(
    [property: JsonPropertyName("itemID")] int ItemId,
    [property: JsonPropertyName("displayName")] string? DisplayName);

public sealed record RunePage(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("current")] bool Current)
{
    [JsonPropertyName("isActive")]
    public bool IsActive { get; init; }

    public string DisplayName => string.IsNullOrWhiteSpace(Name) ? $"Rune Page {Id}" : Name!;
    public bool IsCurrentPage => Current || IsActive;
}

public sealed record MatchAverages(double Kda, double CreepScore, double GoldEarned, double DamageDealt, int SampleSize)
{
    public bool HasSample => SampleSize > 0;
}

public sealed class SessionTracker(DateTime startedAtUtc)
{
    private readonly HashSet<string> _known = [];
    private readonly List<bool> _resultsNewestFirst = [];

    public int Matches => _resultsNewestFirst.Count;
    public int Wins => _resultsNewestFirst.Count(win => win);
    public int Losses => Matches - Wins;
    public int Streak => _resultsNewestFirst.Count == 0
        ? 0
        : _resultsNewestFirst.TakeWhile(win => win == _resultsNewestFirst[0]).Count() * (_resultsNewestFirst[0] ? 1 : -1);

    public void Observe(IReadOnlyList<MatchHistoryEntry> matches)
    {
        var counted = new List<bool>();
        foreach (var match in matches)
        {
            if (!_known.Add(MatchKey(match)))
            {
                continue;
            }

            // Only matches with a readable timestamp at or after the session start count;
            // old history re-sent by LCU and undated entries stay out of the tally.
            if (PlayedAt(match) is not { } playedAt || playedAt < startedAtUtc)
            {
                continue;
            }

            counted.Add(match.Win);
        }

        if (counted.Count > 0)
        {
            _resultsNewestFirst.InsertRange(0, counted);
        }
    }

    public string Summary(DateTime nowUtc)
    {
        if (Matches == 0)
        {
            return $"No matches this session · {Duration(startedAtUtc, nowUtc)}";
        }

        var winrate = Wins / (double)Matches;
        var streak = Streak == 0
            ? "0"
            : Streak > 0
                ? $"{Streak} win{(Streak == 1 ? "" : "s")}"
                : $"{-Streak} loss{(-Streak == 1 ? "" : "s")}";
        return $"{Matches} matches · {Wins}W {Losses}L · {winrate:P0} winrate · streak {streak} · {Duration(startedAtUtc, nowUtc)}";
    }

    public static string Duration(DateTime startedAtUtc, DateTime nowUtc)
    {
        var elapsed = nowUtc - startedAtUtc;
        return elapsed.TotalHours >= 1
            ? $"{(int)elapsed.TotalHours}h {elapsed.Minutes:00}m"
            : $"{Math.Max(0, elapsed.Minutes)}m";
    }

    private static string MatchKey(MatchHistoryEntry match) =>
        $"{match.ChampionId}|{match.PlayedAt}|{match.Kills}|{match.Deaths}|{match.Assists}|{match.Win}";

    private static DateTime? PlayedAt(MatchHistoryEntry match) =>
        DateTime.TryParse(
            match.PlayedAt,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
            out var value)
            ? value
            : null;
}

public sealed record MatchMetricDelta(string Label, string ValueText, string AverageText, string DeltaText, double Delta)
{
    public bool IsHigher => Delta > 0;
    public bool IsLower => Delta < 0;
    public string DisplayText => $"{Label} {ValueText} ({DeltaText} vs your avg {AverageText})";
}

public static class MatchAverageCalculator
{
    public static MatchAverages Average(IReadOnlyList<MatchHistoryEntry> matches)
    {
        if (matches.Count == 0)
        {
            return new(0, 0, 0, 0, 0);
        }

        return new(
            matches.Average(KdaRatio),
            matches.Average(match => (double)match.CreepScore),
            matches.Average(match => (double)match.GoldEarned),
            matches.Average(match => (double)match.DamageDealt),
            matches.Count);
    }

    public static double KdaRatio(MatchHistoryEntry match) =>
        (match.Kills + match.Assists) / (double)Math.Max(1, match.Deaths);

    public static IReadOnlyList<MatchMetricDelta> Deltas(MatchHistoryEntry match, MatchAverages averages)
    {
        if (!averages.HasSample)
        {
            return [];
        }

        return
        [
            Metric("KDA", KdaRatio(match), averages.Kda, "0.00"),
            Metric("CS", match.CreepScore, averages.CreepScore, "0"),
            Metric("Gold", match.GoldEarned, averages.GoldEarned, "0"),
            Metric("Damage", match.DamageDealt, averages.DamageDealt, "0")
        ];
    }

    private static MatchMetricDelta Metric(string label, double value, double average, string format)
    {
        var delta = value - average;
        var magnitude = Math.Abs(delta).ToString(format, CultureInfo.InvariantCulture);
        var deltaText = delta == 0 ? "0" : (delta > 0 ? "+" : "-") + magnitude;
        return new(
            label,
            value.ToString(format, CultureInfo.InvariantCulture),
            average.ToString(format, CultureInfo.InvariantCulture),
            deltaText,
            delta);
    }
}

public static class MatchHistoryCsv
{
    public const string Header = "Champion,Queue,Result,Kills,Deaths,Assists,CreepScore,Gold,Damage,MultiKill,Items,Duration,PlayedAt";

    public static string Build(IEnumerable<MatchHistoryEntry> matches) =>
        string.Join(Environment.NewLine, new[] { Header }.Concat(matches.Select(Row)));

    private static string Row(MatchHistoryEntry match) => string.Join(
        ",",
        Escape(match.Champion),
        Escape(match.Queue),
        match.Win ? "Win" : "Loss",
        match.Kills,
        match.Deaths,
        match.Assists,
        match.CreepScore,
        match.GoldEarned,
        match.DamageDealt,
        match.LargestMultiKill,
        Escape(string.Join(" ", match.ItemIds)),
        Escape(match.Duration),
        Escape(match.PlayedAt));

    private static string Escape(string value) =>
        value.IndexOfAny([',', '"', '\n', '\r']) < 0
            ? value
            : $"\"{value.Replace("\"", "\"\"")}\"";
}
