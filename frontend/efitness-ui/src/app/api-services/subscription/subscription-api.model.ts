export interface Subscription {
  subscriptionId: number;
  memberId: number;
  membershipId: string; // Stripe Product ID
  membershipName: string;
  membershipPrice: number;
  startDate: string;
  endDate: string;
  status: string;
  autoRenew: boolean;
}

export interface CreateSubscriptionRequest {
  memberId: number;
  membershipId: string; // Stripe Product ID
  subscriptionType: string; // "weekly" or "monthly"
  stripePaymentMethodId?: string;
}

export interface CreateSubscriptionResponse {
  subscriptionId: number;
  memberId: number;
  membershipId: string; // Stripe Product ID
  subscriptionType: string;
  startDate: string;
  endDate: string;
  status: string;
  amount: number;
  stripeSubscriptionId?: string;
  stripeCustomerId?: string;
}

export interface CancelSubscriptionResponse {
  subscriptionId: number;
  status: string;
  message: string;
}
