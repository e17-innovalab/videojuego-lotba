import type { BrandAccent } from '../../types/showcase';

interface SectionHeadingProps {
  eyebrow: string;
  routeMarker?: string;
  title: string;
  description: string;
  accent?: BrandAccent;
  align?: 'left' | 'center';
}

const EYEBROW_STYLES: Record<BrandAccent, string> = {
  yellow: 'border-chrono-yellow/50 bg-chrono-yellow/10 text-chrono-yellow',
  pink: 'border-neon-pink/50 bg-neon-pink/10 text-neon-pink',
  green: 'border-brake-green/50 bg-brake-green/10 text-brake-green',
  red: 'border-overload-red/50 bg-overload-red/10 text-overload-red'
};

export function SectionHeading({
  eyebrow,
  routeMarker,
  title,
  description,
  accent = 'yellow',
  align = 'left'
}: SectionHeadingProps) {
  const alignment = align === 'center' ? 'mx-auto text-center items-center' : 'text-left items-start';

  return (
    <div className={`flex max-w-3xl flex-col gap-4 ${alignment}`}>
      <div className="flex flex-wrap items-center gap-2.5">
        <span
          className={`arcade-chamfer-sm inline-flex items-center border px-3 py-1 font-display text-xs font-extrabold tracking-widest uppercase ${EYEBROW_STYLES[accent]}`}
        >
          {eyebrow}
        </span>
        {routeMarker ? (
          <span className="inline-flex items-center gap-1.5 rounded-full border border-ivory/15 bg-asphalt-elevated px-3 py-1 text-xs font-semibold tracking-wide text-ivory/75">
            <span aria-hidden="true" className="h-1.5 w-1.5 rounded-full bg-chrono-yellow" />
            {routeMarker}
          </span>
        ) : null}
      </div>

      <h2 className="font-display text-3xl leading-[1.02] font-black tracking-wide uppercase text-ivory sm:text-4xl lg:text-5xl">
        {title}
      </h2>

      <p className="text-base leading-relaxed text-ivory/80 sm:text-lg">{description}</p>
    </div>
  );
}
