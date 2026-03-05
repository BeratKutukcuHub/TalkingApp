import PlanChartsCard from './children/plans/PlanChartsCard';
import PlanConfigCard from './children/plans/PlanConfigCard';
import PlanTabs from './children/plans/PlanTabs';
import { usePlanSettings } from './children/plans/usePlanSettings';

const PlansSection = () => {
  const {
    activePlan,
    plan,
    price,
    roomLimit,
    aiLimit,
    hasChanges,
    setPrice,
    setRoomLimit,
    setAiLimit,
    handlePlanChange,
  } = usePlanSettings();

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Plan Yonetimi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Plan Ayarlari</h2>
      </header>

      <PlanTabs activePlan={activePlan} onSelectPlan={handlePlanChange} />

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-101px)] lg:gap-3 xl:grid-cols-[0.95fr_1.05fr]">
        <PlanConfigCard
          plan={plan}
          price={price}
          roomLimit={roomLimit}
          aiLimit={aiLimit}
          hasChanges={hasChanges}
          onPriceChange={setPrice}
          onRoomLimitChange={setRoomLimit}
          onAiLimitChange={setAiLimit}
        />

        <PlanChartsCard plan={plan} />
      </div>
    </section>
  );
};

export default PlansSection;
