import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { UserGoalType } from '../progress.models';
import { UserGoalService } from '../../../services/user-goal.service';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-create-goal-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-goal-modal.component.html',
  styleUrls: ['./create-goal-modal.component.css']
})
export class CreateGoalModalComponent {
  @Output() close = new EventEmitter<void>();

  goalForm: FormGroup;
  goalTypes = Object.values(UserGoalType);
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private userGoalService: UserGoalService
  ) {
    this.goalForm = this.fb.group({
      goalType: [UserGoalType.WeightLoss, Validators.required],
      targetDate: ['', Validators.required],
      targetWeightKg: ['', [Validators.min(0.1), Validators.max(500)]]
    });
  }

  onCancel() {
    this.close.emit();
  }

  onSubmit() {
    if (this.goalForm.invalid) {
      this.goalForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    const request = {
      ...this.goalForm.value,
      targetDate: new Date(this.goalForm.value.targetDate).toISOString()
    };

    this.userGoalService.createGoal(request)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.close.emit(),
        error: (err) => {
          // Toast or error handling could be added here
          console.error(err);
          alert(err.error?.message || 'Failed to create goal');
        }
      });
  }
}
