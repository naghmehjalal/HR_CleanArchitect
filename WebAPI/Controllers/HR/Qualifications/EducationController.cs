using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationList;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationsByEmployeeId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.HR.Qualifications;

public class EducationController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<EducationListDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetEducationListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<EducationDetailsDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetEducationByIdQuery { Id = id }, ct));

    [HttpGet("by-employee/{employeeId:guid}")]
    [ProducesResponseType<IReadOnlyList<EducationListDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new GetEducationsByEmployeeIdQuery { EmployeeId = employeeId }, ct));

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateEducationDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateEducationCommand { CreateEducationDTO = dto }, ct);

        if (result.IsFailure)
            return HandleResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateEducationDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateEducationCommand { Id = id, UpdateEducationDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new DeleteEducationCommand { Id = id }, ct));
}