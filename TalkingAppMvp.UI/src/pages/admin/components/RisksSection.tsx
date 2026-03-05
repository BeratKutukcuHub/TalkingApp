import { useMemo, useState } from 'react';
import { AlertTriangle, ShieldCheck } from 'lucide-react';
import { Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';

type RiskLevel = 'low' | 'medium' | 'high' | 'critical';

type RiskItem = {
  id: string;
  title: string;
  owner: string;
  level: RiskLevel;
  score: number;
  escalated: boolean;
};

const RISK_SCORE_TREND = [
  { day: '01', score: 68 },
  { day: '02', score: 66 },
  { day: '03', score: 64 },
  { day: '04', score: 61 },
  { day: '05', score: 58 },
  { day: '06', score: 57 },
  { day: '07', score: 55 },
  { day: '08', score: 54 },
  { day: '09', score: 52 },
  { day: '10', score: 49 },
  { day: '11', score: 47 },
  { day: '12', score: 45 },
];

const INITIAL_RISKS: RiskItem[] = [
  { id: 'r-301', title: 'Message queue lag > 90 sn', owner: 'Message Service', level: 'critical', score: 93, escalated: true },
  { id: 'r-302', title: 'OrderFailure event spike', owner: 'Payment/Billing', level: 'high', score: 79, escalated: false },
  { id: 'r-303', title: 'PlanExpired trendi yukseliyor', owner: 'Subscriber', level: 'medium', score: 63, escalated: false },
  { id: 'r-304', title: 'AIProposalRejected orani artiyor', owner: 'AI Ops', level: 'medium', score: 58, escalated: false },
  { id: 'r-305', title: 'AuditLog gecikmesi', owner: 'Analytics', level: 'low', score: 41, escalated: false },
];

const levelStyles: Record<RiskLevel, string> = {
  low: 'bg-[#BFC9D1]/45 text-[#25343F]',
  medium: 'bg-[#FF9B51]/25 text-[#25343F]',
  high: 'bg-[#25343F]/12 text-[#25343F]',
  critical: 'bg-[#25343F] text-[#EAEFEF]',
};

const RisksSection = () => {
  const [risks, setRisks] = useState(INITIAL_RISKS);

  const criticalCount = useMemo(() => risks.filter((item) => item.level === 'critical').length, [risks]);
  const escalatedCount = useMemo(() => risks.filter((item) => item.escalated).length, [risks]);

  const toggleEscalation = (id: string) => {
    setRisks((prev) => prev.map((item) => (item.id === id ? { ...item, escalated: !item.escalated } : item)));
  };

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Risk Izleme Merkezi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Riskler</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 xl:grid-cols-[1.05fr_0.95fr]">
        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Oncelikli Risk Kuyrugu</CardTitle>
            <CardDescription>Event gecikmesi, hata orani ve servis sahipligi ile risk yonetimi.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 space-y-2 overflow-y-auto pt-0 lg:h-[calc(100%-66px)]">
            {risks.map((risk) => (
              <article key={risk.id} className="rounded-xl border border-[#BFC9D1]/75 bg-[#EAEFEF]/65 p-3">
                <div className="flex items-start justify-between gap-2">
                  <div>
                    <p className="text-xs font-semibold text-[#25343F] sm:text-sm">{risk.title}</p>
                    <p className="mt-1 text-xs text-[#25343F]/85">
                      {risk.id} | Owner: {risk.owner}
                    </p>
                  </div>
                  <span className={`rounded-full px-2 py-1 text-[10px] font-semibold uppercase ${levelStyles[risk.level]}`}>
                    {risk.level}
                  </span>
                </div>
                <div className="mt-2 flex items-center justify-between gap-3">
                  <p className="text-xs text-[#25343F]/85">Risk Skoru: {risk.score}/100</p>
                  <Button
                    onClick={() => toggleEscalation(risk.id)}
                    className={`h-7 px-2 text-[11px] sm:h-8 sm:px-3 sm:text-xs ${
                      risk.escalated
                        ? 'bg-[#BFC9D1] text-[#25343F] hover:bg-[#b0bcc6]'
                        : 'bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37]'
                    }`}
                  >
                    {risk.escalated ? 'Eskalasyonu Kapat' : 'Eskalasyon Ac'}
                  </Button>
                </div>
              </article>
            ))}
          </CardContent>
        </Card>

        <div className="grid min-h-0 grid-rows-[auto_1fr] gap-3">
          <div className="grid grid-cols-2 gap-2 lg:gap-3">
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
                  <AlertTriangle size={14} />
                  Kritik Risk
                </CardTitle>
              </CardHeader>
              <CardContent className="pt-0">
                <p className="text-lg font-bold text-[#25343F] sm:text-2xl">{criticalCount}</p>
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
                  <ShieldCheck size={14} />
                  Eskale Edilen
                </CardTitle>
              </CardHeader>
              <CardContent className="pt-0">
                <p className="text-lg font-bold text-[#25343F] sm:text-2xl">{escalatedCount}</p>
              </CardContent>
            </Card>
          </div>

          <Card className="min-h-0">
            <CardHeader className="pb-2">
              <CardTitle className="text-sm text-[#25343F]">Risk Skoru Trendi</CardTitle>
              <CardDescription>Event altyapisina bagli operasyonel risk skorunun gunluk takibi.</CardDescription>
            </CardHeader>
            <CardContent className="min-h-0 pt-0 lg:h-[calc(100%-66px)]">
              <div className="h-28 sm:h-40 lg:h-[calc(100%-2px)]">
                <ResponsiveContainer width="100%" height="100%">
                  <AreaChart data={RISK_SCORE_TREND}>
                    <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
                    <XAxis dataKey="day" tick={{ fontSize: 11 }} stroke="#25343F" />
                    <YAxis tick={{ fontSize: 11 }} stroke="#25343F" />
                    <Tooltip />
                    <Area type="monotone" dataKey="score" stroke="#25343F" fill="#FF9B51" fillOpacity={0.35} />
                  </AreaChart>
                </ResponsiveContainer>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </section>
  );
};

export default RisksSection;
