using DotNetBase.Domain.Models.Auth;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(LoginRequest Model) : ICommand<AuthResponse>;
}
