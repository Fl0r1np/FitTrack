import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { WorkoutPlanService } from '../../../../services/workout-plan.service';
import { ToastService } from '../../../../services/toast.service';
import { ConfirmService } from '../../../../services/confirm.service';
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
    private toastService: ToastService,
    private confirmService: ConfirmService,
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
    this.workoutPlanService.unselectCurrentPlan().subscribe({
      next: () => {
        this.toastService.show('Current plan unselected.', 'info');
        this.loadData();
      }
    });
  }

  onRemoveFavorite(plan: WorkoutPlan) {
    this.workoutPlanService.removeFavoritePlan(plan.id).subscribe({
      next: () => {
        this.toastService.show('Removed from favorites.', 'info');
        this.loadData();
      }
    });
  }

  async onDeleteOwnPlan(plan: WorkoutPlan) {
    const confirmed = await this.confirmService.confirm('Are you sure you want to delete this plan?', 'Delete Plan');
    if (confirmed) {
      this.workoutPlanService.deleteWorkoutPlan(plan.id).subscribe({
        next: () => {
          this.toastService.show('Plan deleted.', 'info');
          this.loadData();
        }
      });
    }
  }

  onSelectPlan(plan: WorkoutPlan) {
    this.workoutPlanService.setCurrentPlan(plan.id).subscribe({
      next: () => {
        this.toastService.show('Plan selected as current.');
        this.loadData();
      }
    });
  }
}
