namespace Core.Application.Common.Validation;

public static class ValidationMessages
{
    public const string Required = "این فیلد الزامی است.";
    public const string MaxLength = "طول این فیلد نباید بیشتر از {MaxLength} کاراکتر باشد.";
    public const string MinLength = "طول این فیلد نباید کمتر از {MinLength} کاراکتر باشد.";
    public const string BetweenLength = "مقدار واردشده باید بین {MinLength} تا {MaxLength} کاراکتر باشد.";
    public const string InvalidPhoneNumber = "شماره‌ی موبایل واردشده معتبر نیست.";
    public const string InvalidEnum = "مقدار انتخاب‌شده معتبر نیست.";
    public const string InvalidGuid = "شناسه‌ی واردشده معتبر نیست.";
    public const string InvalidCharacters = "این فیلد شامل کاراکترهای غیرمجاز است.";

    //------------------------- DATE ---------------------
    public const string EndDateAfterStartDate = "تاریخ پایان باید بعد از تاریخ شروع باشد.";
    public const string DateMustBeInPast = "تاریخ باید در گذشته باشد.";
    //-------------------------------------------------
    public const string NumericOnly = "این فیلد فقط باید شامل ارقام باشد.";

    //------------------------- PASSWORD  EMAIL ---------------------
    public const string InvalidEmail = "ایمیل واردشده معتبر نیست.";
    public const string PasswordMismatch = "رمز عبور و تکرار آن یکسان نیستند.";
    public const string NewPasswordCannotBeSameAsCurrent = 
        "رمز عبور جدید نباید با رمز عبور فعلی یکسان باشد.";
    public const string UserNameInvalidCharacters =
    "نام کاربری فقط می‌تواند شامل حروف انگلیسی، عدد و نقطه، خط تیره یا زیرخط باشد.";
    public const string UserNameCannotContainAt = "نام کاربری نباید شامل @ باشد.";

}