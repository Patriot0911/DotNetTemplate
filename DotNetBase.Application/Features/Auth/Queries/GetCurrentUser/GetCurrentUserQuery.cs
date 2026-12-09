using DotNetBase.Domain.Models.Auth;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Queries.GetCurrentUser
{
    public record GetCurrentUserQuery : IQuery<UserResponse>;
}
