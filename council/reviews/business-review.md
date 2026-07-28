# Business Review: Wrong Password Popup Feature

## Findings
- The feature request is UI phrased ("add a popup") but depends on a stable backend login-failure contract; the requirement is incomplete unless both UI behavior and API response semantics are specified.
- Existing architecture guidance implies separation of concerns: popup rendering belongs to the client, while the backend should provide deterministic failure signals for login attempts.
- Current requirement does not define whether "wrong password" means only known-user incorrect password or any invalid credentials (including unknown email/username). This is a key product and security ambiguity.
- To keep API contract consistency and prevent account enumeration, the login endpoint should return a generic authentication failure (`401`) for both unknown user and wrong password with one stable error code.
- Requirement does not define repeated-failure behavior (retry cadence, lockout UX, cooldown copy, escalation to reset password), creating a high risk of inconsistent frontend flows.
- Requirement does not define accessibility, localization, and content standards for the popup, which can produce non-compliant and inconsistent user experiences.

## Risks
- Security and product risk: exposing distinct messages for "user not found" vs "wrong password" leaks account existence and creates inconsistent behavior.
- Client fragility risk: if the popup trigger depends on raw message text instead of structured API error code, small backend copy changes can break the flow.
- UX degradation risk: without timing and deduplication rules, repeated login attempts can stack multiple popups or create flicker/noise.
- Conversion risk: if the error state does not preserve user input and focus correctly, users may abandon login after one or two failures.
- Accessibility risk: popup-only feedback without screen-reader announcement and keyboard focus management can fail WCAG expectations.
- Localization risk: hardcoded English popup text blocks internationalization and leads to mixed-language interfaces.

## Concrete implementation decisions
- API contract decision:
  - `POST /api/auth/login` returns `200` on success.
  - `POST /api/auth/login` returns `401` on invalid credentials with body:
    - `code`: `INVALID_CREDENTIALS`
    - `message`: generic localized-ready string key or server-provided generic text (must not distinguish account existence).
  - Optional but recommended: include `retryAfterSeconds` only when a temporary lockout/rate-limit condition is active.
- Popup trigger decision:
  - Show popup only when login response is `401` and `code == INVALID_CREDENTIALS`.
  - Do not trigger popup for validation errors (`400`), network failures, or server errors (`5xx`); those should use separate error states.
- Popup content decision:
  - Default text: "Invalid email or password. Please try again."
  - Secondary action link/button: "Forgot password?"
  - No mention of whether account exists.
- Timing and repetition decision:
  - Display popup immediately after failed login response.
  - Auto-dismiss after 5 seconds, with manual close control.
  - Reset timer on subsequent failed attempts.
  - Keep at most one instance visible (update existing popup, never stack multiple instances).
- Form behavior decision:
  - Preserve email/username input after failure.
  - Clear password field after failure.
  - Return keyboard focus to password field after popup announcement.
- Accessibility decision:
  - Popup must be announced through an ARIA live region (`aria-live="assertive"` or equivalent alert role).
  - Close button must be keyboard reachable and have an accessible name.
  - Color contrast and focus indicators must satisfy WCAG AA.
- Localization decision:
  - Popup text must come from i18n resources (no hardcoded strings in component logic).
  - The API `code` is stable and language-agnostic; client maps code to localized text.
- Swagger/API docs decision:
  - Document `401` response schema for login in Swagger with example payload including `code`.
  - Document lockout/rate-limit variant if returned by login endpoint.

Acceptance criteria:
1. Given invalid credentials, when the user submits login, then exactly one popup appears within 300 ms of receiving the `401 INVALID_CREDENTIALS` response.
2. Given repeated invalid submissions while popup is visible, when each `401 INVALID_CREDENTIALS` returns, then no new popup stack is created and the existing popup timer resets.
3. Given invalid credentials, when popup appears, then the message is generic and does not reveal whether the account exists.
4. Given a failed login popup, when using keyboard and screen reader, then the alert is announced, focus remains usable, and close action is accessible.
5. Given app locale changes, when invalid credentials occur, then popup text is shown in active locale without code changes.
6. Given successful login (`200`), when user submits correct credentials, then no failure popup is shown.
7. Given non-authentication failures (`400`, `429`, `5xx`, network error), when login fails, then user sees differentiated handling and not the wrong-password popup.

Flow-level constraints:
1. Client must branch on `(status, code)` tuple, not free-text `message`.
2. Backend must keep `INVALID_CREDENTIALS` semantics stable across versions.
3. Any future MFA/challenge flow must use distinct error code(s) (for example `MFA_REQUIRED`) so popup logic remains unambiguous.
4. Lockout/rate-limit state must not masquerade as wrong password; it needs separate code and UI treatment.
5. Popup behavior must be consistent across web/mobile clients consuming the same login contract.

## Any open assumptions
- Product docs containing authentication UX standards were not found in the currently accessible paths; this review is based on available council/architecture guidance and existing review artifacts.
- Assumed canonical endpoint is `POST /api/auth/login`; if actual route differs, the same response contract rules apply.
- Assumed frontend supports a centralized error handling layer where `(status, code)` mapping can be enforced.
- Assumed lockout and brute-force protections either already exist or will be handled as a separate explicit requirement.