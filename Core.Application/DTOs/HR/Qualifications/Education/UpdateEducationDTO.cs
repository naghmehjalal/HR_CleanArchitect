namespace Core.Application.DTOs.HR.Qualifications.Education;

public class UpdateEducationDTO
{
    public string Institute { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Guid DegreeId { get; set; }
}