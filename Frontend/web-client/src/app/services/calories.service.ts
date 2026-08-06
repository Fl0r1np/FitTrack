import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { ConfigService } from './ConfigService';
import { AddCalorieLogRequest, DailyCalorieSummaryResponse } from '../domain/progress/models';

@Injectable({
  providedIn: 'root'
})
export class CaloriesService {
  constructor(
    private http: HttpClient,
    private configService: ConfigService
  ) {}

  private get baseUrl(): string {
    return `${this.configService.apiUrl}/calories`;
  }

  private handleError(error: any) {
    console.error('An error occurred in CaloriesService:', error);
    return throwError(() => error);
  }

  public addCalorieLog(request: AddCalorieLogRequest): Observable<DailyCalorieSummaryResponse> {
    return this.http.post<DailyCalorieSummaryResponse>(this.baseUrl, request).pipe(
      catchError(this.handleError)
    );
  }

  public getTodaySummary(): Observable<DailyCalorieSummaryResponse> {
    return this.http.get<DailyCalorieSummaryResponse>(`${this.baseUrl}/summaries/today`).pipe(
      catchError(this.handleError)
    );
  }

  public getSummaries(days: number = 7): Observable<DailyCalorieSummaryResponse[]> {
    const params = new HttpParams().set('days', days.toString());
    return this.http.get<DailyCalorieSummaryResponse[]>(`${this.baseUrl}/summaries`, { params }).pipe(
      catchError(this.handleError)
    );
  }
}
