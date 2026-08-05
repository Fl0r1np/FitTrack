import { Exercise } from './exercise.model';

export interface WorkoutDayExercise {
  id: number;
  workoutDayId: number;
  exerciseId: number;
  sets: number;
  setOrder: number;
  reps: number;
  exercise?: Exercise;
}
