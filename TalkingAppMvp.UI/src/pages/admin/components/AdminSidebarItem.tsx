import type { AdminTabItem, AdminTabKey } from '../types';

type AdminSidebarItemProps = {
  item: AdminTabItem;
  index: number;
  activeTab: AdminTabKey;
  onSelectTab: (tab: AdminTabKey) => void;
  onPrefetchTab?: (tab: AdminTabKey) => void;
};

const AdminSidebarItem = ({ item, index, activeTab, onSelectTab, onPrefetchTab }: AdminSidebarItemProps) => {
  const isActive = activeTab === item.key;
  const Icon = item.Icon;

  return (
    <button
      type="button"
      onClick={() => onSelectTab(item.key)}
      onMouseEnter={() => onPrefetchTab?.(item.key)}
      onFocus={() => onPrefetchTab?.(item.key)}
      aria-label={item.label}
      title={item.label}
      className={`flex h-8 w-full items-center justify-center rounded-lg px-1.5 text-left text-[11px] font-semibold transition sm:h-9 sm:px-2 sm:text-[12px] xl:justify-start xl:gap-2 ${
        isActive ? 'bg-[#25343F] text-[#EAEFEF]' : 'bg-[#EAEFEF] text-[#25343F]/90 hover:bg-[#BFC9D1]/40 hover:text-[#25343F]'
      }`}
    >
      <span
        className={`hidden h-5 w-5 shrink-0 place-items-center rounded-md text-[10px] font-bold xl:grid ${
          isActive ? 'bg-[#EAEFEF]/20 text-[#EAEFEF]' : 'bg-white text-[#25343F]/85'
        }`}
      >
        {index + 1}
      </span>
      <span className={`grid h-5 w-5 shrink-0 place-items-center rounded-md ${isActive ? 'bg-[#EAEFEF]/20' : 'bg-white'}`}>
        <Icon size={13} />
      </span>
      <span className="hidden truncate xl:block">{item.label}</span>
    </button>
  );
};

export default AdminSidebarItem;

