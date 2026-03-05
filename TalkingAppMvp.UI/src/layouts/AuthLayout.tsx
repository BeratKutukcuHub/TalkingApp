import { Outlet, Navigate } from 'react-router-dom';
import { useAppSelector } from '../app/hooks';

const AuthLayout = () => {
  const isAuthenticated = useAppSelector((state) => state.auth.isAuthenticated);

  if (isAuthenticated) {
    return <Navigate to="/app/messages" replace />;
  }

  return (
    <div className="relative flex min-h-[100dvh] items-center justify-center overflow-x-hidden overflow-y-auto bg-[#EAEFEF] p-2 sm:p-3 md:h-[100dvh] md:max-h-[100dvh] md:overflow-hidden md:p-4">
      <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(circle_at_10%_15%,#BFC9D1_0%,transparent_35%),radial-gradient(circle_at_88%_86%,#FF9B51_0%,transparent_35%)] opacity-45" />
      <div className="pointer-events-none absolute inset-0 bg-[linear-gradient(140deg,rgba(191,201,209,0.28)_0%,transparent_30%,rgba(37,52,63,0.15)_70%,rgba(255,155,81,0.28)_100%)]" />
      <Outlet />
    </div>
  );
};

export default AuthLayout;
