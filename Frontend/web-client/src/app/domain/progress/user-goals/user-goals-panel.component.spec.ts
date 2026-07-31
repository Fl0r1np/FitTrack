import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UserGoalsPanelComponent } from './user-goals-panel.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('UserGoalsPanelComponent', () => {
  let component: UserGoalsPanelComponent;
  let fixture: ComponentFixture<UserGoalsPanelComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserGoalsPanelComponent, HttpClientTestingModule]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(UserGoalsPanelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
