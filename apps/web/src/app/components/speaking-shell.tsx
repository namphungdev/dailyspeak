import { useQueryClient } from '@tanstack/react-query';
import {
  BookOpen,
  Bot,
  ChevronLeft,
  Crown,
  Headphones,
  Home,
  LogIn,
  LogOut,
  Mic,
  PenLine,
  Search,
  X,
} from 'lucide-react';
import { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router';

import { paths } from '@/config/paths';
import { useLearnerStreak } from '@/features/speaking-hub/api/get-learner-streak';
import { speakingHubKeys } from '@/features/speaking-hub/api/get-public-topics';
import { StreakPill } from '@/features/speaking-hub/components/streak-pill';
import { useLogout, useUser } from '@/lib/auth';
import { cn } from '@/utils/cn';
import { getBrowserTimeZone } from '@/utils/timezone';

import { AuthModal, type AuthModalMode } from './auth-modal';

const DISABLED_SKILL_TAIL = [
  { label: 'Đọc hiểu', icon: BookOpen, badge: null },
  { label: 'Luyện viết', icon: PenLine, badge: 'Mới' },
] as const;

const DISABLED_PRACTICE_NAV = [
  { label: 'Nói chuyện Luka AI', icon: Bot },
] as const;

export type SpeakingShellContext = {
  isAuthenticated: boolean;
  openAuthModal: (mode?: AuthModalMode) => void;
};

export type SpeakingShellProps = {
  children: (ctx: SpeakingShellContext) => React.ReactNode;
};

export const SpeakingShell = ({ children }: SpeakingShellProps) => {
  const { pathname } = useLocation();
  const isHomeActive = pathname === paths.home.path;
  const isSpeakingActive = pathname.startsWith(paths.speaking.root.path);

  const queryClient = useQueryClient();
  const userQuery = useUser();
  const logout = useLogout({
    onSuccess: () => {
      queryClient.removeQueries({ queryKey: speakingHubKeys.learnerScope() });
    },
  });

  const [authModalOpen, setAuthModalOpen] = useState(false);
  const [authModalMode, setAuthModalMode] = useState<AuthModalMode>('login');
  const [skillsSheetOpen, setSkillsSheetOpen] = useState(false);
  const [mobileAccountOpen, setMobileAccountOpen] = useState(false);

  const isAuthenticated = Boolean(userQuery.data);
  const timezone = getBrowserTimeZone();

  const streakQuery = useLearnerStreak({
    timezone,
    enabled: isAuthenticated,
  });

  useEffect(() => {
    if (!skillsSheetOpen && !mobileAccountOpen) {
      return;
    }

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setSkillsSheetOpen(false);
        setMobileAccountOpen(false);
      }
    };

    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [skillsSheetOpen, mobileAccountOpen]);

  const openAuthModal = (mode: AuthModalMode = 'login') => {
    setAuthModalMode(mode);
    setAuthModalOpen(true);
  };

  const handleAuthSuccess = () => {
    setAuthModalOpen(false);
    queryClient.invalidateQueries({ queryKey: speakingHubKeys.learnerScope() });
  };

  const handleLogout = () => {
    setMobileAccountOpen(false);
    logout.mutate(undefined);
  };

  return (
    <div className="flex min-h-screen bg-surface-workspace text-ink-primary">
      <aside className="sticky top-0 hidden h-screen w-56 shrink-0 flex-col overflow-hidden border-r border-stone-border bg-surface-card px-3 py-4 md:flex">
        <div className="flex h-full min-h-0 flex-col">
          <div className="flex shrink-0 items-center justify-between px-2 pb-5">
            <Link to={paths.home.getHref()} className="flex items-center">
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
            <Link
              to={paths.home.getHref()}
              aria-current={isHomeActive ? 'page' : undefined}
              className={cn(
                'flex items-center gap-2.5 rounded-full px-3 py-2 text-xs transition-colors',
                isHomeActive
                  ? 'border border-teal-brand/30 bg-teal-tint/35 font-semibold text-teal-ink'
                  : 'font-medium text-ink-secondary hover:bg-surface-low hover:text-ink-primary',
              )}
            >
              <Home
                className={cn(
                  'size-4 shrink-0',
                  isHomeActive ? 'text-teal-brand' : '',
                )}
                aria-hidden="true"
              />
              <span>Trang chủ</span>
            </Link>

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
                aria-current={isSpeakingActive ? 'page' : undefined}
                className={cn(
                  'flex items-center gap-2.5 rounded-full px-3 py-2 text-xs transition-colors',
                  isSpeakingActive
                    ? 'border border-teal-brand/30 bg-teal-tint/35 font-semibold text-teal-ink'
                    : 'font-medium text-ink-secondary hover:bg-surface-low hover:text-ink-primary',
                )}
              >
                <Mic
                  className={cn(
                    'size-4 shrink-0',
                    isSpeakingActive ? 'text-teal-brand' : '',
                  )}
                />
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
                    onClick={handleLogout}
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
                onClick={() => openAuthModal('login')}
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
      </aside>

      <div className="flex min-w-0 flex-1 flex-col">
        <header className="sticky top-0 z-30 flex min-h-14 items-center justify-between gap-2 border-b border-stone-border bg-surface-card px-3 pt-[env(safe-area-inset-top)] md:h-14 md:gap-4 md:px-6 md:pt-0">
          {/* Mobile Header Left: Circular Search Button */}
          <button
            type="button"
            disabled
            aria-disabled="true"
            aria-label="Tìm kiếm"
            className="flex size-9 shrink-0 cursor-not-allowed items-center justify-center rounded-full border border-stone-border bg-surface-low text-ink-muted opacity-75 md:hidden"
          >
            <Search className="size-4" aria-hidden="true" />
          </button>

          {/* Mobile Header Center: Horizontal Brand Logo */}
          <Link
            to={paths.home.getHref()}
            className="absolute left-1/2 flex -translate-x-1/2 items-center md:hidden"
          >
            <img
              src="/logo-light.svg"
              alt="DailySpeak"
              className={
                isAuthenticated
                  ? 'h-7 w-auto max-w-[116px] shrink-0 object-contain'
                  : 'h-6 w-auto max-w-[104px] shrink-0 object-contain'
              }
            />
          </Link>

          {/* Desktop Header Left: Searchbar */}
          <div className="hidden w-full max-w-sm items-center gap-2 rounded-full border border-stone-border bg-surface-low px-3.5 py-1.5 text-xs text-ink-muted opacity-75 md:flex">
            <Search className="size-4 shrink-0" aria-hidden="true" />
            <input
              type="search"
              disabled
              aria-disabled="true"
              placeholder="Tìm bài học..."
              className="w-full cursor-not-allowed bg-transparent text-xs text-ink-muted placeholder:text-ink-muted focus:outline-none"
            />
          </div>

          {/* Right Utility Controls */}
          <div className="relative flex shrink-0 items-center gap-2 md:gap-2.5">
            <span className="inline-flex items-center justify-center rounded-full border border-stone-border bg-surface-low px-2 py-0.5 font-mono text-[11px] font-semibold text-ink-primary md:px-3 md:py-1 md:text-xs">
              VI
            </span>

            {isAuthenticated && userQuery.data ? (
              <>
                <div className="hidden md:block">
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

                {/* Mobile User Avatar Popover Trigger */}
                <button
                  type="button"
                  onClick={() => setMobileAccountOpen((prev) => !prev)}
                  aria-expanded={mobileAccountOpen}
                  aria-label={`Tài khoản ${userQuery.data.displayName}`}
                  className="flex size-8 shrink-0 items-center justify-center rounded-full border border-teal-brand/20 bg-teal-tint text-xs font-semibold text-teal-ink transition hover:brightness-95 md:hidden"
                >
                  {userQuery.data.initials}
                </button>

                {mobileAccountOpen && (
                  <>
                    <button
                      type="button"
                      aria-label="Đóng menu tài khoản"
                      onClick={() => setMobileAccountOpen(false)}
                      className="fixed inset-0 z-30 md:hidden"
                    />
                    <div
                      role="menu"
                      className="absolute right-0 top-11 z-40 flex w-56 flex-col gap-2.5 rounded-xl border border-stone-border bg-surface-card p-3.5 shadow-soft-card md:hidden"
                    >
                      <div className="flex flex-col">
                        <span className="truncate text-xs font-semibold text-ink-primary">
                          {userQuery.data.displayName}
                        </span>
                        <span className="font-mono text-[11px] tabular-nums text-ink-secondary">
                          Chuỗi {streakQuery.data?.streakDays ?? 0} ngày
                        </span>
                      </div>
                      <button
                        type="button"
                        onClick={handleLogout}
                        className="inline-flex w-full items-center justify-center gap-1.5 rounded-full border border-stone-border bg-surface-low px-3 py-1.5 text-xs font-semibold text-ink-primary hover:bg-surface-muted"
                      >
                        <LogOut className="size-3.5" aria-hidden="true" />
                        <span>Đăng xuất</span>
                      </button>
                    </div>
                  </>
                )}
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
                  className="inline-flex items-center justify-center rounded-full bg-teal-brand px-2.5 py-1 text-xs font-semibold text-white shadow-sm transition hover:brightness-95 md:px-4 md:py-1.5"
                >
                  <span>Đăng nhập</span>
                </button>
              </>
            )}
          </div>
        </header>

        <main className="flex-1 p-4 md:p-6">
          {children({ isAuthenticated, openAuthModal })}
        </main>

        {/* Mobile Sticky Bottom Navigation Bar */}
        <nav
          aria-label="Điều hướng di động"
          className="sticky bottom-0 z-20 flex items-center justify-around border-t border-stone-border bg-surface-card px-2 pb-[calc(0.375rem+env(safe-area-inset-bottom))] pt-1.5 md:hidden"
        >
          <Link
            to={paths.home.getHref()}
            aria-current={isHomeActive ? 'page' : undefined}
            className={cn(
              'flex min-w-0 flex-1 flex-col items-center gap-0.5 rounded-lg px-2 py-1 transition-colors',
              isHomeActive
                ? 'text-teal-brand'
                : 'text-ink-secondary hover:text-ink-primary',
            )}
          >
            <Home className="size-5" aria-hidden="true" />
            <span className="whitespace-nowrap text-[11px] font-semibold">
              Trang chủ
            </span>
          </Link>

          <button
            id="skills-sheet-toggle"
            type="button"
            aria-expanded={skillsSheetOpen}
            aria-controls="skills-bottom-sheet"
            aria-current={isSpeakingActive ? 'page' : undefined}
            onClick={() => setSkillsSheetOpen((prev) => !prev)}
            className={cn(
              'flex min-w-0 flex-1 flex-col items-center gap-0.5 rounded-lg px-2 py-1 transition-colors',
              isSpeakingActive
                ? 'text-teal-brand'
                : 'text-ink-secondary hover:text-ink-primary',
            )}
          >
            <Mic className="size-5" aria-hidden="true" />
            <span className="whitespace-nowrap text-[11px] font-semibold">
              Kỹ năng
            </span>
          </button>

          <button
            type="button"
            disabled
            aria-disabled="true"
            className="flex min-w-0 flex-1 cursor-not-allowed flex-col items-center gap-0.5 rounded-lg px-2 py-1 text-ink-muted opacity-65"
          >
            <Bot className="size-5" aria-hidden="true" />
            <span className="whitespace-nowrap text-[11px] font-semibold">
              Luka AI
            </span>
          </button>
        </nav>
      </div>

      {/* Mobile "4 Kỹ năng" Bottom Sheet */}
      {skillsSheetOpen && (
        <div
          id="skills-bottom-sheet"
          role="dialog"
          aria-modal="true"
          aria-labelledby="skills-sheet-title"
          className="fixed inset-0 z-40 flex items-end justify-center md:hidden"
        >
          <button
            type="button"
            aria-label="Đóng bảng kỹ năng"
            onClick={() => setSkillsSheetOpen(false)}
            className="fixed inset-0 bg-ink-primary/35 backdrop-blur-[1px]"
          />
          <div className="relative z-50 w-full max-w-md rounded-t-xl border-t border-stone-border bg-surface-card px-4 pb-[calc(1.5rem+env(safe-area-inset-bottom))] pt-4 shadow-lg">
            <div className="mb-3 flex items-center justify-between">
              <h2
                id="skills-sheet-title"
                className="font-display text-lg font-bold text-ink-primary"
              >
                4 Kỹ năng
              </h2>
              <button
                type="button"
                aria-label="Đóng"
                onClick={() => setSkillsSheetOpen(false)}
                className="flex size-8 items-center justify-center rounded-lg border border-teal-brand/50 text-ink-primary hover:bg-surface-low"
              >
                <X className="size-4" aria-hidden="true" />
              </button>
            </div>

            <div className="flex flex-col gap-1.5">
              <span className="px-2 pb-1 text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
                4 Kỹ năng
              </span>
              <button
                type="button"
                disabled
                aria-disabled="true"
                className="flex w-full cursor-not-allowed items-center gap-3 rounded-full px-3 py-2.5 text-left text-sm font-medium text-ink-muted opacity-65"
              >
                <Headphones className="size-4 shrink-0" aria-hidden="true" />
                <span>Luyện nghe</span>
              </button>
              <Link
                to={paths.speaking.root.getHref()}
                onClick={() => setSkillsSheetOpen(false)}
                className={cn(
                  'flex items-center gap-3 rounded-full px-3 py-2.5 text-sm transition-colors',
                  isSpeakingActive
                    ? 'border border-teal-brand/30 bg-teal-tint/35 font-semibold text-teal-ink'
                    : 'font-medium text-ink-secondary hover:bg-surface-low hover:text-ink-primary',
                )}
              >
                <Mic
                  className={cn(
                    'size-4 shrink-0',
                    isSpeakingActive ? 'text-teal-brand' : '',
                  )}
                />
                <span>Luyện nói</span>
              </Link>
              {DISABLED_SKILL_TAIL.map(({ label, icon: Icon, badge }) => (
                <button
                  key={label}
                  type="button"
                  disabled
                  aria-disabled="true"
                  className="flex w-full cursor-not-allowed items-center justify-between gap-2 rounded-full px-3 py-2.5 text-left text-sm font-medium text-ink-muted opacity-65"
                >
                  <span className="flex items-center gap-3">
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
          </div>
        </div>
      )}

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
