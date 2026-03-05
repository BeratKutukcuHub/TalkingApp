import { useMemo, useState } from 'react';
import { useAppSelector } from '../../app/hooks';
import type { AdminTabKey } from './types';

export const useAdminDashboardState = () => {
  const [activeTab, setActiveTab] = useState<AdminTabKey>('user');
  const email = useAppSelector((state) => state.auth.email);

  const adminName = useMemo(() => {
    if (!email) {
      return 'Admin';
    }
    return email.split('@')[0];
  }, [email]);

  return {
    activeTab,
    setActiveTab,
    adminName,
  };
};
