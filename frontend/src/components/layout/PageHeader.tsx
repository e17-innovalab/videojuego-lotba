import { ArrowLeft } from 'lucide-react';
import { Link } from 'react-router-dom';
import type { BrandAccent } from '../../types/showcase';

interface PageHeaderProps {
  eyebrow: string;
  routeMarker: string;
  title: string;
  description: string;
  accent?: BrandAccent;
}

const EYEBROW_BADGE: Record<BrandAccent, string> = {
  yellow: 'border-chrono-yellow/50 bg-chrono-yellow/12 text-chrono-yellow',
  pink: 'border-neon-pink/50 bg-neon-pink/12 text-neon-pink',
  green: 'border-brake-green/50 bg-brake-green/12 text-brake-green',
  red: 'border-overload-red/50 bg-overload-red/12 text-overload-red'
};

export function PageHeader({
  eyebrow,
  routeMarker,
  title,
  description,
  accent = 'yellow'
}: PageHeaderProps) {
  return (
    <section className="urban-track-bg border-b border-ivory/15 pt-8 pb-10 sm:pt-12 sm:pb-14">
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
          <Link
            to="/"
            className="inline-flex items-center gap-2 rounded border border-ivory/15 bg-asphalt-card px-3 py-1.5 text-xs font-bold tracking-wider uppercase text-ivory/80 transition-colors hover:border-chrono-yellow hover:text-chrono-yellow"
          >
            <ArrowLeft className="h-3.5 w-3.5" aria-hidden="true" />
            Volver al Inicio
          </Link>

          <span className="inline-flex items-center gap-1.5 rounded-full border border-ivory/15 bg-asphalt-elevated px-3 py-1 font-mono text-xs font-semibold text-ivory/75">
            <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-chrono-yellow" />
            {routeMarker}
          </span>
        </div>

        <span
          className={`arcade-chamfer-sm inline-flex items-center border px-3 py-1 font-display text-xs font-extrabold tracking-widest uppercase ${EYEBROW_BADGE[accent]}`}
        >
          {eyebrow}
        </span>

        <h1 className="mt-4 max-w-4xl font-display text-4xl leading-[0.98] font-black tracking-wide uppercase text-ivory sm:text-5xl lg:text-6xl">
          {title}
        </h1>

        <p className="mt-4 max-w-3xl text-base leading-relaxed text-ivory/82 sm:text-lg">
          {description}
        </p>
      </div>
    </section>
  );
}
