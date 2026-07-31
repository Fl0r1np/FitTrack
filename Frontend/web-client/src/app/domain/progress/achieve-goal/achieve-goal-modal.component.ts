import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { UserGoal, UserGoalStatus } from '../progress.models';
import { UserGoalService } from '../../../services/user-goal.service';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-achieve-goal-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './achieve-goal-modal.component.html',
  styleUrls: ['./achieve-goal-modal.component.css']
})
export class AchieveGoalModalComponent {
  @Input() goalId!: number;
  @Output() close = new EventEmitter<void>();

  achieveForm: FormGroup;
  isLoading = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private userGoalService: UserGoalService
  ) {
    this.achieveForm = this.fb.group({
      notes: ['None', [Validators.maxLength(500)]]
    });
  }

  onCancel() {
    this.close.emit();
  }

  onSubmit() {
    this.errorMessage = '';
    
    if (this.achieveForm.invalid) {
      this.achieveForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    const request = {
      status: UserGoalStatus.Achieved,
      notes: this.achieveForm.value.notes === 'None' ? undefined : this.achieveForm.value.notes
    };

    // If 'None' was left unchanged, let's keep it as is, or pass it. 
    // The requirement says "by default this textarea should contain 'None'".
    request.notes = this.achieveForm.value.notes;

    this.userGoalService.updateGoalStatus(this.goalId, request)
      .pipe(finalize(() => this.isLoading = false))
      .subscribe({
        next: () => this.close.emit(),
        error: (err) => {
          console.error(err);
          this.errorMessage = err.error?.message || (err.error?.errors ? err.error.errors.join(', ') : 'Failed to achieve goal');
        }
      });
  }
}
