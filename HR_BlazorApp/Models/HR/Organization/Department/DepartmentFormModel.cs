using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Organization.Department;

// مدل فرم مودال (مشترک بین ایجاد و ویرایش)
public class DepartmentFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "عنوان دپارتمان الزامی است.")]
    [StringLength(100, ErrorMessage = "عنوان دپارتمان نباید بیشتر از {1} کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;
}