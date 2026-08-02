import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { WorkoutPlanService } from '../../../../services/workout-plan.service';
import { ToastService } from '../../../../services/toast.service';
import { WorkoutPlan } from '../../models/workout.model';
import { WorkoutPlanCardComponent } from '../../components/workout-plan-card/workout-plan-card.component';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

@Component({
  selector: 'app-plans-tab',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, WorkoutPlanCardComponent],
  templateUrl: './plans-tab.component.html',
  styleUrls: ['./plans-tab.component.css']
})
export class PlansTabComponent implements OnInit {
  plans: WorkoutPlan[] = [];
  searchForm: FormGroup;
  loading = false;
  favoritePlanIds: Set<number> = new Set();
  currentPlanId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private workoutPlanService: WorkoutPlanService,
    private toastService: ToastService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.searchForm = this.fb.group({
      searchTerm: [''],
      category: [''],
      dayOfWeek: [''],
      sortByDifficultyDesc: [false]
    });
  }

  ngOnInit(): void {
    this.loadUserContext();
    this.loadPlans();

    // Listen to changes in the form to auto-search
    this.searchForm.valueChanges.pipe(
      debounceTime(400),
      distinctUntilChanged()
    ).subscribe(() => {
      this.loadPlans();
    });
  }

  loadUserContext() {
    this.workoutPlanService.getFavoritePlans().subscribe({
      next: (favs) => {
        this.favoritePlanIds = new Set(favs.map(f => f.id));
        this.cdr.detectChanges();
      }
    });
    this.workoutPlanService.getCurrentPlan().subscribe({
      next: (plan) => {
        if (plan) {
          this.currentPlanId = plan.id;
        }
        this.cdr.detectChanges();
      }
    });
  }

  loadPlans() {
    this.loading = true;
    const formVal = this.searchForm.value;
    const cat = formVal.category !== '' ? Number(formVal.category) : undefined;
    const day = formVal.dayOfWeek !== '' ? Number(formVal.dayOfWeek) : undefined;

    this.workoutPlanService.searchPublicPlans(
      formVal.searchTerm || undefined,
      cat,
      undefined,
      day,
      formVal.sortByDifficultyDesc
    ).subscribe({
      next: (data) => {
        this.plans = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  onUsePlan(plan: WorkoutPlan) {
    this.workoutPlanService.setCurrentPlan(plan.id).subscribe(() => {
      this.currentPlanId = plan.id;
      this.toastService.show('Plan is now set as your current plan!');
      this.cdr.detectChanges();
    });
  }

  onFavoritePlan(plan: WorkoutPlan) {
    this.workoutPlanService.addFavoritePlan(plan.id).subscribe(() => {
      this.favoritePlanIds.add(plan.id);
      this.toastService.show('Plan added to favorites!');
      this.cdr.detectChanges();
    });
  }

  onUnfavoritePlan(plan: WorkoutPlan) {
    this.workoutPlanService.removeFavoritePlan(plan.id).subscribe(() => {
      this.favoritePlanIds.delete(plan.id);
      this.toastService.show('Plan removed from favorites.', 'info');
      this.cdr.detectChanges();
    });
  }

  onDetails(plan: WorkoutPlan) {
    this.router.navigate(['/workouts', plan.id]);
  }
}
