import { WorkoutCategory } from './workout-category.model';

export interface UpdateWorkoutPlanRequest {
  name: string;
  description: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}
