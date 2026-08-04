import { MuscleGroup } from './muscle-group.model';

export interface Exercise {
  id: number;
  name: string;
  description: string;
  targetMuscleGroup: MuscleGroup;
  difficultyLevel: number;
  imageUrl?: string;
  videoUrl?: string;
}
