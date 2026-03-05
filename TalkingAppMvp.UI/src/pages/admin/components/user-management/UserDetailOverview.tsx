import { Button } from '../../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../components/ui/card';
import { buildLimitRows } from './helpers';
import type { UserRecord } from './types';

type UserDetailOverviewProps = {
  user: UserRecord;
  onOpenActions: () => void;
};

const UserDetailOverview = ({ user, onOpenActions }: UserDetailOverviewProps) => {
  const limitRows = buildLimitRows(user.subscription, user.usage);

  return (
    <Card className="h-full min-h-0 overflow-auto lg:overflow-hidden">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <CardTitle className="text-[#25343F]">Kullanici Detayi</CardTitle>
        <CardDescription>Aktiflik ve abonelik limit ozetleri.</CardDescription>
      </CardHeader>

      <CardContent className="min-h-0 p-2 sm:p-3 lg:h-[calc(100%-73px)] lg:p-4">
        <div className="grid min-h-0 grid-rows-[auto_1fr_auto] gap-2 lg:h-full lg:gap-3">
          <section className="rounded-xl border border-[#BFC9D1] bg-[#EAEFEF]/70 p-3">
            <div className="flex items-center justify-between gap-3">
              <div>
                <p className="text-sm font-semibold text-[#25343F]">{user.fullName}</p>
                <p className="text-xs text-[#25343F]/85">{user.email}</p>
                <p className="mt-1 text-xs text-[#25343F]/85">Id: {user.id}</p>
                <p className="mt-1 text-xs text-[#25343F]/85">
                  Rol: {user.role} | Abonelik: {user.subscription}
                </p>
              </div>
              <span
                className={`rounded-full px-2 py-1 text-[11px] font-semibold ${
                  user.blocked ? 'bg-[#25343F] text-[#EAEFEF]' : 'bg-[#FF9B51]/25 text-[#25343F]'
                }`}
              >
                {user.blocked ? 'Engellendi' : 'Aktif'}
              </span>
            </div>
          </section>

          <section className="grid min-h-0 grid-cols-1 gap-3 lg:grid-cols-2">
            <div className="rounded-xl border border-[#BFC9D1] bg-white p-3">
              <p className="text-xs font-semibold uppercase tracking-[0.12em] text-[#25343F]">Aktiflik Tracker</p>
              <div className="mt-2 flex items-center justify-between text-xs text-[#25343F]/85">
                <span>Bugun: {user.activeToday ? 'Cevrim Ici' : 'Cevrim Disi'}</span>
                <span>Skor: {user.activityScore}/100</span>
              </div>
              <div className="mt-2 h-2 rounded-full bg-[#EAEFEF]">
                <div className="h-2 rounded-full bg-[#25343F]" style={{ width: `${user.activityScore}%` }} />
              </div>
              <div className="mt-3 flex items-end gap-1">
                {user.weeklyActivity.map((value, index) => (
                  <div key={`${user.id}-activity-${index}`} className="flex-1 rounded-sm bg-[#BFC9D1]/55">
                    <div className="w-full rounded-sm bg-[#25343F]" style={{ height: `${Math.max(8, value)}px` }} />
                  </div>
                ))}
              </div>
            </div>

            <div className="rounded-xl border border-[#BFC9D1] bg-white p-3">
              <p className="text-xs font-semibold uppercase tracking-[0.12em] text-[#25343F]">Abonelik Limitleri</p>
              <div className="mt-3 space-y-2">
                {limitRows.map((row) => {
                  const percent = Math.min(100, Math.round((row.used / row.total) * 100));
                  return (
                    <div key={row.key} className="space-y-1">
                      <div className="flex items-center justify-between text-xs text-[#25343F]/90">
                        <span>{row.label}</span>
                        <span>
                          {row.used}/{row.total}
                        </span>
                      </div>
                      <div className="h-2 rounded-full bg-[#EAEFEF]">
                        <div className={`h-2 rounded-full ${row.barClass}`} style={{ width: `${percent}%` }} />
                      </div>
                    </div>
                  );
                })}
              </div>
            </div>
          </section>

          <Button
            onClick={onOpenActions}
            className="w-full bg-[#25343F] py-2 text-[#EAEFEF] hover:bg-[#1f2d37]"
            data-testid="user-actions-nav-btn"
          >
            Kullanici Islemleri
          </Button>
        </div>
      </CardContent>
    </Card>
  );
};

export default UserDetailOverview;

