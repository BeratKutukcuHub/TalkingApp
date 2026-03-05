import { Card, CardContent, CardHeader, CardTitle } from '../../../../../components/ui/card';
import { KPI_ITEMS } from './data';

const KpiGrid = () => {
  return (
    <div className="grid grid-cols-2 gap-2 lg:gap-3 xl:grid-cols-4">
      {KPI_ITEMS.map((item) => (
        <Card key={item.label}>
          <CardHeader className="pb-1">
            <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
              <item.Icon size={14} />
              {item.label}
            </CardTitle>
          </CardHeader>
          <CardContent className="pt-0">
            <p className="text-lg font-bold text-[#25343F] sm:text-2xl">{item.value}</p>
            <p className="text-xs font-semibold text-[#FF9B51]">{item.delta}</p>
          </CardContent>
        </Card>
      ))}
    </div>
  );
};

export default KpiGrid;
