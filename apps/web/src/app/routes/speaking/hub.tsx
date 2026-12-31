import { useNavigate } from 'react-router';

import { SpeakingShell } from '@/app/components/speaking-shell';
import { paths } from '@/config/paths';
import { SpeakingHubView } from '@/features/speaking-hub/components/speaking-hub-view';

const SpeakingHubRoute = () => {
  const navigate = useNavigate();

  return (
    <SpeakingShell>
      {({ isAuthenticated, openAuthModal }) => (
        <SpeakingHubView
          isAuthenticated={isAuthenticated}
          onRequireAuth={(mode = 'login') => openAuthModal(mode)}
          onNavigateToLesson={(lessonSlug) =>
            navigate(paths.speaking.lesson.getHref(lessonSlug))
          }
        />
      )}
    </SpeakingShell>
  );
};

export default SpeakingHubRoute;
