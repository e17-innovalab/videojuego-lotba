import { ArrowLeft, Compass } from 'lucide-react';
import { Link } from 'react-router-dom';
import { ArcadeCard } from '../components/ui/ArcadeCard';

export default function NotFoundPage() {
  return (
    <section
      aria-labelledby="not-found-heading"
      className="urban-track-bg flex min-h-[65vh] items-center py-20"
    >
      <div className="mx-auto max-w-2xl px-4 text-center sm:px-6">
        <ArcadeCard accent="red" className="p-8 sm:p-12">
          <span className="inline-flex h-12 w-12 items-center justify-center rounded border border-overload-red/50 bg-overload-red/15 text-overload-red">
            <Compass className="h-6 w-6" aria-hidden="true" />
          </span>

          <p className="mt-4 font-mono text-xs font-bold tracking-widest uppercase text-overload-red">
            Error 404 · Desvío fuera de pista
          </p>

          <h1
            id="not-found-heading"
            className="mt-2 font-display text-4xl font-black tracking-wide uppercase text-ivory sm:text-5xl"
          >
            Esta calle no está en el recorrido
          </h1>

          <p className="mt-4 text-sm leading-relaxed text-ivory/75 sm:text-base">
            La dirección que buscaste no existe o cambió de ubicación. Podés retomar el camino
            principal desde el inicio de <strong>Frená a Tiempo</strong>.
          </p>

          <div className="mt-8 flex justify-center">
            <Link
              to="/"
              className="arcade-chamfer inline-flex items-center gap-2.5 bg-chrono-yellow px-6 py-3.5 font-display text-base font-black tracking-wider uppercase text-asphalt transition-transform hover:-translate-y-0.5 hover:bg-ivory"
            >
              <ArrowLeft className="h-5 w-5" aria-hidden="true" />
              Volver al Inicio
            </Link>
          </div>
        </ArcadeCard>
      </div>
    </section>
  );
}
