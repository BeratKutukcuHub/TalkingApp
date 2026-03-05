export interface Subscription {
  id: string;
  userId: string;
  planId: string;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

export interface UpgradeSubscriptionRequest {
  userId: string;
  newPlanId: string;
}

export interface CancelSubscriptionRequest {
  userId: string;
  subscriptionId: string;
}
