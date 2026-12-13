namespace Core.Application.DTOs.HR.Employees.EmployeeEducation;

public class UpdateEmployeeEducationDTO
{
    // Update (EmployeeId is not editable)
    public Guid DegreeId { get; set; }
    public Guid EducationId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
