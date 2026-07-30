namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommand :IRequest<BaseCommandResponse>
    {
        public Guid Id { get; set; }
    }
}
