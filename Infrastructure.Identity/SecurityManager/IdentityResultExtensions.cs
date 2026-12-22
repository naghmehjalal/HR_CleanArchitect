using Core.Application.Common.Results;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.SecurityManager;

internal static class IdentityResultExtensions
{
    private static readonly HashSet<string> ValidationCodes =
    [
        nameof(IdentityErrorDescriber.DuplicateEmail),
        nameof(IdentityErrorDescriber.DuplicateUserName),
        nameof(IdentityErrorDescriber.InvalidEmail),
        nameof(IdentityErrorDescriber.InvalidUserName),
        nameof(IdentityErrorDescriber.DuplicateRoleName),
        nameof(IdentityErrorDescriber.InvalidRoleName),
        nameof(IdentityErrorDescriber.PasswordTooShort),
        nameof(IdentityErrorDescriber.PasswordRequiresDigit),
        nameof(IdentityErrorDescriber.PasswordRequiresLower),
        nameof(IdentityErrorDescriber.PasswordRequiresUpper),
        nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric),
        nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars),
        nameof(IdentityErrorDescriber.PasswordMismatch),
    ];

    // Validation-type errors -> Validation, anything else -> Unexpected.
    // Descriptions come from PersianIdentityErrorDescriber.
    public static Result<T> ToFailure<T>(this IdentityResult result, string code)
    {
        var message = string.Join("، ", result.Errors.Select(e => e.Description));
        var isValidation = result.Errors.Any(e => ValidationCodes.Contains(e.Code));

        return Result<T>.Failure(isValidation
            ? Error.Validation(code, message)
            : Error.Unexpected(code, message));
    }

    public static Result ToFailure(this IdentityResult identityResult, string code)
    => Result.Failure(identityResult.ToFailure<bool>(code).Error);
}