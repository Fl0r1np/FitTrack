export interface UserGoalStats {
  totalGoals: number;
  achievedBeforeTarget: number;
  achievedAfterTarget: number;
  inProgress: number;
  onTimeCompletionRate: number;
  goalTypeBreakdown: Record<string, number>;
  estimatedCompletionProgress: number;
}
