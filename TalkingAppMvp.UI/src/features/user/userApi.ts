import { apiSlice } from '../../services/api';
import type {
  ApiResponse,
  LoginAuthResponse,
  LoginRequest,
  RefreshTokenRequest,
  RegisterAuthResponse,
  RegisterRequest,
  User,
} from '../../types';

export const userApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    register: builder.mutation<ApiResponse<RegisterAuthResponse>, RegisterRequest>({
      query: (userData) => ({
        url: '/user/register',
        method: 'POST',
        body: userData,
      }),
      invalidatesTags: ['User'],
    }),
    login: builder.mutation<ApiResponse<LoginAuthResponse>, LoginRequest>({
      query: (credentials) => ({
        url: '/user/login',
        method: 'POST',
        body: credentials,
      }),
    }),
    refreshToken: builder.mutation<ApiResponse<LoginAuthResponse>, RefreshTokenRequest>({
      query: (data) => ({
        url: '/user/refresh-token',
        method: 'POST',
        body: data,
      }),
    }),
    getUserById: builder.query<ApiResponse<User>, string>({
      query: (id) => `/usermanagement/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'User', id }],
    }),
  }),
});

export const {
  useRegisterMutation,
  useLoginMutation,
  useRefreshTokenMutation,
  useGetUserByIdQuery,
} = userApi;
