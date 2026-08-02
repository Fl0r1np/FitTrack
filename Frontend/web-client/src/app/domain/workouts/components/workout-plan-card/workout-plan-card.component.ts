import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WorkoutPlan } from '../../models/workout.model';

@Component({
  selector: 'app-workout-plan-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './workout-plan-card.component.html',
  styleUrls: ['./workout-plan-card.component.css']
})
export class WorkoutPlanCardComponent {
  @Input() plan!: WorkoutPlan;
  
  // Controls which buttons are visible
  @Input() showUse = false;
  @Input() showRemove = false;
  @Input() showSelect = false;
  @Input() showDetails = true;
  @Input() showFavorite = false;
  @Input() showUnfavorite = false;
  @Input() isCurrent = false;
  
  // Custom label for the remove button (e.g. "Unselect", "Remove from Favorites", "Delete")
  @Input() removeLabel = 'Remove';
  
  @Output() onUse = new EventEmitter<WorkoutPlan>();
  @Output() onRemove = new EventEmitter<WorkoutPlan>();
  @Output() onSelect = new EventEmitter<WorkoutPlan>();
  @Output() onDetails = new EventEmitter<WorkoutPlan>();
  @Output() onFavorite = new EventEmitter<WorkoutPlan>();
  @Output() onUnfavorite = new EventEmitter<WorkoutPlan>();

  // Helper method to convert enum value to string if needed
  getCategoryName(category: any): string {
    if (typeof category === 'string') {
      return category.replace(/([A-Z])/g, ' $1').trim();
    }
    const categories = ['Hypertrophy', 'Strength', 'Endurance', 'Weight Loss', 'General Fitness', 'Flexibility'];
    return categories[category as number] || 'Unknown';
  }
}
