using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Organization.Department;
// ارسال به API برای ایجاد
public class CreateDepartmentModel
{
    public string Name { get; set; } = string.Empty;
}

