import { useQueryClient } from '@tanstack/react-query';
import {
  BookOpen,
  Bot,
  ChevronLeft,
  Crown,
  Headphones,
  Layers,
  LogIn,
  LogOut,
  Menu,
  Mic,
  PenLine,
  Search,
  Sprout,
  Star,
  User,
  X,
} from 'lucide-react';
import { useState } from 'react';
import { Link } from 'react-router';

import { paths } from '@/config/paths';
import { useLearnerStreak } from '@/features/speaking-hub/api/get-learner-streak';
import { speakingHubKeys } from '@/features/speaking-hub/api/get-public-topics';
import { StreakPill } from '@/features/speaking-hub/components/streak-pill';
import { useLogout, useUser } from '@/lib/auth';
import { getBrowserTimeZone } from '@/utils/timezone';

import { AuthModal, type AuthModalMode } from './auth-modal';

const DISABLED_SKILL_TAIL = [
  { label: 'Đọc hiểu', icon: BookOpen, badge: null },
  { label: 'Luyện viết', icon: PenLine, badge: 'Mới' },
] as const;

const DISABLED_PRACTICE_NAV = [
  { label: 'Nói chuyện Luka AI', icon: Bot },
] as const;

const DISABLED_MEMORY_NAV = [
  { label: 'Ôn tập', icon: Layers },
  { label: 'Vườn từ', icon: Sprout },
] as const;

const DISABLED_ACCOUNT_NAV = [
  { label: 'Hồ sơ', icon: User },
  { label: 'Cộng đồng sáng tạo', icon: Star },
] as const;

export type SpeakingShellContext = {
  isAuthenticated: boolean;
  openAuthModal: (mode?: AuthModalMode) => void;
};

export type SpeakingShellProps = {
  children: (ctx: SpeakingShellContext) => React.ReactNode;
};

export const SpeakingShell = ({ children }: SpeakingShellProps) => {
  const queryClient = useQueryClient();
  const userQuery = useUser();
  const logout = useLogout({
    onSuccess: () => {
      queryClient.removeQueries({ queryKey: speakingHubKeys.learnerScope() });
    },
  });

  const [authModalOpen, setAuthModalOpen] = useState(false);
  const [authModalMode, setAuthModalMode] = useState<AuthModalMode>('login');
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const isAuthenticated = Boolean(userQuery.data);
  const timezone = getBrowserTimeZone();

  const streakQuery = useLearnerStreak({
    timezone,
    enabled: isAuthenticated,
  });

  const openAuthModal = (mode: AuthModalMode = 'login') => {
    setAuthModalMode(mode);
    setAuthModalOpen(true);
  };

  const handleAuthSuccess = () => {
    setAuthModalOpen(false);
    queryClient.invalidateQueries({ queryKey: speakingHubKeys.learnerScope() });
  };

  const navContent = (
    <div className="flex h-full min-h-0 flex-col">
      <div className="flex shrink-0 items-center justify-between px-2 pb-4">
        <Link
          to={paths.speaking.root.getHref()}
          className="flex items-center"
          onClick={() => setMobileMenuOpen(false)}
        >
          <img
            src="/logo-light.svg"
            alt="DailySpeak"
            className="h-8 w-auto max-w-[140px] shrink-0 object-contain"
          />
        </Link>
        <button
          type="button"
          disabled
          aria-disabled="true"
          aria-label="Thu gọn thanh bên"
          className="inline-flex size-7 cursor-not-allowed items-center justify-center rounded-full text-ink-secondary opacity-60"
        >
          <ChevronLeft className="size-4" aria-hidden="true" />
        </button>
      </div>

      <nav
        aria-label="Điều hướng chính"
        className="flex min-h-0 flex-1 flex-col gap-5 overflow-y-auto pr-1"
      >
        <div className="flex flex-col gap-1">
          <span className="px-2.5 pb-1 text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
            Kỹ năng
          </span>
          <button
            type="button"
            disabled
            aria-disabled="true"
            className="flex w-full cursor-not-allowed items-center gap-2.5 rounded-full px-3 py-2 text-left text-xs font-medium text-ink-muted opacity-65"
          >
            <Headphones className="size-4 shrink-0" aria-hidden="true" />
            <span>Luyện nghe</span>
          </button>
          <Link
            to={paths.speaking.root.getHref()}
            aria-current="page"
            onClick={() => setMobileMenuOpen(false)}
            className="flex items-center gap-2.5 rounded-full border border-teal-brand/30 bg-teal-tint/35 px-3 py-2 text-xs font-semibold text-teal-ink"
          >
            <Mic className="size-4 shrink-0 text-teal-brand" />
            <span>Luyện nói</span>
          </Link>
          {DISABLED_SKILL_TAIL.map(({ label, icon: Icon, badge }) => (
            <button
              key={label}
              type="button"
              disabled
              aria-disabled="true"
              className="flex w-full cursor-not-allowed items-center justify-between gap-2 rounded-full px-3 py-2 text-left text-xs font-medium text-ink-muted opacity-65"
            >
              <span className="flex items-center gap-2.5">
                <Icon className="size-4 shrink-0" aria-hidden="true" />
                <span>{label}</span>
              </span>
              {badge && (
                <span className="inline-flex shrink-0 items-center justify-center rounded-full bg-teal-tint px-2 py-0.5 text-[11px] font-semibold text-teal-ink">
                  {badge}
                </span>
              )}
            </button>
          ))}
        </div>

        <div className="flex flex-col gap-1">
          <span className="px-2.5 pb-1 text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
            Thực hành
          </span>
          {DISABLED_PRACTICE_NAV.map(({ label, icon: Icon }) => (
            <button
              key={label}
              type="button"
              disabled
              aria-disabled="true"
              className="flex w-full cursor-not-allowed items-center gap-2.5 rounded-full px-3 py-2 text-left text-xs font-medium text-ink-muted opacity-65"
            >
              <Icon className="size-4 shrink-0" aria-hidden="true" />
              <span>{label}</span>
            </button>
          ))}
        </div>

        <div className="flex flex-col gap-1">
          <span className="px-2.5 pb-1 text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
            Kho ký ức
          </span>
          {DISABLED_MEMORY_NAV.map(({ label, icon: Icon }) => (
            <button
              key={label}
              type="button"
              disabled
              aria-disabled="true"
              className="flex w-full cursor-not-allowed items-center gap-2.5 rounded-full px-3 py-2 text-left text-xs font-medium text-ink-muted opacity-65"
            >
              <Icon className="size-4 shrink-0" aria-hidden="true" />
              <span>{label}</span>
            </button>
          ))}
        </div>

        <div className="flex flex-col gap-1">
          <span className="px-2.5 pb-1 text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
            Của bạn
          </span>
          {DISABLED_ACCOUNT_NAV.map(({ label, icon: Icon }) => (
            <button
              key={label}
              type="button"
              disabled
              aria-disabled="true"
              className="flex w-full cursor-not-allowed items-center gap-2.5 rounded-full px-3 py-2 text-left text-xs font-medium text-ink-muted opacity-65"
            >
              <Icon className="size-4 shrink-0" aria-hidden="true" />
              <span>{label}</span>
            </button>
          ))}
        </div>
      </nav>

      <div className="mt-3 flex shrink-0 flex-col gap-3 border-t border-stone-border pt-4">
        {isAuthenticated && userQuery.data ? (
          <>
            <button
              type="button"
              disabled
              aria-disabled="true"
              className="inline-flex w-full cursor-not-allowed items-center justify-center gap-2 rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white opacity-90"
            >
              <Crown className="size-4 shrink-0" aria-hidden="true" />
              <span>Nâng cấp</span>
            </button>
            <div className="flex items-center justify-between gap-2 px-1.5">
              <div className="flex min-w-0 items-center gap-2.5">
                <span className="flex size-8 shrink-0 items-center justify-center rounded-full bg-teal-tint text-xs font-semibold text-teal-ink">
                  {userQuery.data.initials}
                </span>
                <div className="flex min-w-0 flex-col">
                  <span className="truncate text-xs font-semibold text-ink-primary">
                    {userQuery.data.displayName}
                  </span>
                  <span className="font-mono text-[11px] tabular-nums text-ink-secondary">
                    Chuỗi {streakQuery.data?.streakDays ?? 0} ngày
                  </span>
                </div>
              </div>
              <button
                type="button"
                onClick={() => logout.mutate(undefined)}
                aria-label="Đăng xuất"
                className="rounded-full p-1.5 text-ink-secondary hover:bg-surface-low hover:text-ink-primary"
              >
                <LogOut className="size-3.5" aria-hidden="true" />
              </button>
            </div>
          </>
        ) : (
          <button
            type="button"
            onClick={() => {
              setMobileMenuOpen(false);
              openAuthModal('login');
            }}
            className="inline-flex w-full items-center justify-center gap-2 rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
          >
            <LogIn className="size-4 shrink-0" aria-hidden="true" />
            <span>Đăng nhập</span>
          </button>
        )}

        <p className="px-1.5 text-[11px] text-ink-muted">
          Chính sách bảo mật · Điều khoản
        </p>
      </div>
    </div>
  );

  return (
    <div className="flex min-h-screen bg-warm-paper text-ink-primary">
      <aside className="sticky top-0 hidden h-screen w-56 shrink-0 overflow-hidden border-r border-stone-border bg-surface-card px-3 py-4 lg:flex lg:flex-col">
        {navContent}
      </aside>

      {mobileMenuOpen && (
        <div className="fixed inset-0 z-40 flex lg:hidden">
          <button
            type="button"
            aria-label="Đóng menu"
            onClick={() => setMobileMenuOpen(false)}
            className="fixed inset-0 bg-black/40"
          />
          <aside className="relative z-50 flex h-full w-64 flex-col overflow-hidden border-r border-stone-border bg-surface-card px-3 py-4">
            <button
              type="button"
              aria-label="Đóng điều hướng"
              onClick={() => setMobileMenuOpen(false)}
              className="mb-2 shrink-0 self-end rounded-full p-1.5 text-ink-secondary hover:bg-surface-low"
            >
              <X className="size-4" aria-hidden="true" />
            </button>
            <div className="min-h-0 flex-1">{navContent}</div>
          </aside>
        </div>
      )}

      <div className="flex min-w-0 flex-1 flex-col">
        <header className="sticky top-0 z-30 flex h-14 items-center justify-between gap-4 border-b border-stone-border bg-surface-card/95 px-4 backdrop-blur sm:px-6">
          <div className="flex min-w-0 flex-1 items-center gap-3">
            <button
              type="button"
              onClick={() => setMobileMenuOpen(true)}
              aria-label="Mở menu điều hướng"
              className="rounded-full border border-stone-border p-2 text-ink-primary lg:hidden"
            >
              <Menu className="size-4" aria-hidden="true" />
            </button>

            <div className="hidden w-full max-w-sm items-center gap-2 rounded-full border border-stone-border bg-surface-low px-3.5 py-1.5 text-xs text-ink-muted opacity-75 sm:flex">
              <Search className="size-4 shrink-0" aria-hidden="true" />
              <input
                type="search"
                disabled
                aria-disabled="true"
                placeholder="Tìm bài học..."
                className="w-full cursor-not-allowed bg-transparent text-xs text-ink-muted placeholder:text-ink-muted focus:outline-none"
              />
            </div>
          </div>

          <div className="flex shrink-0 items-center gap-2.5">
            <span className="hidden items-center gap-1.5 rounded-full border border-stone-border bg-surface-low px-3 py-1 font-mono text-xs font-medium text-ink-primary sm:inline-flex">
              EN → VI
            </span>

            {isAuthenticated && userQuery.data ? (
              <>
                <div className="hidden sm:block">
                  <StreakPill
                    streak={streakQuery.data}
                    isLoading={streakQuery.isLoading}
                    isError={streakQuery.isError}
                    onRetry={() => streakQuery.refetch()}
                  />
                </div>
                <button
                  type="button"
                  disabled
                  aria-disabled="true"
                  className="hidden cursor-not-allowed items-center gap-1.5 rounded-full border border-stone-border bg-surface-card px-3 py-1 text-xs font-semibold text-ink-primary opacity-65 md:inline-flex"
                >
                  <Crown className="size-3.5 text-teal-brand" />
                  <span>Premium</span>
                </button>
                <div className="flex items-center gap-2 rounded-full border border-stone-border bg-surface-card py-1 pl-1.5 pr-3">
                  <span className="flex size-6 items-center justify-center rounded-full bg-teal-brand text-[11px] font-semibold text-white">
                    {userQuery.data.initials}
                  </span>
                  <span className="hidden text-xs font-semibold text-ink-primary sm:inline">
                    {userQuery.data.displayName}
                  </span>
                  <button
                    type="button"
                    onClick={() => logout.mutate(undefined)}
                    aria-label="Đăng xuất"
                    className="ml-1 text-xs font-medium text-ink-secondary hover:text-error-red"
                  >
                    Đăng xuất
                  </button>
                </div>
              </>
            ) : (
              <>
                <button
                  type="button"
                  disabled
                  aria-disabled="true"
                  className="hidden cursor-not-allowed items-center gap-1.5 rounded-full border border-stone-border bg-surface-card px-3 py-1 text-xs font-semibold text-ink-primary opacity-65 md:inline-flex"
                >
                  <Crown className="size-3.5 text-teal-brand" />
                  <span>Premium</span>
                </button>
                <button
                  type="button"
                  onClick={() => openAuthModal('login')}
                  className="inline-flex items-center justify-center rounded-full bg-teal-brand px-4 py-1.5 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
                >
                  <span>Đăng nhập</span>
                </button>
              </>
            )}
          </div>
        </header>

        <main className="flex-1 px-4 py-6 sm:px-6">
          {children({ isAuthenticated, openAuthModal })}
        </main>
      </div>

      <AuthModal
        open={authModalOpen}
        mode={authModalMode}
        onOpenChange={setAuthModalOpen}
        onModeChange={setAuthModalMode}
        onAuthSuccess={handleAuthSuccess}
      />
    </div>
  );
};
