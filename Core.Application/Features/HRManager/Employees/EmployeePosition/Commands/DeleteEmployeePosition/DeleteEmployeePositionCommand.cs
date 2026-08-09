namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition
{
    public class DeleteEmployeePositionCommand : IRequest<Result>
    {
        public Guid Id { get; set; }
    }
}
