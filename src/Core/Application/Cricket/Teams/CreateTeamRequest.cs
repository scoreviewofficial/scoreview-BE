
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Teams;

public class CreateTeamRequest : IRequest<Guid>
{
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

public class CreateTeamRequestValidator : CustomValidator<CreateTeamRequest>
{
    public CreateTeamRequestValidator()
    {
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

public class CreateTeamRequestHandler
    : IRequestHandler<CreateTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<Team> _repository;

    public CreateTeamRequestHandler(
        IRepositoryWithEvents<Team> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTeamRequest request,
        CancellationToken cancellationToken)
    {
        var team = new Team(
            request.Name,
            request.ShortName,
            request.Description,
            request.Logo,
            request.City,
            request.ContactPerson,
            request.ContactMobile,
            request.ContactEmail,
            request.TeamColor);

        await _repository.AddAsync(team, cancellationToken);

        return team.Id;
    }
}
