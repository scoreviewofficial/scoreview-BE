
namespace FSH.WebApi.Domain.Cricket.Teams;

public class Team : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    public string? ShortName { get; private set; }

    public string? Description { get; private set; }

    public string? Logo { get; private set; }

    public string City { get; private set; } = string.Empty;

    public string ContactPerson { get; private set; } = string.Empty;

    public string ContactMobile { get; private set; } = string.Empty;

    public string? ContactEmail { get; private set; }

    public string? TeamColor { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    private Team()
    {
    }

    public Team(
        string name,
        string? shortName,
        string? description,
        string? logo,
        string city,
        string contactPerson,
        string contactMobile,
        string? contactEmail,
        string? teamColor = null)
    {
        Name = name;
        ShortName = shortName;
        Description = description;
        Logo = logo;
        City = city;
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ContactEmail = contactEmail;
        TeamColor = teamColor;
        IsActive = true;
    }

    public Team Update(
        string name,
        string? shortName,
        string? description,
        string? logo,
        string city,
        string contactPerson,
        string contactMobile,
        string? contactEmail,
        string? teamColor = null)
    {
        Name = name;
        ShortName = shortName;
        Description = description;
        Logo = logo;
        City = city;
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ContactEmail = contactEmail;
        TeamColor = teamColor;

        return this;
    }

    public Team ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
