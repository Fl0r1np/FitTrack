import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartType } from 'chart.js';
import { CaloriesService } from '../../../services/calories.service';
import { ToastService } from '../../../services/toast.service';
import { UserGoalService } from '../../../services/user-goal.service';
import { DailyCalorieSummaryResponse } from '../models';
import { catchError, filter, switchMap, tap } from 'rxjs/operators';
import { EMPTY, Observable } from 'rxjs';

@Component({
  selector: 'app-calorie-tracker',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  templateUrl: './calorie-tracker.html',
  styleUrls: ['./calorie-tracker.css']
})
export class CalorieTracker implements OnInit {
  public hasActiveGoal = false;
  public activeGoalType: string | null = null;
  public todaySummary: DailyCalorieSummaryResponse | null = null;
  public chartData: ChartConfiguration['data'] = {
    datasets: [],
    labels: []
  };
  public chartOptions: ChartConfiguration['options'] = {
    responsive: true,
    scales: {
      y: {
        beginAtZero: true
      }
    }
  };
  public chartType: ChartType = 'bar';

  constructor(
    private caloriesService: CaloriesService,
    private userGoalService: UserGoalService,
    private toastService: ToastService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.userGoalService.activeGoal$.subscribe(goal => {
      this.hasActiveGoal = !!goal;
      if (this.hasActiveGoal && goal) {
        this.activeGoalType = goal.goalType;
        this.loadSummaryAndChart();
      }
      this.cdr.detectChanges();
    });
  }

  public refreshData(): void {
    if (this.hasActiveGoal) {
      this.loadSummaryAndChart();
    }
  }

  loadSummaryAndChart(): void {
    this.caloriesService.getTodaySummary().subscribe({
      next: (summary: DailyCalorieSummaryResponse) => {
        this.todaySummary = summary;
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        // If 400 Bad Request is returned due to no active goal, handle gracefully
        if (err.status === 400) {
          this.hasActiveGoal = false;
        } else {
          this.toastService.show("Failed to load today's summary.", 'error');
        }
        this.cdr.detectChanges();
      }
    });

    this.caloriesService.getSummaries(7).subscribe({
      next: (summaries: DailyCalorieSummaryResponse[]) => {
        this.updateChart(summaries);
        this.cdr.detectChanges();
      },
      error: () => {
        this.toastService.show('Failed to load chart data.', 'error');
        this.cdr.detectChanges();
      }
    });
  }

  updateChart(summaries: DailyCalorieSummaryResponse[]): void {
    // Reverse summaries so that chronological order is maintained (oldest to newest)
    const reversed = [...summaries].reverse();

    this.chartData = {
      labels: reversed.map(s => {
        const d = new Date(s.date);
        return `${d.getMonth() + 1}/${d.getDate()}`;
      }),
      datasets: [
        {
          data: reversed.map(s => s.totalCaloriesConsumed),
          label: 'Consumed Calories',
          backgroundColor: reversed.map(s =>
            (s.totalCaloriesConsumed > s.dailyTarget && this.activeGoalType === 'WeightLoss') ? 'rgba(255, 99, 132, 0.7)' : 'rgba(75, 192, 192, 0.7)'
          ),
          borderColor: reversed.map(s =>
            (s.totalCaloriesConsumed > s.dailyTarget && this.activeGoalType === 'WeightLoss') ? 'rgba(255, 99, 132, 1)' : 'rgba(75, 192, 192, 1)'
          ),
          borderWidth: 1
        },
        {
          data: reversed.map(s => s.dailyTarget),
          label: 'Target Calories',
          type: 'line',
          fill: false,
          borderColor: 'rgba(54, 162, 235, 1)',
          tension: 0.1,
          pointRadius: 0
        }
      ]
    };
  }


}
