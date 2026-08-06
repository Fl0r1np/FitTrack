import { Component, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { WorkoutPlanService } from '../../../../services/workout-plan.service';

@Component({
  selector: 'app-create-workout-plan-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-workout-plan-modal.component.html',
  styleUrls: ['./create-workout-plan-modal.component.css']
})
export class CreateWorkoutPlanModalComponent implements OnInit {
  @Output() close = new EventEmitter<void>();
  planForm!: FormGroup;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private workoutPlanService: WorkoutPlanService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.planForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      description: [''],
      category: [0, Validators.required],
      difficultyLevel: [1, [Validators.required, Validators.min(1), Validators.max(5)]],
      isPublic: [false]
    });
  }

  onSubmit() {
    if (this.planForm.invalid) {
      this.planForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.workoutPlanService.createWorkoutPlan(this.planForm.value).subscribe({
      next: (response) => {
        this.isSubmitting = false;
        this.close.emit();
        // Redirect to the draft editor page
        this.router.navigate(['/workouts', response.id]);
      },
      error: () => {
        this.isSubmitting = false;
        alert('Failed to create the workout plan.');
      }
    });
  }

  onClose() {
    this.close.emit();
  }
}
