import { Button } from '../../../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../../components/ui/card';
import { Input } from '../../../../../components/ui/input';
import type { PlanConfig } from './data';

type PlanConfigCardProps = {
  plan: PlanConfig;
  price: string;
  roomLimit: string;
  aiLimit: string;
  hasChanges: boolean;
  onPriceChange: (value: string) => void;
  onRoomLimitChange: (value: string) => void;
  onAiLimitChange: (value: string) => void;
};

const PlanConfigCard = ({
  plan,
  price,
  roomLimit,
  aiLimit,
  hasChanges,
  onPriceChange,
  onRoomLimitChange,
  onAiLimitChange,
}: PlanConfigCardProps) => {
  return (
    <Card>
      <CardHeader className="pb-2">
        <CardTitle className="text-sm text-[#25343F]">{plan.title} Plan Konfigrasyonu</CardTitle>
        <CardDescription>Plan ayarlarini guncelleyebilirsiniz.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-3 pt-0">
        <label className="space-y-1">
          <span className="text-xs font-semibold text-[#25343F]/85">Aylik Fiyat (USD)</span>
          <Input type="number" value={price} onChange={(event) => onPriceChange(event.target.value)} />
        </label>
        <label className="space-y-1">
          <span className="text-xs font-semibold text-[#25343F]/85">Oda Limiti</span>
          <Input type="number" value={roomLimit} onChange={(event) => onRoomLimitChange(event.target.value)} />
        </label>
        <label className="space-y-1">
          <span className="text-xs font-semibold text-[#25343F]/85">AI Kullanim Limiti</span>
          <Input type="number" value={aiLimit} onChange={(event) => onAiLimitChange(event.target.value)} />
        </label>
        <Button
          disabled={!hasChanges}
          className="w-full bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37] disabled:bg-[#BFC9D1] disabled:text-[#25343F]/85"
        >
          Guncelle
        </Button>
      </CardContent>
    </Card>
  );
};

export default PlanConfigCard;
