import type { ChatItem, ContextItem, NavKey } from '../../types';
import ChatsView from '../views/ChatsView';
import GroupsView from '../views/GroupsView';
import SavedView from '../views/SavedView';
import SettingsView from '../views/SettingsView';
import StatsView from '../views/StatsView';

type MessageMainViewProps = {
  activeNav: NavKey;
  activeChat: ChatItem;
  activeContextItem: ContextItem | null;
  onSendGroupMessage?: (groupId: string, content: string) => Promise<boolean>;
  onSendPrivateMessage?: (receiverId: string, content: string) => Promise<boolean>;
  signalRMessages?: any[];
};

const MessageMainView = ({
  activeNav,
  activeChat,
  activeContextItem,
  onSendGroupMessage,
  onSendPrivateMessage,
  signalRMessages = []
}: MessageMainViewProps) => {
  if (activeNav === 'chats') {
    return <ChatsView activeChat={activeChat} onSendPrivateMessage={onSendPrivateMessage} />;
  }

  if (!activeContextItem) {
    return null;
  }

  switch (activeNav) {
    case 'groups':
      return <GroupsView activeItem={activeContextItem} onSendGroupMessage={onSendGroupMessage} signalRMessages={signalRMessages} />;
    case 'discover':
      return <StatsView activeItem={activeContextItem} />;
    case 'saved':
      return <SavedView activeItem={activeContextItem} />;
    case 'settings':
      return <SettingsView activeItem={activeContextItem} />;
    default:
      return null;
  }
};

export default MessageMainView;
