using HR_BlazorApp.Models.HR.Organization.Department;
using HR_BlazorApp.Models.HR.Organization.Position;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Organization;

public class PositionApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/position";
    public Task<ApiResult<List<PositionListModel>>> GetAllAsync(
       CancellationToken ct = default)
       => SendAsync<List<PositionListModel>>(
           () => Http.GetAsync(Endpoint, ct), ct);

    // دریافت جزئیات یک سمت
    public Task<ApiResult<PositionDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<PositionDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد سمت جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreatePositionModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش سمت
    public Task<ApiResult> UpdateAsync(
        UpdatePositionModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف سمت
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}