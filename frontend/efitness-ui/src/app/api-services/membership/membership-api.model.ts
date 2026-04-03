export interface Membership {
  membershipId: string; // Stripe Product ID
  name: string;
  price: number;
  durationDays: number;
  stripePriceId: string; // Stripe Price ID
}
