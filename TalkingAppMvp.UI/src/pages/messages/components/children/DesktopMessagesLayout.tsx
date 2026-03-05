import type { ReactNode } from 'react';

type DesktopMessagesLayoutProps = {
  isRailExpanded: boolean;
  isViewVisible: boolean;
  onRailEnter: () => void;
  onRailLeave: () => void;
  railButtons: ReactNode;
  contextPanel: ReactNode;
  mainView: ReactNode;
};

const DesktopMessagesLayout = ({
  isRailExpanded,
  isViewVisible,
  onRailEnter,
  onRailLeave,
  railButtons,
  contextPanel,
  mainView,
}: DesktopMessagesLayoutProps) => {
  return (
    <div className="hidden h-full min-h-0 gap-2 md:flex">
      <div className="flex h-full min-h-0 w-[38%] shrink-0 lg:w-[32%] xl:w-[25%]">
        <aside
          className={`relative z-10 h-full min-h-0 rounded-2xl border border-[#BFC9D1] bg-[#25343F] p-2 text-[#EAEFEF] transition-all duration-300 ${
            isRailExpanded ? 'w-[9.5rem]' : 'w-[3.4rem]'
          }`}
          onMouseEnter={onRailEnter}
          onMouseLeave={onRailLeave}
        >
          {railButtons}
        </aside>

        <aside
          className={`h-full min-h-0 overflow-hidden rounded-2xl border border-[#BFC9D1] bg-[#EAEFEF]/95 transition-all duration-300 ${
            isRailExpanded ? 'flex-[1]' : 'flex-[4]'
          }`}
        >
          {contextPanel}
        </aside>
      </div>

      <article className="min-h-0 flex-1 overflow-hidden rounded-2xl border border-[#BFC9D1] bg-white/90">
        <div
          className={`h-full min-h-0 transition-all duration-300 ${
            isViewVisible ? 'translate-y-0 opacity-100' : 'translate-y-1 opacity-0'
          }`}
        >
          {mainView}
        </div>
      </article>
    </div>
  );
};

export default DesktopMessagesLayout;
