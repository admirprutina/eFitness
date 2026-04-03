import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  DashboardOverviewDto,
  OrdersByStatusDto,
  RevenueByDayDto,
  SubscriptionsByPlanDto,
} from './analytics-api.model';

@Injectable({ providedIn: 'root' })
export class AnalyticsApiService {
  private readonly baseUrl = `${environment.apiUrl}/AdminAnalytics`;

  constructor(private http: HttpClient) {}

  getOverview(): Observable<DashboardOverviewDto> {
    return this.http.get<DashboardOverviewDto>(`${this.baseUrl}/overview`);
  }

  getOrdersTrend(year: number, month: number): Observable<RevenueByDayDto[]> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<RevenueByDayDto[]>(`${this.baseUrl}/orders-trend`, { params });
  }

  getOrdersByStatus(): Observable<OrdersByStatusDto[]> {
    return this.http.get<OrdersByStatusDto[]>(`${this.baseUrl}/orders-by-status`);
  }

  getSubscriptionsByPlan(): Observable<SubscriptionsByPlanDto[]> {
    return this.http.get<SubscriptionsByPlanDto[]>(`${this.baseUrl}/subscriptions-by-plan`);
  }
}
