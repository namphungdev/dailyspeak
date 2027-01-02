import { Check, Flame, RefreshCw } from 'lucide-react';

import type { components } from '@/types/openapi.generated';
import { cn } from '@/utils/cn';

type LearnerStreakSummary = components['schemas']['LearnerStreakSummary'];
type WeeklyStreakDay = components['schemas']['WeeklyStreakDay'];

const WEEKDAY_LABELS: ReadonlyArray<{
  dayOfWeek: number;
  shortLabel: string;
  fullLabel: string;
}> = [
  { dayOfWeek: 1, shortLabel: 'T2', fullLabel: 'Thứ 2' },
  { dayOfWeek: 2, shortLabel: 'T3', fullLabel: 'Thứ 3' },
  { dayOfWeek: 3, shortLabel: 'T4', fullLabel: 'Thứ 4' },
  { dayOfWeek: 4, shortLabel: 'T5', fullLabel: 'Thứ 5' },
  { dayOfWeek: 5, shortLabel: 'T6', fullLabel: 'Thứ 6' },
  { dayOfWeek: 6, shortLabel: 'T7', fullLabel: 'Thứ 7' },
  { dayOfWeek: 7, shortLabel: 'CN', fullLabel: 'Chủ nhật' },
];

export type HomeStreakCardProps = {
  mode: 'guest' | 'authenticated';
  streak?: LearnerStreakSummary;
  isLoading: boolean;
  isError: boolean;
  onRetry: () => void;
  todayDayOfWeek: number;
};

function buildFallbackWeek(todayDayOfWeek: number): WeeklyStreakDay[] {
  return WEEKDAY_LABELS.map(({ dayOfWeek }) => ({
    dayOfWeek,
    localDate: '',
    isToday: dayOfWeek === todayDayOfWeek,
    hasCompleted: false,
  }));
}

export const HomeStreakCard = ({
  mode,
  streak,
  isLoading,
  isError,
  onRetry,
  todayDayOfWeek,
}: HomeStreakCardProps) => {
  const streakDays = mode === 'authenticated' ? streak?.streakDays ?? 0 : 0;
  const completedToday =
    mode === 'authenticated' ? Boolean(streak?.completedToday) : false;

  const days: WeeklyStreakDay[] =
    mode === 'authenticated' && streak?.weeklyActivity?.length === 7
      ? streak.weeklyActivity
      : buildFallbackWeek(todayDayOfWeek);

  const subtitle = completedToday
    ? 'Tuyệt vời! Bạn đã giữ chuỗi hôm nay.'
    : 'Cố gắng giữ nhịp nhé!';

  return (
    <section
      aria-labelledby="streak-card-title"
      data-testid="home-streak-card"
      className="flex flex-col gap-4 rounded-xl border border-stone-border bg-surface-card p-5 shadow-soft-card md:gap-5 md:p-6"
    >
      <header className="flex items-center gap-2">
        <Flame
          className="size-5 fill-current text-streak-amber"
          aria-hidden="true"
        />
        <h2
          id="streak-card-title"
          className="font-display text-[15px] font-semibold leading-[22px] text-ink-primary"
        >
          Streak của bạn
        </h2>
      </header>

      {isLoading ? (
        <div
          aria-label="Đang tải thông tin streak"
          className="flex animate-pulse flex-col gap-5"
        >
          <div className="flex items-center gap-3.5">
            <div className="size-12 shrink-0 rounded-full bg-surface-low" />
            <div className="flex flex-col gap-2">
              <div className="h-7 w-32 rounded-md bg-surface-low" />
              <div className="h-3.5 w-40 rounded bg-surface-low" />
            </div>
          </div>
          <div className="grid grid-cols-7 gap-1.5 pt-1 md:gap-2">
            {WEEKDAY_LABELS.map(({ dayOfWeek }) => (
              <div
                key={dayOfWeek}
                className="flex flex-col items-center gap-1.5"
              >
                <div className="h-3.5 w-5 rounded bg-surface-low" />
                <div className="size-9 rounded-full bg-surface-low" />
              </div>
            ))}
          </div>
        </div>
      ) : isError ? (
        <div
          role="alert"
          className="flex flex-col gap-3 rounded-xl border border-error-red/30 bg-error-tint/40 p-4"
        >
          <p className="text-sm font-medium text-error-ink">
            Không thể tải dữ liệu streak. Vui lòng thử lại.
          </p>
          <div>
            <button
              type="button"
              onClick={onRetry}
              className="inline-flex items-center gap-2 rounded-full border border-stone-border bg-surface-card px-4 py-2 text-xs font-semibold text-ink-primary transition-colors hover:bg-surface-low focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-brand"
            >
              <RefreshCw className="size-3.5" aria-hidden="true" />
              <span>Thử lại</span>
            </button>
          </div>
        </div>
      ) : (
        <>
          <div className="flex items-center gap-3.5">
            <div className="flex size-12 shrink-0 items-center justify-center rounded-full bg-streak-tint text-streak-amber">
              <Flame className="size-6 fill-current" aria-hidden="true" />
            </div>
            <div className="flex min-w-0 flex-col gap-0.5">
              <div className="flex items-baseline gap-1.5">
                <span
                  data-testid="home-streak-count"
                  className="font-display text-[28px] font-bold tabular-nums leading-none text-ink-primary"
                >
                  {streakDays}
                </span>
                <span className="text-[13px] font-semibold leading-[18px] text-ink-secondary">
                  ngày liên tiếp
                </span>
              </div>
              <p className="flex items-center gap-1 text-xs text-streak-ink">
                <span>{subtitle}</span>
                <Flame
                  className="size-3.5 shrink-0 fill-current text-streak-amber"
                  aria-hidden="true"
                />
              </p>
            </div>
          </div>

          <div
            className="grid grid-cols-7 gap-1.5 pt-1 md:gap-2"
            aria-label="Lịch học 7 ngày trong tuần"
          >
            {WEEKDAY_LABELS.map((meta) => {
              const slot = days.find((d) => d.dayOfWeek === meta.dayOfWeek) ?? {
                dayOfWeek: meta.dayOfWeek,
                localDate: '',
                isToday: meta.dayOfWeek === todayDayOfWeek,
                hasCompleted: false,
              };

              const stateLabel = slot.isToday
                ? slot.hasCompleted
                  ? `${meta.fullLabel} — Hôm nay, đã hoàn thành`
                  : `${meta.fullLabel} — Hôm nay, chưa hoàn thành`
                : slot.hasCompleted
                  ? `${meta.fullLabel} — Đã hoàn thành`
                  : `${meta.fullLabel} — Chưa hoàn thành`;

              return (
                <div
                  key={meta.dayOfWeek}
                  className="flex flex-col items-center gap-1.5"
                >
                  <span
                    className={cn(
                      'text-xs font-semibold leading-[14px] tracking-[0.5px]',
                      slot.isToday ? 'text-streak-ink' : 'text-ink-secondary',
                    )}
                  >
                    {meta.shortLabel}
                  </span>
                  <span
                    role="img"
                    aria-label={stateLabel}
                    data-day-of-week={meta.dayOfWeek}
                    data-today={slot.isToday ? 'true' : 'false'}
                    data-completed={slot.hasCompleted ? 'true' : 'false'}
                    className={cn(
                      'flex size-9 items-center justify-center rounded-full transition-colors',
                      slot.hasCompleted &&
                        slot.isToday &&
                        'border-2 border-streak-amber bg-completed-tint text-completed-green',
                      slot.hasCompleted &&
                        !slot.isToday &&
                        'border border-completed-green/40 bg-completed-tint text-completed-green',
                      !slot.hasCompleted &&
                        slot.isToday &&
                        'border-2 border-streak-amber bg-streak-tint/45 text-streak-ink',
                      !slot.hasCompleted &&
                        !slot.isToday &&
                        'border border-stone-border bg-surface-low text-ink-secondary',
                    )}
                  >
                    {slot.hasCompleted ? (
                      <Check
                        className="size-4 stroke-[2.5]"
                        aria-hidden="true"
                      />
                    ) : null}
                  </span>
                </div>
              );
            })}
          </div>
        </>
      )}
    </section>
  );
};
