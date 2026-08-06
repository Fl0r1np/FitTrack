import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserGoalsPanelComponent } from './user-goals/user-goals-panel.component';
import { CreateGoalModalComponent } from './create-goal/create-goal-modal.component';
import { AddBodyWeightComponent } from './weight/add-body-weight/add-body-weight.component';
import { CurrentBodyWeightComponent } from './weight/current-body-weight/current-body-weight.component';
import { BodyWeightAnalysisComponent } from './weight/body-weight-analysis/body-weight-analysis.component';
import { CalorieTracker } from './calorie-tracker/calorie-tracker';
import { AddCalorieModalComponent } from './calorie-tracker/add-calorie-modal/add-calorie-modal.component';
import { UserGoalService } from '../../services/user-goal.service';
import { Observable, map } from 'rxjs';

@Component({
  selector: 'app-progress',
  standalone: true,
  imports: [
    CommonModule,
    UserGoalsPanelComponent,
    CreateGoalModalComponent,
    AddBodyWeightComponent,
    CurrentBodyWeightComponent,
    CurrentBodyWeightComponent,
    BodyWeightAnalysisComponent,
    CalorieTracker,
    AddCalorieModalComponent
  ],
  templateUrl: './progress.component.html',
  styleUrls: ['./progress.component.css']
})
export class Progress {
  @ViewChild(CalorieTracker) calorieTracker!: CalorieTracker;

  activeTab: 'goals' | 'weight' | 'calories' = 'goals';
  showAddGoalModal = false;
  showAddWeightModal = false;
  showAddCalorieModal = false;

  hasActiveGoal$: Observable<boolean>;

  constructor(private userGoalService: UserGoalService) {
    this.hasActiveGoal$ = this.userGoalService.activeGoal$.pipe(
      map(goal => !!goal)
    );
  }

  onAddFabClicked() {
    if (this.activeTab === 'goals') {
      // Check if we can add
      this.hasActiveGoal$.subscribe(hasGoal => {
        if (!hasGoal) {
          this.showAddGoalModal = true;
        }
      }).unsubscribe();
    } else if (this.activeTab === 'weight') {
      this.showAddWeightModal = true;
    } else if (this.activeTab === 'calories') {
      this.showAddCalorieModal = true;
    }
  }

  onAddCalorieModalClosed(success: boolean) {
    this.showAddCalorieModal = false;
    if (success && this.calorieTracker) {
      this.calorieTracker.refreshData();
    }
  }
}
