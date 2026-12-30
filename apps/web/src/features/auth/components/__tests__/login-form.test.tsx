import {
  createUser,
  renderApp,
  screen,
  userEvent,
  waitFor,
} from '@/testing/test-utils';

import { LoginForm } from '../login-form';

test('should login user and call onSuccess callback', async () => {
  const newUser = await createUser({});
  const onSuccess = vi.fn();

  await renderApp(<LoginForm onSuccess={onSuccess} />, { user: null });

  await userEvent.type(screen.getByLabelText(/^email$/i), newUser.email);
  await userEvent.type(screen.getByLabelText(/^mật khẩu$/i), newUser.password);

  await userEvent.click(screen.getByRole('button', { name: /^đăng nhập$/i }));

  await waitFor(() => expect(onSuccess).toHaveBeenCalledTimes(1));
});

test('should show inline server error and preserve email on invalid credentials', async () => {
  const newUser = await createUser({});
  const onSuccess = vi.fn();

  await renderApp(<LoginForm onSuccess={onSuccess} />, { user: null });

  const emailInput = screen.getByLabelText(/^email$/i);
  await userEvent.type(emailInput, newUser.email);
  await userEvent.type(
    screen.getByLabelText(/^mật khẩu$/i),
    'wrong-password-123',
  );

  await userEvent.click(screen.getByRole('button', { name: /^đăng nhập$/i }));

  expect(await screen.findByRole('alert')).toHaveTextContent(
    /email hoặc mật khẩu không đúng/i,
  );
  expect(emailInput).toHaveValue(newUser.email);
  expect(onSuccess).not.toHaveBeenCalled();
});
