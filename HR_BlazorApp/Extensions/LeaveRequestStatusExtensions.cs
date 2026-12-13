using HR_BlazorApp.Models.Common;

namespace HR_BlazorApp.Extensions;
public static class LeaveRequestStatusExtensions
{
    public static string ToDisplay(this LeaveRequestStatus status) => status switch
    {
        LeaveRequestStatus.Pending => "در انتظار بررسی",
        LeaveRequestStatus.Approved => "تأیید شده",
        LeaveRequestStatus.Rejected => "رد شده",
        LeaveRequestStatus.Cancelled => "لغو شده",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this LeaveRequestStatus status) => status switch
    {
        LeaveRequestStatus.Pending => "bg-warning text-dark",
        LeaveRequestStatus.Approved => "bg-success",
        LeaveRequestStatus.Rejected => "bg-danger",
        LeaveRequestStatus.Cancelled => "bg-secondary",
        _ => "bg-light text-dark"
    };
}