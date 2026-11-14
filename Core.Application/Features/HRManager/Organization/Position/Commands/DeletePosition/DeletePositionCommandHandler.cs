using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition;

public class DeletePositionCommandHandler(
    IPositionRepository positionRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeletePositionCommand, Result>
{
    public async Task<Result> Handle(
        DeletePositionCommand request, CancellationToken cancellationToken)
    {
        var position = await positionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (position is null)
            return Result.Failure(Error.NotFoundById("Position", request.Id));

        if (await positionRepository.HasEmployeesAsync(request.Id, cancellationToken))
            return Result.Failure(Error.Conflict(
                "Position", "این سمت به کارمند اختصاص داده شده و قابل حذف نیست."));

        await positionRepository.DeleteAsync(position, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}