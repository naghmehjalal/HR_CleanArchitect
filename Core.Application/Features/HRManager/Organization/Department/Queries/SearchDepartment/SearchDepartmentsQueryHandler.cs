using Core.Application.DTOs.HR.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Queries.SearchDepartment;

public class SearchDepartmentsQueryHandler(IDepartmentRepository repository, IMapper mapper)
    : IRequestHandler<SearchDepartmentsQuery, IReadOnlyList<DepartmentListDTO>>
{
    private const int MaxResults = 20;
    private const int MinTermLength = 2;

    public async Task<IReadOnlyList<DepartmentListDTO>> Handle(
        SearchDepartmentsQuery request,
        CancellationToken cancellationToken)
    {
        var term = Normalize(request.Term);

        if (term.Length < MinTermLength)
            return Array.Empty<DepartmentListDTO>();

        var departments = await repository.SearchAsync(term, MaxResults, cancellationToken);

        return mapper.Map<IReadOnlyList<DepartmentListDTO>>(departments);
    }

    private static string Normalize(string? term) =>
        (term ?? string.Empty)
            .Trim()
            .Replace('ي', 'ی')
            .Replace('ك', 'ک');
}