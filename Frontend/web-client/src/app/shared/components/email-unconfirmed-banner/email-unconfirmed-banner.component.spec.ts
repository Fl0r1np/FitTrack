import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { EmailUnconfirmedBannerComponent } from './email-unconfirmed-banner.component';

describe('EmailUnconfirmedBannerComponent', () => {
  let component: EmailUnconfirmedBannerComponent;
  let fixture: ComponentFixture<EmailUnconfirmedBannerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmailUnconfirmedBannerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EmailUnconfirmedBannerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display the correct message', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('span')?.textContent).toContain('Your email address is not confirmed');
  });
});
