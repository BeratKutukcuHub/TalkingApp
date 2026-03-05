import { apiSlice } from '../../services/api';
import type { Order, ApiResponse, UpdateOrderStatusRequest } from '../../types';

export const orderApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    createOrder: builder.mutation<ApiResponse<Order>, string>({
      query: (planId) => ({
        url: `/order/create?planId=${planId}`,
        method: 'POST',
      }),
      invalidatesTags: ['Order'],
    }),
    getOrderById: builder.query<ApiResponse<Order>, string>({
      query: (id) => `/order/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'Order', id }],
    }),
    getUserOrders: builder.query<ApiResponse<Order[]>, void>({
      query: () => '/order/user',
      providesTags: ['Order'],
    }),
    updateOrderStatus: builder.mutation<ApiResponse<Order>, UpdateOrderStatusRequest>({
      query: (data) => ({
        url: '/ordermanagement/status',
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: (_result, _error, { orderId }) => [{ type: 'Order', id: orderId }],
    }),
  }),
});

export const {
  useCreateOrderMutation,
  useGetOrderByIdQuery,
  useGetUserOrdersQuery,
  useUpdateOrderStatusMutation,
} = orderApi;
