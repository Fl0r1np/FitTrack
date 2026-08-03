import { SuggestedExercise } from './suggested-exercise.model';

export interface ParsedChatResponse {
  message: string;
  suggestedWorkout?: SuggestedExercise[];
}
