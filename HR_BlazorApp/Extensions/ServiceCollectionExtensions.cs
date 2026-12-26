using HR_BlazorApp.Services.Auth;
using HR_BlazorApp.Services.HR.Employees;
using HR_BlazorApp.Services.HR.Leaves;
using HR_BlazorApp.Services.HR.Organization;
using HR_BlazorApp.Services.HR.Qualifications;

namespace HR_BlazorApp.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddHRApiClients(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var apiBaseUrl = configuration["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException(
                "ApiSettings:BaseUrl is not configured.");

        var baseUri = new Uri(apiBaseUrl);

        // تنظیم پیش‌فرض HttpClient های برنامه
        services.ConfigureHttpClientDefaults(http =>
        {
            http.ConfigureHttpClient(client =>
            {
                client.BaseAddress = baseUri;
            });
        });

        // ثبت API Client ها
        services.AddHttpClient<DegreeApiClient>();
        services.AddHttpClient<EducationApiClient>();
        services.AddHttpClient<DepartmentApiClient>();
        services.AddHttpClient<PositionApiClient>();
        services.AddHttpClient<LeaveTypeApiClient>();
        services.AddHttpClient<LeaveRequestApiClient>();
        services.AddHttpClient<EmployeeApiClient>();
        //--------------------------------------------
        services.AddHttpClient<AuthApiClient>();

        return services;
    }
}