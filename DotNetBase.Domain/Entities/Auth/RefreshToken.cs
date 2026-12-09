using DotNetBase.Domain.Common;
using DotNetBase.Domain.Enums;

namespace DotNetBase.Domain.Entities.Auth
{
    public class RefreshToken : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // SHA-256 (hex) of the opaque token; the token itself is never stored.
        public required string TokenHash { get; set; }

        // Session id: shared by all tokens produced by rotation from one login.
        public Guid FamilyId { get; set; }

        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public TokenRevocationReason? RevokedReason { get; set; }
        public string? ReplacedByTokenHash { get; set; }
    }
}
