using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Leaves.LeaveType;

public class LeaveTypeFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "نام نوع مرخصی الزامی است.")]
    [StringLength(100, ErrorMessage = "نام نوع مرخصی نباید بیشتر از 100 کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "توضیحات نباید بیشتر از 500 کاراکتر باشد.")]
    public string? Description { get; set; }
}
