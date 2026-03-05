import type { ContextItem } from '../../types';

type DashboardDetailViewProps = {
  eyebrow: string;
  title: string;
  helper: string;
  activeItem: ContextItem;
  highlights: string[];
};

const DashboardDetailView = ({
  eyebrow,
  title,
  helper,
  activeItem,
  highlights,
}: DashboardDetailViewProps) => {
  return (
    <div className="flex h-full min-h-0 flex-col">
      <header className="shrink-0 border-b border-[#BFC9D1]/70 bg-[#EAEFEF]/65 px-2.5 py-1.5 sm:px-4 sm:py-3">
        <p className="text-[10px] font-semibold uppercase tracking-[0.14em] text-[#25343F]/65 sm:text-xs sm:tracking-[0.16em]">
          {eyebrow}
        </p>
        <h3 className="mt-0.5 text-xs font-semibold text-[#25343F] sm:mt-1 sm:text-sm">{title}</h3>
        <p className="mt-0.5 text-[11px] text-[#25343F]/70 sm:mt-1 sm:text-xs">{helper}</p>
      </header>

      <div className="min-h-0 flex-1 overflow-y-auto bg-gradient-to-b from-[#f8fafb] to-[#e8eff2] px-2.5 py-2 sm:px-4 sm:py-4">
        <div className="rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:p-4">
          <div className="flex items-start justify-between gap-3">
            <div>
              <p className="text-[10px] font-semibold uppercase tracking-[0.12em] text-[#25343F]/50 sm:text-xs sm:tracking-[0.14em]">
                Secilen Oge
              </p>
              <h4 className="mt-1 text-xs font-semibold text-[#25343F] sm:text-base">{activeItem.title}</h4>
              <p className="mt-1 text-[11px] text-[#25343F]/70 sm:text-sm">{activeItem.subtitle}</p>
            </div>
            <span className="rounded-full bg-[#FF9B51]/18 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
              {activeItem.badge}
            </span>
          </div>

          <div className="mt-4 space-y-2">
            {highlights.map((highlight) => (
              <div
                key={highlight}
                className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm"
              >
                {highlight}
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};

export default DashboardDetailView;
