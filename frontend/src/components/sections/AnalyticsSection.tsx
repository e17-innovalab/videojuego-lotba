import { useEffect, useRef, useState } from 'react';
import { ExternalLink, Loader2, Maximize2, Minimize2, Smartphone } from 'lucide-react';
import { showcaseConfig } from '../../data/showcaseConfig';

export function AnalyticsSection() {
  const containerRef = useRef<HTMLDivElement>(null);
  const [isLoaded, setIsLoaded] = useState(false);
  const [isFullscreen, setIsFullscreen] = useState(false);

  useEffect(() => {
    const onFullscreenChange = () => {
      setIsFullscreen(Boolean(document.fullscreenElement));
    };
    document.addEventListener('fullscreenchange', onFullscreenChange);
    return () => document.removeEventListener('fullscreenchange', onFullscreenChange);
  }, []);

  // Fallback timer so loading indicator clears even if a browser restricts cross-origin iframe load events
  useEffect(() => {
    const timer = window.setTimeout(() => setIsLoaded(true), 4500);
    return () => window.clearTimeout(timer);
  }, []);

  const handleToggleFullscreen = async () => {
    const target = containerRef.current;
    if (!target) return;

    try {
      if (document.fullscreenElement) {
        await document.exitFullscreen();
      } else if (typeof target.requestFullscreen === 'function') {
        await target.requestFullscreen();
      }
    } catch {
      // Fullscreen API can be declined in headless or restricted contexts; ignore gracefully
    }
  };

  return (
    <section
      id="analytics"
      aria-label="Tablero público Analytics DEMO"
      className="bg-[#121318] pt-3 pb-10 sm:pt-4 sm:pb-14"
    >
      <div className="mx-auto max-w-[1440px] px-2 sm:px-4 lg:px-6">
        {/* Compact Action Toolbar */}
        <div className="mb-3 flex flex-wrap items-center justify-between gap-2.5 px-1">
          <div className="flex items-center gap-2 text-xs text-ivory/75">
            <span className="inline-block h-2 w-2 rounded-full bg-brake-green" aria-hidden="true" />
            <span className="font-mono font-semibold uppercase tracking-wider text-brake-green">
              Informe público interactivo · 4 páginas y filtros activos
            </span>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <button
              type="button"
              onClick={handleToggleFullscreen}
              className="arcade-chamfer-sm inline-flex items-center gap-2 border-2 border-chrono-yellow/70 bg-chrono-yellow/12 px-3.5 py-2 font-display text-xs font-extrabold tracking-wider uppercase text-chrono-yellow transition-colors hover:bg-chrono-yellow hover:text-asphalt sm:text-sm"
            >
              {isFullscreen ? (
                <>
                  <Minimize2 className="h-4 w-4" aria-hidden="true" />
                  Salir de pantalla completa
                </>
              ) : (
                <>
                  <Maximize2 className="h-4 w-4" aria-hidden="true" />
                  Pantalla completa
                </>
              )}
            </button>

            <a
              href={showcaseConfig.analyticsDemoExternalUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="arcade-chamfer-sm inline-flex items-center gap-2 bg-brake-green px-3.5 py-2 font-display text-xs font-black tracking-wider uppercase text-asphalt transition-colors hover:bg-ivory sm:text-sm"
            >
              Abrir dashboard
              <ExternalLink className="h-4 w-4" aria-hidden="true" />
            </a>
          </div>
        </div>

        {/* Mobile helper for comfortable interaction */}
        <div className="mb-3 flex items-center justify-between gap-3 rounded border border-ivory/15 bg-asphalt-card px-3 py-2 text-xs text-ivory/80 sm:hidden">
          <span className="flex items-center gap-2">
            <Smartphone className="h-4 w-4 shrink-0 text-chrono-yellow" aria-hidden="true" />
            <span>Para explorar filtros con mayor comodidad en celular, abrí el tablero en pantalla completa o nueva pestaña.</span>
          </span>
        </div>

        {/* Responsive 1440x1000 Looker Studio Embed Container */}
        <div
          ref={containerRef}
          data-testid="analytics-embed-container"
          className={`relative w-full overflow-hidden border border-ivory/20 bg-asphalt ${
            isFullscreen
              ? 'flex h-screen w-screen flex-col'
              : 'min-h-[480px] rounded sm:min-h-0 sm:aspect-[1440/1000]'
          }`}
        >
          {isFullscreen ? (
            <div className="flex items-center justify-between border-b border-ivory/15 bg-asphalt px-4 py-2">
              <span className="font-display text-sm font-extrabold tracking-wider uppercase text-chrono-yellow">
                Frená a Tiempo · Analytics DEMO (Datos Ficticios)
              </span>
              <button
                type="button"
                onClick={handleToggleFullscreen}
                className="arcade-chamfer-sm inline-flex items-center gap-2 bg-chrono-yellow px-3.5 py-1.5 font-display text-xs font-black tracking-wider uppercase text-asphalt hover:bg-ivory"
              >
                <Minimize2 className="h-4 w-4" aria-hidden="true" />
                Salir de pantalla completa
              </button>
            </div>
          ) : null}

          {!isLoaded ? (
            <div
              role="status"
              aria-live="polite"
              className="pointer-events-none absolute inset-0 z-10 flex flex-col items-center justify-center gap-3 bg-asphalt/95 px-4 text-center"
            >
              <Loader2 className="h-8 w-8 animate-spin text-chrono-yellow" aria-hidden="true" />
              <p className="font-display text-base font-extrabold tracking-widest uppercase text-chrono-yellow">
                Cargando Analytics DEMO...
              </p>
              <p className="max-w-sm text-xs text-ivory/70">
                Conectando con el tablero público de Looker Studio (datos 100% ficticios).
              </p>
            </div>
          ) : null}

          <iframe
            src={showcaseConfig.analyticsDemoEmbedUrl}
            title="LOTBA | Frená a Tiempo | Analytics DEMO"
            onLoad={() => setIsLoaded(true)}
            allowFullScreen
            referrerPolicy="no-referrer-when-downgrade"
            sandbox="allow-storage-access-by-user-activation allow-scripts allow-same-origin allow-popups allow-popups-to-escape-sandbox"
            className={isFullscreen ? 'w-full flex-1 border-0' : 'h-full w-full border-0'}
          />
        </div>

        {/* Fallback notice if third-party cookies or network restrict embedding */}
        <p className="mt-3 px-1 text-center text-xs text-ivory/60 sm:text-right">
          ¿Tenés algún inconveniente visual con el visor embebido?{' '}
          <a
            href={showcaseConfig.analyticsDemoExternalUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="font-semibold text-brake-green underline hover:text-chrono-yellow"
          >
            Abrir dashboard directamente en Looker Studio
          </a>
          .
        </p>
      </div>
    </section>
  );
}
