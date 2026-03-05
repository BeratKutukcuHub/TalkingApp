import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../../components/ui/card';
import { EVENT_TYPE_VOLUME } from './data';

const EventTypeVolumeCard = () => {
  return (
    <Card className="min-h-0">
      <CardHeader className="pb-2">
        <CardTitle className="text-sm text-[#25343F]">Event Type Hacmi</CardTitle>
        <CardDescription>Analytics event stream icindeki kritik event dagilimi.</CardDescription>
      </CardHeader>
      <CardContent className="min-h-0 pt-0">
        <div className="h-28 sm:h-40 lg:h-[calc(100%-2px)]">
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={EVENT_TYPE_VOLUME}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="eventType" tick={{ fontSize: 10 }} stroke="#25343F" interval={0} angle={-18} textAnchor="end" height={58} />
              <YAxis tick={{ fontSize: 11 }} stroke="#25343F" />
              <Tooltip />
              <Bar dataKey="count" fill="#25343F" radius={[4, 4, 0, 0]} />
            </BarChart>
          </ResponsiveContainer>
        </div>
      </CardContent>
    </Card>
  );
};

export default EventTypeVolumeCard;
