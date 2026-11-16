using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;

public class UpdateDegreeCommandHandler(
    IDegreeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDegreeCommand, Result>
{
    public async Task<Result> Handle(
        UpdateDegreeCommand request, CancellationToken cancellationToken)
    {
        var degree = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (degree is null)
            return Result.Failure(Error.NotFoundById("Degree", request.Id));

        var dto = request.UpdateDegreeDTO;
        dto.Title = dto.Title.Trim();

        if (await repository.TitleExistsAsync(dto.Title, request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("Title", "مدرک تحصیلی با این عنوان قبلاً ثبت شده است."));

        mapper.Map(dto, degree);

        await repository.UpdateAsync(degree, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}