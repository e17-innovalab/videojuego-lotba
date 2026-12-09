import { lazy, Suspense } from 'react';
import { Route, Routes } from 'react-router-dom';
import { MainLayout } from './components/layout/MainLayout';
import { HomePage } from './pages/HomePage';

const GamePage = lazy(() => import('./pages/GamePage'));
const PurposePage = lazy(() => import('./pages/PurposePage'));
const AnalyticsPage = lazy(() => import('./pages/AnalyticsPage'));
const TechnologyPage = lazy(() => import('./pages/TechnologyPage'));
const TeamPage = lazy(() => import('./pages/TeamPage'));
const NotFoundPage = lazy(() => import('./pages/NotFoundPage'));

function RouteLoadingFallback() {
  return (
    <div
      role="status"
      aria-live="polite"
      className="flex min-h-[50vh] items-center justify-center bg-asphalt px-4 py-16"
    >
      <div className="flex items-center gap-3 rounded border border-chrono-yellow/40 bg-asphalt-card px-5 py-3">
        <span className="h-2.5 w-2.5 animate-pulse rounded-full bg-chrono-yellow" aria-hidden="true" />
        <span className="font-display text-sm font-extrabold tracking-widest uppercase text-chrono-yellow">
          Cargando tramo...
        </span>
      </div>
    </div>
  );
}

export function App() {
  return (
    <Suspense fallback={<RouteLoadingFallback />}>
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/juego" element={<GamePage />} />
          <Route path="/proposito" element={<PurposePage />} />
          <Route path="/analytics" element={<AnalyticsPage />} />
          <Route path="/tecnologia" element={<TechnologyPage />} />
          <Route path="/equipo" element={<TeamPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </Suspense>
  );
}

export default App;
