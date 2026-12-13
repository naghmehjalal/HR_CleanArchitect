using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Organization.Position;

public class CreatePositionModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? DepartmentId { get; set; }
}
