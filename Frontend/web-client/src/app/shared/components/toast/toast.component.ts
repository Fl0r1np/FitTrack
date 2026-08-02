import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService, ToastMessage } from '../../../services/toast.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast.component.html',
  styleUrls: ['./toast.component.css']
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
