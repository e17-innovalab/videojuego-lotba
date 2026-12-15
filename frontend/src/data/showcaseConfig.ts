import type { ShowcaseConfig } from '../types/showcase';

/**
 * Central public configuration for Frená a Tiempo showcase.
 * SECURITY RULE: Only public DEMO resources belong here. Never place QA, DEV,
 * backend ingestion URLs, or credentials in frontend code or env variables.
 */
export const showcaseConfig: ShowcaseConfig = {
  gameTitle: 'Frená a Tiempo',
  teamName: 'Equipo 17',
  programName: 'innova.lab',
  programEdition: '2da Edición',
  challengeSponsor: 'LOTBA — Lotería de la Ciudad de Buenos Aires',
  preventiveProgramName: 'Hablar es Ganar',
  repositoryUrl: 'https://github.com/e17-innovalab/videojuego-lotba',

  // Official presentation video served natively via HTML5 <video> (no YouTube / no single-author channel)
  trailerEmbedUrl: import.meta.env.VITE_TRAILER_EMBED_URL || null,
  trailerDirectVideoUrl:
    import.meta.env.VITE_TRAILER_VIDEO_URL || '/assets/video/frena-a-tiempo-presentacion.mp4',
  gameplayCover: {
    imageUrl: '/assets/captures/game-cover.webp',
    alt: 'Portada promocional retro 16-bit de Frená a Tiempo con ciclista rumbo al Obelisco e insignias de innova.lab Equipo 17, Buenos Aires Ciudad y LOTBA',
    caption: 'Arte promocional · Ilustración retro 16-bit (no representa captura in-game)',
    width: 1024,
    height: 819
  },
  gameplayCaptures: [
    {
      id: 'menu-principal',
      title: 'Comenzá tu recorrido',
      zone: '01 · Menú Principal',
      caption: 'Menú principal.',
      alt: 'Captura real del menú principal de Frená a Tiempo con acceso a Jugar, Récords, Opciones y Salir',
      imageUrl: '/assets/captures/game-menu.webp',
      width: 462,
      height: 1024
    },
    {
      id: 'reserva-ecologica',
      title: 'Explorá Buenos Aires',
      zone: '02 · Reserva Ecológica',
      caption: 'Reserva Ecológica.',
      alt: 'Captura real del inicio del recorrido en Reserva Ecológica con ciclista, gemas, obstáculos y comando Frenar',
      imageUrl: '/assets/captures/game-reserva.webp',
      width: 462,
      height: 1024
    },
    {
      id: 'decisiones-recupero',
      title: 'Elegí tu ritmo',
      zone: '03 · Transición y Recupero',
      caption: 'Decisiones y oportunidades de recuperación.',
      alt: 'Captura real de la pantalla Elegí tu ritmo mostrando las opciones Seguir, Multiplicador y Recuperar',
      imageUrl: '/assets/captures/game-decisiones.webp',
      width: 462,
      height: 1024
    },
    {
      id: 'recorrido-obelisco',
      title: 'Atravesá la ciudad',
      zone: '04 · Obelisco',
      caption: 'Recorrido por el Obelisco.',
      alt: 'Captura real del corredor porteño aproximándose al Obelisco con tráfico urbano, gemas y velocímetro',
      imageUrl: '/assets/captures/game-obelisco.webp',
      width: 462,
      height: 1024
    },
    {
      id: 'gemas-multiplicadores',
      title: 'Enfrentá nuevos desafíos',
      zone: '05 · Gemas y Riesgo',
      caption: 'Gemas y multiplicadores.',
      alt: 'Captura real con gema rosa de alto riesgo, taxi cercano y multiplicador activo en el HUD',
      imageUrl: '/assets/captures/game-recompensas.webp',
      width: 462,
      height: 1024
    },
    {
      id: 'hablar-es-ganar',
      title: 'Hablar es ganar',
      zone: '06 · Prevención',
      caption: 'Mensaje de prevención.',
      alt: 'Captura real mostrando el mensaje Hablar es Ganar integrado sobre la pista urbana de Frená a Tiempo',
      imageUrl: '/assets/captures/game-prevencion.webp',
      width: 462,
      height: 1024
    }
  ],

  // Public Analytics DEMO only (107 synthetic sessions across 12 simulated journeys)
  analyticsDemoExternalUrl:
    'https://datastudio.google.com/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0',
  analyticsDemoEmbedUrl:
    'https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG',

  // Optional external institutional logo & official Android APK distribution link
  lotbaLogoUrl: '/assets/branding/lotba-logo.jpg',
  distribution: {
    apkDownloadUrl:
      import.meta.env.VITE_APK_DOWNLOAD_URL ||
      'https://drive.google.com/drive/folders/11H1d9AVhVszU01qSrgyOvfl2chJRO8Oi?usp=drive_link',
    webglPlayUrl: import.meta.env.VITE_WEBGL_PLAY_URL || null
  }
};

/**
 * Official horizontal Frená a Tiempo logo (transparent RGBA, 942×446).
 */
export const BRAND_LOGO_SRC = '/assets/branding/frena-a-tiempo-logo-transparent.png';

/**
 * Verbatim mandatory closing manifesto (Section 7). Do not alter wording or punctuation.
 */
export const MANDATORY_CLOSING_LINES = [
  'Llegar no siempre es ganar.',
  'Continuar no siempre es avanzar.',
  'Detenerse no siempre es perder.',
  'Tener el control también significa saber renunciar.'
] as const;
