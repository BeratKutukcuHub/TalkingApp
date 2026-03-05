import { apiSlice } from '../../services/api';
import type { Profile, ApiResponse, CreateProfileRequest, UpdateProfileRequest } from '../../types';

export const profileApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    createProfile: builder.mutation<ApiResponse<Profile>, CreateProfileRequest>({
      query: (data) => ({
        url: '/profile',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Profile'],
    }),
    updateProfile: builder.mutation<ApiResponse<Profile>, UpdateProfileRequest>({
      query: ({ userId, ...data }) => ({
        url: `/profile/${userId}`,
        method: 'PUT',
        body: { userId, ...data },
      }),
      invalidatesTags: (_result, _error, { userId }) => [{ type: 'Profile', id: userId }],
    }),
    getProfileByUserId: builder.query<ApiResponse<Profile>, string>({
      query: (userId) => `/profile/user/${userId}`,
      providesTags: (_result, _error, userId) => [{ type: 'Profile', id: userId }],
    }),
  }),
});

export const {
  useCreateProfileMutation,
  useUpdateProfileMutation,
  useGetProfileByUserIdQuery,
} = profileApi;
