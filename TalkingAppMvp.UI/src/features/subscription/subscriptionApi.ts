import { apiSlice } from '../../services/api';
import type { Subscription, ApiResponse, UpgradeSubscriptionRequest, CancelSubscriptionRequest } from '../../types';

export const subscriptionApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    getUserSubscription: builder.query<ApiResponse<Subscription>, string>({
      query: (userId) => `/subscription?userId=${userId}`,
      providesTags: (_result, _error, userId) => [{ type: 'Subscription', id: userId }],
    }),
    upgradeSubscription: builder.mutation<ApiResponse<Subscription>, UpgradeSubscriptionRequest>({
      query: (data) => ({
        url: '/subscription/upgrade',
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: (_result, _error, { userId }) => [{ type: 'Subscription', id: userId }],
    }),
    cancelSubscription: builder.mutation<ApiResponse<void>, CancelSubscriptionRequest>({
      query: (data) => ({
        url: '/subscription',
        method: 'DELETE',
        body: data,
      }),
      invalidatesTags: (_result, _error, { userId }) => [{ type: 'Subscription', id: userId }],
    }),
  }),
});

export const {
  useGetUserSubscriptionQuery,
  useUpgradeSubscriptionMutation,
  useCancelSubscriptionMutation,
} = subscriptionApi;
