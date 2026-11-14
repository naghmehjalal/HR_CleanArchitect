using Core.Domain.Enums;
namespace Core.Application.DTOs.HR.Leaves.LeaveRequest;
public class CreateLeaveRequestDTO
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Description { get; set; }
    public Guid LeaveTypeId { get; set; }
    public Guid EmployeeId { get; set; }
}
