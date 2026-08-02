import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

export interface ConfirmState {
  message: string;
  title: string;
  resolve: (value: boolean) => void;
}

@Injectable({
  providedIn: 'root'
})
export class ConfirmService {
  private confirmSubject = new Subject<ConfirmState | null>();
  confirmState$ = this.confirmSubject.asObservable();

  confirm(message: string, title: string = 'Confirm'): Promise<boolean> {
    return new Promise((resolve) => {
      setTimeout(() => {
        this.confirmSubject.next({ message, title, resolve });
      });
    });
  }

  close(result: boolean) {
    setTimeout(() => {
      this.confirmSubject.next(null);
    });
  }
}
