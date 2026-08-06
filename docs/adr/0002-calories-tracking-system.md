# Calories Tracking System Architecture

Date: 2026-08-05

## Status

* Status: Accepted

## Context and Problem Statement

Users need a way to log and track their daily calorie intake against a
personalized daily target to help them achieve their fitness goals.
We needed to decide how to store these logs, how to calculate the personalized
daily target (TDEE - Total Daily Energy Expenditure), and how to aggregate
this data efficiently so the client can display daily summaries and progress
charts without excessive computation.

## Decision Drivers

* **Accuracy:** The daily calorie target must adapt to the user's changing
  weight and fitness goals.
* **Performance:** The client application should not need to download thousands
  of individual calorie logs to render a 7-day or 30-day chart.
* **User Experience:** The feature must feel integrated into the existing
  "Progress & Goals" ecosystem on the frontend.
* **Security & Abuse:** Prevent users from spamming the system with thousands
  of micro-logs (e.g., adding 1 calorie 10,000 times).

## Considered Options

### 1. Store a static "Daily Target" field on the User profile

* **Pros:** Extremely fast to query.
* **Cons:** The target would become outdated as the user loses/gains weight or
  changes their fitness goal, unless we implement complex synchronization logic
  across multiple services.

### 2. Dynamically calculate the Daily Target (TDEE) on every request

* **Pros:** Always accurate. Automatically adjusts when a user logs a new body
  weight or updates their fitness goal (Weight Loss, Muscle Gain, etc.).
* **Cons:** Slight CPU overhead to calculate the Mifflin-St Jeor equation on
  the fly.

### 3. Client-side Data Aggregation

* **Pros:** Simpler backend (just CRUD operations for `UserCalorieLog`).
* **Cons:** High network payload. The frontend would have to download all logs,
  group them by day, and calculate the sums and percentages.

### 4. Server-side Data Aggregation

* **Pros:** Low network payload. The backend groups logs by date and returns
  a clean `DailyCalorieSummaryResponse` list.
* **Cons:** Slightly more complex backend logic.

## Decision Outcome

**Chosen options:** We chose **Option 2 (Dynamic TDEE Calculation)** and
**Option 4 (Server-side Data Aggregation)**.

**Justification:**

1. **Dynamic Target:** We use the Mifflin-St Jeor formula combined with the
   user's activity multiplier and goal adjustment (+300 for muscle gain, -500
   for weight loss). By calculating this dynamically using the *latest*
   `UserBodyWeight` record, the system remains perfectly accurate without
   complex state synchronization.
2. **Server-side Aggregation:** We created a `GET /api/calories/summaries`
   endpoint that aggregates the `UserCalorieLog` entries by day and compares
   them to the dynamic target. This provides the frontend with a lightweight,
   ready-to-render data structure for charts.
3. **Rate Limiting:** We implemented a specific `CaloriesPolicy` rate limiter
   on the `POST /api/calories` endpoint to prevent spam, ensuring database
   stability.

## Consequences

* **Positive:** The frontend remains lightweight and fast. The charts render
  instantly. The user's calorie targets automatically adapt as their weight
  fluctuates, providing a premium, intelligent user experience.
* **Negative:** If the `UserBodyWeight` table becomes extremely large,
  fetching the "latest weight" for the TDEE calculation could become slightly
  slower (mitigated by proper database indexing on `UserId` and `Date`).
* **Requirement:** Users *must* have an active goal and a valid height/weight
  set in their profile to use this feature, otherwise the dynamic calculation
  fails. We handle this gracefully via UI prompts guiding them to set up
  their profile.
