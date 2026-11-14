using Core.Domain.Common;
using Core.Domain.Entities.Employees;
using Core.Domain.Enums;

namespace Core.Domain.Entities.Leaves;

public class LeaveRequest : AuditableEntity
{
    public DateOnly StartDate { get; set; }

    /// <summary>آخرین روز مرخصی (شامل‌شونده).</summary>
    public DateOnly EndDate { get; set; }

    public string? Description { get; set; }
    public LeaveRequestStatus Status { get; set; }
    public Guid LeaveTypeId { get; set; }
    public Guid EmployeeId { get; set; }

    public LeaveType LeaveType { get; set; } = null!;
    public Employee Employee { get; set; } = null!;

    public bool TryApprove()
    {
        if (Status != LeaveRequestStatus.Pending) return false;
        Status = LeaveRequestStatus.Approved;
        return true;
    }

    public bool TryReject()
    {
        if (Status != LeaveRequestStatus.Pending) return false;
        Status = LeaveRequestStatus.Rejected;
        return true;
    }

    public bool TryCancel(DateOnly today)
    {
        var canCancel = Status == LeaveRequestStatus.Pending
            || (Status == LeaveRequestStatus.Approved && StartDate > today);

        if (!canCancel) return false;
        Status = LeaveRequestStatus.Cancelled;
        return true;
    }
}