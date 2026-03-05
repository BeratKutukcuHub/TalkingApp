export interface SendUserRegisteredNotificationRequest {
  userId: string;
  email: string;
}

export interface SendProfileUpdatedNotificationRequest {
  userId: string;
  email: string;
}

export interface SendSecurityChangeNotificationRequest {
  userId: string;
  email: string;
  changeType: string;
}

export interface SendPlanPurchasedNotificationRequest {
  userId: string;
  email: string;
  planName: string;
}

export interface SendQuotaExceededNotificationRequest {
  userId: string;
  email: string;
  quotaType: string;
}

export interface SendTrialExpiringNotificationRequest {
  userId: string;
  email: string;
  daysRemaining: number;
}

export interface SendInactiveUserNotificationRequest {
  userId: string;
  email: string;
}
