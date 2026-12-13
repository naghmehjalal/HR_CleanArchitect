using HR_BlazorApp.Models.HR.Leaves.LeaveRequest;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Leaves;

public class LeaveRequestApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/LeaveRequest";

    // دریافت فهرست درخواست‌های مرخصی
    public Task<ApiResult<List<LeaveRequestListModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<LeaveRequestListModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);

    // دریافت جزئیات یک درخواست مرخصی
    public Task<ApiResult<LeaveRequestDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync<LeaveRequestDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد درخواست مرخصی جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreateLeaveRequestModel model, CancellationToken ct = default)
        => SendAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش درخواست مرخصی
    public Task<ApiResult> UpdateAsync(
        UpdateLeaveRequestModel model, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // تأیید درخواست
    public Task<ApiResult> ApproveAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsync($"{Endpoint}/{id}/approve", null, ct), ct);

    // رد درخواست
    public Task<ApiResult> RejectAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsync($"{Endpoint}/{id}/reject", null, ct), ct);

    // لغو درخواست
    public Task<ApiResult> CancelAsync(
        Guid id, CancellationToken ct = default)
        => SendAsync(
            () => Http.PutAsync($"{Endpoint}/{id}/cancel", null, ct), ct);
}