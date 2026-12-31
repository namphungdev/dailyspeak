import Cookies from 'js-cookie';
import { HttpResponse, http } from 'msw';

import { env } from '@/config/env';
import type { components } from '@/types/openapi.generated';

import { db, persistDb } from '../db';
import {
  AUTH_COOKIE,
  authenticate,
  buildSessionForUser,
  decode,
  deriveDisplayNameAndInitials,
  hash,
  networkDelay,
  requireAuth,
} from '../utils';

type RegisterBaseRequest = components['schemas']['RegisterBaseRequest'];
type LoginBaseRequest = components['schemas']['LoginBaseRequest'];
type RefreshTokenBaseRequest = components['schemas']['RefreshTokenBaseRequest'];
type AuthSessionResponse = components['schemas']['AuthSessionResponse'];
type AuthUserResponse = components['schemas']['AuthUserResponse'];
type EmptySuccessResponse = components['schemas']['EmptySuccessResponse'];
type BaseErrorResponse = components['schemas']['BaseErrorResponse'];

export const authHandlers = [
  http.post(`${env.API_URL}/auth/register`, async ({ request }) => {
    await networkDelay();
    try {
      const body = (await request.json()) as RegisterBaseRequest;
      const payload = body?.payload;

      if (
        !payload?.email ||
        !payload?.password ||
        payload.password.length < 8
      ) {
        const errorBody: BaseErrorResponse = {
          code: 400,
          data: null,
          error: 'Dữ liệu đăng ký không hợp lệ',
        };
        return HttpResponse.json(errorBody, { status: 400 });
      }

      if (payload.password !== payload.confirmPassword) {
        const errorBody: BaseErrorResponse = {
          code: 400,
          data: null,
          error: 'Mật khẩu xác nhận không khớp',
          details: [
            {
              field: 'confirmPassword',
              message: 'Mật khẩu xác nhận không khớp',
            },
          ],
        };
        return HttpResponse.json(errorBody, { status: 400 });
      }

      const existingUser = db.user.findFirst({
        where: {
          email: {
            equals: payload.email,
          },
        },
      });

      if (existingUser) {
        const errorBody: BaseErrorResponse = {
          code: 409,
          data: null,
          error: 'Email này đã được đăng ký',
        };
        return HttpResponse.json(errorBody, { status: 409 });
      }

      const { displayName, initials } = deriveDisplayNameAndInitials(
        payload.email,
      );

      db.user.create({
        email: payload.email,
        displayName,
        initials,
        avatarUrl: null,
        role: 'USER',
        preferredTargetLanguageCode: 'en',
        preferredNativeLanguageCode: 'vi',
        createdAtUtc: new Date().toISOString(),
        password: hash(payload.password),
      });

      await persistDb('user');

      const session = authenticate({
        email: payload.email,
        password: payload.password,
      });

      Cookies.set(AUTH_COOKIE, session.accessToken, { path: '/' });

      const responseBody: AuthSessionResponse = {
        code: 201,
        data: session,
        error: null,
      };

      return HttpResponse.json(responseBody, {
        status: 201,
        headers: {
          'Set-Cookie': `${AUTH_COOKIE}=${session.accessToken}; Path=/;`,
        },
      });
    } catch (error: any) {
      const errorBody: BaseErrorResponse = {
        code: 500,
        data: null,
        error: error?.message || 'Lỗi hệ thống',
      };
      return HttpResponse.json(errorBody, { status: 500 });
    }
  }),

  http.post(`${env.API_URL}/auth/login`, async ({ request }) => {
    await networkDelay();

    try {
      const body = (await request.json()) as LoginBaseRequest;
      const session = authenticate({
        email: body.payload.email,
        password: body.payload.password,
      });

      Cookies.set(AUTH_COOKIE, session.accessToken, { path: '/' });

      const responseBody: AuthSessionResponse = {
        code: 200,
        data: session,
        error: null,
      };

      return HttpResponse.json(responseBody, {
        status: 200,
        headers: {
          'Set-Cookie': `${AUTH_COOKIE}=${session.accessToken}; Path=/;`,
        },
      });
    } catch (error: any) {
      const errorBody: BaseErrorResponse = {
        code: 401,
        data: null,
        error: error?.message || 'Email hoặc mật khẩu không đúng',
      };
      return HttpResponse.json(errorBody, { status: 401 });
    }
  }),

  http.post(`${env.API_URL}/auth/refresh`, async ({ request }) => {
    await networkDelay();

    try {
      const body = (await request.json()) as RefreshTokenBaseRequest;
      const token = body?.payload?.refreshToken;
      if (!token) {
        return HttpResponse.json(
          { code: 401, data: null, error: 'Missing refresh token' },
          { status: 401 },
        );
      }

      const decoded = decode(token) as { id?: string; type?: string };
      if (!decoded?.id || decoded.type !== 'refresh') {
        return HttpResponse.json(
          { code: 401, data: null, error: 'Invalid refresh token' },
          { status: 401 },
        );
      }

      const user = db.user.findFirst({
        where: { id: { equals: decoded.id } },
      });
      if (!user) {
        return HttpResponse.json(
          { code: 401, data: null, error: 'Invalid refresh token' },
          { status: 401 },
        );
      }

      const session = buildSessionForUser(user);
      Cookies.set(AUTH_COOKIE, session.accessToken, { path: '/' });

      const responseBody: AuthSessionResponse = {
        code: 200,
        data: session,
        error: null,
      };
      return HttpResponse.json(responseBody, { status: 200 });
    } catch {
      return HttpResponse.json(
        { code: 401, data: null, error: 'Invalid refresh token' },
        { status: 401 },
      );
    }
  }),

  http.post(`${env.API_URL}/auth/logout`, async () => {
    await networkDelay();

    Cookies.remove(AUTH_COOKIE);

    const responseBody: EmptySuccessResponse = {
      code: 200,
      data: null,
      error: null,
    };

    return HttpResponse.json(responseBody, {
      status: 200,
      headers: {
        'Set-Cookie': `${AUTH_COOKIE}=; Path=/;`,
      },
    });
  }),

  http.get(`${env.API_URL}/auth/me`, async ({ cookies, request }) => {
    await networkDelay();

    const { user } = requireAuth(cookies, request);
    if (!user) {
      const errorBody: BaseErrorResponse = {
        code: 401,
        data: null,
        error: 'Unauthorized',
      };
      return HttpResponse.json(errorBody, { status: 401 });
    }

    const responseBody: AuthUserResponse = {
      code: 200,
      data: user,
      error: null,
    };
    return HttpResponse.json(responseBody, { status: 200 });
  }),
];
