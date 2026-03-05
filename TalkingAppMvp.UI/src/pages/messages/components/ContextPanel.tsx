import type { ChatItem, ContextItem, NavKey } from '../types';

type ContextPanelProps = {
  activeNav: NavKey;
  isCompact: boolean;
  chatItems: ChatItem[];
  selectedChatId: string;
  onSelectChat: (chatId: string) => void;
  contextItems: ContextItem[];
  selectedContextId: string;
  onSelectContext: (itemId: string) => void;
};

const ContextPanel = ({
  activeNav,
  isCompact,
  chatItems,
  selectedChatId,
  onSelectChat,
  contextItems,
  selectedContextId,
  onSelectContext,
}: ContextPanelProps) => {
  const items = activeNav === 'chats' ? chatItems : contextItems;

  return (
    <div className="flex h-full min-h-0 flex-col p-2">
      <div className="min-h-0 flex-1 space-y-2 overflow-y-auto pr-1">
        {items.map((item) => {
          const isChatItem = activeNav === 'chats';
          const isActive = isChatItem ? item.id === selectedChatId : item.id === selectedContextId;
          const avatar = isChatItem ? (item as ChatItem).avatar : (item as ContextItem).avatar;
          const title = isChatItem ? (item as ChatItem).name : (item as ContextItem).title;
          const subtitle = isChatItem ? (item as ChatItem).preview : (item as ContextItem).subtitle;

          return (
            <button
              key={item.id}
              type="button"
              onClick={() => (isChatItem ? onSelectChat(item.id) : onSelectContext(item.id))}
              aria-label={`${title} - ${subtitle}`}
              title={title}
              className={`flex w-full items-center rounded-xl border px-2 py-2 text-left transition-all duration-300 ${
                isActive
                  ? 'border-[#FF9B51]/65 bg-[#FF9B51]/18'
                  : 'border-transparent bg-white/75 hover:border-[#BFC9D1]'
              } ${isCompact ? 'justify-center' : 'gap-2'} min-h-12`}
            >
              <div className="grid h-7 w-7 min-h-7 min-w-7 shrink-0 place-items-center rounded-lg bg-[#25343F] text-[9px] font-bold text-[#EAEFEF] sm:h-8 sm:w-8 sm:min-h-8 sm:min-w-8 sm:text-[10px]">
                {avatar}
              </div>

              {!isCompact && (
                <div className="min-w-0 flex-1">
                  <p className="truncate text-[11px] font-semibold text-[#25343F] sm:text-xs">{title}</p>
                  <p className="truncate text-[10px] text-[#25343F]/65 sm:text-[11px]">{subtitle}</p>
                </div>
              )}
            </button>
          );
        })}
      </div>
    </div>
  );
};

export default ContextPanel;
