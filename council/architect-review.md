# Architect Review: User Goals Feature

## 1. Backend Layer Violations
The backend implementation of the "User goals" feature is severely incomplete and exhibits significant architectural concerns in its current partial state:
- **Missing Domain Entity**: The `FitTrack.DataAccess` project contains `UserGoalEM`, but there is no corresponding `UserGoal` domain entity in `FitTrack.Domain/Entities`. This prevents proper separation between data and domain and breaks the mapping flow.
- **Missing Application and Presentation Layers**: The feature exists only in `DataAccess`. There are no DTOs or Validators in `FitTrack.Business`, no Services in `FitTrack.Services`, and no Endpoints in `FitTrack.Web` Controllers.
- **Dependency Inversion Violation**: Currently, the project places Repository Interfaces in `FitTrack.DataAccess/Repositories/Interfaces/`. This forces `FitTrack.Services` to depend directly on `FitTrack.DataAccess` at compile time to use those interfaces, which violates the Dependency Inversion Principle. The `IUserGoalRepository` (and all other repository interfaces) must be defined in `FitTrack.Domain` (or `FitTrack.Business`), and `FitTrack.DataAccess` should only implement them.
- **Controllers Must Orchestrate**: When the `GoalsController` is built in `FitTrack.Web`, it must only orchestrate the request (handling HTTP routing, basic status codes) and delegate all business logic to `FitTrack.Services`.

## 2. Backend Design Patterns
- **Repository Pattern**: When implementing the data access for user goals, follow the Repository pattern by creating an `IUserGoalRepository` interface (in `FitTrack.Domain`) and implementing it in `FitTrack.DataAccess/Repositories/Implementations/UserGoalRepository.cs`.
- **Dependency Injection**: Ensure all new services (`IGoalService`, `IUserGoalRepository`) are properly registered in the Dependency Injection container (usually in `Program.cs` or an extension method).
- **DTO Mapping**: Create standard DTOs (`CreateUserGoalRequest`, `UserGoalResponse`) in `FitTrack.Business` and use mappers to map between `UserGoalEM`, `UserGoal` (domain), and the DTOs.
- **FluentValidation**: Input validation for DTOs (e.g., ensuring `TargetDate` is in the future) should be enforced using FluentValidation in `FitTrack.Business`.

## 3. Backend Architecture Adherence
- **Inward Dependency Flow**: `FitTrack.Domain` must not depend on any other project. Fix the Repository Interface placement so that `FitTrack.Services` depends only on `FitTrack.Domain` or `FitTrack.Business`, keeping dependencies flowing inward.
- **Generic Goal Metrics**: The current `UserGoalEM` schema limits goals to `TargetWeightKg`, which does not suit `MuscleGain` or `Endurance` types. The entity should use generic target metrics (e.g., `TargetValue`, `MetricUnit`) to avoid future schema changes when new goal types are introduced. Also, fix the typo `AchivedAt` to `AchievedAt`.

## 4. Frontend Architecture
Since the feature is entirely missing on the frontend, adhere to the following architecture rules when implementing it:
- **Standalone Components**: Build the User Goals UI using Angular 21 standalone components. Logic should be cleanly separated: UI rendering and event handling in the component (`.ts` file), and API communication/state management in dedicated service classes.
- **Feature Scoping (`domain/`)**: Ensure that all components, models, and feature-specific logic for goals are encapsulated within a new directory, e.g., `Frontend/web-client/src/app/domain/goals/`.
- **Core Services (`services/`)**: API interaction for goals (`goals.service.ts`) should be placed in `Frontend/web-client/src/app/services/` to maintain centralized core API communication and state management.
