using Core.Application.DTOs.Identity.Authentication;
using Core.Application.Features.Identity.Authentication.Commands.ChangePassword;
using Core.Application.Features.Identity.Authentication.Commands.ConfirmEmail;
using Core.Application.Features.Identity.Authentication.Commands.Login;
using Core.Application.Features.Identity.Authentication.Commands.Logout;
using Core.Application.Features.Identity.Authentication.Commands.RefreshToken;
using Core.Application.Features.Identity.Authentication.Commands.ResendConfirmationEmail;
using Core.Application.Features.Identity.Authentication.Commands.Register;
// + using مربوط به Commandها
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers.Authentication;

[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new RegisterCommand { RegisterDTO = dto }, ct));

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new ConfirmEmailCommand { ConfirmEmailDTO = dto }, ct));

    [HttpPost("resend-confirmation")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendConfirmation(
        [FromBody] ResendConfirmationEmailDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new ResendConfirmationEmailCommand { ResendConfirmationEmailDTO = dto }, ct));

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(new LoginCommand { LoginDTO = dto }, ct));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new RefreshTokenCommand { RefreshTokenRequestDTO = dto }, ct));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new LogoutCommand { RefreshTokenRequestDTO = dto }, ct));
}

[Route("api/auth")]
[Authorize]
public class AccountController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordDTO dto, CancellationToken ct)
        => HandleResult(await Mediator.Send(
            new ChangePasswordCommand { ChangePasswordDTO = dto }, ct));
}