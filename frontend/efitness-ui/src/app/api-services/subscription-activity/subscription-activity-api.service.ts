import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SubscriptionActivityDto } from './subscription-activity-api.model';

@Injectable({ providedIn: 'root' })
export class SubscriptionActivityApiService {
  private readonly baseUrl = `${environment.apiUrl}/subscriptions`;

  constructor(private http: HttpClient) {}

  getActivities(memberId?: number): Observable<SubscriptionActivityDto[]> {
    let params = new HttpParams();
    if (memberId !== undefined) {
      params = params.set('memberId', memberId);
    }
    return this.http.get<SubscriptionActivityDto[]>(`${this.baseUrl}/activities`, { params });
  }
}
