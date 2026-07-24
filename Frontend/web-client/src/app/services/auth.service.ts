import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, map, tap, throwError } from 'rxjs';
import { ApiError, LoginRequest, UserInfo } from '../domain/auth/auth.models';
import { ConfigService } from './ConfigService';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private configService = inject(ConfigService);
  
  private apiUrl = `${this.configService.apiUrl}/Auth`;
  
  // BehaviorSubject to hold the current user state across the app
  private currentUserSubject = new BehaviorSubject<UserInfo | null>(this.getStoredUser());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor() { }

  /**
   * Performs the login API request
   */
  login(credentials: LoginRequest): Observable<UserInfo> {
    return this.http.post<UserInfo>(`${this.apiUrl}/login`, credentials).pipe(
      tap(user => {
        localStorage.setItem('currentUser', JSON.stringify(user));
        this.currentUserSubject.next(user);
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Performs the registration API request
   */
  register(credentials: any): Observable<UserInfo> {
    return this.http.post<UserInfo>(`${this.apiUrl}/register`, credentials).pipe(
      tap(user => {
        // Since backend logs user in automatically and returns UserInfo, we do exactly what login does
        localStorage.setItem('currentUser', JSON.stringify(user));
        this.currentUserSubject.next(user);
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Requests a password reset link
   */
  forgotPassword(email: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/forgot-password`, { email }).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Resets the user's password with the code from their email
   */
  resetPassword(payload: { email: string, resetCode: string, newPassword: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/reset-password`, payload).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Logs out the user by clearing local storage and emitting null
   */
  logout() {
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
  }

  /**
   * Retrieves the stored user from local storage
   */
  private getStoredUser(): UserInfo | null {
    const userJson = localStorage.getItem('currentUser');
    if (userJson) {
      try {
        return JSON.parse(userJson);
      } catch (e) {
        return null;
      }
    }
    return null;
  }

  /**
   * Handles API errors and standardizes them into our ApiError interface
   */
  private handleError(error: HttpErrorResponse) {
    let apiError: ApiError = {
      message: 'An unknown error occurred.',
      errors: []
    };

    if (error.error instanceof ErrorEvent) {
      // Client-side or network error
      apiError.message = error.error.message;
    } else if (error.error && error.error.message) {
      // Backend returned our standard ApiError format
      apiError = {
        message: error.error.message,
        errors: error.error.errors || []
      };
    } else {
      // Fallback for other HTTP errors
      apiError.message = `Server returned code: ${error.status}, error message is: ${error.message}`;
    }

    return throwError(() => apiError);
  }
}
