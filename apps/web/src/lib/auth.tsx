import { configureAuth } from 'react-query-auth';
import { Navigate, useLocation } from 'react-router';
import { z } from 'zod';

import { paths } from '@/config/paths';
import type { AuthResponse, User } from '@/types/api';
import type { components } from '@/types/openapi.generated';

import {
  api,
  clearStoredTokens,
  getStoredAccessToken,
  getStoredRefreshToken,
  setStoredTokens,
} from './api-client';

type LoginBaseRequest = components['schemas']['LoginBaseRequest'];
type RegisterBaseRequest = components['schemas']['RegisterBaseRequest'];
type LogoutBaseRequest = components['schemas']['LogoutBaseRequest'];

// api call definitions for auth (types, schemas, requests):
// these are not part of features as this is a module shared across features

const getUser = async (): Promise<User | null> => {
  if (typeof window !== 'undefined' && !getStoredAccessToken()) {
    return null;
  }

  try {
    return await api.get<unknown, User>('/auth/me');
  } catch {
    return null;
  }
};

const logout = async (): Promise<void> => {
  const refreshToken = getStoredRefreshToken();
  try {
    const requestBody: LogoutBaseRequest = {
      payload: {
        refreshToken: refreshToken ?? null,
      },
    };
    await api.post('/auth/logout', requestBody);
  } catch {
    // Always clear local session even if server revocation fails
  } finally {
    clearStoredTokens();
  }
};

export const loginInputSchema = z.object({
  email: z.string().min(1, 'Vui lòng nhập email').email('Email không hợp lệ'),
  password: z.string().min(1, 'Vui lòng nhập mật khẩu'),
});

export type LoginInput = z.infer<typeof loginInputSchema>;

const loginWithCredentials = async (
  data: LoginInput,
): Promise<AuthResponse> => {
  const requestBody: LoginBaseRequest = {
    payload: {
      email: data.email,
      password: data.password,
    },
  };
  const session = await api.post<unknown, AuthResponse>(
    '/auth/login',
    requestBody,
  );
  setStoredTokens(session.accessToken, session.refreshToken);
  return session;
};

export const registerInputSchema = z
  .object({
    email: z.string().min(1, 'Vui lòng nhập email').email('Email không hợp lệ'),
    password: z.string().min(8, 'Mật khẩu tối thiểu 8 ký tự'),
    confirmPassword: z.string().min(1, 'Vui lòng xác nhận mật khẩu'),
  })
  .refine((values) => Object.is(values.password, values.confirmPassword), {
    message: 'Mật khẩu xác nhận không khớp',
    path: ['confirmPassword'],
  });

export type RegisterInput = z.infer<typeof registerInputSchema>;

const registerWithCredentials = async (
  data: RegisterInput,
): Promise<AuthResponse> => {
  const requestBody: RegisterBaseRequest = {
    payload: {
      email: data.email,
      password: data.password,
      confirmPassword: data.confirmPassword,
    },
  };
  const session = await api.post<unknown, AuthResponse>(
    '/auth/register',
    requestBody,
  );
  setStoredTokens(session.accessToken, session.refreshToken);
  return session;
};

const authConfig = {
  userFn: getUser,
  loginFn: async (data: LoginInput) => {
    const response = await loginWithCredentials(data);
    return response.user;
  },
  registerFn: async (data: RegisterInput) => {
    const response = await registerWithCredentials(data);
    return response.user;
  },
  logoutFn: logout,
};

export const { useUser, useLogin, useLogout, useRegister, AuthLoader } =
  configureAuth(authConfig);

export const ProtectedRoute = ({ children }: { children: React.ReactNode }) => {
  const user = useUser();
  const location = useLocation();

  if (!user.data) {
    return (
      <Navigate to={paths.auth.login.getHref(location.pathname)} replace />
    );
  }

  return children;
};
