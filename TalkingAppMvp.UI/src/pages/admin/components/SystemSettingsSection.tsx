import { useState } from 'react';
import { CircleDot, UserCog, Users } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';

type Employee = {
  id: string;
  name: string;
  online: boolean;
  active: boolean;
};

const INITIAL_EMPLOYEES: Employee[] = [
  { id: 'e-1', name: 'Message Consumer Worker', online: true, active: true },
  { id: 'e-2', name: 'Analytics Ingest Worker', online: true, active: true },
  { id: 'e-3', name: 'Notification Dispatcher', online: false, active: true },
  { id: 'e-4', name: 'Report Export Worker', online: false, active: false },
];

const INITIAL_POPULAR_GROUPS = ['Message Ops', 'Order + Payment Ops', 'AI Moderation'];
const INITIAL_POPULAR_USERS = ['Event Monitor Bot', 'Billing Watcher', 'Support Lead'];

const SystemSettingsSection = () => {
  const [employees, setEmployees] = useState(INITIAL_EMPLOYEES);
  const [popularGroups, setPopularGroups] = useState(INITIAL_POPULAR_GROUPS);
  const [popularUsers, setPopularUsers] = useState(INITIAL_POPULAR_USERS);

  const toggleEmployeeStatus = (id: string) => {
    setEmployees((prev) => prev.map((employee) => (employee.id === id ? { ...employee, active: !employee.active } : employee)));
  };

  const removePopularGroup = (name: string) => {
    setPopularGroups((prev) => prev.filter((item) => item !== name));
  };

  const removePopularUser = (name: string) => {
    setPopularUsers((prev) => prev.filter((item) => item !== name));
  };

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Sistem Yonetimi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Sistem Ayarlari</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 xl:grid-cols-2">
        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
              <UserCog size={16} />
              Calisan Kullanici Yonetimi
            </CardTitle>
            <CardDescription>Calisanlari pasife alma ve online durumunu izleme.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 overflow-y-auto space-y-2 pt-0 lg:h-[calc(100%-66px)]">
            {employees.map((employee) => (
              <article key={employee.id} className="flex items-center justify-between rounded-lg border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-2">
                <div>
                  <p className="text-sm font-semibold text-[#25343F]">{employee.name}</p>
                  <p className="mt-1 inline-flex items-center gap-1 text-[11px] text-[#25343F]/85">
                    <CircleDot size={10} className={employee.online ? 'text-[#FF9B51]' : 'text-[#BFC9D1]'} />
                    {employee.online ? 'Cevrim Ici' : 'Cevrim Disi'}
                  </p>
                </div>
                <Button
                  onClick={() => toggleEmployeeStatus(employee.id)}
                  className={`h-8 px-3 text-xs ${
                    employee.active
                      ? 'bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37]'
                      : 'bg-[#BFC9D1] text-[#25343F] hover:bg-[#b0bcc6]'
                  }`}
                >
                  {employee.active ? 'Pasife Cek' : 'Aktif Et'}
                </Button>
              </article>
            ))}
          </CardContent>
        </Card>

        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="flex items-center gap-2 text-sm text-[#25343F]">
              <Users size={16} />
              Populer Listeler
            </CardTitle>
            <CardDescription>Populer grup ve kullanicilari listeden cikartin.</CardDescription>
          </CardHeader>
          <CardContent className="min-h-0 overflow-y-auto space-y-3 pt-0 lg:h-[calc(100%-66px)]">
            <section>
              <p className="mb-2 text-xs font-semibold text-[#25343F]/85">Populer Gruplar</p>
              <div className="space-y-2">
                {popularGroups.map((group) => (
                  <div key={group} className="flex items-center justify-between rounded-lg border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-2">
                    <span className="text-sm text-[#25343F]">{group}</span>
                    <Button
                      onClick={() => removePopularGroup(group)}
                      className="h-8 bg-[#FF9B51] px-3 text-xs text-[#25343F] hover:bg-[#f3a468]"
                    >
                      Listeden Cikar
                    </Button>
                  </div>
                ))}
              </div>
            </section>

            <section>
              <p className="mb-2 text-xs font-semibold text-[#25343F]/85">Populer Kullanicilar</p>
              <div className="space-y-2">
                {popularUsers.map((user) => (
                  <div key={user} className="flex items-center justify-between rounded-lg border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-2">
                    <span className="text-sm text-[#25343F]">{user}</span>
                    <Button
                      onClick={() => removePopularUser(user)}
                      className="h-8 bg-[#FF9B51] px-3 text-xs text-[#25343F] hover:bg-[#f3a468]"
                    >
                      Listeden Cikar
                    </Button>
                  </div>
                ))}
              </div>
            </section>
          </CardContent>
        </Card>
      </div>
    </section>
  );
};

export default SystemSettingsSection;

