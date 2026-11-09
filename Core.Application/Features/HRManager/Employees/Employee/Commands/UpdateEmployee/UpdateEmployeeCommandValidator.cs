using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id).RequiredGuid();
        RuleFor(x => x.UpdateEmployeeDTO)
            .NotNull().WithMessage(ValidationMessages.Required)
            .DependentRules(() =>
            {
                RuleFor(x => x.UpdateEmployeeDTO.FirstName).RequiredString().NameRules();
                RuleFor(x => x.UpdateEmployeeDTO.LastName).RequiredString().NameRules();
                RuleFor(x => x.UpdateEmployeeDTO.PhoneNumber).PhoneNumberRules();
                RuleFor(x => x.UpdateEmployeeDTO.Email).EmailRules();
                RuleFor(x => x.UpdateEmployeeDTO.Gender).EnumRules();
                RuleFor(x => x.UpdateEmployeeDTO.RowVersion)
                    .NotEmpty().WithMessage("نسخه‌ی رکورد الزامی است.");
            });
    }
}