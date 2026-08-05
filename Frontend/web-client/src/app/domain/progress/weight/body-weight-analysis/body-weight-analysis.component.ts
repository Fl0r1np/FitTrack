import { Component, OnInit, OnDestroy, ViewChild, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartType } from 'chart.js';
import { BodyWeightService } from '../../../../services/body-weight.service';
import { BodyWeightStats, BodyWeightRecord } from '../../models';
import { Subscription, combineLatest } from 'rxjs';

@Component({
  selector: 'app-body-weight-analysis',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  templateUrl: './body-weight-analysis.component.html',
  styleUrls: ['./body-weight-analysis.component.css']
})
export class BodyWeightAnalysisComponent implements OnInit, OnDestroy {
  @Input() hideTitles = false;

  stats: BodyWeightStats | null = null;
  history: BodyWeightRecord[] = [];
  private sub?: Subscription;

  public lineChartData: ChartConfiguration['data'] = {
    datasets: [
      {
        data: [],
        label: 'Body Weight (kg)',
        backgroundColor: 'rgba(56, 189, 248, 0.2)', // Var green/blue
        borderColor: '#38bdf8', // Match primary theme color, or green #4ade80
        pointBackgroundColor: '#fff',
        fill: 'origin',
        tension: 0.3
      } as any
    ],
    labels: []
  };

  public lineChartOptions: ChartConfiguration['options'] = {
    elements: {
      line: {
        tension: 0.3
      }
    },
    scales: {
      x: {
        ticks: { color: '#94a3b8' },
        grid: { color: 'rgba(255,255,255,0.05)' }
      },
      y: {
        position: 'left',
        ticks: { color: '#94a3b8' },
        grid: { color: 'rgba(255,255,255,0.05)' }
      }
    },
    plugins: {
      legend: { display: false }
    }
  };

  public lineChartType: ChartType = 'line';

  @ViewChild(BaseChartDirective) chart?: BaseChartDirective;

  constructor(private weightService: BodyWeightService) {}

  ngOnInit(): void {
    // We already call loadWeightHistory() in current-weight component, but we can call it again or just subscribe.
    this.weightService.loadWeightHistory().subscribe();
    this.weightService.loadWeightStats().subscribe();

    this.sub = combineLatest([
      this.weightService.weightHistory$,
      this.weightService.weightStats$
    ]).subscribe(([history, stats]) => {
      this.history = history;
      this.stats = stats;

      this.updateChart();
    });
  }

  private updateChart() {
    if (!this.history || this.history.length === 0) return;

    // Map the history into chart data
    const labels = this.history.map(r => new Date(r.recordedAt).toLocaleDateString());
    const data = this.history.map(r => r.weightKg);

    this.lineChartData.labels = labels;
    this.lineChartData.datasets[0].data = data;
    this.lineChartData.datasets[0].borderColor = '#4ade80'; // var(--green)
    (this.lineChartData.datasets[0] as any).pointBorderColor = '#4ade80';
    (this.lineChartData.datasets[0] as any).pointHoverBorderColor = '#4ade80';
    this.lineChartData.datasets[0].backgroundColor = 'rgba(74, 222, 128, 0.1)';

    this.chart?.update();
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }
}
