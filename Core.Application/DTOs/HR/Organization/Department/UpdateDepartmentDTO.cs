using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Organization.Department;

public class UpdateDepartmentDTO:BaseDTO
{
    public string Name { get; set; } = null!;
}
