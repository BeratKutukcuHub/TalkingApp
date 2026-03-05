import { useCallback, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

export interface Message {
  id: string;
  senderId: string;
  senderName: string;
  content: string;
  timestamp: Date;
  isGroupMessage: boolean;
  groupId?: string;
  receiverId?: string;
}

export interface GroupInfo {
  id: string;
  name: string;
  memberCount: number;
}

export interface SignalRState {
  connection: HubConnection | null;
  isConnected: boolean;
  isConnecting: boolean;
  connectionError: string | null;
  messages: Message[];
  groups: GroupInfo[];
  onlineUsers: string[];
}

const MAX_RETRY_ATTEMPTS = 5;
const RETRY_DELAY = 2000;

export const useSignalR = () => {
  const [state, setState] = useState<SignalRState>({
    connection: null,
    isConnected: false,
    isConnecting: false,
    connectionError: null,
    messages: [],
    groups: [],
    onlineUsers: [],
  });

  const retryCountRef = useRef(0);
  const reconnectTimeoutRef = useRef<number | null>(null);

  const getAuthToken = useCallback(() => {
    return localStorage.getItem('authToken');
  }, []);

  const createConnection = useCallback(async (): Promise<HubConnection> => {
    const token = getAuthToken();
    if (!token) {
      throw new Error('Authentication token not found');
    }

    const connection = new HubConnectionBuilder()
      .withUrl('https://localhost:5001/messageHub', {
        accessTokenFactory: () => token,
        transport: 1, // WebSockets
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (retryContext) => {
          if (retryContext.elapsedMilliseconds < 60000) {
            // İlk 60 saniye içinde her 2 saniyede bir dene
            return RETRY_DELAY;
          } else {
            // Sonra her 10 saniyede bir dene
            return 10000;
          }
        },
      })
      .configureLogging(LogLevel.Information)
      .build();

    return connection;
  }, [getAuthToken]);

  const setupEventHandlers = useCallback((connection: HubConnection) => {
    // Bağlantı olayları
    connection.onreconnecting(() => {
      setState(prev => ({ ...prev, isConnecting: true, connectionError: null }));
    });

    connection.onreconnected(() => {
      setState(prev => ({ ...prev, isConnected: true, isConnecting: false, connectionError: null }));
      retryCountRef.current = 0;
    });

    connection.onclose(() => {
      setState(prev => ({ ...prev, isConnected: false, isConnecting: false }));
    });

    // Mesaj olayları
    connection.on('ReceiveMessage', (message: Message) => {
      setState(prev => ({
        ...prev,
        messages: [...prev.messages, message],
      }));
    });

    connection.on('ReceiveGroupMessage', (message: Message) => {
      setState(prev => ({
        ...prev,
        messages: [...prev.messages, message],
      }));
    });

    // Grup olayları
    connection.on('GroupJoined', (group: GroupInfo) => {
      setState(prev => ({
        ...prev,
        groups: [...prev.groups.filter(g => g.id !== group.id), group],
      }));
    });

    connection.on('GroupLeft', (groupId: string) => {
      setState(prev => ({
        ...prev,
        groups: prev.groups.filter(g => g.id !== groupId),
      }));
    });

    connection.on('UserJoinedGroup', (userId: string, groupId: string) => {
      setState(prev => ({
        ...prev,
        groups: prev.groups.map(g =>
          g.id === groupId ? { ...g, memberCount: g.memberCount + 1 } : g
        ),
      }));
    });

    connection.on('UserLeftGroup', (userId: string, groupId: string) => {
      setState(prev => ({
        ...prev,
        groups: prev.groups.map(g =>
          g.id === groupId ? { ...g, memberCount: Math.max(0, g.memberCount - 1) } : g
        ),
      }));
    });

    connection.on('UserOnline', (userId: string) => {
      setState(prev => ({
        ...prev,
        onlineUsers: [...new Set([...prev.onlineUsers, userId])],
      }));
    });

    connection.on('UserOffline', (userId: string) => {
      setState(prev => ({
        ...prev,
        onlineUsers: prev.onlineUsers.filter(id => id !== userId),
      }));
    });

    connection.on('OnlineUsers', (userIds: string[]) => {
      setState(prev => ({
        ...prev,
        onlineUsers: userIds,
      }));
    });
  }, []);

  const connect = useCallback(async () => {
    if (state.isConnected || state.isConnecting) return;

    setState(prev => ({ ...prev, isConnecting: true, connectionError: null }));

    try {
      const connection = await createConnection();
      setupEventHandlers(connection);

      // Bağlantıyı başlat
      await connection.start();

      setState(prev => ({
        ...prev,
        connection,
        isConnected: true,
        isConnecting: false,
        connectionError: null,
      }));

      retryCountRef.current = 0;

    } catch (error) {
      console.error('SignalR connection failed:', error);
      setState(prev => ({
        ...prev,
        isConnected: false,
        isConnecting: false,
        connectionError: error instanceof Error ? error.message : 'Connection failed',
      }));

      // Retry logic
      if (retryCountRef.current < MAX_RETRY_ATTEMPTS) {
        retryCountRef.current++;
        reconnectTimeoutRef.current = setTimeout(() => {
          connect();
        }, RETRY_DELAY * retryCountRef.current);
      }
    }
  }, [state.isConnected, state.isConnecting, createConnection, setupEventHandlers]);

  const disconnect = useCallback(async () => {
    if (reconnectTimeoutRef.current) {
      clearTimeout(reconnectTimeoutRef.current);
      reconnectTimeoutRef.current = null;
    }

    if (state.connection) {
      try {
        await state.connection.stop();
      } catch (error) {
        console.error('Error stopping connection:', error);
      }

      setState(prev => ({
        ...prev,
        connection: null,
        isConnected: false,
        isConnecting: false,
        connectionError: null,
      }));
    }
  }, [state.connection]);

  // Grup işlemleri
  const joinGroup = useCallback(async (groupId: string) => {
    if (!state.connection || !state.isConnected) return false;

    try {
      await state.connection.invoke('JoinGroup', groupId);
      return true;
    } catch (error) {
      console.error('Error joining group:', error);
      return false;
    }
  }, [state.connection, state.isConnected]);

  const leaveGroup = useCallback(async (groupId: string) => {
    if (!state.connection || !state.isConnected) return false;

    try {
      await state.connection.invoke('LeaveGroup', groupId);
      return true;
    } catch (error) {
      console.error('Error leaving group:', error);
      return false;
    }
  }, [state.connection, state.isConnected]);

  const sendGroupMessage = useCallback(async (groupId: string, content: string) => {
    if (!state.connection || !state.isConnected) return false;

    try {
      await state.connection.invoke('SendGroupMessage', groupId, content);
      return true;
    } catch (error) {
      console.error('Error sending group message:', error);
      return false;
    }
  }, [state.connection, state.isConnected]);

  const sendPrivateMessage = useCallback(async (receiverId: string, content: string) => {
    if (!state.connection || !state.isConnected) return false;

    try {
      await state.connection.invoke('SendPrivateMessage', receiverId, content);
      return true;
    } catch (error) {
      console.error('Error sending private message:', error);
      return false;
    }
  }, [state.connection, state.isConnected]);

  // Component mount olduğunda bağlantıyı başlat
  useEffect(() => {
    const token = getAuthToken();
    if (token) {
      connect();
    }

    return () => {
      disconnect();
    };
  }, [connect, disconnect, getAuthToken]);

  // Token değiştiğinde yeniden bağlan
  useEffect(() => {
    const token = getAuthToken();
    if (token && !state.isConnected && !state.isConnecting) {
      connect();
    } else if (!token && state.isConnected) {
      disconnect();
    }
  }, [getAuthToken, state.isConnected, state.isConnecting, connect, disconnect]);

  return {
    ...state,
    connect,
    disconnect,
    joinGroup,
    leaveGroup,
    sendGroupMessage,
    sendPrivateMessage,
  };
};