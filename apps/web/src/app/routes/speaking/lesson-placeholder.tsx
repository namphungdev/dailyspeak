import { ArrowLeft } from 'lucide-react';
import { Link, useParams } from 'react-router';

import { SpeakingShell } from '@/app/components/speaking-shell';
import { paths } from '@/config/paths';

const LessonPlaceholderRoute = () => {
  const { lessonSlug } = useParams<{ lessonSlug: string }>();

  return (
    <SpeakingShell>
      {() => (
        <div className="mx-auto max-w-[920px] space-y-4 rounded-xl border border-stone-border bg-surface-card p-6">
          <Link
            to={paths.speaking.root.getHref()}
            className="inline-flex items-center gap-1.5 rounded-full border border-stone-border bg-surface-low px-3.5 py-1.5 text-xs font-semibold text-ink-primary hover:bg-surface-muted"
          >
            <ArrowLeft className="size-3.5" aria-hidden="true" />
            <span>Quay lại Luyện nói</span>
          </Link>

          <div className="space-y-1">
            <p className="font-mono text-xs uppercase text-teal-brand">
              002-lesson-context · Route Handoff
            </p>
            <h1 className="font-display text-2xl font-bold text-ink-primary">
              Bài học: {lessonSlug}
            </h1>
            <p className="text-sm text-ink-secondary">
              Không gian luyện nói chi tiết (Bối cảnh, Shadowing, Role-play, Trò
              chuyện AI) sẽ được triển khai ở feature 002–005.
            </p>
          </div>
        </div>
      )}
    </SpeakingShell>
  );
};

export default LessonPlaceholderRoute;
