# QA Review: User Goals Feature

## 1. Backend Test Coverage
- **Current Status**: There are no test files in `FitTrack.Tests.Unit/` or `FitTrack.Tests.Integration/` for the "User goals" feature. 
- **Implementation Status**: The feature is only implemented at the data access level (`UserGoalEM`, `UserGoalType`, and EF Core configuration). No business logic (`FitTrack.Services`) or controllers (`FitTrack.Web/Controllers`) exist yet.
- **Action Required**: Once the services and controllers are developed, corresponding unit and integration tests must be written to cover the business logic and database/API integration.

## 2. Backend Testing Frameworks
- **Standards**: As per our QA guidelines, the new tests must be written using **xUnit**. 
- **Action Required**: Utilize standard mocking tools (e.g., Moq, NSubstitute) to mock repository interfaces (`IUserGoalRepository`) when writing unit tests for the service layer to ensure business logic is isolated.

## 3. Backend Edge Cases
Once the `UserGoalService` and `UserGoalsController` are implemented, explicit tests must be written for the following edge cases:
- **Date Validation**: Setting a `TargetDate` in the past.
- **Chronology Validation**: Ensuring `AchievedAt` (currently misspelled as `AchivedAt` in the model) cannot be set to a date before `SetAt`.
- **Value Validation**: Invalid `TargetWeightKg` values (e.g., 0, negative, or unrealistically high/low limits).
- **Data Boundaries**: Exceeding the 500-character limit for the `Notes` property.
- **Foreign Key Constraints**: Attempting to create a goal for a non-existent `UserId`.
- **Enum Handling**: Providing an invalid integer or string that does not map to a valid `UserGoalType`.

## 4. Backend Error Handling
- **Current Status**: No async methods or Tasks have been implemented yet.
- **Action Required**: When implementing async Tasks in the services, ensure that any `NotFoundException`, validation exceptions, or `DbUpdateException`s are properly caught or propagated cleanly to our `GlobalExceptionHandlerMiddleware`. No raw database exceptions or stack traces should leak to the client.

## 5. Frontend Test Coverage
- **Current Status**: The "User goals" feature has not been implemented in the frontend. There are no Angular components, models, or services related to goals in `Frontend/web-client/src/`. 
- **Action Required**: As new Angular components and services are created, corresponding unit tests (`*.spec.ts`) must be provided for each.

## 6. Frontend Testing Framework
- **Standards**: All frontend tests must be executed using **Vitest**.
- **Action Required**: Ensure that all HTTP calls made by frontend services are properly mocked in the tests to isolate UI logic. Components should not make real network requests during the Vitest execution.
