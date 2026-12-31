import { ArrowLeft } from 'lucide-react';

import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { LoginForm } from '@/features/auth/components/login-form';
import { RegisterForm } from '@/features/auth/components/register-form';

export type AuthModalMode = 'login' | 'register';

export type AuthModalProps = {
  open: boolean;
  mode: AuthModalMode;
  onOpenChange: (open: boolean) => void;
  onModeChange: (mode: AuthModalMode) => void;
  onAuthSuccess: () => void;
};

export const AuthModal = ({
  open,
  mode,
  onOpenChange,
  onModeChange,
  onAuthSuccess,
}: AuthModalProps) => {
  const isRegister = mode === 'register';

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-[460px] rounded-xl border border-stone-border bg-surface-card p-8 shadow-sm">
        <DialogHeader className="space-y-2 text-left">
          <div className="flex items-center gap-2.5">
            {isRegister && (
              <button
                type="button"
                onClick={() => onModeChange('login')}
                aria-label="Quay lại đăng nhập"
                className="flex size-8 items-center justify-center rounded-full border border-stone-border bg-surface-low text-ink-primary hover:bg-surface-muted"
              >
                <ArrowLeft className="size-4" aria-hidden="true" />
              </button>
            )}
            <img
              src="/logo-light.svg"
              alt="DailySpeak"
              className="h-8 w-auto max-w-[140px] shrink-0 object-contain"
            />
          </div>

          <DialogTitle className="pt-1 font-display text-xl font-bold text-ink-primary">
            {isRegister ? 'Tạo tài khoản DailySpeak' : 'Đăng nhập DailySpeak'}
          </DialogTitle>
          <DialogDescription className="text-xs text-ink-secondary">
            {isRegister
              ? 'Lưu tiến độ học, mở khoá lộ trình và giữ chuỗi luyện nói mỗi ngày.'
              : 'Tiếp tục hành trình luyện nói tiếng Anh cùng gia sư AI Luka.'}
          </DialogDescription>
        </DialogHeader>

        {isRegister ? (
          <RegisterForm
            onSuccess={onAuthSuccess}
            onSwitchToLogin={() => onModeChange('login')}
          />
        ) : (
          <LoginForm
            onSuccess={onAuthSuccess}
            onSwitchToRegister={() => onModeChange('register')}
          />
        )}
      </DialogContent>
    </Dialog>
  );
};
