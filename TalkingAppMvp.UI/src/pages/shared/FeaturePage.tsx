import { useLocation } from 'react-router-dom';
import FAQAccordion from '../../components/FAQAccordion';

const TITLES: Record<string, { title: string; description: string }> = {
  '/app/popular-groups': {
    title: 'En Popüler Gruplar',
    description: 'En aktif ve yüksek etkileşim alan topluluklar burada gösterilecek.',
  },
  '/app/popular-people': {
    title: 'En Popüler Kişiler',
    description: 'Mesajlaşma etkileşimi yüksek kullanıcıların listesi bu alana gelecek.',
  },
  '/app/faq': {
    title: 'Sıkça Sorulan Sorular',
    description: 'Ürün kullanımı ve abonelik hakkında sık sorulan sorular burada toplanacak.',
  },
};

const FAQ_ITEMS = [
  {
    question: 'TalkingApp nedir?',
    answer: 'TalkingApp, AI destekli modern bir mesajlaşma platformudur. Grup oluşturma, yeni insanlarla tanışma ve popülerlik sıralamaları gibi özelliklerle sosyal deneyiminizi zenginleştirir.',
  },
  {
    question: 'AI mesaj optimizasyonu nasıl çalışır?',
    answer: 'Mesajlarınızı yazarken AI algoritmalarımız otomatik olarak dilinizi iyileştirir, daha etkili iletişim sağlar ve yazım hatalarını düzeltir.',
  },
  {
    question: 'Grup oluşturma limiti nedir?',
    answer: 'Free plan ile 3 grup oluşturabilir, Premium plan ile sınırsız grup oluşturabilir, Advance plan ile ek olarak özel gruplar oluşturabilirsiniz.',
  },
  {
    question: 'Yeni insanlarla nasıl tanışırım?',
    answer: 'Keşfet sekmesinden ilgi alanlarınıza göre eşleştirilen kişileri bulabilir, mesajlaşmaya başlayabilirsiniz.',
  },
  {
    question: 'Popülerlik sıralaması nasıl hesaplanır?',
    answer: 'Mesaj etkileşimi, grup katılımı ve genel aktivite puanlarınızla hesaplanan bir skorlama sistemidir.',
  },
  {
    question: 'Güvenliğim nasıl sağlanır?',
    answer: 'Tüm mesajlar şifrelenir, kişisel bilgileriniz korunur ve moderasyon sistemiyle güvenli bir ortam sağlarız.',
  },
  {
    question: 'Planlarımı nasıl değiştirebilirim?',
    answer: 'Ayarlar bölümünden istediğiniz zaman planınızı yükseltebilir veya düşürebilirsiniz.',
  },
  {
    question: 'Destek nasıl alabilirim?',
    answer: '24/7 canlı destek ekibimizle iletişime geçebilirsiniz. Premium ve Advance kullanıcılarımıza öncelikli destek veriyoruz.',
  },
];

const FeaturePage = () => {
  const location = useLocation();
  const content =
    TITLES[location.pathname] ??
    ({
      title: 'Sayfa',
      description: 'Bu alan yakında içerik ile doldurulacak.',
    } as const);

  if (location.pathname === '/app/faq') {
    return (
      <section className="h-full min-h-0 overflow-auto rounded-3xl border border-[#BFC9D1]/70 bg-white/90 p-6 shadow-sm">
        <p className="text-xs font-semibold uppercase tracking-[0.18em] text-[#25343F]/60">TalkingApp</p>
        <h2 className="mt-2 text-2xl font-semibold text-[#25343F]">{content.title}</h2>
        <p className="mt-2 text-sm text-[#25343F]/75">{content.description}</p>

        <div className="mt-8">
          <FAQAccordion items={FAQ_ITEMS} />
        </div>
      </section>
    );
  }

  return (
    <section className="h-full min-h-0 overflow-auto rounded-3xl border border-[#BFC9D1]/70 bg-white/90 p-6 shadow-sm">
      <p className="text-xs font-semibold uppercase tracking-[0.18em] text-[#25343F]/60">TalkingApp</p>
      <h2 className="mt-2 text-2xl font-semibold text-[#25343F]">{content.title}</h2>
      <p className="mt-2 text-sm text-[#25343F]/75">{content.description}</p>

      <div className="mt-5 rounded-2xl border border-dashed border-[#BFC9D1] bg-[#EAEFEF]/70 p-6 text-sm text-[#25343F]/70">
        Bu sayfa için ana içerik yapısı bir sonraki adımda birlikte detaylandırılabilir.
      </div>
    </section>
  );
};

export default FeaturePage;
