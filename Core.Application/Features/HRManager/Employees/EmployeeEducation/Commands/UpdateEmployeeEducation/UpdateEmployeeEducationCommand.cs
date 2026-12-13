using Core.Application.DTOs.HR.Employees.EmployeeEducation;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.UpdateEmployeeEducation;
public class UpdateEmployeeEducationCommand:IRequest<Result>
{
    public Guid Id { get; set; }
    public UpdateEmployeeEducationDTO UpdateEmployeeEducationDTO { get; set; } = null!;
}
