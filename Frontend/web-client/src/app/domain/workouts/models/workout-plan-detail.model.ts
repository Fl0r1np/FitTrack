import { WorkoutPlan } from './workout-plan.model';
import { WorkoutDay } from './workout-day.model';

export interface WorkoutPlanDetail extends WorkoutPlan {
  workoutDays: WorkoutDay[];
}
