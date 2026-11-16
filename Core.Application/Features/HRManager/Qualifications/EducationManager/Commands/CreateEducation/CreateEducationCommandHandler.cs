using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;

public class CreateEducationCommandHandler(
    IEducationRepository repository,
    IEmployeeRepository employeeRepository,
    IDegreeRepository degreeRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateEducationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateEducationCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateEducationDTO;
        dto.Institute = dto.Institute.Trim();
        dto.FieldOfStudy = dto.FieldOfStudy.Trim();

        if (await employeeRepository.GetByIdAsync(dto.EmployeeId, cancellationToken) is null)
            return Result<Guid>.Failure(Error.NotFoundById("Employee", dto.EmployeeId));

        if (await degreeRepository.GetByIdAsync(dto.DegreeId, cancellationToken) is null)
            return Result<Guid>.Failure(Error.NotFoundById("Degree", dto.DegreeId));

        var education = mapper.Map<Education>(dto);

        await repository.CreateAsync(education, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(education.Id);
    }
}