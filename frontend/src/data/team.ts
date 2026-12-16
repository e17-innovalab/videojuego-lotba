import type { TeamMember } from '../types/showcase';

/**
 * Nómina oficial del Equipo 17 (innova.lab · 2da Edición),
 * ordenada alfabéticamente por apellido.
 *
 * Cada tarjeta comparte exactamente la misma jerarquía visual en `TeamSection.tsx`.
 * Los campos opcionales (`bio`, `linkedin`, `github`) se omiten cuando no fueron provistos.
 */
export const TEAM_MEMBERS: TeamMember[] = [
  {
    id: 'ximena-bossio',
    name: 'Ximena Bossio',
    role: 'Diseño UX UI',
    bio: 'Diseñadora UX | Cofundador en projetio.lab',
    photo: '/assets/team/ximena-bossio.webp',
    linkedin: 'https://www.linkedin.com/in/ximena-boss-io-690b43136',
    github: 'https://github.com/tuhistoriaentinta-projetiolab'
  },
  {
    id: 'manfred-camacho',
    name: 'Manfred Camacho',
    role: 'Game Developer & Game Designer',
    bio: 'Ingeniero en Informática con experiencia en desarrollo de software Full-Stack y arquitectura de aplicaciones. Trabajo en proyectos que integran inteligencia artificial y desarrollo de experiencias digitales interactivas.',
    photo: '/assets/team/manfred-camacho.webp',
    linkedin: 'https://www.linkedin.com/in/manfred-camacho/',
    github: 'https://github.com/manny-dev-root'
  },
  {
    id: 'jonatan-churruarin',
    name: 'Jonatan Churruarin',
    role: 'Backend Developer | Data',
    bio: 'Data & BI | Automatización e IA aplicada | Power BI · Python · SQL | Retail & Technology | Desarrollo Backend',
    photo: '/assets/team/jonatan-churruarin.webp',
    linkedin: 'https://www.linkedin.com/in/jonatan-churruarin/',
    github: 'https://github.com/jochurru'
  },
  {
    id: 'juan-cristal',
    name: 'Juan Cristal',
    role: 'Developer Game Designer',
    bio: 'Profesional independiente en el sector Arquitectura y planificación',
    photo: '/assets/team/juan-cristal.webp',
    linkedin: 'https://www.linkedin.com/in/juan-sebastian-cristal-51200115/',
    github: 'https://github.com/juan-cristal'
  },
  {
    id: 'maximiliano-pereyra',
    name: 'Maximiliano Pereyra',
    role: 'Tester QA / Diseño UX UI',
    bio: 'Industrial Engineer & Full Stack Developer.',
    photo: '/assets/team/maximiliano-pereyra.webp',
    linkedin: 'https://www.linkedin.com/in/maximiliano-emanuel-pereyra/',
    github: 'https://github.com/maxip98'
  },
  {
    id: 'analia-ruiz',
    name: 'Analia Ruiz',
    role: 'Tester QA',
    bio: 'Capacidad analítica | Administrador de CMS | Analista de procesos de negocios | Analista funcional | Analista programador | Gestión de proyectos',
    photo: '/assets/team/analia-ruiz.webp',
    linkedin: 'https://www.linkedin.com/in/analia-ruiz/',
    github: 'https://github.com/siempreaprendiendoalgo-lgtm'
  },
  {
    id: 'stefania-sanchez',
    name: 'Stefania Sanchez',
    role: 'Testing QA',
    bio: 'QA Tester Manual Jr. | Testing Funcional | Estudiante de Análisis de Sistemas',
    photo: '/assets/team/stefania-sanchez.webp',
    linkedin: 'https://www.linkedin.com/in/s-sanchezheros/',
    github: 'https://github.com/Stefania130994'
  },
  {
    id: 'maria-eugenia-scagliusi',
    name: 'María Eugenia Scagliusi',
    role: 'Diseño UX / UI',
    bio: 'Docente de nivel inicial | Docente auxiliar de primaria | Facilitación pedagógica | Fotografía para eventos y producciones | Community Manager | Administración en marcas.',
    photo: '/assets/team/maria-eugenia-scagliusi.webp'
  }
];
