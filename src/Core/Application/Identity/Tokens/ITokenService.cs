namespace FSH.WebApi.Application.Identity.Tokens;

public interface ITokenService : ITransientService
{
    Task<TokenResponse> GetTokenAsync(TokenRequest request, string ipAddress, CancellationToken cancellationToken);

    Task<TokenResponse> RefreshTokenAsync(RefreshTokenRequest request, string ipAddress);

    Task<SendOtpResponse> SendOtpAsync(SendOtpRequest request, CancellationToken cancellationToken);

    Task<TokenResponse> VerifyOtpAsync(VerifyOtpRequest request, string ipAddress, CancellationToken cancellationToken);
}