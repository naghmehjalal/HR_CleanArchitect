using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition
{
    public class DeleteEmployeePositionCommandValidator :AbstractValidator<DeleteEmployeePositionCommand>
    {
        public DeleteEmployeePositionCommandValidator()
        {
            RuleFor(x => x.Id).RequiredGuid();
        }
    }
}
