import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SubscriptionPlan, UserSubscription } from '../../DTOs/subscription.model';

@Injectable({
  providedIn: 'root'
})
export class SubscriptionService {
  private readonly apiUrl = '/api/subscriptions';
  private readonly http = inject(HttpClient);

  getPlans(): Observable<SubscriptionPlan[]> {
    return this.http.get<SubscriptionPlan[]>(`${this.apiUrl}/plans`);
  }

  getMySubscription(): Observable<UserSubscription> {
    return this.http.get<UserSubscription>(`${this.apiUrl}/my`);
  }

  createCheckoutSession(planId: number): Observable<{ url: string }> {
    return this.http.post<{ url: string }>(`${this.apiUrl}/checkout/${planId}`, {});
  }

  cancelSubscription(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/cancel`, {});
  }

  continueSubscription(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/continue`, {});
  }
}
