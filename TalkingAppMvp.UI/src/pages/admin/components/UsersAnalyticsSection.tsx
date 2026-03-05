import { useMemo, useState } from 'react';
import {
  Area,
  AreaChart,
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  Line,
  LineChart,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import AnalyticsChartCard from './users-analytics/AnalyticsChartCard';
import { ACTIVE_USERS_DAILY, PLAN_EVENT_RATIO_SERIES, USER_ACTIVITY_MONTHLY, USER_LIFECYCLE_MONTHLY } from './users-analytics/data';
import { getMaxStartIndex, getWindowSlice } from './users-analytics/helpers';
import type { ExpandKey } from './users-analytics/types';

const UsersAnalyticsSection = () => {
  const [expanded, setExpanded] = useState<Record<ExpandKey, boolean>>({
    gender: false,
    active: false,
    subs: false,
    activity: false,
  });

  const genderWindow = 6;
  const activeWindow = 7;
  const activityWindow = 6;

  const [genderStart, setGenderStart] = useState(getMaxStartIndex(USER_LIFECYCLE_MONTHLY.length, genderWindow));
  const [activeStart, setActiveStart] = useState(getMaxStartIndex(ACTIVE_USERS_DAILY.length, activeWindow));
  const [activityStart, setActivityStart] = useState(getMaxStartIndex(USER_ACTIVITY_MONTHLY.length, activityWindow));
  const [subsIndex, setSubsIndex] = useState(PLAN_EVENT_RATIO_SERIES.length - 1);

  const genderData = useMemo(() => getWindowSlice(USER_LIFECYCLE_MONTHLY, genderStart, genderWindow), [genderStart]);
  const activeData = useMemo(() => getWindowSlice(ACTIVE_USERS_DAILY, activeStart, activeWindow), [activeStart]);
  const activityData = useMemo(() => getWindowSlice(USER_ACTIVITY_MONTHLY, activityStart, activityWindow), [activityStart]);

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 xl:overflow-hidden">
      <header className="mb-2">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Kullanıcı Analitiği</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg">Kullanıcı Davranış Analizi</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 xl:h-[calc(100%-56px)] xl:grid-cols-2">
        <AnalyticsChartCard
          title="Kullanici Yasam Dongusu (Ay Ay)"
          description="UserRegistered ve UserLogin eventlerinin trendi."
          expanded={expanded.gender}
          canMoveLeft={genderStart > 0}
          canMoveRight={genderStart < getMaxStartIndex(USER_LIFECYCLE_MONTHLY.length, genderWindow)}
          onMoveLeft={() => setGenderStart((prev) => Math.max(0, prev - 1))}
          onMoveRight={() => setGenderStart((prev) => Math.min(getMaxStartIndex(USER_LIFECYCLE_MONTHLY.length, genderWindow), prev + 1))}
          onToggleExpand={() => setExpanded((prev) => ({ ...prev, gender: !prev.gender }))}
        >
          <ResponsiveContainer width="100%" height="100%">
            <AreaChart data={genderData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="month" stroke="#25343F" tick={{ fontSize: 9 }} />
              <YAxis stroke="#25343F" tick={{ fontSize: 9 }} />
              <Tooltip />
              <Area type="monotone" dataKey="registered" stroke="#FF9B51" fill="#FF9B51" fillOpacity={0.35} name="UserRegistered" />
              <Area type="monotone" dataKey="loggedIn" stroke="#25343F" fill="#25343F" fillOpacity={0.22} name="UserLogin" />
            </AreaChart>
          </ResponsiveContainer>
        </AnalyticsChartCard>

        <AnalyticsChartCard
          title="Aktif Kullanici (Gun Gun)"
          description="UserLogin uzerinden hesaplanan gunluk aktif kullanici."
          expanded={expanded.active}
          canMoveLeft={activeStart > 0}
          canMoveRight={activeStart < getMaxStartIndex(ACTIVE_USERS_DAILY.length, activeWindow)}
          onMoveLeft={() => setActiveStart((prev) => Math.max(0, prev - 1))}
          onMoveRight={() => setActiveStart((prev) => Math.min(getMaxStartIndex(ACTIVE_USERS_DAILY.length, activeWindow), prev + 1))}
          onToggleExpand={() => setExpanded((prev) => ({ ...prev, active: !prev.active }))}
        >
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={activeData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="day" stroke="#25343F" tick={{ fontSize: 9 }} />
              <YAxis stroke="#25343F" tick={{ fontSize: 9 }} />
              <Tooltip />
              <Line type="monotone" dataKey="active" stroke="#25343F" strokeWidth={2.5} dot={{ r: 3, fill: '#FF9B51' }} />
            </LineChart>
          </ResponsiveContainer>
        </AnalyticsChartCard>

        <AnalyticsChartCard
          title="Plan Event Dagilimi"
          description={`Donem: ${PLAN_EVENT_RATIO_SERIES[subsIndex].period}`}
          expanded={expanded.subs}
          canMoveLeft={subsIndex > 0}
          canMoveRight={subsIndex < PLAN_EVENT_RATIO_SERIES.length - 1}
          onMoveLeft={() => setSubsIndex((prev) => Math.max(0, prev - 1))}
          onMoveRight={() => setSubsIndex((prev) => Math.min(PLAN_EVENT_RATIO_SERIES.length - 1, prev + 1))}
          onToggleExpand={() => setExpanded((prev) => ({ ...prev, subs: !prev.subs }))}
        >
          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Tooltip />
              <Pie
                data={PLAN_EVENT_RATIO_SERIES[subsIndex].data}
                dataKey="value"
                nameKey="name"
                cx="50%"
                cy="50%"
                innerRadius={expanded.subs ? 42 : 30}
                outerRadius={expanded.subs ? 64 : 48}
              >
                {PLAN_EVENT_RATIO_SERIES[subsIndex].data.map((entry) => (
                  <Cell key={entry.name} fill={entry.color} />
                ))}
              </Pie>
            </PieChart>
          </ResponsiveContainer>
        </AnalyticsChartCard>

        <AnalyticsChartCard
          title="Mesaj, Oda ve AI Etkilesimi"
          description="SentMessage, UserJoinedToRoom ve AISuggested event hacmi."
          expanded={expanded.activity}
          canMoveLeft={activityStart > 0}
          canMoveRight={activityStart < getMaxStartIndex(USER_ACTIVITY_MONTHLY.length, activityWindow)}
          onMoveLeft={() => setActivityStart((prev) => Math.max(0, prev - 1))}
          onMoveRight={() => setActivityStart((prev) => Math.min(getMaxStartIndex(USER_ACTIVITY_MONTHLY.length, activityWindow), prev + 1))}
          onToggleExpand={() => setExpanded((prev) => ({ ...prev, activity: !prev.activity }))}
        >
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={activityData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#EAEFEF" />
              <XAxis dataKey="month" stroke="#25343F" tick={{ fontSize: 9 }} />
              <YAxis yAxisId="left" stroke="#25343F" tick={{ fontSize: 9 }} />
              <Tooltip />
              <Bar yAxisId="left" dataKey="messages" fill="#25343F" radius={[4, 4, 0, 0]} name="SentMessage" />
              <Bar yAxisId="left" dataKey="rooms" fill="#FF9B51" radius={[4, 4, 0, 0]} name="UserJoinedToRoom" />
              <Bar yAxisId="left" dataKey="aiSuggestions" fill="#BFC9D1" radius={[4, 4, 0, 0]} name="AISuggested" />
            </BarChart>
          </ResponsiveContainer>
        </AnalyticsChartCard>
      </div>
    </section>
  );
};

export default UsersAnalyticsSection;

