using DotNetBase.Domain.Entities.Auth;

namespace DotNetBase.Persistence.Interfaces
{
    public record AccessToken(string Token, DateTime ExpiresAt);

    public interface IJwtTokenService
    {
        AccessToken CreateAccessToken(User user, Guid sessionId);
    }
}
