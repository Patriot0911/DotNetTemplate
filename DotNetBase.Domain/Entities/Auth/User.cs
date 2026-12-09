using DotNetBase.Domain.Common;
using DotNetBase.Domain.Enums;
using System.Text.Json.Serialization;

namespace DotNetBase.Domain.Entities.Auth
{
    public class User : BaseEntity
    {
        // Stored normalised: trimmed, lower-case.
        public required string Email { get; set; }
        public required string DisplayName { get; set; }
        public required string PasswordHash { get; set; }
        public AuthRole Role { get; set; } = AuthRole.User;
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        [JsonIgnore]
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
