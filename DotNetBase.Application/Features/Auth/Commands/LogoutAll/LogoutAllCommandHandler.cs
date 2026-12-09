using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.LogoutAll
{
    // Revokes every session of the current user (all devices).
    public class LogoutAllCommandHandler(
        ICurrentUserService currentUserService,
        IRefreshTokenRepository refreshTokenRepository
    ) : ICommandHandler<LogoutAllCommand>
    {
        public async ValueTask<Unit> Handle(LogoutAllCommand command, CancellationToken cancellationToken)
        {
            var userId = currentUserService.UserId ?? throw new UnauthorizedAccessException();

            await refreshTokenRepository.RevokeAllForUserAsync(userId, TokenRevocationReason.LogoutAll, DateTime.UtcNow, cancellationToken);

            return Unit.Value;
        }
    }
}
