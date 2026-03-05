import { ArrowDownRight, ArrowUpRight, CreditCard, Receipt, TrendingUp } from 'lucide-react';
import { CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';

const ORDER_LIFECYCLE_TREND = [
  { day: '01', orderCreated: 148, orderSuccess: 122, orderFailure: 26 },
  { day: '02', orderCreated: 156, orderSuccess: 131, orderFailure: 25 },
  { day: '03', orderCreated: 162, orderSuccess: 138, orderFailure: 24 },
  { day: '04', orderCreated: 171, orderSuccess: 146, orderFailure: 25 },
  { day: '05', orderCreated: 179, orderSuccess: 156, orderFailure: 23 },
  { day: '06', orderCreated: 184, orderSuccess: 162, orderFailure: 22 },
  { day: '07', orderCreated: 192, orderSuccess: 171, orderFailure: 21 },
  { day: '08', orderCreated: 205, orderSuccess: 183, orderFailure: 22 },
  { day: '09', orderCreated: 211, orderSuccess: 191, orderFailure: 20 },
  { day: '10', orderCreated: 224, orderSuccess: 204, orderFailure: 20 },
  { day: '11', orderCreated: 236, orderSuccess: 217, orderFailure: 19 },
];

const SalesSection = () => {
  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Gelir ve Siparis Performansi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Satislar</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 xl:grid-rows-[auto_1fr]">
        <div className="grid grid-cols-1 gap-3 lg:grid-cols-3">
          <Card>
            <CardHeader className="pb-2">
              <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
                <TrendingUp size={16} />
                OrderCreated
              </CardTitle>
              <CardDescription>Bugun olusan toplam siparis</CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <p className="text-lg font-bold text-[#25343F] sm:text-2xl">236</p>
              <div className="mt-1 inline-flex items-center gap-1 rounded-full bg-[#FF9B51]/25 px-2 py-1 text-[11px] font-semibold text-[#25343F]">
                <ArrowUpRight size={12} />
                %8.7 dune gore
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-2">
              <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
                <CreditCard size={16} />
                OrderFailure
              </CardTitle>
              <CardDescription>Basarisiz siparis/odeme akis sayisi</CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <p className="text-lg font-bold text-[#25343F] sm:text-2xl">19</p>
              <div className="mt-1 inline-flex items-center gap-1 rounded-full bg-[#BFC9D1]/55 px-2 py-1 text-[11px] font-semibold text-[#25343F]">
                <ArrowDownRight size={12} />
                %-6.2 dune gore
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-2">
              <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
                <Receipt size={16} />
                OrderSuccess Rate
              </CardTitle>
              <CardDescription>OrderSuccess / OrderCreated</CardDescription>
            </CardHeader>
            <CardContent className="pt-0">
              <p className="text-lg font-bold text-[#25343F] sm:text-2xl">%91.9</p>
              <div className="mt-1 inline-flex items-center gap-1 rounded-full bg-[#FF9B51]/25 px-2 py-1 text-[11px] font-semibold text-[#25343F]">
                <ArrowUpRight size={12} />
                %2.9 dune gore
              </div>
            </CardContent>
          </Card>
        </div>

        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Order Event Yasam Dongusu Trendi</CardTitle>
            <CardDescription>OrderCreated, OrderSuccess ve OrderFailure event hacmi.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 pt-0 lg:h-[calc(100%-66px)]">
            <div className="h-32 sm:h-40 lg:h-[calc(100%-2px)]">
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={ORDER_LIFECYCLE_TREND}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
                  <XAxis dataKey="day" stroke="#25343F" tick={{ fontSize: 11 }} />
                  <YAxis stroke="#25343F" tick={{ fontSize: 11 }} />
                  <Tooltip />
                  <Line type="monotone" dataKey="orderCreated" stroke="#BFC9D1" strokeWidth={2.2} dot={{ r: 2 }} name="OrderCreated" />
                  <Line type="monotone" dataKey="orderSuccess" stroke="#25343F" strokeWidth={2.4} dot={{ r: 2, fill: '#FF9B51' }} name="OrderSuccess" />
                  <Line type="monotone" dataKey="orderFailure" stroke="#FF9B51" strokeWidth={2.2} dot={{ r: 2 }} name="OrderFailure" />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </CardContent>
        </Card>
      </div>
    </section>
  );
};

export default SalesSection;
