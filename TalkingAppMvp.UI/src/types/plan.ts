export interface Plan {
  id: string;
  name: string;
  description?: string;
  price: number;
  duration: number;
  messageLimit: number;
  roomLimit: number;
  isActive: boolean;
}

export interface CreatePlanRequest {
  name: string;
  description?: string;
  price: number;
  duration: number;
  messageLimit: number;
  roomLimit: number;
}

export interface UpdatePlanRequest {
  planId: string;
  name: string;
  description?: string;
  price: number;
  duration: number;
  messageLimit: number;
  roomLimit: number;
}

export interface ActivatePlanRequest {
  planId: string;
}

export interface DeactivatePlanRequest {
  planId: string;
}
