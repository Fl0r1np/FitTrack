# Attack Plan: User goals
> Council session: 2026-07-29
> Reviewed by: ArchitectFS, SecurityFS, QAFS, BusinessAnalystFS

---
## Architecture Decision
- Implement core `UserGoal` entity in `FitTrack.Domain/Entities`.
- Create `IUserGoalRepository` in `FitTrack.Domain` (fixing dependency inversion).
- Implement `UserGoalRepository` and `IEntityMapper<UserGoal, UserGoalEM>` in `FitTrack.DataAccess`.
- Add DTOs and FluentValidation in `FitTrack.Business`.
- Add `IUserGoalService` and `UserGoalService` in `FitTrack.Services`.
- Expose REST API via `UserGoalsController` in `FitTrack.Web`.
- Build Angular standalone components in `Frontend/web-client/src/app/domain/goals`.
- Add core API communication in `Frontend/web-client/src/app/services/goals.service.ts`.

## Data & Security Notes
- Rename typo `AchivedAt` to `AchievedAt`.
- Replace `TargetWeightKg` with generic `TargetValue` and `TargetUnit`.
- Protect endpoints with `[Authorize]`.
- Prevent IDOR by filtering Repositories using the JWT's `UserId`.
- Validate `TargetDate` (future), `Notes` (max 500 chars), and `TargetValue`.
- Secure frontend routes with `auth.guard.ts` and requests with `auth.interceptor.ts`.
- Use Angular interpolation (`{{ goal.notes }}`) to prevent XSS.

## Dependencies to Add
- None.

## Testing Strategy
- **Backend (xUnit):** 
  - Unit tests for `UserGoalService` (mocking `IUserGoalRepository`).
  - Integration tests for `UserGoalsController` covering IDOR and validation edge cases.
- **Frontend (Vitest):** 
  - `*.spec.ts` for new Angular components and `goals.service.ts` with mocked HTTP calls.

## Frontend Implementation
- Build Goal Dashboard and Creation Form components.
- Map backend DTOs to TypeScript models.
- Backend must provide a calculated `Status` field (e.g., Active, Achieved) so the frontend avoids business logic.
- Add loading spinners, form validation, and toast notifications.

## Rollout Plan
1. Fix schema typos and apply EF Core migrations.
2. Implement backend Domain, DataAccess, Business, and Service layers.
3. Implement `UserGoalsController` and xUnit tests.
4. Implement frontend Angular components, services, and Vitest tests.