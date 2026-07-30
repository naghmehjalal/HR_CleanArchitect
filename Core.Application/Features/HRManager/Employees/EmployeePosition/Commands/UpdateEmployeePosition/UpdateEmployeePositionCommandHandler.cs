using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.UpdateEmployeePosition;

public class UpdateEmployeePositionCommandHandler : IRequestHandler<UpdateEmployeePositionCommand, BaseCommandResponse>
{
    private readonly IEmployeePositionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeePositionCommandHandler(IEmployeePositionRepository repository, IMapper mapper,
    IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseCommandResponse> Handle(UpdateEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateEmployeePositionCommandValidator();
        var validatorResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = UpdateFailed,
                Errors = validatorResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
            };
        }

        var existingEmployeePosition = await _repository.GetByIdAsync(request.UpdateEmployeePositionDTO.Id);
        if (existingEmployeePosition == null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = NotFound
            };
        }

        _mapper.Map(request.UpdateEmployeePositionDTO, existingEmployeePosition);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = UpdateSuccess,
            Id = existingEmployeePosition.Id
        };
    }
}
