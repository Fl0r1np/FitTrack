import { UserGoalType } from './user-goal-type.model';
import { UserGoalStatus } from './user-goal-status.model';

export interface UserGoal {
  id: number;
  userId: string;
  goalType: UserGoalType;
  targetWeightKg?: number;
  targetDate: string; // ISO string
  setAt: string; // ISO string
  status: UserGoalStatus;
  achievedAt?: string; // ISO string
  notes?: string;
}
