---
trigger: glob
globs: apps/web/**
description: Cross-platform PWA standards for apps/web (Vite 5 + vite-plugin-pwa, Workbox caching, MSW v2 & dev/preview isolation, Bulletproof React install flow, and Tailwind safe-area CSS).
---

# Frontend PWA Implementation Rules (`apps/web`)

## 1. Tooling, Dev/Preview Isolation & MSW v2 Coexistence
- **Activation Note:** `vite-plugin-pwa` is not yet installed in `apps/web/package.json`; apply this checklist when enabling or updating PWA support in `apps/web/`.
- **Plugin:** Use **`vite-plugin-pwa`** (Workbox) in `apps/web/vite.config.ts` (installed via `yarn add -D vite-plugin-pwa`); never hand-write `sw.js` from scratch.
- **Required Icons (`apps/web/public/icons/`):**
  - `icon-192x192.png` (`purpose: "any"`, Android/Chrome installability)
  - `icon-512x512.png` (`purpose: "any"`, Android/Desktop splash screen)
  - `icon-maskable-512x512.png` (`purpose: "maskable"`, keep artwork inside central 80% safe circle)
  - `apple-touch-icon.png` (`180x180`, opaque background — no transparency for iOS)
- **Vite `base` & Port Isolation (Critical):**
  - Use `base: '/'` in `apps/web/vite.config.ts` when PWA is enabled (`base: './'` breaks `/manifest.webmanifest` and SW scope on nested routes like `/app/*`).
  - Keep `preview.port` (e.g., `4173`) **separate** from `server.port` (`3000`). Running `yarn preview` on `localhost:3000` installs a production `sw.js` that persists in the browser and breaks HMR + MSW when switching back to `yarn dev`.
- **MSW v2 Isolation (`apps/web/public/mockServiceWorker.js`):**
  - Keep PWA SW disabled in dev by default (`devOptions: { enabled: false }`) to avoid HMR and MSW conflicts on `/` scope.
  - Exclude `mockServiceWorker.js` from Workbox precaching (`workbox.globIgnores: ['**/mockServiceWorker.js']`).
  - Gate any local dev PWA testing behind an explicit Zod-validated flag in `apps/web/src/config/env.ts` with `VITE_APP_ENABLE_API_MOCKING=false`.
- **TypeScript, ESLint & Vitest Compatibility:**
  - Add `/// <reference types="vite-plugin-pwa/client" />` in **`apps/web/src/vite-env.d.ts`** (NOT root `apps/web/vite-env.d.ts`, because `tsconfig.json` only includes `"src"`), or add `"vite-plugin-pwa/client"` to `compilerOptions.types` in `apps/web/tsconfig.json`, so `yarn check-types` resolves `virtual:pwa-register/react`.
  - Add `'import/no-unresolved': ['error', { ignore: ['^virtual:'] }]` to `overrides[0].rules` in `apps/web/.eslintrc.cjs` so `eslint-plugin-import` does not fail on virtual Vite modules (`settings['import/ignore']` alone does not suppress `import/no-unresolved` with `eslint-import-resolver-typescript`).
  - In `apps/web/src/testing/setup-tests.ts`, stub `window.matchMedia` (missing in `jsdom`) and mock `virtual:pwa-register/react` so `yarn test --run` passes deterministically.

## 2. Web App Manifest (`vite-plugin-pwa`)
- Configure `manifest` inside `VitePWA(...)` in `apps/web/vite.config.ts` so Vite emits `/manifest.webmanifest` and injects `<link rel="manifest" href="/manifest.webmanifest">`.
- **Validation Constraints:**
  - `short_name`: **MUST be `< 12` characters** (e.g., `DailySpeak`) to prevent truncation on iOS/Android home screens.
  - `display`: `"standalone"`; `orientation`: `"portrait"`; `scope`: `"/"`.
  - `start_url`: `"/?source=pwa"` (enables analytics attribution for installed launches).
  - `background_color` & `theme_color`: match design tokens in `docs/specs/_shared/DESIGN.md` (or `docs/specs/_shared/design-tokens.md` fallback) and `apps/web/src/index.css`.
  - Include all 3 manifest icons (`192x192` any, `512x512` any, `512x512` maskable).

## 3. Static HTML `<head>` (`apps/web/index.html`)
- Place static PWA/iOS meta tags directly in `apps/web/index.html` (do not rely on `react-helmet-async`, as iOS Safari reads these before JS hydration):
  - `<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />` (**NEVER** set `maximum-scale=1` or `user-scalable=no`, which violates WCAG 2.1 and fails Lighthouse Accessibility).
  - Prevent iOS Safari input auto-zoom by styling `<input>` and `<textarea>` with `text-base` (`>= 16px`) instead of disabling zoom.
  - `<meta name="theme-color" content="..." />`
  - `<meta name="apple-mobile-web-app-capable" content="yes" />`
  - `<meta name="mobile-web-app-capable" content="yes" />`
  - `<meta name="apple-mobile-web-app-status-bar-style" content="black-translucent" />`
  - `<meta name="apple-mobile-web-app-title" content="<short_name < 12 chars>" />`
  - `<link rel="apple-touch-icon" sizes="180x180" href="/icons/apple-touch-icon.png" />`

## 4. Service Worker, Caching, Auth-Safe Offline & Chunk Recovery
- **HTTPS:** Service Worker requires HTTPS in production (`localhost` exempt).
- **Workbox Caching Strategies:**
  1. **App Shell & Static Assets (JS, CSS, fonts, images):** Workbox precache + `CacheFirst` or `StaleWhileRevalidate` with versioned cache names.
  2. **HTML Navigation (`index.html`):** `NetworkFirst` with `navigateFallback` + offline fallback (`offline.html` or offline UI), and `navigateFallbackDenylist: [/^\/api\//]`.
  3. **API Requests (`/api/*`, `VITE_APP_API_URL`, and any request carrying `Authorization`):** **MUST use `NetworkOnly`** for authenticated/user-specific/real-time endpoints (prevents cross-account data leaks and stale auth). Only non-sensitive public read-only endpoints may use `NetworkFirst` (`networkTimeoutSeconds: 5`). **NEVER** use `CacheFirst` for `/api/*`; let TanStack Query v5 (`apps/web/src/lib/react-query.ts`) manage client-side caching.
- **Auth-Safe Offline Handling:**
  - `apps/web/src/lib/auth.tsx` (`getUser`) returns `null` on network errors, which causes `ProtectedRoute` to redirect to `/auth/login` when offline. Gate offline state cleanly (e.g., `navigator.onLine` / offline indicator banner) so transient offline periods do not unexpectedly log users out or spam error toasts from `apps/web/src/lib/api-client.ts`.
  - Clear any non-auth runtime caches and TanStack Query cache on logout.
- **Prompted Update Flow & Lazy Chunk Recovery (`apps/web/src/app/router.tsx`):**
  - Because routes are lazy-loaded, **MUST set `registerType: 'prompt'`** to prevent `ChunkLoadError` from silent `skipWaiting()`.
  - Create a dedicated component (e.g., `apps/web/src/components/ui/pwa/pwa-update-prompt.tsx`) mounted in `apps/web/src/app/provider.tsx` using `useRegisterSW`. Do **NOT** route update prompts through `notifications-store.ts` (`Notification` has no action button callback).
  - Only call `updateServiceWorker(true)` on explicit user confirmation.
  - Register a `window.addEventListener('vite:preloadError', ...)` handler guarded by a one-time `sessionStorage` flag to recover gracefully if an old tab requests a pruned chunk after deployment without causing an infinite reload loop.

## 5. Unified Install UX, Audio/Mic Safety & Bulletproof React Placement
- **Layer Boundaries (Strict `04-frontend-react-vite.md` Compliance):**
  - Environment detection and `beforeinstallprompt` / `appinstalled` listeners wrap browser APIs and **MUST** live in `apps/web/src/lib/pwa/` or `apps/web/src/hooks/use-pwa-install.ts` (`kebab-case`), NEVER inside `src/features/<feature>/api/`.
  - Capture `beforeinstallprompt` at app bootstrap (initialized from `apps/web/src/main.tsx` before UI components mount) and store the deferred event in a Zustand store (e.g., `apps/web/src/lib/pwa/pwa-install-store.ts`).
  - Build install modals / iOS 2-step bottom sheets with Radix UI (`@radix-ui/react-dialog`) + Lucide/Apple Share SVG in `apps/web/src/components/ui/pwa/` (or a dedicated feature with its `import/no-restricted-paths` zone added to `apps/web/.eslintrc.cjs`, no barrel `index.ts`).
- **DailySpeak Audio/Mic Standalone Guard:**
  - In iOS/iPadOS standalone mode, `navigator.mediaDevices` is `undefined` outside secure contexts and `AudioContext` starts suspended. Always verify `window.isSecureContext` and require an explicit user gesture before invoking `getUserMedia` / `AudioContext`.
- **Mandatory 4-Branch Environment Detection (Strict TS, zero `as any` / `[BS-1]`):**
  1. **`isStandalone`:** `window.matchMedia('(display-mode: standalone)').matches` OR `('standalone' in window.navigator && Boolean((window.navigator as Navigator & { standalone?: boolean }).standalone))`. When `true`, **HIDE** all install buttons and banners.
  2. **`isIOS`:** `/iPad|iPhone|iPod/.test(navigator.userAgent)` OR `(navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1)` (covers iPadOS). On install click, open a visual 2-step guide (1. Tap Apple Share icon, 2. Tap "Add to Home Screen") with an optional bottom-pointing indicator on iPhone Safari.
  3. **`isInAppBrowser`:** User-Agent matches `FBAN|FBAV|Instagram|Zalo|Line|TikTok|MicroMessenger`. On install click, instruct the user to tap the menu (`•••`) and choose "Open in Browser" (Safari / Chrome).
  4. **Chromium (`beforeinstallprompt`):** Call `e.preventDefault()`, store the event, invoke `deferredPrompt.prompt()` on user click, await `userChoice`, reset `deferredPrompt = null`, and listen to `appinstalled` to hide the CTA and log analytics.
- **Anti-Spam UX:**
  - **NEVER** auto-open an install popup on first visit.
  - Trigger only on explicit user click ("Install App" in Header/Menu/Footer) OR after >= 30s engagement / completing a high-value action.
  - Dismissing an install banner persists a timestamp in `localStorage` and suppresses re-prompting for **7 days**.

## 6. Standalone CSS & Tailwind Integration (`apps/web/src/index.css`)
- **Safe Area Insets (`eslint-plugin-tailwindcss` compatible):** Apply `env(safe-area-inset-top)` and `env(safe-area-inset-bottom)` to all `fixed`/`sticky` headers and bottom navbars using Tailwind arbitrary values (e.g., `pt-[max(0.75rem,env(safe-area-inset-top))]` / `pb-[max(0.75rem,env(safe-area-inset-bottom))]`) or standard Tailwind utilities, avoiding custom class names that trigger `tailwindcss/no-custom-classname`.
- **Overscroll & Tap Highlight:** Add in `@layer base` of `apps/web/src/index.css`:
  ```css
  html, body {
    overscroll-behavior-y: none;
    -webkit-tap-highlight-color: transparent;
  }
  ```
- **Display-Mode Styling:** Use `@media (display-mode: standalone)` to hide web-only install banners and fine-tune standalone spacing.
- **Native Touch Feel:** Apply Tailwind `select-none` (`user-select: none`) on navigation buttons, tab bars, and interactive icons.

## 7. Definition of Done (PWA Verification Checklist)
Before marking any PWA task complete, verify all items:
- [ ] Generated `manifest.webmanifest` is valid JSON with `short_name < 12` chars, `display: "standalone"`, and `192x192`, `512x512`, `maskable` icons.
- [ ] `apps/web/index.html` includes `<link rel="apple-touch-icon" sizes="180x180" ...>` (opaque PNG) and `viewport-fit=cover` without `maximum-scale=1`.
- [ ] `yarn dev` works cleanly with HMR and MSW v2 without leftover `sw.js` conflicts; `yarn preview` runs on an isolated port (`4173`) and serves offline fallback when disconnected.
- [ ] `registerType: 'prompt'` update banner (`PwaUpdatePrompt`) and `vite:preloadError` recovery work without `ChunkLoadError` loops, and offline state does not force-logout authenticated users.
- [ ] Install hook (`use-pwa-install.ts`) covers all 4 branches (`Chromium`, `iOS/iPadOS`, `In-App Browser`, `Standalone`) with Vitest + RTL unit tests (`window.matchMedia` stubbed) and 7-day dismiss cooldown.
- [ ] All `fixed`/`sticky` headers and bottom navbars apply `env(safe-area-inset-top)` / `env(safe-area-inset-bottom)`.
- [ ] Lighthouse PWA & Accessibility audits pass with zero critical errors, and all `apps/web` gates pass (`yarn check-types`, `yarn lint`, `yarn test --run`, `yarn build`).
