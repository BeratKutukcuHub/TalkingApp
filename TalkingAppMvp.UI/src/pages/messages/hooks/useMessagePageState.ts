import { useMemo, useState } from 'react';
import { CHAT_ITEMS, CONTEXT_ITEMS } from '../data';
import type { NavKey } from '../types';

export const useMessagePageState = () => {
  const [isRailExpanded, setIsRailExpanded] = useState(false);
  const [isMobileTabsOpen, setIsMobileTabsOpen] = useState(false);
  const [activeNav, setActiveNav] = useState<NavKey>('chats');
  const [selectedChatId, setSelectedChatId] = useState(CHAT_ITEMS[0]?.id ?? '');
  const [selectedContextIds, setSelectedContextIds] = useState({
    groups: CONTEXT_ITEMS.groups[0]?.id ?? '',
    discover: CONTEXT_ITEMS.discover[0]?.id ?? '',
    saved: CONTEXT_ITEMS.saved[0]?.id ?? '',
    settings: CONTEXT_ITEMS.settings[0]?.id ?? '',
  });

  const activeChat = useMemo(
    () => CHAT_ITEMS.find((chat) => chat.id === selectedChatId) ?? CHAT_ITEMS[0],
    [selectedChatId],
  );

  const activeContextItems = activeNav === 'chats' ? [] : CONTEXT_ITEMS[activeNav];
  const activeContextId = activeNav === 'chats' ? '' : selectedContextIds[activeNav];
  const activeContextItem =
    activeNav === 'chats'
      ? null
      : CONTEXT_ITEMS[activeNav].find((item) => item.id === selectedContextIds[activeNav]) ?? CONTEXT_ITEMS[activeNav][0];

  const handleSelectContext = (itemId: string) => {
    if (activeNav === 'chats') {
      return;
    }

    setSelectedContextIds((prev) => ({
      ...prev,
      [activeNav]: itemId,
    }));
  };

  const handleSelectNav = (key: NavKey) => {
    setActiveNav(key);
    setIsMobileTabsOpen(false);
  };

  return {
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
  };
};
