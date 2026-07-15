using PRM.Contracts.Common;

namespace PRM.Contracts.Authentication;

public static class PasswordPolicy
{
    public const int MinimumLength = 8;

    public static Result Validate(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinimumLength)
            return Result.Failure($"Password must be at least {MinimumLength} characters long.");

        if (!password.Any(char.IsUpper))
            return Result.Failure("Password must contain at least one uppercase letter.");

        if (!password.Any(char.IsDigit))
            return Result.Failure("Password must contain at least one number.");

        return Result.Success();
    }
}
