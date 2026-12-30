import { ArrowLeft, LogIn, RotateCw } from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';

import {
  useLearnerTopicRoadmap,
  useLearnerTopics,
  usePrefetchTopicRoadmaps,
} from '../api/get-learner-topics';
import {
  usePublicTopicDetail,
  usePublicTopics,
} from '../api/get-public-topics';

import { LessonRoadmap } from './lesson-roadmap';
import { TopicSelectorStrip } from './topic-selector-strip';
import { TopicSummaryRail } from './topic-summary-rail';

const SELECTED_TOPIC_STORAGE_KEY =
  'dailyspeak:speaking-hub:selected-topic-slug';

function readStoredTopicSlug(): string | null {
  try {
    if (typeof window === 'undefined') {
      return null;
    }
    return window.localStorage.getItem(SELECTED_TOPIC_STORAGE_KEY);
  } catch {
    return null;
  }
}

function writeStoredTopicSlug(slug: string): void {
  try {
    if (typeof window === 'undefined') {
      return;
    }
    window.localStorage.setItem(SELECTED_TOPIC_STORAGE_KEY, slug);
  } catch {
    // Ignore storage quota or privacy-mode errors
  }
}

export type SpeakingHubViewProps = {
  isAuthenticated: boolean;
  onRequireAuth: (mode?: 'login' | 'register') => void;
  onNavigateToLesson: (lessonSlug: string) => void;
};

export const SpeakingHubView = ({
  isAuthenticated,
  onRequireAuth,
  onNavigateToLesson,
}: SpeakingHubViewProps) => {
  const [selectedTopicSlug, setSelectedTopicSlug] = useState<string | null>(
    () => readStoredTopicSlug(),
  );
  const [mobileStep, setMobileStep] = useState<'topics' | 'roadmap'>('topics');

  const publicTopicsQuery = usePublicTopics({
    enabled: !isAuthenticated,
  });

  const learnerTopicsQuery = useLearnerTopics({
    enabled: isAuthenticated,
  });

  const topicsQuery = isAuthenticated ? learnerTopicsQuery : publicTopicsQuery;
  const topics = useMemo(() => topicsQuery.data ?? [], [topicsQuery.data]);
  const topicSlugs = useMemo(() => topics.map((item) => item.slug), [topics]);

  const activeTopicSlug = useMemo(() => {
    if (topics.length === 0) {
      return null;
    }
    if (
      selectedTopicSlug &&
      topics.some((item) => item.slug === selectedTopicSlug)
    ) {
      return selectedTopicSlug;
    }
    return topics[0].slug;
  }, [topics, selectedTopicSlug]);

  useEffect(() => {
    if (activeTopicSlug && activeTopicSlug !== selectedTopicSlug) {
      setSelectedTopicSlug(activeTopicSlug);
      writeStoredTopicSlug(activeTopicSlug);
    }
  }, [activeTopicSlug, selectedTopicSlug]);

  usePrefetchTopicRoadmaps({
    topicSlugs,
    activeTopicSlug,
    isAuthenticated,
  });

  const publicDetailQuery = usePublicTopicDetail({
    topicSlug: activeTopicSlug ?? '',
    enabled: !isAuthenticated && Boolean(activeTopicSlug),
  });

  const learnerRoadmapQuery = useLearnerTopicRoadmap({
    topicSlug: activeTopicSlug ?? '',
    enabled: isAuthenticated && Boolean(activeTopicSlug),
  });

  const detailQuery = isAuthenticated ? learnerRoadmapQuery : publicDetailQuery;

  const isInitialLoading = !topicsQuery.data && topicsQuery.isLoading;
  const isDetailLoading =
    !isInitialLoading && !detailQuery.data && detailQuery.isLoading;

  const handleSelectTopic = (slug: string) => {
    setSelectedTopicSlug(slug);
    writeStoredTopicSlug(slug);
    setMobileStep('roadmap');
  };

  if (topicsQuery.isError) {
    return (
      <div
        role="alert"
        className="mx-auto max-w-[1060px] rounded-xl border border-error-red/30 bg-error-tint/50 p-6"
      >
        <p className="text-sm font-semibold text-error-ink">
          Không thể tải danh sách chủ đề luyện nói.
        </p>
        <button
          type="button"
          onClick={() => topicsQuery.refetch()}
          className="mt-3 inline-flex items-center gap-1.5 rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
        >
          <RotateCw className="size-3.5" aria-hidden="true" />
          <span>Thử lại</span>
        </button>
      </div>
    );
  }

  if (!isInitialLoading && topics.length === 0) {
    return (
      <div className="mx-auto max-w-[1060px] rounded-xl border border-dashed border-stone-border bg-surface-card p-8 text-center">
        <h2 className="font-display text-lg font-bold text-ink-primary">
          Chưa có chủ đề luyện nói
        </h2>
        <p className="mt-1 text-sm text-ink-secondary">
          Danh sách chủ đề hiện đang trống. Vui lòng tải lại trang để thử lại.
        </p>
        <button
          type="button"
          onClick={() => topicsQuery.refetch()}
          className="mt-4 inline-flex items-center gap-1.5 rounded-full bg-teal-brand px-4 py-2 text-xs font-semibold text-white shadow-sm transition hover:brightness-95"
        >
          <RotateCw className="size-3.5" aria-hidden="true" />
          <span>Tải lại</span>
        </button>
      </div>
    );
  }

  const activeDetailTopic =
    detailQuery.data?.topic ??
    topics.find((item) => item.slug === activeTopicSlug);
  const activeLessons = detailQuery.data?.lessons ?? [];
  const isTopicCompleted =
    isAuthenticated && learnerRoadmapQuery.data
      ? learnerRoadmapQuery.data.isTopicCompleted
      : false;

  return (
    <div className="mx-auto max-w-[1060px] space-y-6">
      <div className={mobileStep === 'roadmap' ? 'hidden md:block' : 'block'}>
        {!isAuthenticated && (
          <div className="mb-4 flex items-center justify-between gap-3 rounded-xl border border-stone-border bg-surface-card p-3.5 md:hidden">
            <span className="text-xs font-semibold text-ink-primary">
              Đăng nhập để lưu tiến độ &amp; giữ chuỗi
            </span>
            <button
              type="button"
              onClick={() => onRequireAuth('login')}
              className="inline-flex shrink-0 items-center gap-1 rounded-full bg-teal-brand px-3 py-1.5 text-xs font-semibold text-white"
            >
              <LogIn className="size-3.5" aria-hidden="true" />
              <span>Đăng nhập</span>
            </button>
          </div>
        )}

        <TopicSelectorStrip
          topics={topics}
          selectedSlug={activeTopicSlug}
          isAuthenticated={isAuthenticated}
          isLoading={isInitialLoading}
          onSelectTopic={handleSelectTopic}
        />
      </div>

      <div className={mobileStep === 'topics' ? 'hidden md:block' : 'block'}>
        <div className="mb-4 md:hidden">
          <button
            type="button"
            onClick={() => setMobileStep('topics')}
            className="inline-flex items-center gap-1.5 rounded-full border border-stone-border bg-surface-card px-3.5 py-1.5 text-xs font-semibold text-ink-primary"
          >
            <ArrowLeft className="size-3.5" aria-hidden="true" />
            <span>Quay lại chủ đề</span>
          </button>
        </div>

        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="lg:col-span-8">
            <LessonRoadmap
              topic={activeDetailTopic}
              lessons={activeLessons}
              isTopicCompleted={isTopicCompleted}
              isAuthenticated={isAuthenticated}
              isLoading={isInitialLoading || isDetailLoading}
              errorMessage={
                detailQuery.isError
                  ? 'Không thể tải lộ trình bài học. Vui lòng thử lại.'
                  : null
              }
              onRetry={() => detailQuery.refetch()}
              onRequireAuth={onRequireAuth}
              onNavigateToLesson={onNavigateToLesson}
            />
          </div>

          <div className="lg:col-span-4">
            <TopicSummaryRail
              topic={activeDetailTopic}
              lessons={activeLessons}
              isTopicCompleted={isTopicCompleted}
              isAuthenticated={isAuthenticated}
              isLoading={isInitialLoading || isDetailLoading}
              onRequireAuth={onRequireAuth}
              onNavigateToLesson={onNavigateToLesson}
            />
          </div>
        </div>
      </div>
    </div>
  );
};
