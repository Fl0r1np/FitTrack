import { Component, OnInit, OnDestroy, Input } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { UserGoalService } from '../../../services/user-goal.service';
import { GoalStatsComponent } from '../goal-stats/goal-stats.component';
import { AchieveGoalModalComponent } from '../achieve-goal/achieve-goal-modal.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-user-goals-panel',
  standalone: true,
  imports: [CommonModule, DatePipe, GoalStatsComponent, AchieveGoalModalComponent],
  templateUrl: './user-goals-panel.component.html',
  styleUrls: ['./user-goals-panel.component.css']
})
export class UserGoalsPanelComponent implements OnInit, OnDestroy {
  showAchieveModal = false;
  private subs = new Subscription();

  constructor(public userGoalService: UserGoalService) {}

  ngOnInit() {
    this.subs.add(this.userGoalService.loadActiveGoal().subscribe());
    this.subs.add(this.userGoalService.loadStats().subscribe());
    this.subs.add(this.userGoalService.loadCompletedGoals().subscribe());
  }

  ngOnDestroy() {
    this.subs.unsubscribe();
  }
}
