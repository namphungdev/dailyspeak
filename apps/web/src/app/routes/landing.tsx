import { useQueryClient } from '@tanstack/react-query';
import { useMemo } from 'react';
import { useNavigate } from 'react-router';

import { SpeakingShell } from '@/app/components/speaking-shell';
import { Head } from '@/components/seo';
import { paths } from '@/config/paths';
import { HomeDashboardView } from '@/features/home/components/home-dashboard-view';
import { useLearnerStreak } from '@/features/speaking-hub/api/get-learner-streak';
import {
  useLearnerTopicRoadmap,
  useLearnerTopics,
} from '@/features/speaking-hub/api/get-learner-topics';
import {
  speakingHubKeys,
  usePublicTopicDetail,
  usePublicTopics,
} from '@/features/speaking-hub/api/get-public-topics';
import { useUser } from '@/lib/auth';
import { getBrowserTimeZone } from '@/utils/timezone';

const SELECTED_TOPIC_STORAGE_KEY =
  'dailyspeak:speaking-hub:selected-topic-slug';

function getLocalDayOfWeek(timezone: string): number {
  const localToday = new Intl.DateTimeFormat('en-CA', {
    timeZone: timezone,
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(new Date());
  const [year, month, day] = localToday.split('-').map(Number);
  const jsDay = new Date(Date.UTC(year, month - 1, day)).getUTCDay();
  return jsDay === 0 ? 7 : jsDay;
}

function readStoredTopicSlug(): string | null {
  if (typeof window === 'undefined') {
    return null;
  }
  try {
    return window.localStorage.getItem(SELECTED_TOPIC_STORAGE_KEY);
  } catch {
    return null;
  }
}

const LandingRoute = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const userQuery = useUser();
  const isAuthenticated = Boolean(userQuery.data);
  const timezone = getBrowserTimeZone();
  const todayDayOfWeek = useMemo(() => getLocalDayOfWeek(timezone), [timezone]);

  const publicTopicsQuery = usePublicTopics({ enabled: !isAuthenticated });
  const firstPublicTopic = useMemo(() => {
    const list = publicTopicsQuery.data ?? [];
    return [...list].sort((a, b) => a.sortOrder - b.sortOrder)[0] ?? null;
  }, [publicTopicsQuery.data]);

  const publicTopicDetailQuery = usePublicTopicDetail({
    topicSlug: firstPublicTopic?.slug ?? '',
    enabled: !isAuthenticated && Boolean(firstPublicTopic?.slug),
  });

  const learnerTopicsQuery = useLearnerTopics({ enabled: isAuthenticated });
  const activeLearnerResolution = useMemo(() => {
    const topics = [...(learnerTopicsQuery.data ?? [])].sort(
      (a, b) => a.sortOrder - b.sortOrder,
    );
    if (topics.length === 0) {
      return { activeTopic: null, allCompleted: false };
    }

    const storedSlug = readStoredTopicSlug();
    const storedTopic = storedSlug
      ? topics.find((t) => t.slug === storedSlug)
      : undefined;

    if (
      storedTopic &&
      !storedTopic.isTopicCompleted &&
      storedTopic.currentLessonSlug
    ) {
      return { activeTopic: storedTopic, allCompleted: false };
    }

    const firstIncomplete = topics.find(
      (t) => !t.isTopicCompleted && Boolean(t.currentLessonSlug),
    );
    if (firstIncomplete) {
      return { activeTopic: firstIncomplete, allCompleted: false };
    }

    return { activeTopic: topics[0], allCompleted: true };
  }, [learnerTopicsQuery.data]);

  const activeTopicSlug = activeLearnerResolution.activeTopic?.slug ?? '';
  const learnerRoadmapQuery = useLearnerTopicRoadmap({
    topicSlug: activeTopicSlug,
    enabled:
      isAuthenticated &&
      Boolean(activeTopicSlug) &&
      !activeLearnerResolution.allCompleted,
  });

  const streakQuery = useLearnerStreak({
    timezone,
    enabled: isAuthenticated,
  });

  const continueCardProps = useMemo(() => {
    if (!isAuthenticated) {
      const firstLesson = [
        ...(publicTopicDetailQuery.data?.lessons ?? []),
      ].sort((a, b) => a.sortOrder - b.sortOrder)[0];
      const isLoading =
        publicTopicsQuery.isLoading ||
        (Boolean(firstPublicTopic?.slug) && publicTopicDetailQuery.isLoading);
      const isError =
        publicTopicsQuery.isError ||
        (Boolean(firstPublicTopic?.slug) && publicTopicDetailQuery.isError);

      return {
        lessonTitle: firstLesson?.titleNative,
        proficiencyLevel: firstPublicTopic?.proficiencyLevel,
        lessonNumber: firstLesson?.sortOrder,
        lessonSlug: firstLesson?.slug,
        progressPercent: 0,
        allCompleted: false,
        isEmpty: !isLoading && !isError && !firstPublicTopic,
        isLoading,
        isError,
        onRetry: () => {
          void queryClient.invalidateQueries({
            queryKey: speakingHubKeys.publicScope(),
          });
        },
      };
    }

    const activeTopic = activeLearnerResolution.activeTopic;
    const roadmapLessons = learnerRoadmapQuery.data?.lessons ?? [];
    const currentLesson =
      roadmapLessons.find(
        (lesson) => lesson.slug === activeTopic?.currentLessonSlug,
      ) ?? roadmapLessons.find((lesson) => lesson.status === 'Current');

    const totalLessons = activeTopic?.totalLessons ?? 0;
    const completedLessons = activeTopic?.completedLessons ?? 0;
    const progressPercent =
      totalLessons > 0
        ? Math.round((completedLessons / totalLessons) * 100)
        : 0;

    const isLoading =
      learnerTopicsQuery.isLoading ||
      (Boolean(activeTopicSlug) &&
        !activeLearnerResolution.allCompleted &&
        learnerRoadmapQuery.isLoading);
    const isError =
      learnerTopicsQuery.isError ||
      (Boolean(activeTopicSlug) &&
        !activeLearnerResolution.allCompleted &&
        learnerRoadmapQuery.isError);

    return {
      lessonTitle: currentLesson?.titleNative,
      proficiencyLevel: activeTopic?.proficiencyLevel,
      lessonNumber: currentLesson?.sortOrder,
      lessonSlug:
        currentLesson?.slug ?? activeTopic?.currentLessonSlug ?? undefined,
      progressPercent,
      allCompleted: activeLearnerResolution.allCompleted,
      isEmpty: !isLoading && !isError && !activeTopic,
      isLoading,
      isError,
      onRetry: () => {
        void queryClient.invalidateQueries({
          queryKey: speakingHubKeys.learnerScope(),
        });
      },
    };
  }, [
    isAuthenticated,
    publicTopicsQuery.isLoading,
    publicTopicsQuery.isError,
    publicTopicDetailQuery.data,
    publicTopicDetailQuery.isLoading,
    publicTopicDetailQuery.isError,
    firstPublicTopic,
    activeLearnerResolution,
    activeTopicSlug,
    learnerTopicsQuery.isLoading,
    learnerTopicsQuery.isError,
    learnerRoadmapQuery.data,
    learnerRoadmapQuery.isLoading,
    learnerRoadmapQuery.isError,
    queryClient,
  ]);

  return (
    <>
      <Head
        title="Trang chủ"
        description="Luyện nói tiếng Anh mỗi ngày cùng Luka giúp bạn tự tin giao tiếp hơn."
      />
      <SpeakingShell>
        {({ isAuthenticated: shellAuth, openAuthModal }) => (
          <HomeDashboardView
            isAuthenticated={shellAuth}
            displayName={userQuery.data?.displayName}
            continueCard={{
              ...continueCardProps,
              onContinueLesson: (lessonSlug) =>
                navigate(paths.speaking.lesson.getHref(lessonSlug)),
              onRequireAuth: () => openAuthModal('login'),
              onBrowseSpeaking: () => navigate(paths.speaking.root.getHref()),
            }}
            streakCard={{
              streak: streakQuery.data,
              isLoading: isAuthenticated && streakQuery.isLoading,
              isError: isAuthenticated && streakQuery.isError,
              onRetry: () => {
                void streakQuery.refetch();
              },
              todayDayOfWeek,
            }}
            onStartLearning={() => navigate(paths.speaking.root.getHref())}
          />
        )}
      </SpeakingShell>
    </>
  );
};

export default LandingRoute;
