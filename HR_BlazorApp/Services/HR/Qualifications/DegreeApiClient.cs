using System.Net.Http.Json;
using HR_BlazorApp.Models.HR.Qualifications.Degree;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Qualifications;

public class DegreeApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/Degree";

    // دریافت فهرست مدارک تحصیلی
    public Task<ApiResult<List<DegreeListModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<DegreeListModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);

    // دریافت جزئیات یک مدرک
    public Task<ApiResult<DegreeDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<DegreeDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد مدرک جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreateDegreeModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش مدرک
    public Task<ApiResult> UpdateAsync(
        UpdateDegreeModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف مدرک
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}