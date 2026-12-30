import { AxiosError } from 'axios';
import { Eye, EyeOff, Lock, Mail } from 'lucide-react';
import { useState } from 'react';
import { Link, useSearchParams } from 'react-router';

import { Button } from '@/components/ui/button';
import { Form, Input } from '@/components/ui/form';
import { paths } from '@/config/paths';
import { loginInputSchema, useLogin } from '@/lib/auth';

type LoginFormProps = {
  onSuccess: () => void;
  onSwitchToRegister?: () => void;
};

function extractServerErrorMessage(error: unknown): string | null {
  if (!error) return null;
  if (error instanceof AxiosError) {
    return (
      error.response?.data?.error ||
      error.response?.data?.message ||
      'Đăng nhập thất bại. Vui lòng thử lại.'
    );
  }
  if (error instanceof Error) {
    return error.message;
  }
  return 'Đăng nhập thất bại. Vui lòng thử lại.';
}

export const LoginForm = ({
  onSuccess,
  onSwitchToRegister,
}: LoginFormProps) => {
  const [showPassword, setShowPassword] = useState(false);
  const login = useLogin({
    onSuccess,
  });
  const [searchParams] = useSearchParams();
  const redirectTo = searchParams.get('redirectTo');
  const serverError = login.isError
    ? extractServerErrorMessage(login.error)
    : null;

  return (
    <div className="space-y-4">
      {serverError && (
        <div
          role="alert"
          className="rounded-lg border border-error-red/30 bg-error-tint/70 px-3.5 py-2.5 text-xs font-medium text-error-ink"
        >
          {serverError}
        </div>
      )}

      <Form
        onSubmit={(values) => {
          login.mutate(values);
        }}
        schema={loginInputSchema}
      >
        {({ register, formState }) => (
          <>
            <div className="relative">
              <Mail
                className="pointer-events-none absolute left-4 top-[34px] size-4 text-ink-secondary"
                aria-hidden="true"
              />
              <Input
                type="email"
                label="Email"
                placeholder="ban@example.com"
                error={formState.errors['email']}
                registration={register('email')}
                className="h-11 rounded-full border-stone-border bg-surface-card pl-10 pr-4"
              />
            </div>

            <div className="relative">
              <Lock
                className="pointer-events-none absolute left-4 top-[34px] size-4 text-ink-secondary"
                aria-hidden="true"
              />
              <Input
                type={showPassword ? 'text' : 'password'}
                label="Mật khẩu"
                placeholder="Nhập mật khẩu"
                error={formState.errors['password']}
                registration={register('password')}
                className="h-11 rounded-full border-stone-border bg-surface-card px-10"
              />
              <button
                type="button"
                onClick={() => setShowPassword((prev) => !prev)}
                aria-label={showPassword ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                className="absolute right-3.5 top-[32px] rounded-full p-1 text-ink-secondary hover:text-ink-primary"
              >
                {showPassword ? (
                  <EyeOff className="size-4" aria-hidden="true" />
                ) : (
                  <Eye className="size-4" aria-hidden="true" />
                )}
              </button>
            </div>

            <div className="flex justify-end">
              <button
                type="button"
                disabled
                aria-disabled="true"
                className="cursor-not-allowed text-xs font-medium text-ink-muted opacity-65"
              >
                Quên mật khẩu?
              </button>
            </div>

            <Button
              isLoading={login.isPending}
              disabled={login.isPending}
              type="submit"
              className="h-11 w-full rounded-full bg-teal-brand text-white shadow-sm hover:bg-teal-brand/90"
            >
              Đăng nhập
            </Button>
          </>
        )}
      </Form>

      <div className="relative flex items-center py-1">
        <div className="grow border-t border-stone-border" />
        <span className="mx-3 shrink text-xs text-ink-muted">hoặc</span>
        <div className="grow border-t border-stone-border" />
      </div>

      <button
        type="button"
        disabled
        aria-disabled="true"
        className="flex h-11 w-full cursor-not-allowed items-center justify-center gap-2 rounded-full border border-stone-border bg-surface-low px-4 text-xs font-semibold text-ink-muted opacity-70"
      >
        <span>Tiếp tục với Google</span>
      </button>

      <div className="pt-1 text-center text-xs text-ink-secondary">
        <span>Chưa có tài khoản? </span>
        {onSwitchToRegister ? (
          <button
            type="button"
            onClick={onSwitchToRegister}
            className="font-semibold text-teal-brand hover:underline"
          >
            Đăng ký
          </button>
        ) : (
          <Link
            to={paths.auth.register.getHref(redirectTo)}
            className="font-semibold text-teal-brand hover:underline"
          >
            Đăng ký
          </Link>
        )}
      </div>
    </div>
  );
};
