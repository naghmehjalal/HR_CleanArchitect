using Core.Application.Common.Results;
using Core.Application.DTOs.HR.Organization.Department;
using Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;
using Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;
using Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
using Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById;
using Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers.HR.Organization
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DepartmentController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        // GET: api/<DepartmentController>
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DepartmentListDTO>>> Get()
        {
            var departmentList = await _mediator.Send(new GetDepartmentListQuery());
            if (departmentList == null || !departmentList.Any())
                return NoContent();

            return Ok(departmentList);
        }

        // GET api/<DepartmentController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DepartmentDetailsDTO>> Get(Guid id)
        {
            var department = await _mediator.Send(new GetDepartmentByIdQuery { Id=id});
            if (department == null)
                return NotFound();
            return Ok(department);
        }

        // POST api/<DepartmentController>
        [HttpPost]
        public async Task<ActionResult<Result<Guid>>> Post([FromBody] CreateDepartmentDTO createDepartmentDTO)
        {
            var command = new CreateDepartmentCommand { CreateDepartmentDTO = createDepartmentDTO };
            var response = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = response.Value }, response);
        }

        // PUT api/<DepartmentController>/5
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Result>> Put(Guid id, [FromBody] UpdateDepartmentDTO updateDepartmentDTO)
        {
            var command = new UpdateDepartmentCommand { Id = id, UpdateDepartmentDTO = updateDepartmentDTO };
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        // DELETE api/<DepartmentController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Result>> Delete(Guid id)
        {
            var command = new DeleteDepartmentCommand { Id = id };
            var response = await _mediator.Send(command);

            if (!response.IsSuccess)
                return BadRequest(response);

            return NoContent();
        }
    }
}
