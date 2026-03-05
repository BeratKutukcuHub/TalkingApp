import { apiSlice } from '../../services/api';
import type { Role, ApiResponse, CreateRoleRequest, UpdateRoleRequest, AssignRoleRequest, RemoveRoleRequest } from '../../types';

export const roleApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    getAllActiveRoles: builder.query<ApiResponse<Role[]>, void>({
      query: () => '/role/active',
      providesTags: ['Role'],
    }),
    createRole: builder.mutation<ApiResponse<Role>, CreateRoleRequest>({
      query: (data) => ({
        url: '/rolemanagement',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Role'],
    }),
    updateRole: builder.mutation<ApiResponse<Role>, UpdateRoleRequest>({
      query: ({ roleId, ...data }) => ({
        url: `/rolemanagement/${roleId}`,
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: ['Role'],
    }),
    activateRole: builder.mutation<ApiResponse<Role>, string>({
      query: (id) => ({
        url: `/rolemanagement/${id}/activate`,
        method: 'PUT',
      }),
      invalidatesTags: ['Role'],
    }),
    deactivateRole: builder.mutation<ApiResponse<Role>, string>({
      query: (id) => ({
        url: `/rolemanagement/${id}/deactivate`,
        method: 'PUT',
      }),
      invalidatesTags: ['Role'],
    }),
    getRoleById: builder.query<ApiResponse<Role>, string>({
      query: (id) => `/rolemanagement/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'Role', id }],
    }),
    getRoleByName: builder.query<ApiResponse<Role>, string>({
      query: (name) => `/rolemanagement/name/${name}`,
    }),
    assignRoleToUser: builder.mutation<ApiResponse<void>, AssignRoleRequest>({
      query: (data) => ({
        url: '/rolemanagement/assign',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['User'],
    }),
    removeRoleFromUser: builder.mutation<ApiResponse<void>, RemoveRoleRequest>({
      query: (data) => ({
        url: '/rolemanagement/remove',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['User'],
    }),
    getUserRoles: builder.query<ApiResponse<Role[]>, string>({
      query: (userId) => `/rolemanagement/user/${userId}`,
      providesTags: (_result, _error, userId) => [{ type: 'User', id: userId }],
    }),
  }),
});

export const {
  useGetAllActiveRolesQuery,
  useCreateRoleMutation,
  useUpdateRoleMutation,
  useActivateRoleMutation,
  useDeactivateRoleMutation,
  useGetRoleByIdQuery,
  useGetRoleByNameQuery,
  useAssignRoleToUserMutation,
  useRemoveRoleFromUserMutation,
  useGetUserRolesQuery,
} = roleApi;
