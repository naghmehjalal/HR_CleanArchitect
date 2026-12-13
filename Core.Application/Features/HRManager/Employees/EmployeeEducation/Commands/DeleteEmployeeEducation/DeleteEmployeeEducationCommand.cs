namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.DeleteEmployeeEducation;

public class DeleteEmployeeEducationCommand:IRequest<Result>
{
    public Guid Id { get; set; }
}
