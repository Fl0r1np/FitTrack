import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { 
  WorkoutPlan, 
  WorkoutPlanDetail, 
  CreateWorkoutPlanRequest,
  UpdateWorkoutPlanRequest,
  CreateWorkoutDayRequest,
  AddExerciseToDayRequest,
  WorkoutDay,
  WorkoutDayExercise
} from '../domain/workouts/models/workout.model';

@Injectable({
  providedIn: 'root'
})
export class WorkoutPlanService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/WorkoutPlans`;

  // === Workouts CRUD ===
  
  createWorkoutPlan(request: CreateWorkoutPlanRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.apiUrl, request);
  }

  getWorkoutPlan(id: number): Observable<WorkoutPlanDetail> {
    return this.http.get<WorkoutPlanDetail>(`${this.apiUrl}/${id}`);
  }

  updateWorkoutPlan(id: number, request: UpdateWorkoutPlanRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, request);
  }
  
  deleteWorkoutPlan(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  searchPublicPlans(
    searchTerm?: string,
    category?: number,
    authorId?: string,
    dayOfWeek?: number,
    sortByDifficultyDesc = false,
    skip = 0,
    take = 50
  ): Observable<WorkoutPlan[]> {
    let params = new HttpParams()
      .set('sortByDifficultyDesc', sortByDifficultyDesc.toString())
      .set('skip', skip.toString())
      .set('take', take.toString());

    if (searchTerm) params = params.set('searchTerm', searchTerm);
    if (category !== undefined) params = params.set('category', category.toString());
    if (authorId) params = params.set('authorId', authorId);
    if (dayOfWeek !== undefined) params = params.set('dayOfWeek', dayOfWeek.toString());

    return this.http.get<WorkoutPlan[]>(this.apiUrl, { params });
  }

  // === Context (Favorites, Authored, Current) ===
  
  getFavoritePlans(): Observable<WorkoutPlan[]> {
    return this.http.get<WorkoutPlan[]>(`${this.apiUrl}/me/favorites`);
  }

  getAuthoredPlans(): Observable<WorkoutPlan[]> {
    return this.http.get<WorkoutPlan[]>(`${this.apiUrl}/me/authored`);
  }

  getCurrentPlan(): Observable<WorkoutPlanDetail> {
    return this.http.get<WorkoutPlanDetail>(`${this.apiUrl}/me/current`);
  }

  setCurrentPlan(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/me/current`, { workoutPlanId: id });
  }

  unselectCurrentPlan(): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/me/current`);
  }

  addFavoritePlan(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/me/favorites/${id}`, {});
  }

  removeFavoritePlan(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/me/favorites/${id}`);
  }

  // === Workout Days & Exercises (Draft Editor) ===
  
  addWorkoutDay(planId: number, request: CreateWorkoutDayRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.apiUrl}/${planId}/days`, request);
  }

  deleteWorkoutDay(planId: number, dayId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${planId}/days/${dayId}`);
  }

  addExerciseToDay(planId: number, dayId: number, request: AddExerciseToDayRequest): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.apiUrl}/${planId}/days/${dayId}/exercises`, request);
  }

  deleteExerciseFromDay(planId: number, dayId: number, exerciseId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${planId}/days/${dayId}/exercises/${exerciseId}`);
  }
}
