import type { ComponentType } from 'react';

export type NavKey = 'chats' | 'groups' | 'discover' | 'saved' | 'settings';

export type Message = {
  id: string;
  from: 'me' | 'them';
  text: string;
  time: string;
};

export type ChatItem = {
  id: string;
  name: string;
  avatar: string;
  preview: string;
  lastMessageAt: string;
  messages: Message[];
};

export type ContextItem = {
  id: string;
  title: string;
  subtitle: string;
  badge: string;
  avatar: string;
};

export type NavItem = {
  key: NavKey;
  label: string;
  icon: ComponentType<{ size?: number }>;
};
