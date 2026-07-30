using Core.Application.DTOs.HR.Employees.EmployeePosition;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition
{
    public class CreateEmployeePositionCommand : IRequest<BaseCommandResponse>
    {
        public CreateEmployeePositionDTO CreateEmployeePositionDTO { get; set; } = null!;
    }
}
