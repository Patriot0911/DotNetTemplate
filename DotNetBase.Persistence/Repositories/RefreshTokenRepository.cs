using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Contexts;
using DotNetBase.Persistence.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DotNetBase.Persistence.Repositories
{
    public class RefreshTokenRepository(ApplicationDbContext dbContext)
        : RepositoryBase<RefreshToken>(dbContext), IRefreshTokenRepository
    {
        private DbSet<RefreshToken> Tokens => DataContext.Set<RefreshToken>();

        public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken)
            => Tokens.AsNoTracking()
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

        public async Task<bool> TryRevokeAsync(int tokenId, TokenRevocationReason reason, string? replacedByTokenHash, DateTime now, CancellationToken cancellationToken)
        {
            var affected = await Tokens
                .Where(t => t.Id == tokenId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.RevokedAt, now)
                    .SetProperty(t => t.RevokedReason, reason)
                    .SetProperty(t => t.ReplacedByTokenHash, replacedByTokenHash), cancellationToken);
            return affected == 1;
        }

        public Task<int> RevokeFamilyAsync(Guid familyId, TokenRevocationReason reason, DateTime now, CancellationToken cancellationToken)
            => RevokeActive(Tokens.Where(t => t.FamilyId == familyId), reason, now, cancellationToken);

        public Task<int> RevokeAllForUserAsync(int userId, TokenRevocationReason reason, DateTime now, CancellationToken cancellationToken)
            => RevokeActive(Tokens.Where(t => t.UserId == userId), reason, now, cancellationToken);

        public Task<bool> IsSessionActiveAsync(Guid familyId, DateTime now, CancellationToken cancellationToken)
            => Tokens.AnyAsync(t => t.FamilyId == familyId && t.RevokedAt == null && t.ExpiresAt > now, cancellationToken);

        private static Task<int> RevokeActive(IQueryable<RefreshToken> query, TokenRevocationReason reason, DateTime now, CancellationToken cancellationToken)
            => query
                .Where(t => t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.RevokedAt, now)
                    .SetProperty(t => t.RevokedReason, reason), cancellationToken);
    }
}
