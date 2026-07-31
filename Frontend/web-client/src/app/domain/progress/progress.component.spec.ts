import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Progress } from './progress.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('Progress', () => {
  let component: Progress;
  let fixture: ComponentFixture<Progress>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Progress, HttpClientTestingModule]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(Progress);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
