import { MemoryRouter } from 'react-router';

import {
  rtlRender as render,
  screen,
  userEvent,
  within,
} from '@/testing/test-utils';
import type { components } from '@/types/openapi.generated';

import { HomeDashboardView } from '../home-dashboard-view';

type LearnerStreakSummary = components['schemas']['LearnerStreakSummary'];
type WeeklyStreakDay = components['schemas']['WeeklyStreakDay'];

function buildWeek(
  completedDays: number[],
  todayDay: number,
): WeeklyStreakDay[] {
  const completedSet = new Set(completedDays);
  return [1, 2, 3, 4, 5, 6, 7].map((dayOfWeek) => ({
    dayOfWeek,
    localDate: `2027-01-0${dayOfWeek}`,
    isToday: dayOfWeek === todayDay,
    hasCompleted: completedSet.has(dayOfWeek),
  }));
}

function renderHomeView(
  overrides: Partial<React.ComponentProps<typeof HomeDashboardView>> = {},
) {
  const onStartLearning = vi.fn();
  const onContinueLesson = vi.fn();
  const onRequireAuth = vi.fn();
  const onBrowseSpeaking = vi.fn();
  const onRetryContinue = vi.fn();
  const onRetryStreak = vi.fn();

  const props: React.ComponentProps<typeof HomeDashboardView> = {
    isAuthenticated: false,
    displayName: null,
    onStartLearning,
    continueCard: {
      lessonTitle: 'Chào hỏi & lời chào đầu tiên',
      proficiencyLevel: 'A1',
      lessonNumber: 1,
      lessonSlug: 'morning-greetings',
      progressPercent: 0,
      allCompleted: false,
      isEmpty: false,
      isLoading: false,
      isError: false,
      onRetry: onRetryContinue,
      onContinueLesson,
      onRequireAuth,
      onBrowseSpeaking,
    },
    streakCard: {
      streak: undefined,
      isLoading: false,
      isError: false,
      onRetry: onRetryStreak,
      todayDayOfWeek: 5,
    },
    ...overrides,
  };

  const view = render(
    <MemoryRouter>
      <HomeDashboardView {...props} />
    </MemoryRouter>,
  );

  return {
    ...view,
    onStartLearning,
    onContinueLesson,
    onRequireAuth,
    onBrowseSpeaking,
    onRetryContinue,
    onRetryStreak,
  };
}

describe('HomeDashboardView', () => {
  it('renders Guest Preview across all 3 cards and opens Auth Modal on Tiếp tục học', async () => {
    const { onStartLearning, onRequireAuth, onContinueLesson } =
      renderHomeView();

    const hero = screen.getByTestId('home-hero-card');
    expect(
      within(hero).getByText(/chào mừng đến dailyspeak · luyện tập cùng luka/i),
    ).toBeInTheDocument();

    const continueCard = screen.getByTestId('home-continue-card');
    expect(
      within(continueCard).getByText('Chào hỏi & lời chào đầu tiên'),
    ).toBeInTheDocument();
    expect(
      within(continueCard).getByText(
        'Giáo trình A1 · Bài 1 · 4 bước luyện nói',
      ),
    ).toBeInTheDocument();
    expect(within(continueCard).getByRole('progressbar')).toHaveAttribute(
      'aria-valuenow',
      '0',
    );

    const streakCard = screen.getByTestId('home-streak-card');
    expect(
      within(streakCard).getByTestId('home-streak-count'),
    ).toHaveTextContent('0');
    expect(
      within(streakCard).getByLabelText('Thứ 6 — Hôm nay, chưa hoàn thành'),
    ).toHaveAttribute('data-today', 'true');
    expect(
      within(streakCard).getByLabelText('Thứ 2 — Chưa hoàn thành'),
    ).toHaveAttribute('data-completed', 'false');

    await userEvent.click(
      within(continueCard).getByRole('button', { name: /tiếp tục học/i }),
    );
    expect(onRequireAuth).toHaveBeenCalledTimes(1);
    expect(onContinueLesson).not.toHaveBeenCalled();

    await userEvent.click(
      within(hero).getByRole('button', { name: /bắt đầu học ngay/i }),
    );
    expect(onStartLearning).toHaveBeenCalledTimes(1);
  });

  it('renders Authenticated dashboard with displayName, progress %, and 7-day weekly activity', async () => {
    const streak: LearnerStreakSummary = {
      streakDays: 3,
      status: 'CompletedToday',
      completedToday: true,
      resolvedTimezone: 'Asia/Ho_Chi_Minh',
      lastCompletedAtUtc: '2027-01-01T12:00:00.000Z',
      weeklyActivity: buildWeek([1, 3, 5], 5),
    };

    renderHomeView({
      isAuthenticated: true,
      displayName: 'An Linh',
      continueCard: {
        lessonTitle: 'Tự giới thiệu bản thân ngắn gọn',
        proficiencyLevel: 'A1',
        lessonNumber: 2,
        lessonSlug: 'introducing-yourself',
        progressPercent: 25,
        allCompleted: false,
        isEmpty: false,
        isLoading: false,
        isError: false,
        onRetry: vi.fn(),
        onContinueLesson: vi.fn(),
        onRequireAuth: vi.fn(),
        onBrowseSpeaking: vi.fn(),
      },
      streakCard: {
        streak,
        isLoading: false,
        isError: false,
        onRetry: vi.fn(),
        todayDayOfWeek: 5,
      },
    });

    expect(
      screen.getByText(/chào an linh · luyện tập cùng luka/i),
    ).toBeInTheDocument();

    const continueCard = screen.getByTestId('home-continue-card');
    expect(within(continueCard).getByRole('progressbar')).toHaveAttribute(
      'aria-valuenow',
      '25',
    );
    expect(within(continueCard).getByText('25%')).toBeInTheDocument();

    const streakCard = screen.getByTestId('home-streak-card');
    expect(
      within(streakCard).getByTestId('home-streak-count'),
    ).toHaveTextContent('3');
    expect(
      within(streakCard).getByText(/tuyệt vời! bạn đã giữ chuỗi hôm nay/i),
    ).toBeInTheDocument();
    expect(
      within(streakCard).getByLabelText('Thứ 2 — Đã hoàn thành'),
    ).toHaveAttribute('data-completed', 'true');
    expect(
      within(streakCard).getByLabelText('Thứ 6 — Hôm nay, đã hoàn thành'),
    ).toHaveAttribute('data-today', 'true');
    expect(
      within(streakCard).getByLabelText('Thứ 6 — Hôm nay, đã hoàn thành'),
    ).toHaveAttribute('data-completed', 'true');
  });

  it('navigates to current lesson slug when Tiếp tục học is clicked in Authenticated mode', async () => {
    const onContinueLesson = vi.fn();
    renderHomeView({
      isAuthenticated: true,
      displayName: 'An Linh',
      continueCard: {
        lessonTitle: 'Tự giới thiệu bản thân ngắn gọn',
        proficiencyLevel: 'A1',
        lessonNumber: 2,
        lessonSlug: 'introducing-yourself',
        progressPercent: 25,
        allCompleted: false,
        isEmpty: false,
        isLoading: false,
        isError: false,
        onRetry: vi.fn(),
        onContinueLesson,
        onRequireAuth: vi.fn(),
        onBrowseSpeaking: vi.fn(),
      },
    });

    await userEvent.click(
      screen.getByRole('button', { name: /tiếp tục học/i }),
    );
    expect(onContinueLesson).toHaveBeenCalledWith('introducing-yourself');
  });

  it('renders All-Topics-Completed state and routes to /speaking on review click', async () => {
    const onBrowseSpeaking = vi.fn();
    renderHomeView({
      isAuthenticated: true,
      displayName: 'An Linh',
      continueCard: {
        progressPercent: 100,
        allCompleted: true,
        isEmpty: false,
        isLoading: false,
        isError: false,
        onRetry: vi.fn(),
        onContinueLesson: vi.fn(),
        onRequireAuth: vi.fn(),
        onBrowseSpeaking,
      },
    });

    const continueCard = screen.getByTestId('home-continue-card');
    expect(
      within(continueCard).getByText(/bạn đã hoàn thành tất cả bài học/i),
    ).toBeInTheDocument();
    expect(within(continueCard).getByRole('progressbar')).toHaveAttribute(
      'aria-valuenow',
      '100',
    );

    await userEvent.click(
      within(continueCard).getByRole('button', { name: /xem lại lộ trình/i }),
    );
    expect(onBrowseSpeaking).toHaveBeenCalledTimes(1);
  });

  it('renders Empty state, Loading skeletons, and Scoped Error + Retry without blocking Hero', async () => {
    const onRetryContinue = vi.fn();
    const onRetryStreak = vi.fn();

    const { rerender } = renderHomeView({
      continueCard: {
        progressPercent: 0,
        isEmpty: true,
        isLoading: false,
        isError: false,
        onRetry: onRetryContinue,
        onContinueLesson: vi.fn(),
        onRequireAuth: vi.fn(),
        onBrowseSpeaking: vi.fn(),
      },
      streakCard: {
        isLoading: true,
        isError: false,
        onRetry: onRetryStreak,
        todayDayOfWeek: 5,
      },
    });

    expect(screen.getByText(/chưa có bài học khả dụng/i)).toBeInTheDocument();
    expect(
      screen.getByLabelText(/đang tải thông tin streak/i),
    ).toBeInTheDocument();

    rerender(
      <MemoryRouter>
        <HomeDashboardView
          isAuthenticated
          displayName="An Linh"
          onStartLearning={vi.fn()}
          continueCard={{
            progressPercent: 0,
            isEmpty: false,
            isLoading: true,
            isError: false,
            onRetry: onRetryContinue,
            onContinueLesson: vi.fn(),
            onRequireAuth: vi.fn(),
            onBrowseSpeaking: vi.fn(),
          }}
          streakCard={{
            isLoading: false,
            isError: true,
            onRetry: onRetryStreak,
            todayDayOfWeek: 5,
          }}
        />
      </MemoryRouter>,
    );

    expect(
      screen.getByLabelText(/đang tải bài học tiếp theo/i),
    ).toBeInTheDocument();
    const streakCard = screen.getByTestId('home-streak-card');
    expect(within(streakCard).getByRole('alert')).toHaveTextContent(
      /không thể tải dữ liệu streak/i,
    );
    await userEvent.click(
      within(streakCard).getByRole('button', { name: /thử lại/i }),
    );
    expect(onRetryStreak).toHaveBeenCalledTimes(1);
    expect(
      screen.getByRole('button', { name: /bắt đầu học ngay/i }),
    ).toBeEnabled();
  });
});
