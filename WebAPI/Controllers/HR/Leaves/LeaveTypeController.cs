using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Leaves.LeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.CreateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeById;
using Core.Application.Features.HRManager.Leaves.LeaveType.Queries.GetLeaveTypeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Leaves
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LeaveTypeController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        // GET: api/<LeaveTypeController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<LeaveTypeListDTO>>> Get()
        {
            var leaveTypeList = await _mediator.Send(new GetLeaveTypeListQuery());
            if (leaveTypeList == null || !leaveTypeList.Any())
                return NoContent();

            return Ok(leaveTypeList);
        }

        // GET api/<LeaveTypeController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<LeaveTypeDetailsDTO>> Get(Guid id)
        {
            var leaveType = await _mediator.Send(new GetLeaveTypeByIdQuery { Id = id });
            if (leaveType == null)
                return NotFound();
            return Ok(leaveType);
        }

        // POST api/<LeaveTypeController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateLeaveTypeDTO createLeaveTypeDTO)
        {
            var command = new CreateLeaveTypeCommand { CreateLeaveTypeDTO = createLeaveTypeDTO };
            var response = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<LeaveTypeController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateLeaveTypeDTO updateLeaveTypeDTO)
        {
            var command = new UpdateLeaveTypeCommand { Id = id, UpdateLeaveTypeDTO = updateLeaveTypeDTO };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<LeaveTypeController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteLeaveTypeCommand { Id = id };
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();
        }
    }
}
