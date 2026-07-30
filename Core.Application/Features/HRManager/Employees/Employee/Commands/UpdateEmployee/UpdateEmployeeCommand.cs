using Core.Application.DTOs.HR.Employees.Employee;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommand : IRequest<BaseCommandResponse>
    {
        public UpdateEmployeeDTO UpdateEmployeeDTO { get; set; } = null!;
    }
}
