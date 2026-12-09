using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Models.Auth;

namespace DotNetBase.Application.Common.Auth
{
    public interface IAuthTokenIssuer
    {
        // Creates an access token and a refresh token for the session and adds the refresh token
        // to the change tracker. The caller MUST call SaveChangesAsync.
        Task<AuthResponse> IssueAsync(User user, Guid sessionId);
    }
}
