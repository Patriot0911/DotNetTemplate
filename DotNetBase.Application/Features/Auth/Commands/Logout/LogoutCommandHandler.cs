using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Logout
{
    // Ends the session the refresh token belongs to. Possession of the refresh token is the proof,
    // so it works with an expired access token. Idempotent: unknown tokens are ignored.
    public class LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository
    ) : ICommandHandler<LogoutCommand>
    {
        public async ValueTask<Unit> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            var token = await refreshTokenRepository.GetByHashAsync(RefreshTokenHelper.Hash(command.Model.RefreshToken), cancellationToken);

            if (token is not null)
                await refreshTokenRepository.RevokeFamilyAsync(token.FamilyId, TokenRevocationReason.Logout, DateTime.UtcNow, cancellationToken);

            return Unit.Value;
        }
    }
}
