import path from 'node:path';

import { expect, test } from '@playwright/test';

const SCREENSHOT_DIR = path.resolve(
  process.cwd(),
  '../../.work/001-speaking-hub/screenshots',
);
const TEST_CREDENTIAL = 'Password123!';
const TOPIC_STORAGE_KEY = 'dailyspeak:speaking-hub:selected-topic-slug';

async function signInViaAuthModal(
  page: import('@playwright/test').Page,
  email: string,
) {
  const modal = page.getByRole('dialog');
  await expect(modal).toBeVisible();
  await expect(
    modal.getByRole('heading', { name: /đăng nhập dailyspeak/i }),
  ).toBeVisible();

  await modal.getByLabel('Email').fill(email);
  await modal.getByRole('textbox', { name: 'Mật khẩu' }).fill(TEST_CREDENTIAL);
  await modal.getByRole('button', { name: /^đăng nhập$/i }).click();

  await expect(modal).toBeHidden({ timeout: 10_000 });
}

test.describe('001-speaking-hub Real FE-BE-DB E2E', () => {
  test('Guest preview, in-page AuthModal login, reload persistence, locked guard, and stale storage fallback', async ({
    page,
  }) => {
    const failed401Responses: string[] = [];
    page.on('response', (res) => {
      if (res.status() === 401 && res.url().includes('/api/speaking/')) {
        failed401Responses.push(res.url());
      }
    });

    // AC-1 & AC-2: `/` redirects to `/speaking` in guest preview without 401s
    await page.goto('/');
    await page.waitForURL(/\/speaking$/);

    const firstTopicCard = page.getByTestId('topic-card-daily-conversations');
    const secondTopicCard = page.getByTestId('topic-card-travel-and-dining');
    await expect(firstTopicCard).toBeVisible({ timeout: 10_000 });
    await expect(firstTopicCard).toContainText('6 bài');
    await expect(page.getByTestId('guest-onboarding-card')).toBeVisible();
    await expect(page.getByTestId('streak-pill')).toHaveCount(0);
    expect(failed401Responses).toEqual([]);

    await page.screenshot({
      path: path.join(SCREENSHOT_DIR, 'guest-desktop.png'),
      fullPage: false,
    });

    // Switch topic in guest mode without mutating URL
    await secondTopicCard.click();
    await expect(page).toHaveURL(/\/speaking$/);

    // AC-3: Clicking guest CTA opens AuthModal on `/speaking`
    await page
      .getByTestId('guest-onboarding-card')
      .getByRole('button', { name: /đăng nhập/i })
      .click();

    await page.screenshot({
      path: path.join(SCREENSHOT_DIR, 'auth-modal.png'),
      fullPage: false,
    });

    // AC-4: Login hydrates personal progress & streak from real BE + Testing DB
    await signInViaAuthModal(page, 'learner@dailyspeak.test');

    const streakPill = page.getByTestId('streak-pill');
    await expect(streakPill).toBeVisible({ timeout: 10_000 });
    await expect(streakPill).toContainText('1 ngày');

    // Switch back to Topic 1 to verify seeded completion (1/6)
    await firstTopicCard.click();
    await expect(firstTopicCard).toContainText('1/6');

    await page.screenshot({
      path: path.join(SCREENSHOT_DIR, 'auth-desktop.png'),
      fullPage: false,
    });

    // AC-6 & AC-7: Select Topic 2, reload page, verify localStorage + DB persistence
    await secondTopicCard.click();
    await expect(page).toHaveURL(/\/speaking$/);
    await expect(secondTopicCard).toContainText('0/6');

    await page.reload();
    await expect(page).toHaveURL(/\/speaking$/);
    await expect(page.getByTestId('streak-pill')).toBeVisible({
      timeout: 10_000,
    });
    await expect(secondTopicCard).toHaveAttribute('aria-pressed', 'true');

    // AC-10: Locked lesson click blocks navigation and shows sequential-unlock hint
    const lockedButtons = page.getByRole('button', {
      name: /chuyển đến bài này/i,
    });
    await expect(lockedButtons.first()).toBeVisible();
    await lockedButtons.first().click();
    await expect(page).toHaveURL(/\/speaking$/);
    await expect(page.getByText(/hoàn thành bài trước/i)).toBeVisible();

    // AC-9: Current lesson CTA navigates to `/speaking/topics/:lessonSlug`
    await page
      .getByRole('button', { name: /^bắt đầu$/i })
      .first()
      .click();
    await expect(page).toHaveURL(/\/speaking\/topics\/.+/);

    // Edge Case: Stale localStorage slug falls back safely to first topic
    await page.goto('/speaking');
    await page.evaluate((key) => {
      window.localStorage.setItem(key, 'non-existent-topic-slug');
    }, TOPIC_STORAGE_KEY);
    await page.reload();
    await expect(firstTopicCard).toHaveAttribute('aria-pressed', 'true');
  });

  test('Daily Streak timezone boundary (Asia/Ho_Chi_Minh, PendingToday)', async ({
    browser,
  }) => {
    const context = await browser.newContext({
      timezoneId: 'Asia/Ho_Chi_Minh',
    });
    const page = await context.newPage();

    await page.goto('/speaking');
    await page
      .getByTestId('guest-onboarding-card')
      .getByRole('button', { name: /đăng nhập/i })
      .click();

    await signInViaAuthModal(page, 'streak-tester@dailyspeak.test');

    const streakPill = page.getByTestId('streak-pill');
    await expect(streakPill).toBeVisible({ timeout: 10_000 });
    await expect(streakPill).toHaveAttribute(
      'data-streak-status',
      'PendingToday',
    );
    await expect(streakPill).toContainText('2 ngày');

    await context.close();
  });

  test('Mobile viewport guest preview screenshot', async ({ browser }) => {
    const context = await browser.newContext({
      viewport: { width: 390, height: 844 },
    });
    const page = await context.newPage();

    await page.goto('/speaking');
    await expect(
      page.getByTestId('topic-card-daily-conversations'),
    ).toBeVisible({ timeout: 10_000 });

    await page.screenshot({
      path: path.join(SCREENSHOT_DIR, 'guest-mobile.png'),
      fullPage: false,
    });

    await context.close();
  });
});
