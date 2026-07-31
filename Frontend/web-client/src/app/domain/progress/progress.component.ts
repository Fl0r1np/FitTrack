import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserGoalsPanelComponent } from './user-goals/user-goals-panel.component';
import { CreateGoalModalComponent } from './create-goal/create-goal-modal.component';
import { AddBodyWeightComponent } from './weight/add-body-weight/add-body-weight.component';
import { CurrentBodyWeightComponent } from './weight/current-body-weight/current-body-weight.component';
import { BodyWeightAnalysisComponent } from './weight/body-weight-analysis/body-weight-analysis.component';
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
    BodyWeightAnalysisComponent
  ],
  templateUrl: './progress.component.html',
  styleUrls: ['./progress.component.css']
})
export class Progress {
  activeTab: 'goals' | 'weight' = 'goals';
  showAddGoalModal = false;
  showAddWeightModal = false;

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
    }
  }
}
