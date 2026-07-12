using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Qualifications.Degree;

public class UpdateDegreeDTO : BaseDTO
{
    public string Title { get; set; } = null!;
}
