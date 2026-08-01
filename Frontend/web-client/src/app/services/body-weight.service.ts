import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { AddUserWeightRequest, BodyWeightRecord, BodyWeightStats } from '../domain/progress/progress.models';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BodyWeightService {
  private apiUrl = `${environment.apiUrl}/users`;

  private currentWeightSubject = new BehaviorSubject<BodyWeightRecord | null>(null);
  currentWeight$ = this.currentWeightSubject.asObservable();

  private weightHistorySubject = new BehaviorSubject<BodyWeightRecord[]>([]);
  weightHistory$ = this.weightHistorySubject.asObservable();

  private weightStatsSubject = new BehaviorSubject<BodyWeightStats | null>(null);
  weightStats$ = this.weightStatsSubject.asObservable();

  constructor(private http: HttpClient) {}

  private getUserId(): string {
    const userJson = localStorage.getItem('currentUser');
    if (userJson) {
      const user = JSON.parse(userJson);
      return user.id;
    }
    return '';
  }

  loadWeightHistory(): Observable<BodyWeightRecord[]> {
    const userId = this.getUserId();
    return this.http.get<BodyWeightRecord[]>(`${this.apiUrl}/${userId}/weights`).pipe(
      tap(history => {
        this.weightHistorySubject.next(history);
        if (history && history.length > 0) {
          // The last record is the current weight
          this.currentWeightSubject.next(history[history.length - 1]);
        } else {
          this.currentWeightSubject.next(null);
        }
      })
    );
  }

  loadWeightStats(): Observable<BodyWeightStats> {
    const userId = this.getUserId();
    return this.http.get<BodyWeightStats>(`${this.apiUrl}/${userId}/weights/stats`).pipe(
      tap(stats => this.weightStatsSubject.next(stats))
    );
  }

  addWeight(request: AddUserWeightRequest): Observable<any> {
    const userId = this.getUserId();
    return this.http.post(`${this.apiUrl}/${userId}/weights`, request).pipe(
      tap(() => {
        // Refresh history and stats when a new weight is added
        this.loadWeightHistory().subscribe();
        this.loadWeightStats().subscribe();
      })
    );
  }
}
