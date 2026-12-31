import { ArrowRight, CheckCircle2, LogIn, Sparkles } from 'lucide-react';

import type { components } from '@/types/openapi.generated';

import type { RoadmapLessonItem } from './lesson-roadmap';
import type { SpeakingTopicItem } from './topic-selector-strip';

type LearnerTopicSummary = components['schemas']['LearnerTopicSummary'];

function isLearnerTopic(
  topic: SpeakingTopicItem,
): topic is LearnerTopicSummary {
  return 'completedLessons' in topic;
}

export type TopicSummaryRailProps = {
  topic?: SpeakingTopicItem;
  lessons: RoadmapLessonItem[];
  isTopicCompleted: boolean;
  isAuthenticated: boolean;
  isLoading?: boolean;
  onRequireAuth: (mode?: 'login' | 'register') => void;
  onNavigateToLesson: (lessonSlug: string) => void;
};

export const TopicSummaryRail = ({
  topic,
  lessons,
  isTopicCompleted,
  isAuthenticated,
  isLoading = false,
  onRequireAuth,
  onNavigateToLesson,
}: TopicSummaryRailProps) => {
  if (isLoading) {
    return (
      <div className="flex flex-col gap-4">
        <div className="h-24 animate-pulse rounded-xl border border-stone-border bg-surface-card" />
        <div className="h-24 animate-pulse rounded-xl border border-stone-border bg-surface-card" />
      </div>
    );
  }

  if (!topic) {
    return null;
  }

  if (!isAuthenticated) {
    return (
      <aside className="flex flex-col gap-4">
        <article
          data-testid="guest-onboarding-card"
          className="flex flex-col gap-3 rounded-xl border border-stone-border bg-surface-card p-4 shadow-soft-card md:p-5"
        >
          <div className="flex items-center gap-2 text-teal-brand">
            <Sparkles className="size-4" aria-hidden="true" />
            <span className="text-xs font-semibold uppercase tracking-wider">
              Chế độ xem trước
            </span>
          </div>
          <h3 className="font-display text-lg font-bold text-ink-primary">
            Đăng nhập để lưu tiến độ &amp; giữ chuỗi
          </h3>
          <p className="text-xs leading-relaxed text-ink-secondary">
            Theo dõi số bài đã hoàn thành, giữ chuỗi luyện nói mỗi ngày và trò
            chuyện trực tiếp cùng gia sư AI Luka.
          </p>
          <button
            type="button"
            onClick={() => onRequireAuth('login')}
            className="mt-1 inline-flex w-full items-center justify-center gap-2 rounded-full bg-teal-brand px-4 py-2.5 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
          >
            <LogIn className="size-4" aria-hidden="true" />
            <span>Đăng nhập</span>
          </button>
        </article>
      </aside>
    );
  }

  const completedLessons = isLearnerTopic(topic) ? topic.completedLessons : 0;
  const totalLessons = topic.totalLessons;
  const progressPct =
    totalLessons > 0 ? Math.round((completedLessons / totalLessons) * 100) : 0;
  const currentLessonSlug = isLearnerTopic(topic)
    ? topic.currentLessonSlug
    : null;
  const currentLesson = lessons.find((item) => item.slug === currentLessonSlug);

  return (
    <aside className="flex flex-col gap-4">
      <article className="flex flex-col gap-3 rounded-xl border border-stone-border bg-surface-card p-4 shadow-soft-card md:p-5">
        <header>
          <span className="text-[11px] font-semibold uppercase tracking-wider text-teal-brand">
            Bài học {completedLessons}/{totalLessons} · {topic.titleNative}
          </span>
        </header>
        <div className="flex items-center gap-3">
          <div className="h-2 flex-1 overflow-hidden rounded-full bg-stone-border">
            <div
              className="h-full rounded-full bg-teal-brand transition-all duration-300"
              style={{ width: `${progressPct}%` }}
            />
          </div>
          <span
            data-testid="topic-progress-ratio"
            className="shrink-0 font-mono text-xs tabular-nums text-ink-secondary"
          >
            Đã xong {completedLessons}/{totalLessons} bài
          </span>
        </div>
      </article>

      <article
        data-testid="next-up-card"
        className="flex items-center justify-between gap-3 rounded-xl border border-stone-border bg-surface-card p-4 shadow-soft-card md:p-5"
      >
        {isTopicCompleted ? (
          <div className="flex flex-col gap-1.5">
            <div className="inline-flex w-fit items-center gap-1.5 rounded-full border border-completed-green/35 bg-completed-tint px-3 py-1 text-xs font-semibold text-completed-ink">
              <CheckCircle2 className="size-3.5" aria-hidden="true" />
              <span>Đã hoàn thành chủ đề</span>
            </div>
            <p className="text-xs text-ink-secondary">
              Bạn đã hoàn tất {totalLessons}/{totalLessons} bài học.
            </p>
          </div>
        ) : currentLesson ? (
          <>
            <div className="flex min-w-0 flex-col gap-1">
              <span className="text-[11px] font-semibold uppercase tracking-wider text-ink-secondary">
                Tiếp theo · {topic.titleNative}
              </span>
              <h3 className="truncate text-[15px] font-semibold text-ink-primary">
                {currentLesson.titleNative}
              </h3>
            </div>
            <button
              type="button"
              onClick={() => onNavigateToLesson(currentLesson.slug)}
              className="inline-flex shrink-0 items-center gap-1 rounded-full bg-teal-brand px-3.5 py-1.5 text-xs font-semibold text-white transition hover:brightness-95"
            >
              <span>Tiếp tục</span>
              <ArrowRight className="size-3.5" aria-hidden="true" />
            </button>
          </>
        ) : (
          <p className="text-xs text-ink-secondary">
            Chọn một bài học từ lộ trình để bắt đầu luyện nói.
          </p>
        )}
      </article>
    </aside>
  );
};
