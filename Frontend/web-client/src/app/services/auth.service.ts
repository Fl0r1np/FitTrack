import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, map, tap, throwError } from 'rxjs';
import { ApiError, LoginRequest, UserInfo, AuthResponse } from '../domain/auth/models';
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

  public getUserId(): string {
    return this.currentUserSubject.value?.id || '';
  }

  /**
   * Performs the login API request
   */
  login(credentials: LoginRequest): Observable<UserInfo> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('currentUser', JSON.stringify(response.user));
        this.currentUserSubject.next(response.user);
      }),
      map(response => response.user),
      catchError(this.handleError)
    );
  }

  /**
   * Performs the registration API request
   */
  register(credentials: any): Observable<UserInfo> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, credentials).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('currentUser', JSON.stringify(response.user));
        this.currentUserSubject.next(response.user);
      }),
      map(response => response.user),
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
   * Confirms the user's email address by forwarding the code to the Identity API.
   * Identity maps this endpoint to the root, not /api/Auth.
   */
  confirmEmail(userId: string, code: string): Observable<any> {
    const serverUrl = this.configService.apiUrl.replace('/api', '');
    return this.http.get(`${serverUrl}/confirmEmail?userId=${encodeURIComponent(userId)}&code=${encodeURIComponent(code)}`, { responseType: 'text' }).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Logs out the user by clearing local storage and emitting null
   */
  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('currentUser');
    localStorage.removeItem('joey_chat_history'); // Clear chat history on logout
    this.currentUserSubject.next(null);
  }

  /**
   * Fetches the user profile details and updates the local state
   */
  fetchProfile(userId: string): Observable<UserInfo> {
    const usersApiUrl = `${this.configService.apiUrl}/Users/${userId}`;
    return this.http.get<UserInfo>(usersApiUrl).pipe(
      tap(user => {
        localStorage.setItem('currentUser', JSON.stringify(user));
        this.currentUserSubject.next(user);
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Updates the user profile details
   */
  updateProfile(userId: string, payload: any): Observable<UserInfo> {
    const usersApiUrl = `${this.configService.apiUrl}/Users/${userId}`;
    return this.http.put<UserInfo>(usersApiUrl, payload).pipe(
      tap(user => {
        localStorage.setItem('currentUser', JSON.stringify(user));
        this.currentUserSubject.next(user);
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Uploads a new profile picture
   */
  uploadProfilePicture(userId: string, file: File): Observable<{ profilePictureUrl: string }> {
    const formData = new FormData();
    formData.append('file', file);
    const usersApiUrl = `${this.configService.apiUrl}/Users/${userId}/profile-picture`;
    return this.http.post<{ profilePictureUrl: string }>(usersApiUrl, formData).pipe(
      tap(res => {
        const currentUser = this.currentUserSubject.value;
        if (currentUser) {
          currentUser.profilePictureUrl = res.profilePictureUrl;
          localStorage.setItem('currentUser', JSON.stringify(currentUser));
          this.currentUserSubject.next(currentUser);
        }
      }),
      catchError(this.handleError)
    );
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
