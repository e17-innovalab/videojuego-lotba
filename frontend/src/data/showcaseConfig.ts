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

  // Media slots prepared for final cut without inventing fake gameplay images
  trailerEmbedUrl: import.meta.env.VITE_TRAILER_EMBED_URL || null,
  trailerDirectVideoUrl: import.meta.env.VITE_TRAILER_VIDEO_URL || null,
  gameplayCaptures: [],

  // Public Analytics DEMO only (107 synthetic sessions across 12 simulated journeys)
  analyticsDemoExternalUrl:
    'https://datastudio.google.com/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0',
  analyticsDemoEmbedUrl:
    'https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG',

  // Optional external institutional logo & build distribution links (subject to authorization)
  lotbaLogoUrl: '/assets/branding/lotba-logo.jpg',
  distribution: {
    apkDownloadUrl: import.meta.env.VITE_APK_DOWNLOAD_URL || null,
    webglPlayUrl: import.meta.env.VITE_WEBGL_PLAY_URL || null
  }
};

/**
 * Official Frená a Tiempo logo, transparent variant.
 * Derived 1:1 from game/Assets/_LOTBA_Game/Branding/Android Icons/Foreground-432.png by
 * removing ONLY the flat square app-icon background and the adaptive-icon safe-zone margin
 * (the logo's own black outline, colors and shapes are untouched). Tightly cropped so the
 * rendered height equals the visible logo height.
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
