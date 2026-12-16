import type { BrandAccent } from '../types/showcase';

export interface RouteMeta {
  path: '/' | '/juego' | '/proposito' | '/analytics' | '/tecnologia' | '/equipo';
  navLabel: string;
  routeStageLabel: string;
  progressPercent: number;
  title: string;
  description: string;
  cardEyebrow: string;
  cardTitle: string;
  cardSummary: string;
  accent: BrandAccent;
}

export const SHOWCASE_ROUTES: RouteMeta[] = [
  {
    path: '/',
    navLabel: 'Inicio',
    routeStageLabel: 'KM 0 · INICIO · RESERVA',
    progressPercent: 16,
    title: 'Frená a Tiempo — Videojuego Educativo · Equipo 17 · innova.lab',
    description:
      'Página pública oficial de Frená a Tiempo: runner 3D urbano en bicicleta desde la Reserva Ecológica hasta el desafío final en Humedales para abrir conversación preventiva sobre apuestas digitales.',
    cardEyebrow: 'PORTADA',
    cardTitle: 'Inicio y Trailer',
    cardSummary: 'Presentación general del proyecto, trailer oficial y accesos al recorrido completo.',
    accent: 'yellow'
  },
  {
    path: '/juego',
    navLabel: 'Juego',
    routeStageLabel: 'KM 2.5 · EN PISTA · RITMO Y FRENO',
    progressPercent: 34,
    title: 'El Videojuego y Mecánicas — Frená a Tiempo',
    description:
      'Explorá el recorrido completo (Reserva Ecológica, La Boca, Obelisco, Palermo y Humedales), las mecánicas de racha, gemas rosas, recupero post-choque y el botón FRENAR siempre disponible.',
    cardEyebrow: '01 · VIDEOJUEGO',
    cardTitle: 'Gameplay y Mecánicas',
    cardSummary:
      'Recorrido por Buenos Aires hasta Humedales, gemas rosas («casi ganar»), recupero post-choque y frenado voluntario.',
    accent: 'pink'
  },
  {
    path: '/proposito',
    navLabel: 'Propósito',
    routeStageLabel: 'KM 4.2 · PROPÓSITO Y REFLEXIÓN',
    progressPercent: 52,
    title: 'Propósito Educativo y Reflexión — Frená a Tiempo',
    description:
      'Cómo una partida de 5 a 8 minutos funciona como disparador pedagógico no clínico junto a Hablar es Ganar, más la reflexión final.',
    cardEyebrow: '02 · IMPACTO SOCIAL',
    cardTitle: 'Propósito y Reflexión',
    cardSummary:
      'Abordaje preventivo no clínico para adolescentes junto a Hablar es Ganar y el manifiesto de cierre reflexivo.',
    accent: 'yellow'
  },
  {
    path: '/analytics',
    navLabel: 'Analytics DEMO',
    routeStageLabel: 'KM 6.0 · ANALYTICS DEMO',
    progressPercent: 68,
    title: 'Analytics DEMO (Datos Ficticios) — Frená a Tiempo',
    description:
      'Explorá el tablero público Analytics DEMO con 107 partidas sintéticas en 12 jornadas ficticias para estrategias educativas y preventivas.',
    cardEyebrow: '03 · EVIDENCIA DEMO',
    cardTitle: 'Analytics DEMO',
    cardSummary:
      'Exploración ampliada del dashboard Looker Studio DEMO con datos 100% ficticios y lectura pedagógica de sus 4 vistas.',
    accent: 'green'
  },
  {
    path: '/tecnologia',
    navLabel: 'Tecnología',
    routeStageLabel: 'KM 8.0 · ARQUITECTURA OFFLINE-FIRST',
    progressPercent: 84,
    title: 'Tecnología y Disciplinas — Frená a Tiempo',
    description:
      'Recorrido completo del dato anónimo desde Unity 6 y persistencia local hasta PostgreSQL y Looker Studio, construido entre todas las disciplinas.',
    cardEyebrow: '04 · INGENIERÍA',
    cardTitle: 'Tecnología y Disciplinas',
    cardSummary:
      'Pipeline offline-first de 6 etapas (Unity → Persistencia → Backend → PostgreSQL → Vistas → BI) y trabajo interdisciplinario.',
    accent: 'yellow'
  },
  {
    path: '/equipo',
    navLabel: 'Equipo 17',
    routeStageLabel: 'KM 9.5 · HUMEDALES · EQUIPO 17',
    progressPercent: 100,
    title: 'Equipo 17 — innova.lab · Frená a Tiempo',
    description:
      'Conocé al Equipo 17 de innova.lab (2da Edición) detrás del diseño, desarrollo, arte, datos y calidad de Frená a Tiempo.',
    cardEyebrow: '05 · CREADORES',
    cardTitle: 'Equipo 17',
    cardSummary:
      'Integrantes de innova.lab 2da Edición con igual jerarquía en game design, desarrollo, arte, UX, datos y QA.',
    accent: 'pink'
  }
];

export const NOT_FOUND_META = {
  routeStageLabel: 'DESVÍO · RUTA NO ENCONTRADA',
  progressPercent: 0,
  title: 'Página no encontrada (404) — Frená a Tiempo',
  description: 'La ruta solicitada no existe en el sitio oficial de Frená a Tiempo. Volvé al inicio.'
};

export function getRouteMeta(pathname: string): RouteMeta | null {
  const normalized = pathname.length > 1 && pathname.endsWith('/') ? pathname.slice(0, -1) : pathname;
  return SHOWCASE_ROUTES.find((route) => route.path === normalized) ?? null;
}
