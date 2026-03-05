export interface Role {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;
}

export interface CreateRoleRequest {
  name: string;
  description?: string;
}

export interface UpdateRoleRequest {
  roleId: string;
  name: string;
  description?: string;
}

export interface AssignRoleRequest {
  userId: string;
  roleId: string;
}

export interface RemoveRoleRequest {
  userId: string;
  roleId: string;
}
