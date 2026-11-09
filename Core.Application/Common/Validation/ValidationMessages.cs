namespace Core.Application.Common.Validation;

public static class ValidationMessages
{
    public const string Required = "این فیلد الزامی است.";
    public const string MaxLength = "طول این فیلد نباید بیشتر از {MaxLength} کاراکتر باشد.";
    public const string MinLength = "طول این فیلد نباید کمتر از {MinLength} کاراکتر باشد.";
    public const string InvalidEmail = "ایمیل واردشده معتبر نیست.";
    public const string InvalidPhoneNumber = "شماره‌ی موبایل واردشده معتبر نیست.";
    public const string NumericOnly = "این فیلد فقط باید شامل ارقام باشد.";
    public const string InvalidEnum = "مقدار انتخاب‌شده معتبر نیست.";
    public const string InvalidGuid = "شناسه‌ی واردشده معتبر نیست.";
    public const string EndDateAfterStartDate = "تاریخ پایان باید بعد از تاریخ شروع باشد.";
    public const string DateMustBeInPast = "تاریخ باید در گذشته باشد.";

}