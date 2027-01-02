import { rtlRender as render, screen, userEvent } from '@/testing/test-utils';
import type { components } from '@/types/openapi.generated';

import { StreakPill } from '../streak-pill';

type WeeklyStreakDay = components['schemas']['WeeklyStreakDay'];

const buildSampleWeek = (completedToday: boolean): WeeklyStreakDay[] => [
  {
    dayOfWeek: 1,
    localDate: '2026-12-28',
    isToday: false,
    hasCompleted: completedToday,
  },
  {
    dayOfWeek: 2,
    localDate: '2026-12-29',
    isToday: true,
    hasCompleted: completedToday,
  },
  {
    dayOfWeek: 3,
    localDate: '2026-12-30',
    isToday: false,
    hasCompleted: false,
  },
  {
    dayOfWeek: 4,
    localDate: '2026-12-31',
    isToday: false,
    hasCompleted: false,
  },
  {
    dayOfWeek: 5,
    localDate: '2027-01-01',
    isToday: false,
    hasCompleted: false,
  },
  {
    dayOfWeek: 6,
    localDate: '2027-01-02',
    isToday: false,
    hasCompleted: false,
  },
  {
    dayOfWeek: 7,
    localDate: '2027-01-03',
    isToday: false,
    hasCompleted: false,
  },
];

describe('StreakPill', () => {
  it('renders Zero state', () => {
    render(
      <StreakPill
        streak={{
          streakDays: 0,
          status: 'Zero',
          completedToday: false,
          resolvedTimezone: 'Asia/Ho_Chi_Minh',
          lastCompletedAtUtc: null,
          weeklyActivity: buildSampleWeek(false),
        }}
      />,
    );

    const pill = screen.getByTestId('streak-pill');
    expect(pill).toHaveAttribute('data-streak-status', 'Zero');
    expect(pill).toHaveTextContent('0 ngày');
  });

  it('renders PendingToday state with practice cue', () => {
    render(
      <StreakPill
        streak={{
          streakDays: 3,
          status: 'PendingToday',
          completedToday: false,
          resolvedTimezone: 'Asia/Ho_Chi_Minh',
          lastCompletedAtUtc: '2026-12-28T16:55:00.000Z',
          weeklyActivity: buildSampleWeek(false),
        }}
      />,
    );

    const pill = screen.getByTestId('streak-pill');
    expect(pill).toHaveAttribute('data-streak-status', 'PendingToday');
    expect(pill).toHaveTextContent('3 ngày');
    expect(pill).toHaveTextContent(/luyện hôm nay để giữ chuỗi/i);
  });

  it('renders CompletedToday state', () => {
    render(
      <StreakPill
        streak={{
          streakDays: 4,
          status: 'CompletedToday',
          completedToday: true,
          resolvedTimezone: 'UTC',
          lastCompletedAtUtc: '2026-12-29T01:00:00.000Z',
          weeklyActivity: buildSampleWeek(true),
        }}
      />,
    );

    const pill = screen.getByTestId('streak-pill');
    expect(pill).toHaveAttribute('data-streak-status', 'CompletedToday');
    expect(pill).toHaveTextContent('4 ngày');
    expect(pill).toHaveTextContent(/đã hoàn thành hôm nay/i);
  });

  it('renders loading skeleton and error retry fallback', async () => {
    const onRetry = vi.fn();
    const { rerender } = render(<StreakPill isLoading />);

    expect(
      screen.getByLabelText(/đang tải chuỗi ngày luyện nói/i),
    ).toBeInTheDocument();

    rerender(<StreakPill isError onRetry={onRetry} />);
    const retryButton = screen.getByRole('button', {
      name: /chuỗi ngày · thử lại/i,
    });
    await userEvent.click(retryButton);
    expect(onRetry).toHaveBeenCalledTimes(1);
  });
});
