namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommand :IRequest<Result>
    {
        public Guid Id { get; set; }
    }
}
