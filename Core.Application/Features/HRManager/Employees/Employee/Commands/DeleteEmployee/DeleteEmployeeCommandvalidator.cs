using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandValidator : AbstractValidator<DeleteEmployeeCommand>
    {
        public DeleteEmployeeCommandValidator()
        {
            RuleFor(x => x.Id)
           .RequiredGuid();
        }
    }
}
