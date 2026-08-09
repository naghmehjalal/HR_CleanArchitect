using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Qualifications.Degree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails;
using Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Qualifications
{
    [Route("api/[controller]")]
    [ApiController]
    public class DegreeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DegreeController(IMediator mediator)
        {
         this._mediator = mediator;   
        }

        // GET: api/<DegreeController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DegreeListDTO>>> Get()
        {
            var degreeList=await _mediator.Send(new GetDegreeListQuery());
            if (degreeList == null || !degreeList.Any())
                return NoContent();

            return Ok(degreeList);
        }

        // GET api/<DegreeController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DegreeDetailsDTO>>  Get(Guid id)
        {
           var degree = await _mediator.Send(new GetDegreeByIdQuery{Id = id });
            if (degree == null)
                return NotFound();

            return Ok(degree);
        }

        // POST api/<DegreeController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateDegreeDTO degree)
        {
            var command= new CreateDegreeCommand { CreateDegreeDTO  = degree };
            var response =await _mediator.Send(command);

            return CreatedAtAction(nameof(Get),new { id = response.Value },response);
           // return Ok(response);

        }

        // PUT api/<DegreeController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateDegreeDTO degree)
        {
            var command = new UpdateDegreeCommand {Id=id ,UpdateDegreeDTO = degree };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<DegreeController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteDegreeCommand { Id = id };
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();

        }
    }
}
