import { Component, inject, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Subscription } from 'rxjs';

import { environment } from '../../../environments/environment';
import { FitnessLevel } from '../auth/models';
import { EmailUnconfirmedBannerComponent } from '../../shared/components/email-unconfirmed-banner/email-unconfirmed-banner.component';
import { GoalStatsComponent } from '../progress/goal-stats/goal-stats.component';
import { BodyWeightAnalysisComponent } from '../progress/weight/body-weight-analysis/body-weight-analysis.component';
import { CalorieTracker } from '../progress/calorie-tracker/calorie-tracker';
import { UserGoalService } from '../../services/user-goal.service';
import { BodyWeightService } from '../../services/body-weight.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, EmailUnconfirmedBannerComponent, GoalStatsComponent, BodyWeightAnalysisComponent, CalorieTracker],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit, OnDestroy {
  private authService = inject(AuthService);
  private router = inject(Router);
  private userGoalService = inject(UserGoalService);
  private weightService = inject(BodyWeightService);
  private cdr = inject(ChangeDetectorRef);

  // Observable of the current user
  currentUser$ = this.authService.currentUser$;
  userGoalStats$ = this.userGoalService.stats$;
  activeGoal$ = this.userGoalService.activeGoal$;
  weightHistory$ = this.weightService.weightHistory$;

  private subs = new Subscription();

  ngOnInit() {
    this.subs.add(this.userGoalService.loadActiveGoal().subscribe(() => {
      this.cdr.detectChanges();
    }));
    this.subs.add(this.userGoalService.loadStats().subscribe(() => {
      this.cdr.detectChanges();
    }));
    this.subs.add(this.weightService.loadWeightHistory().subscribe(() => {
      this.cdr.detectChanges();
    }));
  }

  ngOnDestroy() {
    this.subs.unsubscribe();
  }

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
