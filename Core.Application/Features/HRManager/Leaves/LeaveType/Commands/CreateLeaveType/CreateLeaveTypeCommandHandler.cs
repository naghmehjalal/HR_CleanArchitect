using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;
public class CreateLeaveTypeCommandHandler : IRequestHandler<CreateLeaveTypeCommand, Result<Guid>>
{
    private readonly ILeaveTypeRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveTypeCommandHandler(ILeaveTypeRepository repository,
        IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateLeaveTypeCommandValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Result<Guid>.Failure(
               Error.Validation("CreateLeaveTypeCommand", validationResult));

            //return new BaseCommandResponse
            //{
            //    Success = false,
            //    Message = CreateFailed,
            //    Errors = validationResult.Errors
            //    .Select(x => x.ErrorMessage)
            //    .ToList()
            //};
        }
        var leave = _mapper.Map<Domain.Entities.Leaves.LeaveType>(request.CreateLeaveTypeDTO);
        await _repository.CreateAsync(leave, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(leave.Id);
        //return new BaseCommandResponse
        //{
        //    Success = true,
        //    Message = CreateSuccess,
        //    Id = leave.Id
        //};
    }
}
