import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { WorkoutPlanService } from '../../../../services/workout-plan.service';
import { WorkoutPlan, WorkoutPlanDetail } from '../../models/workout.model';
import { WorkoutPlanCardComponent } from '../../components/workout-plan-card/workout-plan-card.component';
import { Observable, forkJoin, of } from 'rxjs';
import { catchError, defaultIfEmpty } from 'rxjs/operators';

@Component({
  selector: 'app-me-tab',
  standalone: true,
  imports: [CommonModule, WorkoutPlanCardComponent],
  templateUrl: './me-tab.component.html',
  styleUrls: ['./me-tab.component.css']
})
export class MeTabComponent implements OnInit {
  currentPlan: WorkoutPlanDetail | null = null;
  favoritePlans: WorkoutPlan[] = [];
  ownPlans: WorkoutPlan[] = [];
  loading = true;

  constructor(
    private workoutPlanService: WorkoutPlanService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData() {
    this.loading = true;
    forkJoin({
      current: this.workoutPlanService.getCurrentPlan().pipe(catchError(() => of(null))),
      favorites: this.workoutPlanService.getFavoritePlans().pipe(catchError(() => of([]))),
      authored: this.workoutPlanService.getAuthoredPlans().pipe(catchError(() => of([])))
    }).pipe(defaultIfEmpty(null)).subscribe({
      next: (result) => {
        if (result) {
          this.currentPlan = result.current;
          this.favoritePlans = result.favorites;
          this.ownPlans = result.authored;
        }
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onDetails(plan: WorkoutPlan) {
    this.router.navigate(['/workouts', plan.id]);
  }

  onUnselectCurrent() {
    this.workoutPlanService.unselectCurrentPlan().subscribe(() => {
      this.currentPlan = null;
      this.cdr.detectChanges();
    });
  }

  onRemoveFavorite(plan: WorkoutPlan) {
    this.workoutPlanService.removeFavoritePlan(plan.id).subscribe(() => {
      this.favoritePlans = this.favoritePlans.filter(p => p.id !== plan.id);
      this.cdr.detectChanges();
    });
  }

  onDeleteOwnPlan(plan: WorkoutPlan) {
    if (confirm('Are you sure you want to delete this plan?')) {
      this.workoutPlanService.deleteWorkoutPlan(plan.id).subscribe(() => {
        this.ownPlans = this.ownPlans.filter(p => p.id !== plan.id);
        // If it was the current plan or in favorites, reload to be safe
        if (this.currentPlan?.id === plan.id || this.favoritePlans.some(p => p.id === plan.id)) {
          this.loadData();
        }
      });
    }
  }

  onSelectPlan(plan: WorkoutPlan) {
    this.workoutPlanService.setCurrentPlan(plan.id).subscribe(() => {
      this.loadData(); // reload to get the newly selected plan
    });
  }
}
