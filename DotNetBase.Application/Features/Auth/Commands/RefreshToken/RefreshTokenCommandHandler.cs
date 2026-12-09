using DotNetBase.Application.Common.Auth;
using DotNetBase.Domain.Enums;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;
using Microsoft.Extensions.Logging;

namespace DotNetBase.Application.Features.Auth.Commands.RefreshToken
{
    // Rotation with reuse detection:
    // - every refresh revokes the presented token (Rotated) and issues a new pair in the same session (FamilyId);
    // - presenting an already rotated token means it was copied: the whole session is revoked (ReuseDetected).
    public class RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IAuthTokenIssuer authTokenIssuer,
        ILogger<RefreshTokenCommandHandler> logger
    ) : ICommandHandler<RefreshTokenCommand, AuthResponse>
    {
        private const string InvalidToken = "Invalid refresh token.";

        public async ValueTask<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var token = await refreshTokenRepository.GetByHashAsync(RefreshTokenHelper.Hash(command.Model.RefreshToken), cancellationToken)
                ?? throw new UnauthorizedAccessException(InvalidToken);

            if (token.RevokedAt is not null)
            {
                if (token.RevokedReason == TokenRevocationReason.Rotated)
                    await RevokeSessionOnReuse(token.FamilyId, token.UserId, now, cancellationToken);

                throw new UnauthorizedAccessException(InvalidToken);
            }

            if (token.ExpiresAt <= now || !token.User.IsActive)
                throw new UnauthorizedAccessException(InvalidToken);

            await using var transaction = await refreshTokenRepository.BeginTransactionAsync(cancellationToken);

            var response = await authTokenIssuer.IssueAsync(token.User, token.FamilyId);

            // Conditional UPDATE: only one concurrent request can rotate a given token.
            var rotated = await refreshTokenRepository.TryRevokeAsync(
                token.Id, TokenRevocationReason.Rotated, RefreshTokenHelper.Hash(response.RefreshToken), now, cancellationToken);

            if (!rotated)
            {
                await transaction.RollbackAsync(cancellationToken);
                await RevokeSessionOnReuse(token.FamilyId, token.UserId, now, cancellationToken);
                throw new UnauthorizedAccessException(InvalidToken);
            }

            await refreshTokenRepository.SaveChangesAsync();
            await transaction.CommitAsync(cancellationToken);

            return response;
        }

        private async Task RevokeSessionOnReuse(Guid familyId, int userId, DateTime now, CancellationToken cancellationToken)
        {
            logger.LogWarning("Refresh token reuse detected for user {UserId}, session {SessionId}. Session revoked.", userId, familyId);
            await refreshTokenRepository.RevokeFamilyAsync(familyId, TokenRevocationReason.ReuseDetected, now, cancellationToken);
        }
    }
}
