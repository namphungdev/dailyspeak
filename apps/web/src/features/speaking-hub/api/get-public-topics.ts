import {
  keepPreviousData,
  queryOptions,
  useQuery,
} from '@tanstack/react-query';

import { api } from '@/lib/api-client';
import type { components } from '@/types/openapi.generated';

type PublicTopicSummary = components['schemas']['PublicTopicSummary'];
type PublicTopicDetail = components['schemas']['PublicTopicDetail'];
type SpeakingTrack = components['schemas']['SpeakingTrack'];

export type SpeakingTopicQueryParams = {
  targetLang?: string;
  nativeLang?: string;
  track?: SpeakingTrack;
};

const PUBLIC_STALE_TIME_MS = 10 * 60_000;
const PUBLIC_GC_TIME_MS = 30 * 60_000;

export const speakingHubKeys = {
  all: ['speaking-hub'] as const,
  publicScope: () => [...speakingHubKeys.all, 'public'] as const,
  publicTopics: (params: Required<SpeakingTopicQueryParams>) =>
    [...speakingHubKeys.publicScope(), 'topics', params] as const,
  publicTopicDetail: (topicSlug: string) =>
    [...speakingHubKeys.publicScope(), 'topic', topicSlug] as const,
  learnerScope: () => [...speakingHubKeys.all, 'learner'] as const,
  learnerTopics: (params: Required<SpeakingTopicQueryParams>) =>
    [...speakingHubKeys.learnerScope(), 'topics', params] as const,
  learnerRoadmap: (topicSlug: string) =>
    [...speakingHubKeys.learnerScope(), 'roadmap', topicSlug] as const,
  learnerStreak: (timezone: string) =>
    [...speakingHubKeys.learnerScope(), 'streak', timezone] as const,
};

export function normalizeTopicQueryParams(
  params: SpeakingTopicQueryParams = {},
): Required<SpeakingTopicQueryParams> {
  return {
    targetLang: params.targetLang ?? 'en',
    nativeLang: params.nativeLang ?? 'vi',
    track: params.track ?? 'Lessons',
  };
}

export function getPublicTopics(
  params: SpeakingTopicQueryParams = {},
): Promise<PublicTopicSummary[]> {
  const normalized = normalizeTopicQueryParams(params);
  return api.get<unknown, PublicTopicSummary[]>('/speaking/topics', {
    params: normalized,
  });
}

export function getPublicTopicDetail(
  topicSlug: string,
): Promise<PublicTopicDetail> {
  return api.get<unknown, PublicTopicDetail>(`/speaking/topics/${topicSlug}`);
}

export function getPublicTopicsQueryOptions(
  params: SpeakingTopicQueryParams = {},
) {
  const normalized = normalizeTopicQueryParams(params);
  return queryOptions({
    queryKey: speakingHubKeys.publicTopics(normalized),
    queryFn: () => getPublicTopics(normalized),
    staleTime: PUBLIC_STALE_TIME_MS,
    gcTime: PUBLIC_GC_TIME_MS,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    placeholderData: keepPreviousData,
  });
}

export function getPublicTopicDetailQueryOptions(topicSlug: string) {
  return queryOptions({
    queryKey: speakingHubKeys.publicTopicDetail(topicSlug),
    queryFn: () => getPublicTopicDetail(topicSlug),
    staleTime: PUBLIC_STALE_TIME_MS,
    gcTime: PUBLIC_GC_TIME_MS,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    placeholderData: keepPreviousData,
  });
}

export function usePublicTopics({
  targetLang = 'en',
  nativeLang = 'vi',
  track = 'Lessons',
  enabled = true,
}: SpeakingTopicQueryParams & { enabled?: boolean }) {
  return useQuery({
    ...getPublicTopicsQueryOptions({ targetLang, nativeLang, track }),
    enabled,
  });
}

export function usePublicTopicDetail({
  topicSlug,
  enabled = true,
}: {
  topicSlug: string;
  enabled?: boolean;
}) {
  return useQuery({
    ...getPublicTopicDetailQueryOptions(topicSlug),
    enabled: enabled && Boolean(topicSlug),
  });
}
