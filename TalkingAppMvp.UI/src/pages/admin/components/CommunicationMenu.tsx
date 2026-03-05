import { Inbox, SendHorizontal } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';

type CommunicationMenuProps = {
  onInboxClick: () => void;
  onComposeClick: () => void;
};

const CommunicationMenu = ({ onInboxClick, onComposeClick }: CommunicationMenuProps) => {
  return (
    <Card className="h-full min-h-0 overflow-auto lg:overflow-hidden">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <CardTitle className="text-[#25343F]">Iletisim</CardTitle>
        <CardDescription>Bir islem secerek devam edin.</CardDescription>
      </CardHeader>
      <CardContent className="grid min-h-0 grid-cols-1 gap-2 p-2 sm:gap-3 sm:p-3 md:grid-cols-2 lg:h-[calc(100%-73px)] lg:p-4">
        <button
          type="button"
          onClick={onInboxClick}
          className="rounded-xl border border-[#BFC9D1] bg-[#EAEFEF]/85 p-3 text-left transition hover:border-[#25343F]/40 sm:p-4"
        >
          <Inbox size={18} className="text-[#25343F]" />
          <p className="mt-2 text-sm font-semibold text-[#25343F]">Gelen Kutusu</p>
          <p className="mt-1 text-xs text-[#25343F]/85">Calisanlardan gelen mesajlari goruntule.</p>
        </button>
        <button
          type="button"
          onClick={onComposeClick}
          className="rounded-xl border border-[#BFC9D1] bg-[#EAEFEF]/85 p-3 text-left transition hover:border-[#25343F]/40 sm:p-4"
        >
          <SendHorizontal size={18} className="text-[#25343F]" />
          <p className="mt-2 text-sm font-semibold text-[#25343F]">Mesaj Gonder</p>
          <p className="mt-1 text-xs text-[#25343F]/85">Calisan veya ekiplere yeni mesaj olustur.</p>
        </button>
      </CardContent>
    </Card>
  );
};

export default CommunicationMenu;

