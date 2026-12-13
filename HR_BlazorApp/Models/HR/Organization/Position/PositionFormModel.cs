using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Organization.Position;

// مدل فرم مودال (مشترک بین ایجاد و ویرایش)
public class PositionFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "عنوان سمت الزامی است.")]
    [StringLength(100, ErrorMessage = "عنوان سمت نباید بیشتر از {1} کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "توضیحات نباید بیشتر از {1} کاراکتر باشد.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "انتخاب دپارتمان الزامی است.")]
    public Guid? DepartmentId { get; set; }
}