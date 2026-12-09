# Module: Auth (Users)

Status: active. Email/password registration and login, token refresh, logout. Token mechanics: [../components/auth.md](../components/auth.md).

## Files

| Layer | Path |
|---|---|
| Entities | `DotNetBase.Domain/Entities/Auth/User.cs`, `DotNetBase.Domain/Entities/Auth/RefreshToken.cs` |
| Enums | `DotNetBase.Domain/Enums/AuthRole.cs`, `DotNetBase.Domain/Enums/TokenRevocationReason.cs` |
| DTOs | `DotNetBase.Domain/Models/Auth/` |
| EF config | `DotNetBase.Persistence/Configurations/UserConfiguration.cs`, `DotNetBase.Persistence/Configurations/RefreshTokenConfiguration.cs` |
| Repositories | `DotNetBase.Persistence/Repositories/UserRepository.cs`, `DotNetBase.Persistence/Repositories/RefreshTokenRepository.cs` |
| Mapping | `DotNetBase.Application/Mappers/AuthMappingProfile.cs` |
| Use cases | `DotNetBase.Application/Features/Auth/` |
| Controller | `DotNetBase.WebAPI/Controllers/AuthController.cs` |

## Data model

Table `Users`, entity `User : BaseEntity`.

| Field | Type | Rules |
|---|---|---|
| `Email` | string | required, max 256, unique, stored trimmed + lower-case |
| `DisplayName` | string | required, max 100 |
| `PasswordHash` | string | required, max 512, Identity PBKDF2 format |
| `Role` | `AuthRole` | stored as string, default `User` |
| `IsActive` | bool | default `true`; inactive users cannot log in or refresh |
| `LastLoginAt` | DateTime? (UTC) | set on register/login |

Table `RefreshTokens`, entity `RefreshToken : BaseEntity`. FK `UserId` → `Users` (cascade).

| Field | Type | Rules |
|---|---|---|
| `TokenHash` | string(64) | SHA-256 hex, unique |
| `FamilyId` | Guid | session id, indexed |
| `ExpiresAt` | DateTime (UTC) | |
| `RevokedAt` | DateTime? | null = active |
| `RevokedReason` | `TokenRevocationReason?` | stored as string |
| `ReplacedByTokenHash` | string(64)? | set on rotation |

## Business rules

- Email uniqueness is case-insensitive (normalised before compare). Duplicate → 409.
- Password: 8–128 chars, at least one letter and one digit (validator).
- Login failure (unknown email, wrong password, inactive user) → same 401 `Invalid email or password.`; unknown email still runs a hash to equalise timing.
- Hash rehashed on login when the hasher reports `SuccessRehashNeeded`.
- New users get `AuthRole.User`. There is no endpoint to grant roles (set `Role` in DB or add an admin feature).

## Use cases

| Message | Validation | Behaviour |
|---|---|---|
| `RegisterCommand(RegisterRequest)` | email, display name, password policy | Create user, start session, return `AuthResponse` |
| `LoginCommand(LoginRequest)` | email, password not empty | Verify password, start new session, return `AuthResponse` |
| `RefreshTokenCommand(RefreshTokenRequest)` | token not empty, ≤200 | Rotate token in same session; reuse → revoke session, 401 |
| `LogoutCommand(RefreshTokenRequest)` | token not empty, ≤200 | Revoke the token's session; unknown token ignored |
| `LogoutAllCommand` | – | Revoke all sessions of current user |
| `GetCurrentUserQuery` | – | Current user; 401 if missing/inactive |

## API

Base route: `api/auth`.

| Method | Route | Auth | Body | Success |
|---|---|---|---|---|
| POST | `/register` | – | `RegisterRequest` | 200 `AuthResponse` |
| POST | `/login` | – | `LoginRequest` | 200 `AuthResponse` |
| POST | `/refresh` | – | `RefreshTokenRequest` | 200 `AuthResponse` |
| POST | `/logout` | – (refresh token is the proof) | `RefreshTokenRequest` | 204 |
| POST | `/logout-all` | `[SysAuthorize]` | – | 204 |
| GET | `/me` | `[SysAuthorize]` | – | 200 `UserResponse` |

`AuthResponse`: `accessToken`, `accessTokenExpiresAt`, `refreshToken`, `refreshTokenExpiresAt`, `user` (`UserResponse`: `id`, `email`, `displayName`, `role`, `createdAt`, `lastLoginAt`).

Errors: 400 validation, 401 invalid credentials/token, 409 duplicate email, 429 rate limit (`login`, `register`; see [../components/rate-limiting.md](../components/rate-limiting.md)).

## Open questions

- No email confirmation, password reset or password change yet.
- No admin bootstrap; first admin must be promoted manually.
