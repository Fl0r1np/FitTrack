import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { UserService } from './user.service';
import { ConfigService } from './ConfigService';
import { ApiError } from '../domain/auth/auth.models';

describe('UserService', () => {
  let service: UserService;
  let httpMock: HttpTestingController;

  const mockConfigService = {
    apiUrl: 'http://localhost/api'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        UserService,
        { provide: ConfigService, useValue: mockConfigService }
      ]
    });
    service = TestBed.inject(UserService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('resendConfirmationEmail', () => {
    it('should send a POST request to resend confirmation email', () => {
      service.resendConfirmationEmail().subscribe(res => {
        expect(res.message).toBe('Email sent');
      });

      const req = httpMock.expectOne('http://localhost/api/Users/me/resend-confirmation');
      expect(req.request.method).toBe('POST');
      req.flush({ message: 'Email sent' });
    });

    it('should format backend errors correctly', () => {
      service.resendConfirmationEmail().subscribe({
        next: () => expect.fail('should have failed with 400 error'),
        error: (err: ApiError) => {
          expect(err.message).toBe('Email already confirmed');
        }
      });

      const req = httpMock.expectOne('http://localhost/api/Users/me/resend-confirmation');
      req.flush({ message: 'Email already confirmed' }, { status: 400, statusText: 'Bad Request' });
    });
  });

  describe('changePassword', () => {
    it('should send a POST request to change password', () => {
      const payload = { currentPassword: 'Old', newPassword: 'New' };

      service.changePassword(payload).subscribe(res => {
        expect(res.message).toBe('Success');
      });

      const req = httpMock.expectOne('http://localhost/api/Users/me/change-password');
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(payload);
      req.flush({ message: 'Success' });
    });
  });
});
