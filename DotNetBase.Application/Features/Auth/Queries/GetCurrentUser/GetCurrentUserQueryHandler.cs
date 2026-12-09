using AutoMapper;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Queries.GetCurrentUser
{
    public class GetCurrentUserQueryHandler(
        ICurrentUserService currentUserService,
        IUserRepository userRepository,
        IMapper mapper
    ) : IQueryHandler<GetCurrentUserQuery, UserResponse>
    {
        public async ValueTask<UserResponse> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
        {
            var userId = currentUserService.UserId ?? throw new UnauthorizedAccessException();

            var user = await userRepository.GetAsync(u => u.Id == userId);
            if (user is null || !user.IsActive)
                throw new UnauthorizedAccessException();

            return mapper.Map<UserResponse>(user);
        }
    }
}
