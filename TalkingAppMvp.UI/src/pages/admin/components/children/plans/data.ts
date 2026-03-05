export type PlanKey = 'free' | 'pro' | 'enterprise';

export type PlanConfig = {
  title: string;
  totalMembers: number;
  price: number;
  roomLimit: number;
  aiLimit: number;
  memberTrend: { month: string; members: number }[];
};

export const PLAN_CONFIGS: Record<PlanKey, PlanConfig> = {
  free: {
    title: 'Ucretsiz',
    totalMembers: 8420,
    price: 0,
    roomLimit: 8,
    aiLimit: 40,
    memberTrend: [
      { month: 'Oca', members: 7900 },
      { month: 'Sub', members: 8010 },
      { month: 'Mar', members: 8150 },
      { month: 'Nis', members: 8235 },
      { month: 'May', members: 8342 },
      { month: 'Haz', members: 8420 },
    ],
  },
  pro: {
    title: 'Profesyonel',
    totalMembers: 3210,
    price: 19,
    roomLimit: 30,
    aiLimit: 250,
    memberTrend: [
      { month: 'Oca', members: 2700 },
      { month: 'Sub', members: 2820 },
      { month: 'Mar', members: 2960 },
      { month: 'Nis', members: 3045 },
      { month: 'May', members: 3130 },
      { month: 'Haz', members: 3210 },
    ],
  },
  enterprise: {
    title: 'Kurumsal',
    totalMembers: 610,
    price: 79,
    roomLimit: 200,
    aiLimit: 5000,
    memberTrend: [
      { month: 'Oca', members: 420 },
      { month: 'Sub', members: 465 },
      { month: 'Mar', members: 498 },
      { month: 'Nis', members: 540 },
      { month: 'May', members: 578 },
      { month: 'Haz', members: 610 },
    ],
  },
};
