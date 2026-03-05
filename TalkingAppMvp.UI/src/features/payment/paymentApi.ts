import { apiSlice } from '../../services/api';
import type { Payment, ApiResponse, ProcessWebhookRequest } from '../../types';

export const paymentApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    processWebhook: builder.mutation<ApiResponse<void>, ProcessWebhookRequest>({
      query: (data) => ({
        url: '/payment/webhook',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Payment'],
    }),
    getPaymentByOrderId: builder.query<ApiResponse<Payment>, string>({
      query: (orderId) => `/payment/order/${orderId}`,
      providesTags: (_result, _error, orderId) => [{ type: 'Payment', id: orderId }],
    }),
  }),
});

export const {
  useProcessWebhookMutation,
  useGetPaymentByOrderIdQuery,
} = paymentApi;
