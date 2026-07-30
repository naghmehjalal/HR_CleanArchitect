using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.CreateEmployeePosition;

public class CreateEmployeePositionCommandHandler : IRequestHandler<CreateEmployeePositionCommand, BaseCommandResponse>
{
    private readonly IEmployeePositionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeePositionCommandHandler(IEmployeePositionRepository repository, IMapper mapper,
    IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseCommandResponse> Handle(CreateEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateEmployeePositionCommandValidator();
        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = CreateFailed,
                Errors = validationResult.Errors
                .Select(x => x.ErrorMessage)
                .ToList()
            };
        }
        var employeePosition = _mapper.Map<Domain.Entities.Employees.EmployeePosition>(request.CreateEmployeePositionDTO);
        await _repository.CreateAsync(employeePosition, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = CreateSuccess,
            Id = employeePosition.Id
        };
    }
}
