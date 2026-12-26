using HR_BlazorApp.Models.HR.Organization.Department;
using HR_BlazorApp.Models.HR.Organization.Position;
using HR_BlazorApp.Services.Common;
using HR_BlazorApp.Services.Common.Http;
using Microsoft.AspNetCore.Components.Authorization;

namespace HR_BlazorApp.Services.HR.Organization;

public class PositionApiClient(HttpClient http, AuthenticationStateProvider auth)
    : AuthorizedApiClientBase(http, auth)
{
    private const string Endpoint = "api/position";
    public Task<ApiResult<List<PositionListModel>>> GetAllAsync(
       CancellationToken ct = default)
       => SendAuthorizedAsync<List<PositionListModel>>(
           () => Http.GetAsync(Endpoint, ct), ct);

    // دریافت جزئیات یک سمت
    public Task<ApiResult<PositionDetailsModel>> GetByIdAsync(
        Guid id, CancellationToken ct = default)
        => SendAuthorizedAsync<PositionDetailsModel>(
            () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);

    // ایجاد سمت جدید
    public Task<ApiResult<Guid>> CreateAsync(
        CreatePositionModel model, CancellationToken ct = default)
        => SendAuthorizedAsync<Guid>(
            () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);

    // ویرایش سمت
    public Task<ApiResult> UpdateAsync(
        UpdatePositionModel model, CancellationToken ct = default)
        => SendAuthorizedAsync(
            () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);

    // حذف سمت
    public Task<ApiResult> DeleteAsync(
        Guid id, CancellationToken ct = default)
        => SendAuthorizedAsync(
            () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}