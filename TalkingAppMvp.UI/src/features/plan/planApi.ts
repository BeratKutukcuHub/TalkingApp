import { apiSlice } from '../../services/api';
import type { Plan, ApiResponse, CreatePlanRequest, UpdatePlanRequest, ActivatePlanRequest, DeactivatePlanRequest } from '../../types';

export const planApi = apiSlice.injectEndpoints({
  endpoints: (builder) => ({
    getAllActivePlans: builder.query<ApiResponse<Plan[]>, void>({
      query: () => '/plan/active',
      providesTags: ['Plan'],
    }),
    createPlan: builder.mutation<ApiResponse<Plan>, CreatePlanRequest>({
      query: (data) => ({
        url: '/planmanagement',
        method: 'POST',
        body: data,
      }),
      invalidatesTags: ['Plan'],
    }),
    updatePlan: builder.mutation<ApiResponse<Plan>, UpdatePlanRequest>({
      query: (data) => ({
        url: '/planmanagement',
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: ['Plan'],
    }),
    activatePlan: builder.mutation<ApiResponse<Plan>, ActivatePlanRequest>({
      query: (data) => ({
        url: '/planmanagement/activate',
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: ['Plan'],
    }),
    deactivatePlan: builder.mutation<ApiResponse<Plan>, DeactivatePlanRequest>({
      query: (data) => ({
        url: '/planmanagement/deactivate',
        method: 'PUT',
        body: data,
      }),
      invalidatesTags: ['Plan'],
    }),
  }),
});

export const {
  useGetAllActivePlansQuery,
  useCreatePlanMutation,
  useUpdatePlanMutation,
  useActivatePlanMutation,
  useDeactivatePlanMutation,
} = planApi;
