import { Injectable } from '@angular/core';
import { Observable, catchError, of } from 'rxjs';

import { SubscriptionApiService } from '../../../api-services/subscription/subscription-api.service';
import {
  Subscription,
  CreateSubscriptionRequest,
  CreateSubscriptionResponse,
  CancelSubscriptionResponse,
} from '../../../api-services/subscription/subscription-api.model';

@Injectable({ providedIn: 'root' })
export class SubscriptionService {
  constructor(private api: SubscriptionApiService) {}

  getSubscriptionByMember(memberId: number): Observable<Subscription | null> {
    // kolegina logika 1/1: 404 => null, ostalo throw
    return this.api.getSubscriptionByMember(memberId).pipe(
      catchError((error) => {
        if (error.status === 404) return of(null);
        throw error;
      })
    );
  }

  createSubscription(
    request: CreateSubscriptionRequest
  ): Observable<CreateSubscriptionResponse> {
    return this.api.createSubscription(request);
  }

  cancelSubscription(subscriptionId: number): Observable<CancelSubscriptionResponse> {
    return this.api.cancelSubscription(subscriptionId);
  }
}
