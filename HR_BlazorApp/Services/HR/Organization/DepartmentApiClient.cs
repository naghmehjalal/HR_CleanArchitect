using HR_BlazorApp.Models.HR.Organization.Department;
using HR_BlazorApp.Services.Common;
using static System.Net.WebRequestMethods;

namespace HR_BlazorApp.Services.HR.Organization;

public class DepartmentApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/Department";

    // دریافت فهرست دپارتمان‌ها
    public Task<ApiResult<List<DepartmentListModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<DepartmentListModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);
    //جستجوی دپارتمان‌ها
    public Task<ApiResult<List<DepartmentListModel>>> SearchAsync(
        string term, CancellationToken ct = default)
    {
        var url = Endpoint+ $"/search?term={Uri.EscapeDataString(term)}";
        return SendAsync<List<DepartmentListModel>>(
            () => Http.GetAsync(url, ct), ct);
    }

    // دریافت جزئیات یک دپارتمان
    public Task<ApiResult<DepartmentDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<DepartmentDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد دپارتمان جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreateDepartmentModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش دپارتمان
    public Task<ApiResult> UpdateAsync(
        UpdateDepartmentModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف دپارتمان
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}