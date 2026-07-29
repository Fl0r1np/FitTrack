# Business Analyst Review: "User goals" Feature

## 1. Requirements Gaps
- **Incomplete Feature Implementation**: The "User goals" feature currently exists solely at the database layer (via `UserGoalEM`, `UserGoalType`, and EF Core configurations in `FitTrack.DataAccess`). There is no corresponding Business logic (Services), API layer (Controllers, DTOs), or Frontend UI (Angular components, models) implemented. This feature is not functional for the end-user.
- **Metric Misalignment**: The `UserGoalType` enum contains `WeightLoss`, `MuscleGain`, and `Endurance`. However, the data model `UserGoalEM` only includes `TargetWeightKg` as a metric. `Endurance` and `MuscleGain` goals cannot always be properly tracked using just a target weight. The entity design requires either specific metric fields for these types or generic metrics (e.g., `TargetValue` and `TargetUnit`).
- **Data Model Typo**: There is a spelling error in `UserGoalEM` property `AchivedAt`. This should be corrected to `AchievedAt` to ensure a consistent and professional codebase before propagating to DTOs and Frontend models.
- **Goal Completion Workflow**: It is unclear how a goal transitions to a completed state. The requirements must define whether goals are automatically marked as achieved based on user progress data (e.g., automatically resolving a `WeightLoss` goal when `TargetWeightKg` is reached) or if it relies on manual user input.

## 2. API Contract Consistency
- **Missing API Contracts**: Since the Web and Business layers have not implemented the feature, there are currently no DTOs in `FitTrack.Business/DTOs/` or Web API endpoints to verify against the frontend.
- **Action Required**: The backend team must create the required DTOs (e.g., `CreateUserGoalRequest`, `UpdateUserGoalRequest`, `UserGoalResponse`) and expose them via a designated Controller (e.g., `UserGoalsController` or `UsersController`). 
- **Frontend Alignment**: Once the DTOs are built, the frontend developers must create matching TypeScript models in `Frontend/web-client/src/app/domain/` to guarantee smooth mapping and data transfer.
- **Swagger Documentation**: The upcoming API endpoints must be documented correctly in Swagger, explicitly detailing HTTP status codes and providing example request/response payloads.

## 3. Client Flow Risks
- **Frontend Development Blocked**: The frontend team cannot proceed with the integration as there is no API available. 
- **Business Logic Leakage**: The frontend should not be forced to compute a goal's active/expired/achieved state based strictly on `TargetDate` or `AchivedAt`. The API's `UserGoalResponse` should provide a clean `Status` field (e.g., `Active`, `Achieved`, `Expired`) evaluated by the backend.
- **State Synchronization Risks**: Achieving a goal might be triggered by related actions (e.g., logging body weight). The frontend needs clear guidelines on when to refresh the goals list. It would be optimal if actions that affect goals return the updated goal state as part of their response.

## 4. UI/UX Experience
- **Missing Interfaces**: No Angular components currently exist for User Goals. A dedicated interface (dashboard section or profile page) must be designed to allow users to create, view, and manage their goals.
- **Anticipated UX Considerations**:
  - **Loading States**: The UI must display skeletons or spinners while loading goals from the backend, and disable submit buttons during goal creation or modification.
  - **User Feedback**: Standard toast notifications should be shown to inform the user of successful operations (e.g., "Goal created successfully") or errors.
  - **Form Validation**: The frontend must perform robust validation (e.g., `TargetDate` must be in the future, weight must be a positive number) before sending requests.
  - **Visual Distinction**: The UI should visually differentiate between goals that are currently active, successfully achieved, or past their target date without success.
