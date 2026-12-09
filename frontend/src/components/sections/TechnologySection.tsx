import { ArrowRight, CheckCircle2, Layers, Shield, WifiOff } from 'lucide-react';
import { DATA_PIPELINE_STAGES, PROJECT_DISCIPLINES } from '../../data/architecture';
import { ArcadeCard } from '../ui/ArcadeCard';
import { SectionHeading } from '../ui/SectionHeading';

export function TechnologySection() {
  return (
    <section
      id="tecnologia"
      aria-labelledby="tecnologia-heading"
      className="relative border-b border-ivory/15 bg-[#181a20] py-16 sm:py-24"
    >
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <span id="tecnologia-heading" className="sr-only">
          Tecnología, recorrido del dato e integración multidisciplinaria
        </span>

        <SectionHeading
          eyebrow="Etapa 04 · Tecnología y Disciplinas"
          routeMarker="Ingeniería Offline-First · Logro Colectivo"
          title="Del gesto en pantalla al indicador preventivo, sin perder una partida"
          description="Frená a Tiempo articula diseño de videojuegos, arte 3D, ingeniería móvil, backend resiliente, datos y validación de calidad en una arquitectura pensada para aulas y espacios reales con conectividad variable."
          accent="yellow"
        />

        {/* Visual 6-Stage Data Journey: Unity -> Persistencia local -> Backend -> PostgreSQL -> Vistas analíticas -> Looker Studio */}
        <div className="mt-12">
          <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
            <h3 className="font-display text-xl font-extrabold tracking-wider uppercase text-chrono-yellow">
              Recorrido Completo del Dato Anónimo (6 Etapas)
            </h3>
            <div className="flex flex-wrap items-center gap-2 text-xs font-semibold text-ivory/75">
              <span className="inline-flex items-center gap-1 rounded border border-ivory/15 bg-asphalt-card px-2.5 py-1">
                <WifiOff className="h-3.5 w-3.5 text-brake-green" aria-hidden="true" />
                Offline-First
              </span>
              <span className="inline-flex items-center gap-1 rounded border border-ivory/15 bg-asphalt-card px-2.5 py-1">
                <Shield className="h-3.5 w-3.5 text-chrono-yellow" aria-hidden="true" />
                Privacidad por Diseño
              </span>
            </div>
          </div>

          {/* Connected pipeline strip banner */}
          <div
            aria-label="Flujo resumido de arquitectura de datos"
            className="mb-6 flex flex-wrap items-center gap-2 rounded border border-ivory/15 bg-asphalt/85 px-4 py-3 font-display text-sm font-extrabold tracking-wider uppercase text-ivory"
          >
            {DATA_PIPELINE_STAGES.map((stage, index) => (
              <span key={stage.step} className="inline-flex items-center gap-2">
                <span className="text-chrono-yellow">{stage.title}</span>
                {index < DATA_PIPELINE_STAGES.length - 1 ? (
                  <ArrowRight className="h-4 w-4 text-ivory/45" aria-hidden="true" />
                ) : null}
              </span>
            ))}
          </div>

          <ol className="grid gap-5 md:grid-cols-2 lg:grid-cols-3">
            {DATA_PIPELINE_STAGES.map((stage, index) => (
              <li key={stage.step} className="flex">
                <ArcadeCard accent={stage.accent} className="flex w-full flex-col justify-between p-5">
                  <div>
                    <div className="flex items-center justify-between gap-2">
                      <span className="inline-flex items-center gap-1.5 font-mono text-xs font-bold tracking-widest uppercase text-chrono-yellow">
                        PASO {stage.step}
                      </span>
                      {index < DATA_PIPELINE_STAGES.length - 1 ? (
                        <span className="text-xs font-semibold text-ivory/45" aria-hidden="true">
                          → {DATA_PIPELINE_STAGES[index + 1].title}
                        </span>
                      ) : (
                        <span className="text-xs font-semibold text-brake-green">DESTINO BI</span>
                      )}
                    </div>

                    <h4 className="mt-2 font-display text-2xl font-black tracking-wide uppercase text-ivory">
                      {stage.title}
                    </h4>
                    <p className="text-xs font-bold tracking-wide uppercase text-ivory/65">
                      {stage.subtitle}
                    </p>
                    <p className="mt-3 text-sm leading-relaxed text-ivory/80">{stage.summary}</p>
                  </div>

                  <div className="mt-4 border-t border-ivory/10 pt-3">
                    <p className="flex items-center gap-1.5 font-mono text-[11px] font-semibold text-brake-green">
                      <CheckCircle2 className="h-3.5 w-3.5 shrink-0" aria-hidden="true" />
                      <span>{stage.technicalGuarantee}</span>
                    </p>
                  </div>
                </ArcadeCard>
              </li>
            ))}
          </ol>
        </div>

        {/* Collective Multidisciplinary Convergence */}
        <div className="mt-16">
          <div className="mb-6 flex flex-col justify-between gap-2 sm:flex-row sm:items-end">
            <div>
              <span className="inline-flex items-center gap-1.5 font-mono text-xs font-bold tracking-widest uppercase text-neon-pink">
                <Layers className="h-3.5 w-3.5" aria-hidden="true" />
                CONVERGENCIA INTERDISCIPLINARIA
              </span>
              <h3 className="mt-1 font-display text-2xl font-black tracking-wide uppercase text-ivory sm:text-3xl">
                Un producto construido desde múltiples miradas complementarias
              </h3>
            </div>
            <p className="max-w-md text-xs leading-relaxed text-ivory/70">
              Cada decisión visual, mecánica y analítica fue co-diseñada entre todas las especialidades del
              Equipo 17 con igual protagonismo.
            </p>
          </div>

          <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {PROJECT_DISCIPLINES.map((discipline) => (
              <ArcadeCard
                key={discipline.id}
                accent={discipline.accent}
                as="article"
                className="flex flex-col justify-between p-5"
              >
                <div>
                  <h4 className="font-display text-xl font-black tracking-wide uppercase text-ivory">
                    {discipline.name}
                  </h4>
                  <p className="mt-2.5 text-sm leading-relaxed text-ivory/80">
                    {discipline.contribution}
                  </p>
                </div>

                <ul className="mt-4 flex flex-wrap gap-1.5 border-t border-ivory/10 pt-3">
                  {discipline.deliverables.map((item) => (
                    <li
                      key={item}
                      className="rounded border border-ivory/15 bg-asphalt px-2.5 py-1 text-[11px] font-semibold text-ivory/75"
                    >
                      {item}
                    </li>
                  ))}
                </ul>
              </ArcadeCard>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}
