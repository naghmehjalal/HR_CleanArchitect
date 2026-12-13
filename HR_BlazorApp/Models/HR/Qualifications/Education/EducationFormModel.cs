using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Qualifications.Education;

public class EducationFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "نام مؤسسه آموزشی الزامی است.")]
    [StringLength(200, ErrorMessage = "نام مؤسسه نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Institute { get; set; } = null!;

    [Required(ErrorMessage = "رشته تحصیلی الزامی است.")]
    [StringLength(150, ErrorMessage = "رشته تحصیلی نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.")]
    public string FieldOfStudy { get; set; } = null!;
  
}
