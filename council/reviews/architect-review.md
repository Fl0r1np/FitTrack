# Architect Review: Wrong Password Popup Feature

## Findings
- The popup itself is a presentation concern and should be implemented in the frontend client, not in the backend layers.
- Backend responsibility is to return a stable, non-sensitive error contract for failed login attempts from the authentication endpoint (likely `POST /api/auth/login` in `FitTrack.Web/Controllers/AuthController`).
- `FitTrack.Web` should only orchestrate: receive login DTO, invoke auth service, and map service outcome to HTTP response (`401 Unauthorized` for invalid credentials).
- Credential verification logic belongs in `FitTrack.Services` auth implementation (likely `AuthService`), using Identity/sign-in manager or equivalent authentication provider integration.
- `FitTrack.Business` can own request DTO validation (FluentValidation) and response DTO shape, but must not perform password hash checks or user store access.
- `FitTrack.DataAccess` should not gain new behavior for this feature unless login failure metadata (for lockout/audit) is already part of existing auth flows; if persistence is needed, it must be through repositories from services.
- To avoid account enumeration, failed login responses should remain generic (same message for wrong password and unknown email/username).

## Risks
- Layer violation risk: implementing popup-trigger logic in `FitTrack.Web` controller beyond response mapping (for example branching on password internals) would mix presentation and auth business rules.
- Security risk: returning overly specific backend errors (for example "password incorrect" vs "user not found") can leak account existence.
- Design drift risk: if services query DbContext directly for auth attempts instead of repository/service abstractions, this breaks the documented layered pattern.
- Contract instability risk: if frontend relies on free-text error messages instead of a stable error code, popup behavior can break when message wording changes.

## Concrete implementation decisions
- Keep UI popup implementation in frontend: show popup when login API returns `401` with a known error code.
- Standardize backend failed-login response from auth endpoint to a machine-readable contract, for example:
  - HTTP status: `401`
  - Body: `{ "code": "INVALID_CREDENTIALS", "message": "Invalid credentials." }`
- In `FitTrack.Web/Controllers/AuthController`:
  - Do not check password or query user data directly.
  - Map auth service result to `Ok(...)` or `Unauthorized(...)` only.
- In `FitTrack.Services/Interfaces/IAuthService` and implementation:
  - Return an explicit result object (for example success flag + error code) instead of throwing for expected invalid-login scenarios.
  - Keep lockout/throttling handling in service/auth provider integration.
- In `FitTrack.Business`:
  - Ensure login request validator validates format/presence only (email/username/password required), not credential correctness.
  - Define/maintain DTO/error contracts consumed by controller and frontend.
- In `FitTrack.DataAccess`:
  - No direct controller dependency.
  - Any persistence related to failed attempts (if required) must be invoked by service via repository abstractions.
- Dependency registration remains in `FitTrack.Web/Program.cs` using DI for auth service and repository abstractions; no new cross-layer references.

## Any open assumptions
- Assumption: login endpoint already exists under `FitTrack.Web/Controllers/` (commonly `AuthController` with `POST /login` or `POST /api/auth/login`).
- Assumption: frontend currently calls backend auth API and can branch on HTTP status/body to trigger popup behavior.
- Assumption: ASP.NET Identity or equivalent auth stack is already integrated in `FitTrack.Services`/`FitTrack.DataAccess`.
- Assumption: source folders `FitTrack.Web`, `FitTrack.Business`, and `FitTrack.DataAccess` exist as described in architecture docs, but concrete file inspection was not available in this workspace view.
- Assumption: product requirement is a generic "wrong credentials" popup, not a password-reset flow or multi-factor challenge UX.