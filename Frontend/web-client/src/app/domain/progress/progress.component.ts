import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserGoalsPanelComponent } from './user-goals/user-goals-panel.component';
import { CreateGoalModalComponent } from './create-goal/create-goal-modal.component';
import { UserGoalService } from '../../services/user-goal.service';
import { Observable, map } from 'rxjs';

@Component({
  selector: 'app-progress',
  standalone: true,
  imports: [CommonModule, UserGoalsPanelComponent, CreateGoalModalComponent],
  templateUrl: './progress.component.html',
  styleUrls: ['./progress.component.css']
})
export class Progress {
  activeTab: 'goals' | 'weight' = 'goals';
  showAddGoalModal = false;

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
    } else {
      // Weight logic in the future
      alert('Adding weight is coming soon!');
    }
  }
}
