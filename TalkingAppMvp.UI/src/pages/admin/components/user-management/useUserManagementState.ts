import { useMemo, useState } from 'react';
import { INITIAL_USERS } from './data';
import { filterUsers } from './helpers';
import type { DetailView, Subscription, UserRecord, UserRole } from './types';

export const useUserManagementState = () => {
  const [users, setUsers] = useState(INITIAL_USERS);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedUserId, setSelectedUserId] = useState<string | null>(null);
  const [detailView, setDetailView] = useState<DetailView>('overview');
  const [editingRole, setEditingRole] = useState<UserRole>('User');
  const [editingSubscription, setEditingSubscription] = useState<Subscription>('Free');
  const [showBlockConfirm, setShowBlockConfirm] = useState(false);

  const selectedUser = useMemo(
    () => (selectedUserId ? users.find((user) => user.id === selectedUserId) ?? null : null),
    [selectedUserId, users],
  );

  const filteredUsers = useMemo(() => filterUsers(users, searchTerm), [users, searchTerm]);

  const hasChanges = !!selectedUser && (editingRole !== selectedUser.role || editingSubscription !== selectedUser.subscription);

  const handleSelectUser = (user: UserRecord) => {
    setSelectedUserId(user.id);
    setDetailView('overview');
    setShowBlockConfirm(false);
    setEditingRole(user.role);
    setEditingSubscription(user.subscription);
  };

  const handleUpdateUser = () => {
    if (!selectedUser || !hasChanges) {
      return;
    }
    setUsers((prev) =>
      prev.map((user) =>
        user.id === selectedUser.id
          ? {
              ...user,
              role: editingRole,
              subscription: editingSubscription,
            }
          : user,
      ),
    );
  };

  const handleToggleBlock = () => {
    if (!selectedUser) {
      return;
    }
    if (!selectedUser.blocked) {
      setShowBlockConfirm(true);
      return;
    }
    setUsers((prev) => prev.map((user) => (user.id === selectedUser.id ? { ...user, blocked: false } : user)));
  };

  const confirmBlockUser = () => {
    if (!selectedUser) {
      return;
    }
    setUsers((prev) => prev.map((user) => (user.id === selectedUser.id ? { ...user, blocked: true } : user)));
    setShowBlockConfirm(false);
  };

  return {
    users,
    searchTerm,
    setSearchTerm,
    detailView,
    setDetailView,
    selectedUser,
    filteredUsers,
    editingRole,
    setEditingRole,
    editingSubscription,
    setEditingSubscription,
    hasChanges,
    showBlockConfirm,
    setShowBlockConfirm,
    handleSelectUser,
    handleUpdateUser,
    handleToggleBlock,
    confirmBlockUser,
  };
};
