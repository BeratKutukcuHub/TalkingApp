import { apiSlice } from '../../services/api';
import type {
  ApiResponse,
  LoginAuthResponse,
  LoginRequest,
  RegisterAuthResponse,
  RegisterRequest,
  RefreshTokenRequest,
} from '../../types';

export const authApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    login: builder.mutation<ApiResponse<LoginAuthResponse>, LoginRequest>({
      query: (credentials) => ({
        url: '/user/login',
        method: 'POST',
        body: credentials,
      }),
    }),
    register: builder.mutation<ApiResponse<RegisterAuthResponse>, RegisterRequest>({
      query: (userData) => ({
        url: '/user/register',
        method: 'POST',
        body: userData,
      }),
    }),
    refreshToken: builder.mutation<ApiResponse<LoginAuthResponse>, RefreshTokenRequest>({
      query: (data) => ({
        url: '/user/refresh-token',
        method: 'POST',
        body: data,
      }),
    }),
  }),
});

export const { useLoginMutation, useRegisterMutation, useRefreshTokenMutation } = authApi;
