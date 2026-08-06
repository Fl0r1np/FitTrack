import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CaloriesService } from '../../../../services/calories.service';
import { ToastService } from '../../../../services/toast.service';

@Component({
  selector: 'app-add-calorie-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-calorie-modal.component.html',
  styleUrls: ['./add-calorie-modal.component.css']
})
export class AddCalorieModalComponent {
  @Output() close = new EventEmitter<boolean>();

  calorieForm: FormGroup;
  isSubmitting = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private caloriesService: CaloriesService,
    private toastService: ToastService
  ) {
    this.calorieForm = this.fb.group({
      caloriesKcal: ['', [Validators.required, Validators.min(1), Validators.max(10000)]],
      notes: ['', [Validators.maxLength(500)]]
    });
  }

  onSubmit(): void {
    if (this.calorieForm.invalid || this.isSubmitting) return;

    this.isSubmitting = true;
    this.errorMessage = '';

    const request = {
      caloriesKcal: this.calorieForm.value.caloriesKcal,
      notes: this.calorieForm.value.notes
    };

    this.caloriesService.addCalorieLog(request).subscribe({
      next: () => {
        this.toastService.show('Calories logged successfully!', 'success');
        this.isSubmitting = false;
        this.close.emit(true);
      },
      error: (err: any) => {
        this.isSubmitting = false;
        this.errorMessage = err.error?.message || 'Failed to log calories.';
      }
    });
  }

  onCancel(): void {
    this.close.emit(false);
  }
}
