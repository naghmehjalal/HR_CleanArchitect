using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;

public class CreateDegreeCommandHandler(
    IDegreeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDegreeCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateDegreeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateDegreeDTO;
        dto.Title = dto.Title.Trim();

        if (await repository.TitleExistsAsync(dto.Title, ct: cancellationToken))
            return Result<Guid>.Failure(
                Error.Conflict("Title", "مدرک تحصیلی با این عنوان قبلاً ثبت شده است."));

        var degree = mapper.Map<Degree>(dto);

        await repository.CreateAsync(degree, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(degree.Id);
    }
}