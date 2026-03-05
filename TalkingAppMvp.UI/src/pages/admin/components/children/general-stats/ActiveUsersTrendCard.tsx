import { CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../../components/ui/card';
import { ACTIVE_TREND } from './data';

const ActiveUsersTrendCard = () => {
  return (
    <Card className="min-h-0">
      <CardHeader className="pb-2">
        <CardTitle className="text-sm text-[#25343F]">UserLogin Bazli MAU</CardTitle>
        <CardDescription>UserLogin eventlerinden uretilen aylik aktif kullanici trendi.</CardDescription>
      </CardHeader>
      <CardContent className="min-h-0 pt-0">
        <div className="h-28 sm:h-40 lg:h-[calc(100%-2px)]">
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={ACTIVE_TREND}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="month" tick={{ fontSize: 11 }} stroke="#25343F" />
              <YAxis tick={{ fontSize: 11 }} stroke="#25343F" />
              <Tooltip />
              <Line type="monotone" dataKey="value" stroke="#25343F" strokeWidth={2.5} dot={{ r: 3, fill: '#FF9B51' }} />
            </LineChart>
          </ResponsiveContainer>
        </div>
      </CardContent>
    </Card>
  );
};

export default ActiveUsersTrendCard;
