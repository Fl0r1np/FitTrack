export enum WorkoutCategory {
  Hypertrophy = 0,
  Strength = 1,
  Endurance = 2,
  WeightLoss = 3,
  GeneralFitness = 4,
  Flexibility = 5
}

export enum MuscleGroup {
  Chest = 0,
  Back = 1,
  Legs = 2,
  Arms = 3,
  Shoulders = 4,
  Core = 5,
  FullBody = 6,
  Cardio = 7
}

export interface Exercise {
  id: number;
  name: string;
  description: string;
  targetMuscleGroup: MuscleGroup;
  difficultyLevel: number;
  imageUrl?: string;
  videoUrl?: string;
}

export interface WorkoutDayExercise {
  id: number;
  workoutDayId: number;
  exerciseId: number;
  sets: number;
  setOrder: number;
  reps: number;
  exercise?: Exercise;
}

export interface WorkoutDay {
  id: number;
  workoutPlanId: number;
  name: string;
  dayOfWeek: number;
  exercises: WorkoutDayExercise[];
}

export interface WorkoutPlan {
  id: number;
  name: string;
  description: string;
  authorId: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}

export interface WorkoutPlanDetail extends WorkoutPlan {
  workoutDays: WorkoutDay[];
}

export interface CreateWorkoutPlanRequest {
  name: string;
  description: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}

export interface CreateWorkoutDayRequest {
  name: string;
  dayOfWeek: number;
}

export interface AddExerciseToDayRequest {
  exerciseId: number;
  sets: number;
  setOrder: number;
  reps: number;
}

export interface UpdateWorkoutPlanRequest {
  name: string;
  description: string;
  category: WorkoutCategory;
  difficultyLevel: number;
  isPublic: boolean;
}
