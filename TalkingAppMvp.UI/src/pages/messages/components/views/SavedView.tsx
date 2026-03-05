import type { ContextItem } from '../../types';
import DashboardDetailView from './DashboardDetailView';

type SavedViewProps = {
  activeItem: ContextItem;
};

const SavedView = ({ activeItem }: SavedViewProps) => {
  return (
    <DashboardDetailView
      eyebrow="Kaydedilenler"
      title="Kayitli Icerik Kutuphanesi"
      helper="Sol panelde secilen kayitli ogeye gore icerik kartlari ve detaylar degisir."
      activeItem={activeItem}
      highlights={[
        'Hazir sablonlar takima gore kategorilendirildi.',
        'Sabitlenen notlar tek tikla sohbet kutusuna eklenebilir.',
        'Favori icerikler son kullanim tarihine gore siralanir.',
      ]}
    />
  );
};

export default SavedView;
