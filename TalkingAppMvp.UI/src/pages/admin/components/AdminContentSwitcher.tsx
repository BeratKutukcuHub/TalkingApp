import { Suspense, lazy } from 'react';
import AppLoadingScreen from '../../../components/AppLoadingScreen';
import type { AdminTabKey } from '../types';
import AdminHeroSection from './AdminHeroSection';
import type { ComponentType } from 'react';

type AdminContentSwitcherProps = {
  activeTab: AdminTabKey;
};

const UserSection = lazy(() => import('./UserSection'));
const UsersAnalyticsSection = lazy(() => import('./UsersAnalyticsSection'));
const ReportsSection = lazy(() => import('./ReportsSection'));
const SalesSection = lazy(() => import('./SalesSection'));
const RisksSection = lazy(() => import('./RisksSection'));
const ContentSettingsSection = lazy(() => import('./ContentSettingsSection'));
const GeneralStatsSection = lazy(() => import('./GeneralStatsSection'));
const PlansSection = lazy(() => import('./PlansSection'));
const SystemSettingsSection = lazy(() => import('./SystemSettingsSection'));
const LogsSection = lazy(() => import('./LogsSection'));
const CommunicationHub = lazy(() => import('./CommunicationHub'));

const TAB_COMPONENTS: Partial<Record<AdminTabKey, ComponentType>> = {
  user: UserSection,
  users: UsersAnalyticsSection,
  reports: ReportsSection,
  sales: SalesSection,
  risks: RisksSection,
  contentSettings: ContentSettingsSection,
  generalStats: GeneralStatsSection,
  plans: PlansSection,
  systemSettings: SystemSettingsSection,
  logs: LogsSection,
  communication: CommunicationHub,
};

const AdminContentSwitcher = ({ activeTab }: AdminContentSwitcherProps) => {
  const ActiveComponent = TAB_COMPONENTS[activeTab];
  if (ActiveComponent) {
    return (
      <Suspense fallback={<AppLoadingScreen fullscreen={false} />}>
        <ActiveComponent />
      </Suspense>
    );
  }

  return <AdminHeroSection activeTab={activeTab} />;
};

export default AdminContentSwitcher;
