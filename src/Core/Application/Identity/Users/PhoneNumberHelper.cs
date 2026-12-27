using System.Text.RegularExpressions;

namespace FSH.WebApi.Application.Identity.Users;

public static partial class PhoneNumberHelper
{
    [GeneratedRegex(@"[^\d]")]
    private static partial Regex NonDigitRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public static string Normalize(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return string.Empty;
        }

        string digits = NonDigitRegex().Replace(phoneNumber.Trim(), string.Empty);

        // Strip common leading country code / trunk prefix for 10-digit Indian mobile numbers
        if (digits.Length == 12 && digits.StartsWith("91", StringComparison.Ordinal))
        {
            return digits[2..];
        }

        if (digits.Length == 11 && digits.StartsWith('0'))
        {
            return digits[1..];
        }

        return digits;
    }

    public static string NormalizeLast10Digits(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return string.Empty;
        }

        string digits = NonDigitRegex().Replace(phoneNumber.Trim(), string.Empty);
        return digits.Length > 10 ? digits[^10..] : digits;
    }

    public static bool IsValidPhoneNumber(string? phoneNumber)
    {
        string normalized = Normalize(phoneNumber);
        return normalized.Length is >= 10 and <= 15;
    }

    public static bool LooksLikeEmail(string? value) =>
        !string.IsNullOrWhiteSpace(value) && EmailRegex().IsMatch(value.Trim());

    public static string ToE164Digits(string? phoneNumber, string defaultCountryCode = "91")
    {
        string digits = NonDigitRegex().Replace(phoneNumber?.Trim() ?? string.Empty, string.Empty);
        if (digits.Length == 10 && !string.IsNullOrWhiteSpace(defaultCountryCode))
        {
            return $"{defaultCountryCode.TrimStart('+')}{digits}";
        }

        if (digits.Length == 11 && digits.StartsWith('0') && !string.IsNullOrWhiteSpace(defaultCountryCode))
        {
            return $"{defaultCountryCode.TrimStart('+')}{digits[1..]}";
        }

        return digits;
    }

    public static string BuildPlaceholderEmail(string normalizedPhone) =>
        $"{normalizedPhone}@scoreview.local";
}
