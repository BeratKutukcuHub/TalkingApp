import type { ReactNode } from 'react';
import { ChevronLeft, ChevronRight, Expand, Minimize2 } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../components/ui/card';

type AnalyticsChartCardProps = {
  title: string;
  description: string;
  expanded: boolean;
  canMoveLeft: boolean;
  canMoveRight: boolean;
  onMoveLeft: () => void;
  onMoveRight: () => void;
  onToggleExpand: () => void;
  children: ReactNode;
};

const tinyBtnClass =
  'inline-flex h-6 w-6 items-center justify-center rounded-md border border-[#BFC9D1] bg-[#EAEFEF] text-[#25343F] transition hover:bg-[#dce4ea] disabled:cursor-not-allowed disabled:opacity-45 sm:h-7 sm:w-7';

const AnalyticsChartCard = ({
  title,
  description,
  expanded,
  canMoveLeft,
  canMoveRight,
  onMoveLeft,
  onMoveRight,
  onToggleExpand,
  children,
}: AnalyticsChartCardProps) => {
  return (
    <Card className={expanded ? 'h-[11.75rem] sm:h-[14.5rem] xl:h-[22rem]' : 'h-[9.75rem] sm:h-[12.5rem] xl:h-[16.5rem]'}>
      <CardHeader className="pb-1 pt-3">
        <div className="flex items-start justify-between gap-2">
          <div>
            <CardTitle className="text-xs text-[#25343F] sm:text-sm">{title}</CardTitle>
            <CardDescription className="text-[10px] sm:text-xs">{description}</CardDescription>
          </div>
          <div className="flex items-center gap-1">
            <button type="button" className={tinyBtnClass} onClick={onMoveLeft} disabled={!canMoveLeft}>
              <ChevronLeft size={14} />
            </button>
            <button type="button" className={tinyBtnClass} onClick={onMoveRight} disabled={!canMoveRight}>
              <ChevronRight size={14} />
            </button>
            <button type="button" className={tinyBtnClass} onClick={onToggleExpand}>
              {expanded ? <Minimize2 size={13} /> : <Expand size={13} />}
            </button>
          </div>
        </div>
      </CardHeader>
      <CardContent className="h-[calc(100%-54px)] min-h-0 overflow-hidden pt-0 sm:h-[calc(100%-66px)]">{children}</CardContent>
    </Card>
  );
};

export default AnalyticsChartCard;
