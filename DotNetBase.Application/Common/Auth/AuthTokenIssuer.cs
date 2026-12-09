using AutoMapper;
using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;

namespace DotNetBase.Application.Common.Auth
{
    public class AuthTokenIssuer(
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        JwtAuthOptions jwtAuthOptions,
        IMapper mapper
    ) : IAuthTokenIssuer
    {
        public async Task<AuthResponse> IssueAsync(User user, Guid sessionId)
        {
            var accessToken = jwtTokenService.CreateAccessToken(user, sessionId);

            var refreshToken = RefreshTokenHelper.Generate();
            var refreshExpiresAt = DateTime.UtcNow.Add(jwtAuthOptions.RefreshTokenLifetime);

            // Only the FK is set: the user may come from an untracked query and must not be re-inserted.
            await refreshTokenRepository.AddAsync(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = RefreshTokenHelper.Hash(refreshToken),
                FamilyId = sessionId,
                ExpiresAt = refreshExpiresAt
            });

            return new AuthResponse
            {
                AccessToken = accessToken.Token,
                AccessTokenExpiresAt = accessToken.ExpiresAt,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = refreshExpiresAt,
                User = mapper.Map<UserResponse>(user)
            };
        }
    }
}
