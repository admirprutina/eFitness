import { Component, OnInit } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { MembershipService } from '../../../core/services/memberships/membership-service';
import { SubscriptionService } from '../../../core/services/subscriptions/subscription-service';

import { Membership } from '../../../api-services/membership/membership-api.model';
import { Subscription } from '../../../api-services/subscription/subscription-api.model'

import { AuthService } from '../../../core/services/auth/auth-service';

interface Plan {
  membershipId: string; // Stripe Product ID
  name: string;
  price: number;
  period: string;
  durationDays: number;
  stripePriceId: string; // Stripe Price ID
  features: string[];
  popular?: boolean;
}

interface CurrentPlan {
  subscriptionId: number;
  name: string;
  price: number;
  startDate: string;
  renewalDate: string;
  status: string;
  autoRenew: boolean;
}

@Component({
  selector: 'app-user-membership',
  standalone: false,
  templateUrl: './membership.component.html',
  styleUrls: ['./membership.component.css'],
})
export class UserMembershipComponent implements OnInit {
  currentPlan: CurrentPlan | null = null;
  plans: Plan[] = [];
  loading = true;
  error: string | null = null;
  isProcessing = false;

  constructor(
    private membershipService: MembershipService,
    private subscriptionService: SubscriptionService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  private loadData(): void {
    this.loading = true;
    this.error = null;

    const memberId = this.authService.getMemberId();
    if (!memberId) {
      this.error = 'User is not a member.';
      this.loading = false;
      return;
    }

    Promise.all([
      lastValueFrom(this.membershipService.getMemberships()),
      lastValueFrom(this.subscriptionService.getSubscriptionByMember(memberId)),
    ])
      .then(([memberships, subscription]) => {
        if (memberships) {
          this.plans = this.mapMembershipsToPlans(memberships);
        }
        if (subscription) {
          this.currentPlan = this.mapSubscriptionToCurrentPlan(subscription);
        }
        this.loading = false;
      })
      .catch((err) => {
        console.error('Error loading data:', err);
        this.error = 'Failed to load membership data. Please try again.';
        this.loading = false;
      });
  }

  private mapMembershipsToPlans(memberships: Membership[]): Plan[] {
    const planFeatures: { [key: string]: string[] } = {
      'Day Pass': [
        'Single day gym access',
        'All gym equipment',
        '1 group class',
        'Locker access',
        'Shower facilities',
      ],
      'Weekly Pass': [
        '7 days gym access',
        'Unlimited equipment use',
        'Up to 3 group classes',
        'Locker access',
        'Shower facilities',
        'Free parking',
      ],
      'Monthly Pass': [
        'Unlimited gym access',
        'All gym equipment',
        'Unlimited group classes',
        'Personal trainer (2x/month)',
        'Priority locker access',
        'Shower facilities',
        'Free parking',
        'Mobile app access',
      ],
      'Yearly Pass': [
        'Unlimited gym access',
        'All gym equipment',
        'Unlimited group classes',
        'Personal trainer (4x/month)',
        'Premium locker access',
        'Shower & sauna facilities',
        'Free parking',
        'Mobile app access',
        'Guest passes (4x/year)',
        'Nutrition consultation',
        '2 months free (10 months price)',
      ],
    };

    return memberships.map((m) => ({
      membershipId: m.membershipId,
      name: m.name,
      price: m.price,
      period: this.getPeriodFromDuration(m.durationDays),
      durationDays: m.durationDays,
      stripePriceId: m.stripePriceId,
      features:
        planFeatures[m.name] || [
          `${m.durationDays} days access`,
          'All gym equipment',
          'Standard features',
        ],
      popular: m.name === 'Monthly Pass',
    }));
  }

  private getPeriodFromDuration(durationDays: number): string {
    if (durationDays === 1) return 'day';
    if (durationDays === 7) return 'week';
    if (durationDays === 30) return 'month';
    if (durationDays === 365) return 'year';
    return `${durationDays} days`;
  }

  private mapSubscriptionToCurrentPlan(subscription: Subscription): CurrentPlan {
    return {
      subscriptionId: subscription.subscriptionId,
      name: subscription.membershipName,
      price: subscription.membershipPrice,
      startDate: subscription.startDate,
      renewalDate: subscription.endDate,
      status: subscription.status,
      autoRenew: subscription.autoRenew,
    };
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString();
  }

  getDaysRemaining(): number {
    if (!this.currentPlan) return 0;
    const end = new Date(this.currentPlan.renewalDate);
    const now = new Date();
    const diff = Math.ceil((end.getTime() - now.getTime()) / (1000 * 60 * 60 * 24));
    return Math.max(0, diff);
  }

  getStatusClass(): string {
    const status = this.currentPlan?.status;
    if (status === 'active') return 'status-badge status-active';
    if (status === 'expired') return 'status-badge status-expired';
    if (status === 'cancelled') return 'status-badge status-cancelled';
    return 'status-badge';
  }

  isCurrentPlan(planName: string): boolean {
    return this.currentPlan?.name === planName && this.currentPlan?.status === 'active';
  }

  canSelectPlan(): boolean {
    return !this.currentPlan || this.currentPlan.status !== 'active';
  }

  onChangePlan(): void {
    alert('Please select a new plan from the options below.');
  }

  onCancelSubscription(): void {
    if (!this.currentPlan) return;

    if (
      !confirm(
        'Are you sure you want to cancel your subscription? This action cannot be undone.'
      )
    ) {
      return;
    }

    this.isProcessing = true;
    this.subscriptionService.cancelSubscription(this.currentPlan.subscriptionId).subscribe({
      next: (response) => {
        alert(response.message);
        this.currentPlan = null;
        this.isProcessing = false;
      },
      error: (err) => {
        console.error('Error cancelling subscription:', err);
        alert('Failed to cancel subscription. Please try again.');
        this.isProcessing = false;
      },
    });
  }

  onSelectPlan(plan: Plan): void {
    if (this.isCurrentPlan(plan.name)) return;

    const memberId = this.authService.getMemberId();
    if (!memberId) {
      alert('Unable to get member ID. Please log in again.');
      return;
    }

    if (this.currentPlan && this.currentPlan.status === 'active') {
      alert(
        'You already have an active subscription. Please cancel it first before selecting a new plan.'
      );
      return;
    }

    this.isProcessing = true;

    const subscriptionType = plan.durationDays === 7 ? 'weekly' : 'monthly';

    this.subscriptionService
      .createSubscription({
        memberId,
        membershipId: plan.membershipId,
        subscriptionType,
      })
      .subscribe({
        next: (response) => {
          alert(
            `Subscription created successfully! Your subscription is now ${response.status}.`
          );
          this.loadData();
          this.isProcessing = false;
        },
        error: (err) => {
          console.error('Error creating subscription:', err);
          const errorMessage =
            err.error?.error ||
            err.error?.title ||
            'Failed to create subscription. Please try again.';
          alert(errorMessage);
          this.isProcessing = false;
        },
      });
  }

  onUpdatePayment(): void {
    alert('Update payment feature will be implemented with Stripe integration.');
  }
}
