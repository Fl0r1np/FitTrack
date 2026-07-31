import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { ConfirmEmail } from './confirm-email';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';

describe('ConfirmEmail', () => {
  let component: ConfirmEmail;
  let fixture: ComponentFixture<ConfirmEmail>;
  let mockAuthService: any;

  beforeEach(async () => {
    mockAuthService = {
      confirmEmail: vi.fn().mockReturnValue(of('Success'))
    };

    await TestBed.configureTestingModule({
      imports: [ConfirmEmail],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        {
          provide: ActivatedRoute,
          useValue: {
            queryParams: of({ userId: '123', code: 'abc' })
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ConfirmEmail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should extract params and call authService on init', () => {
    expect(mockAuthService.confirmEmail).toHaveBeenCalledWith('123', 'abc');
    expect(component.isLoading).toBe(false);
    expect(component.isSuccess).toBe(true);
  });
});
