import { useCallback, useEffect, useRef, useState } from 'react';
import { ChevronLeft, ChevronRight, Expand, X } from 'lucide-react';
import type { GameplayCapture } from '../../types/showcase';

interface GameplayGalleryProps {
  captures: GameplayCapture[];
}

export function GameplayGallery({ captures }: GameplayGalleryProps) {
  const trackRef = useRef<HTMLDivElement>(null);
  const dialogRef = useRef<HTMLDivElement>(null);
  const closeBtnRef = useRef<HTMLButtonElement>(null);
  const triggerRef = useRef<HTMLElement | null>(null);
  const wasOpenRef = useRef(false);
  const [selectedIndex, setSelectedIndex] = useState<number | null>(null);

  const selectedCapture = selectedIndex !== null ? captures[selectedIndex] ?? null : null;

  const scrollTrackByCard = (direction: -1 | 1) => {
    const track = trackRef.current;
    if (!track) return;
    const firstCard = track.querySelector<HTMLElement>('[data-gallery-card]');
    const cardWidth = firstCard ? firstCard.getBoundingClientRect().width + 16 : track.clientWidth * 0.8;
    const prefersReduced =
      typeof window.matchMedia === 'function' &&
      window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    track.scrollBy({
      left: direction * cardWidth,
      behavior: prefersReduced ? 'auto' : 'smooth'
    });
  };

  const openLightbox = useCallback((index: number, trigger: HTMLElement | null) => {
    triggerRef.current = trigger;
    setSelectedIndex(index);
  }, []);

  const closeLightbox = useCallback(() => {
    setSelectedIndex(null);
  }, []);

  const stepLightbox = useCallback(
    (delta: -1 | 1) => {
      setSelectedIndex((prev) => {
        if (prev === null || captures.length === 0) return null;
        return (prev + delta + captures.length) % captures.length;
      });
    },
    [captures.length]
  );

  useEffect(() => {
    if (selectedIndex === null) {
      if (wasOpenRef.current) {
        wasOpenRef.current = false;
        triggerRef.current?.focus();
        triggerRef.current = null;
      }
      return;
    }

    const prevOverflow = document.body.style.overflow;
    document.body.style.overflow = 'hidden';

    if (!wasOpenRef.current) {
      wasOpenRef.current = true;
      closeBtnRef.current?.focus();
    }

    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        closeLightbox();
      } else if (event.key === 'ArrowLeft') {
        stepLightbox(-1);
      } else if (event.key === 'ArrowRight') {
        stepLightbox(1);
      } else if (event.key === 'Tab') {
        const dialog = dialogRef.current;
        if (!dialog) return;
        const focusables = Array.from(
          dialog.querySelectorAll<HTMLElement>(
            'button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'
          )
        );
        if (focusables.length === 0) {
          event.preventDefault();
          return;
        }
        const first = focusables[0];
        const last = focusables[focusables.length - 1];
        const active = document.activeElement as HTMLElement | null;

        if (!active || !dialog.contains(active)) {
          event.preventDefault();
          (event.shiftKey ? last : first).focus();
        } else if (event.shiftKey && active === first) {
          event.preventDefault();
          last.focus();
        } else if (!event.shiftKey && active === last) {
          event.preventDefault();
          first.focus();
        }
      }
    };

    window.addEventListener('keydown', onKeyDown);
    return () => {
      window.removeEventListener('keydown', onKeyDown);
      document.body.style.overflow = prevOverflow;
    };
  }, [selectedIndex, closeLightbox, stepLightbox]);

  if (captures.length === 0) {
    return null;
  }

  return (
    <div id="gameplay-gallery" className="mt-14">
      <div className="mb-5 flex flex-wrap items-end justify-between gap-4">
        <div>
          <span className="font-mono text-xs font-bold tracking-widest uppercase text-brake-green">
            CAPTURAS REALES IN-GAME
          </span>
          <h3 className="mt-1 font-display text-2xl font-black tracking-wide uppercase text-ivory sm:text-3xl">
            Galería Oficial del Videojuego
          </h3>
          <p className="mt-1 text-xs leading-relaxed text-ivory/75 sm:text-sm">
            Capturas reales tomadas directamente del juego en dispositivo móvil. Tocá cualquiera para
            ampliarla.
          </p>
        </div>

        {/* Navigation Arrows (Desktop, Tablet & Mobile) */}
        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => scrollTrackByCard(-1)}
            aria-label="Desplazar galería hacia la izquierda"
            className="inline-flex h-10 w-10 items-center justify-center rounded border border-ivory/20 bg-asphalt-card text-ivory transition-colors hover:border-chrono-yellow hover:text-chrono-yellow"
          >
            <ChevronLeft className="h-5 w-5" aria-hidden="true" />
          </button>
          <button
            type="button"
            onClick={() => scrollTrackByCard(1)}
            aria-label="Desplazar galería hacia la derecha"
            className="inline-flex h-10 w-10 items-center justify-center rounded border border-ivory/20 bg-asphalt-card text-ivory transition-colors hover:border-chrono-yellow hover:text-chrono-yellow"
          >
            <ChevronRight className="h-5 w-5" aria-hidden="true" />
          </button>
        </div>
      </div>

      {/* Responsive Carousel: 4 visible on lg, 2 visible on sm/md, horizontal touch snap on mobile */}
      <div
        ref={trackRef}
        data-testid="gameplay-gallery-track"
        aria-label="Carrusel de capturas reales de Frená a Tiempo"
        className="flex snap-x snap-mandatory gap-4 overflow-x-auto pb-4 [scrollbar-color:#ffd400_#1b1d22] [scrollbar-width:thin]"
      >
        {captures.map((capture, index) => (
          <article
            key={capture.id}
            data-gallery-card
            className="w-[78%] shrink-0 snap-start sm:w-[calc((100%-1rem)/2)] lg:w-[calc((100%-3rem)/4)]"
          >
            <button
              type="button"
              onClick={(event) => openLightbox(index, event.currentTarget)}
              aria-label={`Ampliar captura: ${capture.title} — ${capture.caption}`}
              className="group flex h-full w-full flex-col rounded-2xl border border-ivory/15 bg-[#121318] p-3 text-left transition-colors hover:border-chrono-yellow/70"
            >
              {/* Discreet dark smartphone frame (no console trademarks, preserves vertical ratio) */}
              <div className="relative mx-auto w-full overflow-hidden rounded-[22px] border-[3px] border-[#2b2e37] bg-[#0a0b0e] p-1.5 shadow-lg">
                {/* Subtle speaker pill */}
                <div aria-hidden="true" className="mx-auto mb-1.5 h-1 w-12 rounded-full bg-[#2b2e37]" />

                <div className="relative aspect-[462/1024] w-full overflow-hidden rounded-[14px] bg-black">
                  <img
                    src={capture.imageUrl}
                    alt={capture.alt}
                    width={capture.width}
                    height={capture.height}
                    loading="lazy"
                    decoding="async"
                    className="h-full w-full object-contain transition-transform duration-300 group-hover:scale-[1.02]"
                  />
                  <span
                    aria-hidden="true"
                    className="absolute right-2 bottom-2 inline-flex h-8 w-8 items-center justify-center rounded-full border border-ivory/25 bg-asphalt/85 text-chrono-yellow opacity-90 transition-opacity group-hover:opacity-100"
                  >
                    <Expand className="h-4 w-4" />
                  </span>
                </div>
              </div>

              <div className="mt-3 px-1">
                <span className="font-mono text-[10px] font-bold tracking-widest uppercase text-chrono-yellow">
                  {capture.zone}
                </span>
                <h4 className="mt-0.5 font-display text-lg font-black tracking-wide uppercase text-ivory group-hover:text-chrono-yellow">
                  {capture.title}
                </h4>
                <p className="mt-0.5 text-xs text-ivory/75">{capture.caption}</p>
              </div>
            </button>
          </article>
        ))}
      </div>

      {/* Accessible Lightbox Modal */}
      {selectedCapture && selectedIndex !== null ? (
        <div
          ref={dialogRef}
          role="dialog"
          aria-modal="true"
          aria-labelledby="lightbox-capture-title"
          onClick={closeLightbox}
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/88 p-3 backdrop-blur-sm sm:p-6"
        >
          <div
            onClick={(event) => event.stopPropagation()}
            className="relative flex max-h-[94vh] w-full max-w-3xl flex-col overflow-hidden rounded-2xl border-2 border-chrono-yellow/55 bg-asphalt-card p-4 shadow-2xl sm:p-5"
          >
            <div className="mb-3 flex items-center justify-between gap-3 border-b border-ivory/12 pb-3">
              <div className="min-w-0">
                <span className="font-mono text-[11px] font-bold tracking-widest uppercase text-chrono-yellow">
                  {selectedCapture.zone} · {selectedIndex + 1} / {captures.length}
                </span>
                <h4
                  id="lightbox-capture-title"
                  className="truncate font-display text-xl font-black tracking-wide uppercase text-ivory sm:text-2xl"
                >
                  {selectedCapture.title}: {selectedCapture.caption}
                </h4>
              </div>

              <button
                ref={closeBtnRef}
                type="button"
                onClick={closeLightbox}
                aria-label="Cerrar vista ampliada"
                className="inline-flex h-10 shrink-0 items-center gap-1.5 rounded border border-ivory/25 bg-asphalt px-3 text-xs font-bold tracking-wider uppercase text-ivory hover:border-chrono-yellow hover:text-chrono-yellow"
              >
                <X className="h-4 w-4" aria-hidden="true" />
                Cerrar
              </button>
            </div>

            <div className="relative flex min-h-0 flex-1 items-center justify-center overflow-hidden rounded-xl bg-black/90 p-2">
              <button
                type="button"
                onClick={() => stepLightbox(-1)}
                aria-label="Captura anterior"
                className="absolute left-2 z-10 inline-flex h-10 w-10 items-center justify-center rounded-full border border-ivory/25 bg-asphalt/85 text-ivory hover:border-chrono-yellow hover:text-chrono-yellow"
              >
                <ChevronLeft className="h-5 w-5" aria-hidden="true" />
              </button>

              <img
                src={selectedCapture.imageUrl}
                alt={selectedCapture.alt}
                width={selectedCapture.width}
                height={selectedCapture.height}
                className="max-h-[72vh] w-auto max-w-full rounded-lg object-contain"
              />

              <button
                type="button"
                onClick={() => stepLightbox(1)}
                aria-label="Siguiente captura"
                className="absolute right-2 z-10 inline-flex h-10 w-10 items-center justify-center rounded-full border border-ivory/25 bg-asphalt/85 text-ivory hover:border-chrono-yellow hover:text-chrono-yellow"
              >
                <ChevronRight className="h-5 w-5" aria-hidden="true" />
              </button>
            </div>
          </div>
        </div>
      ) : null}
    </div>
  );
}
