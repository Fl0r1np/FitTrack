# Attack Plan: Wrong Password Popup on Login
> Council session: 2026-07-28
> Reviewed by: Architect, Security, QA, BusinessAnalyst

---
## Architecture Decision
Implement the popup strictly in the client UI layer and keep authentication outcome logic in backend service boundaries: `FitTrack.Web/Controllers/` exposes `POST /api/auth/login` and only maps service results to HTTP responses, `FitTrack.Business/Validators/` validates login payload shape (required fields/format only), `FitTrack.Business`/contracts defines stable auth error DTOs, `FitTrack.Services/Implementations/` performs credential verification and lockout/rate-limit orchestration through Identity/auth providers, and `FitTrack.DataAccess/` remains behind repository abstractions with no controller-level data access; the frontend consumes a stable `(status, code)` contract to show one generic wrong-credentials popup.

## Data & Security Notes
- Adopt one stable invalid-auth contract for enumeration safety (flagged by 4/4 reviewers): `401` with `code: INVALID_CREDENTIALS` and generic message.
- Do not differentiate unknown user vs wrong password in attacker-visible responses (flagged by 4/4 reviewers).
- Keep lockout and brute-force protections active in auth service/Identity flow with `lockoutOnFailure: true`; do not return remaining-attempt counters (flagged by Security + QA + BusinessAnalyst).
- Return separate code for non-credential auth failures so UI does not mislabel them as wrong password: `AUTH_LOCKED_OUT` and `AUTH_RATE_LIMITED` (final decision from QA/BusinessAnalyst alignment).
- Validation failures remain `400` (FluentValidation) and are not treated as wrong-password popup events.
- Log auth failures with sanitized structured data only (no passwords/tokens; avoid PII overexposure).
- If lockout/rate-limit includes cooldown hint, expose bounded `retryAfterSeconds` only for those codes, not for `INVALID_CREDENTIALS`.
- No schema migration is required for popup behavior itself; only add migration if lockout metadata tables/columns are currently missing in the Identity schema.

## Dependencies to Add
- No new NuGet package is required if existing stack already includes ASP.NET Identity, JWT Bearer auth, FluentValidation, and ASP.NET rate limiting.
- Add dependency only if missing in current solution:
  - `Microsoft.AspNetCore.RateLimiting` (or equivalent configured limiter package already standardized in the project).
  - Swagger annotations support already in use for response examples (no new package unless absent).

## Testing Strategy
- Unit tests in `FitTrack.Tests.Unit/`:
  - `Services/AuthServiceTests.cs`: wrong password returns `AUTH_INVALID_CREDENTIALS`, increments failed count, locks out at threshold, locked-out state returns `AUTH_LOCKED_OUT`, no token issuance on failures.
  - `Web/Controllers/AuthControllerTests.cs`: controller maps service results to exact status/code contract (`401 AUTH_INVALID_CREDENTIALS`, lockout/rate-limit mappings), and does not leak internal exceptions.
- Integration tests in `FitTrack.Tests.Integration/`:
  - `Auth/AuthEndpointsTests.cs`: `POST /api/auth/login` wrong password contract shape, unknown-user parity with wrong-password response, repeated failures transition to lockout/rate-limit code, no JWT/cookie on failure.
- Frontend behavior tests (project UI test suite):
  - Show popup only for `(401, AUTH_INVALID_CREDENTIALS)`.
  - Show lockout/rate-limit messaging for their own codes.
  - Never stack multiple popups; reset timer on repeated failures.
  - Preserve username/email, clear password, focus password field, and assert ARIA alert announcement.
- Edge cases to include:
  - Rapid repeated submits, concurrent login attempts, locale switching, network error vs auth error separation, and middleware-handled unexpected auth exceptions.

## Rollout Plan
1. Confirm/enable backend auth error-code contract and lockout/rate-limit behavior in `FitTrack.Services/Implementations/` and controller mapping in `FitTrack.Web/Controllers/`.
2. Update Swagger/OpenAPI for login failure response schemas and examples (`AUTH_INVALID_CREDENTIALS`, `AUTH_LOCKED_OUT`, `AUTH_RATE_LIMITED`).
3. Implement frontend popup mapping by `(status, code)` with accessibility/localization behavior.
4. Add/execute unit and integration tests in `FitTrack.Tests.Unit/` and `FitTrack.Tests.Integration/`, then run frontend tests for popup behavior.
5. Deploy backend API changes first, then frontend changes; keep backward-compatible fallback to generic error handling during rollout window.