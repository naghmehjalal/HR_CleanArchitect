using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation
{
    public class CreateEducationCommandHandler : IRequestHandler<CreateEducationCommand, Result<Guid>>
    {
        private readonly IEducationRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEducationCommandHandler(IEducationRepository repository
            , IMapper mapper
            , IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateEducationCommand request, CancellationToken cancellationToken)
        {
        //    var validator = new CreateEducationCommandValidator();
        //    var validationResult = await validator.ValidateAsync(request, cancellationToken);

        //    if (!validationResult.IsValid)
        //    {
        //        return Result<Guid>.Failure(
        //Error.Validation("CreatePositionCommand", validationResult));
            //}
            var education = _mapper.Map<Education>(request.CreateEducationDTO);
            await _repository.CreateAsync(education, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);

            return Result<Guid>.Success(education.Id);
        }
    }
}
