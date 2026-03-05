import { MessageCircle, Users, Zap, Shield, Headphones } from 'lucide-react';
import type { Feature, Plan, Testimonial } from './types';

export const features: Feature[] = [
  {
    icon: MessageCircle,
    title: 'AI Optimize Edilmiş Mesajlaşma',
    description: 'Yapay zeka ile mesajlarınızı otomatik olarak optimize edin ve daha etkili iletişim sağlayın.',
  },
  {
    icon: Users,
    title: 'Grup Açma & Yönetimi',
    description: 'Kolayca yeni gruplar oluşturun, üyelerinizi yönetin ve işbirliğinizi artırın.',
  },
  {
    icon: Zap,
    title: 'Yeni İnsanlarla Tanışma',
    description: 'Akıllı eşleştirme sistemi ile ilgi alanlarınıza uygun yeni kişilerle bağlantı kurun.',
  },
  {
    icon: Shield,
    title: 'Popülerlik Sıralamaları',
    description: 'Grup ve kişisel sıralamalarda yer alın, etkileşiminizi artırın ve öne çıkın.',
  },
  {
    icon: Headphones,
    title: '24/7 Destek',
    description: 'Müşteri desteği ekibi her zaman yardımcı olmaya hazır.',
  },
  {
    icon: Zap,
    title: 'Hızlı & Güvenilir',
    description: 'Yüksek performanslı altyapı ile kesintisiz servis deneyimi yaşayın.',
  },
];

export const plans: Plan[] = [
  {
    name: 'Free',
    price: 'Ücretsiz',
    period: 'Her zaman',
    features: [
      'Temel mesajlaşma',
      '3 grup oluşturma',
      'Sınırlı AI optimizasyonu',
      'Temel sıralama sistemi',
      'Standart destek',
    ],
  },
  {
    name: 'Premium',
    price: '₺149',
    period: 'Aylık',
    popular: true,
    features: [
      'AI optimize mesajlaşma',
      'Sınırsız grup oluşturma',
      'Gelişmiş eşleştirme',
      'Popülerlik sıralamaları',
      'Öncelikli destek',
      'Dosya paylaşımı',
      'Özel profil',
    ],
  },
  {
    name: 'Advance',
    price: '₺299',
    period: 'Aylık',
    features: [
      'Tüm Premium özellikleri',
      'Gelişmiş AI özellikleri',
      'VIP eşleştirme',
      'En üst sıralama önceliği',
      '7/24 özel destek',
      'Analitik dashboard',
      'API erişimi',
      'Özel entegrasyonlar',
    ],
  },
];

export const testimonials: Testimonial[] = [
  {
    name: 'Ahmet Yılmaz',
    role: 'Startup Kurucusu',
    text: 'TalkingApp sayesinde ekibimizin iletişimi çok daha hızlı ve etkili hale geldi. Harika bir platform!',
    avatar: '👨‍💼',
  },
  {
    name: 'Zeynep Kaya',
    role: 'Proje Yöneticisi',
    text: 'Kullanıcı arayüzü çok sezgisel. Ekip üyelerim herhangi bir eğitim almadan hemen adapte oldu.',
    avatar: '👩‍💼',
  },
  {
    name: 'Can Demir',
    role: 'İş Analisti',
    text: 'Fiyatlandırma çok adil ve özellikler ihtiyaçlarımızı tam olarak karşılıyor.',
    avatar: '👨‍💻',
  },
];
