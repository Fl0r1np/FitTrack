import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MeTabComponent } from './tabs/me-tab/me-tab.component';
import { PlansTabComponent } from './tabs/plans-tab/plans-tab.component';
import { CreateWorkoutPlanModalComponent } from './modals/create-workout-plan-modal/create-workout-plan-modal.component';

@Component({
  selector: 'app-workouts',
  standalone: true,
  imports: [CommonModule, MeTabComponent, PlansTabComponent, CreateWorkoutPlanModalComponent],
  templateUrl: './workouts.component.html',
  styleUrls: ['./workouts.component.css']
})
export class WorkoutsComponent {
  activeTab: 'me' | 'plans' = 'me';
  showCreateModal = false;

  onAddFabClicked() {
    this.showCreateModal = true;
  }
}
