import { AxiosError } from 'axios';
import { Eye, EyeOff, Lock, Mail } from 'lucide-react';
import { useState } from 'react';
import { Link, useSearchParams } from 'react-router';

import { Button } from '@/components/ui/button';
import { Form, Input } from '@/components/ui/form';
import { paths } from '@/config/paths';
import { registerInputSchema, useRegister } from '@/lib/auth';

type RegisterFormProps = {
  onSuccess: () => void;
  onSwitchToLogin?: () => void;
};

function extractServerErrorMessage(error: unknown): string | null {
  if (!error) return null;
  if (error instanceof AxiosError) {
    return (
      error.response?.data?.error ||
      error.response?.data?.message ||
      'Đăng ký thất bại. Vui lòng thử lại.'
    );
  }
  if (error instanceof Error) {
    return error.message;
  }
  return 'Đăng ký thất bại. Vui lòng thử lại.';
}

export const RegisterForm = ({
  onSuccess,
  onSwitchToLogin,
}: RegisterFormProps) => {
  const [showPassword, setShowPassword] = useState(false);
  const registering = useRegister({ onSuccess });
  const [searchParams] = useSearchParams();
  const redirectTo = searchParams.get('redirectTo');
  const serverError = registering.isError
    ? extractServerErrorMessage(registering.error)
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
          registering.mutate(values);
        }}
        schema={registerInputSchema}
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

            <div className="space-y-1">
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
              <p className="pl-1 text-xs text-ink-secondary">
                Sử dụng ít nhất 8 ký tự
              </p>
            </div>

            <div className="relative">
              <Lock
                className="pointer-events-none absolute left-4 top-[34px] size-4 text-ink-secondary"
                aria-hidden="true"
              />
              <Input
                type={showPassword ? 'text' : 'password'}
                label="Xác nhận mật khẩu"
                placeholder="Nhập lại mật khẩu"
                error={formState.errors['confirmPassword']}
                registration={register('confirmPassword')}
                className="h-11 rounded-full border-stone-border bg-surface-card px-10"
              />
            </div>

            <Button
              isLoading={registering.isPending}
              disabled={registering.isPending}
              type="submit"
              className="h-11 w-full rounded-full bg-teal-brand text-white shadow-sm hover:bg-teal-brand/90"
            >
              Tạo tài khoản
            </Button>
          </>
        )}
      </Form>

      <div className="pt-1 text-center text-xs text-ink-secondary">
        <span>Đã có tài khoản? </span>
        {onSwitchToLogin ? (
          <button
            type="button"
            onClick={onSwitchToLogin}
            className="font-semibold text-teal-brand hover:underline"
          >
            Đăng nhập
          </button>
        ) : (
          <Link
            to={paths.auth.login.getHref(redirectTo)}
            className="font-semibold text-teal-brand hover:underline"
          >
            Đăng nhập
          </Link>
        )}
      </div>
    </div>
  );
};
