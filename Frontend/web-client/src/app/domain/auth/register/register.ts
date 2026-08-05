import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';
import { ApiError, FitnessLevel } from '../models';
import { CommonModule } from '@angular/common';

function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value) return null;

    const hasUpperCase = /[A-Z]/.test(value);
    const hasLowerCase = /[a-z]/.test(value);
    const hasSpecial = /[^A-Za-z0-9]/.test(value);

    if (!hasUpperCase || !hasLowerCase || !hasSpecial) {
      return { passwordStrength: true };
    }
    return null;
  };
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [RouterLink, ReactiveFormsModule, CommonModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  registerForm: FormGroup;
  showPassword = false;
  showConfirmPassword = false;
  isLoading = false;
  apiError: ApiError | null = null;
  FitnessLevel = FitnessLevel;

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  constructor() {
    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8), passwordStrengthValidator()]],
      confirmPassword: ['', [Validators.required]],
      gender: ['', [Validators.required]],
      weightKg: ['', [Validators.required, Validators.min(1)]],
      heightCm: ['', [Validators.required, Validators.min(1)]],
      fitnessLevel: ['', [Validators.required]],
      birthDay: ['', [Validators.required]]
    }, { validators: this.passwordMatchValidator });
  }

  // Custom validator for password matching
  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;
    if (password && confirmPassword && password !== confirmPassword) {
      return { passwordMismatch: true };
    }
    return null;
  }

  togglePasswordVisibility() { this.showPassword = !this.showPassword; }
  toggleConfirmPasswordVisibility() { this.showConfirmPassword = !this.showConfirmPassword; }

  setGender(gender: string) {
    this.registerForm.get('gender')?.setValue(gender);
    this.registerForm.get('gender')?.markAsTouched();
  }

  onSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.apiError = null;

    // Convert string inputs to correct types
    const formValue = { ...this.registerForm.value };
    formValue.weightKg = Number(formValue.weightKg);
    formValue.heightCm = Number(formValue.heightCm);
    formValue.fitnessLevel = Number(formValue.fitnessLevel);

    // Convert birthday to ISO string for the backend
    const dateObj = new Date(formValue.birthDay);
    formValue.birthDay = dateObj.toISOString();

    // Remove confirmPassword as it shouldn't be sent to backend
    delete formValue.confirmPassword;

    this.authService.register(formValue).subscribe({
      next: (user) => {
        this.isLoading = false;
        this.cdr.detectChanges();
        this.router.navigate(['/dashboard']);
      },
      error: (err: ApiError) => {
        this.isLoading = false;
        this.apiError = err;
        this.cdr.detectChanges();
      }
    });
  }
}
