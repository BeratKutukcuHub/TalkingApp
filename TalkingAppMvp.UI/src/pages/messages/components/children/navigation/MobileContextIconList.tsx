import type { ChatItem, ContextItem, NavKey } from '../../../types';

type MobileContextIconListProps = {
  activeNav: NavKey;
  chats: ChatItem[];
  contexts: ContextItem[];
  selectedChatId: string;
  selectedContextId: string;
  onSelectChat: (id: string) => void;
  onSelectContext: (id: string) => void;
};

const MobileContextIconList = ({
  activeNav,
  chats,
  contexts,
  selectedChatId,
  selectedContextId,
  onSelectChat,
  onSelectContext,
}: MobileContextIconListProps) => {
  const isChatMode = activeNav === 'chats';
  const items = isChatMode ? chats : contexts;
  const selectedId = isChatMode ? selectedChatId : selectedContextId;

  return (
    <div className="flex h-full min-h-0 flex-col p-1.5">
      <div className="min-h-0 flex-1 space-y-1 overflow-y-auto">
        {items.map((item) => {
          const isSelected = item.id === selectedId;
          const label = isChatMode ? (item as ChatItem).name : (item as ContextItem).title;
          const avatar = isChatMode ? (item as ChatItem).avatar : (item as ContextItem).avatar;

          return (
            <button
              key={item.id}
              type="button"
              onClick={() => (isChatMode ? onSelectChat(item.id) : onSelectContext(item.id))}
              aria-label={label}
              title={label}
              className={`grid h-9 w-full place-items-center rounded-lg border transition ${
                isSelected ? 'border-[#FF9B51]/80 bg-[#FF9B51]/20' : 'border-transparent bg-white/75 hover:border-[#BFC9D1]'
              }`}
            >
              <span className="grid h-6 w-6 place-items-center rounded-md bg-[#25343F] text-[9px] font-bold text-[#EAEFEF]">{avatar}</span>
            </button>
          );
        })}
      </div>
    </div>
  );
};

export default MobileContextIconList;
