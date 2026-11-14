using Core.Application.DTOs.HR.Organization.Position;
using Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;
using Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition;
using Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition;
using Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;
using Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionList;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers.HR.Organization;

[Route("api/[controller]")]
public class PositionController : ApiControllerBase
{
    public PositionController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PositionListDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetPositionListQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PositionDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new GetPositionByIdQuery { Id = id }, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePositionDTO dto, CancellationToken ct)
    {
        var result = await Mediator.Send(
            new CreatePositionCommand { CreatePositionDTO = dto }, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value })
            : result.ToProblem();

    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdatePositionDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new UpdatePositionCommand { Id = id, UpdatePositionDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeletePositionCommand { Id = id }, ct));
}