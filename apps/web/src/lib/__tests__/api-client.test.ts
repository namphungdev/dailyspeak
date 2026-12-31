import { HttpResponse, http } from 'msw';

import { useNotifications } from '@/components/ui/notifications';
import { env } from '@/config/env';
import { server } from '@/testing/mocks/server';

import {
  api,
  clearStoredTokens,
  getStoredAccessToken,
  getStoredRefreshToken,
  registerSessionExpiredHandler,
  setStoredTokens,
} from '../api-client';

describe('api-client silent refresh and guest fallback', () => {
  const originalLocation = window.location;

  beforeEach(() => {
    clearStoredTokens();
    useNotifications.setState({ notifications: [] });
  });

  afterEach(() => {
    Object.defineProperty(window, 'location', {
      configurable: true,
      value: originalLocation,
    });
    clearStoredTokens();
  });

  it('refreshes expired token once on 401 and replays original request', async () => {
    setStoredTokens('expired-access', 'valid-refresh');
    let protectedCallCount = 0;
    let refreshCallCount = 0;

    server.use(
      http.get(`${env.API_URL}/speaking/me/streak`, ({ request }) => {
        protectedCallCount += 1;
        const auth = request.headers.get('authorization');
        if (auth === 'Bearer expired-access') {
          return HttpResponse.json(
            { code: 401, data: null, error: 'Token expired' },
            { status: 401 },
          );
        }
        return HttpResponse.json({
          code: 200,
          data: {
            streakDays: 3,
            status: 'PendingToday',
            completedToday: false,
            resolvedTimezone: 'UTC',
            lastCompletedAtUtc: null,
          },
        });
      }),
      http.post(`${env.API_URL}/auth/refresh`, async () => {
        refreshCallCount += 1;
        return HttpResponse.json({
          code: 200,
          data: {
            accessToken: 'fresh-access',
            refreshToken: 'fresh-refresh',
            expiresAtUtc: new Date().toISOString(),
            user: {
              id: 'user-1',
              email: 'learner@example.com',
              displayName: 'learner',
              initials: 'LE',
              avatarUrl: null,
              role: 'USER',
              preferredTargetLanguageCode: 'en',
              preferredNativeLanguageCode: 'vi',
              createdAtUtc: new Date().toISOString(),
            },
          },
        });
      }),
    );

    const result = await api.get('/speaking/me/streak');

    expect(protectedCallCount).toBe(2);
    expect(refreshCallCount).toBe(1);
    expect(getStoredAccessToken()).toBe('fresh-access');
    expect(getStoredRefreshToken()).toBe('fresh-refresh');
    expect(result).toMatchObject({ streakDays: 3 });
  });

  it('deduplicates concurrent 401 requests behind a single refresh call', async () => {
    setStoredTokens('expired-access', 'valid-refresh');
    let refreshCallCount = 0;

    server.use(
      http.get(`${env.API_URL}/speaking/me/topics`, ({ request }) => {
        if (request.headers.get('authorization') === 'Bearer expired-access') {
          return HttpResponse.json(
            { code: 401, data: null, error: 'Unauthorized' },
            { status: 401 },
          );
        }
        return HttpResponse.json({ code: 200, data: [] });
      }),
      http.get(`${env.API_URL}/speaking/me/streak`, ({ request }) => {
        if (request.headers.get('authorization') === 'Bearer expired-access') {
          return HttpResponse.json(
            { code: 401, data: null, error: 'Unauthorized' },
            { status: 401 },
          );
        }
        return HttpResponse.json({ code: 200, data: { streakDays: 0 } });
      }),
      http.post(`${env.API_URL}/auth/refresh`, async () => {
        refreshCallCount += 1;
        await new Promise((resolve) => setTimeout(resolve, 20));
        return HttpResponse.json({
          code: 200,
          data: {
            accessToken: 'fresh-access',
            refreshToken: 'fresh-refresh',
            expiresAtUtc: new Date().toISOString(),
            user: {
              id: 'user-1',
              email: 'learner@example.com',
              displayName: 'learner',
              initials: 'LE',
              avatarUrl: null,
              role: 'USER',
              preferredTargetLanguageCode: 'en',
              preferredNativeLanguageCode: 'vi',
              createdAtUtc: new Date().toISOString(),
            },
          },
        });
      }),
    );

    const [topics, streak] = await Promise.all([
      api.get('/speaking/me/topics'),
      api.get('/speaking/me/streak'),
    ]);

    expect(refreshCallCount).toBe(1);
    expect(topics).toEqual([]);
    expect(streak).toEqual({ streakDays: 0 });
  });

  it('clears tokens silently with zero toast or redirect on /speaking and invokes sessionExpiredHandler when refresh fails', async () => {
    setStoredTokens('expired-access', 'bad-refresh');
    const onSessionExpired = vi.fn();
    const unregister = registerSessionExpiredHandler(onSessionExpired);
    Object.defineProperty(window, 'location', {
      configurable: true,
      value: {
        ...originalLocation,
        pathname: '/speaking',
        search: '',
        href: 'http://localhost/speaking',
      },
    });

    server.use(
      http.get(`${env.API_URL}/speaking/me/streak`, () =>
        HttpResponse.json(
          { code: 401, data: null, error: 'Unauthorized' },
          { status: 401 },
        ),
      ),
      http.post(`${env.API_URL}/auth/refresh`, () =>
        HttpResponse.json(
          { code: 401, data: null, error: 'Invalid refresh token' },
          { status: 401 },
        ),
      ),
    );

    await expect(api.get('/speaking/me/streak')).rejects.toThrow();

    expect(getStoredAccessToken()).toBeNull();
    expect(getStoredRefreshToken()).toBeNull();
    expect(onSessionExpired).toHaveBeenCalledTimes(1);
    expect(useNotifications.getState().notifications).toHaveLength(0);
    expect(window.location.href).toBe('http://localhost/speaking');

    unregister();
  });

  it('clears tokens, notifies, and redirects to /auth/login on /app when refresh fails', async () => {
    setStoredTokens('expired-access', 'bad-refresh');
    Object.defineProperty(window, 'location', {
      configurable: true,
      value: {
        ...originalLocation,
        pathname: '/app',
        search: '',
        href: 'http://localhost/app',
      },
    });

    server.use(
      http.get(`${env.API_URL}/auth/me`, () =>
        HttpResponse.json(
          { code: 401, data: null, error: 'Unauthorized' },
          { status: 401 },
        ),
      ),
      http.post(`${env.API_URL}/auth/refresh`, () =>
        HttpResponse.json(
          { code: 401, data: null, error: 'Invalid refresh token' },
          { status: 401 },
        ),
      ),
    );

    await expect(api.get('/auth/me')).rejects.toThrow();

    expect(getStoredAccessToken()).toBeNull();
    expect(getStoredRefreshToken()).toBeNull();
    expect(useNotifications.getState().notifications).toHaveLength(1);
    expect(window.location.href).toBe('/auth/login?redirectTo=%2Fapp');
  });
});
