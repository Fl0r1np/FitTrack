import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { WeatherForecast } from './domain/WeatherForecast';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from './services/ConfigService';

@Component({
  selector: 'app-root',
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  
  forecasts: WeatherForecast[] | null = null;
  errorMessage = '';

  // Inject HttpClient
  private http = inject(HttpClient);

  // Inject ConfigService
  private configService = inject(ConfigService);
  
  private apiUrl = this.configService.apiUrl; 

  constructor(
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {

    const fullUrl = this.apiUrl + '/weatherforecast';

    // Fetch the data when the component initializes
    this.http.get<WeatherForecast[]>(fullUrl).subscribe({
      next: (data) => {
        this.forecasts = data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Failed to fetch data', err);
        this.errorMessage = 'Could not load data';
      }
    });
  }

}
