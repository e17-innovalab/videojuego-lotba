import { showcaseConfig } from '../../data/showcaseConfig';
import { TEAM_MEMBERS } from '../../data/team';
import { ArcadeCard } from '../ui/ArcadeCard';
import { SectionHeading } from '../ui/SectionHeading';

function LinkedInIcon() {
  return (
    <svg viewBox="0 0 24 24" fill="currentColor" className="h-4 w-4 shrink-0" aria-hidden="true">
      <path d="M19 3a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h14m-.5 15.5v-5.3a3.26 3.26 0 0 0-3.26-3.26c-.85 0-1.84.52-2.28 1.3v-1.11h-2.79v8.37h2.79v-4.93c0-.77.62-1.4 1.39-1.4a1.4 1.4 0 0 1 1.4 1.4v4.93h2.75M6.88 8.56a1.68 1.68 0 0 0 1.68-1.68c0-.93-.75-1.69-1.68-1.69a1.69 1.69 0 0 0-1.69 1.69c0 .93.76 1.68 1.69 1.68m1.39 9.94v-8.37H5.5v8.37h2.77z" />
    </svg>
  );
}

function GitHubIcon() {
  return (
    <svg viewBox="0 0 24 24" fill="currentColor" className="h-4 w-4 shrink-0" aria-hidden="true">
      <path d="M12 2A10 10 0 0 0 2 12c0 4.42 2.87 8.17 6.84 9.5.5.08.66-.23.66-.5v-1.69c-2.77.6-3.36-1.34-3.36-1.34-.46-1.16-1.11-1.47-1.11-1.47-.91-.62.07-.6.07-.6 1 .07 1.53 1.03 1.53 1.03.87 1.52 2.34 1.07 2.91.83.09-.65.35-1.09.63-1.34-2.22-.25-4.55-1.11-4.55-4.92 0-1.11.38-2 1.03-2.71-.1-.25-.45-1.29.1-2.64 0 0 .84-.27 2.75 1.02.79-.22 1.65-.33 2.5-.33.85 0 1.71.11 2.5.33 1.91-1.29 2.75-1.02 2.75-1.02.55 1.35.2 2.39.1 2.64.65.71 1.03 1.6 1.03 2.71 0 3.82-2.34 4.66-4.57 4.91.36.31.69.92.69 1.85V21c0 .27.16.59.67.5C19.14 20.16 22 16.42 22 12A10 10 0 0 0 12 2z" />
    </svg>
  );
}

export function TeamSection() {
  return (
    <section
      id="equipo"
      aria-labelledby="equipo-heading"
      className="relative border-b border-ivory/15 bg-[#15171c] py-16 sm:py-24"
    >
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <span id="equipo-heading" className="sr-only">
          Equipo 17 de desarrollo de Frená a Tiempo
        </span>

        <div className="flex flex-col justify-between gap-6 lg:flex-row lg:items-end">
          <SectionHeading
            eyebrow="Etapa 05 · Equipo 17"
            routeMarker={`${showcaseConfig.programName} · ${showcaseConfig.programEdition}`}
            title="Las personas detrás del desafío"
            description="Un equipo multidisciplinario que reúne tecnología, creatividad y compromiso para transformar una experiencia de juego en una herramienta de concientización y prevención."
            accent="pink"
          />

          <div className="flex items-center gap-3 self-start rounded border border-ivory/15 bg-asphalt-card px-4 py-3 lg:self-end">
            <img
              src="/assets/branding/innovalab-equipo17.png"
              alt="Insignia innova.lab Equipo 17"
              className="h-11 w-auto rounded object-contain"
            />
            <div className="text-xs">
              <p className="font-display text-sm font-black tracking-wider uppercase text-chrono-yellow">
                {showcaseConfig.teamName}
              </p>
              <p className="text-ivory/70">Jerarquía horizontal · Co-creación</p>
            </div>
          </div>
        </div>

        {/* Equal visual hierarchy grid across all members regardless of discipline */}
        <div className="mt-12 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
          {TEAM_MEMBERS.map((member) => {
            const hasLinks = Boolean(member.linkedin || member.github);

            return (
              <ArcadeCard
                key={member.id}
                accent="neutral"
                as="article"
                className="flex h-full flex-col justify-between p-6 motion-safe:transition-all motion-safe:duration-200 hover:-translate-y-0.5 hover:border-chrono-yellow/45"
              >
                <div>
                  <div className="flex items-center gap-4">
                    <div className="h-20 w-20 shrink-0 overflow-hidden rounded-full border-2 border-chrono-yellow/65 bg-asphalt">
                      <img
                        src={member.photo}
                        alt={`Fotografía de ${member.name}`}
                        className="h-full w-full object-cover object-top"
                      />
                    </div>

                    <div className="min-w-0">
                      <span className="inline-block rounded border border-chrono-yellow/35 bg-chrono-yellow/10 px-2.5 py-0.5 font-mono text-[10px] font-bold tracking-widest uppercase text-chrono-yellow">
                        {member.role}
                      </span>
                      <h3 className="mt-1.5 font-display text-2xl font-black tracking-wide uppercase text-ivory">
                        {member.name}
                      </h3>
                    </div>
                  </div>

                  {member.bio ? (
                    <p className="mt-4 text-sm leading-relaxed text-ivory/80">{member.bio}</p>
                  ) : null}
                </div>

                {hasLinks ? (
                  <div className="mt-5 flex flex-wrap gap-2 border-t border-ivory/10 pt-3">
                    {member.linkedin ? (
                      <a
                        href={member.linkedin}
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label={`Perfil de LinkedIn de ${member.name}`}
                        className="inline-flex items-center gap-1.5 rounded border border-ivory/20 bg-asphalt px-3 py-1.5 text-xs font-bold tracking-wider uppercase text-ivory motion-safe:transition-colors hover:border-chrono-yellow hover:text-chrono-yellow focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-chrono-yellow"
                      >
                        <LinkedInIcon />
                        LinkedIn
                      </a>
                    ) : null}
                    {member.github ? (
                      <a
                        href={member.github}
                        target="_blank"
                        rel="noopener noreferrer"
                        aria-label={`Perfil de GitHub de ${member.name}`}
                        className="inline-flex items-center gap-1.5 rounded border border-ivory/20 bg-asphalt px-3 py-1.5 text-xs font-bold tracking-wider uppercase text-ivory motion-safe:transition-colors hover:border-chrono-yellow hover:text-chrono-yellow focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-chrono-yellow"
                      >
                        <GitHubIcon />
                        GitHub
                      </a>
                    ) : null}
                  </div>
                ) : null}
              </ArcadeCard>
            );
          })}
        </div>
      </div>
    </section>
  );
}
