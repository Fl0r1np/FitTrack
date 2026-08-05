import { Component, OnInit, inject, OnDestroy, ChangeDetectorRef, HostListener } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormGroup, FormControl, Validators, AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { UserService } from '../../services/user.service';
import { UserInfo, FitnessLevel } from '../auth/models/';
import { Subscription, switchMap, of } from 'rxjs';
import { environment } from '../../../environments/environment';
import { EmailUnconfirmedBannerComponent } from '../../shared/components/email-unconfirmed-banner/email-unconfirmed-banner.component';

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
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, EmailUnconfirmedBannerComponent],
  providers: [DatePipe],
  templateUrl: './settings.html',
  styleUrl: './settings.css'
})
export class Settings implements OnInit, OnDestroy {
  private authService = inject(AuthService);
  private userService = inject(UserService);
  private datePipe = inject(DatePipe);
  private cdr = inject(ChangeDetectorRef);
  private router = inject(Router);

  user: any = {
    id: '',
    profilePictureUrl: '',
    fullName: '',
    gender: '',
    birthDay: '',
    weightKg: 0,
    heightCm: 0,
    fitnessLevel: FitnessLevel.Beginner,
    email: '',
    emailConfirmed: false
  };

  FitnessLevel = FitnessLevel;

  private originalUser: UserInfo | null = null;
  private userSub!: Subscription;

  editingField: string | null = null;
  hasChanges = false;
  isSaving = false;

  selectedProfilePicture: File | null = null;
  localProfilePictureUrl: string | null = null;

  // Email confirmation state
  isResendingEmail = false;
  resendSuccess = false;
  resendError: string | null = null;
  resendCooldownSeconds = 0;
  private cooldownInterval: any = null;

  // Change password state
  showPasswordForm = false;

  // Visibility toggles
  showCurrentPassword = false;
  showNewPassword = false;
  showConfirmPassword = false;

  passwordForm = new FormGroup({
    currentPassword: new FormControl('', [Validators.required]),
    newPassword: new FormControl('', [Validators.required, Validators.minLength(8), passwordStrengthValidator()]),
    confirmNewPassword: new FormControl('', [Validators.required])
  }, { validators: this.passwordMatchValidator });

  isChangingPassword = false;
  passwordError: string | null = null;
  passwordErrors: string[] = [];
  passwordSuccess = false;

  private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const newPassword = control.get('newPassword')?.value;
    const confirmNewPassword = control.get('confirmNewPassword')?.value;
    if (newPassword && confirmNewPassword && newPassword !== confirmNewPassword) {
      return { mismatch: true };
    }
    return null;
  }

  toggleCurrentPasswordVisibility() {
    this.showCurrentPassword = !this.showCurrentPassword;
  }

  toggleNewPasswordVisibility() {
    this.showNewPassword = !this.showNewPassword;
  }

  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  ngOnInit() {
    this.userSub = this.authService.currentUser$.subscribe(currentUser => {
      if (currentUser) {
        if (!this.editingField) {
          this.originalUser = JSON.parse(JSON.stringify(currentUser));
          this.user = { ...this.originalUser };
          if (this.user.birthDay) {
            this.user.birthDay = this.datePipe.transform(this.user.birthDay, 'yyyy-MM-dd') || '';
          }

          if (typeof this.user.fitnessLevel === 'string') {
            const stringVal = this.user.fitnessLevel as string;
            const enumKey = Object.keys(FitnessLevel).find(key => key.toLowerCase() === stringVal.toLowerCase());
            if (enumKey) {
              this.user.fitnessLevel = FitnessLevel[enumKey as keyof typeof FitnessLevel];
              if (this.originalUser) {
                this.originalUser.fitnessLevel = this.user.fitnessLevel;
              }
            }
          }
        } else {
          if (this.originalUser) {
            this.originalUser.profilePictureUrl = currentUser.profilePictureUrl;
          }
          this.user.profilePictureUrl = currentUser.profilePictureUrl;
        }
      }
    });
  }

  ngOnDestroy() {
    if (this.userSub) this.userSub.unsubscribe();
    this.cleanupLocalUrl();
    if (this.cooldownInterval) clearInterval(this.cooldownInterval);
  }

  /** Re-fetch profile when user returns to tab (handles out-of-band email confirmation) */
  @HostListener('window:focus')
  onWindowFocus() {
    if (this.user?.id && !this.user.emailConfirmed) {
      this.authService.fetchProfile(this.user.id).subscribe({ error: () => {} });
    }
  }

  toggleEdit(field: string) {
    this.editingField = this.editingField === field ? null : field;
  }

  onFieldChange() {
    this.hasChanges = true;
  }

  triggerFileUpload() {
    document.getElementById('profilePicInput')?.click();
  }

  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.selectedProfilePicture = file;
      this.cleanupLocalUrl();
      this.localProfilePictureUrl = URL.createObjectURL(file);
      this.hasChanges = true;
    }
  }

  cancel() {
    this.editingField = null;
    this.hasChanges = false;
    this.selectedProfilePicture = null;
    this.cleanupLocalUrl();
    if (this.originalUser) {
      this.user = { ...this.originalUser };
      if (this.user.birthDay) {
        this.user.birthDay = this.datePipe.transform(this.user.birthDay, 'yyyy-MM-dd') || '';
      }
    }
    this.cdr.detectChanges();
  }

  save() {
    if (!this.user.id || this.isSaving) return;
    this.isSaving = true;

    let mappedFitnessLevel = Number(this.user.fitnessLevel);
    if (isNaN(mappedFitnessLevel) && typeof this.user.fitnessLevel === 'string') {
      const stringVal = this.user.fitnessLevel as string;
      const enumKey = Object.keys(FitnessLevel).find(key => key.toLowerCase() === stringVal.toLowerCase());
      if (enumKey) {
        mappedFitnessLevel = FitnessLevel[enumKey as keyof typeof FitnessLevel];
      }
    }

    const payload = {
      fullName: this.user.fullName,
      birthDay: new Date(this.user.birthDay).toISOString(),
      gender: this.user.gender,
      heightCm: Number(this.user.heightCm),
      fitnessLevel: mappedFitnessLevel as FitnessLevel
    };

    this.authService.updateProfile(this.user.id, payload).pipe(
      switchMap(() => {
        if (this.selectedProfilePicture) {
          return this.authService.uploadProfilePicture(this.user.id, this.selectedProfilePicture);
        }
        return of(null);
      })
    ).subscribe({
      next: () => {
        this.isSaving = false;
        this.editingField = null;
        this.hasChanges = false;
        this.selectedProfilePicture = null;
        this.cleanupLocalUrl();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isSaving = false;
        console.error('Failed to save profile', err);
        this.cdr.detectChanges();
      }
    });
  }

  // --- Email Confirmation ---

  confirmEmail() {
    if (this.isResendingEmail || this.resendCooldownSeconds > 0 || this.user.emailConfirmed) return;
    this.isResendingEmail = true;
    this.resendSuccess = false;
    this.resendError = null;

    this.userService.resendConfirmationEmail().subscribe({
      next: () => {
        this.isResendingEmail = false;
        this.resendSuccess = true;
        this.startResendCooldown();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isResendingEmail = false;
        this.resendError = err?.message || 'Failed to send confirmation email. Please try again.';
        this.cdr.detectChanges();
      }
    });
  }

  private startResendCooldown() {
    this.resendCooldownSeconds = 60;
    this.cooldownInterval = setInterval(() => {
      this.resendCooldownSeconds--;
      this.cdr.detectChanges();
      if (this.resendCooldownSeconds <= 0) {
        clearInterval(this.cooldownInterval);
        this.cooldownInterval = null;
      }
    }, 1000);
  }

  // --- Change Password ---

  togglePasswordForm() {
    this.showPasswordForm = !this.showPasswordForm;
    if (!this.showPasswordForm) this.resetPasswordForm();
  }

  cancelPasswordChange() {
    this.showPasswordForm = false;
    this.resetPasswordForm();
  }

  savePasswordChange() {
    if (this.passwordForm.invalid || this.isChangingPassword) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    this.isChangingPassword = true;
    this.passwordError = null;
    this.passwordErrors = [];
    this.passwordSuccess = false;

    const currentPassword = this.passwordForm.get('currentPassword')?.value || '';
    const newPassword = this.passwordForm.get('newPassword')?.value || '';

    this.userService.changePassword({
      currentPassword,
      newPassword
    }).subscribe({
      next: () => {
        this.isChangingPassword = false;
        this.passwordSuccess = true;
        this.cdr.detectChanges();
        setTimeout(() => {
          this.authService.logout();
          this.router.navigate(['/login'], {
            queryParams: { message: 'Password changed successfully. Please log in again.' }
          });
        }, 2000);
      },
      error: (err) => {
        this.isChangingPassword = false;
        this.passwordError = err?.message || 'Failed to change password. Please try again.';
        this.passwordErrors = err?.errors || [];
        this.cdr.detectChanges();
      }
    });
  }

  private resetPasswordForm() {
    this.passwordForm.reset();
    this.showCurrentPassword = false;
    this.showNewPassword = false;
    this.showConfirmPassword = false;
    this.passwordError = null;
    this.passwordErrors = [];
    this.passwordSuccess = false;
    this.isChangingPassword = false;
  }

  private cleanupLocalUrl() {
    if (this.localProfilePictureUrl) {
      URL.revokeObjectURL(this.localProfilePictureUrl);
      this.localProfilePictureUrl = null;
      this.cdr.detectChanges();
    }
  }

  getFitnessLevelText(level: any): string {
    const numLevel = Number(level);
    if (!isNaN(numLevel) && FitnessLevel[numLevel]) return FitnessLevel[numLevel];
    if (typeof level === 'string' && isNaN(numLevel)) return level;
    return 'Unknown';
  }

  getProfilePictureUrl(): string {
    if (this.localProfilePictureUrl) return this.localProfilePictureUrl;
    if (!this.user.profilePictureUrl) return '';
    if (this.user.profilePictureUrl.startsWith('http')) return this.user.profilePictureUrl;
    return `${environment.serverUrl}${this.user.profilePictureUrl}`;
  }
}
