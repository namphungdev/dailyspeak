import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { within } from '@testing-library/react';
import { HttpResponse, http } from 'msw';
import { MemoryRouter, Route, Routes } from 'react-router';

import { env } from '@/config/env';
import { queryConfig } from '@/lib/react-query';
import { seedMockCompletedLessons } from '@/testing/mocks/handlers/speaking-hub';
import { server } from '@/testing/mocks/server';
import {
  createUser,
  loginAsUser,
  rtlRender,
  screen,
  userEvent,
  waitFor,
} from '@/testing/test-utils';

import { SpeakingHubView } from '../speaking-hub-view';

const STORAGE_KEY = 'dailyspeak:speaking-hub:selected-topic-slug';

function renderSpeakingHub(
  props: {
    isAuthenticated: boolean;
    onRequireAuth?: (mode?: 'login' | 'register') => void;
    onNavigateToLesson?: (slug: string) => void;
  },
  initialUrl = '/speaking',
) {
  const queryClient = new QueryClient({
    defaultOptions: queryConfig,
  });

  return rtlRender(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={[initialUrl]}>
        <Routes>
          <Route
            path="/speaking"
            element={
              <SpeakingHubView
                isAuthenticated={props.isAuthenticated}
                onRequireAuth={props.onRequireAuth ?? vi.fn()}
                onNavigateToLesson={props.onNavigateToLesson ?? vi.fn()}
              />
            }
          />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

describe('SpeakingHubView', () => {
  beforeEach(() => {
    window.localStorage.removeItem(STORAGE_KEY);
  });

  it('renders 6-region guest preview (no CEFR filter pills, single-card rail, new-learner preview) and opens AuthModal in login mode', async () => {
    const onRequireAuth = vi.fn();
    const onNavigateToLesson = vi.fn();

    renderSpeakingHub({
      isAuthenticated: false,
      onRequireAuth,
      onNavigateToLesson,
    });

    const firstTopicCard = await screen.findByTestId(
      'topic-card-daily-greetings',
    );
    expect(firstTopicCard).toBeInTheDocument();
    expect(firstTopicCard).toHaveTextContent('6 bài');
    expect(screen.getAllByText('80 bài')).toHaveLength(3);
    expect(screen.queryByText('0/80')).not.toBeInTheDocument();
    expect(
      screen.queryByRole('group', { name: /lọc theo trình độ cefr/i }),
    ).not.toBeInTheDocument();

    expect(
      screen.queryByTestId('guest-topic-overview-card'),
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole('button', { name: /tạo tài khoản/i }),
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole('button', { name: /quay lại chủ đề/i }),
    ).not.toBeInTheDocument();

    const onboardingCard = await screen.findByTestId('guest-onboarding-card');
    expect(onboardingCard).toHaveTextContent(/chế độ xem trước/i);
    expect(onboardingCard).toHaveTextContent(
      /đăng nhập để lưu tiến độ & giữ chuỗi/i,
    );
    expect(
      screen.queryByTestId('topic-progress-ratio'),
    ).not.toBeInTheDocument();

    const lesson1 = await screen.findByTestId('lesson-card-morning-greetings');
    const lesson2 = await screen.findByTestId(
      'lesson-card-introducing-yourself',
    );
    expect(lesson1).toHaveAttribute('data-lesson-status', 'Guest');
    expect(lesson2).toHaveAttribute('data-lesson-status', 'Guest');
    expect(lesson2).toHaveTextContent('Đã khoá');

    await userEvent.click(
      screen.getAllByRole('button', { name: /chuyển đến bài này/i })[0],
    );
    expect(onRequireAuth).toHaveBeenCalledWith('login');
    expect(screen.queryByText(/hoàn thành bài trước/i)).not.toBeInTheDocument();
    expect(onNavigateToLesson).not.toHaveBeenCalled();

    const guestLoginBtn = within(onboardingCard).getByRole('button', {
      name: /đăng nhập/i,
    });
    await userEvent.click(guestLoginBtn);
    expect(onRequireAuth).toHaveBeenLastCalledWith('login');
  });

  it('prefetches roadmaps in background, switches topics with 0 duplicate fetches, and persists selection in localStorage without mutating URL', async () => {
    const roadmapFetchCounts = new Map<string, number>();

    server.use(
      http.get(`${env.API_URL}/speaking/topics`, () =>
        HttpResponse.json({
          code: 200,
          data: [
            {
              id: 'topic-daily-greetings',
              slug: 'daily-greetings',
              targetLanguageCode: 'en',
              nativeLanguageCode: 'vi',
              speechLocale: 'en-US',
              titleTarget: 'Daily Greetings',
              titleNative: 'Chào hỏi hằng ngày',
              descriptionTarget: 'Desc',
              descriptionNative: 'Mô tả',
              proficiencyLevel: 'A1',
              track: 'Lessons',
              sortOrder: 1,
              totalLessons: 1,
            },
            {
              id: 'topic-second-topic',
              slug: 'second-topic',
              targetLanguageCode: 'en',
              nativeLanguageCode: 'vi',
              speechLocale: 'en-US',
              titleTarget: 'Second Topic',
              titleNative: 'Chủ đề 2',
              descriptionTarget: 'Desc',
              descriptionNative: 'Mô tả',
              proficiencyLevel: 'A2',
              track: 'Lessons',
              sortOrder: 2,
              totalLessons: 1,
            },
          ],
          error: null,
        }),
      ),
      http.get(`${env.API_URL}/speaking/topics/:topicSlug`, ({ params }) => {
        const slug = String(params.topicSlug);
        roadmapFetchCounts.set(slug, (roadmapFetchCounts.get(slug) ?? 0) + 1);
        return HttpResponse.json({
          code: 200,
          data: {
            topic: {
              id: `topic-${slug}`,
              slug,
              targetLanguageCode: 'en',
              nativeLanguageCode: 'vi',
              speechLocale: 'en-US',
              titleTarget: `Target ${slug}`,
              titleNative: `Chủ đề ${slug}`,
              descriptionTarget: 'Desc',
              descriptionNative: 'Mô tả',
              proficiencyLevel: 'A1',
              track: 'Lessons',
              sortOrder: 1,
              totalLessons: 1,
            },
            lessons: [
              {
                id: `lesson-${slug}-1`,
                slug: `${slug}-lesson-1`,
                titleTarget: 'Lesson 1',
                titleNative: `Bài đầu ${slug}`,
                descriptionTarget: 'Lesson desc',
                descriptionNative: 'Mô tả bài',
                categoryTag: 'Giao tiếp',
                sortOrder: 1,
                estimatedMinutes: 5,
              },
            ],
          },
          error: null,
        });
      }),
    );

    const view = renderSpeakingHub({ isAuthenticated: false });

    expect(
      await screen.findByTestId('lesson-card-daily-greetings-lesson-1'),
    ).toBeInTheDocument();

    await waitFor(() => {
      expect(roadmapFetchCounts.get('second-topic')).toBe(1);
    });

    await userEvent.click(screen.getByTestId('topic-card-second-topic'));
    expect(
      await screen.findByTestId('lesson-card-second-topic-lesson-1'),
    ).toBeInTheDocument();
    expect(window.localStorage.getItem(STORAGE_KEY)).toBe('second-topic');
    expect(window.location.search).toBe('');

    await userEvent.click(screen.getByTestId('topic-card-daily-greetings'));
    expect(
      await screen.findByTestId('lesson-card-daily-greetings-lesson-1'),
    ).toBeInTheDocument();
    expect(roadmapFetchCounts.get('daily-greetings')).toBe(1);
    expect(roadmapFetchCounts.get('second-topic')).toBe(1);

    view.unmount();
    window.localStorage.setItem(STORAGE_KEY, 'second-topic');
    renderSpeakingHub({ isAuthenticated: false });
    expect(
      await screen.findByTestId('lesson-card-second-topic-lesson-1'),
    ).toBeInTheDocument();
  });

  it('falls back to first topic when stored localStorage slug is stale', async () => {
    window.localStorage.setItem(STORAGE_KEY, 'stale-removed-topic');

    renderSpeakingHub({ isAuthenticated: false });

    expect(
      await screen.findByTestId('lesson-card-morning-greetings'),
    ).toBeInTheDocument();
    expect(window.localStorage.getItem(STORAGE_KEY)).toBe('daily-greetings');
  });

  it('shows sequential unlock states, blocks locked lessons with hint, and navigates on unlocked lessons', async () => {
    const user = await createUser({});
    await loginAsUser(user);
    seedMockCompletedLessons(user.id, ['morning-greetings']);

    const onRequireAuth = vi.fn();
    const onNavigateToLesson = vi.fn();

    renderSpeakingHub({
      isAuthenticated: true,
      onRequireAuth,
      onNavigateToLesson,
    });

    expect(await screen.findByTestId('topic-progress-ratio')).toHaveTextContent(
      'Đã xong 1/6 bài',
    );
    expect(screen.getAllByText('0/80')).toHaveLength(3);

    const lesson1 = screen.getByTestId('lesson-card-morning-greetings');
    const lesson2 = screen.getByTestId('lesson-card-introducing-yourself');
    const lesson3 = screen.getByTestId('lesson-card-asking-about-day');

    expect(lesson1).toHaveAttribute('data-lesson-status', 'Completed');
    expect(lesson2).toHaveAttribute('data-lesson-status', 'Current');
    expect(lesson3).toHaveAttribute('data-lesson-status', 'Locked');

    await userEvent.click(
      screen.getAllByRole('button', { name: /chuyển đến bài này/i })[0],
    );
    expect(onNavigateToLesson).not.toHaveBeenCalled();
    expect(
      await screen.findByText(/hoàn thành bài trước/i),
    ).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: /^bắt đầu$/i }));
    expect(onNavigateToLesson).toHaveBeenCalledWith('introducing-yourself');
  });

  it('renders Topic Completed milestone when all lessons in a topic are completed', async () => {
    const user = await createUser({});
    await loginAsUser(user);
    seedMockCompletedLessons(user.id, [
      'morning-greetings',
      'introducing-yourself',
      'asking-about-day',
      'talking-about-weather',
      'weekend-plans',
      'saying-goodbye-warmly',
    ]);

    renderSpeakingHub({ isAuthenticated: true });

    const milestone = await screen.findByTestId('topic-completed-milestone');
    expect(milestone).toHaveAttribute('data-achieved', 'true');
    expect(screen.getByTestId('next-up-card')).toHaveTextContent(
      /đã hoàn thành chủ đề/i,
    );
  });

  it('renders recoverable error banner when topic list fails', async () => {
    const user = await createUser({});
    await loginAsUser(user);

    server.use(
      http.get(`${env.API_URL}/speaking/me/topics`, () =>
        HttpResponse.json(
          { code: 500, data: null, error: 'Server error' },
          { status: 500 },
        ),
      ),
    );

    renderSpeakingHub({ isAuthenticated: true });

    expect(
      await screen.findByText(/không thể tải danh sách chủ đề luyện nói/i),
    ).toBeInTheDocument();
  });
});
