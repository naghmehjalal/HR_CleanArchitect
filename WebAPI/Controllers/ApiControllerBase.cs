using Core.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;
namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase(IMediator mediator) : ControllerBase
{
    protected IMediator Mediator => mediator;
    protected IActionResult HandleResult(Result result)
        => result.IsSuccess ? NoContent() : result.ToProblem();
    protected IActionResult HandleResult<T>(Result<T> result)
        => result.IsSuccess ? Ok(result.Value) : result.ToProblem();
}