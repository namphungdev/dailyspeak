import { HttpResponse, http } from 'msw';

import { env } from '@/config/env';
import type { components } from '@/types/openapi.generated';

import { networkDelay, requireAuth } from '../utils';

type PublicTopicSummary = components['schemas']['PublicTopicSummary'];
type PublicLessonSummary = components['schemas']['PublicLessonSummary'];
type PublicTopicListResponse = components['schemas']['PublicTopicListResponse'];
type PublicTopicDetailResponse =
  components['schemas']['PublicTopicDetailResponse'];
type LearnerTopicSummary = components['schemas']['LearnerTopicSummary'];
type LearnerRoadmapLesson = components['schemas']['LearnerRoadmapLesson'];
type LearnerTopicListResponse =
  components['schemas']['LearnerTopicListResponse'];
type LearnerTopicRoadmapResponse =
  components['schemas']['LearnerTopicRoadmapResponse'];
type LearnerStreakSummary = components['schemas']['LearnerStreakSummary'];
type WeeklyStreakDay = components['schemas']['WeeklyStreakDay'];
type LearnerStreakResponse = components['schemas']['LearnerStreakResponse'];
type BaseErrorResponse = components['schemas']['BaseErrorResponse'];

type SeededTopic = {
  topic: PublicTopicSummary;
  lessons: PublicLessonSummary[];
};

const SEEDED_TOPICS: SeededTopic[] = [
  {
    topic: {
      id: '11111111-1111-4111-8111-111111111101',
      slug: 'daily-greetings',
      targetLanguageCode: 'en',
      nativeLanguageCode: 'vi',
      speechLocale: 'en-US',
      titleTarget: 'Daily Greetings & Small Talk',
      titleNative: 'Chào hỏi & Trò chuyện hàng ngày',
      descriptionTarget:
        'Start natural conversations with friends, neighbors, and coworkers.',
      descriptionNative:
        'Bắt đầu hội thoại tự nhiên với bạn bè, hàng xóm và đồng nghiệp.',
      proficiencyLevel: 'A1',
      track: 'Lessons',
      sortOrder: 1,
      totalLessons: 6,
    },
    lessons: [
      {
        id: '22222222-2222-4222-8222-222222222101',
        slug: 'morning-greetings',
        titleTarget: 'Saying Hello in the Morning',
        titleNative: 'Chào buổi sáng tự nhiên',
        descriptionTarget:
          'Greet coworkers and ask how their morning is going.',
        descriptionNative:
          'Chào đồng nghiệp và hỏi thăm buổi sáng của họ thế nào.',
        categoryTag: 'Giao tiếp cơ bản',
        sortOrder: 1,
        estimatedMinutes: 6,
      },
      {
        id: '22222222-2222-4222-8222-222222222102',
        slug: 'introducing-yourself',
        titleTarget: 'Introducing Yourself Simply',
        titleNative: 'Tự giới thiệu bản thân ngắn gọn',
        descriptionTarget: 'Share your name, hometown, and what you do.',
        descriptionNative: 'Chia sẻ tên, quê quán và công việc hiện tại.',
        categoryTag: 'Làm quen',
        sortOrder: 2,
        estimatedMinutes: 7,
      },
      {
        id: '22222222-2222-4222-8222-222222222103',
        slug: 'asking-about-day',
        titleTarget: 'Asking About Someone’s Day',
        titleNative: 'Hỏi thăm một ngày của người khác',
        descriptionTarget: 'Keep a friendly chat going with simple follow-ups.',
        descriptionNative:
          'Duy trì cuộc trò chuyện thân thiện với câu hỏi nối.',
        categoryTag: 'Hỏi thăm',
        sortOrder: 3,
        estimatedMinutes: 6,
      },
      {
        id: '22222222-2222-4222-8222-222222222104',
        slug: 'talking-about-weather',
        titleTarget: 'Small Talk About the Weather',
        titleNative: 'Trò chuyện về thời tiết',
        descriptionTarget:
          'Comment on sunny, rainy, or cool weather naturally.',
        descriptionNative: 'Nhận xét tự nhiên về trời nắng, mưa hoặc mát mẻ.',
        categoryTag: 'Xã giao',
        sortOrder: 4,
        estimatedMinutes: 5,
      },
      {
        id: '22222222-2222-4222-8222-222222222105',
        slug: 'weekend-plans',
        titleTarget: 'Sharing Weekend Plans',
        titleNative: 'Kể về kế hoạch cuối tuần',
        descriptionTarget: 'Talk about relaxing activities and simple plans.',
        descriptionNative:
          'Nói về các hoạt động thư giãn và dự định cuối tuần.',
        categoryTag: 'Đời sống',
        sortOrder: 5,
        estimatedMinutes: 7,
      },
      {
        id: '22222222-2222-4222-8222-222222222106',
        slug: 'saying-goodbye-warmly',
        titleTarget: 'Saying Goodbye Warmly',
        titleNative: 'Chào tạm biệt lịch sự',
        descriptionTarget:
          'Wrap up a conversation and suggest catching up soon.',
        descriptionNative: 'Kết thúc cuộc trò chuyện và hẹn gặp lại.',
        categoryTag: 'Kết thúc hội thoại',
        sortOrder: 6,
        estimatedMinutes: 5,
      },
    ],
  },
];

const completedLessonsByUser = new Map<string, Set<string>>();
const streakByUser = new Map<string, LearnerStreakSummary>();

export function resetSpeakingHubMockState() {
  completedLessonsByUser.clear();
  streakByUser.clear();
}

export function seedMockCompletedLessons(
  userId: string,
  lessonSlugs: string[],
) {
  completedLessonsByUser.set(userId, new Set(lessonSlugs));
}

export function seedMockUserStreak(
  userId: string,
  streak: LearnerStreakSummary,
) {
  streakByUser.set(userId, streak);
}

function resolveValidTimeZone(rawTimeZone: string | null): string {
  if (!rawTimeZone || !rawTimeZone.trim()) {
    return 'UTC';
  }
  try {
    Intl.DateTimeFormat(undefined, { timeZone: rawTimeZone });
    return rawTimeZone;
  } catch {
    return 'UTC';
  }
}

export function buildWeeklyActivity(
  resolvedTimezone: string,
  completedLocalDates: ReadonlySet<string> = new Set(),
  now: Date = new Date(),
): WeeklyStreakDay[] {
  const localToday = new Intl.DateTimeFormat('en-CA', {
    timeZone: resolvedTimezone,
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(now);

  const [year, month, day] = localToday.split('-').map(Number);
  const utcDate = new Date(Date.UTC(year, month - 1, day));
  const jsDay = utcDate.getUTCDay(); // 0 (Sun) .. 6 (Sat)
  const isoOffset = jsDay === 0 ? 6 : jsDay - 1; // 0 (Mon) .. 6 (Sun)
  const mondayMs = utcDate.getTime() - isoOffset * 86_400_000;

  return Array.from({ length: 7 }, (_, idx) => {
    const slotDate = new Date(mondayMs + idx * 86_400_000);
    const localDate = slotDate.toISOString().slice(0, 10);
    return {
      dayOfWeek: idx + 1,
      localDate,
      isToday: localDate === localToday,
      hasCompleted: completedLocalDates.has(localDate),
    };
  });
}

function filterTopics(requestUrl: string): SeededTopic[] {
  const url = new URL(requestUrl);
  const level = url.searchParams.get('level');
  const targetLang = url.searchParams.get('targetLang');
  const nativeLang = url.searchParams.get('nativeLang');
  const track = url.searchParams.get('track');

  return SEEDED_TOPICS.filter(({ topic }) => {
    if (level && level !== 'All' && topic.proficiencyLevel !== level) {
      return false;
    }
    if (targetLang && topic.targetLanguageCode !== targetLang) {
      return false;
    }
    if (nativeLang && topic.nativeLanguageCode !== nativeLang) {
      return false;
    }
    if (track && topic.track !== track) {
      return false;
    }
    return true;
  }).sort((a, b) => a.topic.sortOrder - b.topic.sortOrder);
}

function buildLearnerTopicData(
  seeded: SeededTopic,
  completedSet: Set<string>,
): {
  summary: LearnerTopicSummary;
  roadmapLessons: LearnerRoadmapLesson[];
} {
  const sortedLessons = [...seeded.lessons].sort(
    (a, b) => a.sortOrder - b.sortOrder,
  );
  let foundCurrent = false;
  let completedCount = 0;
  let currentLessonSlug: string | null = null;

  const roadmapLessons: LearnerRoadmapLesson[] = sortedLessons.map(
    (lesson, index) => {
      const prevCompleted =
        index === 0 || completedSet.has(sortedLessons[index - 1].slug);
      const isCompleted = completedSet.has(lesson.slug) && prevCompleted;

      if (isCompleted) {
        completedCount += 1;
        return {
          ...lesson,
          status: 'Completed',
          completedAtUtc: '2026-12-28T10:00:00.000Z',
        };
      }

      if (!foundCurrent && prevCompleted) {
        foundCurrent = true;
        currentLessonSlug = lesson.slug;
        return {
          ...lesson,
          status: 'Current',
          completedAtUtc: null,
        };
      }

      return {
        ...lesson,
        status: 'Locked',
        completedAtUtc: null,
      };
    },
  );

  const isTopicCompleted =
    sortedLessons.length > 0 && completedCount === sortedLessons.length;

  return {
    summary: {
      ...seeded.topic,
      completedLessons: completedCount,
      currentLessonSlug,
      isTopicCompleted,
    },
    roadmapLessons,
  };
}

export const speakingHubHandlers = [
  http.get(`${env.API_URL}/speaking/topics`, async ({ request }) => {
    await networkDelay();
    const filtered = filterTopics(request.url).map((item) => item.topic);
    const body: PublicTopicListResponse = {
      code: 200,
      data: filtered,
      error: null,
    };
    return HttpResponse.json(body, { status: 200 });
  }),

  http.get(`${env.API_URL}/speaking/topics/:topicSlug`, async ({ params }) => {
    await networkDelay();
    const found = SEEDED_TOPICS.find(
      (item) => item.topic.slug === params.topicSlug,
    );
    if (!found) {
      const errorBody: BaseErrorResponse = {
        code: 404,
        data: null,
        error: 'Không tìm thấy chủ đề',
      };
      return HttpResponse.json(errorBody, { status: 404 });
    }

    const body: PublicTopicDetailResponse = {
      code: 200,
      data: {
        topic: found.topic,
        lessons: [...found.lessons].sort((a, b) => a.sortOrder - b.sortOrder),
      },
      error: null,
    };
    return HttpResponse.json(body, { status: 200 });
  }),

  http.get(
    `${env.API_URL}/speaking/me/topics`,
    async ({ cookies, request }) => {
      await networkDelay();
      const { user } = requireAuth(cookies, request);
      if (!user) {
        const errorBody: BaseErrorResponse = {
          code: 401,
          data: null,
          error: 'Unauthorized',
        };
        return HttpResponse.json(errorBody, { status: 401 });
      }

      const completedSet = completedLessonsByUser.get(user.id) ?? new Set();
      const summaries = filterTopics(request.url).map(
        (seeded) => buildLearnerTopicData(seeded, completedSet).summary,
      );

      const body: LearnerTopicListResponse = {
        code: 200,
        data: summaries,
        error: null,
      };
      return HttpResponse.json(body, { status: 200 });
    },
  ),

  http.get(
    `${env.API_URL}/speaking/me/topics/:topicSlug/roadmap`,
    async ({ cookies, params, request }) => {
      await networkDelay();
      const { user } = requireAuth(cookies, request);
      if (!user) {
        const errorBody: BaseErrorResponse = {
          code: 401,
          data: null,
          error: 'Unauthorized',
        };
        return HttpResponse.json(errorBody, { status: 401 });
      }

      const found = SEEDED_TOPICS.find(
        (item) => item.topic.slug === params.topicSlug,
      );
      if (!found) {
        const errorBody: BaseErrorResponse = {
          code: 404,
          data: null,
          error: 'Không tìm thấy chủ đề',
        };
        return HttpResponse.json(errorBody, { status: 404 });
      }

      const completedSet = completedLessonsByUser.get(user.id) ?? new Set();
      const { summary, roadmapLessons } = buildLearnerTopicData(
        found,
        completedSet,
      );

      const body: LearnerTopicRoadmapResponse = {
        code: 200,
        data: {
          topic: summary,
          lessons: roadmapLessons,
          isTopicCompleted: summary.isTopicCompleted,
        },
        error: null,
      };
      return HttpResponse.json(body, { status: 200 });
    },
  ),

  http.get(
    `${env.API_URL}/speaking/me/streak`,
    async ({ cookies, request }) => {
      await networkDelay();
      const { user } = requireAuth(cookies, request);
      if (!user) {
        const errorBody: BaseErrorResponse = {
          code: 401,
          data: null,
          error: 'Unauthorized',
        };
        return HttpResponse.json(errorBody, { status: 401 });
      }

      const url = new URL(request.url);
      const resolvedTimezone = resolveValidTimeZone(
        url.searchParams.get('timezone'),
      );

      const seededStreak = streakByUser.get(user.id);
      const streak: LearnerStreakSummary = seededStreak
        ? {
            ...seededStreak,
            resolvedTimezone,
            weeklyActivity:
              seededStreak.weeklyActivity ??
              buildWeeklyActivity(resolvedTimezone),
          }
        : {
            streakDays: 0,
            status: 'Zero',
            completedToday: false,
            resolvedTimezone,
            lastCompletedAtUtc: null,
            weeklyActivity: buildWeeklyActivity(resolvedTimezone),
          };

      const body: LearnerStreakResponse = {
        code: 200,
        data: streak,
        error: null,
      };
      return HttpResponse.json(body, { status: 200 });
    },
  ),
];
