export type UserRole = 'Admin' | 'Moderator' | 'User';
export type Subscription = 'Free' | 'Pro' | 'Enterprise';

export type UserUsage = {
  joinedRooms: number;
  createdRooms: number;
  messages: number;
  aiUsage: number;
};

export type UserRecord = {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
  subscription: Subscription;
  blocked: boolean;
  activeToday: boolean;
  activityScore: number;
  weeklyActivity: number[];
  usage: UserUsage;
};

export type PlanLimit = {
  joinedRooms: number;
  createdRooms: number;
  messages: number;
  aiUsage: number;
};

export type DetailView = 'overview' | 'actions';

export type LimitRow = {
  key: keyof PlanLimit;
  label: string;
  used: number;
  total: number;
  barClass: string;
};
