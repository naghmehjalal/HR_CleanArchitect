using Core.Application.DTOs.Commons;

namespace Core.Application.DTOs.HR.Leaves.LeaveType;

public class LeaveTypeListDTO:BaseDTO
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
