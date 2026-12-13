namespace HR_BlazorApp.Models.HR.Organization.Department;

// ارسال به API برای ویرایش
public class UpdateDepartmentModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}