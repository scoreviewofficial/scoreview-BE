namespace FSH.WebApi.Application.Identity.Users;

public class CreateUserRequest
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Email { get; set; }
    public string? UserName { get; set; }
    public string Password { get; set; } = default!;
    public string ConfirmPassword { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public bool IsWhatsAppOptIn { get; set; } = true;
}