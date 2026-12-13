using HR_BlazorApp.Models.HR.Leaves.LeaveType;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Leaves;

public class LeaveTypeApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/LeaveType";

    // دریافت فهرست انواع مرخصی
    public Task<ApiResult<List<LeaveTypeModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<LeaveTypeModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);

    // دریافت جزئیات یک نوع مرخصی
    public Task<ApiResult<LeaveTypeModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<LeaveTypeModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد نوع مرخصی جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreateLeaveTypeModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش نوع مرخصی
    public Task<ApiResult> UpdateAsync(
        UpdateLeaveTypeModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف نوع مرخصی
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}