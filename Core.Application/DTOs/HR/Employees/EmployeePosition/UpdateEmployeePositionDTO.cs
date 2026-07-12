using Core.Application.DTOs.Commons;
using Core.Domain.Enums;

namespace Core.Application.DTOs.HR.Employees.EmployeePosition
{
    public class UpdateEmployeePositionDTO :BaseDTO
    {
        public Guid EmployeeId { get; set; }
        public Guid PositionId { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public Status Status { get; set; }
    }
}
