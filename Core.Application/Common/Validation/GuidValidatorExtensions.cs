using FluentValidation;
namespace Core.Application.Common.Validation
{
    public static class GuidValidatorExtensions
    {
        public static IRuleBuilderOptions<T, Guid> RequiredGuid<T>(
  this IRuleBuilder<T, Guid> ruleBuilder)
        {
            return ruleBuilder
                .NotEqual(Guid.Empty)
                .WithMessage(ValidationMessages.Required);
        }
    }
}
