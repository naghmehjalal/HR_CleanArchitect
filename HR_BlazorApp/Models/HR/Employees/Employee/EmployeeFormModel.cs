using HR_BlazorApp.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace HR_BlazorApp.Models.HR.Employees.Employee;

public class EmployeeFormModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "نام الزامی است.")]
    [StringLength(100, ErrorMessage = "نام نباید بیشتر از 100 کاراکتر باشد.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
    [StringLength(100, ErrorMessage = "نام خانوادگی نباید بیشتر از 100 کاراکتر باشد.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "جنسیت الزامی است.")]
    public Gender? Gender { get; set; }

    [StringLength(20, ErrorMessage = "شماره تلفن نباید بیشتر از 20 کاراکتر باشد.")]
    [Phone(ErrorMessage = "شماره تلفن معتبر نیست.")]
    public string? PhoneNumber { get; set; }

    [StringLength(200, ErrorMessage = "ایمیل نباید بیشتر از 200 کاراکتر باشد.")]
    [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
    public string? Email { get; set; }

    [StringLength(500, ErrorMessage = "آدرس نباید بیشتر از 500 کاراکتر باشد.")]
    public string? Address { get; set; }

    /// <summary>برای کنترل همزمانی در ویرایش؛ در ایجاد خالی است.</summary>
    public byte[] RowVersion { get; set; } = [];
}