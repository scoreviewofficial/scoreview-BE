using FSH.WebApi.Application.Common.Notifications;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Teams;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;

namespace FSH.WebApi.Application.Cricket.MatchToss;

public class MatchTossDto : IDto
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Guid TossWinnerTeamId { get; set; }
    public string TossDecision { get; set; } = string.Empty;
    public Guid? BattingFirstTeamId { get; set; }
    public Guid? BowlingFirstTeamId { get; set; }
    public Guid? TossCalledByTeamId { get; set; }
    public string? TossCall { get; set; }
    public DateTime? TossTime { get; set; }
    public string? TossNotes { get; set; }
    public bool IsActive { get; set; }
}

public class CreateMatchTossRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
    public Guid TossWinnerTeamId { get; set; }
    public string TossDecision { get; set; } = "Bat";
    public Guid? BattingFirstTeamId { get; set; }
    public Guid? BowlingFirstTeamId { get; set; }
    public Guid? TossCalledByTeamId { get; set; }
    public string? TossCall { get; set; }
    public DateTime? TossTime { get; set; }
    public string? TossNotes { get; set; }
}

public class CreateMatchTossRequestValidator : CustomValidator<CreateMatchTossRequest>
{
    public CreateMatchTossRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
        RuleFor(x => x.TossWinnerTeamId).NotEmpty();
        RuleFor(x => x.TossDecision).NotEmpty();
    }
}

public class CreateMatchTossRequestHandler : IRequestHandler<CreateMatchTossRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTossEntity> _repository;
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IReadRepository<Team> _teamRepository;
    private readonly IWhatsAppNotificationService _whatsAppService;

    public CreateMatchTossRequestHandler(
        IRepositoryWithEvents<MatchTossEntity> repository,
        IReadRepository<Match> matchRepository,
        IReadRepository<Team> teamRepository,
        IWhatsAppNotificationService whatsAppService)
    {
        _repository = repository;
        _matchRepository = matchRepository;
        _teamRepository = teamRepository;
        _whatsAppService = whatsAppService;
    }

    public async Task<Guid> Handle(CreateMatchTossRequest request, CancellationToken cancellationToken)
    {
        var (battingFirst, bowlingFirst) = await ResolveBattingOrderAsync(
            request.MatchId,
            request.TossWinnerTeamId,
            request.TossDecision,
            request.BattingFirstTeamId,
            request.BowlingFirstTeamId,
            cancellationToken);

        var entity = new MatchTossEntity(
            request.MatchId,
            request.TossWinnerTeamId,
            request.TossDecision,
            battingFirst,
            bowlingFirst,
            request.TossCalledByTeamId,
            request.TossCall,
            request.TossTime,
            request.TossNotes);

        await _repository.AddAsync(entity, cancellationToken);

        var tossWinner = await _teamRepository.GetByIdAsync(request.TossWinnerTeamId, cancellationToken);
        string winnerName = tossWinner?.Name ?? "Toss Winner";
        await _whatsAppService.SendMatchEventToOptInUsersAsync(
            "Toss Result",
            $"{winnerName} won the toss and elected to {request.TossDecision}.",
            cancellationToken);

        return entity.Id;
    }

    private async Task<(Guid? Batting, Guid? Bowling)> ResolveBattingOrderAsync(
        Guid matchId,
        Guid tossWinnerTeamId,
        string tossDecision,
        Guid? battingFirst,
        Guid? bowlingFirst,
        CancellationToken cancellationToken)
    {
        if (battingFirst.HasValue && bowlingFirst.HasValue)
        {
            return (battingFirst, bowlingFirst);
        }

        var match = await _matchRepository.GetByIdAsync(matchId, cancellationToken);
        if (match is null)
        {
            return (battingFirst, bowlingFirst);
        }

        Guid otherTeamId = match.TeamAId == tossWinnerTeamId ? match.TeamBId : match.TeamAId;
        bool choseBat = string.Equals(tossDecision, "Bat", StringComparison.OrdinalIgnoreCase);

        return choseBat ? (tossWinnerTeamId, otherTeamId) : (otherTeamId, tossWinnerTeamId);
    }
}

public class UpdateMatchTossRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid TossWinnerTeamId { get; set; }
    public string TossDecision { get; set; } = "Bat";
    public Guid? BattingFirstTeamId { get; set; }
    public Guid? BowlingFirstTeamId { get; set; }
    public Guid? TossCalledByTeamId { get; set; }
    public string? TossCall { get; set; }
    public DateTime? TossTime { get; set; }
    public string? TossNotes { get; set; }
}

public class UpdateMatchTossRequestHandler : IRequestHandler<UpdateMatchTossRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTossEntity> _repository;
    public UpdateMatchTossRequestHandler(IRepositoryWithEvents<MatchTossEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateMatchTossRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchToss {request.Id} not found.");

        entity.Update(
            request.TossWinnerTeamId,
            request.TossDecision,
            request.BattingFirstTeamId,
            request.BowlingFirstTeamId,
            request.TossCalledByTeamId,
            request.TossCall,
            request.TossTime,
            request.TossNotes);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteMatchTossRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteMatchTossRequest(Guid id) => Id = id;
}

public class DeleteMatchTossRequestHandler : IRequestHandler<DeleteMatchTossRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTossEntity> _repository;
    public DeleteMatchTossRequestHandler(IRepositoryWithEvents<MatchTossEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteMatchTossRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchToss {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetMatchTossRequest : IRequest<MatchTossDto>
{
    public Guid Id { get; set; }
    public GetMatchTossRequest(Guid id) => Id = id;
}

public class GetMatchTossByMatchRequest : IRequest<MatchTossDto>
{
    public Guid MatchId { get; set; }
    public GetMatchTossByMatchRequest(Guid matchId) => MatchId = matchId;
}

public class MatchTossByIdSpec : Specification<MatchTossEntity, MatchTossDto>, ISingleResultSpecification
{
    public MatchTossByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class MatchTossByMatchSpec : Specification<MatchTossEntity, MatchTossDto>, ISingleResultSpecification
{
    public MatchTossByMatchSpec(Guid matchId) => Query.Where(x => x.MatchId == matchId && !x.Deleted);
}

public class GetMatchTossRequestHandler : IRequestHandler<GetMatchTossRequest, MatchTossDto>
{
    private readonly IReadRepository<MatchTossEntity> _repository;
    public GetMatchTossRequestHandler(IReadRepository<MatchTossEntity> repository) => _repository = repository;

    public async Task<MatchTossDto> Handle(GetMatchTossRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new MatchTossByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"MatchToss {request.Id} not found.");
}

public class GetMatchTossByMatchRequestHandler : IRequestHandler<GetMatchTossByMatchRequest, MatchTossDto>
{
    private readonly IReadRepository<MatchTossEntity> _repository;
    public GetMatchTossByMatchRequestHandler(IReadRepository<MatchTossEntity> repository) => _repository = repository;

    public async Task<MatchTossDto> Handle(GetMatchTossByMatchRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new MatchTossByMatchSpec(request.MatchId), cancellationToken)
        ?? throw new NotFoundException($"MatchToss for Match {request.MatchId} not found.");
}

public class SearchMatchTossRequest : PaginationFilter, IRequest<PaginationResponse<MatchTossDto>>
{
    public Guid? MatchId { get; set; }
    public Guid? TossWinnerTeamId { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchTossSpec : EntitiesByPaginationFilterSpec<MatchTossEntity, MatchTossDto>
{
    public SearchMatchTossSpec(SearchMatchTossRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.TossWinnerTeamId == request.TossWinnerTeamId, request.TossWinnerTeamId.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue);
    }
}

public class SearchMatchTossRequestHandler : IRequestHandler<SearchMatchTossRequest, PaginationResponse<MatchTossDto>>
{
    private readonly IReadRepository<MatchTossEntity> _repository;
    public SearchMatchTossRequestHandler(IReadRepository<MatchTossEntity> repository) => _repository = repository;

    public Task<PaginationResponse<MatchTossDto>> Handle(SearchMatchTossRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchMatchTossSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
