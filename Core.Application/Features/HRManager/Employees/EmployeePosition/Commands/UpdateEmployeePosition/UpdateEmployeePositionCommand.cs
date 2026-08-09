using Core.Application.DTOs.HR.Employees.EmployeePosition;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;
public class UpdateEmployeePositionCommand :IRequest<Result>
{
    public Guid Id { get; set; }
    public UpdateEmployeePositionDTO UpdateEmployeePositionDTO { get; set; } = null!;
}
