import { ArrowLeft, Database } from 'lucide-react';
import { Link } from 'react-router-dom';
import { AnalyticsSection } from '../components/sections/AnalyticsSection';

const ANALYTICAL_DIMENSIONS = [
  'Resumen ejecutivo',
  'Comportamiento',
  'Decisiones',
  'Recuperación'
] as const;

export default function AnalyticsPage() {
  return (
    <>
      {/* Compact Header: keeps the Looker Studio DEMO dashboard as protagonist */}
      <section className="urban-track-bg border-b border-ivory/15 pt-5 pb-5 sm:pt-7 sm:pb-6">
        <div className="mx-auto max-w-[1440px] px-3 sm:px-4 lg:px-6">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <Link
              to="/"
              className="inline-flex items-center gap-1.5 rounded border border-ivory/15 bg-asphalt-card px-2.5 py-1 text-xs font-bold tracking-wider uppercase text-ivory/80 transition-colors hover:border-chrono-yellow hover:text-chrono-yellow"
            >
              <ArrowLeft className="h-3.5 w-3.5" aria-hidden="true" />
              Volver al Inicio
            </Link>

            <span className="inline-flex items-center gap-1.5 rounded-full border border-ivory/15 bg-asphalt-elevated px-3 py-1 font-mono text-[11px] font-semibold text-ivory/75">
              <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-brake-green" />
              KM 6.0 · ANALYTICS DEMO
            </span>
          </div>

          <div className="mt-4 grid gap-4 lg:grid-cols-12 lg:items-end">
            <div className="lg:col-span-7">
              <h1 className="font-display text-3xl leading-none font-black tracking-wide uppercase text-ivory sm:text-4xl lg:text-5xl">
                Comprender para prevenir.
              </h1>
              <p className="mt-2.5 max-w-3xl text-sm leading-relaxed text-ivory/85 sm:text-base">
                Cada decisión dentro de Frená a Tiempo genera información que permite comprender las
                interacciones de los jugadores y contribuir al desarrollo de futuras estrategias educativas y
                preventivas.
              </p>
            </div>

            <div className="flex flex-wrap items-center gap-1.5 lg:col-span-5 lg:justify-end">
              {ANALYTICAL_DIMENSIONS.map((dimension, index) => (
                <span
                  key={dimension}
                  className="inline-flex items-center gap-1.5 rounded border border-ivory/15 bg-asphalt-card/90 px-2.5 py-1 text-xs font-semibold text-ivory/85"
                >
                  <span className="font-mono text-[10px] font-bold text-chrono-yellow">
                    0{index + 1}
                  </span>
                  {dimension}
                </span>
              ))}
            </div>
          </div>

          {/* Mandatory Fictitious & Non-Clinical Notice */}
          <div
            role="note"
            aria-label="Aviso obligatorio sobre datos ficticios"
            className="mt-4 flex items-start gap-3 rounded border border-chrono-yellow/55 bg-chrono-yellow/10 px-3.5 py-2.5 sm:items-center"
          >
            <Database className="mt-0.5 h-4 w-4 shrink-0 text-chrono-yellow sm:mt-0" aria-hidden="true" />
            <p className="text-xs leading-relaxed text-ivory/90 sm:text-sm">
              Este dashboard contiene exclusivamente datos ficticios y sintéticos generados con fines
              demostrativos. No representa resultados de estudiantes reales ni constituye una herramienta de
              diagnóstico clínico.
            </p>
          </div>
        </div>
      </section>

      <AnalyticsSection />
    </>
  );
}
