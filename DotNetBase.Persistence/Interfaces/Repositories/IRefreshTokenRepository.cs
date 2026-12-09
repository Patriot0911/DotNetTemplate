using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Enums;

namespace DotNetBase.Persistence.Interfaces.Repositories
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken>
    {
        // Untracked, includes User.
        Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken);

        // Atomically revokes the token only if it is still active. False = already revoked (reuse or race).
        Task<bool> TryRevokeAsync(int tokenId, TokenRevocationReason reason, string? replacedByTokenHash, DateTime now, CancellationToken cancellationToken);

        Task<int> RevokeFamilyAsync(Guid familyId, TokenRevocationReason reason, DateTime now, CancellationToken cancellationToken);

        Task<int> RevokeAllForUserAsync(int userId, TokenRevocationReason reason, DateTime now, CancellationToken cancellationToken);

        // True if the session (token family) still has a non-revoked, non-expired token.
        Task<bool> IsSessionActiveAsync(Guid familyId, DateTime now, CancellationToken cancellationToken);
    }
}
