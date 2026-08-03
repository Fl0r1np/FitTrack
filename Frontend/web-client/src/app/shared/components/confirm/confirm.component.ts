import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmService, ConfirmState } from '../../../services/confirm.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-confirm',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './confirm.component.html',
  styleUrls: ['./confirm.component.css']
})
export class ConfirmComponent implements OnInit, OnDestroy {
  state: ConfirmState | null = null;
  private sub?: Subscription;

  constructor(private confirmService: ConfirmService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.sub = this.confirmService.confirmState$.subscribe(state => {
      this.state = state;
      this.cdr.detectChanges();
    });
  }

  onRespond(result: boolean) {
    if (this.state) {
      this.state.resolve(result);
    }
    this.confirmService.close(result);
  }

  ngOnDestroy() {
    if (this.sub) this.sub.unsubscribe();
  }
}
