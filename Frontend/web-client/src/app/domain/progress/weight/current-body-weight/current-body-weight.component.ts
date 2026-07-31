import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BodyWeightService } from '../../../../services/body-weight.service';
import { BodyWeightRecord } from '../../progress.models';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-current-body-weight',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './current-body-weight.component.html',
  styleUrls: ['./current-body-weight.component.css']
})
export class CurrentBodyWeightComponent implements OnInit, OnDestroy {
  currentWeight: BodyWeightRecord | null = null;
  private sub?: Subscription;

  constructor(private weightService: BodyWeightService) {}

  ngOnInit(): void {
    // Initial fetch
    this.weightService.loadWeightHistory().subscribe();
    
    this.sub = this.weightService.currentWeight$.subscribe(weight => {
      this.currentWeight = weight;
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }
}
