# QA Review: Wrong Password Popup Feature

## Findings
- I could only validate agent-level documentation in this workspace snapshot: [.github/agents/qa.agent.md](.github/agents/qa.agent.md), [.github/agents/security.agent.md](.github/agents/security.agent.md), [.github/agents/architect.agent.md](.github/agents/architect.agent.md), and [.github/agents/business-analyst.agent.md](.github/agents/business-analyst.agent.md). A dedicated testing strategy document (for example a `docs/testing-strategy.md`) was not discoverable from available paths.
- I could not directly open the expected source/test folders (`FitTrack.Tests.Unit/`, `FitTrack.Tests.Integration/`, `FitTrack.Web/Controllers/`, `FitTrack.Services/`) via the current file-tool path resolution, so existing concrete test coverage could not be line-audited in this run.
- Based on FitTrack QA/Security instructions and standard ASP.NET Identity auth flow, the feature requires explicit test coverage at 3 levels:
  1. service-level authentication failure behavior,
  2. controller/API contract mapping,
  3. frontend mapping to popup trigger logic.
- Missing-coverage areas that should be added for this feature:
  1. Wrong password returns deterministic failure type (not generic exception path).
  2. Lockout transition behavior after repeated failed attempts.
  3. Locked-out user response distinct from normal invalid credentials.
  4. API payload consistency so frontend can map to the correct popup message.
  5. No sensitive leakage in auth failure responses.
  6. Async exception propagation to `GlobalExceptionHandlerMiddleware` for unexpected faults.

## Risks
- If API responses for `invalid credentials` and `lockout` are not distinct/stable, frontend popup logic can show misleading messages.
- If lockout state is not tested with realistic failed-attempt sequences, regressions can silently weaken brute-force protection.
- If integration tests only assert status code and not response body contract, UI behavior can break while backend tests stay green.
- If unexpected exceptions in async auth paths are swallowed or remapped incorrectly, users may see generic failures and observability is reduced.

## Concrete implementation decisions
- Use xUnit for all new tests, plus existing mocking conventions already used in the unit test project.
- Add or extend unit tests in likely auth service test location (adjust to actual project tree), for example:
  1. `FitTrack.Tests.Unit/Services/AuthServiceTests.cs`
  2. `FitTrack.Tests.Unit/Web/Controllers/AuthControllerTests.cs`
- Add or extend integration tests in likely auth endpoint test location, for example:
  1. `FitTrack.Tests.Integration/Auth/AuthEndpointsTests.cs`

Exact tests to add:

1. Unit tests: service/authentication logic
- `LoginAsync_WithWrongPassword_ReturnsInvalidCredentialsResult`
  - Arrange valid user + wrong password.
  - Assert failure result type/code for invalid credentials.
  - Assert no token is generated.
- `LoginAsync_WithWrongPassword_IncrementsAccessFailedCount`
  - Assert failed-attempt counter increments per failure.
- `LoginAsync_ReachingThreshold_LocksOutUser`
  - Simulate repeated wrong passwords until configured threshold.
  - Assert lockout flag/end date is set.
- `LoginAsync_WhenUserLockedOut_ReturnsLockedOutResult`
  - Assert distinct result from normal invalid credentials.
- `LoginAsync_UnexpectedIdentityException_PropagatesToMiddleware`
  - Mock identity/store exception.
  - Assert exception is not swallowed by service (or mapped to agreed domain exception that middleware handles).

2. Unit tests: controller mapping
- `Login_WithInvalidCredentials_ReturnsUnauthorized_WithExpectedErrorCode`
  - Assert HTTP status (typically 401) and stable error payload fields.
- `Login_WithLockedOutUser_ReturnsLockedOutOrTooManyRequests_WithExpectedErrorCode`
  - Assert chosen status code contract (423/429/401 by existing API convention).
  - Assert payload code (e.g., `AUTH_LOCKED_OUT`) used by frontend popup mapping.
- `Login_WhenServiceThrows_HandledByGlobalExceptionHandler`
  - Assert controller does not leak internals; middleware contract remains consistent.

3. Integration tests: full API behavior
- `POST_auth_login_wrong_password_returns_contract_for_popup`
  - Assert status code and exact JSON error contract fields (`code`, `message`, optional `retryAfterSeconds`).
- `POST_auth_login_multiple_wrong_passwords_triggers_lockout_contract`
  - Perform sequential failed logins against same user.
  - Assert transition from invalid credentials response to lockout response.
- `POST_auth_login_locked_out_user_no_token_issued`
  - Assert no JWT in response and no auth cookie/session issued.
- `POST_auth_login_wrong_password_does_not_leak_user_existence`
  - Compare responses for unknown user vs known user wrong password according to current security policy.

4. UI/API error mapping tests (if frontend test suite exists)
- `LoginForm_shows_wrong_password_popup_when_code_is_AUTH_INVALID_CREDENTIALS`
- `LoginForm_shows_lockout_popup_when_code_is_AUTH_LOCKED_OUT`
- `LoginForm_shows_generic_error_popup_for_unmapped_auth_errors`
- These should validate that popup copy derives from API error code mapping, not brittle string matching on backend messages.

Contract decision for popup reliability:
- Backend should return stable machine-readable error codes for auth failures:
  - `AUTH_INVALID_CREDENTIALS`
  - `AUTH_LOCKED_OUT`
  - `AUTH_RATE_LIMITED` (if rate limiter can independently block login)
- Frontend popup selection should be keyed on `error.code` first, with fallback generic message.

## Any open assumptions
- Assumption: ASP.NET Identity lockout is enabled and intended for login endpoint.
- Assumption: Login endpoint is in `FitTrack.Web/Controllers/` and auth business logic is in `FitTrack.Services/`.
- Assumption: Existing test framework is xUnit with mock-based unit tests and `WebApplicationFactory`-style integration tests.
- Assumption: There is (or will be) a frontend test suite where popup behavior can be asserted; if not, add at least one API contract test that protects popup-triggering fields.
- Limitation of this run: I could not open current concrete auth test/source files from available paths, so file names above are likely targets and should be aligned to the real repository structure before implementation.