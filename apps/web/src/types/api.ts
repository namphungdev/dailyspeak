import type { components } from './openapi.generated';

export type BaseEntity = {
  id: string;
  createdAt: number;
};

export type User = components['schemas']['AuthUser'];
export type AuthResponse = components['schemas']['AuthSessionData'];
