using Core.Application.DTOs.Commons;
using Core.Domain.Enums;

namespace Core.Application.DTOs.HR.Leaves.LeaveRequest;

public class UpdateLeaveRequestDTO : BaseDTO
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Description { get; set; }
    public LeaveRequestStatus Status { get; set; }
    public Guid LeaveTypeId { get; set; }
    public Guid EmployeeId { get; set; }
}
