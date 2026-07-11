using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using Core.Domain.Entities.Qualifications;
using MediatR;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation
{
    public class CreateEducationCommandHandler : IRequestHandler<CreateEducationCommand, BaseCommandResponse>
    {
        private readonly IEducationRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEducationCommandHandler(IEducationRepository repository
            , IMapper mapper
            ,IUnitOfWork unitOfWork)
        {
            _repository= repository;
            _mapper= mapper;
            _unitOfWork= unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(CreateEducationCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateEducationCommandValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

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
            var education = _mapper.Map<Education>(request.CreateEducationDTO);
            await _repository.CreateAsync(education, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = CreateSuccess,
                Id = education.Id
            };
        }
    }
}
