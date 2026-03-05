import { X } from 'lucide-react';
import type { AdminTabItem, AdminTabKey } from '../../types';

type MobileAdminMenuOverlayProps = {
  isOpen: boolean;
  adminName: string;
  activeTab: AdminTabKey;
  items: AdminTabItem[];
  onClose: () => void;
  onSelectTab: (tab: AdminTabKey) => void;
  onPrefetchTab: (tab: AdminTabKey) => void;
};

const MobileAdminMenuOverlay = ({
  isOpen,
  adminName,
  activeTab,
  items,
  onClose,
  onSelectTab,
  onPrefetchTab,
}: MobileAdminMenuOverlayProps) => {
  return (
    <>
      <div
        onClick={onClose}
        className={`fixed inset-0 z-40 bg-[#25343F]/35 transition-opacity duration-300 md:hidden ${
          isOpen ? 'pointer-events-auto opacity-100' : 'pointer-events-none opacity-0'
        }`}
      />

      <section
        className={`fixed left-2 right-2 top-2 z-50 rounded-2xl border border-[#BFC9D1] bg-white p-2 shadow-[0_20px_50px_rgba(37,52,63,0.3)] transition-all duration-300 md:hidden ${
          isOpen ? 'translate-y-0 opacity-100' : '-translate-y-4 opacity-0 pointer-events-none'
        }`}
        style={{ maxHeight: '40vh' }}
        onClick={(event) => event.stopPropagation()}
      >
        <div className="mb-1 flex items-center justify-between gap-2">
          <div className="flex items-center gap-2">
            <div className="grid h-7 w-7 place-items-center rounded-lg bg-[#FF9B51] text-[10px] font-black text-[#25343F]">TA</div>
            <div>
              <p className="text-xs font-semibold text-[#25343F]">TalkingApp</p>
              <p className="text-[10px] text-[#25343F]/70">Admin menu</p>
            </div>
          </div>
          <button
            type="button"
            onClick={onClose}
            aria-label="Menuyu kapat"
            className="grid h-7 w-7 place-items-center rounded-md border border-[#BFC9D1] bg-[#EAEFEF] text-[#25343F]"
          >
            <X size={14} />
          </button>
        </div>

        <p className="mb-1 text-[10px] text-[#25343F]/70">{adminName}</p>

        <div className="overflow-y-auto pr-0.5" style={{ maxHeight: 'calc(40vh - 3.8rem)' }}>
          <div className="grid grid-cols-3 gap-1.5">
            {items.map((item) => {
              const Icon = item.Icon;
              const isActive = activeTab === item.key;

              return (
                <button
                  key={item.key}
                  type="button"
                  onClick={() => {
                    onSelectTab(item.key);
                    onClose();
                  }}
                  onMouseEnter={() => onPrefetchTab(item.key)}
                  onFocus={() => onPrefetchTab(item.key)}
                  aria-label={item.label}
                  title={item.label}
                  className={`flex h-10 w-full items-center justify-center rounded-lg border px-1 text-xs font-semibold transition ${
                    isActive
                      ? 'border-[#25343F] bg-[#25343F] text-[#EAEFEF]'
                      : 'border-[#BFC9D1] bg-[#EAEFEF] text-[#25343F] hover:border-[#25343F]/35'
                  }`}
                >
                  <span className="grid h-4 w-4 place-items-center">
                    <Icon size={12} />
                  </span>
                </button>
              );
            })}
          </div>
        </div>
      </section>
    </>
  );
};

export default MobileAdminMenuOverlay;
