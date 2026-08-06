import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { Router } from '@angular/router';
import { of, Subject } from 'rxjs';
import { Component } from '@angular/core';
import { By } from '@angular/platform-browser';
import { Dashboard } from './dashboard';
import { AuthService } from '../../services/auth.service';
import { UserGoalService } from '../../services/user-goal.service';
import { EmailUnconfirmedBannerComponent } from '../../shared/components/email-unconfirmed-banner/email-unconfirmed-banner.component';
import { GoalStatsComponent } from '../progress/goal-stats/goal-stats.component';
import { BodyWeightAnalysisComponent } from '../progress/weight/body-weight-analysis/body-weight-analysis.component';
import { CalorieTracker } from '../progress/calorie-tracker/calorie-tracker';
import { BodyWeightService } from '../../services/body-weight.service';

@Component({ selector: 'app-email-unconfirmed-banner', standalone: true, template: '' })
class MockEmailBanner {}
@Component({ selector: 'app-goal-stats', standalone: true, template: '' })
class MockGoalStats {}
@Component({ selector: 'app-body-weight-analysis', standalone: true, template: '' })
class MockBodyWeightAnalysis {}
@Component({ selector: 'app-calorie-tracker', standalone: true, template: '' })
class MockCalorieTracker {}

describe('Dashboard', () => {
  let component: Dashboard;
  let fixture: ComponentFixture<Dashboard>;
  let mockAuthService: any;
  let mockRouter: any;
  let currentUserSubject: Subject<any>;
  let mockUserGoalService: any;
  let mockBodyWeightService: any;

  beforeEach(async () => {
    currentUserSubject = new Subject<any>();

    mockAuthService = {
      currentUser$: currentUserSubject.asObservable(),
      logout: vi.fn()
    };

    mockRouter = {
      navigate: vi.fn()
    };

    mockUserGoalService = {
      stats$: of({ totalGoals: 1 }),
      activeGoal$: of({}),
      loadActiveGoal: vi.fn().mockReturnValue(of({})),
      loadStats: vi.fn().mockReturnValue(of({}))
    };

    mockBodyWeightService = {
      weightHistory$: of([{ weightKg: 60 }]),
      loadWeightHistory: vi.fn().mockReturnValue(of([]))
    };

    await TestBed.configureTestingModule({
      imports: [Dashboard],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        { provide: Router, useValue: mockRouter },
        { provide: UserGoalService, useValue: mockUserGoalService },
        { provide: BodyWeightService, useValue: mockBodyWeightService }
      ]
    })
    .overrideComponent(Dashboard, {
      remove: { imports: [EmailUnconfirmedBannerComponent, GoalStatsComponent, BodyWeightAnalysisComponent, CalorieTracker] },
      add: { imports: [MockEmailBanner, MockGoalStats, MockBodyWeightAnalysis, MockCalorieTracker] }
    })
    .compileComponents();

    fixture = TestBed.createComponent(Dashboard);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display analytics components when user is logged in', async () => {
    currentUserSubject.next({ fullName: 'John Doe', emailConfirmed: true });
    fixture.detectChanges();
    await fixture.whenStable();

    const goalsPanel = fixture.debugElement.query(By.directive(MockGoalStats));
    const weightAnalysis = fixture.debugElement.query(By.directive(MockBodyWeightAnalysis));
    const calorieTracker = fixture.debugElement.query(By.directive(MockCalorieTracker));

    expect(goalsPanel).toBeTruthy();
    expect(weightAnalysis).toBeTruthy();
    expect(calorieTracker).toBeTruthy();
  });

  it('should display email unconfirmed banner if email is not confirmed', async () => {
    currentUserSubject.next({ fullName: 'John Doe', emailConfirmed: false });
    fixture.detectChanges();
    await fixture.whenStable();

    const banner = fixture.debugElement.query(By.directive(MockEmailBanner));
    expect(banner).toBeTruthy();
  });

  it('should hide email unconfirmed banner if email is confirmed', async () => {
    currentUserSubject.next({ fullName: 'John Doe', emailConfirmed: true });
    fixture.detectChanges();
    await fixture.whenStable();

    const banner = fixture.debugElement.query(By.directive(MockEmailBanner));
    expect(banner).toBeFalsy();
  });
});
