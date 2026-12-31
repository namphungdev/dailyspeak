import { keepPreviousData, useQuery } from '@tanstack/react-query';

import { api } from '@/lib/api-client';
import type { components } from '@/types/openapi.generated';

import { speakingHubKeys } from './get-public-topics';

type LearnerStreakSummary = components['schemas']['LearnerStreakSummary'];

const STREAK_STALE_TIME_MS = 2 * 60_000;
const STREAK_GC_TIME_MS = 15 * 60_000;

export function getLearnerStreak(
  timezone: string,
): Promise<LearnerStreakSummary> {
  return api.get<unknown, LearnerStreakSummary>('/speaking/me/streak', {
    params: { timezone },
  });
}

export function useLearnerStreak({
  timezone,
  enabled = true,
}: {
  timezone: string;
  enabled?: boolean;
}) {
  return useQuery({
    queryKey: speakingHubKeys.learnerStreak(timezone),
    queryFn: () => getLearnerStreak(timezone),
    enabled,
    staleTime: STREAK_STALE_TIME_MS,
    gcTime: STREAK_GC_TIME_MS,
    refetchOnWindowFocus: true,
    refetchOnMount: true,
    placeholderData: keepPreviousData,
  });
}
