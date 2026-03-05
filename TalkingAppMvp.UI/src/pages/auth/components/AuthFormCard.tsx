import type { FormEvent } from 'react';
import AuthFields from './AuthFields';
import AuthModeToggle from './AuthModeToggle';
import AuthNotice from './AuthNotice';
import GoogleButton from './GoogleButton';
import type { AuthMode } from '../types';

type AuthFormCardProps = {
  mode: AuthMode;
  showPassword: boolean;
  emailOrUsername: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  username: string;
  rememberMe: boolean;
  formError: string;
  successMessage: string;
  isSubmitting: boolean;
  onModeChange: (mode: AuthMode) => void;
  onTogglePassword: () => void;
  onEmailOrUsernameChange: (value: string) => void;
  onEmailChange: (value: string) => void;
  onPasswordChange: (value: string) => void;
  onFirstNameChange: (value: string) => void;
  onLastNameChange: (value: string) => void;
  onUsernameChange: (value: string) => void;
  onRememberMeChange: (value: boolean) => void;
  onSubmit: (event: FormEvent<HTMLFormElement>) => Promise<void>;
};

const AuthFormCard = ({
  mode,
  showPassword,
  emailOrUsername,
  email,
  password,
  firstName,
  lastName,
  username,
  rememberMe,
  formError,
  successMessage,
  isSubmitting,
  onModeChange,
  onTogglePassword,
  onEmailOrUsernameChange,
  onEmailChange,
  onPasswordChange,
  onFirstNameChange,
  onLastNameChange,
  onUsernameChange,
  onRememberMeChange,
  onSubmit,
}: AuthFormCardProps) => {
  const isLogin = mode === 'login';

  return (
    <article className="flex h-full min-h-0 flex-col justify-center overflow-hidden rounded-[1.4rem] border border-[#BFC9D1]/75 bg-gradient-to-b from-[#EAEFEF] via-[#EAEFEF] to-[#dfe6ea] px-4 py-4 sm:px-6">
      <p className="text-center text-base font-semibold text-[#25343F]">TalkingApp</p>

      <AuthModeToggle mode={mode} onChange={onModeChange} />

      <div className="mx-auto mt-4 w-full max-w-md">
        <h1 className="text-center text-3xl font-semibold tracking-tight text-[#25343F]">{isLogin ? 'Tekrar Hos Geldin' : 'Yeni Hesap Olustur'}</h1>
        <p className="mt-1 text-center text-xs text-[#25343F]/70">
          {isLogin ? 'Email ve sifrenle hesabina eris.' : 'Hizli kayit ile topluluguna hemen basla.'}
        </p>

        <form onSubmit={onSubmit} className="mt-4 space-y-3">
          <AuthFields
            mode={mode}
            emailOrUsername={emailOrUsername}
            email={email}
            password={password}
            firstName={firstName}
            lastName={lastName}
            username={username}
            showPassword={showPassword}
            onEmailOrUsernameChange={onEmailOrUsernameChange}
            onEmailChange={onEmailChange}
            onPasswordChange={onPasswordChange}
            onFirstNameChange={onFirstNameChange}
            onLastNameChange={onLastNameChange}
            onUsernameChange={onUsernameChange}
            onTogglePassword={onTogglePassword}
          />

          {isLogin && (
            <div className="flex items-center justify-between text-xs text-[#25343F]/75">
              <label className="inline-flex items-center gap-2">
                <input
                  type="checkbox"
                  checked={rememberMe}
                  onChange={(event) => onRememberMeChange(event.target.checked)}
                  className="h-3.5 w-3.5 rounded border-[#BFC9D1] text-[#25343F] focus:ring-[#25343F]/30"
                />
                Beni hatirla
              </label>
              <button type="button" className="font-semibold text-[#25343F] hover:text-[#FF9B51]">
                Sifremi unuttum
              </button>
            </div>
          )}

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full rounded-xl bg-[#25343F] px-4 py-2.5 text-sm font-semibold text-[#EAEFEF] transition hover:-translate-y-0.5 hover:bg-[#1e2a33] disabled:cursor-not-allowed disabled:opacity-70"
          >
            {isSubmitting ? 'Lutfen bekleyin...' : isLogin ? 'Giris Yap' : 'Hesap Olustur'}
          </button>

          {formError && <AuthNotice type="error" message={formError} />}
          {successMessage && <AuthNotice type="success" message={successMessage} />}

          <GoogleButton />
        </form>
      </div>
    </article>
  );
};

export default AuthFormCard;
