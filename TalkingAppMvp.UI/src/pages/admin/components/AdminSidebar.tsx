import type { AdminTabItem, AdminTabKey } from '../types';
import AdminSidebarItem from './AdminSidebarItem';

type AdminSidebarProps = {
  items: AdminTabItem[];
  activeTab: AdminTabKey;
  onSelectTab: (tab: AdminTabKey) => void;
  onPrefetchTab?: (tab: AdminTabKey) => void;
};

const AdminSidebar = ({ items, activeTab, onSelectTab, onPrefetchTab }: AdminSidebarProps) => {
  return (
    <aside className="h-full min-h-[100dvh] w-12 shrink-0 rounded-2xl border border-[#BFC9D1] bg-white p-1 sm:w-14 sm:p-1.5 md:min-h-0 md:w-16 md:p-2 lg:w-20 xl:w-64 xl:p-3">
      <p className="mb-2 hidden text-xs font-semibold uppercase tracking-[0.14em] text-[#25343F]/90 xl:block">Yonetim Menusu</p>
      <div className="h-full min-h-0 space-y-1 overflow-y-auto pr-0.5">
        {items.map((item, index) => (
          <AdminSidebarItem
            key={item.key}
            item={item}
            index={index}
            activeTab={activeTab}
            onSelectTab={onSelectTab}
            onPrefetchTab={onPrefetchTab}
          />
        ))}
      </div>
    </aside>
  );
};

export default AdminSidebar;

