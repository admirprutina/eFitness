export interface SubscriptionActivityDto {
  activityId: number;
  subscriptionId: number;
  memberId: number;
  memberFullName: string;
  activityType: string; // created, cancelled, expired
  description: string;
  occurredAt: string;
}
