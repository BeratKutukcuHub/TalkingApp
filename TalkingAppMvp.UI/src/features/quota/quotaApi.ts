import { apiSlice } from '../../services/api';
import type { QuotaInfo, ApiResponse, CheckQuotaRequest, RecordMessageRequest, IncrementRoomCountRequest, DecrementRoomCountRequest } from '../../types';

export const quotaApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    checkQuota: builder.mutation<ApiResponse<boolean>, CheckQuotaRequest>({
      query: (data) => ({
        url: '/quota/check',
        method: 'POST',
        body: data,
      }),
    }),
    recordMessage: builder.mutation<ApiResponse<void>, RecordMessageRequest>({
      query: (data) => ({
        url: '/quota/record',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Quota'],
    }),
    incrementRoomCount: builder.mutation<ApiResponse<void>, IncrementRoomCountRequest>({
      query: (data) => ({
        url: '/quota/room/increment',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Quota'],
    }),
    decrementRoomCount: builder.mutation<ApiResponse<void>, DecrementRoomCountRequest>({
      query: (data) => ({
        url: '/quota/room/decrement',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Quota'],
    }),
    getQuotaInfo: builder.query<ApiResponse<QuotaInfo>, { userId: string; subscriptionId: string }>({
      query: ({ userId, subscriptionId }) => `/quota/info?userId=${userId}&subscriptionId=${subscriptionId}`,
      providesTags: ['Quota'],
    }),
  }),
});

export const {
  useCheckQuotaMutation,
  useRecordMessageMutation,
  useIncrementRoomCountMutation,
  useDecrementRoomCountMutation,
  useGetQuotaInfoQuery,
} = quotaApi;
