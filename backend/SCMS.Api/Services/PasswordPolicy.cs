namespace SCMS.Api.Services;

public static class PasswordPolicy
{
    public const int MinimumLength = 12;

    public static bool IsValid(string? password, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinimumLength)
        {
            error = $"Password must be at least {MinimumLength} characters long.";
            return false;
        }

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);

        if (!hasUpper || !hasLower || !hasDigit)
        {
            error = "Password must contain at least one uppercase letter, one lowercase letter, and one digit.";
            return false;
        }

        return true;
    }
}