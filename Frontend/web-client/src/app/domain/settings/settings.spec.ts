import { ComponentFixture, TestBed, fakeAsync, tick } from '@angular/core/testing';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { Settings } from './settings';
import { AuthService } from '../../services/auth.service';
import { UserService } from '../../services/user.service';
import { of, throwError } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { FitnessLevel } from '../auth/auth.models';

import { provideRouter } from '@angular/router';

describe('Settings', () => {
  let component: Settings;
  let fixture: ComponentFixture<Settings>;
  let mockAuthService: any;
  let mockUserService: any;

  beforeEach(async () => {
    mockAuthService = {
      currentUser$: of({
        id: '123',
        email: 'test@example.com',
        fullName: 'Test User',
        emailConfirmed: false,
        fitnessLevel: FitnessLevel.Beginner
      }),
      updateProfile: vi.fn().mockReturnValue(of({})),
      logout: vi.fn()
    };

    mockUserService = {
      resendConfirmationEmail: vi.fn().mockReturnValue(of({ message: 'Success' })),
      changePassword: vi.fn().mockReturnValue(of({ message: 'Success' }))
    };

    await TestBed.configureTestingModule({
      imports: [Settings, FormsModule],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        { provide: UserService, useValue: mockUserService },
        DatePipe,
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Settings);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('Email Confirmation', () => {
    it('should call resendConfirmationEmail when confirmEmail is clicked', () => {
      component.confirmEmail();
      expect(mockUserService.resendConfirmationEmail).toHaveBeenCalled();
      expect(component.resendSuccess).toBe(true);
      expect(component.isResendingEmail).toBe(false);
    });

    it('should handle resend error properly', () => {
      mockUserService.resendConfirmationEmail.mockReturnValue(throwError(() => ({ message: 'Error' })));
      component.confirmEmail();
      expect(component.resendError).toBe('Error');
      expect(component.resendSuccess).toBe(false);
    });
  });

  describe('Change Password', () => {
    it('should validate password mismatch correctly', () => {
      component.passwordForm.patchValue({
        newPassword: 'password123',
        confirmNewPassword: 'password1234'
      });
      // The mismatch validator is at the form group level
      expect(component.passwordForm.errors?.['mismatch']).toBe(true);
      
      component.passwordForm.patchValue({
        confirmNewPassword: 'password123'
      });
      // Form should be revalidated and mismatch should be gone
      expect(component.passwordForm.errors?.['mismatch']).toBeUndefined();
    });

    it('should call changePassword when form is valid and save is clicked', async () => {
      vi.useFakeTimers();
      
      component.passwordForm.patchValue({
        currentPassword: 'OldPassword123!',
        newPassword: 'NewPassword123!',
        confirmNewPassword: 'NewPassword123!'
      });
      
      component.savePasswordChange();
      
      expect(mockUserService.changePassword).toHaveBeenCalledWith({
        currentPassword: 'OldPassword123!',
        newPassword: 'NewPassword123!'
      });
      expect(component.passwordSuccess).toBe(true);
      
      // Simulate timeout for logout redirect
      vi.advanceTimersByTime(2000);
      expect(mockAuthService.logout).toHaveBeenCalled();
      
      vi.useRealTimers();
    });

    it('should show error when changePassword fails', () => {
      mockUserService.changePassword.mockReturnValue(throwError(() => ({ message: 'Wrong password' })));
      
      component.passwordForm.patchValue({
        currentPassword: 'OldPassword123!',
        newPassword: 'NewPassword123!',
        confirmNewPassword: 'NewPassword123!'
      });
      
      component.savePasswordChange();
      
      expect(component.passwordError).toBe('Wrong password');
    });
  });
});
