import { ChevronUp } from 'lucide-react';
import type { ReactNode } from 'react';

type MobileMessagesLayoutProps = {
  isMobileTabsOpen: boolean;
  isViewVisible: boolean;
  onOpenTabs: () => void;
  onCloseTabs: () => void;
  mobileContextIcons: ReactNode;
  mobileTabs: ReactNode;
  mainView: ReactNode;
};

const MobileMessagesLayout = ({
  isMobileTabsOpen,
  isViewVisible,
  onOpenTabs,
  onCloseTabs,
  mobileContextIcons,
  mobileTabs,
  mainView,
}: MobileMessagesLayoutProps) => {
  return (
    <div
      className="grid h-full min-h-0 grid-cols-[3.15rem_minmax(0,1fr)] gap-1.5 md:hidden"
      onClick={() => {
        if (isMobileTabsOpen) {
          onCloseTabs();
        }
      }}
    >
      <aside
        className="relative z-10 h-full min-h-0 overflow-hidden rounded-2xl border border-[#BFC9D1] bg-white/90"
        onClick={(event) => event.stopPropagation()}
      >
        <div
          className={`h-full min-h-0 transition-all duration-300 ${
            isMobileTabsOpen ? 'pointer-events-none opacity-0' : 'opacity-100'
          }`}
        >
          {mobileContextIcons}
        </div>

        <button
          type="button"
          onClick={onOpenTabs}
          className={`absolute inset-x-0 bottom-0 z-20 flex h-8 items-center justify-center rounded-none bg-[#25343F] text-[#EAEFEF] transition-all ${
            isMobileTabsOpen ? 'pointer-events-none translate-y-12 opacity-0' : 'translate-y-0 opacity-100'
          }`}
          aria-label="Sekme secimini ac"
        >
          <ChevronUp size={14} className="text-[#FF9B51]" />
        </button>

        <div
          className={`absolute inset-0 z-30 flex flex-col bg-gradient-to-b from-[#25343F] to-[#2f4452] p-2 text-[#EAEFEF] transition-all duration-300 ${
            isMobileTabsOpen ? 'translate-y-0 opacity-100' : 'translate-y-full opacity-0'
          }`}
        >
          <div className="min-h-0 flex-1 space-y-1 overflow-y-auto">{mobileTabs}</div>
        </div>
      </aside>

      <article className="relative h-full min-h-0 overflow-hidden rounded-2xl border border-[#BFC9D1] bg-white/90">
        <div
          className={`h-full min-h-0 text-[12px] transition-all duration-300 ${
            isViewVisible ? 'translate-y-0 opacity-100' : 'translate-y-1 opacity-0'
          }`}
        >
          {mainView}
        </div>
      </article>
    </div>
  );
};

export default MobileMessagesLayout;
