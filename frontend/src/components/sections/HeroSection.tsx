import { useState } from 'react';
import { ArrowDownRight, BarChart3, Film, Gauge, MapPin, Play } from 'lucide-react';
import { Link } from 'react-router-dom';
import { BRAND_LOGO_SRC, showcaseConfig } from '../../data/showcaseConfig';
import { ArcadeCard } from '../ui/ArcadeCard';

export function HeroSection() {
  const [showEmbedPlayer, setShowEmbedPlayer] = useState(false);
  const hasTrailer = Boolean(showcaseConfig.trailerDirectVideoUrl || showcaseConfig.trailerEmbedUrl);

  return (
    <section
      id="inicio"
      aria-labelledby="hero-heading"
      className="urban-track-bg relative overflow-hidden border-b border-ivory/15 pt-6 pb-12 sm:pt-8 sm:pb-14 lg:pt-8 lg:pb-12"
    >
      {/* Subtle kinetic speed lines — initial movement stage */}
      <div aria-hidden="true" className="pointer-events-none absolute inset-0 overflow-hidden">
        <span className="speed-line absolute top-0 left-[12%] h-36 w-[2px] bg-gradient-to-b from-transparent via-chrono-yellow/45 to-transparent" />
        <span
          className="speed-line absolute top-12 left-[52%] h-44 w-[2px] bg-gradient-to-b from-transparent via-brake-green/35 to-transparent"
          style={{ animationDelay: '1.1s' }}
        />
        <span
          className="speed-line absolute top-6 right-[14%] h-40 w-[2px] bg-gradient-to-b from-transparent via-neon-pink/40 to-transparent"
          style={{ animationDelay: '2.1s' }}
        />
      </div>

      <div className="relative mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="grid items-start gap-10 lg:grid-cols-12 lg:gap-12">
          {/* Left Column: Protagonist Identity + Core Narrative + CTAs */}
          <div className="space-y-5 lg:col-span-6">
            {/* Logo + context badges share one row so the larger logo does not push content down */}
            <div className="flex flex-col items-start gap-4 sm:flex-row sm:items-center sm:gap-6">
              <img
                src={BRAND_LOGO_SRC}
                alt="Frená a Tiempo — Logo oficial"
                width={942}
                height={446}
                className="w-[175px] shrink-0 object-contain drop-shadow-[0_0_22px_rgba(255,212,0,0.30)] sm:w-[215px] lg:w-[244px]"
              />

              <div className="flex flex-col items-start gap-2">
                <span className="arcade-chamfer-sm inline-flex max-w-full items-center gap-2 border border-chrono-yellow/50 bg-chrono-yellow/12 px-3 py-1 font-display text-[11px] font-extrabold tracking-wider uppercase text-chrono-yellow sm:text-xs sm:tracking-widest">
                  <MapPin className="h-3.5 w-3.5 shrink-0" aria-hidden="true" />
                  Reserva Ecológica → Humedales · Runner 3D
                </span>
                <span className="inline-flex items-center rounded-full border border-ivory/20 bg-asphalt-elevated px-3 py-1 text-xs font-semibold text-ivory/80">
                  {showcaseConfig.teamName} · {showcaseConfig.programName} ({showcaseConfig.programEdition})
                </span>
                <span className="inline-flex items-center rounded-full border border-ivory/15 bg-asphalt/70 px-3 py-1 text-xs font-semibold text-ivory/65">
                  Desafío impulsado por LOTBA
                </span>
              </div>
            </div>

            <h1
              id="hero-heading"
              className="font-display text-4xl leading-[0.98] font-black tracking-wide uppercase text-ivory sm:text-5xl lg:text-[3.35rem]"
            >
              Corré por Buenos Aires.{' '}
              <span className="text-chrono-yellow">Sentí la aceleración.</span>{' '}
              <span className="text-brake-green">Elegí cuándo frenar.</span>
            </h1>

            <p className="max-w-xl text-base leading-relaxed text-ivory/85 sm:text-lg">
              <strong>Frená a Tiempo</strong> es un videojuego móvil con impacto social que traduce los
              mecanismos de riesgo, racha y persecución de pérdidas de las apuestas digitales a una carrera
              en bicicleta por la Ciudad, abriendo conversación preventiva junto a{' '}
              <span className="font-semibold text-chrono-yellow">{showcaseConfig.preventiveProgramName}</span>.
            </p>

            <div data-testid="hero-ctas" className="flex flex-wrap items-center gap-3.5 pt-1">
              <Link
                to="/juego"
                className="arcade-chamfer inline-flex items-center gap-2.5 bg-chrono-yellow px-6 py-3.5 font-display text-base font-black tracking-wider uppercase text-asphalt transition-transform hover:-translate-y-0.5 hover:bg-ivory"
              >
                Descubrir el Gameplay
                <ArrowDownRight className="h-5 w-5" aria-hidden="true" />
              </Link>

              <Link
                to="/analytics"
                className="arcade-chamfer inline-flex items-center gap-2.5 border-2 border-brake-green/70 bg-brake-green/12 px-6 py-3.5 font-display text-base font-extrabold tracking-wider uppercase text-brake-green transition-colors hover:bg-brake-green hover:text-asphalt"
              >
                <BarChart3 className="h-4 w-4" aria-hidden="true" />
                Explorar Analytics DEMO
              </Link>

              {showcaseConfig.distribution.webglPlayUrl ? (
                <a
                  href={showcaseConfig.distribution.webglPlayUrl}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="arcade-chamfer-sm inline-flex items-center gap-2 border border-neon-pink/60 bg-neon-pink/15 px-4 py-3 font-display text-sm font-bold tracking-wider uppercase text-neon-pink hover:bg-neon-pink hover:text-asphalt"
                >
                  <Play className="h-4 w-4" aria-hidden="true" />
                  Jugar en navegador
                </a>
              ) : null}

              {showcaseConfig.distribution.apkDownloadUrl ? (
                <a
                  href={showcaseConfig.distribution.apkDownloadUrl}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="arcade-chamfer-sm inline-flex items-center gap-2 border border-ivory/30 bg-asphalt-card px-4 py-3 font-display text-sm font-bold tracking-wider uppercase text-ivory hover:border-chrono-yellow hover:text-chrono-yellow"
                >
                  Descargar APK Android
                </a>
              ) : null}
            </div>

            {/* Quick Authentic HUD Indicators */}
            <dl className="grid grid-cols-3 gap-3 border-t border-ivory/12 pt-4">
              <div>
                <dt className="text-xs font-semibold tracking-wider uppercase text-ivory/60">Sesión áulica</dt>
                <dd className="font-display text-2xl font-black text-chrono-yellow">5–8 MIN</dd>
              </div>
              <div>
                <dt className="text-xs font-semibold tracking-wider uppercase text-ivory/60">Freno voluntario</dt>
                <dd className="font-display text-2xl font-black text-brake-green">100% ACTIVO</dd>
              </div>
              <div>
                <dt className="text-xs font-semibold tracking-wider uppercase text-ivory/60">Datos personales</dt>
                <dd className="font-display text-2xl font-black text-neon-pink">0 PII</dd>
              </div>
            </dl>
          </div>

          {/* Right Column: Official Trailer & Authentic HUD Stage (aligned to top of Hero logo) */}
          <div data-testid="hero-trailer-col" className="lg:col-span-6">
            <ArcadeCard accent="yellow" className="p-4 sm:p-5">
              <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                <div className="flex items-center gap-2">
                  <span className="inline-block h-2.5 w-2.5 rounded-full bg-brake-green" aria-hidden="true" />
                  <span className="font-display text-xs font-extrabold tracking-widest uppercase text-chrono-yellow">
                    {hasTrailer ? 'Trailer Oficial · Gameplay' : 'Escenario Oficial · Trailer en Integración'}
                  </span>
                </div>
                <span className="rounded bg-asphalt-elevated px-2.5 py-0.5 font-mono text-[11px] text-ivory/70">
                  UNITY 6 · ANDROID 3D
                </span>
              </div>

              {showcaseConfig.trailerDirectVideoUrl ? (
                <div className="aspect-video w-full overflow-hidden rounded border border-ivory/15 bg-black">
                  <video
                    src={showcaseConfig.trailerDirectVideoUrl}
                    controls
                    preload="metadata"
                    className="h-full w-full object-cover"
                  >
                    Tu navegador no soporta reproducción de video HTML5.
                  </video>
                </div>
              ) : showcaseConfig.trailerEmbedUrl && showEmbedPlayer ? (
                <div className="aspect-video w-full overflow-hidden rounded border border-ivory/15 bg-black">
                  <iframe
                    src={showcaseConfig.trailerEmbedUrl}
                    title="Trailer oficial de Frená a Tiempo"
                    loading="lazy"
                    allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                    allowFullScreen
                    className="h-full w-full border-0"
                  />
                </div>
              ) : (
                <div className="relative flex min-h-[260px] w-full flex-col justify-between gap-2 overflow-hidden rounded border border-ivory/15 bg-gradient-to-br from-[#16181d] via-[#121317] to-[#1d1f27] p-3.5 sm:aspect-video sm:p-4">
                  {/* Top HUD Strip using authentic Unity sprites */}
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <div className="flex items-center gap-2 rounded border border-chrono-yellow/35 bg-asphalt/85 px-2.5 py-1">
                      <img
                        src="/assets/hud/gem.png"
                        alt="Gema del HUD"
                        className="h-4 w-4 object-contain sm:h-5 sm:w-5"
                      />
                      <span className="font-display text-xs font-extrabold tracking-wider uppercase text-chrono-yellow">
                        Racha × Multiplicador
                      </span>
                    </div>

                    <div className="flex items-center gap-2 rounded border border-brake-green/40 bg-asphalt/85 px-2.5 py-1">
                      <img
                        src="/assets/hud/brake-arrow.png"
                        alt="Botón Frenar del HUD"
                        className="h-4 w-4 object-contain sm:h-5 sm:w-5"
                      />
                      <span className="font-display text-xs font-extrabold tracking-wider uppercase text-brake-green">
                        Frenar disponible
                      </span>
                    </div>
                  </div>

                  {/* Center Authentic Brand & Play Trigger / Prepared State */}
                  <div className="my-auto flex flex-col items-center py-1 text-center">
                    <div className="relative mb-2 flex items-center justify-center">
                      <img
                        src="/assets/branding/wheel-icon.png"
                        alt=""
                        aria-hidden="true"
                        className="h-14 w-14 object-contain opacity-25 sm:h-16 sm:w-16"
                      />
                      {showcaseConfig.trailerEmbedUrl ? (
                        <button
                          type="button"
                          onClick={() => setShowEmbedPlayer(true)}
                          className="absolute inline-flex items-center gap-2 rounded-full bg-chrono-yellow px-5 py-2 font-display text-sm font-black tracking-wider uppercase text-asphalt shadow-lg hover:bg-ivory"
                        >
                          <Play className="h-4 w-4 fill-current" aria-hidden="true" />
                          Reproducir Trailer
                        </button>
                      ) : (
                        <img
                          src="/assets/branding/button-play.png"
                          alt="Iconografía original de inicio de Frená a Tiempo"
                          className="absolute h-9 w-auto object-contain drop-shadow sm:h-10"
                        />
                      )}
                    </div>

                    <p className="font-display text-base font-extrabold tracking-wider uppercase text-ivory sm:text-lg">
                      {showcaseConfig.trailerEmbedUrl
                        ? 'Trailer Oficial Listo para Reproducir'
                        : 'Espacio Preparado para el Trailer Oficial'}
                    </p>
                    <p className="mt-0.5 max-w-md text-xs leading-snug text-ivory/70">
                      Componente listo para integrar el corte definitivo capturado desde Unity 6, utilizando
                      únicamente activos originales del HUD sin imágenes simuladas.
                    </p>
                  </div>

                  {/* Bottom Route Progress HUD */}
                  <div className="rounded border border-ivory/12 bg-asphalt/90 px-3 py-2">
                    <div className="flex flex-wrap items-center justify-between gap-x-2 gap-y-1 text-[10px] font-bold tracking-wider uppercase sm:text-[11px]">
                      <span className="text-brake-green">Salida: Reserva Ecológica</span>
                      <span className="flex items-center gap-1 text-chrono-yellow">
                        <Gauge className="h-3.5 w-3.5" aria-hidden="true" />
                        Corredor Porteño
                      </span>
                      <span className="text-neon-pink">Desafío Final: Humedales</span>
                    </div>
                    <div className="mt-1.5 h-1.5 w-full overflow-hidden rounded-full bg-asphalt-elevated">
                      <div className="h-full w-2/3 bg-gradient-to-r from-brake-green via-chrono-yellow to-neon-pink" />
                    </div>
                  </div>
                </div>
              )}

              <div className="mt-3 flex flex-wrap items-center justify-between gap-2 text-xs text-ivory/65">
                <span className="inline-flex items-center gap-1.5">
                  <Film className="h-3.5 w-3.5 text-chrono-yellow" aria-hidden="true" />
                  Activos visuales auténticos exportados del proyecto Unity
                </span>
                <span>Desafío impulsado por LOTBA</span>
              </div>
            </ArcadeCard>
          </div>
        </div>
      </div>
    </section>
  );
}
