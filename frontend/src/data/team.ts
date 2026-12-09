import type { TeamMember } from '../types/showcase';

/**
 * Roster parametrizable del Equipo 17 (innova.lab · 2da Edición).
 *
 * CÓMO COMPLETAR CON DATOS AUTORIZADOS:
 * 1. Colocar fotografías opcionales autorizadas en `frontend/public/assets/team/<archivo>.webp` (o `.jpg`/`.png`).
 * 2. Reemplazar cada entrada (o agregar la cantidad exacta de integrantes) manteniendo la misma estructura.
 * 3. Todos los integrantes comparten exactamente la misma jerarquía visual en `TeamSection.tsx`,
 *    independientemente de su disciplina o rol.
 */
export const TEAM_MEMBERS: TeamMember[] = [
  {
    id: 'member-01',
    name: 'Integrante Equipo 17 · 01',
    role: 'Game Design & Experiencia Jugable',
    discipline: 'Game Design',
    photoUrl: null,
    bio: 'Diseño de mecánicas de riesgo, curva de velocidad hasta Humedales y narrativa preventiva orientada al diálogo.',
    links: [],
    isPlaceholder: true
  },
  {
    id: 'member-02',
    name: 'Integrante Equipo 17 · 02',
    role: 'Desarrollo Unity 3D & Sistemas',
    discipline: 'Unity Engineering',
    photoUrl: null,
    bio: 'Programación de gameplay móvil en Unity 6, controles de frenado progresivo e instrumentación offline-first.',
    links: [],
    isPlaceholder: true
  },
  {
    id: 'member-03',
    name: 'Integrante Equipo 17 · 03',
    role: 'Arte 3D, Entornos & Identidad Visual',
    discipline: '3D Art & UI',
    photoUrl: null,
    bio: 'Construcción estética del corredor urbano porteño, activos visuales originales y lenguaje gráfico del HUD.',
    links: [],
    isPlaceholder: true
  },
  {
    id: 'member-04',
    name: 'Integrante Equipo 17 · 04',
    role: 'UI/UX & Diseño de Interacción',
    discipline: 'UX / UI Design',
    photoUrl: null,
    bio: 'Diseño de interfaz de alta legibilidad, señales visuales de velocidad y experiencia centrada en accesibilidad.',
    links: [],
    isPlaceholder: true
  },
  {
    id: 'member-05',
    name: 'Integrante Equipo 17 · 05',
    role: 'Backend, Ingeniería de Datos & BI',
    discipline: 'Data & Backend',
    photoUrl: null,
    bio: 'Arquitectura de ingesta validada, modelado analítico en PostgreSQL y construcción del tablero DEMO en Looker Studio.',
    links: [],
    isPlaceholder: true
  },
  {
    id: 'member-06',
    name: 'Integrante Equipo 17 · 06',
    role: 'QA, Producto & Coordinación',
    discipline: 'QA & Product',
    photoUrl: null,
    bio: 'Validación integral de calidad, pruebas en dispositivos y articulación interdisciplinaria del desafío preventivo.',
    links: [],
    isPlaceholder: true
  }
];
