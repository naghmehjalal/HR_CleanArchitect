using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.PersianTranslation;

public class PersianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
        => new()
        {
            Code = nameof(DuplicateEmail),
            Description = $"توسط شخص دیگری انتخاب شده است '{email}' ایمیل"
        };

    public override IdentityError DuplicateUserName(string userName)
        => new()
        {
            Code = nameof(DuplicateUserName),
            Description = $"توسط شخص دیگری انتخاب شده است '{userName}' نام کاربری"
        };

    public override IdentityError InvalidEmail(string? email)
        => new()
        {
            Code = nameof(InvalidEmail),
            Description = $"یک ایمیل معتبر نیست '{email}' ایمیل"
        };

    public override IdentityError DuplicateRoleName(string role)
        => new()
        {
            Code = nameof(DuplicateRoleName),
            Description = $"قبلاً ثبت شده است '{role}' نقش"
        };

    public override IdentityError InvalidRoleName(string? role)
        => new()
        {
            Code = nameof(InvalidRoleName),
            Description = $"معتبر نیست '{role}' نام نقش"
        };

    public override IdentityError PasswordRequiresDigit()
        => new()
        {
            Code = nameof(PasswordRequiresDigit),
            Description = "رمز عبور باید حداقل دارای یک عدد باشد"
        };

    public override IdentityError PasswordRequiresLower()
        => new()
        {
            Code = nameof(PasswordRequiresLower),
            Description = "رمز عبور باید حداقل دارای یک کاراکتر انگلیسی کوچک باشد ('a'-'z')"
        };

    public override IdentityError PasswordRequiresUpper()
        => new()
        {
            Code = nameof(PasswordRequiresUpper),
            Description = "رمز عبور باید حداقل دارای یک کاراکتر انگلیسی بزرگ باشد ('A'-'Z')"
        };

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => new()
        {
            Code = nameof(PasswordRequiresNonAlphanumeric),
            Description = "رمز عبور باید حداقل دارای یک کاراکتر ویژه باشد مثل '@#%^&'"
        };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        => new()
        {
            Code = nameof(PasswordRequiresUniqueChars),
            Description = $"کاراکتر متفاوت باشد {uniqueChars} رمز عبور باید حداقل دارای"
        };

    public override IdentityError PasswordTooShort(int length)
        => new()
        {
            Code = nameof(PasswordTooShort),
            Description = $"کاراکتر باشد {length} رمز عبور نباید کمتر از"
        };

    public override IdentityError InvalidUserName(string? userName)
        => new()
        {
            Code = nameof(InvalidUserName),
            Description = $"معتبر نیست '{userName}' نام کاربری"
        };

    public override IdentityError UserNotInRole(string role)
        => new()
        {
            Code = nameof(UserNotInRole),
            Description = $"نیست '{role}' کاربر مورد نظر دارای نقش"
        };

    public override IdentityError UserAlreadyInRole(string role)
        => new()
        {
            Code = nameof(UserAlreadyInRole),
            Description = $"است '{role}' کاربر مورد نظر از قبل دارای نقش"
        };

    public override IdentityError DefaultError()
        => new()
        {
            Code = nameof(DefaultError),
            Description = "خطای پیش‌بینی‌نشده رخ داد"
        };

    public override IdentityError ConcurrencyFailure()
        => new()
        {
            Code = nameof(ConcurrencyFailure),
            Description = "خطای همزمانی رخ داد"
        };

    public override IdentityError InvalidToken()
        => new()
        {
            Code = nameof(InvalidToken),
            Description = "توکن معتبر نیست"
        };

    public override IdentityError RecoveryCodeRedemptionFailed()
        => new()
        {
            Code = nameof(RecoveryCodeRedemptionFailed),
            Description = "کد بازیابی معتبر نیست"
        };

    public override IdentityError UserLockoutNotEnabled()
        => new()
        {
            Code = nameof(UserLockoutNotEnabled),
            Description = "قابلیت قفل حساب برای این کاربر فعال نیست"
        };

    public override IdentityError UserAlreadyHasPassword()
        => new()
        {
            Code = nameof(UserAlreadyHasPassword),
            Description = "کاربر از قبل رمز عبور دارد"
        };

    public override IdentityError PasswordMismatch()
        => new()
        {
            Code = nameof(PasswordMismatch),
            Description = "رمز عبور فعلی صحیح نیست"
        };

    public override IdentityError LoginAlreadyAssociated()
        => new()
        {
            Code = nameof(LoginAlreadyAssociated),
            Description = "از قبل یک حساب خارجی به این کاربر متصل است"
        };
}