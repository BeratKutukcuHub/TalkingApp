import { useMemo, useState } from 'react';
import { PLAN_CONFIGS, type PlanKey } from './data';

export const usePlanSettings = () => {
  const [activePlan, setActivePlan] = useState<PlanKey>('pro');
  const [price, setPrice] = useState(PLAN_CONFIGS.pro.price.toString());
  const [roomLimit, setRoomLimit] = useState(PLAN_CONFIGS.pro.roomLimit.toString());
  const [aiLimit, setAiLimit] = useState(PLAN_CONFIGS.pro.aiLimit.toString());

  const plan = PLAN_CONFIGS[activePlan];

  const hasChanges = useMemo(() => {
    return Number(price) !== plan.price || Number(roomLimit) !== plan.roomLimit || Number(aiLimit) !== plan.aiLimit;
  }, [aiLimit, plan.aiLimit, plan.price, plan.roomLimit, price, roomLimit]);

  const handlePlanChange = (key: PlanKey) => {
    const selectedPlan = PLAN_CONFIGS[key];
    setActivePlan(key);
    setPrice(selectedPlan.price.toString());
    setRoomLimit(selectedPlan.roomLimit.toString());
    setAiLimit(selectedPlan.aiLimit.toString());
  };

  return {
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
  };
};
