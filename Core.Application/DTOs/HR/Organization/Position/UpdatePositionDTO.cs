using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Organization.Position;

public class UpdatePositionDTO: BaseDTO
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public Guid DepartmentId { get; set; }
   // public string DepartmentName { get; set; } = null!;
}
