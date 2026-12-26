// WebAPI/Controllers/Authentication/UserController.cs
using Core.Application.DTOs.Identity.User;
using Core.Application.Features.Identity.Users.Commands.CreateUser;
using Core.Application.Features.Identity.Users.Commands.DeleteUser;
using Core.Application.Features.Identity.Users.Commands.UpdateUser;
using Core.Application.Features.Identity.Users.Queries.GetUserList;
using Infrastructure.Identity.Constant;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;

[Route("api/Authentication/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class UserController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyActive, CancellationToken ct)
        => Ok(await Mediator.Send(new GetUserListQuery { OnlyActive = onlyActive }, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new CreateUserCommand { CreateUserDTO = dto }, ct));

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateUserDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new UpdateUserCommand { UpdateUserDTO = dto }, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => HandleResult(await Mediator.Send(new DeleteUserCommand { Id = id }, ct));
}