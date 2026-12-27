using FSH.WebApi.Application.Identity.Users;

namespace FSH.WebApi.Application.Identity.Tokens;

public record SendOtpRequest(string PhoneNumber, string? FullName = null);

public record SendOtpResponse(string Message, string? DevOtp, bool IsNewUser);

public record VerifyOtpRequest(string PhoneNumber, string Otp, string? FullName = null);

public class SendOtpRequestValidator : CustomValidator<SendOtpRequest>
{
    public SendOtpRequestValidator(IStringLocalizer<SendOtpRequestValidator> T)
    {
        RuleFor(p => p.PhoneNumber).Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage(T["Mobile number is required."])
            .Must(phone => PhoneNumberHelper.NormalizeLast10Digits(phone).Length == 10)
                .WithMessage(T["Please enter a valid 10-digit mobile number."]);
    }
}

public class VerifyOtpRequestValidator : CustomValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator(IStringLocalizer<VerifyOtpRequestValidator> T)
    {
        RuleFor(p => p.PhoneNumber).Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage(T["Mobile number is required."])
            .Must(phone => PhoneNumberHelper.NormalizeLast10Digits(phone).Length == 10)
                .WithMessage(T["Please enter a valid 10-digit mobile number."]);

        RuleFor(p => p.Otp).Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage(T["OTP is required."])
            .Length(6)
                .WithMessage(T["OTP must be 6 digits."]);
    }
}
