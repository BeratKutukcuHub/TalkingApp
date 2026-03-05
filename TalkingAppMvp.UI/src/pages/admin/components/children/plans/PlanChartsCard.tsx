import { Bar, BarChart, CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../../components/ui/card';
import type { PlanConfig } from './data';

type PlanChartsCardProps = {
  plan: PlanConfig;
};

const PlanChartsCard = ({ plan }: PlanChartsCardProps) => {
  return (
    <Card className="min-h-0">
      <CardHeader className="pb-2">
        <CardTitle className="text-sm text-[#25343F]">{plan.title} Toplam Uye ve Trend</CardTitle>
        <CardDescription>PlanPurchased/PlanRepurchased akisina gore uye buyume trendi.</CardDescription>
      </CardHeader>
      <CardContent className="grid min-h-0 grid-cols-1 gap-2 pt-0 lg:h-[calc(100%-66px)] lg:grid-cols-2">
        <div className="rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-3">
          <p className="text-xs text-[#25343F]/85">Toplam Uye</p>
          <p className="mt-1 text-2xl font-bold text-[#25343F] sm:text-3xl">{plan.totalMembers.toLocaleString('tr-TR')}</p>
          <div className="mt-2 h-28 sm:mt-3 sm:h-36">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={[{ name: plan.title, members: plan.totalMembers }]}>
                <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
                <XAxis dataKey="name" tick={{ fontSize: 11 }} />
                <YAxis tick={{ fontSize: 11 }} />
                <Tooltip />
                <Bar dataKey="members" fill="#FF9B51" radius={[5, 5, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>

        <div className="rounded-xl border border-[#BFC9D1]/80 bg-white p-3">
          <p className="text-xs text-[#25343F]/85">Planlar Arasi Gecis Sonrasi Trend</p>
          <div className="mt-2 h-28 sm:mt-3 sm:h-36">
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={plan.memberTrend}>
                <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
                <XAxis dataKey="month" tick={{ fontSize: 11 }} />
                <YAxis tick={{ fontSize: 11 }} />
                <Tooltip />
                <Line type="monotone" dataKey="members" stroke="#25343F" strokeWidth={2.5} dot={{ r: 2, fill: '#FF9B51' }} />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>
      </CardContent>
    </Card>
  );
};

export default PlanChartsCard;
