using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Qualifications.Education;

public class EducationDetailsDTO : BaseDTO
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

}