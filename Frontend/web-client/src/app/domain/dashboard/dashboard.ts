import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

import { environment } from '../../../environments/environment';
import { FitnessLevel } from '../auth/auth.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  private authService = inject(AuthService);
  private router = inject(Router);

  // Observable of the current user
  currentUser$ = this.authService.currentUser$;

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  getProfilePictureUrl(url: string | undefined): string {
    if (!url) return '';
    if (url.startsWith('http')) return url;
    return `${environment.serverUrl}${url}`;
  }

  getFitnessLevelText(level: any): string {
    const numLevel = Number(level);
    if (!isNaN(numLevel) && FitnessLevel[numLevel]) {
      return FitnessLevel[numLevel];
    }
    if (typeof level === 'string' && isNaN(numLevel)) {
      return level; 
    }
    return 'Unknown';
  }
}
