import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AchieveGoalModalComponent } from './achieve-goal-modal.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('AchieveGoalModalComponent', () => {
  let component: AchieveGoalModalComponent;
  let fixture: ComponentFixture<AchieveGoalModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AchieveGoalModalComponent, HttpClientTestingModule]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AchieveGoalModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
