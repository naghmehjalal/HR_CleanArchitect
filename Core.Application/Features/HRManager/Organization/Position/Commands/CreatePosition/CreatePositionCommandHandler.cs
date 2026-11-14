using Core.Application.Contracts;
using PositionEntity = Core.Domain.Entities.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;

public class CreatePositionCommandHandler(
    IPositionRepository positionRepository,
    IDepartmentRepository departmentRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CreatePositionCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreatePositionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreatePositionDTO;
        var title = dto.Title.Trim();

        if (!await departmentRepository.ExistAsync(dto.DepartmentId, cancellationToken))
            return Error.NotFoundById("Department", dto.DepartmentId);

        if (await positionRepository.TitleExistsAsync(
                dto.DepartmentId, title, ct: cancellationToken))
            return Error.Conflict("Title", "در این دپارتمان سمتی با همین عنوان وجود دارد.");

        var position = mapper.Map<PositionEntity>(dto);
        position.Title = title;

        await positionRepository.CreateAsync(position, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(position.Id);
    }
}