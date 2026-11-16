using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.HR.Qualifications;

public class DegreeController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DegreeListDTO>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetDegreeListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<DegreeDetailsDTO>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetDegreeByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateDegreeDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreateDegreeCommand { CreateDegreeDTO = dto }, ct);

        if (result.IsFailure)
            return HandleResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateDegreeDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdateDegreeCommand { Id = id, UpdateDegreeDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new DeleteDegreeCommand { Id = id }, ct));
}