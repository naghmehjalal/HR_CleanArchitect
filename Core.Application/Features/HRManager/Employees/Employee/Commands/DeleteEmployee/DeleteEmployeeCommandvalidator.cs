using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandvalidator : AbstractValidator<DeleteEmployeeCommand>
    {
        public DeleteEmployeeCommandvalidator()
        {
            RuleFor(x => x.Id)
           .RequiredGuid();
        }
    }
}
