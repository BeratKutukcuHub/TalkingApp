import type { AuthMode } from '../types';

type AuthModeToggleProps = {
  mode: AuthMode;
  onChange: (mode: AuthMode) => void;
};

const AuthModeToggle = ({ mode, onChange }: AuthModeToggleProps) => {
  const isLogin = mode === 'login';

  return (
    <div className="mx-auto mt-3 flex w-full max-w-md rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] p-1">
      <button
        type="button"
        onClick={() => onChange('login')}
        className={`inline-flex w-1/2 items-center justify-center rounded-lg px-3 py-2 text-sm font-semibold transition ${
          isLogin ? 'bg-[#25343F] text-[#EAEFEF]' : 'text-[#25343F]/70 hover:bg-[#BFC9D1]/35'
        }`}
      >
        Giris Yap
      </button>
      <button
        type="button"
        onClick={() => onChange('register')}
        className={`inline-flex w-1/2 items-center justify-center rounded-lg px-3 py-2 text-sm font-semibold transition ${
          !isLogin ? 'bg-[#FF9B51] text-[#25343F]' : 'text-[#25343F]/70 hover:bg-[#BFC9D1]/35'
        }`}
      >
        Kayit Ol
      </button>
    </div>
  );
};

export default AuthModeToggle;
