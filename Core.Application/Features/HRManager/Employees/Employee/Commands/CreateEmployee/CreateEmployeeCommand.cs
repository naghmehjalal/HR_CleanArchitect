using Core.Application.DTOs.HR.Employees.Employee;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee;
public class CreateEmployeeCommand: IRequest<BaseCommandResponse>
{
    public CreateEmployeeDTO CreateEmployeeDTO { get; set; } = null!;
}
