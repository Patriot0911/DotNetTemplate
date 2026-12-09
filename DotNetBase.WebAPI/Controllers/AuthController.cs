using DotNetBase.Application.Features.Auth.Commands.Login;
using DotNetBase.Application.Features.Auth.Commands.Logout;
using DotNetBase.Application.Features.Auth.Commands.LogoutAll;
using DotNetBase.Application.Features.Auth.Commands.RefreshToken;
using DotNetBase.Application.Features.Auth.Commands.Register;
using DotNetBase.Application.Features.Auth.Queries.GetCurrentUser;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.WebAPI.Attributes;
using DotNetBase.WebAPI.Configurations;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DotNetBase.WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(ISender sender) : ControllerBase
    {
        [HttpPost("register")]
        [EnableRateLimiting(RateLimitPolicies.Register)]
        public ValueTask<AuthResponse> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
            => sender.Send(new RegisterCommand(request), cancellationToken);

        [HttpPost("login")]
        [EnableRateLimiting(RateLimitPolicies.Login)]
        public ValueTask<AuthResponse> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
            => sender.Send(new LoginCommand(request), cancellationToken);

        [HttpPost("refresh")]
        public ValueTask<AuthResponse> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
            => sender.Send(new RefreshTokenCommand(request), cancellationToken);

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            await sender.Send(new LogoutCommand(request), cancellationToken);
            return NoContent();
        }

        [HttpPost("logout-all")]
        [SysAuthorize]
        public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
        {
            await sender.Send(new LogoutAllCommand(), cancellationToken);
            return NoContent();
        }

        [HttpGet("me")]
        [SysAuthorize]
        public ValueTask<UserResponse> Me(CancellationToken cancellationToken)
            => sender.Send(new GetCurrentUserQuery(), cancellationToken);
    }
}
