import Axios, {
  AxiosError,
  AxiosHeaders,
  InternalAxiosRequestConfig,
} from 'axios';

import { useNotifications } from '@/components/ui/notifications';
import { env } from '@/config/env';
import { paths } from '@/config/paths';
import type { components } from '@/types/openapi.generated';

const ACCESS_TOKEN_KEY = 'access_token';
const REFRESH_TOKEN_KEY = 'refresh_token';

type AuthSessionResponse = components['schemas']['AuthSessionResponse'];
type RefreshTokenBaseRequest = components['schemas']['RefreshTokenBaseRequest'];

type RetryableRequestConfig = InternalAxiosRequestConfig & {
  _retry?: boolean;
};

export function getStoredAccessToken(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }
  return window.localStorage.getItem(ACCESS_TOKEN_KEY);
}

export function getStoredRefreshToken(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }
  return window.localStorage.getItem(REFRESH_TOKEN_KEY);
}

export function setStoredTokens(
  accessToken: string,
  refreshToken: string,
): void {
  if (typeof window === 'undefined') {
    return;
  }
  window.localStorage.setItem(ACCESS_TOKEN_KEY, accessToken);
  window.localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
}

export function clearStoredTokens(): void {
  if (typeof window === 'undefined') {
    return;
  }
  window.localStorage.removeItem(ACCESS_TOKEN_KEY);
  window.localStorage.removeItem(REFRESH_TOKEN_KEY);
}

let refreshPromise: Promise<string | null> | null = null;
let sessionExpiredHandler: (() => void) | null = null;

export function registerSessionExpiredHandler(handler: () => void): () => void {
  sessionExpiredHandler = handler;
  return () => {
    if (sessionExpiredHandler === handler) {
      sessionExpiredHandler = null;
    }
  };
}

async function refreshAccessToken(): Promise<string | null> {
  if (refreshPromise) {
    return refreshPromise;
  }

  const refreshToken = getStoredRefreshToken();
  if (!refreshToken) {
    return null;
  }

  refreshPromise = (async () => {
    try {
      const requestBody: RefreshTokenBaseRequest = {
        payload: { refreshToken },
      };
      const response = await Axios.post<AuthSessionResponse>(
        `${env.API_URL}/auth/refresh`,
        requestBody,
        {
          headers: {
            Accept: 'application/json',
            'Content-Type': 'application/json',
          },
        },
      );
      const session = response.data?.data;
      if (session?.accessToken && session?.refreshToken) {
        setStoredTokens(session.accessToken, session.refreshToken);
        return session.accessToken;
      }
      return null;
    } catch {
      return null;
    } finally {
      refreshPromise = null;
    }
  })();

  return refreshPromise;
}

function isAuthCredentialEndpoint(url?: string): boolean {
  if (!url) {
    return false;
  }
  return (
    url.includes('/auth/login') ||
    url.includes('/auth/register') ||
    url.includes('/auth/refresh')
  );
}

function authRequestInterceptor(config: InternalAxiosRequestConfig) {
  if (config.headers) {
    config.headers.Accept = 'application/json';
    const token = getStoredAccessToken();
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
  }

  return config;
}

export const api = Axios.create({
  baseURL: env.API_URL,
});

api.interceptors.request.use(authRequestInterceptor);
api.interceptors.response.use(
  (response) => {
    const payload = response.data;
    if (
      payload &&
      typeof payload === 'object' &&
      'code' in payload &&
      'data' in payload
    ) {
      return payload.data;
    }

    return payload;
  },
  async (error: AxiosError<{ error?: string; message?: string }>) => {
    const originalConfig = error.config as RetryableRequestConfig | undefined;
    const status = error.response?.status;

    if (
      status === 401 &&
      originalConfig &&
      !originalConfig._retry &&
      !isAuthCredentialEndpoint(originalConfig.url)
    ) {
      originalConfig._retry = true;
      const newAccessToken = await refreshAccessToken();

      if (newAccessToken) {
        const headers = AxiosHeaders.from(originalConfig.headers);
        headers.set('Authorization', `Bearer ${newAccessToken}`);
        originalConfig.headers = headers;
        return api(originalConfig);
      }

      clearStoredTokens();
      sessionExpiredHandler?.();

      if (
        typeof window !== 'undefined' &&
        window.location.pathname.startsWith(paths.speaking.root.path)
      ) {
        return Promise.reject(error);
      }
    }

    const isSpeakingGuest =
      status === 401 &&
      typeof window !== 'undefined' &&
      window.location.pathname.startsWith(paths.speaking.root.path);

    if (!isSpeakingGuest && !isAuthCredentialEndpoint(originalConfig?.url)) {
      const message =
        error.response?.data?.error ||
        error.response?.data?.message ||
        error.message;
      useNotifications.getState().addNotification({
        type: 'error',
        title: 'Error',
        message,
      });
    }

    if (
      status === 401 &&
      !isSpeakingGuest &&
      typeof window !== 'undefined' &&
      window.location.pathname !== paths.auth.login.path &&
      !isAuthCredentialEndpoint(originalConfig?.url)
    ) {
      const searchParams = new URLSearchParams(window.location.search);
      const redirectTo =
        searchParams.get('redirectTo') || window.location.pathname;
      window.location.href = paths.auth.login.getHref(redirectTo);
    }

    return Promise.reject(error);
  },
);
