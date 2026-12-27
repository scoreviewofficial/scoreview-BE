using FSH.WebApi.Application.Common.Notifications;
using FSH.WebApi.Application.Cricket.TournamentPointsTable;
using FSH.WebApi.Domain.Cricket.Matches;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Application.Cricket.MatchResult;

public class CreateMatchResultRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
    public Guid? WinnerTeamId { get; set; }
    public string ResultType { get; set; } = string.Empty;
    public int? WinByRuns { get; set; }
    public int? WinByWickets { get; set; }
    public string? ResultDescription { get; set; }
}

public class CreateMatchResultRequestValidator : CustomValidator<CreateMatchResultRequest>
{
    public CreateMatchResultRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
        RuleFor(x => x.ResultType).NotEmpty();
    }
}

public class CreateMatchResultRequestHandler : IRequestHandler<CreateMatchResultRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchResultEntity> _repository;
    private readonly IRepositoryWithEvents<Match> _matchRepository;
    private readonly IPointsTableService _pointsTableService;
    private readonly IWhatsAppNotificationService _whatsAppService;

    public CreateMatchResultRequestHandler(
        IRepositoryWithEvents<MatchResultEntity> repository,
        IRepositoryWithEvents<Match> matchRepository,
        IPointsTableService pointsTableService,
        IWhatsAppNotificationService whatsAppService)
    {
        _repository = repository;
        _matchRepository = matchRepository;
        _pointsTableService = pointsTableService;
        _whatsAppService = whatsAppService;
    }

    public async Task<Guid> Handle(CreateMatchResultRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchResultEntity(
            request.MatchId,
            request.WinnerTeamId,
            request.ResultType,
            request.WinByRuns,
            request.WinByWickets,
            request.ResultDescription);

        await _repository.AddAsync(entity, cancellationToken);

        var match = await _matchRepository.GetByIdAsync(request.MatchId, cancellationToken);
        if (match is not null)
        {
            match.UpdateStatus("Completed");
            await _matchRepository.UpdateAsync(match, cancellationToken);
            await _pointsTableService.RecalculateAsync(match.TournamentId, cancellationToken);
            await _whatsAppService.SendMatchEventToOptInUsersAsync(
                "Match Completed",
                request.ResultDescription ?? $"Final result: {request.ResultType}",
                cancellationToken);
        }

        return entity.Id;
    }
}