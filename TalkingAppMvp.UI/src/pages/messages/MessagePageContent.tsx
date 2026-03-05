import type { ChatItem, ContextItem, NavKey } from './types';
import type { Message } from '../../hooks/useSignalR';
import DesktopMessagesLayout from './components/children/DesktopMessagesLayout';
import MobileMessagesLayout from './components/children/MobileMessagesLayout';
import MobileContextIconList from './components/children/navigation/MobileContextIconList';
import MobileTabButtons from './components/children/navigation/MobileTabButtons';
import RailNavButtons from './components/children/navigation/RailNavButtons';
import ContextPanel from './components/ContextPanel';
import MessageMainView from './components/children/MessageMainView';
import ConnectionStatusIndicator from './components/ConnectionStatusIndicator';
import { CHAT_ITEMS, NAV_ITEMS } from './data';

export type MessagePageContentProps = {
  isRailExpanded: boolean;
  isViewVisible: boolean;
  isMobileTabsOpen: boolean;
  activeNav: NavKey;
  selectedChatId: string;
  activeChat: ChatItem;
  activeContextItems: ContextItem[];
  activeContextId: string;
  activeContextItem: ContextItem | null;
  onRailEnter: () => void;
  onRailLeave: () => void;
  onOpenTabs: () => void;
  onCloseTabs: () => void;
  onSelectNav: (key: NavKey) => void;
  onSelectChat: (id: string) => void;
  onSelectContext: (id: string) => void;
  isConnected: boolean;
  isConnecting: boolean;
  connectionError: string | null;
  joinGroup: (groupId: string) => Promise<boolean>;
  sendGroupMessage: (groupId: string, content: string) => Promise<boolean>;
  sendPrivateMessage: (receiverId: string, content: string) => Promise<boolean>;
  signalRMessages: Message[];
};

const MessagePageContent = ({
  isRailExpanded,
  isViewVisible,
  isMobileTabsOpen,
  activeNav,
  selectedChatId,
  activeChat,
  activeContextItems,
  activeContextId,
  activeContextItem,
  onRailEnter,
  onRailLeave,
  onOpenTabs,
  onCloseTabs,
  onSelectNav,
  onSelectChat,
  onSelectContext,
  isConnected,
  isConnecting,
  connectionError,
  sendGroupMessage,
  sendPrivateMessage,
  signalRMessages,
}: MessagePageContentProps) => {
  return (
    <section className="h-full min-h-0 overflow-hidden rounded-2xl border border-[#BFC9D1]/70 bg-gradient-to-br from-white/85 via-[#eef3f4] to-[#d9e2e8] p-1.5 shadow-[0_24px_80px_rgba(37,52,63,0.14)] md:rounded-3xl md:p-2">
      <ConnectionStatusIndicator
        isConnected={isConnected}
        isConnecting={isConnecting}
        connectionError={connectionError}
      />

      <DesktopMessagesLayout
        isRailExpanded={isRailExpanded}
        isViewVisible={isViewVisible}
        onRailEnter={onRailEnter}
        onRailLeave={onRailLeave}
        railButtons={<RailNavButtons items={NAV_ITEMS} activeNav={activeNav} isRailExpanded={isRailExpanded} onSelect={onSelectNav} />}
        contextPanel={
          <ContextPanel
            activeNav={activeNav}
            isCompact={isRailExpanded}
            chatItems={CHAT_ITEMS}
            selectedChatId={selectedChatId}
            onSelectChat={onSelectChat}
            contextItems={activeContextItems}
            selectedContextId={activeContextId}
            onSelectContext={onSelectContext}
          />
        }
        mainView={
          <MessageMainView
            activeNav={activeNav}
            activeChat={activeChat}
            activeContextItem={activeContextItem}
            onSendGroupMessage={sendGroupMessage}
            onSendPrivateMessage={sendPrivateMessage}
            signalRMessages={signalRMessages}
          />
        }
        /* desktop-only layout; mobile controls handled by separate component */
      />

      {/* mobile overlay layout */}
      <MobileMessagesLayout
        isMobileTabsOpen={isMobileTabsOpen}
        isViewVisible={isViewVisible}
        onOpenTabs={onOpenTabs}
        onCloseTabs={onCloseTabs}
        mobileContextIcons={
          <MobileContextIconList
            activeNav={activeNav}
            chats={CHAT_ITEMS}
            contexts={activeContextItems}
            selectedChatId={selectedChatId}
            selectedContextId={activeContextId}
            onSelectChat={onSelectChat}
            onSelectContext={onSelectContext}
          />
        }
        mobileTabs={
          <MobileTabButtons
            items={NAV_ITEMS}
            activeNav={activeNav}
            onSelect={onSelectNav}
          />
        }
        mainView={
          <MessageMainView
            activeNav={activeNav}
            activeChat={activeChat}
            activeContextItem={activeContextItem}
            onSendGroupMessage={sendGroupMessage}
            onSendPrivateMessage={sendPrivateMessage}
            signalRMessages={signalRMessages}
          />
        }
      />
    </section>
  );
};

export default MessagePageContent;
