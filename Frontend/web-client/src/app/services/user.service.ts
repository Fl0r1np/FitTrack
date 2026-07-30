import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { ApiError } from '../domain/auth/auth.models';
import { ConfigService } from './ConfigService';

export interface ChangePasswordPayload {
  currentPassword: string;
  newPassword: string;
}

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private http = inject(HttpClient);
  private configService = inject(ConfigService);

  private get usersApiUrl(): string {
    return `${this.configService.apiUrl}/Users`;
  }

  /**
   * Resends the email confirmation link to the currently authenticated user.
   */
  resendConfirmationEmail(): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.usersApiUrl}/me/resend-confirmation`, {}).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Changes the password for the currently authenticated user.
   * Sends only currentPassword and newPassword — confirmNewPassword is frontend-only.
   */
  changePassword(payload: ChangePasswordPayload): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.usersApiUrl}/me/change-password`, payload).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse) {
    let apiError: ApiError = {
      message: 'An unknown error occurred.',
      errors: []
    };

    if (error.error instanceof ErrorEvent) {
      apiError.message = error.error.message;
    } else if (error.error && error.error.message) {
      apiError = {
        message: error.error.message,
        errors: error.error.errors || []
      };
    } else {
      apiError.message = `Server returned code: ${error.status}, error message is: ${error.message}`;
    }

    return throwError(() => apiError);
  }
}
