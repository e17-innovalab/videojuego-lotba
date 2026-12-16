import { ExternalLink, Github, ShieldCheck } from 'lucide-react';
import { Link } from 'react-router-dom';
import { showcaseConfig, BRAND_LOGO_SRC } from '../../data/showcaseConfig';

export function Footer() {
  return (
    <footer className="border-t border-ivory/15 bg-[#0e0f12] text-ivory">
      <div className="mx-auto max-w-7xl px-4 py-14 sm:px-6 lg:px-8">
        <div className="grid gap-10 lg:grid-cols-12 lg:items-start">
          {/* Protagonist Game Brand */}
          <div className="space-y-4 lg:col-span-5">
            <Link to="/" className="inline-block" aria-label="Frená a Tiempo — Inicio">
              <img
                src={BRAND_LOGO_SRC}
                alt="Frená a Tiempo — Identidad oficial del videojuego"
                width={942}
                height={446}
                className="h-16 w-auto object-contain"
              />
            </Link>
            <p className="max-w-md text-sm leading-relaxed text-ivory/75">
              Videojuego educativo y preventivo sobre mecanismos de apuestas digitales en adolescentes.
              Un corredor urbano 3D desde la Reserva Ecológica hasta el desafío final en Humedales creado para abrir
              conversación a tiempo.
            </p>
            <div className="inline-flex items-center gap-2 rounded border border-brake-green/35 bg-brake-green/10 px-3 py-1.5 text-xs font-semibold text-brake-green">
              <ShieldCheck className="h-4 w-4 shrink-0" aria-hidden="true" />
              <span>Herramienta pedagógica no clínica · 0 datos personales · Analytics DEMO sintético</span>
            </div>
          </div>

          {/* Institutional & Ecosystem Credits */}
          <div className="space-y-4 lg:col-span-4">
            <h3 className="font-display text-sm font-extrabold tracking-widest uppercase text-chrono-yellow">
              Créditos del Proyecto y Ecosistema
            </h3>

            <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-1">
              <div className="flex items-center gap-3 rounded border border-ivory/12 bg-asphalt-card/80 p-3">
                <img
                  src="/assets/branding/innovalab-equipo17.png"
                  alt="innova.lab 2da Edición — Equipo 17"
                  className="h-11 w-auto shrink-0 rounded object-contain"
                />
                <div className="text-xs">
                  <p className="font-bold text-ivory">
                    {showcaseConfig.teamName} · {showcaseConfig.programName}
                  </p>
                  <p className="text-ivory/65">{showcaseConfig.programEdition} · Desarrollo multidisciplinario</p>
                </div>
              </div>

              <div className="flex items-center gap-3 rounded border border-ivory/12 bg-asphalt-card/80 p-3">
                <img
                  src="/assets/branding/hablar-es-ganar.png"
                  alt="Programa preventivo Hablar es Ganar"
                  className="h-11 w-auto shrink-0 rounded bg-ivory/95 p-1 object-contain"
                />
                <div className="text-xs">
                  <p className="font-bold text-ivory">{showcaseConfig.preventiveProgramName}</p>
                  <p className="text-ivory/65">Marco de conversación y prevención con adolescentes</p>
                </div>
              </div>

              <div className="flex items-center gap-3 rounded border border-ivory/12 bg-asphalt-card/80 p-3">
                {showcaseConfig.lotbaLogoUrl ? (
                  <span className="flex h-11 shrink-0 items-center justify-center rounded bg-black px-2 py-1">
                    <img
                      src={showcaseConfig.lotbaLogoUrl}
                      alt={showcaseConfig.challengeSponsor}
                      className="h-9 w-auto object-contain"
                    />
                  </span>
                ) : (
                  <span className="inline-flex h-10 w-10 shrink-0 items-center justify-center rounded border border-chrono-yellow/40 bg-chrono-yellow/10 font-display text-xs font-black tracking-wider text-chrono-yellow">
                    LOTBA
                  </span>
                )}
                <div className="text-xs">
                  <p className="font-bold text-ivory">Desafío impulsado por LOTBA</p>
                  <p className="text-ivory/65">Lotería de la Ciudad de Buenos Aires</p>
                </div>
              </div>
            </div>
          </div>

          {/* Quick Multi-Page Navigation & Public Links */}
          <div className="space-y-4 lg:col-span-3">
            <h3 className="font-display text-sm font-extrabold tracking-widest uppercase text-chrono-yellow">
              Explorar Secciones
            </h3>
            <ul className="space-y-2 text-sm text-ivory/80">
              <li>
                <Link to="/juego" className="hover:text-chrono-yellow">
                  El Videojuego · Reserva → Humedales
                </Link>
              </li>
              <li>
                <Link to="/proposito" className="hover:text-chrono-yellow">
                  Propósito educativo y reflexión
                </Link>
              </li>
              <li>
                <Link to="/analytics" className="hover:text-chrono-yellow">
                  Tablero Analytics DEMO
                </Link>
              </li>
              <li>
                <Link to="/tecnologia" className="hover:text-chrono-yellow">
                  Tecnología y disciplinas
                </Link>
              </li>
              <li>
                <Link to="/equipo" className="hover:text-chrono-yellow">
                  Integrantes del Equipo 17
                </Link>
              </li>
            </ul>

            <div className="flex flex-col gap-2 pt-2">
              <a
                href={showcaseConfig.repositoryUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-2 text-xs font-bold tracking-wider uppercase text-ivory/85 hover:text-chrono-yellow"
              >
                <Github className="h-4 w-4" aria-hidden="true" />
                Repositorio oficial en GitHub
                <ExternalLink className="h-3.5 w-3.5" aria-hidden="true" />
              </a>
              <a
                href={showcaseConfig.analyticsDemoExternalUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="inline-flex items-center gap-2 text-xs font-bold tracking-wider uppercase text-brake-green hover:text-chrono-yellow"
              >
                Looker Studio · Analytics DEMO
                <ExternalLink className="h-3.5 w-3.5" aria-hidden="true" />
              </a>
            </div>
          </div>
        </div>

        <div className="mt-10 flex flex-col justify-between gap-3 border-t border-ivory/10 pt-6 text-xs text-ivory/55 sm:flex-row sm:items-center">
          <p>
            {showcaseConfig.gameTitle} · Desarrollado por {showcaseConfig.teamName} ({showcaseConfig.programName}{' '}
            {showcaseConfig.programEdition}).
          </p>
          <p>
            Este sitio es la carta pública de presentación del proyecto y exhibe únicamente indicadores DEMO ficticios.
          </p>
        </div>
      </div>
    </footer>
  );
}
