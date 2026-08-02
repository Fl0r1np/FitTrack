import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { WorkoutPlanService } from '../../../services/workout-plan.service';
import { ExerciseService } from '../../../services/exercise.service';
import { AuthService } from '../../../services/auth.service';
import { ToastService } from '../../../services/toast.service';
import { ConfirmService } from '../../../services/confirm.service';
import { WorkoutPlanDetail, Exercise } from '../models/workout.model';

@Component({
  selector: 'app-workout-plan-details',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './workout-plan-details.component.html',
  styleUrls: ['./workout-plan-details.component.css']
})
export class WorkoutPlanDetailsComponent implements OnInit {
  planId!: number;
  plan: WorkoutPlanDetail | null = null;
  exercises: Exercise[] = [];
  
  loading = true;
  errorMsg: string | null = null;

  isOwner = false;
  isEditingBase = false;
  baseForm!: FormGroup;

  // New Day form
  showAddDayForm = false;
  dayForm!: FormGroup;

  // New Exercise form state
  addingExerciseToDayId: number | null = null;
  exerciseForm!: FormGroup;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private workoutPlanService: WorkoutPlanService,
    private exerciseService: ExerciseService,
    private authService: AuthService,
    private toastService: ToastService,
    private confirmService: ConfirmService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.planId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadPlan();

    this.exerciseService.getPublicExercises().subscribe({
      next: ex => {
        this.exercises = ex;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to load public exercises', err);
        this.cdr.detectChanges();
      }
    });

    this.baseForm = this.fb.group({
      name: ['', Validators.required],
      description: [''],
      category: [0, Validators.required],
      difficultyLevel: [1, [Validators.required, Validators.min(1), Validators.max(5)]],
      isPublic: [false]
    });

    this.dayForm = this.fb.group({
      name: ['', Validators.required],
      dayOfWeek: [1, Validators.required]
    });

    this.exerciseForm = this.fb.group({
      exerciseId: ['', Validators.required],
      sets: [3, [Validators.required, Validators.min(1)]],
      reps: [10, [Validators.required, Validators.min(1)]],
      setOrder: [1, [Validators.required, Validators.min(1)]]
    });
  }

  loadPlan() {
    this.loading = true;
    this.errorMsg = null;
    this.workoutPlanService.getWorkoutPlan(this.planId).subscribe({
      next: p => {
        this.plan = p;
        const currentUserId = this.authService.getUserId();
        this.isOwner = p.authorId === currentUserId;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to load plan', err);
        this.errorMsg = 'Failed to load the workout plan. Please try again.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // --- Base Info Editing ---
  editBaseInfo() {
    if (!this.plan) return;
    this.baseForm.patchValue({
      name: this.plan.name,
      description: this.plan.description,
      category: this.plan.category,
      difficultyLevel: this.plan.difficultyLevel,
      isPublic: this.plan.isPublic
    });
    this.isEditingBase = true;
    this.cdr.detectChanges();
  }

  saveBaseInfo() {
    if (this.baseForm.invalid) return;
    this.workoutPlanService.updateWorkoutPlan(this.planId, this.baseForm.value).subscribe({
      next: () => {
        this.plan = { ...this.plan!, ...this.baseForm.value };
        this.isEditingBase = false;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Update failed', err);
        this.cdr.detectChanges();
      }
    });
  }

  // --- Days ---
  saveDay() {
    if (this.dayForm.invalid || !this.plan) return;
    this.workoutPlanService.addWorkoutDay(this.plan.id, this.dayForm.value).subscribe({
      next: () => {
        this.loadPlan();
        this.showAddDayForm = false;
        this.dayForm.reset({ dayOfWeek: 1 });
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to add day', err);
        this.cdr.detectChanges();
      }
    });
  }

  async deleteDay(dayId: number) {
    if (!this.plan) return;
    const confirmed = await this.confirmService.confirm('Are you sure you want to delete this day?', 'Delete Day');
    if (!confirmed) return;
    
    this.workoutPlanService.deleteWorkoutDay(this.plan.id, dayId).subscribe({
      next: () => {
        this.loadPlan();
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to delete day', err);
        this.cdr.detectChanges();
      }
    });
  }

  // --- Exercises ---
  openAddExercise(dayId: number) {
    this.addingExerciseToDayId = dayId;
    this.exerciseForm.reset({ sets: 3, reps: 10, setOrder: 1 });
    this.cdr.detectChanges();
  }

  saveExercise(dayId: number) {
    if (this.exerciseForm.invalid || !this.plan) return;
    this.workoutPlanService.addExerciseToDay(this.plan.id, dayId, this.exerciseForm.value).subscribe({
      next: () => {
        this.loadPlan();
        this.addingExerciseToDayId = null;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to add exercise', err);
        this.cdr.detectChanges();
      }
    });
  }

  async deleteExercise(dayId: number, exerciseId: number) {
    if (!this.plan) return;
    const confirmed = await this.confirmService.confirm('Remove this exercise?', 'Delete Exercise');
    if (!confirmed) return;

    this.workoutPlanService.deleteExerciseFromDay(this.plan.id, dayId, exerciseId).subscribe({
      next: () => {
        this.loadPlan();
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Failed to remove exercise', err);
        this.cdr.detectChanges();
      }
    });
  }

  // --- Helper Methods ---
  goBack() {
    this.router.navigate(['/workouts']);
  }

  getDayName(day: number): string {
    const days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    return days[day] || 'Unknown';
  }

  getCategoryName(category: any): string {
    if (typeof category === 'string') {
      return category.replace(/([A-Z])/g, ' $1').trim();
    }
    const categories = ['Hypertrophy', 'Strength', 'Endurance', 'Weight Loss', 'General Fitness', 'Flexibility'];
    return categories[category as number] || 'Unknown';
  }
}
