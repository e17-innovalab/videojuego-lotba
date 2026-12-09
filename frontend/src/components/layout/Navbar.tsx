import { useEffect, useState } from 'react';
import { BarChart3, Menu, X } from 'lucide-react';
import { Link, NavLink, useLocation } from 'react-router-dom';
import { getRouteMeta, NOT_FOUND_META, SHOWCASE_ROUTES } from '../../data/routes';
import { showcaseConfig, BRAND_LOGO_SRC } from '../../data/showcaseConfig';

export function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false);
  const { pathname } = useLocation();

  const currentRouteMeta = getRouteMeta(pathname) ?? NOT_FOUND_META;

  useEffect(() => {
    setMenuOpen(false);
  }, [pathname]);

  useEffect(() => {
    if (!menuOpen) return;
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setMenuOpen(false);
      }
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [menuOpen]);

  return (
    <header className="sticky top-0 z-50 border-b border-ivory/15 bg-asphalt/94 backdrop-blur-md">
      <a
        href="#contenido-principal"
        className="sr-only focus:not-sr-only focus:absolute focus:top-2 focus:left-4 focus:z-50 focus:bg-chrono-yellow focus:px-4 focus:py-2 focus:font-bold focus:text-asphalt"
      >
        Saltar al contenido principal
      </a>

      <nav
        aria-label="Navegación principal"
        className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-4 py-2 sm:px-6 lg:px-8"
      >
        <Link
          to="/"
          className="group flex items-center gap-3"
          aria-label={`${showcaseConfig.gameTitle} — Ir al inicio`}
        >
          <img
            src={BRAND_LOGO_SRC}
            alt="Logo oficial de Frená a Tiempo"
            width={220}
            height={201}
            className="h-12 w-auto object-contain transition-transform duration-200 group-hover:scale-[1.03] lg:h-[62px]"
          />
          <span className="hidden rounded border border-chrono-yellow/40 bg-chrono-yellow/10 px-2 py-0.5 font-display text-xs font-extrabold tracking-widest uppercase text-chrono-yellow xl:inline-block">
            {currentRouteMeta.routeStageLabel}
          </span>
        </Link>

        <div className="hidden items-center gap-1 lg:flex">
          {SHOWCASE_ROUTES.map((route) => (
            <NavLink
              key={route.path}
              to={route.path}
              end={route.path === '/'}
              className={({ isActive }) =>
                `rounded px-3 py-2 font-display text-sm font-bold tracking-wider uppercase transition-colors ${
                  isActive
                    ? 'border-b-2 border-chrono-yellow bg-chrono-yellow/15 text-chrono-yellow'
                    : 'text-ivory/80 hover:bg-ivory/10 hover:text-chrono-yellow'
                }`
              }
            >
              {route.navLabel}
            </NavLink>
          ))}
        </div>

        <div className="hidden items-center gap-3 lg:flex">
          <Link
            to="/analytics"
            className="arcade-chamfer-sm inline-flex items-center gap-2 bg-chrono-yellow px-4 py-2 font-display text-sm font-black tracking-wider uppercase text-asphalt transition-transform hover:-translate-y-0.5 hover:bg-ivory"
          >
            <BarChart3 className="h-4 w-4" aria-hidden="true" />
            Explorar DEMO
          </Link>
        </div>

        <button
          type="button"
          onClick={() => setMenuOpen((prev) => !prev)}
          aria-expanded={menuOpen}
          aria-controls="mobile-nav-menu"
          aria-label={menuOpen ? 'Cerrar menú de navegación' : 'Abrir menú de navegación'}
          className="inline-flex items-center justify-center rounded border border-ivory/25 bg-asphalt-card p-2 text-ivory hover:border-chrono-yellow hover:text-chrono-yellow lg:hidden"
        >
          {menuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
        </button>
      </nav>

      {/* Route-driven journey progress bar (Reserva Ecológica -> Humedales) */}
      <div
        aria-hidden="true"
        className="h-1 w-full bg-asphalt-elevated"
      >
        <div
          className="h-full bg-gradient-to-r from-brake-green via-chrono-yellow to-neon-pink transition-[width] duration-300 ease-out"
          style={{ width: `${currentRouteMeta.progressPercent}%` }}
        />
      </div>

      {menuOpen ? (
        <div
          id="mobile-nav-menu"
          className="border-t border-ivory/15 bg-asphalt-card px-4 py-4 lg:hidden"
        >
          <div className="mb-3 flex items-center justify-between border-b border-ivory/10 pb-2 text-xs font-bold tracking-widest uppercase text-chrono-yellow">
            <span>Tramo del Sitio</span>
            <span>{currentRouteMeta.routeStageLabel}</span>
          </div>
          <div className="flex flex-col gap-1">
            {SHOWCASE_ROUTES.map((route) => (
              <NavLink
                key={route.path}
                to={route.path}
                end={route.path === '/'}
                onClick={() => setMenuOpen(false)}
                className={({ isActive }) =>
                  `rounded px-3 py-2.5 font-display text-base font-bold tracking-wider uppercase transition-colors ${
                    isActive
                      ? 'border-l-4 border-chrono-yellow bg-chrono-yellow/15 text-chrono-yellow'
                      : 'text-ivory hover:bg-ivory/10 hover:text-chrono-yellow'
                  }`
                }
              >
                {route.navLabel}
              </NavLink>
            ))}
            <Link
              to="/analytics"
              onClick={() => setMenuOpen(false)}
              className="arcade-chamfer-sm mt-2 inline-flex items-center justify-center gap-2 bg-chrono-yellow px-4 py-2.5 font-display text-base font-black tracking-wider uppercase text-asphalt"
            >
              <BarChart3 className="h-4 w-4" aria-hidden="true" />
              Explorar Dashboard DEMO
            </Link>
          </div>
        </div>
      ) : null}
    </header>
  );
}
