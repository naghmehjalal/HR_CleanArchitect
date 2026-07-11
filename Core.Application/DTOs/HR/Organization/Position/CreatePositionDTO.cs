namespace Core.Application.DTOs.HR.Organization.Position;

public class CreatePositionDTO
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public Guid DepartmentId { get; set; }
}
