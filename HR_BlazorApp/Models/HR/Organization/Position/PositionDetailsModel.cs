namespace HR_BlazorApp.Models.HR.Organization.Position;

public class PositionDetailsModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? DepartmentId { get; set; }
}
