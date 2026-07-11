using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Leaves.LeaveType;
public class LeaveTypeDetailsDTO : BaseDTO
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
