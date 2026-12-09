using DotNetBase.Domain.Models.Auth;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Logout
{
    public record LogoutCommand(RefreshTokenRequest Model) : ICommand;
}
