using FSH.WebApi.Application.Identity.Users;

namespace FSH.WebApi.Application.Identity.Tokens;

public record TokenRequest(string? Email, string Password, string? PhoneNumber = null, string? Identifier = null)
{
    public string? GetResolvedIdentifier()
    {
        if (!string.IsNullOrWhiteSpace(Email))
        {
            return Email.Trim();
        }

        if (!string.IsNullOrWhiteSpace(PhoneNumber))
        {
            return PhoneNumber.Trim();
        }

        if (!string.IsNullOrWhiteSpace(Identifier))
        {
            return Identifier.Trim();
        }

        return null;
    }
}

public class TokenRequestValidator : CustomValidator<TokenRequest>
{
    public TokenRequestValidator(IStringLocalizer<TokenRequestValidator> T)
    {
        RuleFor(p => p)
            .Must(p => !string.IsNullOrWhiteSpace(p.GetResolvedIdentifier()))
                .WithMessage(T["Email or mobile number is required."])
            .Must(p =>
            {
                string? identifier = p.GetResolvedIdentifier();
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    return true;
                }

                return PhoneNumberHelper.LooksLikeEmail(identifier)
                    || PhoneNumberHelper.IsValidPhoneNumber(identifier);
            })
                .WithMessage(T["Invalid email address or mobile number."]);

        RuleFor(p => p.Password).Cascade(CascadeMode.Stop)
            .NotEmpty();
    }
}