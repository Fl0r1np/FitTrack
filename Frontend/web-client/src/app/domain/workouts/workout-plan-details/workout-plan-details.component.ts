import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { WorkoutPlanService } from '../../../services/workout-plan.service';
import { ExerciseService } from '../../../services/exercise.service';
import { AuthService } from '../../../services/auth.service';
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
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.planId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadPlan();

    this.exerciseService.getPublicExercises().subscribe(ex => this.exercises = ex);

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
    this.workoutPlanService.getWorkoutPlan(this.planId).subscribe(p => {
      this.plan = p;
      const currentUserId = this.authService.getUserId();
      this.isOwner = p.authorId === currentUserId;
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
  }

  saveBaseInfo() {
    if (this.baseForm.invalid) return;
    this.workoutPlanService.updateWorkoutPlan(this.planId, this.baseForm.value).subscribe(() => {
      this.isEditingBase = false;
      this.loadPlan();
    });
  }

  // --- Days ---
  saveDay() {
    if (this.dayForm.invalid) return;
    this.workoutPlanService.addWorkoutDay(this.planId, this.dayForm.value).subscribe(() => {
      this.showAddDayForm = false;
      this.dayForm.reset({ dayOfWeek: 1 });
      this.loadPlan();
    });
  }

  deleteDay(dayId: number) {
    if (confirm('Are you sure you want to remove this day?')) {
      this.workoutPlanService.deleteWorkoutDay(this.planId, dayId).subscribe(() => {
        this.loadPlan();
      });
    }
  }

  // --- Exercises ---
  openAddExercise(dayId: number) {
    this.addingExerciseToDayId = dayId;
    this.exerciseForm.reset({ sets: 3, reps: 10, setOrder: 1 });
  }

  saveExercise(dayId: number) {
    if (this.exerciseForm.invalid) return;
    this.workoutPlanService.addExerciseToDay(this.planId, dayId, this.exerciseForm.value).subscribe(() => {
      this.addingExerciseToDayId = null;
      this.loadPlan();
    });
  }

  deleteExercise(dayId: number, exerciseId: number) {
    this.workoutPlanService.deleteExerciseFromDay(this.planId, dayId, exerciseId).subscribe(() => {
      this.loadPlan();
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
}
