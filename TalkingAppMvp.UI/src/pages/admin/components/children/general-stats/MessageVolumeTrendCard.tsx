import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../../components/ui/card';
import { MESSAGE_TREND } from './data';

const MessageVolumeTrendCard = () => {
  return (
    <Card className="min-h-0">
      <CardHeader className="pb-2">
        <CardTitle className="text-sm text-[#25343F]">SentMessage Event Hacmi</CardTitle>
        <CardDescription>Son 7 gunde olusan mesaj event trendi.</CardDescription>
      </CardHeader>
      <CardContent className="min-h-0 pt-0">
        <div className="h-28 sm:h-40 lg:h-[calc(100%-2px)]">
          <ResponsiveContainer width="100%" height="100%">
            <AreaChart data={MESSAGE_TREND}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="day" tick={{ fontSize: 11 }} stroke="#25343F" />
              <YAxis tick={{ fontSize: 11 }} stroke="#25343F" />
              <Tooltip />
              <Area type="monotone" dataKey="value" stroke="#25343F" fill="#FF9B51" fillOpacity={0.35} />
            </AreaChart>
          </ResponsiveContainer>
        </div>
      </CardContent>
    </Card>
  );
};

export default MessageVolumeTrendCard;
