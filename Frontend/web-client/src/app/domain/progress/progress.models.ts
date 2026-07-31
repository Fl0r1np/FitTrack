export enum UserGoalType {
  WeightLoss = 'WeightLoss',
  MuscleGain = 'MuscleGain',
  Endurance = 'Endurance',
}

export enum UserGoalStatus {
  Active = 'Active',
  Achieved = 'Achieved',
  Abandoned = 'Abandoned'
}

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

export interface CreateGoalRequest {
  goalType: UserGoalType;
  targetWeightKg?: number;
  targetDate: string; // ISO string
}

export interface UpdateGoalStatusRequest {
  status: UserGoalStatus;
  notes?: string;
}

export interface UserGoalStats {
  totalGoals: number;
  achievedBeforeTarget: number;
  achievedAfterTarget: number;
  inProgress: number;
  onTimeCompletionRate: number;
  goalTypeBreakdown: Record<string, number>;
  estimatedCompletionProgress: number;
}

export interface AddUserWeightRequest {
  weightKg: number;
  notes?: string;
}

export interface BodyWeightRecord {
  weightKg: number;
  recordedAt: string; // ISO string
  notes?: string;
}

export interface BodyWeightStats {
  lowestWeightKg?: number;
  highestWeightKg?: number;
}
