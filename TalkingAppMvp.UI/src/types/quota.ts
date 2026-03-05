export interface QuotaInfo {
  userId: string;
  subscriptionId: string;
  messagesSent: number;
  messageLimit: number;
  roomsCreated: number;
  roomLimit: number;
  remainingMessages: number;
  remainingRooms: number;
}

export interface CheckQuotaRequest {
  userId: string;
  subscriptionId: string;
}

export interface RecordMessageRequest {
  userId: string;
  subscriptionId: string;
}

export interface IncrementRoomCountRequest {
  userId: string;
  subscriptionId: string;
}

export interface DecrementRoomCountRequest {
  userId: string;
  subscriptionId: string;
}
