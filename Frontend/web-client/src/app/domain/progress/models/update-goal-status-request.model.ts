import { UserGoalStatus } from './user-goal-status.model';

export interface UpdateGoalStatusRequest {
  status: UserGoalStatus;
  notes?: string;
}
