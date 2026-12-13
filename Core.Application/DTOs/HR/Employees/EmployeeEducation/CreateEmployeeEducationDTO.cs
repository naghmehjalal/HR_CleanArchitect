namespace Core.Application.DTOs.HR.Employees.EmployeeEducation
{
    public class CreateEmployeeEducationDTO
    {
        public Guid EmployeeId { get; set; }
        public Guid DegreeId { get; set; }
        public Guid EducationId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}
