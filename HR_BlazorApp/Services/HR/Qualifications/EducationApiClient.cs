using HR_BlazorApp.Models.HR.Qualifications.Education;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.HR.Qualifications;

public class EducationApiClient(HttpClient httpClient) : ApiClientBase(httpClient)
{
    private const string Endpoint = "api/Education";

    public Task<ApiResult<List<EducationListModel>>> GetAllAsync(
        CancellationToken ct = default)
        => SendAsync<List<EducationListModel>>(
            () => Http.GetAsync(Endpoint, ct), ct);
    //------------------------------
    public Task<ApiResult<EducationDetailsModel>> GetByIdAsync(
      Guid id, CancellationToken ct = default)
      => SendAsync<EducationDetailsModel>(
          () => Http.GetAsync($"{Endpoint}/{id}", ct), ct);
    //---------------------------------------
    public Task<ApiResult<Guid>> CreateAsync(
       CreateEducationModel model, CancellationToken ct = default)
       => SendAsync<Guid>(
           () => Http.PostAsJsonAsync(Endpoint, model, ct), ct);
    //--------------------------------------------
    public Task<ApiResult> UpdateAsync(
      UpdateEducationModel model, CancellationToken ct = default)
      => SendAsync(
          () => Http.PutAsJsonAsync($"{Endpoint}/{model.Id}", model, ct), ct);
    //----------------
    public Task<ApiResult> DeleteAsync(
       Guid id, CancellationToken ct = default)
       => SendAsync(
           () => Http.DeleteAsync($"{Endpoint}/{id}", ct), ct);
}
