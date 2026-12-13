import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { PlanTier } from '../../DTOs/movie.model';
import { SubscriptionPlan, UserSubscription } from '../../DTOs/subscription.model';
import { getAuthErrorMessage } from '../services/auth-service';
import { SubscriptionService } from '../services/subscription-service';

@Component({
  imports: [CommonModule, RouterLink],
  selector: 'app-subscription-page',
  standalone: true,
  styleUrl: './subscription-page.css',
  templateUrl: './subscription-page.html'
})
export class SubscriptionPage implements OnInit {
  private readonly subscriptionService = inject(SubscriptionService);
  private readonly route = inject(ActivatedRoute);
  readonly PlanTier = PlanTier;
  plans = signal<SubscriptionPlan[]>([]);
  subscription = signal<UserSubscription | null>(null);
  isLoading = signal(true);
  busyAction = signal<'checkout' | 'cancel' | 'continue' | null>(null);
  errorMessage = signal<string | null>(null);
  statusMessage = signal<string | null>(null);

  ngOnInit(): void {
    const checkoutStatus = this.route.snapshot.queryParamMap.get('checkout');
    if (checkoutStatus === 'success') {
      this.statusMessage.set('Payment completed. Your plan will update after Stripe confirms the subscription.');
    } else if (checkoutStatus === 'cancelled') {
      this.statusMessage.set('Checkout was cancelled; no changes were made to your plan.');
    }

    this.load();
  }

  load(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    forkJoin({
      plans: this.subscriptionService.getPlans(),
      subscription: this.subscriptionService.getMySubscription()
    }).subscribe({
      next: ({ plans, subscription }) => {
        this.plans.set(plans);
        this.subscription.set(subscription);
        this.isLoading.set(false);
      },
      error: (error: unknown) => {
        console.error('Could not load subscription details:', error);
        this.errorMessage.set(
          error instanceof HttpErrorResponse
            ? getAuthErrorMessage(error, 'Could not load subscription details.')
            : 'Could not load subscription details.'
        );
        this.isLoading.set(false);
      }
    });
  }

  checkout(plan: SubscriptionPlan): void {
    if (plan.tierLevel === PlanTier.Free || this.busyAction()) return;

    this.busyAction.set('checkout');
    this.errorMessage.set(null);
    this.subscriptionService.createCheckoutSession(plan.id).subscribe({
      next: ({ url }) => {
        this.busyAction.set(null);
        window.location.assign(url);
      },
      error: (error: unknown) => {
        console.error('Could not start Stripe checkout:', error);
        this.errorMessage.set(
          error instanceof HttpErrorResponse
            ? getAuthErrorMessage(error, 'Could not start checkout.')
            : 'Could not start checkout.'
        );
        this.busyAction.set(null);
      }
    });
  }

  cancel(): void {
    this.runSubscriptionAction('cancel');
  }

  continue(): void {
    this.runSubscriptionAction('continue');
  }

  private runSubscriptionAction(action: 'cancel' | 'continue'): void {
    if (this.busyAction()) return;
    this.busyAction.set(action);
    this.errorMessage.set(null);

    const request = action === 'cancel'
      ? this.subscriptionService.cancelSubscription()
      : this.subscriptionService.continueSubscription();
    request.subscribe({
      next: () => {
        this.statusMessage.set(
          action === 'cancel'
            ? 'Your plan will remain active until the billing period ends.'
            : 'Your subscription will continue.'
        );
        this.busyAction.set(null);
        this.load();
      },
      error: (error: unknown) => {
        console.error(`Could not ${action} subscription:`, error);
        this.errorMessage.set(
          error instanceof HttpErrorResponse
            ? getAuthErrorMessage(error, `Could not ${action} subscription.`)
            : `Could not ${action} subscription.`
        );
        this.busyAction.set(null);
      }
    });
  }
}
