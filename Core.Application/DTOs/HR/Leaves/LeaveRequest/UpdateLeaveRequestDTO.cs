namespace Core.Application.DTOs.HR.Leaves.LeaveRequest;
public class UpdateLeaveRequestDTO
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Description { get; set; }
    public Guid LeaveTypeId { get; set; }
}