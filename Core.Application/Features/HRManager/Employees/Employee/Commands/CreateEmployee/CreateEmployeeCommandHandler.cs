using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, BaseCommandResponse>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEmployeeCommandHandler(IEmployeeRepository repository, IMapper mapper,
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateEmployeeCommandvalidator();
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
            var employee = _mapper.Map<Domain.Entities.Employees.Employee>(request.CreateEmployeeDTO);
            await _repository.CreateAsync(employee,cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = CreateSuccess,
                Id = employee.Id
            };
        }
    }
}
