import { Search, UserRound } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../../components/ui/card';
import { Input } from '../../../../components/ui/input';
import type { UserRecord } from './types';

type UserSearchPanelProps = {
  searchTerm: string;
  onSearchChange: (value: string) => void;
  filteredUsers: UserRecord[];
  onSelectUser: (user: UserRecord) => void;
};

const UserSearchPanel = ({ searchTerm, onSearchChange, filteredUsers, onSelectUser }: UserSearchPanelProps) => {
  return (
    <Card className="h-full min-h-0 overflow-auto lg:overflow-hidden">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <CardTitle className="text-[#25343F]">Kullanici Arama</CardTitle>
        <CardDescription>Email veya Id bazli kullanici arayin.</CardDescription>
      </CardHeader>
      <CardContent className="min-h-0 p-2 sm:p-3 lg:h-[calc(100%-73px)] lg:p-4">
        <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-full lg:gap-3 xl:grid-cols-[0.9fr_1.1fr]">
          <section className="space-y-2 rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-3">
            <label className="text-xs font-semibold text-[#25343F]/85">Kullanici Ara</label>
            <div className="relative">
              <Search size={14} className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[#25343F]/90" />
              <Input
                className="pl-8"
                value={searchTerm}
                onChange={(event) => onSearchChange(event.target.value)}
                placeholder="Email veya Id yazin..."
                data-testid="user-search-input"
              />
            </div>
            <p className="text-xs text-[#25343F]/90">Bulunan sonuc: {filteredUsers.length}</p>
          </section>

          <section className="min-h-0 rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-3">
            <p className="mb-2 text-xs font-semibold text-[#25343F]/85">Aranan Kullanicilar</p>
            <div className="max-h-72 space-y-2 overflow-y-auto pr-1 lg:h-[calc(100%-24px)] lg:max-h-none">
              {filteredUsers.map((user) => (
                <button
                  key={user.id}
                  type="button"
                  onClick={() => onSelectUser(user)}
                  className="flex w-full items-start gap-2 rounded-lg border border-[#BFC9D1] bg-white p-2 text-left transition hover:border-[#25343F]/35"
                  data-testid={`user-result-${user.id}`}
                >
                  <span className="mt-0.5 grid h-7 w-7 shrink-0 place-items-center rounded-md bg-[#25343F] text-[#EAEFEF]">
                    <UserRound size={14} />
                  </span>
                  <span className="min-w-0">
                    <p className="truncate text-xs font-semibold text-[#25343F]">{user.fullName}</p>
                    <p className="truncate text-[11px] text-[#25343F]/85">{user.email}</p>
                    <p className="text-[11px] text-[#25343F]/90">Id: {user.id}</p>
                  </span>
                </button>
              ))}
              {filteredUsers.length === 0 && (
                <div className="rounded-lg border border-dashed border-[#BFC9D1] p-3 text-xs text-[#25343F]">Sonuc bulunamadi.</div>
              )}
            </div>
          </section>
        </div>
      </CardContent>
    </Card>
  );
};

export default UserSearchPanel;

