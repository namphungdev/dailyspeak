import Cookies from 'js-cookie';
import { delay } from 'msw';

import type { components } from '@/types/openapi.generated';

import { db } from './db';

type AuthUser = components['schemas']['AuthUser'];
type AuthSessionData = components['schemas']['AuthSessionData'];

export const encode = (obj: unknown) => {
  const btoaFn =
    typeof window === 'undefined'
      ? (str: string) => Buffer.from(str, 'binary').toString('base64')
      : window.btoa;
  return btoaFn(JSON.stringify(obj));
};

export const decode = (str: string) => {
  const atobFn =
    typeof window === 'undefined'
      ? (s: string) => Buffer.from(s, 'base64').toString('binary')
      : window.atob;
  return JSON.parse(atobFn(str));
};

export const hash = (str: string) => {
  let hashValue = 5381;
  let i = str.length;

  while (i) {
    hashValue = (hashValue * 33) ^ str.charCodeAt(--i);
  }
  return String(hashValue >>> 0);
};

export const networkDelay = () => {
  const delayTime = import.meta.env.TEST
    ? 20
    : Math.floor(Math.random() * 400) + 150;
  return delay(delayTime);
};

export function deriveDisplayNameAndInitials(email: string): {
  displayName: string;
  initials: string;
} {
  const localPart = email.split('@')[0] || 'learner';
  const cleaned = localPart.replace(/[^a-zA-Z0-9._-]/g, '') || 'learner';
  const initials = cleaned.slice(0, 2).toUpperCase().padEnd(2, 'U');
  return { displayName: cleaned, initials };
}

export const sanitizeUser = (user: Record<string, any>): AuthUser => ({
  id: user.id,
  email: user.email,
  displayName: user.displayName,
  initials: user.initials,
  avatarUrl: user.avatarUrl ?? null,
  role: user.role === 'ADMIN' ? 'ADMIN' : 'USER',
  preferredTargetLanguageCode: user.preferredTargetLanguageCode || 'en',
  preferredNativeLanguageCode: user.preferredNativeLanguageCode || 'vi',
  createdAtUtc: user.createdAtUtc || new Date().toISOString(),
});

export function buildSessionForUser(
  user: Record<string, any>,
): AuthSessionData {
  const sanitized = sanitizeUser(user);
  const accessToken = encode({ id: sanitized.id, type: 'access' });
  const refreshToken = encode({ id: sanitized.id, type: 'refresh' });
  const expiresAtUtc = new Date(Date.now() + 60 * 60 * 1000).toISOString();

  return {
    accessToken,
    refreshToken,
    expiresAtUtc,
    user: sanitized,
  };
}

export function authenticate({
  email,
  password,
}: {
  email: string;
  password: string;
}): AuthSessionData {
  const user = db.user.findFirst({
    where: {
      email: {
        equals: email,
      },
    },
  });

  if (user?.password === hash(password)) {
    return buildSessionForUser(user);
  }

  throw new Error('Email hoặc mật khẩu không đúng');
}

export const AUTH_COOKIE = 'dailyspeak_access_token';

export function requireAuth(
  cookies: Record<string, string>,
  request?: Request,
): { error?: string; user: AuthUser | null } {
  try {
    const authHeader = request?.headers.get('authorization');
    const bearerToken = authHeader?.startsWith('Bearer ')
      ? authHeader.slice('Bearer '.length).trim()
      : null;

    const encodedToken =
      bearerToken || cookies[AUTH_COOKIE] || Cookies.get(AUTH_COOKIE);

    if (!encodedToken) {
      return { error: 'Unauthorized', user: null };
    }

    const decodedToken = decode(encodedToken) as { id?: string };
    if (!decodedToken?.id) {
      return { error: 'Unauthorized', user: null };
    }

    const user = db.user.findFirst({
      where: {
        id: {
          equals: decodedToken.id,
        },
      },
    });

    if (!user) {
      return { error: 'Unauthorized', user: null };
    }

    return { user: sanitizeUser(user) };
  } catch {
    return { error: 'Unauthorized', user: null };
  }
}

export function requireAdmin(user: AuthUser) {
  if (user.role !== 'ADMIN') {
    throw new Error('Unauthorized');
  }
}
