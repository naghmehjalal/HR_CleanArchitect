using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree;

public class DeleteDegreeCommandHandler(
    IDegreeRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDegreeCommand, Result>
{
    public async Task<Result> Handle(
        DeleteDegreeCommand request, CancellationToken cancellationToken)
    {
        var degree = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (degree is null)
            return Result.Failure(Error.NotFoundById("Degree", request.Id));

        if (await repository.HasEmployeeEducationsAsync(request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("Degree.InUse", "این مدرک تحصیلی برای کارمندان ثبت شده و قابل حذف نیست."));

        await repository.DeleteAsync(degree, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}