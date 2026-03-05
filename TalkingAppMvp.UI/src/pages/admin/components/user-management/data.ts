import type { PlanLimit, Subscription, UserRecord } from './types';

export const PLAN_LIMITS: Record<Subscription, PlanLimit> = {
  Free: { joinedRooms: 8, createdRooms: 2, messages: 500, aiUsage: 40 },
  Pro: { joinedRooms: 30, createdRooms: 10, messages: 5000, aiUsage: 250 },
  Enterprise: { joinedRooms: 200, createdRooms: 80, messages: 100000, aiUsage: 5000 },
};

export const INITIAL_USERS: UserRecord[] = [
  {
    id: 'u-1001',
    fullName: 'Ayse Kaya',
    email: 'ayse.kaya@talkingapp.com',
    role: 'Moderator',
    subscription: 'Pro',
    blocked: false,
    activeToday: true,
    activityScore: 78,
    weeklyActivity: [62, 71, 67, 80, 75, 84, 78],
    usage: { joinedRooms: 14, createdRooms: 3, messages: 2410, aiUsage: 112 },
  },
  {
    id: 'u-1002',
    fullName: 'Mert Yildiz',
    email: 'mert.yildiz@talkingapp.com',
    role: 'User',
    subscription: 'Free',
    blocked: false,
    activeToday: false,
    activityScore: 34,
    weeklyActivity: [25, 30, 38, 33, 41, 29, 34],
    usage: { joinedRooms: 4, createdRooms: 1, messages: 280, aiUsage: 11 },
  },
  {
    id: 'u-1003',
    fullName: 'Zehra Turk',
    email: 'zehra.turk@talkingapp.com',
    role: 'Admin',
    subscription: 'Enterprise',
    blocked: false,
    activeToday: true,
    activityScore: 91,
    weeklyActivity: [88, 90, 86, 92, 94, 89, 91],
    usage: { joinedRooms: 61, createdRooms: 21, messages: 21340, aiUsage: 963 },
  },
  {
    id: 'u-1004',
    fullName: 'Can Demir',
    email: 'can.demir@talkingapp.com',
    role: 'User',
    subscription: 'Pro',
    blocked: true,
    activeToday: false,
    activityScore: 12,
    weeklyActivity: [8, 12, 14, 9, 16, 10, 12],
    usage: { joinedRooms: 2, createdRooms: 0, messages: 120, aiUsage: 4 },
  },
];
