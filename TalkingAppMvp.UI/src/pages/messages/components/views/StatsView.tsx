import type { ContextItem } from '../../types';

type StatsViewProps = {
  activeItem: ContextItem;
};

const StatsView = ({ activeItem }: StatsViewProps) => {
  return (
    <div className="flex h-full min-h-0 flex-col">
      <header className="shrink-0 border-b border-[#BFC9D1]/70 bg-[#EAEFEF]/65 px-2.5 py-1.5 sm:px-4 sm:py-3">
        <p className="text-[10px] font-semibold uppercase tracking-[0.14em] text-[#25343F]/65 sm:text-xs sm:tracking-[0.16em]">
          Istatistikler
        </p>
        <h3 className="mt-0.5 text-xs font-semibold text-[#25343F] sm:mt-1 sm:text-sm">{activeItem.title}</h3>
        <p className="mt-0.5 text-[11px] text-[#25343F]/70 sm:mt-1 sm:text-xs">{activeItem.subtitle}</p>
      </header>

      <div className="min-h-0 flex-1 space-y-2 overflow-y-auto bg-gradient-to-b from-[#f8fafb] to-[#e8eff2] px-2.5 py-2 sm:space-y-3 sm:px-4 sm:py-4">
        <section className="rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:p-4">
          <div className="flex items-center justify-between">
            <h4 className="text-[11px] font-semibold text-[#25343F] sm:text-sm">Kisisel Istatistik</h4>
            <span className="rounded-full bg-[#25343F]/10 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
              Haftalik
            </span>
          </div>
          <div className="mt-3 grid grid-cols-1 gap-2 sm:grid-cols-3">
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Ortalama yanit: 2dk 18sn
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Okunma orani: %78
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Cozulen talep: 42
            </div>
          </div>
        </section>

        <section className="rounded-2xl border border-[#BFC9D1]/80 bg-white/90 p-3 shadow-sm sm:p-4">
          <div className="flex items-center justify-between">
            <h4 className="text-[11px] font-semibold text-[#25343F] sm:text-sm">Gruplarimin Istatistikleri</h4>
            <span className="rounded-full bg-[#FF9B51]/20 px-1.5 py-0.5 text-[9px] font-semibold text-[#25343F] sm:px-2 sm:py-1 sm:text-[11px]">
              Grup Bazli
            </span>
          </div>
          <div className="mt-3 space-y-2">
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Product Squad: gunluk 124 mesaj, %91 zamaninda yanit
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Growth Team: haftalik 18 gorev, 6 sabit duyuru
            </div>
            <div className="rounded-xl border border-[#BFC9D1]/70 bg-[#EAEFEF]/70 px-2.5 py-1.5 text-[11px] text-[#25343F]/80 sm:px-3 sm:py-2 sm:text-sm">
              Destek Liderleri: yogunluk 18:00 - 21:00 arasi zirvede
            </div>
          </div>
        </section>
      </div>
    </div>
  );
};

export default StatsView;
