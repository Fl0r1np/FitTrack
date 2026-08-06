import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { BodyWeightService } from './body-weight.service';
import { environment } from '../../environments/environment';
import { vi, describe, beforeEach, afterEach, it, expect } from 'vitest';

describe('BodyWeightService', () => {
  let service: BodyWeightService;
  let httpMock: HttpTestingController;

  const mockUserId = '12345';
  const apiUrl = `${environment.apiUrl}/users`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [BodyWeightService]
    });
    service = TestBed.inject(BodyWeightService);
    httpMock = TestBed.inject(HttpTestingController);

    // Mock localStorage
    vi.spyOn(localStorage, 'getItem').mockImplementation((key: string) => {
      if (key === 'currentUser') {
        return JSON.stringify({ id: mockUserId });
      }
      return null;
    });
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should load weight history and set current weight', () => {
    const mockHistory = [
      { weightKg: 80, recordedAt: '2023-01-01T00:00:00Z', notes: 'First' },
      { weightKg: 78, recordedAt: '2023-01-10T00:00:00Z', notes: 'Second' }
    ];

    service.loadWeightHistory().subscribe(history => {
      expect(history.length).toBe(2);
      expect(history).toEqual(mockHistory);
    });

    const req = httpMock.expectOne(`${apiUrl}/${mockUserId}/weights`);
    expect(req.request.method).toBe('GET');
    req.flush(mockHistory);

    // Also check BehaviorSubjects
    service.weightHistory$.subscribe(history => {
      expect(history).toEqual(mockHistory);
    });

    service.currentWeight$.subscribe(current => {
      expect(current).toEqual(mockHistory[1]);
    });
  });

  it('should load weight stats', () => {
    const mockStats = { lowestWeightKg: 75, highestWeightKg: 85 };

    service.loadWeightStats().subscribe(stats => {
      expect(stats).toEqual(mockStats);
    });

    const req = httpMock.expectOne(`${apiUrl}/${mockUserId}/weights/stats`);
    expect(req.request.method).toBe('GET');
    req.flush(mockStats);
  });
});
