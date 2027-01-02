import { ArrowRight } from 'lucide-react';

import {
  HomeContinueCard,
  type HomeContinueCardProps,
} from './home-continue-card';
import { HomeStreakCard, type HomeStreakCardProps } from './home-streak-card';

export type HomeDashboardViewProps = {
  isAuthenticated: boolean;
  displayName?: string | null;
  continueCard: Omit<HomeContinueCardProps, 'mode'>;
  streakCard: Omit<HomeStreakCardProps, 'mode'>;
  onStartLearning: () => void;
};

export const HomeDashboardView = ({
  isAuthenticated,
  displayName,
  continueCard,
  streakCard,
  onStartLearning,
}: HomeDashboardViewProps) => {
  const mode = isAuthenticated ? 'authenticated' : 'guest';
  const greetingEyebrow =
    isAuthenticated && displayName?.trim()
      ? `Chào ${displayName.trim()} · Luyện tập cùng Luka`
      : 'Chào mừng đến DailySpeak · Luyện tập cùng Luka';

  return (
    <div className="mx-auto flex w-full max-w-[1060px] flex-col gap-4 md:gap-6">
      <div className="grid grid-cols-12 items-start gap-4 md:gap-6">
        <div className="col-span-12 flex flex-col gap-4 md:gap-6 lg:col-span-7">
          <section
            aria-labelledby="home-hero-title"
            data-testid="home-hero-card"
            className="flex flex-col gap-4 rounded-xl border border-stone-border bg-surface-card p-5 shadow-soft-card md:gap-5 md:p-6"
          >
            <div className="flex flex-col gap-1.5 md:gap-2">
              <span className="text-xs font-semibold uppercase leading-[14px] tracking-[0.5px] text-teal-brand">
                {greetingEyebrow}
              </span>
              <h1
                id="home-hero-title"
                className="font-display text-[28px] font-bold leading-[36px] tracking-[-0.25px] text-ink-primary md:text-[36px] md:leading-[44px] md:tracking-[-0.5px]"
              >
                Nâng cao mỗi ngày
                <br />
                Tiến bộ không ngừng!
              </h1>
              <p className="max-w-lg pt-0.5 text-sm leading-5 text-ink-secondary">
                Luyện nói tiếng Anh mỗi ngày cùng Luka giúp bạn tự tin giao tiếp
                hơn.
              </p>
            </div>

            <div>
              <button
                type="button"
                onClick={onStartLearning}
                className="inline-flex w-full items-center justify-center gap-2 rounded-full bg-teal-brand px-6 py-3 text-[13px] font-semibold text-white shadow-sm transition-all hover:brightness-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-brand focus-visible:ring-offset-2 sm:w-auto"
              >
                <span>Bắt đầu học ngay</span>
                <ArrowRight className="size-4" aria-hidden="true" />
              </button>
            </div>
          </section>

          <HomeContinueCard mode={mode} {...continueCard} />
        </div>

        <div className="col-span-12 flex flex-col gap-4 md:gap-6 lg:col-span-5">
          <HomeStreakCard mode={mode} {...streakCard} />
        </div>
      </div>
    </div>
  );
};
