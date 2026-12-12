import { useState } from 'react';
import { Camera, Gauge, Hand, RotateCcw, ShieldAlert } from 'lucide-react';
import { GAME_ENDINGS, GAME_MECHANICS, ROUTE_STOPS } from '../../data/mechanics';
import { showcaseConfig } from '../../data/showcaseConfig';
import { ArcadeCard } from '../ui/ArcadeCard';
import { SectionHeading } from '../ui/SectionHeading';

export function GameplaySection() {
  const [selectedMechanicId, setSelectedMechanicId] = useState<string>(GAME_MECHANICS[0].id);
  const [brakeEngaged, setBrakeEngaged] = useState<boolean>(false);

  const activeMechanic =
    GAME_MECHANICS.find((item) => item.id === selectedMechanicId) ?? GAME_MECHANICS[0];

  return (
    <section
      id="gameplay"
      aria-labelledby="gameplay-heading"
      className="urban-track-bg relative overflow-hidden border-b border-ivory/15 py-16 sm:py-24"
    >
      {/* Faster kinetic speed lines representing peak rhythm & risk on Av. 9 de Julio */}
      <div aria-hidden="true" className="pointer-events-none absolute inset-0 overflow-hidden">
        <span className="speed-line-fast absolute top-0 left-[7%] h-48 w-[2px] bg-gradient-to-b from-transparent via-chrono-yellow/40 to-transparent" />
        <span
          className="speed-line-fast absolute top-16 left-[34%] h-52 w-[2px] bg-gradient-to-b from-transparent via-overload-red/35 to-transparent"
          style={{ animationDelay: '0.6s' }}
        />
        <span
          className="speed-line-fast absolute top-8 right-[24%] h-48 w-[2px] bg-gradient-to-b from-transparent via-neon-pink/40 to-transparent"
          style={{ animationDelay: '1.3s' }}
        />
        <span
          className="speed-line-fast absolute top-24 right-[6%] h-44 w-[2px] bg-gradient-to-b from-transparent via-brake-green/35 to-transparent"
          style={{ animationDelay: '1.8s' }}
        />
      </div>

      <div className="relative mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <span id="gameplay-heading" className="sr-only">
          Videojuego, gameplay y mecánicas de Frená a Tiempo
        </span>

        <SectionHeading
          eyebrow="Etapa 02 · Videojuego, Gameplay y Mecánicas"
          routeMarker="Recorrido Reserva Ecológica → La Boca → Obelisco → Palermo → Humedales"
          title="Velocidad en ascenso, tentación de recupero y el poder de frenar"
          description="Cada etapa del recorrido traduce una tensión real: sumar gemas en racha, rozar el peligro por una gema rosa, decidir si acelerás en cada transición o elegir frenar a tiempo antes o durante el desafío final en Humedales."
          accent="pink"
        />

        {/* 1. Complete Unity Route Thread */}
        <div className="mt-12">
          <div className="mb-4 flex items-center justify-between">
            <h3 className="font-display text-xl font-extrabold tracking-wider uppercase text-chrono-yellow">
              Hilo Conductor · El Recorrido Completo en 5 Zonas
            </h3>
            <span className="hidden text-xs font-semibold tracking-wider uppercase text-ivory/60 sm:inline">
              Movimiento → Velocidad → Riesgo → Humedales
            </span>
          </div>

          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
            {ROUTE_STOPS.map((stop) => (
              <ArcadeCard key={stop.id} accent={stop.accent} as="article" className="flex flex-col p-5">
                <span className="font-mono text-[11px] font-bold tracking-wider uppercase text-ivory/60">
                  {stop.kmLabel}
                </span>
                <h4 className="mt-1 font-display text-2xl font-black tracking-wide uppercase text-ivory">
                  {stop.zone}
                </h4>
                <p className="mt-1 text-xs font-bold tracking-wide uppercase text-chrono-yellow">
                  {stop.tempo}
                </p>
                <p className="mt-3 text-sm leading-relaxed text-ivory/80">{stop.description}</p>
              </ArcadeCard>
            ))}
          </div>

          {/* Featured Final Challenge Spotlight: Humedales */}
          <ArcadeCard accent="red" as="article" className="mt-6 p-6 sm:p-8">
            <div className="grid gap-6 lg:grid-cols-12 lg:items-center">
              <div className="space-y-3 lg:col-span-8">
                <span className="inline-block rounded border border-overload-red/50 bg-overload-red/12 px-3 py-1 font-mono text-xs font-bold tracking-widest uppercase text-overload-red">
                  TRAMO FINAL · ZONE_HUMEDALES
                </span>
                <h3 className="font-display text-3xl font-black tracking-wide uppercase text-ivory sm:text-4xl">
                  Humedales: la prueba final.
                </h3>
                <p className="text-sm leading-relaxed text-ivory/85 sm:text-base">
                  Después de atravesar Buenos Aires, el jugador llega a Humedales, donde todo lo aprendido
                  durante el recorrido se pone a prueba. La presión aumenta y reconocer los propios límites
                  se convierte en el verdadero desafío.
                </p>
                <p className="text-sm font-semibold leading-relaxed text-brake-green sm:text-base">
                  El freno sigue estando disponible. La decisión de continuar o detenerse sigue siendo del
                  jugador.
                </p>
              </div>

              <div className="space-y-2.5 rounded border border-ivory/15 bg-asphalt/85 p-4 lg:col-span-4">
                <p className="font-display text-xs font-extrabold tracking-widest uppercase text-chrono-yellow">
                  Condiciones reales en Humedales (Unity)
                </p>
                <ul className="space-y-1.5 text-xs leading-relaxed text-ivory/80">
                  <li>• Lluvia activa y niebla cerrada que acortan la anticipación visual.</li>
                  <li>• Aceleración progresiva en el tramo final y pulsos cromáticos al cambiar de carril.</li>
                  <li>• Mayor densidad de gemas rosas y laberintos de contenedores; frenar a tiempo sigue siendo una salida legítima.</li>
                </ul>
              </div>
            </div>
          </ArcadeCard>
        </div>

        {/* 2. Interactive Mechanics HUD Explorer */}
        <div className="mt-14 grid gap-8 lg:grid-cols-12">
          <div className="min-w-0 space-y-2.5 lg:col-span-5" role="tablist" aria-label="Mecánicas del videojuego">
            <p className="mb-3 font-display text-sm font-extrabold tracking-widest uppercase text-ivory/70">
              Seleccioná una mecánica del HUD para inspeccionarla:
            </p>
            {GAME_MECHANICS.map((mechanic) => {
              const isSelected = mechanic.id === activeMechanic.id;
              return (
                <button
                  key={mechanic.id}
                  type="button"
                  role="tab"
                  aria-selected={isSelected}
                  aria-controls={`mechanic-panel-${mechanic.id}`}
                  id={`mechanic-tab-${mechanic.id}`}
                  onClick={() => setSelectedMechanicId(mechanic.id)}
                  className={`arcade-chamfer-sm flex w-full min-w-0 items-center gap-3 border-2 px-3.5 py-3 text-left transition-all sm:gap-3.5 sm:px-4 sm:py-3.5 ${
                    isSelected
                      ? 'border-chrono-yellow bg-asphalt-elevated shadow-[0_0_24px_rgba(255,212,0,0.14)]'
                      : 'border-ivory/15 bg-asphalt-card/85 hover:border-ivory/35'
                  }`}
                >
                  <span className="flex h-10 w-10 shrink-0 items-center justify-center rounded border border-ivory/15 bg-asphalt p-1.5 sm:h-11 sm:w-11">
                    <img
                      src={mechanic.hudIcon}
                      alt={mechanic.hudIconAlt}
                      className="h-full w-full object-contain"
                    />
                  </span>
                  <div className="min-w-0 flex-1">
                    <span className="block font-mono text-[10px] font-bold tracking-widest uppercase text-chrono-yellow">
                      {mechanic.tag}
                    </span>
                    <span className="block break-words font-display text-base leading-snug font-extrabold tracking-wide uppercase text-ivory sm:truncate sm:text-lg">
                      {mechanic.title}
                    </span>
                  </div>
                </button>
              );
            })}
          </div>

          <div className="min-w-0 lg:col-span-7">
            <ArcadeCard
              accent={activeMechanic.accent}
              className="h-full p-4 sm:p-8"
            >
              <div
                id={`mechanic-panel-${activeMechanic.id}`}
                role="tabpanel"
                aria-labelledby={`mechanic-tab-${activeMechanic.id}`}
                className="flex h-full flex-col justify-between gap-6"
              >
                <div>
                  <div className="flex flex-col items-center gap-3 text-center sm:flex-row sm:items-center sm:text-left">
                    <span className="flex h-14 w-14 shrink-0 items-center justify-center rounded border border-ivory/20 bg-asphalt p-2">
                      <img
                        src={activeMechanic.hudIcon}
                        alt={activeMechanic.hudIconAlt}
                        className="h-full w-full object-contain"
                      />
                    </span>
                    <div className="min-w-0">
                      <span className="font-mono text-xs font-bold tracking-widest uppercase text-chrono-yellow">
                        {activeMechanic.tag}
                      </span>
                      <h3 className="break-words font-display text-xl font-black tracking-wide uppercase text-ivory sm:text-3xl">
                        {activeMechanic.title}
                      </h3>
                    </div>
                  </div>

                  <div className="mt-6 grid gap-4 sm:grid-cols-2">
                    <div className="rounded border border-ivory/12 bg-asphalt/75 p-4">
                      <p className="font-display text-xs font-extrabold tracking-widest uppercase text-chrono-yellow">
                        En la pista (Gameplay)
                      </p>
                      <p className="mt-2 text-sm leading-relaxed text-ivory/85">
                        {activeMechanic.inTrackSummary}
                      </p>
                    </div>

                    <div className="rounded border border-ivory/12 bg-asphalt/75 p-4">
                      <p className="font-display text-xs font-extrabold tracking-widest uppercase text-neon-pink">
                        Espejo con apuestas digitales
                      </p>
                      <p className="mt-2 text-sm leading-relaxed text-ivory/85">
                        {activeMechanic.bettingMirror}
                      </p>
                    </div>
                  </div>
                </div>

                <div className="space-y-3 border-t border-ivory/12 pt-5">
                  <div className="rounded border border-brake-green/35 bg-brake-green/10 p-4">
                    <p className="font-display text-xs font-extrabold tracking-widest uppercase text-brake-green">
                      Pregunta disparadora para el taller
                    </p>
                    <p className="mt-1 text-sm font-medium italic text-ivory">
                      «{activeMechanic.conversationTrigger}»
                    </p>
                  </div>
                  <p className="text-xs text-ivory/65">
                    <strong className="text-ivory/85">Telemetría anónima asociada:</strong>{' '}
                    {activeMechanic.telemetrySignal}
                  </p>
                </div>
              </div>
            </ArcadeCard>
          </div>
        </div>

        {/* 3. Interactive Voluntary Braking Widget + 3 Endings */}
        <div className="mt-14 grid gap-6 lg:grid-cols-12">
          <ArcadeCard
            accent={brakeEngaged ? 'green' : 'red'}
            className="flex flex-col justify-between p-6 lg:col-span-5"
          >
            <div>
              <div className="flex items-center justify-between gap-2">
                <span className="font-display text-xs font-extrabold tracking-widest uppercase text-chrono-yellow">
                  Mecánica Diferencial · Control Consciente
                </span>
                <span
                  className={`rounded px-2.5 py-0.5 font-mono text-xs font-bold ${
                    brakeEngaged
                      ? 'bg-brake-green/20 text-brake-green'
                      : 'bg-overload-red/20 text-overload-red'
                  }`}
                >
                  {brakeEngaged ? 'VELOCIDAD: 0 KM/H · PAUSA' : 'VELOCIDAD: ALTA EXIGENCIA'}
                </span>
              </div>

              <h3 className="mt-3 font-display text-2xl font-black tracking-wide uppercase text-ivory sm:text-3xl">
                {brakeEngaged
                  ? 'Elegiste frenar a tiempo'
                  : 'La pista acelera, pero el freno siempre está en tu mano'}
              </h3>

              <p className="mt-3 text-sm leading-relaxed text-ivory/80">
                {brakeEngaged
                  ? 'Al mantener FRENAR en el HUD, la bicicleta desacelera de forma progresiva y cierra la sesión validando tu autonomía. Retirarse antes del choque es una decisión activa.'
                  : 'A diferencia de un runner convencional que solo termina cuando perdés, Frená a Tiempo mantiene visible el comando FRENAR durante toda la partida.'}
              </p>
            </div>

            <div className="mt-6 space-y-3">
              <div className="flex items-center gap-3 rounded border border-ivory/15 bg-asphalt p-3">
                <Gauge
                  className={`h-5 w-5 shrink-0 ${brakeEngaged ? 'text-brake-green' : 'text-overload-red'}`}
                  aria-hidden="true"
                />
                <div className="h-2.5 flex-1 overflow-hidden rounded-full bg-asphalt-elevated">
                  <div
                    className={`h-full transition-all duration-300 ${
                      brakeEngaged
                        ? 'w-2 bg-brake-green'
                        : 'w-11/12 bg-gradient-to-r from-chrono-yellow via-neon-pink to-overload-red'
                    }`}
                  />
                </div>
              </div>

              <div className="flex flex-wrap gap-3">
                <button
                  type="button"
                  onClick={() => setBrakeEngaged((prev) => !prev)}
                  aria-pressed={brakeEngaged}
                  className={`arcade-chamfer-sm inline-flex flex-1 items-center justify-center gap-2.5 px-5 py-3.5 font-display text-base font-black tracking-wider uppercase transition-colors ${
                    brakeEngaged
                      ? 'border-2 border-ivory/30 bg-asphalt-elevated text-ivory hover:border-chrono-yellow'
                      : 'bg-brake-green text-asphalt hover:bg-ivory'
                  }`}
                >
                  {brakeEngaged ? (
                    <>
                      <RotateCcw className="h-4 w-4" aria-hidden="true" />
                      Reanudar simulación de ritmo
                    </>
                  ) : (
                    <>
                      <Hand className="h-4 w-4" aria-hidden="true" />
                      Probar botón FRENAR
                    </>
                  )}
                </button>
              </div>
            </div>
          </ArcadeCard>

          <div className="grid gap-4 sm:grid-cols-3 lg:col-span-7">
            {GAME_ENDINGS.map((ending) => (
              <ArcadeCard key={ending.id} accent={ending.accent} as="article" className="flex flex-col p-5">
                <div className="flex items-center justify-between gap-2">
                  <span className="font-mono text-[10px] font-bold tracking-widest uppercase text-ivory/65">
                    {ending.badge}
                  </span>
                  <img
                    src={ending.hudIcon}
                    alt={`Icono de desenlace: ${ending.title}`}
                    className="h-7 w-7 object-contain"
                  />
                </div>
                <h4 className="mt-3 font-display text-xl font-black tracking-wide uppercase text-ivory">
                  {ending.title}
                </h4>
                <blockquote className="mt-3 flex-1 rounded border border-ivory/10 bg-asphalt/80 p-3 text-xs leading-relaxed italic text-ivory/85">
                  {ending.inGameQuote}
                </blockquote>
                <p className="mt-3 text-xs leading-relaxed text-ivory/70">{ending.pedagogicalMeaning}</p>
              </ArcadeCard>
            ))}
          </div>
        </div>

        {/* 4. Prepared Slot for Real Gameplay Captures (no invented images) */}
        <div className="mt-12">
          {showcaseConfig.gameplayCaptures.length > 0 ? (
            <div>
              <h3 className="mb-4 font-display text-xl font-extrabold tracking-wider uppercase text-chrono-yellow">
                Capturas Oficiales en Pista
              </h3>
              <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
                {showcaseConfig.gameplayCaptures.map((capture) => (
                  <ArcadeCard key={capture.id} accent="yellow" as="article" className="overflow-hidden">
                    <img
                      src={capture.imageUrl}
                      alt={`${capture.title} — ${capture.zone}`}
                      loading="lazy"
                      className="aspect-video w-full object-cover"
                    />
                    <div className="p-4">
                      <span className="font-mono text-[11px] font-bold uppercase text-chrono-yellow">
                        {capture.zone}
                      </span>
                      <h4 className="font-display text-lg font-extrabold uppercase text-ivory">
                        {capture.title}
                      </h4>
                      <p className="mt-1 text-xs text-ivory/75">{capture.caption}</p>
                    </div>
                  </ArcadeCard>
                ))}
              </div>
            </div>
          ) : (
            <div className="rounded border border-dashed border-ivory/20 bg-asphalt-card/65 p-5 sm:flex sm:items-center sm:justify-between sm:gap-6">
              <div className="flex items-start gap-3.5">
                <span className="inline-flex h-10 w-10 shrink-0 items-center justify-center rounded border border-chrono-yellow/40 bg-chrono-yellow/10 text-chrono-yellow">
                  <Camera className="h-5 w-5" aria-hidden="true" />
                </span>
                <div>
                  <h3 className="font-display text-base font-extrabold tracking-wider uppercase text-ivory">
                    Galería preparada para capturas definitivas in-game
                  </h3>
                  <p className="mt-0.5 text-xs leading-relaxed text-ivory/70">
                    Para preservar total fidelidad con la versión Unity del Equipo 17, este módulo solo renderiza
                    capturas reales verificadas al incorporarse en <code className="text-chrono-yellow">showcaseConfig.ts</code>,
                    sin emplear imágenes ilustrativas ni material genérico.
                  </p>
                </div>
              </div>
              <span className="mt-3 inline-flex shrink-0 items-center gap-1.5 rounded bg-asphalt-elevated px-3 py-1.5 font-mono text-[11px] text-ivory/70 sm:mt-0">
                <ShieldAlert className="h-3.5 w-3.5 text-brake-green" aria-hidden="true" />
                Fidelidad 100% in-game
              </span>
            </div>
          )}
        </div>
      </div>
    </section>
  );
}
