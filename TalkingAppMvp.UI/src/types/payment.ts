export interface Payment {
  id: string;
  orderId: string;
  amount: number;
  status: string;
  paymentMethod?: string;
  transactionId?: string;
  createdAt: string;
}

export interface ProcessWebhookRequest {
  orderId: string;
  status: string;
  transactionId?: string;
  paymentMethod?: string;
}
