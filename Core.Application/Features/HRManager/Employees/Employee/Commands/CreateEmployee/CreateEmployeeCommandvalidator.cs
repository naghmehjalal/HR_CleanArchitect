using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee
{
    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {
         public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.CreateEmployeeDTO)
                .NotNull().WithMessage(ValidationMessages.Required)
                .DependentRules(() =>
                {
                    RuleFor(x => x.CreateEmployeeDTO.FirstName).RequiredString().NameRules();
                    RuleFor(x => x.CreateEmployeeDTO.LastName).RequiredString().NameRules();
                    RuleFor(x => x.CreateEmployeeDTO.PhoneNumber).PhoneNumberRules();
                    RuleFor(x => x.CreateEmployeeDTO.Address).DescriptionRules();
                    RuleFor(x => x.CreateEmployeeDTO.Email).EmailRules();
                    RuleFor(x => x.CreateEmployeeDTO.Gender).EnumRules();
                });
        }
    }
}
