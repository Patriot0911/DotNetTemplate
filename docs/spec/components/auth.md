# Component: Authentication & Authorization

Access token (short JWT, stateless) + refresh token (opaque, stored as SHA-256 hash, rotated on every use). Endpoints and user entity: [../modules/auth.md](../modules/auth.md).

## Files

| Path | Role |
|---|---|
| `DotNetBase.Persistence/Helpers/JwtAuthOptions.cs` | Reads `JWT:*` config, signing key, `TokenValidationParameters` |
| `DotNetBase.Persistence/Helpers/AuthClaims.cs` | Claim name constants |
| `DotNetBase.Persistence/Helpers/RefreshTokenHelper.cs` | `Generate()` (64 random bytes, base64url), `Hash()` (SHA-256 hex) |
| `DotNetBase.Persistence/Services/JwtTokenService.cs` | `IJwtTokenService.CreateAccessToken(user, sessionId)` |
| `DotNetBase.Persistence/Services/PasswordHasher.cs` | `IPasswordHasher` over ASP.NET Core Identity `PasswordHasher` (PBKDF2) |
| `DotNetBase.Persistence/Services/CurrentUserService.cs` | `ICurrentUserService`: `UserId`, `Email`, `DisplayName`, `SessionId` |
| `DotNetBase.Persistence/Repositories/RefreshTokenRepository.cs` | Lookup by hash, atomic revoke, session checks |
| `DotNetBase.Application/Common/Auth/AuthTokenIssuer.cs` | `IAuthTokenIssuer.IssueAsync(user, sessionId)`: builds access + refresh pair |
| `DotNetBase.WebAPI/Configurations/AuthConfiguration.cs` | JwtBearer setup, optional session validation |
| `DotNetBase.WebAPI/Attributes/SysAuthorizeAttribute.cs` | `[SysAuthorize(params AuthRole[])]` |

## Access token (JWT, HMAC-SHA256)

- Lifetime `JWT:AccessTokenMinutes` (default 15). Validated: signature, issuer, lifetime (skew 30 s). Audience not validated.
- Claims: `sub` (user id), `email`, `name`, `role`, `sid` (session id = refresh token `FamilyId`), `jti`.
- `MapInboundClaims = false`: claims arrive with the names above. `NameClaimType = name`, `RoleClaimType = role`.

## Refresh token

- Opaque random string; only `TokenHash` (SHA-256 hex) is stored in `RefreshTokens`. Lifetime `JWT:RefreshTokenDays` (default 14).
- **Session** = token family (`FamilyId`), created on login/register, kept through rotations.
- **Rotation**: `/refresh` revokes the presented token (`Rotated`, `ReplacedByTokenHash` = successor) and issues a new pair in the same family.
- **Atomicity**: revoke is a conditional `UPDATE ... WHERE RevokedAt IS NULL` inside a transaction; of two concurrent refreshes with the same token only one succeeds.
- **Reuse detection**: presenting a `Rotated` token, or losing the race above, revokes the whole family (`ReuseDetected`) and logs a warning.
- **Revocation reasons** (`TokenRevocationReason`): `Rotated`, `Logout` (one session), `LogoutAll` (all user sessions), `ReuseDetected`.

## Immediate revocation (optional)

`JWT:ValidateSession = true` → on every authenticated request `OnTokenValidated` checks that the `sid` session still has an active refresh token (1 DB query). Without it, access tokens stay valid until expiry after logout.

## Authorization

- `[SysAuthorize]`: authenticated user, else 401.
- `[SysAuthorize(AuthRole.Admin, ...)]`: user must have one of the roles, else 403.
- Role claim value = `AuthRole` name (`Enum.TryParse`); unknown values are ignored.
- Current user in handlers: `ICurrentUserService` (never from request body).

## Open questions

- Expired/revoked rows are never deleted; add a cleanup job when volume matters.
- Refresh token is returned in the JSON body; for browser clients consider an HttpOnly cookie.
- No rate limiting on `login`/`register`/`refresh`.
- Strict reuse detection: two tabs refreshing simultaneously with the same token will end that session.
