import { ArrowLeft, ShieldAlert } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import type { Subscription, UserRole } from './user-management/types';

type UserActionsPanelProps = {
  userName: string;
  role: UserRole;
  subscription: Subscription;
  blocked: boolean;
  hasChanges: boolean;
  showBlockConfirm: boolean;
  onRoleChange: (value: UserRole) => void;
  onSubscriptionChange: (value: Subscription) => void;
  onUpdate: () => void;
  onToggleBlock: () => void;
  onBack: () => void;
  onConfirmBlock: () => void;
  onCancelBlock: () => void;
};

const USER_ROLE_OPTIONS: UserRole[] = ['Admin', 'Moderator', 'User'];
const SUBSCRIPTION_OPTIONS: Subscription[] = ['Free', 'Pro', 'Enterprise'];

const UserActionsPanel = ({
  userName,
  role,
  subscription,
  blocked,
  hasChanges,
  showBlockConfirm,
  onRoleChange,
  onSubscriptionChange,
  onUpdate,
  onToggleBlock,
  onBack,
  onConfirmBlock,
  onCancelBlock,
}: UserActionsPanelProps) => {
  return (
    <Card className="relative h-full">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <div className="flex items-center justify-between gap-2">
          <Button onClick={onBack} className="h-9 bg-[#EAEFEF] px-3 text-[#25343F] hover:bg-[#BFC9D1]/60">
            <ArrowLeft size={14} className="mr-2" />
            Geri
          </Button>
          <CardTitle className="text-[#25343F]">Kullanici Islemleri</CardTitle>
        </div>
        <CardDescription>{userName} icin rol, abonelik ve erisim islemleri.</CardDescription>
      </CardHeader>

      <CardContent className="space-y-4 p-4">
        <section className="rounded-xl border border-[#BFC9D1] bg-white p-3">
          <p className="text-xs font-semibold uppercase tracking-[0.12em] text-[#25343F]">Rol ve Abonelik</p>
          <div className="mt-2 grid grid-cols-1 gap-3">
            <label className="space-y-1">
              <span className="text-xs font-semibold text-[#25343F]/90">Rol</span>
              <select
                value={role}
                onChange={(event) => onRoleChange(event.target.value as UserRole)}
                className="h-10 w-full rounded-md border border-[#BFC9D1] bg-[#EAEFEF] px-3 text-sm text-[#25343F] outline-none focus:ring-2 focus:ring-[#25343F]/20"
                data-testid="user-role-select"
              >
                {USER_ROLE_OPTIONS.map((item) => (
                  <option key={item} value={item}>
                    {item}
                  </option>
                ))}
              </select>
            </label>

            <label className="space-y-1">
              <span className="text-xs font-semibold text-[#25343F]/90">Abonelik</span>
              <select
                value={subscription}
                onChange={(event) => onSubscriptionChange(event.target.value as Subscription)}
                className="h-10 w-full rounded-md border border-[#BFC9D1] bg-[#EAEFEF] px-3 text-sm text-[#25343F] outline-none focus:ring-2 focus:ring-[#25343F]/20"
                data-testid="user-subscription-select"
              >
                {SUBSCRIPTION_OPTIONS.map((item) => (
                  <option key={item} value={item}>
                    {item}
                  </option>
                ))}
              </select>
            </label>
          </div>
        </section>

        <Button
          onClick={onUpdate}
          disabled={!hasChanges}
          className="w-full bg-[#25343F] py-2 text-[#EAEFEF] hover:bg-[#1f2d37]"
          data-testid="user-update-btn"
        >
          Guncelle
        </Button>

        <Button
          onClick={onToggleBlock}
          className={`w-full py-2 ${
            blocked ? 'bg-[#BFC9D1] text-[#25343F] hover:bg-[#b1bcc6]' : 'bg-[#FF9B51] text-[#25343F] hover:bg-[#f4a468]'
          }`}
          data-testid="user-block-toggle-btn"
        >
          <ShieldAlert size={14} className="mr-2" />
          {blocked ? 'Engeli Kaldir' : 'Kullaniciyi Engelle'}
        </Button>
      </CardContent>

      {showBlockConfirm && (
        <div className="absolute inset-0 grid place-items-center bg-[#25343F]/35">
          <div className="w-full max-w-sm rounded-xl border border-[#BFC9D1] bg-white p-4 shadow-xl">
            <p className="text-sm font-semibold text-[#25343F]">Emin misiniz?</p>
            <p className="mt-1 text-xs text-[#25343F]/85">Bu kullaniciyi engellemek istediginize emin misiniz?</p>
            <div className="mt-4 flex gap-2">
              <Button onClick={onCancelBlock} className="flex-1 bg-[#EAEFEF] text-[#25343F] hover:bg-[#d7dede]">
                Vazgec
              </Button>
              <Button onClick={onConfirmBlock} className="flex-1 bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37]">
                Evet, Engelle
              </Button>
            </div>
          </div>
        </div>
      )}
    </Card>
  );
};

export default UserActionsPanel;

