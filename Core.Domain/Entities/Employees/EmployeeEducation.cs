using Core.Domain.Common;
using Core.Domain.Entities.Qualifications;

namespace Core.Domain.Entities.Employees
{
    public class EmployeeEducation:AuditableEntity
    {
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }

        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public Guid DegreeId { get; set; }
        public Degree Degree { get; set; } = null!;

        public Guid EducationId { get; set; }
        public Education Education { get; set; } = null!;


    }
}
