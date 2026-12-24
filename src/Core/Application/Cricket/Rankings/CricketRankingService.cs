using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Rankings;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.Rankings;

public class RankingPointsConfigDto : IDto
{
    public Guid Id { get; set; }
    public Guid? TournamentId { get; set; }
    public string Format { get; set; } = string.Empty;
    public decimal PointsPerRun { get; set; }
    public decimal PointsPerFour { get; set; }
    public decimal PointsPerSix { get; set; }
    public decimal ThirtyRunBonus { get; set; }
    public decimal FiftyRunBonus { get; set; }
    public decimal HundredRunBonus { get; set; }
    public decimal DuckPenalty { get; set; }
    public decimal StrikeRateBonusHigh { get; set; }
    public decimal StrikeRateHighThreshold { get; set; }
    public decimal StrikeRatePenaltyLow { get; set; }
    public decimal StrikeRateLowThreshold { get; set; }
    public int MinBallsForStrikeRate { get; set; }
    public decimal PointsPerWicket { get; set; }
    public decimal PointsPerMaidenOver { get; set; }
    public decimal ThreeWicketBonus { get; set; }
    public decimal FourWicketBonus { get; set; }
    public decimal FiveWicketBonus { get; set; }
    public decimal EconomyBonusGood { get; set; }
    public decimal EconomyGoodThreshold { get; set; }
    public decimal EconomyPenaltyHigh { get; set; }
    public decimal EconomyHighThreshold { get; set; }
    public decimal MinOversForEconomy { get; set; }
    public decimal PointsPerCatch { get; set; }
    public decimal PointsPerRunOut { get; set; }
    public decimal PointsPerStumping { get; set; }
    public decimal TeamPointsForWin { get; set; }
    public decimal TeamPointsForLoss { get; set; }
    public decimal TeamPointsForTie { get; set; }
    public decimal TeamPointsForNoResult { get; set; }
    public decimal FormatMultiplier { get; set; }
    public bool IsActive { get; set; }
}

public class PlayerMatchPointDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid MatchId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public int MatchNumber { get; set; }
    public DateTime MatchDate { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty;
    public decimal BattingPoints { get; set; }
    public decimal BowlingPoints { get; set; }
    public decimal FieldingPoints { get; set; }
    public decimal BonusPenaltyPoints { get; set; }
    public decimal TotalPoints { get; set; }
    public int RunsScored { get; set; }
    public int BallsFaced { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public decimal OversBowled { get; set; }
    public int MaidenOvers { get; set; }
    public int RunsConceded { get; set; }
    public int WicketsTaken { get; set; }
    public int Catches { get; set; }
    public int RunOuts { get; set; }
    public int Stumpings { get; set; }
    public int MatchRank { get; set; }
    public bool IsPlayerOfTheMatch { get; set; }
}

public class MatchPlayerRankingsDto : IDto
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public int MatchNumber { get; set; }
    public DateTime MatchDate { get; set; }
    public string Format { get; set; } = string.Empty;
    public string TeamAName { get; set; } = string.Empty;
    public string TeamBName { get; set; } = string.Empty;
    public PlayerMatchPointDto? PlayerOfTheMatch { get; set; }
    public List<PlayerMatchPointDto> PlayerPoints { get; set; } = new();
}

public class PlayerRankingEntryDto : IDto
{
    public int Rank { get; set; }
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string? TeamName { get; set; }
    public string Format { get; set; } = "Overall";
    public int Matches { get; set; }
    public decimal BattingPoints { get; set; }
    public decimal BowlingPoints { get; set; }
    public decimal FieldingPoints { get; set; }
    public decimal BonusPenaltyPoints { get; set; }
    public decimal TotalPoints { get; set; }
    public int RunsScored { get; set; }
    public int BallsFaced { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public int WicketsTaken { get; set; }
    public int RunsConceded { get; set; }
    public int Catches { get; set; }
    public int RunOuts { get; set; }
    public int Stumpings { get; set; }
    public int PlayerOfTheMatchCount { get; set; }
    public decimal AveragePointsPerMatch { get; set; }
}

public class TournamentAwardsRankingDto : IDto
{
    public Guid TournamentId { get; set; }
    public string TournamentName { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty;

    public PlayerRankingEntryDto? PlayerOfTheSeries { get; set; }
    public PlayerRankingEntryDto? BestBatter { get; set; }
    public PlayerRankingEntryDto? BestBowler { get; set; }
    public PlayerRankingEntryDto? BestAllRounder { get; set; }
    public PlayerRankingEntryDto? BestFielder { get; set; }

    public List<PlayerRankingEntryDto> MvpRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BestBatterRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BestBowlerRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BestAllRounderRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BestFielderRankings { get; set; } = new();
    public List<MatchPlayerRankingsDto> MatchRankings { get; set; } = new();
}

public class PlayerGlobalRankingsDto : IDto
{
    public string Format { get; set; } = "Overall";
    public List<string> AvailableFormats { get; set; } = new();
    public List<PlayerRankingEntryDto> OverallRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BattingRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> BowlingRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> AllRounderRankings { get; set; } = new();
    public List<PlayerRankingEntryDto> FieldingRankings { get; set; } = new();
}

public class TeamRankingEntryDto : IDto
{
    public int Rank { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? Logo { get; set; }
    public string Format { get; set; } = "Overall";
    public int MatchesPlayed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
    public int Tied { get; set; }
    public int NoResult { get; set; }
    public decimal WinPercentage { get; set; }
    public decimal RankingPoints { get; set; }
    public int RunsScored { get; set; }
    public int RunsConceded { get; set; }
    public int WicketsTaken { get; set; }
    public string FormGuide { get; set; } = string.Empty;
}

public class TeamRankingsResponseDto : IDto
{
    public string Format { get; set; } = "Overall";
    public Guid? TournamentId { get; set; }
    public List<string> AvailableFormats { get; set; } = new();
    public List<TeamRankingEntryDto> Rankings { get; set; } = new();
}

public interface ICricketRankingService : ITransientService
{
    Task<MatchPlayerRankingsDto> RecalculateMatchAsync(Guid matchId, CancellationToken cancellationToken = default);
    Task<TournamentAwardsRankingDto> RecalculateTournamentAsync(Guid tournamentId, int top = 10, CancellationToken cancellationToken = default);
    Task<MatchPlayerRankingsDto> GetMatchRankingsAsync(Guid matchId, CancellationToken cancellationToken = default);
    Task<TournamentAwardsRankingDto> GetTournamentRankingsAsync(Guid tournamentId, int top = 10, CancellationToken cancellationToken = default);
    Task<PlayerGlobalRankingsDto> GetPlayerRankingsAsync(string? format = null, int top = 50, CancellationToken cancellationToken = default);
    Task<TeamRankingsResponseDto> GetTeamRankingsAsync(string? format = null, Guid? tournamentId = null, int top = 50, CancellationToken cancellationToken = default);
}

public class CricketRankingService : ICricketRankingService
{
    private readonly IRepositoryWithEvents<PlayerMatchRankingPoint> _rankingPointRepo;
    private readonly IReadRepository<RankingPointsConfig> _configRepo;
    private readonly IReadRepository<PlayerMatchStatsEntity> _playerStatsRepo;
    private readonly IReadRepository<Match> _matchRepo;
    private readonly IReadRepository<MatchResultEntity> _resultRepo;
    private readonly IReadRepository<MatchInningsEntity> _inningsRepo;
    private readonly IReadRepository<Tournament> _tournamentRepo;
    private readonly IReadRepository<TournamentRulesEntity> _rulesRepo;
    private readonly IReadRepository<MatchType> _matchTypeRepo;
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<Player> _playerRepo;

    public CricketRankingService(
        IRepositoryWithEvents<PlayerMatchRankingPoint> rankingPointRepo,
        IReadRepository<RankingPointsConfig> configRepo,
        IReadRepository<PlayerMatchStatsEntity> playerStatsRepo,
        IReadRepository<Match> matchRepo,
        IReadRepository<MatchResultEntity> resultRepo,
        IReadRepository<MatchInningsEntity> inningsRepo,
        IReadRepository<Tournament> tournamentRepo,
        IReadRepository<TournamentRulesEntity> rulesRepo,
        IReadRepository<MatchType> matchTypeRepo,
        IReadRepository<Team> teamRepo,
        IReadRepository<Player> playerRepo)
    {
        _rankingPointRepo = rankingPointRepo;
        _configRepo = configRepo;
        _playerStatsRepo = playerStatsRepo;
        _matchRepo = matchRepo;
        _resultRepo = resultRepo;
        _inningsRepo = inningsRepo;
        _tournamentRepo = tournamentRepo;
        _rulesRepo = rulesRepo;
        _matchTypeRepo = matchTypeRepo;
        _teamRepo = teamRepo;
        _playerRepo = playerRepo;
    }

    public async Task<MatchPlayerRankingsDto> RecalculateMatchAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepo.GetByIdAsync(matchId, cancellationToken)
            ?? throw new NotFoundException($"Match {matchId} not found.");

        var tournament = await _tournamentRepo.GetByIdAsync(match.TournamentId, cancellationToken);
        string format = await ResolveTournamentFormatAsync(tournament, cancellationToken);
        var config = await ResolveConfigAsync(match.TournamentId, format, cancellationToken);

        var stats = await _playerStatsRepo.ListAsync(new FSH.WebApi.Application.Cricket.LiveScoring.PlayerStatsByMatchSpec(matchId), cancellationToken);

        var existingPoints = await _rankingPointRepo.ListAsync(new FSH.WebApi.Application.Cricket.LiveScoring.RankingPointsByMatchSpec(matchId), cancellationToken);

        var calculated = new List<(PlayerMatchStatsEntity Stat, decimal Bat, decimal Bowl, decimal Field, decimal Bonus, decimal Total)>();
        foreach (var s in stats)
        {
            var (bat, bowl, field, bonus, total) = CalculatePoints(s, config);
            calculated.Add((s, bat, bowl, field, bonus, total));
        }

        var ordered = calculated
            .OrderByDescending(x => x.Total)
            .ThenByDescending(x => x.Stat.RunsScored)
            .ThenByDescending(x => x.Stat.WicketsTaken)
            .ToList();

        var toAdd = new List<PlayerMatchRankingPoint>();
        var toUpdate = new List<PlayerMatchRankingPoint>();

        for (int i = 0; i < ordered.Count; i++)
        {
            var item = ordered[i];
            int rank = i + 1;
            bool isPotm = i == 0 && item.Total > 0;

            var row = existingPoints.FirstOrDefault(p => p.PlayerId == item.Stat.PlayerId);
            if (row is null)
            {
                row = new PlayerMatchRankingPoint(match.TournamentId, match.Id, item.Stat.TeamId, item.Stat.PlayerId, format);
                row.UpdatePoints(
                    item.Stat.TeamId, format,
                    item.Bat, item.Bowl, item.Field, item.Bonus, item.Total,
                    item.Stat.RunsScored, item.Stat.BallsFaced, item.Stat.Fours, item.Stat.Sixes,
                    item.Stat.OversBowled, item.Stat.MaidenOvers, item.Stat.RunsConceded, item.Stat.WicketsTaken,
                    item.Stat.Catches, item.Stat.RunOuts, item.Stat.Stumpings,
                    rank, isPotm);
                toAdd.Add(row);
                existingPoints.Add(row);
            }
            else
            {
                row.UpdatePoints(
                    item.Stat.TeamId, format,
                    item.Bat, item.Bowl, item.Field, item.Bonus, item.Total,
                    item.Stat.RunsScored, item.Stat.BallsFaced, item.Stat.Fours, item.Stat.Sixes,
                    item.Stat.OversBowled, item.Stat.MaidenOvers, item.Stat.RunsConceded, item.Stat.WicketsTaken,
                    item.Stat.Catches, item.Stat.RunOuts, item.Stat.Stumpings,
                    rank, isPotm);
                toUpdate.Add(row);
            }
        }

        if (toAdd.Count > 0)
        {
            await _rankingPointRepo.AddRangeAsync(toAdd, cancellationToken);
        }

        if (toUpdate.Count > 0)
        {
            await _rankingPointRepo.UpdateRangeAsync(toUpdate, cancellationToken);
        }

        return await GetMatchRankingsAsync(matchId, cancellationToken);
    }

    public async Task<TournamentAwardsRankingDto> RecalculateTournamentAsync(Guid tournamentId, int top = 10, CancellationToken cancellationToken = default)
    {
        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted && m.TournamentId == tournamentId)
            .OrderBy(m => m.MatchDate)
            .ThenBy(m => m.MatchNumber)
            .ToList();

        foreach (var match in matches)
        {
            await RecalculateMatchAsync(match.Id, cancellationToken);
        }

        return await GetTournamentRankingsAsync(tournamentId, top, cancellationToken);
    }

    public async Task<MatchPlayerRankingsDto> GetMatchRankingsAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        var match = await _matchRepo.GetByIdAsync(matchId, cancellationToken)
            ?? throw new NotFoundException($"Match {matchId} not found.");

        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToDictionary(t => t.Id, t => t.Name);
        var players = (await _playerRepo.ListAsync(cancellationToken)).Where(p => !p.Deleted).ToDictionary(p => p.Id, p => p.PlayerName);

        var rows = (await _rankingPointRepo.ListAsync(cancellationToken))
            .Where(p => !p.Deleted && p.MatchId == matchId)
            .OrderBy(p => p.MatchRank)
            .ToList();

        if (rows.Count == 0)
        {
            var statsExist = (await _playerStatsRepo.ListAsync(cancellationToken)).Any(s => !s.Deleted && s.MatchId == matchId);
            if (statsExist)
            {
                return await RecalculateMatchAsync(matchId, cancellationToken);
            }
        }

        var dtos = rows.Select(r => ToPointDto(r, match, teams, players)).ToList();
        return new MatchPlayerRankingsDto
        {
            MatchId = match.Id,
            TournamentId = match.TournamentId,
            MatchName = match.MatchName,
            MatchNumber = match.MatchNumber,
            MatchDate = match.MatchDate,
            Format = dtos.FirstOrDefault()?.Format ?? "T20",
            TeamAName = teams.TryGetValue(match.TeamAId, out var ta) ? ta : string.Empty,
            TeamBName = teams.TryGetValue(match.TeamBId, out var tb) ? tb : string.Empty,
            PlayerOfTheMatch = dtos.FirstOrDefault(x => x.IsPlayerOfTheMatch) ?? dtos.FirstOrDefault(),
            PlayerPoints = dtos
        };
    }

    public async Task<TournamentAwardsRankingDto> GetTournamentRankingsAsync(Guid tournamentId, int top = 10, CancellationToken cancellationToken = default)
    {
        var tournament = await _tournamentRepo.GetByIdAsync(tournamentId, cancellationToken)
            ?? throw new NotFoundException($"Tournament {tournamentId} not found.");

        string format = await ResolveTournamentFormatAsync(tournament, cancellationToken);
        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted && m.TournamentId == tournamentId)
            .OrderBy(m => m.MatchDate)
            .ThenBy(m => m.MatchNumber)
            .ToList();

        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToDictionary(t => t.Id, t => t.Name);
        var players = (await _playerRepo.ListAsync(cancellationToken)).Where(p => !p.Deleted).ToDictionary(p => p.Id, p => p.PlayerName);

        var allPoints = (await _rankingPointRepo.ListAsync(cancellationToken))
            .Where(p => !p.Deleted && p.TournamentId == tournamentId)
            .ToList();

        var matchRankings = matches.Select(m =>
        {
            var mRows = allPoints.Where(r => r.MatchId == m.Id).OrderBy(r => r.MatchRank).Select(r => ToPointDto(r, m, teams, players)).ToList();
            return new MatchPlayerRankingsDto
            {
                MatchId = m.Id,
                TournamentId = m.TournamentId,
                MatchName = m.MatchName,
                MatchNumber = m.MatchNumber,
                MatchDate = m.MatchDate,
                Format = mRows.FirstOrDefault()?.Format ?? format,
                TeamAName = teams.TryGetValue(m.TeamAId, out var ta) ? ta : string.Empty,
                TeamBName = teams.TryGetValue(m.TeamBId, out var tb) ? tb : string.Empty,
                PlayerOfTheMatch = mRows.FirstOrDefault(x => x.IsPlayerOfTheMatch) ?? mRows.FirstOrDefault(),
                PlayerPoints = mRows
            };
        }).ToList();

        var aggregated = AggregatePlayerEntries(allPoints, format, teams, players);
        int limit = top > 0 ? top : 10;

        var mvp = RankList(aggregated.OrderByDescending(x => x.TotalPoints).ThenByDescending(x => x.PlayerOfTheMatchCount).Take(limit));
        var batters = RankList(aggregated.Where(x => x.BattingPoints > 0 || x.RunsScored > 0).OrderByDescending(x => x.BattingPoints).ThenByDescending(x => x.RunsScored).Take(limit));
        var bowlers = RankList(aggregated.Where(x => x.BowlingPoints > 0 || x.WicketsTaken > 0).OrderByDescending(x => x.BowlingPoints).ThenByDescending(x => x.WicketsTaken).Take(limit));
        var allRounders = RankList(aggregated.Where(x => x.BallsFaced > 0 && x.WicketsTaken > 0).OrderByDescending(x => x.BattingPoints + x.BowlingPoints).ThenByDescending(x => x.TotalPoints).Take(limit));
        var fielders = RankList(aggregated.Where(x => x.FieldingPoints > 0 || (x.Catches + x.RunOuts + x.Stumpings) > 0).OrderByDescending(x => x.FieldingPoints).ThenByDescending(x => x.Catches + x.RunOuts + x.Stumpings).Take(limit));

        return new TournamentAwardsRankingDto
        {
            TournamentId = tournament.Id,
            TournamentName = tournament.Name,
            Format = format,
            PlayerOfTheSeries = mvp.FirstOrDefault(),
            BestBatter = batters.FirstOrDefault(),
            BestBowler = bowlers.FirstOrDefault(),
            BestAllRounder = allRounders.FirstOrDefault(),
            BestFielder = fielders.FirstOrDefault(),
            MvpRankings = mvp,
            BestBatterRankings = batters,
            BestBowlerRankings = bowlers,
            BestAllRounderRankings = allRounders,
            BestFielderRankings = fielders,
            MatchRankings = matchRankings
        };
    }

    public async Task<PlayerGlobalRankingsDto> GetPlayerRankingsAsync(string? format = null, int top = 50, CancellationToken cancellationToken = default)
    {
        var allPoints = (await _rankingPointRepo.ListAsync(cancellationToken))
            .Where(p => !p.Deleted)
            .ToList();

        var availableFormats = allPoints
            .Select(p => p.Format)
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f)
            .ToList();

        bool isOverall = string.IsNullOrWhiteSpace(format) || string.Equals(format, "Overall", StringComparison.OrdinalIgnoreCase);
        string activeFormat = isOverall ? "Overall" : format!.Trim();

        var filtered = isOverall
            ? allPoints
            : allPoints.Where(p => string.Equals(p.Format, activeFormat, StringComparison.OrdinalIgnoreCase)).ToList();

        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToDictionary(t => t.Id, t => t.Name);
        var players = (await _playerRepo.ListAsync(cancellationToken)).Where(p => !p.Deleted).ToDictionary(p => p.Id, p => p.PlayerName);

        var aggregated = AggregatePlayerEntries(filtered, activeFormat, teams, players);
        int limit = top > 0 ? top : 50;

        return new PlayerGlobalRankingsDto
        {
            Format = activeFormat,
            AvailableFormats = availableFormats,
            OverallRankings = RankList(aggregated.OrderByDescending(x => x.TotalPoints).ThenByDescending(x => x.AveragePointsPerMatch).Take(limit)),
            BattingRankings = RankList(aggregated.Where(x => x.BattingPoints > 0 || x.RunsScored > 0).OrderByDescending(x => x.BattingPoints).ThenByDescending(x => x.RunsScored).Take(limit)),
            BowlingRankings = RankList(aggregated.Where(x => x.BowlingPoints > 0 || x.WicketsTaken > 0).OrderByDescending(x => x.BowlingPoints).ThenByDescending(x => x.WicketsTaken).Take(limit)),
            AllRounderRankings = RankList(aggregated.Where(x => x.BallsFaced > 0 && x.WicketsTaken > 0).OrderByDescending(x => x.BattingPoints + x.BowlingPoints).Take(limit)),
            FieldingRankings = RankList(aggregated.Where(x => x.FieldingPoints > 0 || (x.Catches + x.RunOuts + x.Stumpings) > 0).OrderByDescending(x => x.FieldingPoints).Take(limit))
        };
    }

    public async Task<TeamRankingsResponseDto> GetTeamRankingsAsync(string? format = null, Guid? tournamentId = null, int top = 50, CancellationToken cancellationToken = default)
    {
        var tournaments = (await _tournamentRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToList();
        var rules = (await _rulesRepo.ListAsync(cancellationToken)).Where(r => !r.Deleted).ToList();
        var matchTypes = (await _matchTypeRepo.ListAsync(cancellationToken)).Where(mt => !mt.Deleted).ToDictionary(mt => mt.Id, mt => mt.Name);

        var tournamentFormats = new Dictionary<Guid, string>();
        foreach (var t in tournaments)
        {
            var r = rules.FirstOrDefault(x => x.TournamentId == t.Id);
            string fmt = r?.Format
                ?? (matchTypes.TryGetValue(t.MatchTypeId, out var mt) ? mt : "T20");
            tournamentFormats[t.Id] = string.IsNullOrWhiteSpace(fmt) ? "T20" : fmt;
        }

        var availableFormats = tournamentFormats.Values
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(f => f)
            .ToList();

        bool isOverall = string.IsNullOrWhiteSpace(format) || string.Equals(format, "Overall", StringComparison.OrdinalIgnoreCase);
        string activeFormat = isOverall ? "Overall" : format!.Trim();

        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted)
            .Where(m => !tournamentId.HasValue || m.TournamentId == tournamentId.Value)
            .Where(m => isOverall || (tournamentFormats.TryGetValue(m.TournamentId, out var f) && string.Equals(f, activeFormat, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(m => m.MatchDate)
            .ThenBy(m => m.MatchNumber)
            .ToList();

        var matchIds = matches.Select(m => m.Id).ToHashSet();
        var results = (await _resultRepo.ListAsync(cancellationToken)).Where(r => !r.Deleted && matchIds.Contains(r.MatchId)).ToDictionary(r => r.MatchId);
        var innings = (await _inningsRepo.ListAsync(cancellationToken)).Where(i => !i.Deleted && matchIds.Contains(i.MatchId)).ToList();
        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToList();

        var config = await ResolveConfigAsync(tournamentId, activeFormat, cancellationToken);
        var entries = new List<TeamRankingEntryDto>();

        foreach (var team in teams)
        {
            var teamMatches = matches.Where(m => m.TeamAId == team.Id || m.TeamBId == team.Id).ToList();
            if (teamMatches.Count == 0 && tournamentId.HasValue)
            {
                continue;
            }

            int played = 0, won = 0, lost = 0, tied = 0, nr = 0;
            decimal pts = 0m;
            var form = new List<string>();
            int runsScored = 0, runsConceded = 0, wicketsTaken = 0;

            foreach (var m in teamMatches)
            {
                if (!results.TryGetValue(m.Id, out var res))
                {
                    continue;
                }

                played++;
                string rt = res.ResultType.Trim().ToLowerInvariant();
                if (rt is "tie" or "tied" or "draw")
                {
                    tied++;
                    pts += config.TeamPointsForTie;
                    form.Add("T");
                }
                else if (rt is "noresult" or "no result" or "nr" or "abandoned" or "cancelled")
                {
                    nr++;
                    pts += config.TeamPointsForNoResult;
                    form.Add("NR");
                }
                else if (res.WinnerTeamId == team.Id)
                {
                    won++;
                    pts += config.TeamPointsForWin;
                    form.Add("W");
                }
                else if (res.WinnerTeamId.HasValue)
                {
                    lost++;
                    pts += config.TeamPointsForLoss;
                    form.Add("L");
                }

                var mInns = innings.Where(i => i.MatchId == m.Id).ToList();
                var bat = mInns.FirstOrDefault(i => i.BattingTeamId == team.Id);
                var bowl = mInns.FirstOrDefault(i => i.BowlingTeamId == team.Id);
                if (bat is not null) runsScored += bat.TotalRuns;
                if (bowl is not null)
                {
                    runsConceded += bowl.TotalRuns;
                    wicketsTaken += bowl.TotalWickets;
                }
            }

            if (played == 0 && !tournamentId.HasValue)
            {
                continue;
            }

            entries.Add(new TeamRankingEntryDto
            {
                TeamId = team.Id,
                TeamName = team.Name,
                ShortName = team.ShortName,
                Logo = team.Logo,
                Format = activeFormat,
                MatchesPlayed = played,
                Won = won,
                Lost = lost,
                Tied = tied,
                NoResult = nr,
                WinPercentage = played > 0 ? Math.Round((won * 100m) / played, 2) : 0m,
                RankingPoints = Math.Round(pts * config.FormatMultiplier, 2),
                RunsScored = runsScored,
                RunsConceded = runsConceded,
                WicketsTaken = wicketsTaken,
                FormGuide = string.Join("-", form.TakeLast(5))
            });
        }

        var ranked = entries
            .OrderByDescending(e => e.RankingPoints)
            .ThenByDescending(e => e.WinPercentage)
            .ThenByDescending(e => e.Won)
            .ThenByDescending(e => e.RunsScored - e.RunsConceded)
            .Take(top > 0 ? top : 50)
            .ToList();

        for (int i = 0; i < ranked.Count; i++)
        {
            ranked[i].Rank = i + 1;
        }

        return new TeamRankingsResponseDto
        {
            Format = activeFormat,
            TournamentId = tournamentId,
            AvailableFormats = availableFormats,
            Rankings = ranked
        };
    }

    private static (decimal Bat, decimal Bowl, decimal Field, decimal Bonus, decimal Total) CalculatePoints(
        PlayerMatchStatsEntity s,
        RankingPointsConfig c)
    {
        decimal bat = (s.RunsScored * c.PointsPerRun) + (s.Fours * c.PointsPerFour) + (s.Sixes * c.PointsPerSix);
        decimal bonus = 0m;

        // Batting milestones & duck
        if (s.RunsScored >= 100) bonus += c.HundredRunBonus;
        else if (s.RunsScored >= 50) bonus += c.FiftyRunBonus;
        else if (s.RunsScored >= 30) bonus += c.ThirtyRunBonus;
        else if (s.RunsScored == 0 && s.IsOut && s.BallsFaced > 0) bonus += c.DuckPenalty;

        // Strike rate bonus/penalty
        if (s.BallsFaced >= c.MinBallsForStrikeRate)
        {
            if (s.StrikeRate >= c.StrikeRateHighThreshold) bonus += c.StrikeRateBonusHigh;
            else if (s.StrikeRate < c.StrikeRateLowThreshold) bonus += c.StrikeRatePenaltyLow;
        }

        decimal bowl = (s.WicketsTaken * c.PointsPerWicket) + (s.MaidenOvers * c.PointsPerMaidenOver);

        // Bowling milestones
        if (s.WicketsTaken >= 5) bonus += c.FiveWicketBonus;
        else if (s.WicketsTaken >= 4) bonus += c.FourWicketBonus;
        else if (s.WicketsTaken >= 3) bonus += c.ThreeWicketBonus;

        // Economy bonus/penalty
        if (s.OversBowled >= c.MinOversForEconomy)
        {
            if (s.EconomyRate <= c.EconomyGoodThreshold) bonus += c.EconomyBonusGood;
            else if (s.EconomyRate >= c.EconomyHighThreshold) bonus += c.EconomyPenaltyHigh;
        }

        decimal field = (s.Catches * c.PointsPerCatch) + (s.RunOuts * c.PointsPerRunOut) + (s.Stumpings * c.PointsPerStumping);

        decimal m = c.FormatMultiplier > 0 ? c.FormatMultiplier : 1m;
        bat = Math.Round(bat * m, 2);
        bowl = Math.Round(bowl * m, 2);
        field = Math.Round(field * m, 2);
        bonus = Math.Round(bonus * m, 2);
        decimal total = Math.Round(bat + bowl + field + bonus, 2);

        return (bat, bowl, field, bonus, total);
    }

    private async Task<string> ResolveTournamentFormatAsync(Tournament? tournament, CancellationToken cancellationToken)
    {
        if (tournament is null) return "T20";

        var rules = (await _rulesRepo.ListAsync(cancellationToken))
            .FirstOrDefault(r => !r.Deleted && r.TournamentId == tournament.Id);
        if (!string.IsNullOrWhiteSpace(rules?.Format))
        {
            return rules!.Format;
        }

        var mt = await _matchTypeRepo.GetByIdAsync(tournament.MatchTypeId, cancellationToken);
        return string.IsNullOrWhiteSpace(mt?.Name) ? "T20" : mt!.Name;
    }

    private async Task<RankingPointsConfig> ResolveConfigAsync(Guid? tournamentId, string format, CancellationToken cancellationToken)
    {
        var configs = (await _configRepo.ListAsync(cancellationToken))
            .Where(c => !c.Deleted && c.IsActive)
            .ToList();

        if (tournamentId.HasValue)
        {
            var tCfg = configs.FirstOrDefault(c => c.TournamentId == tournamentId.Value);
            if (tCfg is not null) return tCfg;
        }

        var fCfg = configs.FirstOrDefault(c => c.TournamentId == null && string.Equals(c.Format, format, StringComparison.OrdinalIgnoreCase));
        if (fCfg is not null) return fCfg;

        var globalCfg = configs.FirstOrDefault(c => c.TournamentId == null && string.Equals(c.Format, "Overall", StringComparison.OrdinalIgnoreCase));
        return globalCfg ?? new RankingPointsConfig(null, format);
    }

    private static PlayerMatchPointDto ToPointDto(
        PlayerMatchRankingPoint r,
        Match m,
        Dictionary<Guid, string> teams,
        Dictionary<Guid, string> players) => new()
        {
            Id = r.Id,
            TournamentId = r.TournamentId,
            MatchId = r.MatchId,
            MatchName = m.MatchName,
            MatchNumber = m.MatchNumber,
            MatchDate = m.MatchDate,
            TeamId = r.TeamId,
            TeamName = teams.TryGetValue(r.TeamId, out var tn) ? tn : string.Empty,
            PlayerId = r.PlayerId,
            PlayerName = players.TryGetValue(r.PlayerId, out var pn) ? pn : r.PlayerId.ToString(),
            Format = r.Format,
            BattingPoints = r.BattingPoints,
            BowlingPoints = r.BowlingPoints,
            FieldingPoints = r.FieldingPoints,
            BonusPenaltyPoints = r.BonusPenaltyPoints,
            TotalPoints = r.TotalPoints,
            RunsScored = r.RunsScored,
            BallsFaced = r.BallsFaced,
            Fours = r.Fours,
            Sixes = r.Sixes,
            OversBowled = r.OversBowled,
            MaidenOvers = r.MaidenOvers,
            RunsConceded = r.RunsConceded,
            WicketsTaken = r.WicketsTaken,
            Catches = r.Catches,
            RunOuts = r.RunOuts,
            Stumpings = r.Stumpings,
            MatchRank = r.MatchRank,
            IsPlayerOfTheMatch = r.IsPlayerOfTheMatch
        };

    private static List<PlayerRankingEntryDto> AggregatePlayerEntries(
        List<PlayerMatchRankingPoint> rows,
        string format,
        Dictionary<Guid, string> teams,
        Dictionary<Guid, string> players) =>
        rows.GroupBy(r => r.PlayerId)
            .Select(g =>
            {
                int matches = g.Select(x => x.MatchId).Distinct().Count();
                decimal totalPts = g.Sum(x => x.TotalPoints);
                Guid lastTeamId = g.OrderByDescending(x => x.CalculatedOn).First().TeamId;

                return new PlayerRankingEntryDto
                {
                    PlayerId = g.Key,
                    PlayerName = players.TryGetValue(g.Key, out var pn) ? pn : g.Key.ToString(),
                    TeamName = teams.TryGetValue(lastTeamId, out var tn) ? tn : null,
                    Format = format,
                    Matches = matches,
                    BattingPoints = g.Sum(x => x.BattingPoints),
                    BowlingPoints = g.Sum(x => x.BowlingPoints),
                    FieldingPoints = g.Sum(x => x.FieldingPoints),
                    BonusPenaltyPoints = g.Sum(x => x.BonusPenaltyPoints),
                    TotalPoints = totalPts,
                    RunsScored = g.Sum(x => x.RunsScored),
                    BallsFaced = g.Sum(x => x.BallsFaced),
                    Fours = g.Sum(x => x.Fours),
                    Sixes = g.Sum(x => x.Sixes),
                    WicketsTaken = g.Sum(x => x.WicketsTaken),
                    RunsConceded = g.Sum(x => x.RunsConceded),
                    Catches = g.Sum(x => x.Catches),
                    RunOuts = g.Sum(x => x.RunOuts),
                    Stumpings = g.Sum(x => x.Stumpings),
                    PlayerOfTheMatchCount = g.Count(x => x.IsPlayerOfTheMatch),
                    AveragePointsPerMatch = matches > 0 ? Math.Round(totalPts / matches, 2) : 0m
                };
            })
            .ToList();

    private static List<PlayerRankingEntryDto> RankList(IEnumerable<PlayerRankingEntryDto> items)
    {
        var list = items.Select(x => new PlayerRankingEntryDto
        {
            PlayerId = x.PlayerId,
            PlayerName = x.PlayerName,
            TeamName = x.TeamName,
            Format = x.Format,
            Matches = x.Matches,
            BattingPoints = x.BattingPoints,
            BowlingPoints = x.BowlingPoints,
            FieldingPoints = x.FieldingPoints,
            BonusPenaltyPoints = x.BonusPenaltyPoints,
            TotalPoints = x.TotalPoints,
            RunsScored = x.RunsScored,
            BallsFaced = x.BallsFaced,
            Fours = x.Fours,
            Sixes = x.Sixes,
            WicketsTaken = x.WicketsTaken,
            RunsConceded = x.RunsConceded,
            Catches = x.Catches,
            RunOuts = x.RunOuts,
            Stumpings = x.Stumpings,
            PlayerOfTheMatchCount = x.PlayerOfTheMatchCount,
            AveragePointsPerMatch = x.AveragePointsPerMatch
        }).ToList();

        for (int i = 0; i < list.Count; i++)
        {
            list[i].Rank = i + 1;
        }

        return list;
    }
}
