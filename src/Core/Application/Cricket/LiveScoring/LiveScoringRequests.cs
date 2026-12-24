using System.Net;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;
using LiveMatchScoreEntity = FSH.WebApi.Domain.Cricket.LiveMatchScore.LiveMatchScore;
using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TeamMatchStatsEntity = FSH.WebApi.Domain.Cricket.TeamMatchStatistics.TeamMatchStatistics;

namespace FSH.WebApi.Application.Cricket.LiveScoring;

public class RecordBallRequest : IRequest<MatchScoreboardDto>
{
    public Guid MatchId { get; set; }
    public int InningsNumber { get; set; } = 1;
    public int OverNumber { get; set; }
    public int BallNumber { get; set; }
    public Guid? BatsmanId { get; set; }
    public Guid? NonStrikerId { get; set; }
    public Guid? BowlerId { get; set; }
    public int RunsScored { get; set; }
    public int ExtraRuns { get; set; }
    public string? ExtraType { get; set; }
    public bool IsWicket { get; set; }
    public string? WicketType { get; set; }
    public Guid? DismissedPlayerId { get; set; }
    public string? CommentaryText { get; set; }
    public bool AutoGenerateCommentary { get; set; } = true;
}

public class RecordBallRequestValidator : CustomValidator<RecordBallRequest>
{
    public RecordBallRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
        RuleFor(x => x.InningsNumber).GreaterThanOrEqualTo(1);
    }
}

public class RecordBallRequestHandler : IRequestHandler<RecordBallRequest, MatchScoreboardDto>
{
    private readonly IRepositoryWithEvents<BallByBallEntity> _ballRepository;
    private readonly IRepositoryWithEvents<MatchCommentaryEntity> _commentaryRepository;
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IReadRepository<Player> _playerRepository;
    private readonly IMatchScoringService _scoringService;

    public RecordBallRequestHandler(
        IRepositoryWithEvents<BallByBallEntity> ballRepository,
        IRepositoryWithEvents<MatchCommentaryEntity> commentaryRepository,
        IReadRepository<Match> matchRepository,
        IReadRepository<Player> playerRepository,
        IMatchScoringService scoringService)
    {
        _ballRepository = ballRepository;
        _commentaryRepository = commentaryRepository;
        _matchRepository = matchRepository;
        _playerRepository = playerRepository;
        _scoringService = scoringService;
    }

    public async Task<MatchScoreboardDto> Handle(RecordBallRequest request, CancellationToken cancellationToken)
    {
        var match = await _matchRepository.GetByIdAsync(request.MatchId, cancellationToken);
        if (match is null || match.Deleted)
        {
            throw new NotFoundException($"Match {request.MatchId} not found.");
        }

        if (string.Equals(match.MatchStatus, "Completed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(match.MatchStatus, "Abandoned", StringComparison.OrdinalIgnoreCase))
        {
            throw new CustomException("Match is already completed/abandoned.", statusCode: HttpStatusCode.BadRequest);
        }

        var requestedPlayerIds = new[] { request.BatsmanId, request.NonStrikerId, request.BowlerId, request.DismissedPlayerId }
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        var players = requestedPlayerIds.Count > 0
            ? (await _playerRepository.ListAsync(new PlayersByIdsSpec(requestedPlayerIds), cancellationToken))
                .ToDictionary(p => p.Id, p => p.PlayerName)
            : new Dictionary<Guid, string>();

        ValidatePlayerExists(request.BatsmanId, "BatsmanId", players);
        ValidatePlayerExists(request.NonStrikerId, "NonStrikerId", players);
        ValidatePlayerExists(request.BowlerId, "BowlerId", players);
        ValidatePlayerExists(request.DismissedPlayerId, "DismissedPlayerId", players);

        var ball = new BallByBallEntity(
            request.MatchId,
            request.InningsNumber,
            request.OverNumber,
            request.BallNumber,
            request.BatsmanId,
            request.BowlerId,
            request.RunsScored,
            request.ExtraRuns,
            request.ExtraType,
            request.IsWicket,
            request.WicketType,
            request.DismissedPlayerId);

        await _ballRepository.AddAsync(ball, cancellationToken);

        string? commentaryText = request.CommentaryText;
        if (string.IsNullOrWhiteSpace(commentaryText) && request.AutoGenerateCommentary)
        {
            string? batName = request.BatsmanId.HasValue && players.TryGetValue(request.BatsmanId.Value, out var bn) ? bn : null;
            string? bowlName = request.BowlerId.HasValue && players.TryGetValue(request.BowlerId.Value, out var bw) ? bw : null;
            string? disName = request.DismissedPlayerId.HasValue && players.TryGetValue(request.DismissedPlayerId.Value, out var dn) ? dn : null;

            commentaryText = _scoringService.GenerateBallCommentary(ball, batName, bowlName, disName);
        }

        if (!string.IsNullOrWhiteSpace(commentaryText))
        {
            string eventType = ball.IsWicket
                ? "Wicket"
                : CricketScoringMath.IsWide(ball.ExtraType)
                    ? "Wide"
                    : CricketScoringMath.IsNoBall(ball.ExtraType)
                        ? "NoBall"
                        : ball.RunsScored == 6
                            ? "Six"
                            : ball.RunsScored == 4
                                ? "Four"
                                : ball.RunsScored == 0 ? "Dot" : "Run";

            bool isHighlight = ball.IsWicket || ball.RunsScored is 4 or 6;
            var commentary = new MatchCommentaryEntity(
                request.MatchId,
                ball.Id,
                request.InningsNumber,
                request.OverNumber,
                request.BallNumber,
                commentaryText,
                eventType,
                isHighlight);

            await _commentaryRepository.AddAsync(commentary, cancellationToken);
        }

        // Save succeeded -> recalculate innings, live scoreboard, stats, and broadcast via SignalR
        return await _scoringService.RecalculateAndBroadcastAsync(
            request.MatchId,
            request.BatsmanId,
            request.NonStrikerId,
            request.BowlerId,
            commentaryText,
            broadcast: true,
            cancellationToken);
    }

    private static void ValidatePlayerExists(Guid? playerId, string fieldName, Dictionary<Guid, string> players)
    {
        if (playerId.HasValue && !players.ContainsKey(playerId.Value))
        {
            throw new NotFoundException($"{fieldName} {playerId.Value} not found.");
        }
    }
}

public class GetMatchScoreboardRequest : IRequest<MatchScoreboardDto>
{
    public Guid MatchId { get; set; }
    public GetMatchScoreboardRequest(Guid matchId) => MatchId = matchId;
}

public class GetMatchScoreboardRequestHandler : IRequestHandler<GetMatchScoreboardRequest, MatchScoreboardDto>
{
    private readonly IMatchScoringService _scoringService;
    public GetMatchScoreboardRequestHandler(IMatchScoringService scoringService) => _scoringService = scoringService;

    public Task<MatchScoreboardDto> Handle(GetMatchScoreboardRequest request, CancellationToken cancellationToken) =>
        _scoringService.GetScoreboardAsync(request.MatchId, cancellationToken);
}

public class GetMatchScorecardRequest : IRequest<MatchScorecardDto>
{
    public Guid MatchId { get; set; }
    public GetMatchScorecardRequest(Guid matchId) => MatchId = matchId;
}

public class GetMatchScorecardRequestHandler : IRequestHandler<GetMatchScorecardRequest, MatchScorecardDto>
{
    private readonly IMatchScoringService _scoringService;
    public GetMatchScorecardRequestHandler(IMatchScoringService scoringService) => _scoringService = scoringService;

    public Task<MatchScorecardDto> Handle(GetMatchScorecardRequest request, CancellationToken cancellationToken) =>
        _scoringService.GetScorecardAsync(request.MatchId, cancellationToken);
}

public class RecalculateMatchScoreRequest : IRequest<MatchScoreboardDto>
{
    public Guid MatchId { get; set; }
    public bool Broadcast { get; set; } = true;
    public RecalculateMatchScoreRequest(Guid matchId, bool broadcast = true)
    {
        MatchId = matchId;
        Broadcast = broadcast;
    }
}

public class RecalculateMatchScoreRequestHandler : IRequestHandler<RecalculateMatchScoreRequest, MatchScoreboardDto>
{
    private readonly IMatchScoringService _scoringService;
    public RecalculateMatchScoreRequestHandler(IMatchScoringService scoringService) => _scoringService = scoringService;

    public Task<MatchScoreboardDto> Handle(RecalculateMatchScoreRequest request, CancellationToken cancellationToken) =>
        _scoringService.RecalculateAndBroadcastAsync(request.MatchId, broadcast: request.Broadcast, cancellationToken: cancellationToken);
}

public class SearchLiveMatchScoresRequest : PaginationFilter, IRequest<PaginationResponse<LiveMatchScoreDto>>
{
    public Guid? MatchId { get; set; }
    public string? MatchStatus { get; set; }
}

public class SearchLiveMatchScoresSpec : EntitiesByPaginationFilterSpec<LiveMatchScoreEntity, LiveMatchScoreDto>
{
    public SearchLiveMatchScoresSpec(SearchLiveMatchScoresRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.MatchStatus == request.MatchStatus, !string.IsNullOrWhiteSpace(request.MatchStatus))
            .OrderByDescending(x => x.LastUpdatedOn);
    }
}

public class SearchLiveMatchScoresRequestHandler : IRequestHandler<SearchLiveMatchScoresRequest, PaginationResponse<LiveMatchScoreDto>>
{
    private readonly IReadRepository<LiveMatchScoreEntity> _repository;
    public SearchLiveMatchScoresRequestHandler(IReadRepository<LiveMatchScoreEntity> repository) => _repository = repository;

    public Task<PaginationResponse<LiveMatchScoreDto>> Handle(SearchLiveMatchScoresRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchLiveMatchScoresSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

public class SearchPlayerMatchStatisticsRequest : PaginationFilter, IRequest<PaginationResponse<PlayerMatchStatisticsDto>>
{
    public Guid? MatchId { get; set; }
    public Guid? TournamentId { get; set; }
    public Guid? TeamId { get; set; }
    public Guid? PlayerId { get; set; }
}

public class SearchPlayerMatchStatisticsSpec : EntitiesByPaginationFilterSpec<PlayerMatchStatsEntity, PlayerMatchStatisticsDto>
{
    public SearchPlayerMatchStatisticsSpec(SearchPlayerMatchStatisticsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.PlayerId == request.PlayerId, request.PlayerId.HasValue)
            .OrderByDescending(x => x.RunsScored);
    }
}

public class SearchPlayerMatchStatisticsRequestHandler : IRequestHandler<SearchPlayerMatchStatisticsRequest, PaginationResponse<PlayerMatchStatisticsDto>>
{
    private readonly IReadRepository<PlayerMatchStatsEntity> _repository;
    public SearchPlayerMatchStatisticsRequestHandler(IReadRepository<PlayerMatchStatsEntity> repository) => _repository = repository;

    public Task<PaginationResponse<PlayerMatchStatisticsDto>> Handle(SearchPlayerMatchStatisticsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchPlayerMatchStatisticsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

public class SearchTeamMatchStatisticsRequest : PaginationFilter, IRequest<PaginationResponse<TeamMatchStatisticsDto>>
{
    public Guid? MatchId { get; set; }
    public Guid? TournamentId { get; set; }
    public Guid? TeamId { get; set; }
}

public class SearchTeamMatchStatisticsSpec : EntitiesByPaginationFilterSpec<TeamMatchStatsEntity, TeamMatchStatisticsDto>
{
    public SearchTeamMatchStatisticsSpec(SearchTeamMatchStatisticsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .OrderBy(x => x.InningsNumber);
    }
}

public class SearchTeamMatchStatisticsRequestHandler : IRequestHandler<SearchTeamMatchStatisticsRequest, PaginationResponse<TeamMatchStatisticsDto>>
{
    private readonly IReadRepository<TeamMatchStatsEntity> _repository;
    public SearchTeamMatchStatisticsRequestHandler(IReadRepository<TeamMatchStatsEntity> repository) => _repository = repository;

    public Task<PaginationResponse<TeamMatchStatisticsDto>> Handle(SearchTeamMatchStatisticsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTeamMatchStatisticsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
