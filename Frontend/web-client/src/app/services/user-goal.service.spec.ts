import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { UserGoalService } from './user-goal.service';
import { AuthService } from './auth.service';
import { ConfigService } from './ConfigService';
import { UserGoalStatus, UserGoalType } from '../domain/progress/progress.models';

describe('UserGoalService', () => {
  let service: UserGoalService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        UserGoalService,
        {
          provide: AuthService,
          useValue: { getUserId: () => 'user-123' }
        },
        {
          provide: ConfigService,
          useValue: { apiUrl: 'http://localhost:5000' }
        }
      ]
    });
    service = TestBed.inject(UserGoalService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should load active goal', () => {
    const mockGoal = {
      id: 1,
      userId: 'user-123',
      goalType: UserGoalType.WeightLoss,
      targetDate: '2027-01-01',
      setAt: '2026-07-31',
      status: UserGoalStatus.Active
    };

    service.loadActiveGoal().subscribe(goal => {
      expect(goal).toEqual(mockGoal);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/users/user-123/goals?status=active');
    expect(req.request.method).toBe('GET');
    req.flush(mockGoal);
  });
});
