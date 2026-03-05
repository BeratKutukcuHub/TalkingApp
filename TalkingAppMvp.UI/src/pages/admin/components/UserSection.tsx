import UserActionsPanel from './UserActionsPanel';
import UserDetailOverview from './user-management/UserDetailOverview';
import UserSearchPanel from './user-management/UserSearchPanel';
import { useUserManagementState } from './user-management/useUserManagementState';

const UserSection = () => {
  const {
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
  } = useUserManagementState();

  if (!selectedUser) {
    return (
      <UserSearchPanel
        searchTerm={searchTerm}
        onSearchChange={setSearchTerm}
        filteredUsers={filteredUsers}
        onSelectUser={handleSelectUser}
      />
    );
  }

  const currentUser = users.find((user) => user.id === selectedUser.id) ?? selectedUser;

  if (detailView === 'actions') {
    return (
      <UserActionsPanel
        userName={currentUser.fullName}
        role={editingRole}
        subscription={editingSubscription}
        blocked={currentUser.blocked}
        hasChanges={hasChanges}
        showBlockConfirm={showBlockConfirm}
        onRoleChange={setEditingRole}
        onSubscriptionChange={setEditingSubscription}
        onUpdate={handleUpdateUser}
        onToggleBlock={handleToggleBlock}
        onBack={() => setDetailView('overview')}
        onConfirmBlock={confirmBlockUser}
        onCancelBlock={() => setShowBlockConfirm(false)}
      />
    );
  }

  return <UserDetailOverview user={currentUser} onOpenActions={() => setDetailView('actions')} />;
};

export default UserSection;
