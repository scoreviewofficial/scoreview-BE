
namespace FSH.WebApi.Application.Cricket.Teams;

public class TeamDto : IDto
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

    public bool IsActive { get; set; }
}
