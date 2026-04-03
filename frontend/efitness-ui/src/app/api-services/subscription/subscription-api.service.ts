import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  Subscription,
  CreateSubscriptionRequest,
  CreateSubscriptionResponse,
  CancelSubscriptionResponse,
} from './subscription-api.model';

@Injectable()
export class SubscriptionApiService {
  private readonly baseUrl = `${environment.apiUrl}/subscriptions`;

  constructor(private http: HttpClient) {}

  getSubscriptionByMember(memberId: number): Observable<Subscription | null> {
    return this.http.get<Subscription | null>(`${this.baseUrl}/member/${memberId}`);
  }

  createSubscription(
    request: CreateSubscriptionRequest
  ): Observable<CreateSubscriptionResponse> {
    return this.http.post<CreateSubscriptionResponse>(this.baseUrl, request);
  }

  cancelSubscription(subscriptionId: number): Observable<CancelSubscriptionResponse> {
    return this.http.delete<CancelSubscriptionResponse>(`${this.baseUrl}/${subscriptionId}`);
  }
}
