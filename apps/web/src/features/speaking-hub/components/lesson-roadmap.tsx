import { ArrowRight, Award, Bot, Check, Lock, Mic, Play } from 'lucide-react';
import { useState } from 'react';

import type { components } from '@/types/openapi.generated';
import { cn } from '@/utils/cn';

import type { SpeakingTopicItem } from './topic-selector-strip';

type PublicLessonSummary = components['schemas']['PublicLessonSummary'];
type LearnerRoadmapLesson = components['schemas']['LearnerRoadmapLesson'];

export type RoadmapLessonItem = PublicLessonSummary | LearnerRoadmapLesson;

function isLearnerLesson(
  lesson: RoadmapLessonItem,
): lesson is LearnerRoadmapLesson {
  return 'status' in lesson;
}

export type LessonRoadmapProps = {
  topic?: SpeakingTopicItem;
  lessons: RoadmapLessonItem[];
  isTopicCompleted: boolean;
  isAuthenticated: boolean;
  isLoading?: boolean;
  errorMessage?: string | null;
  onRetry?: () => void;
  onRequireAuth: (mode?: 'login' | 'register') => void;
  onNavigateToLesson: (lessonSlug: string) => void;
};

export const LessonRoadmap = ({
  topic,
  lessons,
  isTopicCompleted,
  isAuthenticated,
  isLoading = false,
  errorMessage = null,
  onRetry,
  onRequireAuth,
  onNavigateToLesson,
}: LessonRoadmapProps) => {
  const [lockedHintLessonSlug, setLockedHintLessonSlug] = useState<
    string | null
  >(null);

  if (isLoading) {
    return (
      <div className="space-y-4">
        <div className="h-28 animate-pulse rounded-xl bg-teal-brand/20" />
        {[1, 2, 3].map((item) => (
          <div
            key={item}
            className="h-28 animate-pulse rounded-xl border border-stone-border bg-surface-card"
          />
        ))}
      </div>
    );
  }

  if (errorMessage) {
    return (
      <div
        role="alert"
        className="rounded-xl border border-error-red/30 bg-error-tint/50 p-5"
      >
        <p className="text-sm font-semibold text-error-ink">{errorMessage}</p>
        {onRetry && (
          <button
            type="button"
            onClick={onRetry}
            className="mt-3 rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
          >
            Thử lại
          </button>
        )}
      </div>
    );
  }

  if (!topic) {
    return null;
  }

  const handleCardAction = (lesson: RoadmapLessonItem) => {
    if (!isAuthenticated) {
      onRequireAuth('login');
      return;
    }

    if (isLearnerLesson(lesson) && lesson.status === 'Locked') {
      setLockedHintLessonSlug(lesson.slug);
      return;
    }

    setLockedHintLessonSlug(null);
    onNavigateToLesson(lesson.slug);
  };

  return (
    <div className="flex flex-col gap-5">
      <div className="flex items-center justify-between gap-4 rounded-xl bg-teal-brand p-5 text-white shadow-sm">
        <div className="flex flex-col gap-1">
          <span className="text-xs font-semibold uppercase tracking-wider text-teal-tint">
            Chủ đề {topic.sortOrder}
          </span>
          <h2 className="font-display text-xl font-bold tracking-tight sm:text-2xl">
            {topic.titleNative}
          </h2>
          <p className="text-xs text-teal-tint">{topic.titleTarget}</p>
        </div>
        <div className="flex size-14 shrink-0 items-center justify-center rounded-full bg-surface-card text-teal-brand shadow-sm">
          <Bot className="size-7" aria-hidden="true" />
        </div>
      </div>

      <ol className="relative flex flex-col gap-4 pl-8">
        <span
          aria-hidden="true"
          className="absolute inset-y-6 left-3 w-0.5 bg-stone-border"
        />

        {lessons.map((lesson, index) => {
          const authStatus =
            isAuthenticated && isLearnerLesson(lesson) ? lesson.status : null;
          const previewStatus = index === 0 ? 'Current' : 'Locked';
          const visualStatus = isAuthenticated ? authStatus : previewStatus;

          const isCompleted = visualStatus === 'Completed';
          const isCurrent = visualStatus === 'Current';
          const isLocked = visualStatus === 'Locked';
          const previousLesson = index > 0 ? lessons[index - 1] : undefined;
          const showLockedHint =
            isAuthenticated && isLocked && lockedHintLessonSlug === lesson.slug;

          return (
            <li key={lesson.id} className="relative">
              <span
                aria-hidden="true"
                className={cn(
                  'absolute -left-8 top-6 flex size-6 items-center justify-center rounded-full',
                  isCompleted &&
                    'bg-teal-brand text-white ring-4 ring-surface-workspace',
                  isCurrent && 'bg-teal-brand text-white ring-4 ring-teal-tint',
                  isLocked &&
                    'border border-stone-border bg-surface-low ring-4 ring-surface-workspace',
                )}
              >
                {isCompleted ? (
                  <Check className="size-3.5" />
                ) : isCurrent ? (
                  <span className="size-2 rounded-full bg-white" />
                ) : (
                  <span className="size-1.5 rounded-full bg-ink-muted" />
                )}
              </span>

              <article
                data-testid={`lesson-card-${lesson.slug}`}
                data-lesson-status={
                  isAuthenticated ? authStatus ?? 'Guest' : 'Guest'
                }
                className={cn(
                  'flex flex-col gap-3 rounded-xl p-4 transition-all md:p-5',
                  isCurrent &&
                    'border-2 border-teal-brand bg-surface-card shadow-soft-card',
                  isCompleted &&
                    'border border-stone-border bg-surface-card shadow-soft-card',
                  isLocked && 'border border-stone-border bg-surface-low',
                )}
              >
                <header className="flex items-start justify-between gap-4">
                  <div className="flex items-start gap-3">
                    <div
                      className={cn(
                        'flex size-10 shrink-0 items-center justify-center rounded-full',
                        isCompleted && 'bg-completed-tint text-completed-ink',
                        isCurrent && 'bg-teal-brand text-white',
                        isLocked && 'bg-stone-border text-ink-secondary',
                      )}
                    >
                      {isCompleted ? (
                        <Check className="size-5" aria-hidden="true" />
                      ) : isCurrent ? (
                        <Mic className="size-5" aria-hidden="true" />
                      ) : (
                        <Lock className="size-4" aria-hidden="true" />
                      )}
                    </div>

                    <div>
                      <span className="mb-0.5 block text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
                        Bài {lesson.sortOrder} · {lesson.categoryTag}
                      </span>
                      <h3 className="font-display text-lg font-bold text-ink-primary">
                        {lesson.titleNative}
                      </h3>
                    </div>
                  </div>

                  {isCompleted && (
                    <span
                      role="status"
                      className="inline-flex shrink-0 items-center gap-1 rounded-full border border-completed-green/40 bg-completed-tint px-2.5 py-1 text-[11px] font-semibold text-completed-ink"
                    >
                      <Check className="size-3.5" aria-hidden="true" />
                      <span>Đã xong</span>
                    </span>
                  )}
                  {isCurrent && (
                    <span
                      role="status"
                      className="inline-flex shrink-0 items-center rounded-full border border-streak-amber/50 bg-streak-tint px-2.5 py-1 text-[11px] font-semibold text-streak-ink"
                    >
                      Bài hiện tại
                    </span>
                  )}
                  {isLocked && (
                    <span
                      role="status"
                      className="inline-flex shrink-0 items-center gap-1 rounded-full border border-ink-muted/40 bg-surface-card px-2.5 py-1 text-[11px] font-semibold text-ink-secondary"
                    >
                      <Lock className="size-3.5" aria-hidden="true" />
                      <span>Đã khoá</span>
                    </span>
                  )}
                </header>

                <p className="text-sm text-ink-secondary sm:pl-[52px]">
                  {lesson.descriptionNative}
                </p>

                <footer className="flex justify-end pt-0.5">
                  {isCompleted && (
                    <button
                      type="button"
                      onClick={() => handleCardAction(lesson)}
                      className="inline-flex items-center gap-1 rounded-full px-3 py-1.5 text-xs font-semibold uppercase text-teal-brand transition-colors hover:bg-teal-tint/40"
                    >
                      <span>Ôn lại</span>
                      <ArrowRight className="size-4" aria-hidden="true" />
                    </button>
                  )}

                  {isCurrent && (
                    <button
                      type="button"
                      onClick={() => handleCardAction(lesson)}
                      className="inline-flex items-center justify-center gap-1.5 rounded-full bg-teal-brand px-5 py-2 text-xs font-semibold uppercase text-white shadow-sm transition hover:brightness-95"
                    >
                      <Play className="size-4" aria-hidden="true" />
                      <span>Bắt đầu</span>
                    </button>
                  )}

                  {isLocked && (
                    <button
                      type="button"
                      onClick={() => handleCardAction(lesson)}
                      aria-describedby={
                        showLockedHint
                          ? `locked-hint-${lesson.slug}`
                          : undefined
                      }
                      className="inline-flex items-center gap-1 rounded-full px-3 py-1 text-xs font-medium text-ink-secondary transition-colors hover:bg-surface-muted hover:text-ink-primary"
                    >
                      <span>Chuyển đến bài này</span>
                      <ArrowRight className="size-3.5" aria-hidden="true" />
                    </button>
                  )}
                </footer>

                {showLockedHint && (
                  <p
                    id={`locked-hint-${lesson.slug}`}
                    role="status"
                    aria-live="polite"
                    className="rounded-lg border border-streak-amber/35 bg-streak-tint/60 px-3 py-2 text-xs font-medium text-streak-ink"
                  >
                    Hoàn thành bài trước
                    {previousLesson
                      ? ` (“${previousLesson.titleNative}”)`
                      : ''}{' '}
                    để mở khoá bài này.
                  </p>
                )}
              </article>
            </li>
          );
        })}

        <li className="relative">
          <span
            aria-hidden="true"
            className={cn(
              'absolute -left-8 top-4 flex size-6 items-center justify-center rounded-full border ring-4 ring-surface-workspace',
              isAuthenticated && isTopicCompleted
                ? 'border-completed-green bg-completed-green text-white'
                : 'border-stone-border bg-surface-low',
            )}
          >
            {isAuthenticated && isTopicCompleted ? (
              <Check className="size-3.5" />
            ) : (
              <span className="size-1.5 rounded-full bg-ink-muted" />
            )}
          </span>

          <div
            data-testid="topic-completed-milestone"
            data-achieved={String(isAuthenticated && isTopicCompleted)}
            className={cn(
              'flex items-center gap-3 rounded-xl border px-5 py-3.5',
              isAuthenticated && isTopicCompleted
                ? 'border-completed-green/40 bg-completed-tint/60'
                : 'border-stone-border bg-surface-low',
            )}
          >
            <div
              className={cn(
                'flex size-9 shrink-0 items-center justify-center rounded-full',
                isAuthenticated && isTopicCompleted
                  ? 'bg-completed-green text-white'
                  : 'bg-stone-border text-ink-secondary',
              )}
            >
              <Award className="size-5" aria-hidden="true" />
            </div>
            <span
              className={cn(
                'text-sm font-semibold',
                isAuthenticated && isTopicCompleted
                  ? 'text-completed-ink'
                  : 'text-ink-secondary',
              )}
            >
              Hoàn thành chặng
            </span>
          </div>
        </li>
      </ol>
    </div>
  );
};
