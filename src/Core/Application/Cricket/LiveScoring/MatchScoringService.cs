using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using FSH.WebApi.Application.Common.Notifications;
using FSH.WebApi.Application.Cricket.Rankings;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;
using LiveMatchScoreEntity = FSH.WebApi.Domain.Cricket.LiveMatchScore.LiveMatchScore;
using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;
using PlayerAwardEntity = FSH.WebApi.Domain.Cricket.PlayerAwards.PlayerAward;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TeamMatchStatsEntity = FSH.WebApi.Domain.Cricket.TeamMatchStatistics.TeamMatchStatistics;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.LiveScoring;

public interface IMatchScoringService : ITransientService
{
    Task<MatchScoreboardDto> RecalculateAndBroadcastAsync(
        Guid matchId,
        Guid? strikerPlayerId = null,
        Guid? nonStrikerPlayerId = null,
        Guid? currentBowlerId = null,
        string? latestCommentary = null,
        bool broadcast = true,
        CancellationToken cancellationToken = default);

    Task<MatchScoreboardDto> GetScoreboardAsync(Guid matchId, CancellationToken cancellationToken = default);

    Task<MatchScorecardDto> GetScorecardAsync(Guid matchId, CancellationToken cancellationToken = default);

    string GenerateBallCommentary(
        BallByBallEntity ball,
        string? batsmanName,
        string? bowlerName,
        string? dismissedName);
}

public static class CricketScoringMath
{
    public static bool IsIllegalDelivery(string? extraType)
    {
        if (string.IsNullOrWhiteSpace(extraType))
        {
            return false;
        }

        string normalized = extraType.Trim().ToLowerInvariant();
        return normalized is "wide" or "wd" or "noball" or "no-ball" or "no ball" or "nb";
    }

    public static bool IsWide(string? extraType)
    {
        if (string.IsNullOrWhiteSpace(extraType)) return false;
        string n = extraType.Trim().ToLowerInvariant();
        return n is "wide" or "wd";
    }

    public static bool IsNoBall(string? extraType)
    {
        if (string.IsNullOrWhiteSpace(extraType)) return false;
        string n = extraType.Trim().ToLowerInvariant();
        return n is "noball" or "no-ball" or "no ball" or "nb";
    }

    public static bool IsBye(string? extraType)
    {
        if (string.IsNullOrWhiteSpace(extraType)) return false;
        string n = extraType.Trim().ToLowerInvariant();
        return n is "bye" or "b";
    }

    public static bool IsLegBye(string? extraType)
    {
        if (string.IsNullOrWhiteSpace(extraType)) return false;
        string n = extraType.Trim().ToLowerInvariant();
        return n is "legbye" or "leg-bye" or "leg bye" or "lb";
    }

    public static decimal LegalBallsToOversNotation(int legalBalls, int ballsPerOver = 6)
    {
        if (ballsPerOver <= 0) ballsPerOver = 6;
        int completedOvers = legalBalls / ballsPerOver;
        int remainingBalls = legalBalls % ballsPerOver;
        return completedOvers + (remainingBalls / 10m);
    }

    public static decimal OversNotationToDecimalOvers(decimal oversNotation, int ballsPerOver = 6)
    {
        if (ballsPerOver <= 0) ballsPerOver = 6;
        int completedOvers = (int)Math.Floor(oversNotation);
        int balls = (int)Math.Round((oversNotation - completedOvers) * 10m, 0);
        if (balls >= ballsPerOver)
        {
            completedOvers += balls / ballsPerOver;
            balls %= ballsPerOver;
        }

        return completedOvers + ((decimal)balls / ballsPerOver);
    }

    public static decimal CalculateRunRate(int runs, int legalBalls, int ballsPerOver = 6)
    {
        if (legalBalls <= 0) return 0m;
        if (ballsPerOver <= 0) ballsPerOver = 6;
        decimal decimalOvers = (decimal)legalBalls / ballsPerOver;
        return Math.Round(runs / decimalOvers, 2);
    }

    public static string ToBallToken(BallByBallEntity ball)
    {
        if (ball.IsWicket) return "W";
        if (IsWide(ball.ExtraType)) return ball.ExtraRuns > 1 ? $"{ball.ExtraRuns}WD" : "WD";
        if (IsNoBall(ball.ExtraType)) return (ball.RunsScored + ball.ExtraRuns) > 1 ? $"{ball.RunsScored}NB" : "NB";
        if (IsBye(ball.ExtraType)) return $"{ball.ExtraRuns}B";
        if (IsLegBye(ball.ExtraType)) return $"{ball.ExtraRuns}LB";
        return ball.RunsScored.ToString();
    }
}

public class MatchScoringService : IMatchScoringService
{
    private readonly IRepositoryWithEvents<Match> _matchRepository;
    private readonly IReadRepository<Team> _teamRepository;
    private readonly IReadRepository<Player> _playerRepository;
    private readonly IReadRepository<TournamentRulesEntity> _rulesRepository;
    private readonly IReadRepository<BallByBallEntity> _ballRepository;
    private readonly IRepositoryWithEvents<MatchInningsEntity> _inningsRepository;
    private readonly IRepositoryWithEvents<LiveMatchScoreEntity> _liveScoreRepository;
    private readonly IRepositoryWithEvents<PlayerMatchStatsEntity> _playerStatsRepository;
    private readonly IRepositoryWithEvents<TeamMatchStatsEntity> _teamStatsRepository;
    private readonly IReadRepository<MatchTossEntity> _tossRepository;
    private readonly IRepositoryWithEvents<MatchResultEntity> _resultRepository;
    private readonly IReadRepository<MatchCommentaryEntity> _commentaryRepository;
    private readonly IReadRepository<MatchOfficialEntity> _officialRepository;
    private readonly IReadRepository<PlayerAwardEntity> _awardRepository;
    private readonly ILiveScoreBroadcaster _broadcaster;
    private readonly ICricketRankingService _rankingService;
    private readonly IWhatsAppNotificationService _whatsAppService;
    private readonly ILogger<MatchScoringService> _logger;

    public MatchScoringService(
        IRepositoryWithEvents<Match> matchRepository,
        IReadRepository<Team> teamRepository,
        IReadRepository<Player> playerRepository,
        IReadRepository<TournamentRulesEntity> rulesRepository,
        IReadRepository<BallByBallEntity> ballRepository,
        IRepositoryWithEvents<MatchInningsEntity> inningsRepository,
        IRepositoryWithEvents<LiveMatchScoreEntity> liveScoreRepository,
        IRepositoryWithEvents<PlayerMatchStatsEntity> playerStatsRepository,
        IRepositoryWithEvents<TeamMatchStatsEntity> teamStatsRepository,
        IReadRepository<MatchTossEntity> tossRepository,
        IRepositoryWithEvents<MatchResultEntity> resultRepository,
        IReadRepository<MatchCommentaryEntity> commentaryRepository,
        IReadRepository<MatchOfficialEntity> officialRepository,
        IReadRepository<PlayerAwardEntity> awardRepository,
        ILiveScoreBroadcaster broadcaster,
        ICricketRankingService rankingService,
        IWhatsAppNotificationService whatsAppService,
        ILogger<MatchScoringService> logger)
    {
        _matchRepository = matchRepository;
        _teamRepository = teamRepository;
        _playerRepository = playerRepository;
        _rulesRepository = rulesRepository;
        _ballRepository = ballRepository;
        _inningsRepository = inningsRepository;
        _liveScoreRepository = liveScoreRepository;
        _playerStatsRepository = playerStatsRepository;
        _teamStatsRepository = teamStatsRepository;
        _tossRepository = tossRepository;
        _resultRepository = resultRepository;
        _commentaryRepository = commentaryRepository;
        _officialRepository = officialRepository;
        _awardRepository = awardRepository;
        _broadcaster = broadcaster;
        _rankingService = rankingService;
        _whatsAppService = whatsAppService;
        _logger = logger;
    }

    public async Task<MatchScoreboardDto> RecalculateAndBroadcastAsync(
        Guid matchId,
        Guid? strikerPlayerId = null,
        Guid? nonStrikerPlayerId = null,
        Guid? currentBowlerId = null,
        string? latestCommentary = null,
        bool broadcast = true,
        CancellationToken cancellationToken = default)
    {
        var totalSw = Stopwatch.StartNew();
        var stepSw = Stopwatch.StartNew();

        var match = await _matchRepository.GetByIdAsync(matchId, cancellationToken)
            ?? throw new NotFoundException($"Match {matchId} not found.");

        var rules = await _rulesRepository.FirstOrDefaultAsync(new RulesByTournamentSpec(match.TournamentId), cancellationToken);
        int ballsPerOver = rules?.BallsPerOver > 0 ? rules.BallsPerOver : 6;
        int totalMatchOvers = match.TotalOvers > 0 ? match.TotalOvers : (rules?.OversPerInnings ?? 20);
        int totalMatchBalls = totalMatchOvers * ballsPerOver;

        var balls = await _ballRepository.ListAsync(new BallsByMatchSpec(matchId), cancellationToken);

        var existingInnings = await _inningsRepository.ListAsync(new InningsByMatchSpec(matchId), cancellationToken);

        var toss = await _tossRepository.FirstOrDefaultAsync(new TossByMatchSpec(matchId), cancellationToken);

        Guid defaultFirstBat = toss?.BattingFirstTeamId ?? match.TeamAId;
        Guid defaultFirstBowl = toss?.BowlingFirstTeamId ?? (defaultFirstBat == match.TeamAId ? match.TeamBId : match.TeamAId);

        var inningsNumbers = balls.Select(b => b.InningsNumber)
            .Union(existingInnings.Select(i => i.InningsNumber))
            .OrderBy(n => n)
            .ToList();

        if (inningsNumbers.Count == 0)
        {
            inningsNumbers.Add(1);
        }

        // Update MatchInnings and TeamMatchStatistics per innings
        var existingTeamStats = await _teamStatsRepository.ListAsync(new TeamStatsByMatchSpec(matchId), cancellationToken);

        var inningsTotals = new Dictionary<int, (int Runs, int Wickets, int LegalBalls, decimal Overs, int Extras, Guid BattingTeamId, Guid BowlingTeamId, bool IsCompleted)>();
        int? firstInningsTarget = null;

        foreach (int inningsNumber in inningsNumbers)
        {
            var innBalls = balls.Where(b => b.InningsNumber == inningsNumber).ToList();
            var innEntity = existingInnings.FirstOrDefault(i => i.InningsNumber == inningsNumber);

            Guid battingTeamId = innEntity?.BattingTeamId
                ?? (inningsNumber % 2 == 1 ? defaultFirstBat : defaultFirstBowl);
            Guid bowlingTeamId = innEntity?.BowlingTeamId
                ?? (inningsNumber % 2 == 1 ? defaultFirstBowl : defaultFirstBat);

            int runs = innBalls.Sum(b => b.RunsScored + b.ExtraRuns);
            int wickets = innBalls.Count(b => b.IsWicket);
            int legalBalls = innBalls.Count(b => !CricketScoringMath.IsIllegalDelivery(b.ExtraType));
            decimal overs = CricketScoringMath.LegalBallsToOversNotation(legalBalls, ballsPerOver);
            int extras = innBalls.Sum(b => b.ExtraRuns);
            int wides = innBalls.Where(b => CricketScoringMath.IsWide(b.ExtraType)).Sum(b => b.ExtraRuns);
            int noBalls = innBalls.Where(b => CricketScoringMath.IsNoBall(b.ExtraType)).Sum(b => b.ExtraRuns);
            int byes = innBalls.Where(b => CricketScoringMath.IsBye(b.ExtraType)).Sum(b => b.ExtraRuns);
            int legByes = innBalls.Where(b => CricketScoringMath.IsLegBye(b.ExtraType)).Sum(b => b.ExtraRuns);
            int fours = innBalls.Count(b => b.RunsScored == 4 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType));
            int sixes = innBalls.Count(b => b.RunsScored == 6 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType));
            int dotBalls = innBalls.Count(b => b.RunsScored == 0 && b.ExtraRuns == 0 && !CricketScoringMath.IsIllegalDelivery(b.ExtraType));
            decimal runRate = CricketScoringMath.CalculateRunRate(runs, legalBalls, ballsPerOver);

            bool targetReached = inningsNumber == 2 && firstInningsTarget.HasValue && runs >= firstInningsTarget.Value;
            bool isCompleted = wickets >= 10 || legalBalls >= totalMatchBalls || targetReached;

            if (inningsNumber == 1)
            {
                firstInningsTarget = runs + 1;
            }

            if (innEntity is null)
            {
                innEntity = new MatchInningsEntity(matchId, inningsNumber, battingTeamId, bowlingTeamId, runs, wickets, overs, isCompleted);
                await _inningsRepository.AddAsync(innEntity, cancellationToken);
                existingInnings.Add(innEntity);
            }
            else if (innBalls.Count > 0 || innEntity.IsCompleted != isCompleted)
            {
                innEntity.Update(inningsNumber, battingTeamId, bowlingTeamId, runs, wickets, overs, isCompleted);
                await _inningsRepository.UpdateAsync(innEntity, cancellationToken);
            }

            var teamStat = existingTeamStats.FirstOrDefault(t => t.InningsNumber == inningsNumber);
            if (teamStat is null)
            {
                teamStat = new TeamMatchStatsEntity(matchId, match.TournamentId, battingTeamId, inningsNumber);
                teamStat.UpdateStats(battingTeamId, runs, wickets, overs, runRate, extras, wides, noBalls, byes, legByes, fours, sixes, dotBalls);
                await _teamStatsRepository.AddAsync(teamStat, cancellationToken);
                existingTeamStats.Add(teamStat);
            }
            else
            {
                teamStat.UpdateStats(battingTeamId, runs, wickets, overs, runRate, extras, wides, noBalls, byes, legByes, fours, sixes, dotBalls);
                await _teamStatsRepository.UpdateAsync(teamStat, cancellationToken);
            }

            inningsTotals[inningsNumber] = (runs, wickets, legalBalls, overs, extras, battingTeamId, bowlingTeamId, isCompleted);
        }

        long loadMs = stepSw.ElapsedMilliseconds;
        stepSw.Restart();

        // Recalculate PlayerMatchStatistics from balls (also ensuring non-striker has a row)
        await RecalculatePlayerStatsAsync(match, balls, inningsTotals, ballsPerOver, nonStrikerPlayerId, cancellationToken);

        long playerStatsMs = stepSw.ElapsedMilliseconds;
        stepSw.Restart();

        // Auto-update MatchStatus and MatchResult based on innings completion
        var result = await _resultRepository.FirstOrDefaultAsync(new ResultByMatchSpec(matchId), cancellationToken);

        bool isAbandoned = string.Equals(match.MatchStatus, "Abandoned", StringComparison.OrdinalIgnoreCase);
        bool hasFirst = inningsTotals.TryGetValue(1, out var inn1Total);
        bool hasSecond = inningsTotals.TryGetValue(2, out var inn2Total);
        bool secondHasActivity = hasSecond && (inn2Total.LegalBalls > 0 || inn2Total.Runs > 0 || inn2Total.Wickets > 0);
        bool shouldRecalculateRankings = false;

        string? whatsAppEventTitle = null;
        string? whatsAppEventMessage = null;

        if (!isAbandoned)
        {
            if (result is not null)
            {
                if (!string.Equals(match.MatchStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    match.UpdateStatus("Completed");
                    await _matchRepository.UpdateAsync(match, cancellationToken);
                    shouldRecalculateRankings = true;
                    whatsAppEventTitle = "Match Completed";
                    whatsAppEventMessage = result.ResultDescription ?? $"Final result: {result.ResultType}";
                }
            }
            else if (hasFirst && hasSecond && inn2Total.IsCompleted)
            {
                var teams = (await _teamRepository.ListAsync(new TeamsByIdsSpec(new[] { inn1Total.BattingTeamId, inn2Total.BattingTeamId }), cancellationToken))
                    .ToDictionary(t => t.Id, t => t.Name);
                string TeamNameOf(Guid id) => teams.TryGetValue(id, out var n) ? n : "Team";

                Guid? winnerTeamId = null;
                int? winByRuns = null;
                int? winByWickets = null;
                string resultType;
                string resultDescription;

                if (inn2Total.Runs > inn1Total.Runs)
                {
                    winnerTeamId = inn2Total.BattingTeamId;
                    winByWickets = Math.Max(1, 10 - inn2Total.Wickets);
                    resultType = "Win";
                    resultDescription = $"{TeamNameOf(inn2Total.BattingTeamId)} won by {winByWickets} wicket{(winByWickets == 1 ? string.Empty : "s")}";
                }
                else if (inn2Total.Runs < inn1Total.Runs)
                {
                    winnerTeamId = inn1Total.BattingTeamId;
                    winByRuns = inn1Total.Runs - inn2Total.Runs;
                    resultType = "Win";
                    resultDescription = $"{TeamNameOf(inn1Total.BattingTeamId)} won by {winByRuns} run{(winByRuns == 1 ? string.Empty : "s")}";
                }
                else
                {
                    resultType = "Tie";
                    resultDescription = "Match Tied";
                }

                result = new MatchResultEntity(matchId, winnerTeamId, resultType, winByRuns, winByWickets, resultDescription);
                await _resultRepository.AddAsync(result, cancellationToken);

                match.UpdateStatus("Completed");
                await _matchRepository.UpdateAsync(match, cancellationToken);
                shouldRecalculateRankings = true;
                whatsAppEventTitle = "Match Completed";
                whatsAppEventMessage = $"{resultDescription}. Final: {TeamNameOf(inn1Total.BattingTeamId)} {inn1Total.Runs}/{inn1Total.Wickets} vs {TeamNameOf(inn2Total.BattingTeamId)} {inn2Total.Runs}/{inn2Total.Wickets}.";
            }
            else if (hasFirst && inn1Total.IsCompleted && !secondHasActivity)
            {
                if (!string.Equals(match.MatchStatus, "Innings Break", StringComparison.OrdinalIgnoreCase))
                {
                    match.UpdateStatus("Innings Break");
                    await _matchRepository.UpdateAsync(match, cancellationToken);
                    shouldRecalculateRankings = true;

                    var teams = (await _teamRepository.ListAsync(new TeamsByIdsSpec(new[] { inn1Total.BattingTeamId, inn1Total.BowlingTeamId }), cancellationToken))
                        .ToDictionary(t => t.Id, t => t.Name);
                    string batTeam = teams.TryGetValue(inn1Total.BattingTeamId, out var bt) ? bt : "Team 1";
                    string chaseTeam = teams.TryGetValue(inn1Total.BowlingTeamId, out var ct) ? ct : "Team 2";
                    int target = inn1Total.Runs + 1;
                    whatsAppEventTitle = "Innings Break";
                    whatsAppEventMessage = $"{batTeam} scored {inn1Total.Runs}/{inn1Total.Wickets} ({inn1Total.Overs} ov). {chaseTeam} needs {target} runs in {totalMatchBalls} balls to win.";
                }
            }
            else if (balls.Count > 0 && !string.Equals(match.MatchStatus, "Live", StringComparison.OrdinalIgnoreCase))
            {
                match.UpdateStatus("Live");
                await _matchRepository.UpdateAsync(match, cancellationToken);
                whatsAppEventTitle = "Match Started";
                whatsAppEventMessage = "Live match action is underway! Follow ball-by-ball updates on ScoreView.";
            }
        }

        if (!string.IsNullOrWhiteSpace(whatsAppEventMessage))
        {
            await _whatsAppService.SendMatchEventToOptInUsersAsync(whatsAppEventTitle ?? "Match Update", whatsAppEventMessage, cancellationToken);
        }

        // Recalculate match player ranking points only on innings break / match completion
        if (shouldRecalculateRankings)
        {
            await _rankingService.RecalculateMatchAsync(match.Id, cancellationToken);
        }

        long statusAndRankingMs = stepSw.ElapsedMilliseconds;
        stepSw.Restart();

        // Determine current live innings & snapshot
        int currentInnings = inningsNumbers.Max();
        var current = inningsTotals[currentInnings];
        var currentInningsBalls = balls.Where(b => b.InningsNumber == currentInnings).ToList();
        var lastBall = balls.LastOrDefault();

        int? targetRuns = null;
        int? requiredRuns = null;
        int? remainingBalls = null;
        decimal requiredRunRate = 0m;

        if (currentInnings == 2 && inningsTotals.TryGetValue(1, out var firstInnings))
        {
            targetRuns = firstInnings.Runs + 1;
            requiredRuns = Math.Max(0, targetRuns.Value - current.Runs);
            remainingBalls = Math.Max(0, totalMatchBalls - current.LegalBalls);
            requiredRunRate = remainingBalls > 0
                ? CricketScoringMath.CalculateRunRate(requiredRuns.Value, remainingBalls.Value, ballsPerOver)
                : 0m;
        }
        else if (currentInnings == 1 && hasFirst && inn1Total.IsCompleted)
        {
            targetRuns = inn1Total.Runs + 1;
            requiredRuns = targetRuns;
            remainingBalls = totalMatchBalls;
        }

        decimal crr = CricketScoringMath.CalculateRunRate(current.Runs, current.LegalBalls, ballsPerOver);
        var recentBallTokens = currentInningsBalls.TakeLast(12).Select(CricketScoringMath.ToBallToken).ToList();
        string recentBallsJson = JsonSerializer.Serialize(recentBallTokens);
        string? lastBallSummary = lastBall is null
            ? null
            : $"{lastBall.OverNumber}.{lastBall.BallNumber} - {CricketScoringMath.ToBallToken(lastBall)}";

        var existingSnapshot = await _liveScoreRepository.FirstOrDefaultAsync(new LiveScoreByMatchSpec(matchId), cancellationToken);

        bool isMatchFinished = string.Equals(match.MatchStatus, "Completed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(match.MatchStatus, "Abandoned", StringComparison.OrdinalIgnoreCase);

        Guid? effectiveStriker = null;
        Guid? effectiveNonStriker = null;
        Guid? effectiveBowler = null;

        if (!isMatchFinished)
        {
            effectiveStriker = strikerPlayerId ?? lastBall?.BatsmanId ?? existingSnapshot?.StrikerPlayerId;
            effectiveNonStriker = nonStrikerPlayerId ?? existingSnapshot?.NonStrikerPlayerId;
            effectiveBowler = currentBowlerId ?? lastBall?.BowlerId ?? existingSnapshot?.CurrentBowlerId;

            if (lastBall is not null && effectiveStriker.HasValue && effectiveNonStriker.HasValue)
            {
                bool isByeOrLegBye = CricketScoringMath.IsBye(lastBall.ExtraType) || CricketScoringMath.IsLegBye(lastBall.ExtraType);
                int runsCrossed = isByeOrLegBye ? lastBall.ExtraRuns : lastBall.RunsScored;
                bool oddRuns = runsCrossed % 2 == 1;
                bool overEnded = !CricketScoringMath.IsIllegalDelivery(lastBall.ExtraType)
                    && current.LegalBalls > 0
                    && current.LegalBalls % ballsPerOver == 0;

                if (oddRuns ^ overEnded)
                {
                    (effectiveStriker, effectiveNonStriker) = (effectiveNonStriker, effectiveStriker);
                }
            }
        }

        if (existingSnapshot is null)
        {
            existingSnapshot = new LiveMatchScoreEntity(matchId);
            existingSnapshot.UpdateSnapshot(
                currentInnings,
                current.BattingTeamId,
                current.BowlingTeamId,
                current.Runs,
                current.Wickets,
                current.Overs,
                lastBall?.OverNumber ?? 0,
                lastBall?.BallNumber ?? 0,
                targetRuns,
                requiredRuns,
                remainingBalls,
                crr,
                requiredRunRate,
                effectiveStriker,
                effectiveNonStriker,
                effectiveBowler,
                lastBallSummary,
                recentBallsJson,
                current.Extras,
                match.MatchStatus);
            await _liveScoreRepository.AddAsync(existingSnapshot, cancellationToken);
        }
        else
        {
            existingSnapshot.UpdateSnapshot(
                currentInnings,
                current.BattingTeamId,
                current.BowlingTeamId,
                current.Runs,
                current.Wickets,
                current.Overs,
                lastBall?.OverNumber ?? 0,
                lastBall?.BallNumber ?? 0,
                targetRuns,
                requiredRuns,
                remainingBalls,
                crr,
                requiredRunRate,
                effectiveStriker,
                effectiveNonStriker,
                effectiveBowler,
                lastBallSummary,
                recentBallsJson,
                current.Extras,
                match.MatchStatus);
            await _liveScoreRepository.UpdateAsync(existingSnapshot, cancellationToken);
        }

        long liveScoreMs = stepSw.ElapsedMilliseconds;
        stepSw.Restart();

        var scoreboard = await GetScoreboardAsync(matchId, cancellationToken);

        long scoreboardMs = stepSw.ElapsedMilliseconds;
        stepSw.Restart();

        if (broadcast)
        {
            var notification = new LiveScoreUpdatedNotification
            {
                MatchId = match.Id,
                TournamentId = match.TournamentId,
                InningsNumber = currentInnings,
                OverNumber = lastBall?.OverNumber ?? 0,
                BallNumber = lastBall?.BallNumber ?? 0,
                TotalRuns = current.Runs,
                TotalWickets = current.Wickets,
                TotalOvers = current.Overs,
                CurrentRunRate = crr,
                TargetRuns = targetRuns,
                RequiredRuns = requiredRuns,
                RequiredRunRate = requiredRunRate,
                LastBallSummary = lastBallSummary,
                Commentary = latestCommentary ?? scoreboard.LatestCommentary.FirstOrDefault(),
                MatchStatus = match.MatchStatus,
                Scoreboard = scoreboard,
                UpdatedAt = DateTime.UtcNow
            };

            await _broadcaster.BroadcastMatchUpdateAsync(match.Id, match.TournamentId, notification, cancellationToken);
        }

        long broadcastMs = stepSw.ElapsedMilliseconds;
        _logger.LogInformation(
            "RecalculateAndBroadcastAsync match={MatchId} total={TotalMs}ms (load+innings={LoadMs}ms, playerStats={PlayerStatsMs}ms, status+rank={StatusMs}ms, liveScore={LiveMs}ms, scoreboard={ScoreboardMs}ms, broadcast={BroadcastMs}ms)",
            matchId, totalSw.ElapsedMilliseconds, loadMs, playerStatsMs, statusAndRankingMs, liveScoreMs, scoreboardMs, broadcastMs);

        return scoreboard;
    }

    private async Task RecalculatePlayerStatsAsync(
        Match match,
        List<BallByBallEntity> balls,
        Dictionary<int, (int Runs, int Wickets, int LegalBalls, decimal Overs, int Extras, Guid BattingTeamId, Guid BowlingTeamId, bool IsCompleted)> inningsTotals,
        int ballsPerOver,
        Guid? nonStrikerPlayerId,
        CancellationToken cancellationToken)
    {
        var existingStats = await _playerStatsRepository.ListAsync(new PlayerStatsByMatchSpec(match.Id), cancellationToken);

        var candidatePlayerIds = new HashSet<Guid>();
        foreach (var b in balls)
        {
            if (b.BatsmanId.HasValue) candidatePlayerIds.Add(b.BatsmanId.Value);
            if (b.BowlerId.HasValue) candidatePlayerIds.Add(b.BowlerId.Value);
            if (b.DismissedPlayerId.HasValue) candidatePlayerIds.Add(b.DismissedPlayerId.Value);
        }

        if (nonStrikerPlayerId.HasValue)
        {
            candidatePlayerIds.Add(nonStrikerPlayerId.Value);
        }

        var validPlayerIds = candidatePlayerIds.Count > 0
            ? (await _playerRepository.ListAsync(new PlayersByIdsSpec(candidatePlayerIds), cancellationToken))
                .Select(p => p.Id)
                .ToHashSet()
            : new HashSet<Guid>();

        var playerIds = candidatePlayerIds.Where(id => validPlayerIds.Contains(id)).ToHashSet();
        var toAdd = new List<PlayerMatchStatsEntity>();
        var toUpdate = new List<PlayerMatchStatsEntity>();

        foreach (Guid playerId in playerIds)
        {
            // Batting stats
            var battingBalls = balls.Where(b => b.BatsmanId == playerId).ToList();
            int runsScored = battingBalls.Sum(b => b.RunsScored);
            int ballsFaced = battingBalls.Count(b => !CricketScoringMath.IsWide(b.ExtraType));
            int fours = battingBalls.Count(b => b.RunsScored == 4 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType));
            int sixes = battingBalls.Count(b => b.RunsScored == 6 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType));
            decimal strikeRate = ballsFaced > 0 ? Math.Round((runsScored * 100m) / ballsFaced, 2) : 0m;

            var dismissalBall = balls.FirstOrDefault(b => b.IsWicket && b.DismissedPlayerId == playerId);
            bool isOut = dismissalBall is not null;
            string? dismissalType = dismissalBall?.WicketType;
            Guid? dismissedByBowlerId = dismissalBall?.BowlerId;

            // Bowling stats
            var bowlingBalls = balls.Where(b => b.BowlerId == playerId).ToList();
            int legalBallsBowled = bowlingBalls.Count(b => !CricketScoringMath.IsIllegalDelivery(b.ExtraType));
            decimal oversBowled = CricketScoringMath.LegalBallsToOversNotation(legalBallsBowled, ballsPerOver);
            int wides = bowlingBalls.Count(b => CricketScoringMath.IsWide(b.ExtraType));
            int noBalls = bowlingBalls.Count(b => CricketScoringMath.IsNoBall(b.ExtraType));
            int runsConceded = bowlingBalls
                .Where(b => !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType))
                .Sum(b => b.RunsScored + b.ExtraRuns);
            int wicketsTaken = bowlingBalls.Count(b =>
                b.IsWicket &&
                !string.Equals(b.WicketType, "RunOut", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(b.WicketType, "Run Out", StringComparison.OrdinalIgnoreCase));

            int maidenOvers = bowlingBalls
                .GroupBy(b => (b.InningsNumber, b.OverNumber))
                .Count(g =>
                    g.Count(x => !CricketScoringMath.IsIllegalDelivery(x.ExtraType)) >= ballsPerOver &&
                    g.Where(x => !CricketScoringMath.IsBye(x.ExtraType) && !CricketScoringMath.IsLegBye(x.ExtraType))
                        .Sum(x => x.RunsScored + x.ExtraRuns) == 0);

            decimal economy = CricketScoringMath.CalculateRunRate(runsConceded, legalBallsBowled, ballsPerOver);

            // Team inference
            Guid teamId = match.TeamAId;
            if (battingBalls.Count > 0 && inningsTotals.TryGetValue(battingBalls[0].InningsNumber, out var batInn))
            {
                teamId = batInn.BattingTeamId;
            }
            else if (bowlingBalls.Count > 0 && inningsTotals.TryGetValue(bowlingBalls[0].InningsNumber, out var bowlInn))
            {
                teamId = bowlInn.BowlingTeamId;
            }
            else if (nonStrikerPlayerId.HasValue && playerId == nonStrikerPlayerId.Value && inningsTotals.Count > 0)
            {
                int latestInnings = inningsTotals.Keys.Max();
                teamId = inningsTotals[latestInnings].BattingTeamId;
            }

            var stat = existingStats.FirstOrDefault(s => s.PlayerId == playerId);
            if (stat is null)
            {
                stat = new PlayerMatchStatsEntity(match.Id, match.TournamentId, teamId, playerId);
                stat.UpdateStats(
                    teamId,
                    runsScored,
                    ballsFaced,
                    fours,
                    sixes,
                    strikeRate,
                    isOut,
                    dismissalType,
                    dismissedByBowlerId,
                    oversBowled,
                    legalBallsBowled,
                    maidenOvers,
                    runsConceded,
                    wicketsTaken,
                    economy,
                    wides,
                    noBalls,
                    0,
                    0,
                    0);
                toAdd.Add(stat);
                existingStats.Add(stat);
            }
            else
            {
                bool changed = stat.TeamId != teamId
                    || stat.RunsScored != runsScored
                    || stat.BallsFaced != ballsFaced
                    || stat.Fours != fours
                    || stat.Sixes != sixes
                    || stat.StrikeRate != strikeRate
                    || stat.IsOut != isOut
                    || stat.DismissalType != dismissalType
                    || stat.DismissedByBowlerId != dismissedByBowlerId
                    || stat.OversBowled != oversBowled
                    || stat.LegalBallsBowled != legalBallsBowled
                    || stat.MaidenOvers != maidenOvers
                    || stat.RunsConceded != runsConceded
                    || stat.WicketsTaken != wicketsTaken
                    || stat.EconomyRate != economy
                    || stat.Wides != wides
                    || stat.NoBalls != noBalls;

                if (changed)
                {
                    stat.UpdateStats(
                        teamId,
                        runsScored,
                        ballsFaced,
                        fours,
                        sixes,
                        strikeRate,
                        isOut,
                        dismissalType,
                        dismissedByBowlerId,
                        oversBowled,
                        legalBallsBowled,
                        maidenOvers,
                        runsConceded,
                        wicketsTaken,
                        economy,
                        wides,
                        noBalls,
                        stat.Catches,
                        stat.RunOuts,
                        stat.Stumpings);
                    toUpdate.Add(stat);
                }
            }
        }

        if (toAdd.Count > 0)
        {
            await _playerStatsRepository.AddRangeAsync(toAdd, cancellationToken);
        }

        if (toUpdate.Count > 0)
        {
            await _playerStatsRepository.UpdateRangeAsync(toUpdate, cancellationToken);
        }
    }

    public async Task<MatchScoreboardDto> GetScoreboardAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepository.GetByIdAsync(matchId, cancellationToken)
            ?? throw new NotFoundException($"Match {matchId} not found.");

        var rules = await _rulesRepository.FirstOrDefaultAsync(new RulesByTournamentSpec(match.TournamentId), cancellationToken);
        int ballsPerOver = rules?.BallsPerOver > 0 ? rules.BallsPerOver : 6;

        var live = await _liveScoreRepository.FirstOrDefaultAsync(new LiveScoreByMatchSpec(matchId), cancellationToken);

        var inningsList = await _inningsRepository.ListAsync(new InningsByMatchSpec(matchId), cancellationToken);

        var teamStats = await _teamStatsRepository.ListAsync(new TeamStatsByMatchSpec(matchId), cancellationToken);

        var playerStats = await _playerStatsRepository.ListAsync(new PlayerStatsByMatchSpec(matchId), cancellationToken);

        var teamIds = new HashSet<Guid> { match.TeamAId, match.TeamBId };
        if (live?.BattingTeamId.HasValue == true) teamIds.Add(live.BattingTeamId.Value);
        if (live?.BowlingTeamId.HasValue == true) teamIds.Add(live.BowlingTeamId.Value);
        foreach (var inn in inningsList)
        {
            teamIds.Add(inn.BattingTeamId);
            teamIds.Add(inn.BowlingTeamId);
        }

        var teams = (await _teamRepository.ListAsync(new TeamsByIdsSpec(teamIds), cancellationToken))
            .ToDictionary(t => t.Id, t => t.Name);

        var playerIds = new HashSet<Guid>();
        if (live?.StrikerPlayerId.HasValue == true) playerIds.Add(live.StrikerPlayerId.Value);
        if (live?.NonStrikerPlayerId.HasValue == true) playerIds.Add(live.NonStrikerPlayerId.Value);
        if (live?.CurrentBowlerId.HasValue == true) playerIds.Add(live.CurrentBowlerId.Value);
        foreach (var ps in playerStats) playerIds.Add(ps.PlayerId);

        var players = playerIds.Count > 0
            ? (await _playerRepository.ListAsync(new PlayersByIdsSpec(playerIds), cancellationToken))
                .ToDictionary(p => p.Id, p => p.PlayerName)
            : new Dictionary<Guid, string>();

        var toss = await _tossRepository.FirstOrDefaultAsync(new TossByMatchSpec(matchId), cancellationToken);

        var result = await _resultRepository.FirstOrDefaultAsync(new ResultByMatchSpec(matchId), cancellationToken);

        var commentary = (await _commentaryRepository.ListAsync(new LatestCommentaryByMatchSpec(matchId, 6), cancellationToken))
            .Select(c => $"{c.OverNumber}.{c.BallNumber} {c.CommentaryText}")
            .ToList();

        List<string> recentBalls = new();
        if (!string.IsNullOrWhiteSpace(live?.RecentBallsJson))
        {
            try
            {
                recentBalls = JsonSerializer.Deserialize<List<string>>(live.RecentBallsJson) ?? new();
            }
            catch
            {
                recentBalls = new();
            }
        }

        string TeamName(Guid id) => teams.TryGetValue(id, out var n) ? n : string.Empty;
        PlayerMatchStatisticsDto? ToPlayerDto(Guid? pid)
        {
            if (!pid.HasValue) return null;
            var s = playerStats.FirstOrDefault(p => p.PlayerId == pid.Value);
            if (s is null)
            {
                return new PlayerMatchStatisticsDto
                {
                    MatchId = match.Id,
                    TournamentId = match.TournamentId,
                    TeamId = live?.BattingTeamId ?? match.TeamAId,
                    PlayerId = pid.Value,
                    PlayerName = players.TryGetValue(pid.Value, out var name) ? name : null
                };
            }
            return new PlayerMatchStatisticsDto
            {
                Id = s.Id,
                MatchId = s.MatchId,
                TournamentId = s.TournamentId,
                TeamId = s.TeamId,
                PlayerId = s.PlayerId,
                PlayerName = players.TryGetValue(s.PlayerId, out var pn) ? pn : null,
                RunsScored = s.RunsScored,
                BallsFaced = s.BallsFaced,
                Fours = s.Fours,
                Sixes = s.Sixes,
                StrikeRate = s.StrikeRate,
                IsOut = s.IsOut,
                DismissalType = s.DismissalType,
                DismissedByBowlerId = s.DismissedByBowlerId,
                OversBowled = s.OversBowled,
                LegalBallsBowled = s.LegalBallsBowled,
                MaidenOvers = s.MaidenOvers,
                RunsConceded = s.RunsConceded,
                WicketsTaken = s.WicketsTaken,
                EconomyRate = s.EconomyRate,
                Wides = s.Wides,
                NoBalls = s.NoBalls,
                Catches = s.Catches,
                RunOuts = s.RunOuts,
                Stumpings = s.Stumpings
            };
        }

        string? tossSummary = toss is null
            ? null
            : $"{TeamName(toss.TossWinnerTeamId)} won the toss and elected to {toss.TossDecision.ToLowerInvariant()}";

        string? resultSummary = result is null
            ? null
            : (!string.IsNullOrWhiteSpace(result.ResultDescription)
                ? result.ResultDescription
                : (result.WinnerTeamId.HasValue
                    ? $"{TeamName(result.WinnerTeamId.Value)} won ({result.ResultType})"
                    : result.ResultType));

        bool isFinished = string.Equals(match.MatchStatus, "Completed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(match.MatchStatus, "Abandoned", StringComparison.OrdinalIgnoreCase);

        return new MatchScoreboardDto
        {
            MatchId = match.Id,
            TournamentId = match.TournamentId,
            MatchName = match.MatchName,
            MatchNumber = match.MatchNumber,
            TournamentGroupId = match.TournamentGroupId,
            TournamentRoundId = match.TournamentRoundId,
            MatchDate = match.MatchDate,
            StartTime = match.StartTime,
            TotalOvers = match.TotalOvers,
            MatchStatus = match.MatchStatus,
            TeamAId = match.TeamAId,
            TeamAName = TeamName(match.TeamAId),
            TeamBId = match.TeamBId,
            TeamBName = TeamName(match.TeamBId),
            TossSummary = tossSummary,
            ResultSummary = resultSummary,
            CurrentInningsNumber = live?.CurrentInningsNumber ?? 1,
            BattingTeamId = live?.BattingTeamId,
            BattingTeamName = live?.BattingTeamId.HasValue == true ? TeamName(live.BattingTeamId.Value) : null,
            BowlingTeamId = live?.BowlingTeamId,
            BowlingTeamName = live?.BowlingTeamId.HasValue == true ? TeamName(live.BowlingTeamId.Value) : null,
            TotalRuns = live?.TotalRuns ?? 0,
            TotalWickets = live?.TotalWickets ?? 0,
            CurrentOvers = live?.TotalOvers ?? 0m,
            CurrentRunRate = live?.CurrentRunRate ?? 0m,
            TargetRuns = live?.TargetRuns,
            RequiredRuns = live?.RequiredRuns,
            RemainingBalls = live?.RemainingBalls,
            RequiredRunRate = live?.RequiredRunRate ?? 0m,
            ExtrasTotal = live?.ExtrasTotal ?? 0,
            LastBallSummary = live?.LastBallSummary,
            RecentBalls = recentBalls,
            Striker = isFinished ? null : ToPlayerDto(live?.StrikerPlayerId),
            NonStriker = isFinished ? null : ToPlayerDto(live?.NonStrikerPlayerId),
            CurrentBowler = isFinished ? null : ToPlayerDto(live?.CurrentBowlerId),
            Innings = inningsList.Select(i =>
            {
                var ts = teamStats.FirstOrDefault(t => t.InningsNumber == i.InningsNumber);
                decimal decOvers = CricketScoringMath.OversNotationToDecimalOvers(i.TotalOvers, ballsPerOver);
                return new InningsSummaryDto
                {
                    InningsNumber = i.InningsNumber,
                    BattingTeamId = i.BattingTeamId,
                    BattingTeamName = TeamName(i.BattingTeamId),
                    BowlingTeamId = i.BowlingTeamId,
                    BowlingTeamName = TeamName(i.BowlingTeamId),
                    TotalRuns = i.TotalRuns,
                    TotalWickets = i.TotalWickets,
                    TotalOvers = i.TotalOvers,
                    RunRate = ts?.RunRate ?? (decOvers > 0 ? Math.Round(i.TotalRuns / decOvers, 2) : 0m),
                    Extras = ts?.Extras ?? 0,
                    IsCompleted = i.IsCompleted
                };
            }).ToList(),
            LatestCommentary = commentary,
            LastUpdatedOn = live?.LastUpdatedOn ?? DateTime.UtcNow
        };
    }

    public async Task<MatchScorecardDto> GetScorecardAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepository.GetByIdAsync(matchId, cancellationToken)
            ?? throw new NotFoundException($"Match {matchId} not found.");

        var teams = (await _teamRepository.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);
        var players = (await _playerRepository.ListAsync(cancellationToken))
            .Where(p => !p.Deleted)
            .ToDictionary(p => p.Id, p => p.PlayerName);

        var rules = (await _rulesRepository.ListAsync(cancellationToken))
            .FirstOrDefault(r => !r.Deleted && r.TournamentId == match.TournamentId);
        int ballsPerOver = rules?.BallsPerOver > 0 ? rules.BallsPerOver : 6;

        var inningsList = (await _inningsRepository.ListAsync(cancellationToken))
            .Where(i => !i.Deleted && i.MatchId == matchId)
            .OrderBy(i => i.InningsNumber)
            .ToList();

        var balls = (await _ballRepository.ListAsync(cancellationToken))
            .Where(b => !b.Deleted && b.MatchId == matchId)
            .OrderBy(b => b.InningsNumber)
            .ThenBy(b => b.OverNumber)
            .ThenBy(b => b.BallNumber)
            .ThenBy(b => b.CreatedOn)
            .ToList();

        var toss = (await _tossRepository.ListAsync(cancellationToken))
            .FirstOrDefault(t => !t.Deleted && t.MatchId == matchId);
        var result = (await _resultRepository.ListAsync(cancellationToken))
            .FirstOrDefault(r => !r.Deleted && r.MatchId == matchId);
        var officials = (await _officialRepository.ListAsync(cancellationToken))
            .Where(o => !o.Deleted && o.MatchId == matchId)
            .Select(o => $"{o.OfficialName} ({o.OfficialRole})")
            .ToList();
        var awards = (await _awardRepository.ListAsync(cancellationToken))
            .Where(a => !a.Deleted && a.MatchId == matchId)
            .Select(a => $"{a.AwardTitle}: {(players.TryGetValue(a.PlayerId, out var pn) ? pn : a.PlayerId.ToString())}")
            .ToList();

        string TeamName(Guid id) => teams.TryGetValue(id, out var n) ? n : string.Empty;
        string PlayerName(Guid id) => players.TryGetValue(id, out var n) ? n : id.ToString();

        var scorecardInnings = new List<InningsScorecardDto>();

        foreach (var inn in inningsList)
        {
            var innBalls = balls.Where(b => b.InningsNumber == inn.InningsNumber).ToList();
            int extras = innBalls.Sum(b => b.ExtraRuns);
            int wides = innBalls.Where(b => CricketScoringMath.IsWide(b.ExtraType)).Sum(b => b.ExtraRuns);
            int noBalls = innBalls.Where(b => CricketScoringMath.IsNoBall(b.ExtraType)).Sum(b => b.ExtraRuns);
            int byes = innBalls.Where(b => CricketScoringMath.IsBye(b.ExtraType)).Sum(b => b.ExtraRuns);
            int legByes = innBalls.Where(b => CricketScoringMath.IsLegBye(b.ExtraType)).Sum(b => b.ExtraRuns);

            var battingCard = innBalls
                .Where(b => b.BatsmanId.HasValue)
                .GroupBy(b => b.BatsmanId!.Value)
                .Select(g =>
                {
                    int runs = g.Sum(b => b.RunsScored);
                    int bf = g.Count(b => !CricketScoringMath.IsWide(b.ExtraType));
                    var dismissal = innBalls.FirstOrDefault(b => b.IsWicket && b.DismissedPlayerId == g.Key);
                    string dismissalText = dismissal is null
                        ? "not out"
                        : $"{dismissal.WicketType ?? "out"}{(dismissal.BowlerId.HasValue ? $" b {PlayerName(dismissal.BowlerId.Value)}" : string.Empty)}";

                    return new BattingCardEntryDto
                    {
                        PlayerId = g.Key,
                        PlayerName = PlayerName(g.Key),
                        Runs = runs,
                        Balls = bf,
                        Fours = g.Count(b => b.RunsScored == 4 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType)),
                        Sixes = g.Count(b => b.RunsScored == 6 && !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType)),
                        StrikeRate = bf > 0 ? Math.Round((runs * 100m) / bf, 2) : 0m,
                        IsOut = dismissal is not null,
                        DismissalText = dismissalText
                    };
                })
                .ToList();

            var bowlingCard = innBalls
                .Where(b => b.BowlerId.HasValue)
                .GroupBy(b => b.BowlerId!.Value)
                .Select(g =>
                {
                    int legal = g.Count(b => !CricketScoringMath.IsIllegalDelivery(b.ExtraType));
                    int runs = g.Where(b => !CricketScoringMath.IsBye(b.ExtraType) && !CricketScoringMath.IsLegBye(b.ExtraType))
                        .Sum(b => b.RunsScored + b.ExtraRuns);
                    int wickets = g.Count(b => b.IsWicket && !string.Equals(b.WicketType, "RunOut", StringComparison.OrdinalIgnoreCase) && !string.Equals(b.WicketType, "Run Out", StringComparison.OrdinalIgnoreCase));
                    int maidens = g.GroupBy(b => b.OverNumber)
                        .Count(og => og.Count(x => !CricketScoringMath.IsIllegalDelivery(x.ExtraType)) >= ballsPerOver
                            && og.Where(x => !CricketScoringMath.IsBye(x.ExtraType) && !CricketScoringMath.IsLegBye(x.ExtraType)).Sum(x => x.RunsScored + x.ExtraRuns) == 0);

                    return new BowlingCardEntryDto
                    {
                        PlayerId = g.Key,
                        PlayerName = PlayerName(g.Key),
                        Overs = CricketScoringMath.LegalBallsToOversNotation(legal, ballsPerOver),
                        Maidens = maidens,
                        Runs = runs,
                        Wickets = wickets,
                        Economy = CricketScoringMath.CalculateRunRate(runs, legal, ballsPerOver),
                        Wides = g.Count(b => CricketScoringMath.IsWide(b.ExtraType)),
                        NoBalls = g.Count(b => CricketScoringMath.IsNoBall(b.ExtraType))
                    };
                })
                .ToList();

            var fow = new List<FallOfWicketDto>();
            int runningScore = 0;
            int runningLegal = 0;
            int wicketCount = 0;
            foreach (var b in innBalls)
            {
                runningScore += b.RunsScored + b.ExtraRuns;
                if (!CricketScoringMath.IsIllegalDelivery(b.ExtraType)) runningLegal++;
                if (b.IsWicket)
                {
                    wicketCount++;
                    fow.Add(new FallOfWicketDto
                    {
                        WicketNumber = wicketCount,
                        Score = runningScore,
                        Overs = CricketScoringMath.LegalBallsToOversNotation(runningLegal, ballsPerOver),
                        DismissedPlayerId = b.DismissedPlayerId,
                        DismissedPlayerName = b.DismissedPlayerId.HasValue ? PlayerName(b.DismissedPlayerId.Value) : null
                    });
                }
            }

            decimal decOvers = CricketScoringMath.OversNotationToDecimalOvers(inn.TotalOvers, ballsPerOver);
            scorecardInnings.Add(new InningsScorecardDto
            {
                InningsNumber = inn.InningsNumber,
                BattingTeamId = inn.BattingTeamId,
                BattingTeamName = TeamName(inn.BattingTeamId),
                BowlingTeamId = inn.BowlingTeamId,
                BowlingTeamName = TeamName(inn.BowlingTeamId),
                TotalRuns = inn.TotalRuns,
                TotalWickets = inn.TotalWickets,
                TotalOvers = inn.TotalOvers,
                RunRate = decOvers > 0 ? Math.Round(inn.TotalRuns / decOvers, 2) : 0m,
                IsCompleted = inn.IsCompleted,
                Extras = extras,
                Wides = wides,
                NoBalls = noBalls,
                Byes = byes,
                LegByes = legByes,
                BattingCard = battingCard,
                BowlingCard = bowlingCard,
                FallOfWickets = fow
            });
        }

        return new MatchScorecardDto
        {
            MatchId = match.Id,
            TournamentId = match.TournamentId,
            MatchName = match.MatchName,
            MatchNumber = match.MatchNumber,
            MatchDate = match.MatchDate,
            StartTime = match.StartTime,
            TotalOvers = match.TotalOvers,
            MatchStatus = match.MatchStatus,
            TeamAName = TeamName(match.TeamAId),
            TeamBName = TeamName(match.TeamBId),
            TossSummary = toss is null ? null : $"{TeamName(toss.TossWinnerTeamId)} won the toss and elected to {toss.TossDecision.ToLowerInvariant()}",
            ResultSummary = result?.ResultDescription ?? (result?.WinnerTeamId.HasValue == true ? $"{TeamName(result.WinnerTeamId.Value)} won ({result.ResultType})" : result?.ResultType),
            Officials = officials,
            Awards = awards,
            InningsScorecards = scorecardInnings
        };
    }

    public string GenerateBallCommentary(
        BallByBallEntity ball,
        string? batsmanName,
        string? bowlerName,
        string? dismissedName)
    {
        string bat = string.IsNullOrWhiteSpace(batsmanName) ? "Batsman" : batsmanName;
        string bowl = string.IsNullOrWhiteSpace(bowlerName) ? "Bowler" : bowlerName;

        if (ball.IsWicket)
        {
            string victim = string.IsNullOrWhiteSpace(dismissedName) ? bat : dismissedName;
            return $"WICKET! {bowl} strikes — {victim} is out ({ball.WicketType ?? "out"}).";
        }

        if (CricketScoringMath.IsWide(ball.ExtraType))
        {
            return $"{bowl} bowls a wide ball (+{ball.ExtraRuns} extra).";
        }

        if (CricketScoringMath.IsNoBall(ball.ExtraType))
        {
            return $"NO BALL by {bowl}! {bat} takes {ball.RunsScored} run(s) (+{ball.ExtraRuns} extra).";
        }

        if (ball.RunsScored == 6)
        {
            return $"SIX! {bat} launches {bowl} over the boundary!";
        }

        if (ball.RunsScored == 4)
        {
            return $"FOUR! Crisp shot by {bat} off {bowl}.";
        }

        if (ball.RunsScored == 0 && ball.ExtraRuns == 0)
        {
            return $"Dot ball by {bowl} to {bat}.";
        }

        return $"{bowl} to {bat}: {ball.RunsScored} run(s){(ball.ExtraRuns > 0 ? $" + {ball.ExtraRuns} {ball.ExtraType}" : string.Empty)}.";
    }
}
