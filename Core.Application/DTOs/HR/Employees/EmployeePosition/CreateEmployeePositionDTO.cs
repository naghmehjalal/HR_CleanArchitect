namespace Core.Application.DTOs.HR.Employees.EmployeePosition;
public class CreateEmployeePositionDTO
{
    public Guid EmployeeId { get; set; }
    public Guid PositionId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}