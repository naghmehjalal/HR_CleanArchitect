using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Qualifications.Education;

public class EducationDetailsDTO : BaseDTO
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;

    public Guid DegreeId { get; set; }
    public string DegreeTitle { get; set; } = null!;
}