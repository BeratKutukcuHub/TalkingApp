import { FiEye, FiEyeOff } from 'react-icons/fi';
import type { AuthMode } from '../types';

type AuthFieldsProps = {
  mode: AuthMode;
  emailOrUsername: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  username: string;
  showPassword: boolean;
  onEmailOrUsernameChange: (value: string) => void;
  onEmailChange: (value: string) => void;
  onPasswordChange: (value: string) => void;
  onFirstNameChange: (value: string) => void;
  onLastNameChange: (value: string) => void;
  onUsernameChange: (value: string) => void;
  onTogglePassword: () => void;
};

const AuthFields = ({
  mode,
  emailOrUsername,
  email,
  password,
  firstName,
  lastName,
  username,
  showPassword,
  onEmailOrUsernameChange,
  onEmailChange,
  onPasswordChange,
  onFirstNameChange,
  onLastNameChange,
  onUsernameChange,
  onTogglePassword,
}: AuthFieldsProps) => {
  const isLogin = mode === 'login';

  return (
    <>
      {!isLogin && (
        <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
          <label className="space-y-1">
            <span className="text-xs font-semibold text-[#25343F]/85">First Name</span>
            <input
              type="text"
              value={firstName}
              onChange={(event) => onFirstNameChange(event.target.value)}
              className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
              placeholder="Ada"
              required
            />
          </label>
          <label className="space-y-1">
            <span className="text-xs font-semibold text-[#25343F]/85">Last Name</span>
            <input
              type="text"
              value={lastName}
              onChange={(event) => onLastNameChange(event.target.value)}
              className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
              placeholder="Soyad"
              required
            />
          </label>
        </div>
      )}

      {!isLogin && (
        <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
          <label className="block space-y-1">
            <span className="text-xs font-semibold text-[#25343F]/85">Username</span>
            <input
              type="text"
              value={username}
              onChange={(event) => onUsernameChange(event.target.value)}
              className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
              placeholder="kullanici_adi"
              required
              minLength={3}
            />
          </label>
          <label className="block space-y-1">
            <span className="text-xs font-semibold text-[#25343F]/85">Email</span>
            <input
              type="email"
              value={email}
              onChange={(event) => onEmailChange(event.target.value)}
              className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
              placeholder="Enter your email"
              required
            />
          </label>
        </div>
      )}

      {isLogin && (
        <label className="block space-y-1">
          <span className="text-xs font-semibold text-[#25343F]/85">Email or Username</span>
          <input
            type="text"
            value={emailOrUsername}
            onChange={(event) => onEmailOrUsernameChange(event.target.value)}
            className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
            placeholder="Enter your email or username"
            required
          />
        </label>
      )}

      <label className="block space-y-1">
        <span className="text-xs font-semibold text-[#25343F]/85">Password</span>
        <div className="relative">
          <input
            type={showPassword ? 'text' : 'password'}
            value={password}
            onChange={(event) => onPasswordChange(event.target.value)}
            className="w-full rounded-xl border border-[#BFC9D1] bg-[#EAEFEF] px-3 py-2 pr-10 text-sm text-[#25343F] outline-none transition focus:border-[#25343F]/60"
            placeholder="Enter your password"
            required
            minLength={isLogin ? 1 : 8}
          />
          <button
            type="button"
            onClick={onTogglePassword}
            className="absolute right-2 top-1/2 -translate-y-1/2 rounded-md p-1 text-[#25343F]/65 transition hover:bg-[#BFC9D1]/35"
            aria-label="Toggle password visibility"
          >
            {showPassword ? <FiEyeOff size={16} /> : <FiEye size={16} />}
          </button>
        </div>
      </label>
    </>
  );
};

export default AuthFields;
