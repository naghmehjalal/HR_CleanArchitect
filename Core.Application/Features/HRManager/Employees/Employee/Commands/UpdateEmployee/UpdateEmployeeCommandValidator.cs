using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator()
        {
            RuleFor(x => x.UpdateEmployeeDTO).NotNull().WithMessage(ValidationMessages.Required);
            RuleFor(x => x.UpdateEmployeeDTO.Id).NotEmpty().RequiredGuid();
            RuleFor(x => x.UpdateEmployeeDTO.FirstName).NotEmpty().NameRules();
            RuleFor(x => x.UpdateEmployeeDTO.LastName).NotEmpty().NameRules();
            RuleFor(x => x.UpdateEmployeeDTO.PhoneNumber).PhoneNumberRules();
            RuleFor(x => x.UpdateEmployeeDTO.Address).DescriptionRules();
            RuleFor(x => x.UpdateEmployeeDTO.Email).EmailRules();
        }
    }
}
