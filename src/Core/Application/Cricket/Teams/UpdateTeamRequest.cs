
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Teams;

public class UpdateTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;

    public string? ShortName { get; set; }

    public string? Description { get; set; }

    public string? Logo { get; set; }

    public string City { get; set; } = default!;

    public string ContactPerson { get; set; } = default!;

    public string ContactMobile { get; set; } = default!;

    public string? ContactEmail { get; set; }

    public string? TeamColor { get; set; }
}

public class UpdateTeamRequestValidator : CustomValidator<UpdateTeamRequest>
{
    public UpdateTeamRequestValidator()
    {
        RuleFor(p => p.Id).NotEmpty();

        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.ShortName)
            .MaximumLength(50);

        RuleFor(p => p.Description)
            .MaximumLength(1000);

        RuleFor(p => p.City)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.ContactPerson)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.ContactMobile)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(p => p.ContactEmail)
            .EmailAddress()
            .When(p => !string.IsNullOrWhiteSpace(p.ContactEmail));

        RuleFor(p => p.TeamColor)
            .MaximumLength(20);
    }
}

public class UpdateTeamRequestHandler
    : IRequestHandler<UpdateTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<Team> _repository;
    private readonly IStringLocalizer _t;

    public UpdateTeamRequestHandler(
        IRepositoryWithEvents<Team> repository,
        IStringLocalizer<UpdateTeamRequestHandler> localizer)
    {
        _repository = repository;
        _t = localizer;
    }

    public async Task<Guid> Handle(
        UpdateTeamRequest request,
        CancellationToken cancellationToken)
    {
        var team = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = team
            ?? throw new NotFoundException(
                _t["Team {0} Not Found.", request.Id]);

        if (team.Deleted)
        {
            throw new NotFoundException(
                _t["Team {0} Not Found.", request.Id]);
        }

        team.Update(
            request.Name,
            request.ShortName,
            request.Description,
            request.Logo,
            request.City,
            request.ContactPerson,
            request.ContactMobile,
            request.ContactEmail,
            request.TeamColor);

        await _repository.UpdateAsync(team, cancellationToken);

        return team.Id;
    }
}
