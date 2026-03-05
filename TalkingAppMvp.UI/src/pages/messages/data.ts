import {
  FiBarChart2,
  FiBookmark,
  FiMessageCircle,
  FiSettings,
  FiUsers,
} from 'react-icons/fi';
import type { ChatItem, ContextItem, NavItem, NavKey } from './types';

export const NAV_ITEMS: NavItem[] = [
  { key: 'chats', label: 'Sohbetler', icon: FiMessageCircle },
  { key: 'groups', label: 'Gruplarım', icon: FiUsers },
  { key: 'discover', label: 'Keşfet', icon: FiBarChart2 },
  { key: 'saved', label: 'Kaydedilenler', icon: FiBookmark },
  { key: 'settings', label: 'Ayarlar', icon: FiSettings },
];

export const CHAT_ITEMS: ChatItem[] = [
  {
    id: 'c1',
    name: 'Ahmet K.',
    avatar: 'AK',
    preview: 'Yarınki parti için planlar hazır mı?',
    lastMessageAt: '14:22',
    messages: [
      { id: 'm1', from: 'them', text: 'Selam! Yarınki parti için mekan ayarladım.', time: '14:15' },
      { id: 'm2', from: 'me', text: 'Harika! Saat kaçta buluşalım?', time: '14:18' },
      { id: 'm3', from: 'them', text: 'Yarınki parti için planlar hazır mı?', time: '14:22' },
      { id: 'm4', from: 'me', text: 'Evet, müzik listesini hazırladım bile!', time: '14:25' },
    ],
  },
  {
    id: 'c2',
    name: 'Teknoloji Grubu',
    avatar: 'TG',
    preview: 'Yeni AI özelliği süper çalışıyor!',
    lastMessageAt: '13:45',
    messages: [
      { id: 'm5', from: 'them', text: 'Yeni AI mesaj optimizasyonu harika!', time: '13:40' },
      { id: 'm6', from: 'me', text: 'Kesinlikle, mesajlarım çok daha etkili oldu.', time: '13:42' },
      { id: 'm7', from: 'them', text: 'Yeni AI özelliği süper çalışıyor!', time: '13:45' },
    ],
  },
  {
    id: 'c3',
    name: 'Spor Severler',
    avatar: 'SS',
    preview: 'Bu haftaki maç için taraftar grubu kurduk',
    lastMessageAt: '12:30',
    messages: [
      { id: 'm8', from: 'them', text: 'Bu haftaki maç için taraftar grubu kurduk.', time: '12:25' },
      { id: 'm9', from: 'me', text: 'Katılmak istiyorum! Detayları paylaşır mısın?', time: '12:28' },
      { id: 'm10', from: 'them', text: 'Bu haftaki maç için taraftar grubu kurduk', time: '12:30' },
    ],
  },
];

export const CONTEXT_ITEMS: Record<Exclude<NavKey, 'chats'>, ContextItem[]> = {
  groups: [
    {
      id: 'g1',
      title: 'Teknoloji Grubu',
      subtitle: 'AI ve yazılım tartışmaları',
      badge: '12 Üye',
      avatar: 'TG',
    },
    {
      id: 'g2',
      title: 'Spor Severler',
      subtitle: 'Maç yorumları ve haberler',
      badge: '8 Üye',
      avatar: 'SS',
    },
  ],
  discover: [
    {
      id: 'd1',
      title: 'Yeni İnsanlar',
      subtitle: 'İlgi alanlarınıza göre eşleşmeler',
      badge: 'Keşfet',
      avatar: '🔍',
    },
    {
      id: 'd2',
      title: 'Popüler Gruplar',
      subtitle: 'En çok katılım alan gruplar',
      badge: 'Trend',
      avatar: '📈',
    },
  ],
  saved: [
    {
      id: 's1',
      title: 'Önemli Mesajlar',
      subtitle: 'Kaydedilen mesajlarınız',
      badge: '5 Mesaj',
      avatar: '📌',
    },
  ],
  settings: [
    {
      id: 'st1',
      title: 'Hesap Ayarları',
      subtitle: 'Profil ve gizlilik ayarları',
      badge: 'Ayarlar',
      avatar: '⚙️',
    },
    {
      id: 'st2',
      title: 'Bildirimler',
      subtitle: 'Bildirim tercihleri',
      badge: 'Bildirim',
      avatar: '🔔',
    },
  ],
};
