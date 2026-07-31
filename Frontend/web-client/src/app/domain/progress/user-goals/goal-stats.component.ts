import { Component, Input } from '@angular/core';
import { CommonModule, KeyValuePipe } from '@angular/common';
import { UserGoalStats } from '../progress.models';

@Component({
  selector: 'app-goal-stats',
  standalone: true,
  imports: [CommonModule, KeyValuePipe],
  templateUrl: './goal-stats.component.html',
  styleUrls: ['./goal-stats.component.css']
})
export class GoalStatsComponent {
  @Input() stats: UserGoalStats | null = null;
}
