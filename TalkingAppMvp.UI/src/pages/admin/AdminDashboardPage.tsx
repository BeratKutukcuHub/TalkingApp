import { useEffect, useState } from 'react';
import { ADMIN_TAB_ITEMS } from './data';
import AdminContentSwitcher from './components/AdminContentSwitcher';
import AdminHeader from './components/AdminHeader';
import AdminSidebar from './components/AdminSidebar';
import MobileAdminMenuOverlay from './components/children/MobileAdminMenuOverlay';
import MobileAdminTopBar from './components/children/MobileAdminTopBar';
import { prefetchAdminCharts, prefetchAdminTab } from './prefetch';
import { useAdminDashboardState } from './useAdminDashboardState';

const AdminDashboardPage = () => {
  const { activeTab, setActiveTab, adminName } = useAdminDashboardState();
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);

  useEffect(() => {
    const idleCallback = (window as Window & { requestIdleCallback?: (cb: () => void) => number }).requestIdleCallback;
    const cancelIdleCallback = (window as Window & { cancelIdleCallback?: (id: number) => void }).cancelIdleCallback;

    if (idleCallback) {
      const idleId = idleCallback(() => {
        prefetchAdminCharts();
      });
      return () => {
        cancelIdleCallback?.(idleId);
      };
    }

    const timeoutId = window.setTimeout(() => {
      prefetchAdminCharts();
    }, 1200);
    return () => window.clearTimeout(timeoutId);
  }, []);

  return (
    <main
      className="relative min-h-[100dvh] overflow-x-hidden overflow-y-auto bg-[#EAEFEF] p-2 text-[#25343F] sm:p-3 md:h-[100dvh] md:max-h-[100dvh] md:overflow-hidden md:p-4"
      aria-label="Admin gosterge paneli"
    >
      <MobileAdminMenuOverlay
        isOpen={isMobileMenuOpen}
        adminName={adminName}
        activeTab={activeTab}
        items={ADMIN_TAB_ITEMS}
        onClose={() => setIsMobileMenuOpen(false)}
        onSelectTab={setActiveTab}
        onPrefetchTab={prefetchAdminTab}
      />

      <div className="flex min-h-[calc(100dvh-1rem)] flex-col gap-1.5 rounded-3xl border border-[#BFC9D1]/75 bg-[#EAEFEF] p-1.5 sm:gap-2 sm:p-2 md:h-full md:min-h-0 md:gap-3 md:p-3">
        <MobileAdminTopBar isMobileMenuOpen={isMobileMenuOpen} onOpenMenu={() => setIsMobileMenuOpen(true)} />

        <div className="hidden md:block">
          <AdminHeader adminName={adminName} />
        </div>

        <div className="flex min-h-0 flex-1 gap-1.5 sm:gap-2 md:gap-3">
          <div className="hidden md:block">
            <AdminSidebar items={ADMIN_TAB_ITEMS} activeTab={activeTab} onSelectTab={setActiveTab} onPrefetchTab={prefetchAdminTab} />
          </div>

          <div className="min-h-0 flex-1 overflow-auto md:overflow-hidden">
            <AdminContentSwitcher activeTab={activeTab} />
          </div>
        </div>
      </div>
    </main>
  );
};

export default AdminDashboardPage;
