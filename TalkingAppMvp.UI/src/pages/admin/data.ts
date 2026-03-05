import {
  FiActivity,
  FiBarChart2,
  FiMessageSquare,
  FiCreditCard,
  FiFileText,
  FiSettings,
  FiShield,
  FiUser,
  FiUsers,
} from 'react-icons/fi';
import type { AdminTabItem, AdminTabKey, HeroContent } from './types';

export const ADMIN_TAB_ITEMS: AdminTabItem[] = [
  { key: 'user', label: 'Profil', Icon: FiUser },
  { key: 'users', label: 'Kullanıcılar', Icon: FiUsers },
  { key: 'messages', label: 'Mesajlar', Icon: FiMessageSquare },
  { key: 'groups', label: 'Gruplar', Icon: FiUsers },
  { key: 'analytics', label: 'Analitik', Icon: FiBarChart2 },
  { key: 'moderation', label: 'Moderasyon', Icon: FiShield },
  { key: 'subscriptions', label: 'Abonelikler', Icon: FiCreditCard },
  { key: 'ai', label: 'AI Yönetimi', Icon: FiActivity },
  { key: 'reports', label: 'Raporlar', Icon: FiFileText },
  { key: 'settings', label: 'Ayarlar', Icon: FiSettings },
];

export const HERO_CONTENT: Record<AdminTabKey, HeroContent> = {
  user: {
    eyebrow: 'Profil Yönetimi',
    title: 'Kullanıcı Profili',
    description: 'Tekil kullanıcı profili, hesap durumu ve aktivite geçmişi.',
    Icon: FiUser,
    bullets: [
      'Kullanıcı profili ve hesap detayları buradan yönetilir.',
      'Aktivite geçmişi ve mesaj istatistikleri görüntülenir.',
      'Hesap durumu değişiklikleri tek panelden yapılır.',
    ],
  },
  users: {
    eyebrow: 'Kullanıcı Yönetimi',
    title: 'Tüm Kullanıcılar',
    description: 'Platform kullanıcılarının yönetimi ve toplu işlemler.',
    Icon: FiUsers,
    bullets: [
      'Aktif, pasif ve yasaklanmış hesapları görüntüleyin.',
      'Toplu mesaj gönderme ve bildirim özellikleri.',
      'Kullanıcı davranış analizi ve raporlama.',
    ],
  },
  messages: {
    eyebrow: 'Mesaj Yönetimi',
    title: 'Mesajlar',
    description: 'Platform genelindeki mesaj trafiği ve moderasyon.',
    Icon: FiMessageSquare,
    bullets: [
      'Gerçek zamanlı mesaj izleme ve moderasyon.',
      'AI optimize mesajların performans analizi.',
      'Şikayet edilen mesajlar için hızlı müdahale.',
    ],
  },
  groups: {
    eyebrow: 'Grup Yönetimi',
    title: 'Gruplar',
    description: 'Grup oluşturma, yönetimi ve moderasyon araçları.',
    Icon: FiUsers,
    bullets: [
      'Aktif grupların listesi ve üye sayıları.',
      'Grup kuralları ve moderasyon politikaları.',
      'Popüler grupların analizi ve öne çıkarma.',
    ],
  },
  analytics: {
    eyebrow: 'Platform Analitiği',
    title: 'Analitik',
    description: 'Kullanıcı davranışları ve platform performans metrikleri.',
    Icon: FiBarChart2,
    bullets: [
      'Günlük aktif kullanıcı ve mesaj sayısı.',
      'Grup katılımı ve etkileşim oranları.',
      'AI optimizasyon başarı metrikleri.',
    ],
  },
  moderation: {
    eyebrow: 'İçerik Moderasyonu',
    title: 'Moderasyon',
    description: 'İçerik denetimi ve kullanıcı davranış yönetimi.',
    Icon: FiShield,
    bullets: [
      'Otomatik içerik filtreleme ve moderasyon.',
      'Şikayet yönetimi ve hızlı müdahale.',
      'Kullanıcı yasaklama ve uyarı sistemleri.',
    ],
  },
  subscriptions: {
    eyebrow: 'Abonelik Yönetimi',
    title: 'Abonelikler',
    description: 'Free, Premium ve Advance planlarının yönetimi.',
    Icon: FiCreditCard,
    bullets: [
      'Abonelik geçişleri ve iptal işlemleri.',
      'Gelir analizi ve plan bazlı raporlar.',
      'Promosyon kodları ve kampanya yönetimi.',
    ],
  },
  ai: {
    eyebrow: 'AI Sistem Yönetimi',
    title: 'AI Yönetimi',
    description: 'Yapay zeka optimizasyon sistemlerinin kontrolü.',
    Icon: FiActivity,
    bullets: [
      'AI mesaj optimizasyon algoritmalarının performansı.',
      'Eşleştirme sistemi ayarları ve kalibrasyonu.',
      'AI model güncellemeleri ve test ortamı.',
    ],
  },
  reports: {
    eyebrow: 'Detaylı Raporlar',
    title: 'Raporlar',
    description: 'Platform kullanım ve performans raporları.',
    Icon: FiFileText,
    bullets: [
      'Kullanıcı davranış raporları.',
      'Platform büyüme ve etkileşim metrikleri.',
      'Gelir ve abonelik raporları.',
    ],
  },
  settings: {
    eyebrow: 'Platform Ayarları',
    title: 'Ayarlar',
    description: 'Genel platform yapılandırması ve ayarları.',
    Icon: FiSettings,
    bullets: [
      'Platform genel ayarları ve limitler.',
      'Güvenlik politikaları ve API anahtarları.',
      'Bildirim şablonları ve sistem mesajları.',
    ],
  },
  
};
