import { useMemo, useState } from 'react';
import { Search } from 'lucide-react';
import { Cell, Pie, PieChart, ResponsiveContainer, Tooltip } from 'recharts';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import { Input } from '../../../components/ui/input';

type LogLevel = 'info' | 'warning' | 'error';

type LogRecord = {
  id: string;
  timestamp: string;
  userId: string;
  service: string;
  eventType: string;
  correlationId: string;
  level: LogLevel;
  message: string;
};

const LOGS: LogRecord[] = [
  { id: 'l-1', timestamp: '2026-03-01', userId: 'u-1001', service: 'Identity', eventType: 'UserLogin', correlationId: 'corr-91fd', level: 'info', message: 'User login event consumed.' },
  { id: 'l-2', timestamp: '2026-03-01', userId: 'u-1002', service: 'Order', eventType: 'OrderCreated', correlationId: 'corr-42ab', level: 'info', message: 'Order created event tracked.' },
  { id: 'l-3', timestamp: '2026-03-02', userId: 'u-1003', service: 'Payment', eventType: 'OrderFailure', correlationId: 'corr-77de', level: 'warning', message: 'Failure ratio is above threshold.' },
  { id: 'l-4', timestamp: '2026-03-02', userId: 'u-1001', service: 'Notification', eventType: 'NotificationRequested', correlationId: 'corr-93ze', level: 'info', message: 'Notification request accepted.' },
  { id: 'l-5', timestamp: '2026-03-03', userId: 'u-1004', service: 'Analytics', eventType: 'SentMessage', correlationId: 'corr-118x', level: 'info', message: 'SentMessage analytics persisted.' },
  { id: 'l-6', timestamp: '2026-03-03', userId: 'u-1003', service: 'Analytics', eventType: 'AISuggested', correlationId: 'corr-671k', level: 'warning', message: 'AI suggestion volume spike detected.' },
  { id: 'l-7', timestamp: '2026-03-03', userId: 'u-1002', service: 'Message', eventType: 'SentMessageToGroup', correlationId: 'corr-002m', level: 'error', message: 'Queue lag exceeded SLA in message bus.' },
  { id: 'l-8', timestamp: '2026-02-27', userId: 'u-1001', service: 'Subscriber', eventType: 'PlanExpired', correlationId: 'corr-804n', level: 'warning', message: 'Plan expiration batch produced high churn signal.' },
];

const LOG_LEVEL_COLORS: Record<LogLevel, string> = {
  info: '#BFC9D1',
  warning: '#FF9B51',
  error: '#25343F',
};

const LogsSection = () => {
  const [mode, setMode] = useState<'day' | 'month'>('day');
  const [dayFilter, setDayFilter] = useState('2026-03-03');
  const [monthFilter, setMonthFilter] = useState('2026-03');
  const [userIdFilter, setUserIdFilter] = useState('');
  const [serviceFilter, setServiceFilter] = useState('');

  const filteredLogs = useMemo(() => {
    const byDate = LOGS.filter((log) => (mode === 'day' ? log.timestamp === dayFilter : log.timestamp.startsWith(monthFilter)));

    const byUser = !userIdFilter.trim()
      ? byDate
      : byDate.filter((log) => log.userId.toLowerCase().includes(userIdFilter.trim().toLowerCase()));

    return !serviceFilter.trim()
      ? byUser
      : byUser.filter((log) => log.service.toLowerCase().includes(serviceFilter.trim().toLowerCase()));
  }, [dayFilter, mode, monthFilter, serviceFilter, userIdFilter]);

  const ratios = useMemo(() => {
    const total = filteredLogs.length || 1;
    const info = filteredLogs.filter((log) => log.level === 'info').length;
    const warning = filteredLogs.filter((log) => log.level === 'warning').length;
    const error = filteredLogs.filter((log) => log.level === 'error').length;
    return [
      { name: 'Info', value: Math.round((info / total) * 100), color: LOG_LEVEL_COLORS.info },
      { name: 'Warning', value: Math.round((warning / total) * 100), color: LOG_LEVEL_COLORS.warning },
      { name: 'Error', value: Math.round((error / total) * 100), color: LOG_LEVEL_COLORS.error },
    ];
  }, [filteredLogs]);

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Sistem Gunlukleri</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Log Kayitlari</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 lg:grid-cols-[1.15fr_0.85fr]">
        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Anlamli ve Aranabilir Log Listesi</CardTitle>
            <CardDescription>Gun/ay, userId ve service bazli filtreleme.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 space-y-3 pt-0 lg:h-[calc(100%-66px)]">
            <div className="grid grid-cols-1 gap-2 md:grid-cols-4">
              <div className="grid grid-cols-2 rounded-md border border-[#BFC9D1] bg-[#EAEFEF]/70 p-1">
                <button
                  type="button"
                  onClick={() => setMode('day')}
                  className={`rounded-md px-2 py-1 text-xs font-semibold ${mode === 'day' ? 'bg-[#25343F] text-[#EAEFEF]' : 'text-[#25343F]'}`}
                >
                  Gun
                </button>
                <button
                  type="button"
                  onClick={() => setMode('month')}
                  className={`rounded-md px-2 py-1 text-xs font-semibold ${mode === 'month' ? 'bg-[#25343F] text-[#EAEFEF]' : 'text-[#25343F]'}`}
                >
                  Ay
                </button>
              </div>
              {mode === 'day' ? (
                <Input type="date" value={dayFilter} onChange={(event) => setDayFilter(event.target.value)} />
              ) : (
                <Input type="month" value={monthFilter} onChange={(event) => setMonthFilter(event.target.value)} />
              )}
              <div className="relative">
                <Search size={14} className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[#25343F]/90" />
                <Input className="pl-8" value={userIdFilter} onChange={(event) => setUserIdFilter(event.target.value)} placeholder="userId ara..." />
              </div>
              <Input value={serviceFilter} onChange={(event) => setServiceFilter(event.target.value)} placeholder="service ara..." />
            </div>

            <div className="max-h-72 overflow-y-auto space-y-2 pr-1 lg:h-[calc(100%-50px)] lg:max-h-none">
              {filteredLogs.map((log) => (
                <article key={log.id} className="rounded-lg border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-2">
                  <div className="flex items-center justify-between gap-2">
                    <span className="text-[11px] font-semibold text-[#25343F]">{log.timestamp}</span>
                    <span className="rounded-full px-2 py-0.5 text-[10px] font-semibold" style={{ backgroundColor: `${LOG_LEVEL_COLORS[log.level]}55`, color: '#25343F' }}>
                      {log.level.toUpperCase()}
                    </span>
                  </div>
                  <p className="mt-1 text-xs text-[#25343F]">userId: {log.userId} | service: {log.service}</p>
                  <p className="mt-1 text-xs text-[#25343F]/90">event: {log.eventType} | correlation: {log.correlationId}</p>
                  <p className="mt-1 text-xs text-[#25343F]/90">{log.message}</p>
                </article>
              ))}
              {filteredLogs.length === 0 && (
                <div className="rounded-lg border border-dashed border-[#BFC9D1] p-3 text-xs text-[#25343F]">Filtreye uygun log bulunamadi.</div>
              )}
            </div>
          </CardContent>
        </Card>

        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Log Seviye Oranlari</CardTitle>
            <CardDescription>Warning, info ve error dagilim yuzdesi.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 pt-0 lg:h-[calc(100%-66px)]">
            <div className="h-32 sm:h-40 lg:h-[calc(100%-40px)]">
              <ResponsiveContainer width="100%" height="100%">
                <PieChart>
                  <Tooltip />
                  <Pie data={ratios} dataKey="value" nameKey="name" cx="50%" cy="50%" innerRadius={32} outerRadius={56}>
                    {ratios.map((entry) => (
                      <Cell key={entry.name} fill={entry.color} />
                    ))}
                  </Pie>
                </PieChart>
              </ResponsiveContainer>
            </div>
            <div className="mt-2 space-y-1">
              {ratios.map((ratio) => (
                <div key={ratio.name} className="flex items-center justify-between text-xs text-[#25343F]/90">
                  <span>{ratio.name}</span>
                  <span>%{ratio.value}</span>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      </div>
    </section>
  );
};

export default LogsSection;
