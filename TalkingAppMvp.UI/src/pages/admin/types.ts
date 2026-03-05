import type { ComponentType } from 'react';

export type AdminTabKey =
  | 'user'
  | 'users'
  | 'messages'
  | 'groups'
  | 'analytics'
  | 'moderation'
  | 'subscriptions'
  | 'ai'
  | 'reports'
  | 'settings';

export type AdminTabItem = {
  key: AdminTabKey;
  label: string;
  Icon: ComponentType<{ size?: number }>;
};

export type HeroContent = {
  eyebrow: string;
  title: string;
  description: string;
  bullets: string[];
  Icon: ComponentType<{ size?: number }>;
};
