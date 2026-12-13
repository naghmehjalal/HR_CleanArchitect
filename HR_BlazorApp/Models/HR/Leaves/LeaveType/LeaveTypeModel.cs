namespace HR_BlazorApp.Models.HR.Leaves.LeaveType
{
    public class LeaveTypeModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
