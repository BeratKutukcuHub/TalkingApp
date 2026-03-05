import { useState } from 'react';
import type { ContextItem } from '../../types';

type GroupsViewProps = {
  activeItem: ContextItem;
  onSendGroupMessage?: (groupId: string, content: string) => Promise<boolean>;
  signalRMessages?: any[];
};

const actionButtonClass =
  'rounded-lg border border-[#BFC9D1] bg-white px-2.5 py-1.5 text-[11px] font-semibold text-[#25343F] transition hover:border-[#25343F]/40 hover:bg-[#EAEFEF] sm:px-3 sm:py-2 sm:text-xs';

const GroupsView = ({ activeItem, onSendGroupMessage, signalRMessages = [] }: GroupsViewProps) => {
  const [messageText, setMessageText] = useState('');
  const [isSending, setIsSending] = useState(false);

  const handleSendMessage = async () => {
    if (!messageText.trim() || !onSendGroupMessage || isSending) return;

    setIsSending(true);
    try {
      const success = await onSendGroupMessage(activeItem.id, messageText.trim());
      if (success) {
        setMessageText('');
      }
    } catch (error) {
      console.error('Failed to send group message:', error);
    } finally {
      setIsSending(false);
    }
  };

  const handleKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSendMessage();
    }
  };
  return (
    <div className="flex h-full min-h-0 flex-col">
      <header className="shrink-0 border-b border-[#BFC9D1]/70 bg-[#EAEFEF]/65 px-2.5 py-1.5 sm:px-4 sm:py-3">
        <p className="text-[10px] font-semibold uppercase tracking-[0.14em] text-[#25343F]/65 sm:text-xs sm:tracking-[0.16em]">
          Gruplarim
        </p>
        <h3 className="mt-0.5 text-xs font-semibold text-[#25343F] sm:mt-1 sm:text-sm">{activeItem.title}</h3>
        <p className="mt-0.5 text-[11px] text-[#25343F]/70 sm:mt-1 sm:text-xs">{activeItem.subtitle}</p>
      </header>

      <div className="min-h-0 flex-1 overflow-y-auto bg-gradient-to-b from-[#f8fafb] to-[#e8eff2] px-2.5 py-2 sm:space-y-3 sm:px-4 sm:py-4">
        {/* Grup Mesajları */}
        <section className="mb-3 rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:mb-4 sm:p-4">
          <div className="flex items-center justify-between gap-3 mb-3">
            <div>
              <p className="text-[10px] font-semibold uppercase tracking-[0.12em] text-[#25343F]/50 sm:text-xs sm:tracking-[0.14em]">
                Grup Sohbeti
              </p>
              <h4 className="mt-1 text-xs font-semibold text-[#25343F] sm:text-base">Canlı Mesajlar</h4>
            </div>
            <span className="rounded-full bg-[#FF9B51]/18 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
              {signalRMessages.length} mesaj
            </span>
          </div>

          <div className="max-h-48 overflow-y-auto space-y-2 mb-3">
            {signalRMessages.length === 0 ? (
              <div className="text-center py-4 text-[#25343F]/60 text-xs">
                Henüz mesaj yok. İlk mesajı siz gönderin!
              </div>
            ) : (
              signalRMessages.map((message: any, index: number) => (
                <div key={index} className="flex justify-start">
                  <div className="max-w-[80%] rounded-2xl border border-[#BFC9D1]/70 bg-[#EAEFEF] px-3 py-2 text-xs text-[#25343F] shadow-sm">
                    <p className="font-semibold text-[10px] text-[#25343F]/70">{message.senderName || 'Kullanıcı'}</p>
                    <p>{message.content}</p>
                    <p className="mt-1 text-[9px] text-[#25343F]/60">
                      {new Date(message.timestamp).toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' })}
                    </p>
                  </div>
                </div>
              ))
            )}
          </div>

          <div className="flex gap-2">
            <textarea
              value={messageText}
              onChange={(e) => setMessageText(e.target.value)}
              onKeyPress={handleKeyPress}
              placeholder="Grup mesajınızı yazın..."
              className="flex-1 resize-none rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-xs text-[#25343F] placeholder:text-[#25343F]/60 focus:border-[#FF9B51] focus:outline-none"
              rows={2}
              disabled={isSending}
            />
            <button
              onClick={handleSendMessage}
              disabled={!messageText.trim() || isSending}
              className="rounded-xl bg-[#FF9B51] px-3 py-2 text-xs font-semibold text-white transition-colors hover:bg-[#FF9B51]/90 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {isSending ? '...' : 'Gönder'}
            </button>
          </div>
        </section>

        {/* Grup Yönetimi */}
        {/* Grup Yönetimi */}
        <section className="rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:p-4">
          <div className="flex items-center justify-between gap-3">
            <div>
              <p className="text-[10px] font-semibold uppercase tracking-[0.12em] text-[#25343F]/50 sm:text-xs sm:tracking-[0.14em]">
                Grup Yonetimi
              </p>
              <h4 className="mt-1 text-xs font-semibold text-[#25343F] sm:text-base">Uyeler ve Yetkiler</h4>
            </div>
            <span className="rounded-full bg-[#FF9B51]/18 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
              {activeItem.badge}
            </span>
          </div>

          <div className="mt-3 grid grid-cols-1 gap-2 sm:mt-4 sm:grid-cols-3">
            <button type="button" className={actionButtonClass}>
              Uye Davet Et
            </button>
            <button type="button" className={actionButtonClass}>
              Uye Cikar
            </button>
            <button type="button" className={actionButtonClass}>
              Yetki Ver
            </button>
          </div>
        </section>

        <section className="rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:p-4">
          <p className="text-[10px] font-semibold uppercase tracking-[0.12em] text-[#25343F]/50 sm:text-xs sm:tracking-[0.14em]">
            Yetki Dagilimi
          </p>
          <div className="mt-3 space-y-2">
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Admin: 2 uye - grup ayarlari ve uye yonetimi
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Moderator: 3 uye - mesaj duzenleme ve sabitleme
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Uye: 14 kisi - standart yazma ve dosya paylasimi
            </div>
          </div>
        </section>
      </div>
    </div>
  );
};

export default GroupsView;
