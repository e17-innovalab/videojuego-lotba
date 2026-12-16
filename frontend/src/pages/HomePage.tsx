import { ArrowRight, BarChart3, Cpu, Gamepad2, HeartHandshake, Users } from 'lucide-react';
import { Link } from 'react-router-dom';
import { HeroSection } from '../components/sections/HeroSection';
import { ArcadeCard } from '../components/ui/ArcadeCard';
import { SHOWCASE_ROUTES } from '../data/routes';
import { showcaseConfig } from '../data/showcaseConfig';

const ROUTE_ICONS = {
  '/juego': Gamepad2,
  '/proposito': HeartHandshake,
  '/analytics': BarChart3,
  '/tecnologia': Cpu,
  '/equipo': Users
} as const;

export function HomePage() {
  const internalRoutes = SHOWCASE_ROUTES.filter((route) => route.path !== '/');

  return (
    <>
      <HeroSection />

      {/* Compact Purpose Synthesis */}
      <section
        aria-labelledby="sintesis-proposito-heading"
        className="border-b border-ivory/15 bg-[#16181d] py-12 sm:py-16"
      >
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <ArcadeCard accent="green" className="p-6 sm:p-8">
            <div className="grid gap-6 lg:grid-cols-12 lg:items-center">
              <div className="space-y-2.5 lg:col-span-8">
                <span className="font-mono text-xs font-bold tracking-widest uppercase text-brake-green">
                  Síntesis del Propósito · {showcaseConfig.preventiveProgramName}
                </span>
                <h2
                  id="sintesis-proposito-heading"
                  className="font-display text-2xl font-black tracking-wide uppercase text-ivory sm:text-3xl"
                >
                  Una carrera de 5 a 8 minutos para hablar a tiempo, no un diagnóstico clínico
                </h2>
                <p className="text-sm leading-relaxed text-ivory/80 sm:text-base">
                  <strong>Frená a Tiempo</strong> traslada dinámicas de riesgo, rachas y persecución de pérdidas
                  a una metáfora segura en bicicleta por Buenos Aires. Invita a experimentar cuándo la inercia
                  empuja a arriesgar de más y habilita un cierre reflexivo junto a{' '}
                  <span className="font-semibold text-chrono-yellow">{showcaseConfig.preventiveProgramName}</span>.
                </p>
              </div>

              <div className="flex flex-wrap gap-3 lg:col-span-4 lg:justify-end">
                <Link
                  to="/proposito"
                  className="arcade-chamfer-sm inline-flex items-center gap-2 border-2 border-brake-green/70 bg-brake-green/12 px-5 py-3 font-display text-sm font-black tracking-wider uppercase text-brake-green transition-colors hover:bg-brake-green hover:text-asphalt"
                >
                  Leer Propósito y Reflexión
                  <ArrowRight className="h-4 w-4" aria-hidden="true" />
                </Link>
              </div>
            </div>
          </ArcadeCard>
        </div>
      </section>

      {/* Visual Access Cards to Main Pages */}
      <section
        aria-labelledby="explorar-sitio-heading"
        className="bg-[#131419] py-14 sm:py-20"
      >
        <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
          <div className="mb-8 flex flex-col justify-between gap-3 sm:flex-row sm:items-end">
            <div>
              <span className="font-mono text-xs font-bold tracking-widest uppercase text-chrono-yellow">
                RECORRIDO POR EL PROYECTO
              </span>
              <h2
                id="explorar-sitio-heading"
                className="mt-1 font-display text-3xl font-black tracking-wide uppercase text-ivory sm:text-4xl"
              >
                Elegí por dónde empezar
              </h2>
            </div>
            <p className="max-w-md text-xs leading-relaxed text-ivory/70 sm:text-sm">
              Cada capítulo del proyecto cuenta con su propio espacio dedicado para explorar mecánicas,
              impacto educativo, analítica DEMO, arquitectura técnica y equipo creador.
            </p>
          </div>

          <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {internalRoutes.map((route) => {
              const Icon = ROUTE_ICONS[route.path as keyof typeof ROUTE_ICONS];
              return (
                <Link
                  key={route.path}
                  to={route.path}
                  className="group block focus:outline-none"
                >
                  <ArcadeCard
                    accent={route.accent}
                    className="flex h-full flex-col justify-between p-6 transition-transform duration-200 group-hover:-translate-y-1"
                  >
                    <div>
                      <div className="flex items-center justify-between gap-2">
                        <span className="font-mono text-[11px] font-bold tracking-widest uppercase text-chrono-yellow">
                          {route.cardEyebrow}
                        </span>
                        <span className="inline-flex h-9 w-9 items-center justify-center rounded border border-ivory/15 bg-asphalt text-ivory transition-colors group-hover:border-chrono-yellow group-hover:text-chrono-yellow">
                          <Icon className="h-4 w-4" aria-hidden="true" />
                        </span>
                      </div>

                      <h3 className="mt-3 font-display text-2xl font-black tracking-wide uppercase text-ivory group-hover:text-chrono-yellow">
                        {route.cardTitle}
                      </h3>

                      <p className="mt-2.5 text-sm leading-relaxed text-ivory/78">
                        {route.cardSummary}
                      </p>
                    </div>

                    <div className="mt-5 flex items-center gap-2 border-t border-ivory/10 pt-3 font-display text-sm font-extrabold tracking-wider uppercase text-chrono-yellow">
                      <span>Ir a {route.navLabel}</span>
                      <ArrowRight
                        className="h-4 w-4 transition-transform duration-200 group-hover:translate-x-1"
                        aria-hidden="true"
                      />
                    </div>
                  </ArcadeCard>
                </Link>
              );
            })}
          </div>
        </div>
      </section>
    </>
  );
}
