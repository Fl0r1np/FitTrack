import { UserGoalType } from './user-goal-type.model';

export interface CreateGoalRequest {
  goalType: UserGoalType;
  targetWeightKg?: number;
  targetDate: string; // ISO string
}
