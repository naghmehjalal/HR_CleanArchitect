namespace Core.Application.Common.Validation;

public static class ValidationMessages
{
    public const string Required =
        "{PropertyName} is required.";

    public const string NotNull =
        "{PropertyName} cannot be null.";

    public const string NotEmpty =
        "{PropertyName} cannot be empty.";

    public const string InvalidFormat =
        "{PropertyName} has an invalid format.";

    public const string InvalidValue =
        "{PropertyName} contains an invalid value.";

    public const string MaxLength =
        "{PropertyName} must not exceed {MaxLength} characters.";

    public const string MinLength =
        "{PropertyName} must be at least {MinLength} characters.";

    public const string Length =
        "{PropertyName} must be between {MinLength} and {MaxLength} characters.";

    public const string LessThan =
        "{PropertyName} must be less than {ComparisonValue}.";

    public const string Email =
        "{PropertyName} is not a valid email address.";

    public const string Guid =
        "{PropertyName} is not a valid identifier.";

    public const string Unique =
        "{PropertyName} already exists.";

    public const string EndDateAfterStartDate =
       "EndDate must be later than StartDate.";

    public const string Exists =
        "{PropertyName} does not exist.";

    public const string NumericOnly =
        "{PropertyName} must be number";

    public const string InvalidPhoneNumber =
        "{PropertyName} is not a valid phonenumber";

    public const string InvalidEmail =
        "{PropertyName} is not a valid email address.";

    public const string MustBePositive =
     "{PropertyName} must be greater than zero.";

    public const string InvalidEnum=
        "{PropertyName} has an invalid value.";

}