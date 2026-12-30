import { createUser } from '@/testing/data-generators';
import { renderApp, screen, userEvent, waitFor } from '@/testing/test-utils';

import { RegisterForm } from '../register-form';

test('should register new user and call onSuccess callback', async () => {
  const newUser = createUser({});
  const onSuccess = vi.fn();

  await renderApp(<RegisterForm onSuccess={onSuccess} />, { user: null });

  await userEvent.type(screen.getByLabelText(/^email$/i), newUser.email);
  await userEvent.type(screen.getByLabelText(/^mật khẩu$/i), newUser.password);
  await userEvent.type(
    screen.getByLabelText(/^xác nhận mật khẩu$/i),
    newUser.password,
  );

  await userEvent.click(
    screen.getByRole('button', { name: /^tạo tài khoản$/i }),
  );

  await waitFor(() => expect(onSuccess).toHaveBeenCalledTimes(1));
});

test('should validate password mismatch without submitting', async () => {
  const newUser = createUser({});
  const onSuccess = vi.fn();

  await renderApp(<RegisterForm onSuccess={onSuccess} />, { user: null });

  await userEvent.type(screen.getByLabelText(/^email$/i), newUser.email);
  await userEvent.type(screen.getByLabelText(/^mật khẩu$/i), newUser.password);
  await userEvent.type(
    screen.getByLabelText(/^xác nhận mật khẩu$/i),
    'DifferentPass123!',
  );

  await userEvent.click(
    screen.getByRole('button', { name: /^tạo tài khoản$/i }),
  );

  expect(
    await screen.findByText(/mật khẩu xác nhận không khớp/i),
  ).toBeInTheDocument();
  expect(onSuccess).not.toHaveBeenCalled();
});
