using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Organization.Position;
using Core.Application.Features.HRManager.Organization.Position.Commands.CreatePosition;
using Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition;
using Core.Application.Features.HRManager.Organization.Position.Commands.UpdatePosition;
using Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;
using Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Organization
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PositionController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        // GET: api/<PositionController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PositionListDTO>>> Get()
        {
            var positionList = await _mediator.Send(new GetPositionListQuery());
            if (positionList == null || !positionList.Any())
                return NoContent();

            return Ok(positionList);
        }
        // GET api/<PositionController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PositionListDTO>> Get(Guid id)
        {
            var position = await _mediator.Send(new GetPositionByIdQuery { Id = id });
            if (position == null)
                return NotFound();

            return Ok(position);
        }

        // POST api/<PositionController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreatePositionDTO createPositionDTO)
        {
            var command = new CreatePositionCommand { CreatePositionDTO = createPositionDTO };
            var response = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<PositionController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result<Guid>>> Put(Guid id, [FromBody] UpdatePositionDTO updatePositionDTO)
        {
            var command = new UpdatePositionCommand { Id = id, UpdatePositionDTO = updatePositionDTO };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<PositionController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result<Guid>>> Delete(Guid id)
        {
            var command = new DeletePositionCommand { Id = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }
    }
}
