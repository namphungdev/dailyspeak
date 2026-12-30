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

function renderSpeakingShell() {
  const queryClient = new QueryClient({
    defaultOptions: queryConfig,
  });

  return rtlRender(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={['/speaking']}>
        <Routes>
          <Route
            path="/speaking"
            element={
              <SpeakingShell>
                {({ isAuthenticated }) => (
                  <div data-testid="shell-child">
                    {isAuthenticated ? 'auth-mode' : 'guest-mode'}
                  </div>
                )}
              </SpeakingShell>
            }
          />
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

  it('renders Nâng cấp, user card, streak, and logout button in authenticated sidebar footer', async () => {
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
  });
});
