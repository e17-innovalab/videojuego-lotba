import { MANDATORY_CLOSING_LINES, showcaseConfig } from '../../data/showcaseConfig';

/**
 * Section 7 — Deliberate Visual Deceleration.
 * Contrasts intentionally with the kinetic Neo-Arcade energy of preceding sections:
 * zero speed lines, zero grid noise, generous negative space, calm typography,
 * and verbatim rendering of MANDATORY_CLOSING_LINES.
 */
export function ReflectionSection() {
  return (
    <section
      id="reflexion"
      aria-labelledby="reflexion-heading"
      className="relative bg-[#0f1013] py-24 sm:py-32 lg:py-36"
    >
      <div className="mx-auto max-w-4xl px-4 text-center sm:px-6 lg:px-8">
        <div className="inline-flex items-center gap-2 rounded-full border border-brake-green/35 bg-brake-green/8 px-4 py-1.5">
          <span aria-hidden="true" className="h-2 w-2 rounded-full bg-brake-green" />
          <span
            id="reflexion-heading"
            className="font-display text-xs font-extrabold tracking-[0.2em] uppercase text-brake-green"
          >
            Velocidad 0 · Pausa Consciente
          </span>
        </div>

        <div className="mt-12 space-y-5 sm:space-y-7">
          {MANDATORY_CLOSING_LINES.map((line, index) => {
            const isFinalLine = index === MANDATORY_CLOSING_LINES.length - 1;
            return (
              <p
                key={line}
                className={
                  isFinalLine
                    ? 'pt-3 font-display text-3xl leading-tight font-black tracking-wide text-chrono-yellow sm:text-4xl lg:text-5xl'
                    : 'font-display text-2xl leading-snug font-bold tracking-wide text-ivory/92 sm:text-3xl lg:text-4xl'
                }
              >
                {line}
              </p>
            );
          })}
        </div>

        <div className="mx-auto mt-14 h-px w-24 bg-ivory/20" aria-hidden="true" />

        <div className="mt-10 flex flex-col items-center gap-4">
          <p className="max-w-xl text-sm leading-relaxed text-ivory/70 sm:text-base">
            Frenar a tiempo en el juego es apenas el comienzo. Cuando algo empieza a pesar o acelerar de más,
            ponerlo en palabras con otros abre una salida real.
          </p>
          <div className="mt-2 inline-flex items-center gap-3 rounded-full border border-ivory/15 bg-asphalt-card/80 px-5 py-2.5">
            <img
              src="/assets/branding/hablar-es-ganar.png"
              alt="Hablar es Ganar"
              className="h-7 w-auto rounded bg-ivory px-1.5 py-0.5 object-contain"
            />
            <span className="font-display text-sm font-extrabold tracking-wider uppercase text-ivory/90">
              {showcaseConfig.preventiveProgramName} · {showcaseConfig.gameTitle}
            </span>
          </div>
        </div>
      </div>
    </section>
  );
}
