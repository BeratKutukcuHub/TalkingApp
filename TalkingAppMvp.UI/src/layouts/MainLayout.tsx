import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAppDispatch, useAppSelector } from '../app/hooks';
import { logout } from '../features/auth/authSlice';

const NAV_ITEMS = [
  { to: '/app/messages', label: 'Mesajlar' },
  { to: '/app/popular-groups', label: 'En Populer Gruplar' },
  { to: '/app/popular-people', label: 'En Populer Kisiler' },
  { to: '/app/upgrade-plan', label: 'Plan Yukselt' },
  { to: '/app/plan-details', label: 'Plan Icerikleri' },
  { to: '/app/faq', label: 'Sikca Sorulan Sorular' },
];

const MainLayout = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const email = useAppSelector((state) => state.auth.email);

  const handleLogout = () => {
    dispatch(logout());
    navigate('/');
  };

  return (
    <div className="relative h-[100svh] max-h-[100svh] overflow-hidden bg-[#EAEFEF] text-[#25343F]">
      <div className="pointer-events-none absolute inset-0 opacity-35" style={{
        backgroundImage:
          'linear-gradient(rgba(37,52,63,0.08) 1px, transparent 1px), linear-gradient(90deg, rgba(37,52,63,0.08) 1px, transparent 1px)',
        backgroundSize: '32px 32px',
      }} />

      <div className="relative z-10 flex h-full min-h-0 flex-col">
        <header className="mx-2 mt-2 flex h-12 shrink-0 items-center justify-between rounded-2xl border border-[#BFC9D1] bg-white/75 px-2 shadow-sm backdrop-blur-sm sm:px-3 md:mx-3 md:mt-3 md:h-14">
          <div className="flex items-center gap-2">
            <div className="grid h-8 w-8 place-items-center rounded-xl bg-[#FF9B51] text-xs font-black text-[#25343F]">TA</div>
            <p className="text-sm font-semibold tracking-wide">TalkingApp</p>
          </div>

          <nav className="hidden items-center gap-1 xl:flex">
            {NAV_ITEMS.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                className={({ isActive }) =>
                  `rounded-lg px-2.5 py-1.5 text-xs font-semibold transition ${
                    isActive
                      ? 'bg-[#25343F] text-[#EAEFEF]'
                      : 'text-[#25343F]/75 hover:bg-[#BFC9D1]/45 hover:text-[#25343F]'
                  }`
                }
              >
                {item.label}
              </NavLink>
            ))}
          </nav>

          <div className="flex items-center gap-2">
            <span className="hidden text-xs text-[#25343F]/70 md:block">{email}</span>
            <button
              type="button"
              onClick={handleLogout}
              className="rounded-lg bg-[#FF9B51] px-3 py-1.5 text-xs font-semibold text-[#25343F] transition hover:bg-[#ffae75]"
            >
              Logout
            </button>
          </div>
        </header>

        <main className="min-h-0 flex-1 overflow-hidden p-2 md:p-3">
          <Outlet />
        </main>

        <footer className="mx-3 mb-3 hidden h-8 shrink-0 items-center justify-center rounded-xl border border-[#BFC9D1]/80 bg-white/70 text-[11px] text-[#25343F]/65 backdrop-blur-sm md:flex">
          TalkingApp MVP - Secure Messaging Layer
        </footer>
      </div>
    </div>
  );
};

export default MainLayout;
