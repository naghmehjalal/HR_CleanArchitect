namespace HR_BlazorApp.Models.HR.Leaves.LeaveType;

public class UpdateLeaveTypeModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}