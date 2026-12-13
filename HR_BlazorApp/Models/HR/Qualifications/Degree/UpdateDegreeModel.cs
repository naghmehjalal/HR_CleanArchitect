using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Qualifications.Degree;

public class UpdateDegreeModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "عنوان مقطع الزامی است.")]
    [StringLength(100, ErrorMessage = "حداکثر ۱۰۰ کاراکتر.")]
    public string Title { get; set; } = string.Empty;
}