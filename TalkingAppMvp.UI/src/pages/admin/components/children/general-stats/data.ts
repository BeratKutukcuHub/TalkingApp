import { Activity, MessageSquare, Sparkles, UsersRound } from 'lucide-react';

export const KPI_ITEMS = [
  { label: 'Aktif Kullanıcı', value: '5,126', delta: '+7.8%', Icon: UsersRound },
  { label: 'Gönderilen Mesaj', value: '32,780', delta: '+9.4%', Icon: MessageSquare },
  { label: 'Grup Etkileşimi', value: '5,791', delta: '+6.2%', Icon: Activity },
  { label: 'AI Optimizasyonu', value: '9,211', delta: '+11.3%', Icon: Sparkles },
];

export const MESSAGE_TREND = [
  { day: 'Pzt', value: 4060 },
  { day: 'Sal', value: 4240 },
  { day: 'Çar', value: 4388 },
  { day: 'Per', value: 4512 },
  { day: 'Cum', value: 4685 },
  { day: 'Cmt', value: 4810 },
  { day: 'Paz', value: 4722 },
];

export const ACTIVE_TREND = [
  { month: 'Oca', value: 4320 },
  { month: 'Şub', value: 4473 },
  { month: 'Mar', value: 4612 },
  { month: 'Nis', value: 4760 },
  { month: 'May', value: 4928 },
  { month: 'Haz', value: 5126 },
];

export const EVENT_TYPE_VOLUME = [
  { eventType: 'Giriş Yapan', count: 5126 },
  { eventType: 'Gönderilen Mesaj', count: 32780 },
  { eventType: 'Grup Katılımı', count: 5791 },
  { eventType: 'AI Optimizasyonu', count: 9211 },
  { eventType: 'Yeni Grup', count: 1342 },
  { eventType: 'Plan Satışı', count: 924 },
];
