import { useEffect, useState, useLayoutEffect } from 'react';
import { useMessagePageState } from './hooks/useMessagePageState';
import { useSignalR } from '../../hooks/useSignalR';
import MessagePageContent from './MessagePageContent';

const MessagePage = () => {
  const {
    isRailExpanded,
    setIsRailExpanded,
      isMobileTabsOpen,
    setIsMobileTabsOpen,
    activeNav,
    selectedChatId,
    setSelectedChatId,
    activeChat,
    activeContextItems,
    activeContextId,
    activeContextItem,
    handleSelectContext,
    handleSelectNav,
  } = useMessagePageState();

  const {
    isConnected,
    isConnecting,
    connectionError,
    messages: signalRMessages,
    joinGroup,
    sendGroupMessage,
    sendPrivateMessage,
  } = useSignalR();

  const [isViewVisible, setIsViewVisible] = useState(true);

  useLayoutEffect(() => {
    const hideTimer = window.setTimeout(() => setIsViewVisible(false), 0);
    const showTimer = window.setTimeout(() => setIsViewVisible(true), 60);
    return () => {
      window.clearTimeout(hideTimer);
      window.clearTimeout(showTimer);
    };
  }, [activeNav, selectedChatId, activeContextId]);

  useEffect(() => {
    if (activeContextItem && activeNav === 'groups' && isConnected) {
      joinGroup(activeContextItem.id);
    }
  }, [activeContextItem, activeNav, isConnected, joinGroup]);

  return (
    <MessagePageContent
      isRailExpanded={isRailExpanded}
      isViewVisible={isViewVisible}
      isMobileTabsOpen={isMobileTabsOpen}
      activeNav={activeNav}
      selectedChatId={selectedChatId}
      activeChat={activeChat}
      activeContextItems={activeContextItems}
      activeContextId={activeContextId}
      activeContextItem={activeContextItem}
      onRailEnter={() => setIsRailExpanded(true)}
      onRailLeave={() => setIsRailExpanded(false)}
      onOpenTabs={() => setIsMobileTabsOpen(true)}
      onCloseTabs={() => setIsMobileTabsOpen(false)}
      onSelectNav={handleSelectNav}
      onSelectChat={setSelectedChatId}
      onSelectContext={handleSelectContext}
      isConnected={isConnected}
      isConnecting={isConnecting}
      connectionError={connectionError}
      joinGroup={joinGroup}
      sendGroupMessage={sendGroupMessage}
      sendPrivateMessage={sendPrivateMessage}
      signalRMessages={signalRMessages}
    />
  );
};

export default MessagePage;
