import { ExternalLink, Users } from 'lucide-react';
import { showcaseConfig } from '../../data/showcaseConfig';
import { TEAM_MEMBERS } from '../../data/team';
import { ArcadeCard } from '../ui/ArcadeCard';
import { SectionHeading } from '../ui/SectionHeading';

function getInitials(name: string): string {
  const parts = name
    .replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ0-9\s]/g, ' ')
    .trim()
    .split(/\s+/)
    .filter(Boolean);
  if (parts.length === 0) return 'E17';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase();
}

export function TeamSection() {
  const hasPlaceholders = TEAM_MEMBERS.some((member) => member.isPlaceholder);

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
            title="Las personas detrás de Frená a Tiempo"
            description="Un equipo interdisciplinario reunido en innova.lab para demostrar que un videojuego con identidad propia puede combinar calidad técnica, sensibilidad estética y compromiso preventivo."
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
          {TEAM_MEMBERS.map((member) => (
            <ArcadeCard
              key={member.id}
              accent="neutral"
              as="article"
              className="flex h-full flex-col justify-between p-6"
            >
              <div>
                <div className="flex items-center gap-4">
                  {member.photoUrl ? (
                    <img
                      src={member.photoUrl}
                      alt={`Fotografía de ${member.name}`}
                      loading="lazy"
                      className="h-16 w-16 shrink-0 rounded-full border-2 border-chrono-yellow/60 object-cover"
                    />
                  ) : (
                    <div
                      aria-hidden="true"
                      className="flex h-16 w-16 shrink-0 items-center justify-center rounded-full border-2 border-chrono-yellow/50 bg-asphalt font-display text-xl font-black tracking-wider text-chrono-yellow"
                    >
                      {getInitials(member.name)}
                    </div>
                  )}

                  <div className="min-w-0">
                    <span className="inline-block rounded border border-chrono-yellow/35 bg-chrono-yellow/10 px-2.5 py-0.5 font-mono text-[10px] font-bold tracking-widest uppercase text-chrono-yellow">
                      {member.discipline}
                    </span>
                    <h3 className="mt-1 font-display text-2xl font-black tracking-wide uppercase text-ivory">
                      {member.name}
                    </h3>
                    <p className="text-xs font-semibold text-ivory/75">{member.role}</p>
                  </div>
                </div>

                <p className="mt-4 text-sm leading-relaxed text-ivory/80">{member.bio}</p>
              </div>

              <div className="mt-5 border-t border-ivory/10 pt-3">
                {member.links.length > 0 ? (
                  <div className="flex flex-wrap gap-2">
                    {member.links.map((link) => (
                      <a
                        key={`${member.id}-${link.label}`}
                        href={link.url}
                        target="_blank"
                        rel="noopener noreferrer"
                        className="inline-flex items-center gap-1.5 rounded border border-ivory/20 bg-asphalt px-3 py-1 text-xs font-bold tracking-wider uppercase text-ivory hover:border-chrono-yellow hover:text-chrono-yellow"
                      >
                        {link.label}
                        <ExternalLink className="h-3 w-3" aria-hidden="true" />
                      </a>
                    ))}
                  </div>
                ) : (
                  <span className="inline-flex items-center gap-1.5 text-xs text-ivory/55">
                    <Users className="h-3.5 w-3.5 text-chrono-yellow" aria-hidden="true" />
                    Perfil profesional en carga autorizada
                  </span>
                )}
              </div>
            </ArcadeCard>
          ))}
        </div>

        {hasPlaceholders ? (
          <p className="mt-6 text-center text-xs text-ivory/55">
            Estructura parametrizada en <code className="text-chrono-yellow">src/data/team.ts</code> lista para
            incorporar nombres, roles definitivos, fotografías y perfiles autorizados por cada integrante del
            Equipo 17.
          </p>
        ) : null}
      </div>
    </section>
  );
}
