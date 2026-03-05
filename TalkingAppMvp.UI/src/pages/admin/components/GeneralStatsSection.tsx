import ActiveUsersTrendCard from './children/general-stats/ActiveUsersTrendCard';
import EventTypeVolumeCard from './children/general-stats/EventTypeVolumeCard';
import KpiGrid from './children/general-stats/KpiGrid';
import MessageVolumeTrendCard from './children/general-stats/MessageVolumeTrendCard';

const GeneralStatsSection = () => {
  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Genel Istatistik Ozeti</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Genel Istatistikler</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 xl:grid-rows-[auto_1fr]">
        <KpiGrid />

        <div className="grid min-h-0 grid-cols-1 gap-3 xl:grid-cols-3">
          <MessageVolumeTrendCard />
          <ActiveUsersTrendCard />
          <EventTypeVolumeCard />
        </div>
      </div>
    </section>
  );
};

export default GeneralStatsSection;
