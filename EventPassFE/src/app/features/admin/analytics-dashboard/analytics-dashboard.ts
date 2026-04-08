import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { AnalyticsService } from '../../../core/services/analytics.service';
import { AnalyticsData, TopEvent } from '../../../core/models/analytics.model';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-analytics-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatTableModule,
    MatProgressSpinnerModule,
    MatIconModule,
    CurrencyPipe,
  ],
  templateUrl: './analytics-dashboard.html',
  styleUrls: ['./analytics-dashboard.css'],
})
export class AnalyticsDashboardComponent implements OnInit, OnDestroy {
  private analyticsService = inject(AnalyticsService);
  private readonly destroy$ = new Subject<void>();

  analytics: AnalyticsData | null = null;
  displayedColumns = ['eventName', 'ticketsSold', 'revenue'];

  getEventRevenue(event: TopEvent): number {
    return Number(event.revenue) || 0;
  }

  get totalRevenueFromSoldTickets(): number {
    return Number(this.analytics?.totalRevenue) || 0;
  }

  ngOnInit(): void {
    this.analyticsService.startConnection();
    this.analyticsService.analytics$.pipe(takeUntil(this.destroy$)).subscribe((data) => {
      this.analytics = data;
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.analyticsService.stopConnection();
  }
}
