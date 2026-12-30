export const paths = {
  home: {
    path: '/',
    getHref: () => '/',
  },

  speaking: {
    root: {
      path: '/speaking',
      getHref: (topicSlug?: string) =>
        topicSlug
          ? `/speaking?topic=${encodeURIComponent(topicSlug)}`
          : '/speaking',
    },
    lesson: {
      path: '/speaking/topics/:lessonSlug',
      getHref: (lessonSlug: string) =>
        `/speaking/topics/${encodeURIComponent(lessonSlug)}`,
    },
  },

  auth: {
    register: {
      path: '/auth/register',
      getHref: (redirectTo?: string | null | undefined) =>
        `/auth/register${redirectTo ? `?redirectTo=${encodeURIComponent(redirectTo)}` : ''}`,
    },
    login: {
      path: '/auth/login',
      getHref: (redirectTo?: string | null | undefined) =>
        `/auth/login${redirectTo ? `?redirectTo=${encodeURIComponent(redirectTo)}` : ''}`,
    },
  },

  app: {
    root: {
      path: '/app',
      getHref: () => '/app',
    },
    dashboard: {
      path: '',
      getHref: () => '/app',
    },
    profile: {
      path: 'profile',
      getHref: () => '/app/profile',
    },
  },
} as const;
