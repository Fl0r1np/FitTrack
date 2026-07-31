import { ChangeDetectorRef, Component, EventEmitter, inject, Output } from '@angular/core';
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
  errorMessage = '';
  private cdr = inject(ChangeDetectorRef);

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
    this.errorMessage = '';
    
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
          console.error(err);
          this.errorMessage = (err.error?.errors ? err.error.errors.join(', ') : 'Failed to create goal') || err.error?.message;
          this.isLoading = false;
          this.cdr.detectChanges();
        }
      });
  }
}
