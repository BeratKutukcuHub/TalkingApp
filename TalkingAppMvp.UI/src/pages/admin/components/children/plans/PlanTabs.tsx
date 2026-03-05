import { Button } from '../../../../../components/ui/button';
import { PLAN_CONFIGS, type PlanKey } from './data';

type PlanTabsProps = {
  activePlan: PlanKey;
  onSelectPlan: (plan: PlanKey) => void;
};

const PlanTabs = ({ activePlan, onSelectPlan }: PlanTabsProps) => {
  return (
    <div className="mb-3 flex flex-wrap items-center gap-2">
      {(['free', 'pro', 'enterprise'] as const).map((key) => (
        <Button
          key={key}
          onClick={() => onSelectPlan(key)}
          className={`px-3 text-xs sm:px-4 sm:text-sm ${
            activePlan === key ? 'bg-[#25343F] text-[#EAEFEF]' : 'bg-[#EAEFEF] text-[#25343F] hover:bg-[#dce4ea]'
          }`}
        >
          {PLAN_CONFIGS[key].title}
        </Button>
      ))}
    </div>
  );
};

export default PlanTabs;
