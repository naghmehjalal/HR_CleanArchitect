using Core.Application.DTOs.HR.Employees.EmployeePosition;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;
public class GetEmployeePositionByIdQuery :IRequest<EmployeePositionDetailsDTO>
{
    public Guid Id { get; set; }
}
