using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById;
using Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Qualifications
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EducationController(IMediator mediator)
        {
            this._mediator = mediator;
        }
        // GET: api/<EducationController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<EducationListDTO>>> Get()
        {
            var educationList = await _mediator.Send(new GetEducationListQuery());
            if (educationList == null || !educationList.Any())
                  return NoContent();

            return Ok(educationList);
        }

        // GET api/<EducationController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EducationDetailsDTO>> Get(Guid id)
        {
            var education = await _mediator.Send(new GetEducationByIdQuery { Id = id });
            if (education == null)
                return NotFound();

            return Ok(education);
        }

        // POST api/<EducationController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateEducationDTO educationDTO)
        {
            var command = new CreateEducationCommand { CreateEducationDTO = educationDTO };
            var response = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<EducationController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateEducationDTO updateEducationDTO)
        {
            var command = new UpdateEducationCommand {Id=id,UpdateEducationDTO = updateEducationDTO };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<EducationController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteEducationCommand { Id = id };
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();

        }
    }
}
