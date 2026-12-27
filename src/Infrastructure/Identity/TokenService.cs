using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FSH.WebApi.Application.Common.Caching;
using FSH.WebApi.Application.Common.Exceptions;
using FSH.WebApi.Application.Common.Notifications;
using FSH.WebApi.Application.Identity.Tokens;
using FSH.WebApi.Application.Identity.Users;
using FSH.WebApi.Infrastructure.Auth;
using FSH.WebApi.Infrastructure.Auth.Jwt;
using FSH.WebApi.Infrastructure.Multitenancy;
using FSH.WebApi.Infrastructure.Notifications;
using FSH.WebApi.Shared.Authorization;
using FSH.WebApi.Shared.Multitenancy;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FSH.WebApi.Infrastructure.Identity;

internal class TokenService : ITokenService
{
    private static readonly TimeSpan OtpExpiration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan OtpRateLimitWindow = TimeSpan.FromSeconds(30);

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer _t;
    private readonly SecuritySettings _securitySettings;
    private readonly JwtSettings _jwtSettings;
    private readonly FSHTenantInfo? _currentTenant;
    private readonly ICacheService _cache;
    private readonly IWhatsAppNotificationService _whatsAppService;
    private readonly WhatsAppSettings _whatsAppSettings;
    private readonly ILogger<TokenService> _logger;

    public TokenService(
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSettings> jwtSettings,
        IStringLocalizer<TokenService> localizer,
        FSHTenantInfo? currentTenant,
        IOptions<SecuritySettings> securitySettings,
        ICacheService cache,
        IWhatsAppNotificationService whatsAppService,
        IOptions<WhatsAppSettings> whatsAppSettings,
        ILogger<TokenService> logger)
    {
        _userManager = userManager;
        _t = localizer;
        _jwtSettings = jwtSettings.Value;
        _currentTenant = currentTenant;
        _securitySettings = securitySettings.Value;
        _cache = cache;
        _whatsAppService = whatsAppService;
        _whatsAppSettings = whatsAppSettings.Value;
        _logger = logger;
    }

    public async Task<TokenResponse> GetTokenAsync(TokenRequest request, string ipAddress, CancellationToken cancellationToken)
    {
        string? identifier = request.GetResolvedIdentifier();
        if (string.IsNullOrWhiteSpace(_currentTenant?.Id)
            || string.IsNullOrWhiteSpace(identifier)
            || await FindUserByIdentifierAsync(identifier, cancellationToken) is not { } user
            || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedException(_t["Authentication Failed."]);
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedException(_t["User Not Active. Please contact the administrator."]);
        }

       /* if (_securitySettings.RequireConfirmedAccount && !user.EmailConfirmed)
        {
            throw new UnauthorizedException(_t["E-Mail not confirmed."]);
        }*/

        if (_currentTenant.Id != MultitenancyConstants.Root.Id)
        {
            if (!_currentTenant.IsActive)
            {
                throw new UnauthorizedException(_t["Tenant is not Active. Please contact the Application Administrator."]);
            }

            if (DateTime.UtcNow > _currentTenant.ValidUpto)
            {
                throw new UnauthorizedException(_t["Tenant Validity Has Expired. Please contact the Application Administrator."]);
            }
        }

        return await GenerateTokensAndUpdateUser(user, ipAddress);
    }

    public async Task<TokenResponse> RefreshTokenAsync(RefreshTokenRequest request, string ipAddress)
    {
        var userPrincipal = GetPrincipalFromExpiredToken(request.Token);
        string? userEmail = userPrincipal.GetEmail();
        var user = await _userManager.FindByEmailAsync(userEmail!);
        if (user is null)
        {
            throw new UnauthorizedException(_t["Authentication Failed."]);
        }

        if (user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new UnauthorizedException(_t["Invalid Refresh Token."]);
        }

        return await GenerateTokensAndUpdateUser(user, ipAddress);
    }

    private async Task<TokenResponse> GenerateTokensAndUpdateUser(ApplicationUser user, string ipAddress)
    {
        string token = GenerateJwt(user, ipAddress);

        user.RefreshToken = GenerateRefreshToken();
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationInDays);

        await _userManager.UpdateAsync(user);

        return new TokenResponse(token, user.RefreshToken, user.RefreshTokenExpiryTime);
    }

    private string GenerateJwt(ApplicationUser user, string ipAddress) =>
        GenerateEncryptedToken(GetSigningCredentials(), GetClaims(user, ipAddress));

    public async Task<SendOtpResponse> SendOtpAsync(SendOtpRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_currentTenant?.Id))
        {
            throw new UnauthorizedException(_t["Invalid Tenant."]);
        }

        string normalizedPhone = PhoneNumberHelper.NormalizeLast10Digits(request.PhoneNumber);
        if (normalizedPhone.Length != 10)
        {
            throw new CustomException(_t["Please enter a valid 10-digit mobile number."], statusCode: HttpStatusCode.BadRequest);
        }

        string cacheKey = GetOtpCacheKey(normalizedPhone);
        var existingOtp = await _cache.GetAsync<OtpCacheEntry>(cacheKey, cancellationToken);
        if (existingOtp is not null)
        {
            var elapsed = DateTime.UtcNow - existingOtp.CreatedOn;
            if (elapsed < OtpRateLimitWindow)
            {
                int waitSeconds = (int)Math.Ceiling((OtpRateLimitWindow - elapsed).TotalSeconds);
                throw new CustomException(
                    string.Format(_t["Please wait {0} seconds before requesting another OTP."], waitSeconds),
                    statusCode: HttpStatusCode.TooManyRequests);
            }
        }

        string otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var now = DateTime.UtcNow;
        var entry = new OtpCacheEntry(normalizedPhone, otp, now.Add(OtpExpiration), false, now);
        await _cache.SetAsync(cacheKey, entry, OtpExpiration, cancellationToken);

        var existingUser = await FindUserByPhoneAsync(normalizedPhone, cancellationToken);
        bool isNewUser = existingUser is null;

        if (_whatsAppSettings.Enabled && _whatsAppService.IsConfigured)
        {
            await _whatsAppService.SendMessageAsync(
                normalizedPhone,
                $"Your ScoreView login OTP is {otp}. It is valid for 5 minutes. Do not share this code with anyone.",
                cancellationToken);

            return new SendOtpResponse("OTP sent successfully", null, isNewUser);
        }

        _logger.LogInformation("DEV OTP generated for {PhoneNumber}: {Otp} (valid for 5 minutes)", normalizedPhone, otp);
        return new SendOtpResponse("OTP sent successfully", otp, isNewUser);
    }

    public async Task<TokenResponse> VerifyOtpAsync(VerifyOtpRequest request, string ipAddress, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_currentTenant?.Id))
        {
            throw new UnauthorizedException(_t["Invalid Tenant."]);
        }

        string normalizedPhone = PhoneNumberHelper.NormalizeLast10Digits(request.PhoneNumber);
        if (normalizedPhone.Length != 10)
        {
            throw new CustomException(_t["Please enter a valid 10-digit mobile number."], statusCode: HttpStatusCode.BadRequest);
        }

        string cacheKey = GetOtpCacheKey(normalizedPhone);
        var entry = await _cache.GetAsync<OtpCacheEntry>(cacheKey, cancellationToken);

        bool codeMatches = entry is not null
            && !entry.IsUsed
            && entry.ExpiresAt > DateTime.UtcNow
            && string.Equals(entry.Code, request.Otp?.Trim(), StringComparison.Ordinal);

        if (!codeMatches || entry is null)
        {
            throw new CustomException(_t["Invalid or expired OTP."], statusCode: HttpStatusCode.BadRequest);
        }

        // Mark OTP as used to prevent replay
        await _cache.SetAsync(cacheKey, entry with { IsUsed = true }, OtpExpiration, cancellationToken);

        var user = await FindUserByPhoneAsync(normalizedPhone, cancellationToken);
        if (user is null)
        {
            var (firstName, lastName) = SplitFullName(request.FullName);
            user = new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = normalizedPhone,
                UserName = $"user_{normalizedPhone}",
                Email = PhoneNumberHelper.BuildPlaceholderEmail(normalizedPhone),
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                IsWhatsAppOptIn = true
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                throw new InternalServerException(_t["Validation Errors Occurred."], createResult.GetErrors(_t));
            }

            await _userManager.AddToRoleAsync(user, FSHRoles.Basic);

            if (_whatsAppSettings.Enabled && _whatsAppService.IsConfigured)
            {
                await _whatsAppService.SendWelcomeMessageAsync(normalizedPhone, firstName, cancellationToken);
            }
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedException(_t["User Not Active. Please contact the administrator."]);
        }

        if (_currentTenant.Id != MultitenancyConstants.Root.Id)
        {
            if (!_currentTenant.IsActive)
            {
                throw new UnauthorizedException(_t["Tenant is not Active. Please contact the Application Administrator."]);
            }

            if (DateTime.UtcNow > _currentTenant.ValidUpto)
            {
                throw new UnauthorizedException(_t["Tenant Validity Has Expired. Please contact the Application Administrator."]);
            }
        }

        return await GenerateTokensAndUpdateUser(user, ipAddress);
    }

    private string GetOtpCacheKey(string normalizedPhone) =>
        $"otp:{_currentTenant!.Id}:{normalizedPhone}";

    private static (string FirstName, string LastName) SplitFullName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return ("Player", string.Empty);
        }

        var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 1
            ? (parts[0], string.Empty)
            : (parts[0], parts[1].Trim());
    }

    private async Task<ApplicationUser?> FindUserByPhoneAsync(string normalizedPhone, CancellationToken cancellationToken)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone, cancellationToken);
        if (user is not null)
        {
            return user;
        }

        var candidates = await _userManager.Users
            .Where(u => u.PhoneNumber != null && u.PhoneNumber != string.Empty)
            .ToListAsync(cancellationToken);

        return candidates.FirstOrDefault(u => PhoneNumberHelper.NormalizeLast10Digits(u.PhoneNumber) == normalizedPhone);
    }

    private sealed record OtpCacheEntry(
        string PhoneNumber,
        string Code,
        DateTime ExpiresAt,
        bool IsUsed,
        DateTime CreatedOn);

    private async Task<ApplicationUser?> FindUserByIdentifierAsync(string identifier, CancellationToken cancellationToken)
    {
        // 1. Try email lookup first
        var user = await _userManager.FindByEmailAsync(identifier.Normalize());
        if (user is not null)
        {
            return user;
        }

        // 2. Fallback to normalized mobile number lookup
        string normalizedPhone = PhoneNumberHelper.Normalize(identifier);
        if (string.IsNullOrEmpty(normalizedPhone))
        {
            return null;
        }

        user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone || u.PhoneNumber == identifier, cancellationToken);
        if (user is not null)
        {
            return user;
        }

        // Handle legacy rows stored with spaces, dashes, or +91 prefix
        var candidates = await _userManager.Users
            .Where(u => u.PhoneNumber != null && u.PhoneNumber != string.Empty)
            .ToListAsync(cancellationToken);

        return candidates.FirstOrDefault(u => PhoneNumberHelper.Normalize(u.PhoneNumber) == normalizedPhone);
    }

    private IEnumerable<Claim> GetClaims(ApplicationUser user, string ipAddress) =>
        new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(FSHClaims.Fullname, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.Name, user.FirstName ?? string.Empty),
            new(ClaimTypes.Surname, user.LastName ?? string.Empty),
            new(FSHClaims.IpAddress, ipAddress),
            new(FSHClaims.Tenant, _currentTenant!.Id),
            new(FSHClaims.ImageUrl, user.ImageUrl ?? string.Empty),
            new(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty)
        };

    private static string GenerateRefreshToken()
    {
        byte[] randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private string GenerateEncryptedToken(SigningCredentials signingCredentials, IEnumerable<Claim> claims)
    {
        var token = new JwtSecurityToken(
           claims: claims,
           expires: DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationInMinutes),
           signingCredentials: signingCredentials);
        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
            ValidateIssuer = false,
            ValidateAudience = false,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero,
            ValidateLifetime = false
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(
                SecurityAlgorithms.HmacSha256,
                StringComparison.InvariantCultureIgnoreCase))
        {
            throw new UnauthorizedException(_t["Invalid Token."]);
        }

        return principal;
    }

    private SigningCredentials GetSigningCredentials()
    {
        byte[] secret = Encoding.UTF8.GetBytes(_jwtSettings.Key);
        return new SigningCredentials(new SymmetricSecurityKey(secret), SecurityAlgorithms.HmacSha256);
    }
}