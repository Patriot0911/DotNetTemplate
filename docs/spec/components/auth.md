# Component: Authentication & Authorization

JWT Bearer, symmetric key (HMAC-SHA256). No login endpoint is shipped; each project implements its own sign-in and issues tokens via `JwtTokenService`.

## Files

| Path | Role |
|---|---|
| `DotNetBase.Persistence/Helpers/JwtAuthOptions.cs` | Reads `JWT:Secret` / `JWT:Issuer`, builds signing key and `TokenValidationParameters` |
| `DotNetBase.Persistence/Services/JwtTokenService.cs` | Issues access/refresh tokens |
| `DotNetBase.Persistence/Services/CurrentUserService.cs` | `ICurrentUserService`: `UserId`, `DisplayName` from claims |
| `DotNetBase.WebAPI/Configurations/AuthConfiguration.cs` | `AddAuth()`: JwtBearer + `Refresh` policy |
| `DotNetBase.WebAPI/Attributes/SysAuthorizeAttribute.cs` | `[SysAuthorize(params AuthRole[])]` |
| `DotNetBase.Domain/Enums/AuthRole.cs` | `User`, `Admin` |

## Tokens

| Token | Lifetime | Claims |
|---|---|---|
| Access | 15 min | `displayName`, `userId`, `token_type=access`, `role` (one per role) |
| Refresh | 2 days | `userId`, `token_type=refresh` |

Validation: issuer + lifetime + signature, clock skew 30 s, audience NOT validated. `MapInboundClaims = false` → claim names stay as issued (`role`, `userId`).

## Authorization

- `[SysAuthorize]`: authenticated user required.
- `[SysAuthorize(AuthRole.Admin, ...)]`: user must have at least one listed role; otherwise 401.
- `[Authorize(Policy = AuthConfiguration.RefreshPolicy)]`: only refresh tokens (`token_type=refresh`).
- Role claim values are parsed by `[Description]` attribute of `AuthRole` (`EnumHelper.GetEnumValueFrom`). New roles MUST have `[Description]` and `[EnumMember]`.

## Open questions

- Refresh tokens are stateless (no revocation / rotation storage).
