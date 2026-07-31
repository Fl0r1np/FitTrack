import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, map, of, tap, switchMap } from 'rxjs';
import { AuthService } from './auth.service';
import { ConfigService } from './ConfigService';
import { 
  CreateGoalRequest, 
  UpdateGoalStatusRequest, 
  UserGoal, 
  UserGoalStats 
} from '../domain/progress/progress.models';
import { forkJoin } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserGoalService {
  private activeGoalSubject = new BehaviorSubject<UserGoal | null>(null);
  public activeGoal$ = this.activeGoalSubject.asObservable();

  private statsSubject = new BehaviorSubject<UserGoalStats | null>(null);
  public stats$ = this.statsSubject.asObservable();

  private completedGoalsSubject = new BehaviorSubject<UserGoal[]>([]);
  public completedGoals$ = this.completedGoalsSubject.asObservable();

  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private configService: ConfigService
  ) {}

  private get baseUrl(): string {
    const userId = this.authService.getUserId();
    return `${this.configService.apiUrl}/users/${userId}/goals`;
  }

  public loadActiveGoal(): Observable<UserGoal | null> {
    return this.http.get<UserGoal>(this.baseUrl, {
      params: new HttpParams().set('status', 'active')
    }).pipe(
      tap(goal => this.activeGoalSubject.next(goal)),
      catchError(err => {
        if (err.status === 404) {
          this.activeGoalSubject.next(null);
        } else {
          console.error('Error loading active goal', err);
        }
        return of(null);
      })
    );
  }

  public loadStats(): Observable<UserGoalStats | null> {
    return this.http.get<UserGoalStats>(`${this.baseUrl}/stats`).pipe(
      tap(stats => this.statsSubject.next(stats)),
      catchError(err => {
        console.error('Error loading stats', err);
        return of(null);
      })
    );
  }

  public loadCompletedGoals(skip = 0, take = 10): Observable<UserGoal[]> {
    return this.http.get<UserGoal[]>(this.baseUrl, {
      params: new HttpParams()
        .set('status', 'achieved')
        .set('skip', skip.toString())
        .set('take', take.toString())
    }).pipe(
      tap(goals => {
        if (skip === 0) {
          this.completedGoalsSubject.next(goals);
        } else {
          this.completedGoalsSubject.next([...this.completedGoalsSubject.value, ...goals]);
        }
      }),
      catchError(err => {
        console.error('Error loading completed goals', err);
        return of([]);
      })
    );
  }

  public createGoal(request: CreateGoalRequest): Observable<UserGoal> {
    return this.http.post<UserGoal>(this.baseUrl, request).pipe(
      switchMap(goal => {
        this.activeGoalSubject.next(goal);
        return this.loadStats().pipe(map(() => goal));
      })
    );
  }

  public updateGoalStatus(goalId: number, request: UpdateGoalStatusRequest): Observable<UserGoal> {
    return this.http.patch<UserGoal>(`${this.baseUrl}/${goalId}`, request).pipe(
      switchMap(goal => {
        this.activeGoalSubject.next(null); // Active goal is now complete or abandoned
        return forkJoin([
          this.loadStats(),
          this.loadCompletedGoals()
        ]).pipe(map(() => goal));
      })
    );
  }
}
