using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Qualifications.Education;

public class EducationDetailsDTO:BaseDTO
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }

    public Guid EmployeeId { get; set; }
    public Guid DegreeId { get; set; }
}

