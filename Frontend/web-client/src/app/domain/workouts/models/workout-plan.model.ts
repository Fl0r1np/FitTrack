import { WorkoutCategory } from './workout-category.model';

export interface WorkoutPlan {
  id: number;
  name: string;
  description: string;
  authorId: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}
