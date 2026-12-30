import { BookOpen, Briefcase, ClipboardCheck, MapPin } from 'lucide-react';

import type { components } from '@/types/openapi.generated';
import { cn } from '@/utils/cn';

type PublicTopicSummary = components['schemas']['PublicTopicSummary'];
type LearnerTopicSummary = components['schemas']['LearnerTopicSummary'];

export type SpeakingTopicItem = PublicTopicSummary | LearnerTopicSummary;

function isLearnerTopic(
  topic: SpeakingTopicItem,
): topic is LearnerTopicSummary {
  return 'completedLessons' in topic;
}

const SHOWCASE_CARDS = [
  {
    level: 'B1',
    title: 'Chia sẻ trải nghiệm & quan điểm',
    count: '0/80',
    totalLessons: 80,
    badgeClass: 'border-blue-200 bg-blue-50 text-blue-700',
  },
  {
    level: 'B2',
    title: 'Giải thích, thương lượng & thuyết phục',
    count: '0/80',
    totalLessons: 80,
    badgeClass: 'border-indigo-200 bg-indigo-50 text-indigo-700',
  },
  {
    level: 'C1',
    title: 'Lập luận sắc bén, khéo léo',
    count: '0/80',
    totalLessons: 80,
    badgeClass: 'border-purple-200 bg-purple-50 text-purple-700',
  },
  {
    level: 'C2',
    title: 'Diễn đạt chính xác, tinh tế',
    count: '0/80',
    totalLessons: 80,
    badgeClass: 'border-streak-amber/40 bg-streak-tint text-streak-ink',
  },
] as const;

export type TopicSelectorStripProps = {
  topics: SpeakingTopicItem[];
  selectedSlug: string | null;
  isAuthenticated: boolean;
  isLoading?: boolean;
  onSelectTopic: (slug: string) => void;
};

export const TopicSelectorStrip = ({
  topics,
  selectedSlug,
  isAuthenticated,
  isLoading = false,
  onSelectTopic,
}: TopicSelectorStripProps) => {
  const totalLessonCount = topics.reduce(
    (sum, item) => sum + item.totalLessons,
    0,
  );

  return (
    <section className="space-y-6">
      <div className="flex flex-col gap-1">
        <span className="text-xs font-semibold uppercase tracking-wider text-teal-brand">
          Kỹ năng · Luyện hội thoại cùng gia sư AI Luka
        </span>
        <h1 className="font-display text-3xl font-bold tracking-tight text-ink-primary sm:text-4xl">
          Luyện nói
        </h1>
        <p className="text-sm text-ink-secondary">
          Luyện hội thoại thực tế thành tiếng cùng Luka, gia sư AI của bạn.
        </p>
      </div>

      <div
        role="tablist"
        aria-label="Chế độ luyện tập"
        className="grid grid-cols-1 items-stretch gap-3 md:grid-cols-3"
      >
        <button
          type="button"
          role="tab"
          aria-selected="true"
          className="flex h-full items-center justify-between gap-3 rounded-xl border-2 border-teal-brand bg-teal-tint/35 p-4 text-left transition-colors"
        >
          <div className="flex min-w-0 items-center gap-3">
            <div className="flex size-10 shrink-0 items-center justify-center rounded-full bg-teal-brand text-white">
              <BookOpen className="size-5" aria-hidden="true" />
            </div>
            <div className="min-w-0">
              <span className="block text-[15px] font-semibold text-ink-primary">
                Bài học
              </span>
              <span className="block text-xs text-ink-secondary">
                Hội thoại nhập vai theo từng chặng
              </span>
            </div>
          </div>
          <span className="shrink-0 rounded-full bg-teal-brand px-2.5 py-0.5 font-mono text-xs font-medium tabular-nums text-white">
            {totalLessonCount || 18}
          </span>
        </button>

        <button
          type="button"
          role="tab"
          aria-selected="false"
          disabled
          aria-disabled="true"
          title="Sắp ra mắt ở Phase 2"
          className="flex h-full cursor-not-allowed items-center justify-between gap-3 rounded-xl border border-stone-border bg-surface-low p-4 text-left opacity-70"
        >
          <div className="flex min-w-0 items-center gap-3">
            <div className="flex size-10 shrink-0 items-center justify-center rounded-full bg-stone-border text-ink-secondary">
              <Briefcase className="size-5" aria-hidden="true" />
            </div>
            <div className="min-w-0">
              <span className="block text-[15px] font-semibold text-ink-primary">
                Thực chiến
              </span>
              <span className="block text-xs text-ink-secondary">
                Phỏng vấn, thương lượng và sự nghiệp
              </span>
            </div>
          </div>
          <span className="shrink-0 rounded-full bg-stone-border px-2.5 py-0.5 font-mono text-xs font-medium tabular-nums text-ink-secondary">
            100
          </span>
        </button>

        <button
          type="button"
          role="tab"
          aria-selected="false"
          disabled
          aria-disabled="true"
          title="Sắp ra mắt ở Phase 2"
          className="flex h-full cursor-not-allowed items-center justify-between gap-3 rounded-xl border border-stone-border bg-surface-low p-4 text-left opacity-70"
        >
          <div className="flex min-w-0 items-center gap-3">
            <div className="flex size-10 shrink-0 items-center justify-center rounded-full bg-stone-border text-ink-secondary">
              <ClipboardCheck className="size-5" aria-hidden="true" />
            </div>
            <div className="min-w-0">
              <span className="block text-[15px] font-semibold text-ink-primary">
                IELTS
              </span>
              <span className="block text-xs text-ink-secondary">
                Bài thi phòng thi cùng Luka
              </span>
            </div>
          </div>
        </button>
      </div>

      <div className="flex flex-col gap-3">
        <h2 className="text-xs font-semibold uppercase tracking-wider text-ink-secondary">
          Chọn chủ đề để luyện
        </h2>

        {isLoading ? (
          <div className="grid grid-cols-1 gap-2.5 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-7">
            {[1, 2, 3, 4, 5, 6, 7].map((item) => (
              <div
                key={item}
                className="h-32 animate-pulse rounded-xl border border-stone-border bg-surface-card p-3"
              />
            ))}
          </div>
        ) : (
          <div
            className={cn(
              'grid grid-cols-1 items-stretch gap-2.5 sm:grid-cols-2 md:grid-cols-3',
              topics.length >= 3 ? 'lg:grid-cols-7' : 'lg:grid-cols-6',
            )}
          >
            {topics.map((topic) => {
              const isSelected = topic.slug === selectedSlug;
              const completed =
                isAuthenticated && isLearnerTopic(topic)
                  ? topic.completedLessons
                  : 0;
              const progressPct =
                topic.totalLessons > 0
                  ? Math.round((completed / topic.totalLessons) * 100)
                  : 0;

              return (
                <button
                  key={topic.id}
                  type="button"
                  onClick={() => onSelectTopic(topic.slug)}
                  aria-pressed={isSelected}
                  data-testid={`topic-card-${topic.slug}`}
                  className={cn(
                    'flex h-full flex-col justify-between gap-3 rounded-xl p-3 text-left transition-colors',
                    isSelected
                      ? 'border-2 border-teal-brand bg-teal-tint/35 hover:bg-teal-tint/50'
                      : 'border border-stone-border bg-surface-card hover:bg-surface-low',
                  )}
                >
                  <div className="flex w-full items-center justify-between">
                    <span className="inline-flex size-7 items-center justify-center rounded-full border border-teal-brand/35 bg-teal-tint/70 text-[11px] font-semibold text-teal-ink">
                      {topic.proficiencyLevel}
                    </span>
                    {isSelected && (
                      <MapPin
                        className="size-4 text-teal-brand"
                        aria-hidden="true"
                      />
                    )}
                  </div>

                  <div className="flex flex-col gap-2">
                    <h3 className="text-xs font-semibold leading-snug text-ink-primary">
                      {topic.titleNative}
                    </h3>
                    {isAuthenticated && isLearnerTopic(topic) ? (
                      <div className="flex items-center gap-2">
                        <div className="h-1.5 flex-1 overflow-hidden rounded-full bg-stone-border">
                          <div
                            className="h-full rounded-full bg-teal-brand transition-all duration-300"
                            style={{ width: `${progressPct}%` }}
                          />
                        </div>
                        <span className="shrink-0 font-mono text-[11px] tabular-nums text-ink-secondary">
                          {topic.completedLessons}/{topic.totalLessons}
                        </span>
                      </div>
                    ) : (
                      <span className="font-mono text-[11px] tabular-nums text-ink-secondary">
                        {topic.totalLessons} bài
                      </span>
                    )}
                  </div>
                </button>
              );
            })}

            {SHOWCASE_CARDS.map((card) => (
              <button
                key={card.level}
                type="button"
                disabled
                aria-disabled="true"
                title={`Trình độ ${card.level} sắp ra mắt`}
                className="flex h-full cursor-not-allowed flex-col justify-between gap-3 rounded-xl border border-stone-border bg-surface-card p-3 text-left opacity-65"
              >
                <div className="flex w-full items-center justify-between">
                  <span
                    className={cn(
                      'inline-flex size-7 items-center justify-center rounded-full border text-[11px] font-semibold',
                      card.badgeClass,
                    )}
                  >
                    {card.level}
                  </span>
                </div>

                <div className="flex flex-col gap-2">
                  <h3 className="text-xs font-semibold leading-snug text-ink-primary">
                    {card.title}
                  </h3>
                  {isAuthenticated ? (
                    <div className="flex items-center gap-2">
                      <div className="h-1.5 flex-1 rounded-full bg-stone-border" />
                      <span className="shrink-0 font-mono text-[11px] tabular-nums text-ink-secondary">
                        {card.count}
                      </span>
                    </div>
                  ) : (
                    <span className="font-mono text-[11px] tabular-nums text-ink-secondary">
                      {card.totalLessons} bài
                    </span>
                  )}
                </div>
              </button>
            ))}
          </div>
        )}
      </div>
    </section>
  );
};
