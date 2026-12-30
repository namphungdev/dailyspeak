import {
  keepPreviousData,
  queryOptions,
  useQuery,
  useQueryClient,
} from '@tanstack/react-query';
import { useEffect } from 'react';

import { api } from '@/lib/api-client';
import type { components } from '@/types/openapi.generated';

import {
  getPublicTopicDetailQueryOptions,
  normalizeTopicQueryParams,
  speakingHubKeys,
  type SpeakingTopicQueryParams,
} from './get-public-topics';

type LearnerTopicSummary = components['schemas']['LearnerTopicSummary'];
type LearnerTopicRoadmap = components['schemas']['LearnerTopicRoadmap'];

const LEARNER_STALE_TIME_MS = 5 * 60_000;
const LEARNER_GC_TIME_MS = 15 * 60_000;
export const MAX_PREFETCH_TOPICS = 5;

export function getLearnerTopics(
  params: SpeakingTopicQueryParams = {},
): Promise<LearnerTopicSummary[]> {
  const normalized = normalizeTopicQueryParams(params);
  return api.get<unknown, LearnerTopicSummary[]>('/speaking/me/topics', {
    params: normalized,
  });
}

export function getLearnerTopicRoadmap(
  topicSlug: string,
): Promise<LearnerTopicRoadmap> {
  return api.get<unknown, LearnerTopicRoadmap>(
    `/speaking/me/topics/${topicSlug}/roadmap`,
  );
}

export function getLearnerTopicsQueryOptions(
  params: SpeakingTopicQueryParams = {},
) {
  const normalized = normalizeTopicQueryParams(params);
  return queryOptions({
    queryKey: speakingHubKeys.learnerTopics(normalized),
    queryFn: () => getLearnerTopics(normalized),
    staleTime: LEARNER_STALE_TIME_MS,
    gcTime: LEARNER_GC_TIME_MS,
    refetchOnWindowFocus: true,
    refetchOnMount: true,
    placeholderData: keepPreviousData,
  });
}

export function getLearnerTopicRoadmapQueryOptions(topicSlug: string) {
  return queryOptions({
    queryKey: speakingHubKeys.learnerRoadmap(topicSlug),
    queryFn: () => getLearnerTopicRoadmap(topicSlug),
    staleTime: LEARNER_STALE_TIME_MS,
    gcTime: LEARNER_GC_TIME_MS,
    refetchOnWindowFocus: true,
    refetchOnMount: true,
    placeholderData: keepPreviousData,
  });
}

export function useLearnerTopics({
  targetLang = 'en',
  nativeLang = 'vi',
  track = 'Lessons',
  enabled = true,
}: SpeakingTopicQueryParams & { enabled?: boolean }) {
  return useQuery({
    ...getLearnerTopicsQueryOptions({ targetLang, nativeLang, track }),
    enabled,
  });
}

export function useLearnerTopicRoadmap({
  topicSlug,
  enabled = true,
}: {
  topicSlug: string;
  enabled?: boolean;
}) {
  return useQuery({
    ...getLearnerTopicRoadmapQueryOptions(topicSlug),
    enabled: enabled && Boolean(topicSlug),
  });
}

export function usePrefetchTopicRoadmaps({
  topicSlugs,
  activeTopicSlug,
  isAuthenticated,
}: {
  topicSlugs: string[];
  activeTopicSlug: string | null;
  isAuthenticated: boolean;
}) {
  const queryClient = useQueryClient();

  useEffect(() => {
    if (topicSlugs.length === 0) {
      return;
    }

    const targets = topicSlugs
      .filter((slug) => slug && slug !== activeTopicSlug)
      .slice(0, MAX_PREFETCH_TOPICS);

    for (const slug of targets) {
      if (isAuthenticated) {
        void queryClient.prefetchQuery(
          getLearnerTopicRoadmapQueryOptions(slug),
        );
      } else {
        void queryClient.prefetchQuery(getPublicTopicDetailQueryOptions(slug));
      }
    }
  }, [queryClient, topicSlugs, activeTopicSlug, isAuthenticated]);
}
