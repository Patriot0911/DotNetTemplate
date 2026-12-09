using DotNetBase.Domain.Models.Auth;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.RefreshToken
{
    public record RefreshTokenCommand(RefreshTokenRequest Model) : ICommand<AuthResponse>;
}
