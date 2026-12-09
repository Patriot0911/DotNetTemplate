using DotNetBase.Domain.Models.Auth;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(RegisterRequest Model) : ICommand<AuthResponse>;
}
