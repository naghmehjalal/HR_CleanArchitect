using HR_BlazorApp.Models.Common;

namespace HR_BlazorApp.Models.HR.Leaves.LeaveRequest;
public class LeaveRequestDetailsModel
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;
    public Guid LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Description { get; set; }
    public LeaveRequestStatus Status { get; set; }
}