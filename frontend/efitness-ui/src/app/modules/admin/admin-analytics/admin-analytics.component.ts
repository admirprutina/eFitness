import { Component, OnInit, OnDestroy, AfterViewInit, ElementRef, ViewChild } from '@angular/core';
import { Subscription, forkJoin } from 'rxjs';
import { Chart, registerables } from 'chart.js';
import { AnalyticsApiService } from '../../../api-services/analytics/analytics-api.service';
import {
  DashboardOverviewDto,
  OrdersByStatusDto,
  RevenueByDayDto,
  SubscriptionsByPlanDto,
} from '../../../api-services/analytics/analytics-api.model';

Chart.register(...registerables);

@Component({
  selector: 'app-admin-analytics',
  standalone: false,
  templateUrl: './admin-analytics.component.html',
  styleUrls: ['./admin-analytics.component.css'],
})
export class AdminAnalyticsComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('revenueTrendChart') revenueTrendRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('ordersByStatusChart') ordersByStatusRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('subscriptionsByPlanChart') subscriptionsByPlanRef!: ElementRef<HTMLCanvasElement>;

  overview: DashboardOverviewDto | null = null;
  ordersTrend: RevenueByDayDto[] = [];
  ordersByStatus: OrdersByStatusDto[] = [];
  subscriptionsByPlan: SubscriptionsByPlanDto[] = [];

  selectedYear = new Date().getFullYear();
  selectedMonth = new Date().getMonth() + 1;

  loading = true;
  error: string | null = null;

  private sub = new Subscription();
  private trendChart: Chart | null = null;
  private statusChart: Chart | null = null;
  private planChart: Chart | null = null;
  private viewReady = false;

  constructor(private analyticsService: AnalyticsApiService) {}

  ngOnInit(): void {
    this.load();
  }

  ngAfterViewInit(): void {
    this.viewReady = true;
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
    this.trendChart?.destroy();
    this.statusChart?.destroy();
    this.planChart?.destroy();
  }

  get months(): { value: number; label: string }[] {
    return Array.from({ length: 12 }, (_, i) => ({
      value: i + 1,
      label: new Date(2000, i, 1).toLocaleString('default', { month: 'long' }),
    }));
  }

  get years(): number[] {
    const currentYear = new Date().getFullYear();
    return Array.from({ length: 3 }, (_, i) => currentYear - 2 + i);
  }

  onPeriodChange(): void {
    this.sub.add(
      this.analyticsService.getOrdersTrend(this.selectedYear, this.selectedMonth).subscribe({
        next: data => {
          this.ordersTrend = data;
          this.renderTrendChart();
        },
        error: () => {},
      })
    );
  }

  load(): void {
    this.loading = true;
    this.error = null;

    this.sub.add(
      forkJoin({
        overview: this.analyticsService.getOverview(),
        ordersByStatus: this.analyticsService.getOrdersByStatus(),
        subscriptionsByPlan: this.analyticsService.getSubscriptionsByPlan(),
        ordersTrend: this.analyticsService.getOrdersTrend(this.selectedYear, this.selectedMonth),
      }).subscribe({
        next: ({ overview, ordersByStatus, subscriptionsByPlan, ordersTrend }) => {
          this.overview = overview;
          this.ordersByStatus = ordersByStatus;
          this.subscriptionsByPlan = subscriptionsByPlan;
          this.ordersTrend = ordersTrend;
          this.loading = false;
          setTimeout(() => this.renderAllCharts(), 0);
        },
        error: () => {
          this.error = 'Failed to load analytics data.';
          this.loading = false;
        },
      })
    );
  }

  private renderAllCharts(): void {
    this.renderTrendChart();
    this.renderStatusChart();
    this.renderPlanChart();
  }

  private renderTrendChart(): void {
    if (!this.revenueTrendRef) return;
    this.trendChart?.destroy();

    this.trendChart = new Chart(this.revenueTrendRef.nativeElement, {
      type: 'line',
      data: {
        labels: this.ordersTrend.map(d => d.date),
        datasets: [
          {
            label: 'Revenue ($)',
            data: this.ordersTrend.map(d => d.revenue),
            borderColor: '#2563eb',
            backgroundColor: 'rgba(37,99,235,0.08)',
            fill: true,
            tension: 0.3,
            pointRadius: 3,
          },
          {
            label: 'Orders',
            data: this.ordersTrend.map(d => d.orderCount),
            borderColor: '#16a34a',
            backgroundColor: 'transparent',
            tension: 0.3,
            pointRadius: 3,
            yAxisID: 'y1',
          },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        interaction: { mode: 'index', intersect: false },
        plugins: { legend: { position: 'top' } },
        scales: {
          y: { beginAtZero: true, title: { display: true, text: 'Revenue ($)' } },
          y1: {
            beginAtZero: true,
            position: 'right',
            title: { display: true, text: 'Orders' },
            grid: { drawOnChartArea: false },
          },
        },
      },
    });
  }

  private renderStatusChart(): void {
    if (!this.ordersByStatusRef) return;
    this.statusChart?.destroy();

    const colors = ['#2563eb', '#16a34a', '#ea580c', '#7c3aed', '#db2777'];
    this.statusChart = new Chart(this.ordersByStatusRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: this.ordersByStatus.map(s => s.status),
        datasets: [{
          data: this.ordersByStatus.map(s => s.count),
          backgroundColor: colors.slice(0, this.ordersByStatus.length),
          borderWidth: 2,
          borderColor: '#fff',
        }],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { position: 'bottom' } },
      },
    });
  }

  private renderPlanChart(): void {
    if (!this.subscriptionsByPlanRef) return;
    this.planChart?.destroy();

    this.planChart = new Chart(this.subscriptionsByPlanRef.nativeElement, {
      type: 'bar',
      data: {
        labels: this.subscriptionsByPlan.map(p => p.planName),
        datasets: [{
          label: 'Subscribers',
          data: this.subscriptionsByPlan.map(p => p.count),
          backgroundColor: '#7c3aed',
          borderRadius: 6,
        }],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: false } },
        scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } },
      },
    });
  }
}
