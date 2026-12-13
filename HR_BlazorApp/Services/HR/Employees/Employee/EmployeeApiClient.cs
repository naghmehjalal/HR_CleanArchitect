using HR_BlazorApp.Models.HR.Employees.Employee;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Employees;

public class EmployeeApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/Employee";

    // دریافت فهرست کارمندان
    public Task<ApiResult<List<EmployeeListModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<EmployeeListModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);

    // جستجوی کارمندان
    public Task<ApiResult<List<EmployeeListModel>>> SearchAsync(
        string term, CancellationToken ct = default)
    {
        var url = $"{Endpoint}/search?term={Uri.EscapeDataString(term)}";
        return SendAsync<List<EmployeeListModel>>(
            () => Http.GetAsync(url, ct), ct);
    }

    // دریافت جزئیات یک کارمند
    public Task<ApiResult<EmployeeDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<EmployeeDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد کارمند جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreateEmployeeModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش کارمند
    public Task<ApiResult> UpdateAsync(
        UpdateEmployeeModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف کارمند
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}