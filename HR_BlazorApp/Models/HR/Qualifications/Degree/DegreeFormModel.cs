using System.ComponentModel.DataAnnotations;

public class DegreeFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "عنوان مقطع الزامی است.")]
    [StringLength(100, ErrorMessage = "حداکثر ۱۰۰ کاراکتر.")]
    public string Title { get; set; } = string.Empty;
}