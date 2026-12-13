using System.ComponentModel.DataAnnotations;
namespace HR_BlazorApp.Models.HR.Leaves.LeaveRequest;
public class LeaveRequestFormModel : IValidatableObject
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "انتخاب کارمند الزامی است.")]
    public Guid? EmployeeId { get; set; }

    [Required(ErrorMessage = "انتخاب نوع مرخصی الزامی است.")]
    public Guid? LeaveTypeId { get; set; }

    [Required(ErrorMessage = "تاریخ شروع الزامی است.")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "تاریخ پایان الزامی است.")]
    public DateOnly? EndDate { get; set; }

    [StringLength(500, ErrorMessage = "توضیحات نباید بیشتر از 500 کاراکتر باشد.")]
    public string? Description { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد.",
                new[] { nameof(EndDate) });
        }
    }
}