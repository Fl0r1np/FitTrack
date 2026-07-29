# Security Review: User Goals Feature

## 1. Backend Authentication & Authorization
- **Endpoint Protection**: As the presentation layer (`UserGoalsController`) is currently missing, ensure that when it is implemented, it is strictly protected. Apply the `[Authorize]` attribute to the controller or specific endpoints so only authenticated users can access the goals feature.
- **Claim-based User Identification**: When a user creates or updates a goal, the `UserId` **must not** be accepted from the client request payload (DTO). It should be securely extracted from the JWT token claims (e.g., via `HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)`). Trusting a client-provided `UserId` can lead to privilege escalation or creating data for other users.

## 2. Backend Data Security & Isolation (IDOR Prevention)
- **Tenant/User Isolation**: The most critical security risk for this feature is **Insecure Direct Object Reference (IDOR)**. When implementing the `UserGoalRepository` and its services:
  - Any operation to fetch, update, or delete a `UserGoal` by its `Id` must also explicitly check that the `UserId` on the goal matches the currently authenticated user.
  - E.g., `_context.UserGoals.FirstOrDefault(g => g.Id == requestedGoalId && g.UserId == currentUserId)`
  - Never allow an update or delete operation based solely on the `UserGoal.Id`, as a malicious user could iterate through IDs to modify or delete other users' goals.

## 3. Backend Input Validation
- **FluentValidation Requirements**: Implement strict input validation in the Business layer (`FitTrack.Business/Validators/`) for any incoming DTOs (e.g., `CreateUserGoalRequest`, `UpdateUserGoalRequest`).
  - **Notes field**: Even though EF Core limits `Notes` to 500 characters, apply FluentValidation rules to ensure the length constraint is caught early. Consider sanitizing or blocking HTML/script tags if rich text is not required, to add defense-in-depth against XSS.
  - **Date validation**: Ensure `TargetDate` is in the future.
  - **Metric validation**: Ensure `TargetWeightKg` is within a safe, realistic range (e.g., `> 0` and `< 500`).

## 4. Backend API Security
- **Rate Limiting**: Apply standard ASP.NET Core RateLimiting to the goal creation and update endpoints to prevent denial-of-service (DoS) or spam attacks where a user floods the database with thousands of goals.
- **Exception Handling**: Ensure that any database exceptions (like foreign key constraint violations or timeout errors) are caught by the `GlobalExceptionHandlerMiddleware` and returned as generic error messages (e.g., "An error occurred while processing your request.") without leaking EF Core stack traces or database schema details.

## 5. Frontend Security
- **Route Protection**: When the UI components for User Goals are created, their routes must be protected using Angular's `auth.guard.ts` to prevent unauthenticated access.
- **Token Injection**: Ensure that the API requests made by the frontend `GoalService` correctly use the `auth.interceptor.ts` to attach the JWT Bearer token.
- **Cross-Site Scripting (XSS) Prevention**: The `Notes` field allows users to input arbitrary text. When rendering this text in the Angular templates, strictly use standard string interpolation (`{{ goal.notes }}`) which Angular automatically sanitizes. Avoid using `[innerHTML]` unless absolutely necessary, and if used, ensure the content is passed through Angular's `DomSanitizer`.
