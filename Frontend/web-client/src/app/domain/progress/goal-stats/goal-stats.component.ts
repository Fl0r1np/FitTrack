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

  get pieChartGradient(): string {
    if (!this.stats || !this.stats.goalTypeBreakdown || this.stats.totalGoals === 0) return '';
    
    let currentAngle = 0;
    const gradients = [];
    const colors = ['#34d399', '#3b82f6', '#c084fc', '#f59e0b', '#ef4444'];
    let i = 0;

    for (const count of Object.values(this.stats.goalTypeBreakdown)) {
      if (count === 0) continue;
      const percentage = (count / this.stats.totalGoals) * 100;
      const nextAngle = currentAngle + percentage;
      gradients.push(`${colors[i % colors.length]} ${currentAngle}% ${nextAngle}%`);
      currentAngle = nextAngle;
      i++;
    }

    return `conic-gradient(${gradients.join(', ')})`;
  }

  get pieChartLegend() {
    if (!this.stats || !this.stats.goalTypeBreakdown) return [];
    const colors = ['#34d399', '#3b82f6', '#c084fc', '#f59e0b', '#ef4444'];
    let i = 0;
    const legend = [];
    for (const [type, count] of Object.entries(this.stats.goalTypeBreakdown)) {
      if (count > 0) {
        legend.push({ 
          type: type.replace(/([A-Z])/g, ' $1').trim(), // Add space before capital letters
          count, 
          color: colors[i % colors.length], 
          percentage: Math.round((count / this.stats.totalGoals) * 100) 
        });
        i++;
      }
    }
    return legend;
  }
}
