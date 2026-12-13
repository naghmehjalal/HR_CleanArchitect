using Core.Application.Common.Validation;
namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.DeleteEmployeeEducation;

public class DeleteEmployeeEducationCommandValidator:AbstractValidator<DeleteEmployeeEducationCommand>
{
    public DeleteEmployeeEducationCommandValidator() 
        => RuleFor(x => x.Id).RequiredGuid();
}
