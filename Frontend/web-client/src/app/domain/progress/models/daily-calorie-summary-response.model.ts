export interface DailyCalorieSummaryResponse {
  date: string;
  totalCaloriesConsumed: number;
  dailyTarget: number;
  percentageOfTarget: number;
  feedbackMessage: string;
  hasEntries: boolean;
}
