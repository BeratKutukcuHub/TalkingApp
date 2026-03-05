import type { AdminTabKey } from './types';

const chartRelatedTabs: AdminTabKey[] = ['users', 'sales', 'generalStats', 'reports', 'logs', 'risks', 'plans'];

const preloaders: Partial<Record<AdminTabKey, () => Promise<unknown>>> = {
  user: () => import('./components/UserSection'),
  users: () => import('./components/UsersAnalyticsSection'),
  reports: () => import('./components/ReportsSection'),
  sales: () => import('./components/SalesSection'),
  risks: () => import('./components/RisksSection'),
  logs: () => import('./components/LogsSection'),
  systemSettings: () => import('./components/SystemSettingsSection'),
  contentSettings: () => import('./components/ContentSettingsSection'),
  generalStats: () => import('./components/GeneralStatsSection'),
  plans: () => import('./components/PlansSection'),
  communication: () => import('./components/CommunicationHub'),
};

const prefetchedTabs = new Set<AdminTabKey>();

export const prefetchAdminTab = (tab: AdminTabKey) => {
  if (prefetchedTabs.has(tab)) {
    return;
  }
  const preload = preloaders[tab];
  if (!preload) {
    return;
  }
  prefetchedTabs.add(tab);
  void preload();
};

export const prefetchAdminCharts = () => {
  chartRelatedTabs.forEach((tab) => prefetchAdminTab(tab));
};
