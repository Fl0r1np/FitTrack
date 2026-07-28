# Security Review: Wrong-Password Popup

Date: 2026-07-28
Scope: Feature request "add a pop up when the user inputs the wrong password"

## Findings

1. Security documentation was available in agent guidance (`.github/agents/security.agent.md`) and confirms required controls: JWT Bearer + ASP.NET Identity, FluentValidation in `FitTrack.Business/Validators/`, repository data isolation checks, and API controls (CORS, rate limiting, safe global exception handling).
2. The concrete runtime implementation files referenced by those standards (for example auth controllers/services, JWT generator, validators, and middleware classes) were not present in this workspace snapshot, so this review focuses on secure implementation requirements and verification criteria.
3. A wrong-password popup is acceptable only if backend responses do not distinguish:
   - unknown email/username
   - incorrect password
   - disabled/unconfirmed account
   from an attacker-visible perspective.
4. Login flow must preserve anti-automation protections:
   - lockout-on-failure (ASP.NET Identity lockout counters)
   - endpoint-level rate limiting
   - uniform error semantics and near-uniform timing.
5. FluentValidation should validate login request shape/format (required fields, max lengths, normalized email format), but credential correctness must remain in auth service logic, not validators.

## Risks

1. User enumeration risk:
   - Returning different messages/status codes for "user not found" vs "wrong password" leaks account existence.
2. Brute-force optimization risk:
   - Highly specific lockout or failure details (remaining attempts, exact lockout state) can help attackers tune attempts.
3. Lockout bypass or inconsistency risk:
   - If login does not consistently call Identity sign-in methods with lockout enabled, defenses can be silently bypassed.
4. Sensitive logging risk:
   - Logging raw usernames/emails with clear reason text or request payload details can leak PII and aid credential stuffing operations.
5. Rate-limit blind spot risk:
   - Missing or weak rate limiting on auth endpoints enables high-volume password guessing even with generic error messages.

## Concrete Implementation Decisions

1. Auth response contract for all credential failures:
   - HTTP status: `401 Unauthorized`
   - Body (generic): `{"message":"Invalid credentials."}`
   - Frontend popup text must mirror this generic string and never specify whether account exists.

2. Account lockout response handling:
   - Prefer still returning generic `401` + same message to minimize enumeration and lockout probing.
   - If product requires explicit lockout UX, return a generic cooldown message that does not confirm account validity, for example:
     `"Login temporarily unavailable. Please try again later or reset your password."`
   - Do not return remaining-attempt counters.

3. ASP.NET Identity login path:
   - Use the standard password sign-in flow with `lockoutOnFailure: true`.
   - Ensure failed attempts increment uniformly for existing accounts and avoid custom branches that leak identity existence through response structure.

4. FluentValidation placement:
   - Add/verify a validator under `FitTrack.Business/Validators/` for the login DTO:
     - username/email required
     - password required
     - reasonable max length constraints
   - Validation errors should be `400 Bad Request` only for malformed payloads, never for credential mismatch.

5. Frontend popup behavior:
   - Show popup only after receiving auth failure contract above.
   - Use one generic message across unknown-user/wrong-password/most auth-failure states.
   - Avoid UI hints like "email not registered".

6. Logging and observability:
   - Log authentication failures with structured, non-sensitive fields (request correlation id, client IP hash/fingerprint, result category).
   - Do not log passwords, raw tokens, or high-detail account-state internals in error responses.

7. Rate limiting:
   - Apply dedicated limiter policy on login endpoint (fixed/sliding window with short burst threshold).
   - Return `429 Too Many Requests` with generic retry guidance.
   - Ensure the same policy is applied to password-reset initiation endpoint to reduce enumeration via alternate routes.

8. Exception handling:
   - Keep auth failures as expected control-flow responses (401/429), not thrown exceptions.
   - Let unexpected errors flow to `GlobalExceptionHandlerMiddleware` with sanitized, non-sensitive output.

## Any Open Assumptions

1. Assumed stack from project guidance: ASP.NET Core + Identity + JWT bearer auth + FluentValidation + repository pattern.
2. Assumed that auth endpoints are implemented in `FitTrack.Web`/`FitTrack.Services`; exact file-level verification was not possible because those source folders were not present in the provided workspace snapshot.
3. Assumed existing global middleware for exception sanitization and ASP.NET Core rate-limiting configuration are active; these should be explicitly revalidated once full source is available.
4. Assumed product accepts generic login error wording as a UX requirement; if stronger UX specificity is required, a security sign-off should be repeated due to enumeration tradeoffs.
