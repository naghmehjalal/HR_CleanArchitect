using Core.Application.Common.Validation;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee
{
    public class CreateEmployeeCommandvalidator : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandvalidator()
        {
            RuleFor(x => x.CreateEmployeeDTO).NotNull().WithMessage(ValidationMessages.Required);
            RuleFor(x => x.CreateEmployeeDTO.FirstName).NotEmpty().NameRules();
            RuleFor(x => x.CreateEmployeeDTO.LastName).NotEmpty().NameRules();
            RuleFor(x => x.CreateEmployeeDTO.PhoneNumber).PhoneNumberRules();
            RuleFor(x => x.CreateEmployeeDTO.Address).DescriptionRules();
            RuleFor(x => x.CreateEmployeeDTO.Email).EmailRules();
        }
    }
}
