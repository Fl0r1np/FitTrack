import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService, ToastMessage } from '../../../services/toast.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-container" *ngIf="toast">
      <div class="toast-box glassmorphism" [ngClass]="toast.type">
        <div class="toast-icon">
          <span *ngIf="toast.type === 'success'">✅</span>
          <span *ngIf="toast.type === 'error'">❌</span>
          <span *ngIf="toast.type === 'info'">ℹ️</span>
        </div>
        <div class="toast-content">{{ toast.message }}</div>
        <button class="toast-close" (click)="close()">×</button>
      </div>
    </div>
  `,
  styles: [`
    .toast-container {
      position: fixed;
      bottom: 2rem;
      right: 2rem;
      z-index: 9999;
      animation: slideIn 0.3s ease-out;
    }
    .toast-box {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 1rem 1.5rem;
      border-radius: 12px;
      color: white;
      box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.5);
      background: var(--card-bg, rgba(30,41,59,0.8));
      backdrop-filter: blur(12px);
      -webkit-backdrop-filter: blur(12px);
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-left: 4px solid var(--green, #22c55e);
    }
    .toast-box.success { border-left-color: #22c55e; }
    .toast-box.error { border-left-color: #ef4444; }
    .toast-box.info { border-left-color: #3b82f6; }
    .toast-icon { font-size: 1.2rem; }
    .toast-content { font-size: 1rem; font-weight: 500; }
    .toast-close {
      background: none; border: none; color: #94a3b8;
      font-size: 1.5rem; cursor: pointer; margin-left: 1rem;
      line-height: 1;
    }
    .toast-close:hover { color: white; }
    @keyframes slideIn {
      from { transform: translateX(100%); opacity: 0; }
      to { transform: translateX(0); opacity: 1; }
    }
  `]
})
export class ToastComponent implements OnInit, OnDestroy {
  toast: ToastMessage | null = null;
  private sub?: Subscription;
  private timeoutId?: any;

  constructor(private toastService: ToastService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.sub = this.toastService.toastState$.subscribe(toast => {
      this.toast = toast;
      this.cdr.detectChanges();
      if (this.timeoutId) clearTimeout(this.timeoutId);
      this.timeoutId = setTimeout(() => {
        this.close();
        this.cdr.detectChanges();
      }, 3000);
    });
  }

  close() {
    this.toast = null;
    if (this.timeoutId) clearTimeout(this.timeoutId);
  }

  ngOnDestroy() {
    if (this.sub) this.sub.unsubscribe();
  }
}
