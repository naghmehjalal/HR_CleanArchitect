using Core.Application.DTOs.Commons;
using Core.Domain.Enums;

namespace Core.Application.DTOs.HR.Employees.EmployeePosition
{
    public class EmployeePositionDetailsDTO : BaseDTO
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public Guid PositionId { get; set; }
        public string PositionTitle { get; set; } = null!;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public Status Status { get; set; }
    }
}
