import type { ContextItem } from '../../types';
import DashboardDetailView from './DashboardDetailView';

type SettingsViewProps = {
  activeItem: ContextItem;
};

const SettingsView = ({ activeItem }: SettingsViewProps) => {
  return (
    <DashboardDetailView
      eyebrow="Sistem Ayarlari"
      title="Mesaj Merkezi Ayarlari"
      helper="Dashboard uzerinden hangi ayar grubu secilirse sohbet deneyimi buna gore guncellenir."
      activeItem={activeItem}
      highlights={[
        'Bildirim seviyesi ekip onceligine gore ayarlanabilir.',
        'Hizli erisim komutlari kullanici bazli profil olarak saklanir.',
        'Guvenlik kayitlari zaman damgasi ile izlenebilir.',
      ]}
    />
  );
};

export default SettingsView;
