namespace HR_BlazorApp.Models.HR.Leaves.LeaveRequest;

public class CreateLeaveRequestModel
{
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Description { get; set; }
}