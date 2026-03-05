import { useState } from 'react';
import type { ChatItem } from '../../types';

type ChatsViewProps = {
  activeChat: ChatItem;
  onSendPrivateMessage?: (receiverId: string, content: string) => Promise<boolean>;
};

const ChatsView = ({ activeChat, onSendPrivateMessage }: ChatsViewProps) => {
  const [messageText, setMessageText] = useState('');
  const [isSending, setIsSending] = useState(false);

  const handleSendMessage = async () => {
    if (!messageText.trim() || !onSendPrivateMessage || isSending) return;

    setIsSending(true);
    try {
      const success = await onSendPrivateMessage(activeChat.id, messageText.trim());
      if (success) {
        setMessageText('');
      }
    } catch (error) {
      console.error('Failed to send message:', error);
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
      <header className="flex shrink-0 items-center justify-between border-b border-[#BFC9D1]/70 bg-[#EAEFEF]/65 px-2.5 py-1.5 sm:px-4 sm:py-2">
        <div>
          <p className="text-[10px] font-semibold uppercase tracking-[0.14em] text-[#25343F]/65 sm:text-xs sm:tracking-[0.16em]">
            Aktif Sohbet
          </p>
          <h3 className="text-xs font-semibold text-[#25343F] sm:text-sm">{activeChat.name}</h3>
        </div>
        <span className="rounded-full bg-[#FF9B51]/18 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
          Son gorusme: {activeChat.lastMessageAt}
        </span>
      </header>

      <div className="min-h-0 flex-1 overflow-y-auto bg-gradient-to-b from-[#f8fafb] to-[#e8eff2] px-2.5 py-2 sm:px-4 sm:py-3">
        <div className="flex min-h-full flex-col justify-end gap-1.5 sm:gap-3">
          {activeChat.messages.map((message) => {
            const isMine = message.from === 'me';
            return (
              <div key={message.id} className={`flex ${isMine ? 'justify-end' : 'justify-start'}`}>
                <div
                  className={`max-w-[82%] rounded-2xl px-2 py-1.5 text-[11px] shadow-sm sm:max-w-[70%] sm:px-3 sm:py-2 sm:text-sm ${
                    isMine
                      ? 'bg-[#25343F] text-[#EAEFEF]'
                      : 'border border-[#BFC9D1]/70 bg-white text-[#25343F]'
                  }`}
                >
                  <p>{message.text}</p>
                  <p className={`mt-1 text-[9px] sm:text-[10px] ${isMine ? 'text-[#EAEFEF]' : 'text-[#25343F]/90'}`}>
                    {message.time}
                  </p>
                </div>
              </div>
            );
          })}
        </div>
      </div>

      <footer className="shrink-0 border-t border-[#BFC9D1]/70 bg-white/70 p-2 sm:p-3">
        <div className="flex gap-2">
          <textarea
            value={messageText}
            onChange={(e) => setMessageText(e.target.value)}
            onKeyPress={handleKeyPress}
            placeholder="Mesajınızı yazın..."
            className="flex-1 resize-none rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-xs text-[#25343F] placeholder:text-[#25343F]/60 focus:border-[#FF9B51] focus:outline-none sm:text-sm"
            rows={1}
            disabled={isSending}
          />
          <button
            onClick={handleSendMessage}
            disabled={!messageText.trim() || isSending}
            className="rounded-xl bg-[#FF9B51] px-4 py-2 text-xs font-semibold text-white transition-colors hover:bg-[#FF9B51]/90 disabled:opacity-50 disabled:cursor-not-allowed sm:text-sm"
          >
            {isSending ? 'Gönderiliyor...' : 'Gönder'}
          </button>
        </div>
      </footer>
    </div>
  );
};

export default ChatsView;
