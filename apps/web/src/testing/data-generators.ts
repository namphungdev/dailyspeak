import { randEmail, randPassword, randUuid } from '@ngneat/falso';

function deriveNameParts(email: string) {
  const localPart = email.split('@')[0] || 'learner';
  const cleaned = localPart.replace(/[^a-zA-Z0-9._-]/g, '') || 'learner';
  const initials = cleaned.slice(0, 2).toUpperCase().padEnd(2, 'U');
  return { displayName: cleaned, initials };
}

const generateUser = () => {
  const email = randEmail();
  const { displayName, initials } = deriveNameParts(email);

  return {
    id: randUuid(),
    email,
    displayName,
    initials,
    avatarUrl: null as string | null,
    password: `${randPassword()}Aa1!`,
    role: 'USER' as 'USER' | 'ADMIN',
    preferredTargetLanguageCode: 'en',
    preferredNativeLanguageCode: 'vi',
    createdAtUtc: new Date().toISOString(),
  };
};

export const createUser = <T extends Partial<ReturnType<typeof generateUser>>>(
  overrides?: T,
) => {
  const base = generateUser();
  const merged = { ...base, ...overrides };
  if (overrides?.email && !overrides.displayName) {
    const derived = deriveNameParts(overrides.email);
    merged.displayName = derived.displayName;
    merged.initials = overrides.initials ?? derived.initials;
  }
  return merged;
};
