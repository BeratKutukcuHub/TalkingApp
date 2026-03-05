export interface Order {
  id: string;
  userId: string;
  planId: string;
  totalAmount: number;
  status: string;
  createdAt: string;
}

export interface UpdateOrderStatusRequest {
  orderId: string;
  status: string;
}
