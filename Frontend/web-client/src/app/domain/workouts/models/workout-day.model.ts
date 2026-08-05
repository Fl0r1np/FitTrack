import { WorkoutDayExercise } from './workout-day-exercise.model';

export interface WorkoutDay {
  id: number;
  workoutPlanId: number;
  name: string;
  dayOfWeek: number;
  exercises: WorkoutDayExercise[];
}
