import { ArrowRight, CheckCircle2, Play, RefreshCw } from 'lucide-react';

export type HomeContinueCardProps = {
  mode: 'guest' | 'authenticated';
  lessonTitle?: string;
  proficiencyLevel?: string;
  lessonNumber?: number;
  lessonSlug?: string;
  progressPercent: number;
  allCompleted?: boolean;
  isEmpty?: boolean;
  isLoading: boolean;
  isError: boolean;
  onRetry: () => void;
  onContinueLesson: (lessonSlug: string) => void;
  onRequireAuth: () => void;
  onBrowseSpeaking: () => void;
};

export const HomeContinueCard = ({
  mode,
  lessonTitle,
  proficiencyLevel,
  lessonNumber,
  lessonSlug,
  progressPercent,
  allCompleted = false,
  isEmpty = false,
  isLoading,
  isError,
  onRetry,
  onContinueLesson,
  onRequireAuth,
  onBrowseSpeaking,
}: HomeContinueCardProps) => {
  const clampedPercent = Math.max(
    0,
    Math.min(100, Math.round(progressPercent)),
  );

  return (
    <section
      aria-labelledby="continue-learning-title"
      data-testid="home-continue-card"
      className="flex flex-col gap-4 rounded-xl border border-stone-border bg-surface-card p-5 shadow-soft-card md:gap-5 md:p-6"
    >
      <header className="flex items-center gap-2.5">
        <span className="flex size-8 shrink-0 items-center justify-center rounded-full bg-teal-tint text-teal-ink">
          <Play className="size-4 fill-current" aria-hidden="true" />
        </span>
        <span className="text-[13px] font-semibold leading-[18px] text-teal-brand">
          Tiếp tục học
        </span>
      </header>

      {isLoading ? (
        <div
          aria-label="Đang tải bài học tiếp theo"
          className="flex animate-pulse flex-col gap-4"
        >
          <div className="flex flex-col gap-2">
            <div className="h-7 w-3/4 rounded-md bg-surface-low" />
            <div className="h-4 w-1/2 rounded-md bg-surface-low" />
          </div>
          <div className="flex flex-col gap-2">
            <div className="flex justify-between">
              <div className="h-3.5 w-24 rounded bg-surface-low" />
              <div className="h-3.5 w-10 rounded bg-surface-low" />
            </div>
            <div className="h-2 w-full rounded-full bg-stone-border" />
          </div>
          <div className="h-11 w-full rounded-full bg-surface-low sm:w-44" />
        </div>
      ) : isError ? (
        <div
          role="alert"
          className="flex flex-col gap-3 rounded-xl border border-error-red/30 bg-error-tint/40 p-4"
        >
          <p className="text-sm font-medium text-error-ink">
            Không thể tải bài học tiếp theo. Vui lòng thử lại.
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
      ) : isEmpty ? (
        <div className="flex flex-col gap-4">
          <div className="flex flex-col gap-1">
            <h2
              id="continue-learning-title"
              className="font-display text-lg font-bold text-ink-primary md:text-2xl"
            >
              Chưa có bài học khả dụng
            </h2>
            <p className="text-sm text-ink-secondary">
              Danh sách chủ đề luyện nói đang được cập nhật. Bạn hãy thử tải lại
              sau ít phút.
            </p>
          </div>
          <div>
            <button
              type="button"
              onClick={onRetry}
              className="inline-flex w-full items-center justify-center gap-2 rounded-full border border-stone-border bg-surface-low px-5 py-2.5 text-[13px] font-semibold text-ink-primary transition-colors hover:bg-surface-muted focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-brand sm:w-auto"
            >
              <RefreshCw className="size-4" aria-hidden="true" />
              <span>Thử lại</span>
            </button>
          </div>
        </div>
      ) : allCompleted && mode === 'authenticated' ? (
        <>
          <div className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <CheckCircle2
                className="size-5 shrink-0 text-completed-green"
                aria-hidden="true"
              />
              <h2
                id="continue-learning-title"
                className="font-display text-lg font-bold leading-snug text-ink-primary md:text-[28px] md:leading-[36px] md:tracking-[-0.25px]"
              >
                Bạn đã hoàn thành tất cả bài học!
              </h2>
            </div>
            <p className="text-xs text-ink-secondary md:text-sm">
              Ôn tập lại các chủ đề đã học để duy trì phản xạ giao tiếp mỗi
              ngày.
            </p>
          </div>

          <div className="flex flex-col gap-2">
            <div className="flex items-center justify-between gap-2">
              <span className="text-xs text-ink-secondary">
                Tiến độ lộ trình
              </span>
              <span className="font-mono text-xs font-medium tabular-nums text-completed-green">
                100%
              </span>
            </div>
            <div
              className="h-2 w-full overflow-hidden rounded-full bg-stone-border"
              role="progressbar"
              aria-valuenow={100}
              aria-valuemin={0}
              aria-valuemax={100}
              aria-label="Tiến độ lộ trình 100%"
            >
              <div className="size-full rounded-full bg-completed-green transition-all duration-300" />
            </div>
          </div>

          <div>
            <button
              type="button"
              onClick={onBrowseSpeaking}
              className="inline-flex w-full items-center justify-center gap-2 rounded-full bg-teal-brand px-6 py-3 text-[13px] font-semibold text-white shadow-sm transition-all hover:brightness-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-brand focus-visible:ring-offset-2 sm:w-auto"
            >
              <span>Xem lại lộ trình</span>
              <ArrowRight className="size-4" aria-hidden="true" />
            </button>
          </div>
        </>
      ) : (
        <>
          <div className="flex flex-col gap-1">
            <h2
              id="continue-learning-title"
              className="font-display text-lg font-bold leading-snug text-ink-primary md:text-[28px] md:leading-[36px] md:tracking-[-0.25px]"
            >
              {lessonTitle ?? 'Chào hỏi & lời chào đầu tiên'}
            </h2>
            <p className="text-xs text-ink-secondary md:text-sm">
              {`Giáo trình ${proficiencyLevel ?? 'A1'} · Bài ${lessonNumber ?? 1} · 4 bước luyện nói`}
            </p>
          </div>

          <div className="flex flex-col gap-2">
            <div className="flex items-center justify-between gap-2">
              <span className="text-xs text-ink-secondary">
                Tiến độ bài học
              </span>
              <span className="font-mono text-xs font-medium tabular-nums text-teal-brand">
                {clampedPercent}%
              </span>
            </div>
            <div
              className="h-2 w-full overflow-hidden rounded-full bg-stone-border"
              role="progressbar"
              aria-valuenow={clampedPercent}
              aria-valuemin={0}
              aria-valuemax={100}
              aria-label={`Tiến độ bài học ${clampedPercent}%`}
            >
              <div
                className="h-full rounded-full bg-teal-brand transition-all duration-300"
                style={{ width: `${clampedPercent}%` }}
              />
            </div>
          </div>

          <div>
            <button
              type="button"
              onClick={() => {
                if (mode === 'guest') {
                  onRequireAuth();
                  return;
                }
                if (lessonSlug) {
                  onContinueLesson(lessonSlug);
                } else {
                  onBrowseSpeaking();
                }
              }}
              className="inline-flex w-full items-center justify-center gap-2 rounded-full bg-teal-brand px-6 py-3 text-[13px] font-semibold text-white shadow-sm transition-all hover:brightness-95 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-brand focus-visible:ring-offset-2 sm:w-auto"
            >
              <Play className="size-4 fill-current" aria-hidden="true" />
              <span>Tiếp tục học</span>
            </button>
          </div>
        </>
      )}
    </section>
  );
};
