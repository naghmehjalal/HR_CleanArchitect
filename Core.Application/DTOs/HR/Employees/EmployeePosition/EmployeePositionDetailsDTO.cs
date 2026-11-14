using Core.Application.DTOs.Commons;
using Core.Domain.Enums;
namespace Core.Application.DTOs.HR.Employees.EmployeePosition;
public class EmployeePositionDetailsDTO : BaseDTO
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;
    public Guid PositionId { get; set; }
    public string PositionTitle { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public EmployeePositionStatus Status { get; set; }
}
