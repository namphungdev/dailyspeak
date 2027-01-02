import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { within } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router';

import { queryConfig } from '@/lib/react-query';
import {
  createUser,
  loginAsUser,
  rtlRender,
  screen,
  userEvent,
  waitFor,
} from '@/testing/test-utils';

import { SpeakingShell } from '../speaking-shell';

function renderSpeakingShell(initialPath = '/speaking') {
  const queryClient = new QueryClient({
    defaultOptions: queryConfig,
  });

  const shellElement = (
    <SpeakingShell>
      {({ isAuthenticated }) => (
        <div data-testid="shell-child">
          {isAuthenticated ? 'auth-mode' : 'guest-mode'}
        </div>
      )}
    </SpeakingShell>
  );

  return rtlRender(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={[initialPath]}>
        <Routes>
          <Route path="/" element={shellElement} />
          <Route path="/speaking" element={shellElement} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

describe('SpeakingShell', () => {
  beforeEach(() => {
    window.localStorage.clear();
  });

  it('locks desktop sidebar to viewport with 3-tier layout and renders guest footer without Nâng cấp or Khách', async () => {
    renderSpeakingShell();

    await waitFor(() => {
      expect(screen.getByTestId('shell-child')).toHaveTextContent('guest-mode');
    });

    const nav = screen.getByRole('navigation', { name: /điều hướng chính/i });
    expect(nav).toHaveClass('min-h-0', 'flex-1', 'overflow-y-auto');

    const desktopAside = screen.getByRole('complementary');
    expect(desktopAside).toHaveClass(
      'sticky',
      'top-0',
      'h-screen',
      'overflow-hidden',
    );

    const desktopHomeLink = within(desktopAside).getByRole('link', {
      name: /trang chủ/i,
    });
    expect(desktopHomeLink).toHaveAttribute('href', '/');
    expect(desktopHomeLink).not.toHaveAttribute('aria-current', 'page');

    const desktopSpeakingLink = within(desktopAside).getByRole('link', {
      name: /luyện nói/i,
    });
    expect(desktopSpeakingLink).toHaveAttribute('href', '/speaking');
    expect(desktopSpeakingLink).toHaveAttribute('aria-current', 'page');

    expect(
      within(desktopAside).queryByText(/kho ký ức/i),
    ).not.toBeInTheDocument();
    expect(
      within(desktopAside).queryByText(/của bạn/i),
    ).not.toBeInTheDocument();

    expect(
      within(desktopAside).queryByRole('button', {
        name: /nâng cấp/i,
      }),
    ).not.toBeInTheDocument();
    expect(within(desktopAside).queryByText('Khách')).not.toBeInTheDocument();
    expect(
      within(desktopAside).getByText(/chính sách bảo mật · điều khoản/i),
    ).toBeInTheDocument();

    const banner = screen.getByRole('banner');
    expect(banner).toHaveClass('bg-surface-card');
    expect(banner).not.toHaveClass('backdrop-blur');
    expect(within(banner).getByText('VI')).toBeInTheDocument();
    expect(within(banner).queryByText(/en → vi/i)).not.toBeInTheDocument();

    const headerLoginBtn = within(banner).getByRole('button', {
      name: /đăng nhập/i,
    });
    expect(headerLoginBtn.innerHTML).not.toContain('<svg');

    const sidebarLoginBtn = within(desktopAside).getByRole('button', {
      name: /đăng nhập/i,
    });
    expect(sidebarLoginBtn.innerHTML).toContain('<svg');
    await userEvent.click(sidebarLoginBtn);

    expect(await screen.findByRole('dialog')).toBeInTheDocument();
  });

  it('highlights Trang chủ as active on / in Desktop sidebar and Mobile bottom nav', async () => {
    renderSpeakingShell('/');

    await waitFor(() => {
      expect(screen.getByTestId('shell-child')).toHaveTextContent('guest-mode');
    });

    const desktopAside = screen.getByRole('complementary');
    expect(
      within(desktopAside).getByRole('link', { name: /trang chủ/i }),
    ).toHaveAttribute('aria-current', 'page');
    expect(
      within(desktopAside).getByRole('link', { name: /luyện nói/i }),
    ).not.toHaveAttribute('aria-current', 'page');

    const mobileNav = screen.getByRole('navigation', {
      name: /điều hướng di động/i,
    });
    const mobileHomeLink = within(mobileNav).getByRole('link', {
      name: /trang chủ/i,
    });
    expect(mobileHomeLink).toHaveAttribute('href', '/');
    expect(mobileHomeLink).toHaveAttribute('aria-current', 'page');
    expect(
      within(mobileNav).getByRole('button', { name: /kỹ năng/i }),
    ).not.toHaveAttribute('aria-current', 'page');
  });

  it('opens and closes mobile 4 Kỹ năng bottom sheet from bottom nav', async () => {
    renderSpeakingShell();

    await waitFor(() => {
      expect(screen.getByTestId('shell-child')).toHaveTextContent('guest-mode');
    });

    const mobileNav = screen.getByRole('navigation', {
      name: /điều hướng di động/i,
    });
    expect(
      within(mobileNav).getByRole('link', { name: /trang chủ/i }),
    ).toHaveAttribute('href', '/');
    expect(
      within(mobileNav).getByRole('button', { name: /luka ai/i }),
    ).toBeDisabled();

    const skillsToggle = within(mobileNav).getByRole('button', {
      name: /kỹ năng/i,
    });
    await userEvent.click(skillsToggle);

    const sheet = await screen.findByRole('dialog', { name: /4 kỹ năng/i });
    expect(
      within(sheet).getByRole('link', { name: /luyện nói/i }),
    ).toBeInTheDocument();

    await userEvent.click(
      within(sheet).getByRole('button', { name: /^đóng$/i }),
    );
    await waitFor(() => {
      expect(
        screen.queryByRole('dialog', { name: /4 kỹ năng/i }),
      ).not.toBeInTheDocument();
    });
  });

  it('renders Nâng cấp, user card, streak, and logout button in authenticated sidebar footer and mobile avatar popover', async () => {
    const user = await createUser({
      displayName: 'Minh Anh',
      email: 'minh.anh@dailyspeak.vn',
    });
    await loginAsUser(user);

    renderSpeakingShell();

    await waitFor(() => {
      expect(screen.getByTestId('shell-child')).toHaveTextContent('auth-mode');
    });

    const desktopAside = screen.getByRole('complementary');
    const banner = screen.getByRole('banner');

    expect(
      within(desktopAside).getByRole('button', { name: /nâng cấp/i }),
    ).toBeDisabled();
    expect(within(desktopAside).getByText('Minh Anh')).toBeInTheDocument();
    expect(
      within(desktopAside).getByText(/chuỗi \d+ ngày/i),
    ).toBeInTheDocument();
    expect(
      within(desktopAside).getByRole('button', { name: /đăng xuất/i }),
    ).toBeInTheDocument();
    expect(
      within(banner).queryByRole('button', { name: /đăng xuất/i }),
    ).not.toBeInTheDocument();

    const mobileAvatarBtn = within(banner).getByRole('button', {
      name: /tài khoản minh anh/i,
    });
    await userEvent.click(mobileAvatarBtn);
    const menu = await screen.findByRole('menu');
    expect(
      within(menu).getByRole('button', { name: /đăng xuất/i }),
    ).toBeInTheDocument();
  });
});
