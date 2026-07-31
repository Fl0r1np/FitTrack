import { Component, EventEmitter, Output, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BodyWeightService } from '../../../../services/body-weight.service';

@Component({
  selector: 'app-add-body-weight',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-body-weight.component.html',
  styleUrls: ['./add-body-weight.component.css']
})
export class AddBodyWeightComponent {
  @Output() close = new EventEmitter<void>();
  @Input() isModal = true;
  
  weightForm: FormGroup;
  isLoading = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private weightService: BodyWeightService
  ) {
    this.weightForm = this.fb.group({
      weightKg: ['', [Validators.required, Validators.min(0.1), Validators.max(500)]],
      notes: ['', [Validators.maxLength(500)]]
    });
  }

  onSubmit() {
    if (this.weightForm.invalid) {
      this.weightForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    const request = this.weightForm.value;

    this.weightService.addWeight(request).subscribe({
      next: () => {
        this.isLoading = false;
        this.close.emit();
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'An error occurred while adding weight record.';
      }
    });
  }

  onCancel() {
    this.close.emit();
  }
}
