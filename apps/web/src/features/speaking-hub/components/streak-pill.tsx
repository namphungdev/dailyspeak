import { Flame, RotateCw } from 'lucide-react';

import type { components } from '@/types/openapi.generated';
import { cn } from '@/utils/cn';

type LearnerStreakSummary = components['schemas']['LearnerStreakSummary'];

export type StreakPillProps = {
  streak?: LearnerStreakSummary;
  isLoading?: boolean;
  isError?: boolean;
  onRetry?: () => void;
  variant?: 'header' | 'sidebar';
};

export const StreakPill = ({
  streak,
  isLoading = false,
  isError = false,
  onRetry,
  variant = 'header',
}: StreakPillProps) => {
  if (isLoading) {
    return (
      <div
        aria-label="Đang tải chuỗi ngày luyện nói"
        className="h-8 w-28 animate-pulse rounded-full border border-stone-border bg-surface-low"
      />
    );
  }

  if (isError || !streak) {
    return (
      <button
        type="button"
        onClick={onRetry}
        className="inline-flex items-center gap-1.5 rounded-full border border-stone-border bg-surface-low px-3 py-1.5 text-xs font-medium text-ink-secondary transition-colors hover:bg-surface-muted hover:text-ink-primary"
      >
        <RotateCw className="size-3.5" aria-hidden="true" />
        <span>Chuỗi ngày · Thử lại</span>
      </button>
    );
  }

  const isCompletedToday = streak.status === 'CompletedToday';
  const isPendingToday = streak.status === 'PendingToday';

  return (
    <div
      data-testid="streak-pill"
      data-streak-status={streak.status}
      className={cn(
        'inline-flex items-center gap-2 rounded-full border px-3 py-1.5 text-xs font-semibold transition-colors',
        isCompletedToday &&
          'border-completed-green/35 bg-completed-tint text-completed-ink',
        isPendingToday &&
          'border-streak-amber/40 bg-streak-tint text-streak-ink',
        streak.status === 'Zero' &&
          'border-stone-border bg-surface-low text-ink-secondary',
        variant === 'sidebar' && 'w-full justify-between px-3.5 py-2',
      )}
    >
      <span className="inline-flex items-center gap-1.5">
        <Flame
          className={cn(
            'size-4 shrink-0',
            isCompletedToday && 'text-completed-green',
            isPendingToday && 'text-streak-amber',
            streak.status === 'Zero' && 'text-ink-muted',
          )}
          aria-hidden="true"
        />
        <span className="font-mono tabular-nums">{streak.streakDays} ngày</span>
      </span>

      {isPendingToday && (
        <span className="text-[11px] font-medium text-streak-ink/90">
          · Luyện hôm nay để giữ chuỗi
        </span>
      )}
      {isCompletedToday && (
        <span className="text-[11px] font-medium text-completed-ink">
          · Đã hoàn thành hôm nay
        </span>
      )}
    </div>
  );
};
