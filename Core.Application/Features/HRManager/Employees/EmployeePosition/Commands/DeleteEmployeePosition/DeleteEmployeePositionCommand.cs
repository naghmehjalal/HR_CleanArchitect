namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition
{
    public class DeleteEmployeePositionCommand : IRequest<BaseCommandResponse>
    {
        public Guid Id { get; set; }
    }
}
