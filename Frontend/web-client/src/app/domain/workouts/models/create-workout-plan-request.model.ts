import { WorkoutCategory } from './workout-category.model';

export interface CreateWorkoutPlanRequest {
  name: string;
  description: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}
