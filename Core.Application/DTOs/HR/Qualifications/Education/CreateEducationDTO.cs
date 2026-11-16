namespace Core.Application.DTOs.HR.Qualifications.Education;

public class CreateEducationDTO
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Guid EmployeeId { get; set; }   // موقتی تا Identity
    public Guid DegreeId { get; set; }
}