using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition;

public class UpdatePositionCommandHandler(
    IPositionRepository positionRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdatePositionCommand, Result>
{
    public async Task<Result> Handle(
        UpdatePositionCommand request, CancellationToken cancellationToken)
    {
        var position = await positionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (position is null)
            return Result.Failure(Error.NotFoundById("Position", request.Id));

        var dto = request.UpdatePositionDTO;
        var title = dto.Title.Trim();

        if (await positionRepository.TitleExistsAsync(
                position.DepartmentId, title, excludeId: position.Id, ct: cancellationToken))
            return Result.Failure(Error.Conflict(
                "Title", "در این دپارتمان سمتی با همین عنوان وجود دارد."));

        mapper.Map(dto, position);
        position.Title = title;

        await positionRepository.UpdateAsync(position, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}