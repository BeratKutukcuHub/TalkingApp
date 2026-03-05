import { apiSlice } from '../../services/api';
import type { 
  ApiResponse, 
  SendUserRegisteredNotificationRequest,
  SendProfileUpdatedNotificationRequest,
  SendSecurityChangeNotificationRequest,
  SendPlanPurchasedNotificationRequest,
  SendQuotaExceededNotificationRequest,
  SendTrialExpiringNotificationRequest,
  SendInactiveUserNotificationRequest
} from '../../types';

export const notificationApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    sendUserRegisteredNotification: builder.mutation<ApiResponse<void>, SendUserRegisteredNotificationRequest>({
      query: (data) => ({
        url: '/notification/user-registered',
        method: 'POST',
        body: data,
      }),
    }),
    sendProfileUpdatedNotification: builder.mutation<ApiResponse<void>, SendProfileUpdatedNotificationRequest>({
      query: (data) => ({
        url: '/notification/profile-updated',
        method: 'POST',
        body: data,
      }),
    }),
    sendSecurityChangeNotification: builder.mutation<ApiResponse<void>, SendSecurityChangeNotificationRequest>({
      query: (data) => ({
        url: '/notification/security-change',
        method: 'POST',
        body: data,
      }),
    }),
    sendPlanPurchasedNotification: builder.mutation<ApiResponse<void>, SendPlanPurchasedNotificationRequest>({
      query: (data) => ({
        url: '/notification/plan-purchased',
        method: 'POST',
        body: data,
      }),
    }),
    sendQuotaExceededNotification: builder.mutation<ApiResponse<void>, SendQuotaExceededNotificationRequest>({
      query: (data) => ({
        url: '/notification/quota-exceeded',
        method: 'POST',
        body: data,
      }),
    }),
    sendTrialExpiringNotification: builder.mutation<ApiResponse<void>, SendTrialExpiringNotificationRequest>({
      query: (data) => ({
        url: '/notification/trial-expiring',
        method: 'POST',
        body: data,
      }),
    }),
    sendInactiveUserNotification: builder.mutation<ApiResponse<void>, SendInactiveUserNotificationRequest>({
      query: (data) => ({
        url: '/notification/inactive-user',
        method: 'POST',
        body: data,
      }),
    }),
  }),
});

export const {
  useSendUserRegisteredNotificationMutation,
  useSendProfileUpdatedNotificationMutation,
  useSendSecurityChangeNotificationMutation,
  useSendPlanPurchasedNotificationMutation,
  useSendQuotaExceededNotificationMutation,
  useSendTrialExpiringNotificationMutation,
  useSendInactiveUserNotificationMutation,
} = notificationApi;
