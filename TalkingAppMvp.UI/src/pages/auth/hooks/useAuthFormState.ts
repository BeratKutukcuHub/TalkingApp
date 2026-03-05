import { useState } from 'react';
import type { AuthMode } from '../types';

export const useAuthFormState = () => {
  const [mode, setMode] = useState<AuthMode>('login');
  const [showPassword, setShowPassword] = useState(false);
  const [emailOrUsername, setEmailOrUsername] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [username, setUsername] = useState('');
  const [rememberMe, setRememberMe] = useState(true);
  const [formError, setFormError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  const resetFeedback = () => {
    setFormError('');
    setSuccessMessage('');
  };

  return {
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
  };
};
