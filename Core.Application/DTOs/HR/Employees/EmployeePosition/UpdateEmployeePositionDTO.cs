namespace Core.Application.DTOs.HR.Employees.EmployeePosition;
public class UpdateEmployeePositionDTO
{
    public Guid PositionId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}