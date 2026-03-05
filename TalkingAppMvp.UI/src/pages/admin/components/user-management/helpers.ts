import { PLAN_LIMITS } from './data';
import type { LimitRow, Subscription, UserRecord, UserUsage } from './types';

export const filterUsers = (users: UserRecord[], searchTerm: string): UserRecord[] => {
  const query = searchTerm.trim().toLowerCase();
  if (!query) {
    return users;
  }
  return users.filter((user) => user.email.toLowerCase().includes(query) || user.id.toLowerCase().includes(query));
};

export const buildLimitRows = (subscription: Subscription, usage: UserUsage): LimitRow[] => {
  const limits = PLAN_LIMITS[subscription];
  return [
    { key: 'joinedRooms', label: 'Oda Katilim', used: usage.joinedRooms, total: limits.joinedRooms, barClass: 'bg-[#25343F]' },
    { key: 'createdRooms', label: 'Oda Olusturma', used: usage.createdRooms, total: limits.createdRooms, barClass: 'bg-[#FF9B51]' },
    { key: 'messages', label: 'Mesaj Limiti', used: usage.messages, total: limits.messages, barClass: 'bg-[#6f8797]' },
    { key: 'aiUsage', label: 'AI Kullanim', used: usage.aiUsage, total: limits.aiUsage, barClass: 'bg-[#4f6b7a]' },
  ];
};
