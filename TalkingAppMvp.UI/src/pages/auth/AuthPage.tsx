import type { FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAppDispatch } from '../../app/hooks';
import { useLoginMutation, useRegisterMutation } from '../../features/auth/authApi';
import { setCredentials } from '../../features/auth/authSlice';
import AuthFormCard from './components/AuthFormCard';
import AuthHeroPanel from './components/AuthHeroPanel';
import { useAuthFormState } from './hooks/useAuthFormState';
import { extractAuthErrorMessage } from './utils/extractAuthErrorMessage';

const AuthPage = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const [login, { isLoading: isLoginLoading }] = useLoginMutation();
  const [register, { isLoading: isRegisterLoading }] = useRegisterMutation();
  const {
    mode,
    setMode,
    showPassword,
    setShowPassword,
    emailOrUsername,
    setEmailOrUsername,
    email,
    setEmail,
    password,
    setPassword,
    firstName,
    setFirstName,
    lastName,
    setLastName,
    username,
    setUsername,
    rememberMe,
    setRememberMe,
    formError,
    setFormError,
    successMessage,
    setSuccessMessage,
    resetFeedback,
  } = useAuthFormState();

  const isLogin = mode === 'login';
  const isSubmitting = isLogin ? isLoginLoading : isRegisterLoading;

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    resetFeedback();

    try {
      if (isLogin) {
        const response = await login({
          emailOrUsername: emailOrUsername.trim(),
          password,
        }).unwrap();

        const authData = (response.datas ?? {}) as {
          userId?: string;
          accessToken?: string;
          refreshToken?: string;
          UserId?: string;
          AccessToken?: string;
          RefreshToken?: string;
        };

        const userId = authData.userId ?? authData.UserId;
        const accessToken = authData.accessToken ?? authData.AccessToken;
        const refreshToken = authData.refreshToken ?? authData.RefreshToken;

        if (!userId || !accessToken || !refreshToken) {
          setFormError('Login response eksik alanlar iceriyor.');
          return;
        }

        dispatch(
          setCredentials({
            token: accessToken,
            refreshToken,
            userId,
            email: emailOrUsername.trim(),
          }),
        );

        navigate('/app/messages');
        return;
      }

      await register({
        username: username.trim(),
        email: email.trim().toLowerCase(),
        password,
        firstName: firstName.trim(),
        lastName: lastName.trim(),
      }).unwrap();

      setMode('login');
      setEmailOrUsername(email.trim().toLowerCase());
      setPassword('');
      setSuccessMessage('Kayit tamamlandi. Simdi giris yapabilirsiniz.');
    } catch (error) {
      setFormError(extractAuthErrorMessage(error));
    }
  };

  return (
    <section className="relative w-full max-w-6xl rounded-[2rem] border border-[#BFC9D1]/70 bg-[#EAEFEF] p-2 shadow-[0_32px_90px_rgba(37,52,63,0.28)] lg:h-full lg:max-h-full lg:overflow-hidden">
      <div className="absolute inset-0 bg-[radial-gradient(circle_at_top_left,#BFC9D155_0%,transparent_55%),radial-gradient(circle_at_bottom_right,#FF9B5144_0%,transparent_40%)]" />

      <div className="relative grid min-h-0 grid-cols-1 gap-2 rounded-[1.5rem] bg-[#EAEFEF]/90 p-1.5 lg:h-full lg:max-h-full lg:grid-cols-[1.1fr_0.9fr]">
        <AuthHeroPanel />

        <AuthFormCard
          mode={mode}
          showPassword={showPassword}
          emailOrUsername={emailOrUsername}
          email={email}
          password={password}
          firstName={firstName}
          lastName={lastName}
          username={username}
          rememberMe={rememberMe}
          formError={formError}
          successMessage={successMessage}
          isSubmitting={isSubmitting}
          onModeChange={setMode}
          onTogglePassword={() => setShowPassword((prev) => !prev)}
          onEmailOrUsernameChange={setEmailOrUsername}
          onEmailChange={setEmail}
          onPasswordChange={setPassword}
          onFirstNameChange={setFirstName}
          onLastNameChange={setLastName}
          onUsernameChange={setUsername}
          onRememberMeChange={setRememberMe}
          onSubmit={handleSubmit}
        />
      </div>
    </section>
  );
};

export default AuthPage;
