import type { DataPipelineStage, ProjectDiscipline } from '../types/showcase';

export const DATA_PIPELINE_STAGES: DataPipelineStage[] = [
  {
    step: '01',
    title: 'Unity',
    subtitle: 'Cliente 3D · Unity 6 (Android)',
    accent: 'yellow',
    summary:
      'Captura decisiones significativas de partida —transiciones de velocidad, intentos de recupero, colisiones y frenado voluntario— bajo un contrato tipado sin recolectar identidad personal.',
    technicalGuarantee: 'Contrato estructurado SessionReport · 0 PII en origen'
  },
  {
    step: '02',
    title: 'Persistencia local',
    subtitle: 'Cola Offline-First en Dispositivo',
    accent: 'green',
    summary:
      'Si un taller educativo tiene conectividad inestable o nula, el reporte compacto se resguarda localmente en el dispositivo y reintenta su sincronización con backoff controlado.',
    technicalGuarantee: 'Tolerancia a desconexión en aula · Idempotencia por sesión'
  },
  {
    step: '03',
    title: 'Backend',
    subtitle: 'API REST · Node.js + Express',
    accent: 'pink',
    summary:
      'Valida integridad estructural, consistencia matemática entre resumen y eventos, autenticación de canal, control de concurrencia y límites seguros de carga antes de persistir.',
    technicalGuarantee: 'Validación estricta de esquema · Ingesta resiliente'
  },
  {
    step: '04',
    title: 'PostgreSQL',
    subtitle: 'Almacenamiento Relacional · Supabase',
    accent: 'yellow',
    summary:
      'Desacopla sesiones, eventos granulares y oportunidades de recuperación en tablas relacionales normalizadas con claves idempotentes que impiden duplicados ante reenvíos.',
    technicalGuarantee: 'Integridad referencial · Deduplicación garantizada'
  },
  {
    step: '05',
    title: 'Vistas analíticas',
    subtitle: 'Capa Semántica SQL para BI',
    accent: 'green',
    summary:
      'Transforma telemetría cruda en indicadores pedagógicos agregados: curvas de frenado, aceptación de riesgo post-pérdida y comparativas anónimas por jornada educativa.',
    technicalGuarantee: 'Métricas listas para lectura preventiva no clínica'
  },
  {
    step: '06',
    title: 'Looker Studio',
    subtitle: 'Visualización Interactiva DEMO',
    accent: 'pink',
    summary:
      'Disponibiliza tableros claros para equipos preventivos y visitantes, separando estrictamente el entorno público DEMO con datos sintéticos de cualquier entorno operativo.',
    technicalGuarantee: 'Exploración pública transparente con datos 100% ficticios'
  }
];

export const PROJECT_DISCIPLINES: ProjectDiscipline[] = [
  {
    id: 'game-design',
    name: 'Game Design & Narrativa Preventiva',
    accent: 'yellow',
    contribution:
      'Traducción de sesgos cognitivos de las apuestas digitales en mecánicas de ciclismo urbano comprensibles en sesiones de 5 a 8 minutos, sin mostrar dinero ni iconografía de casino.',
    deliverables: ['Sistemas de riesgo/recompensa', 'Bifurcación post-pérdida', 'Mensajes reflexivos de cierre']
  },
  {
    id: 'unity-engineering',
    name: 'Ingeniería Unity 3D & Gameplay',
    accent: 'green',
    contribution:
      'Construcción del runner 3D sobre Unity 6 optimizado para dispositivos móviles, física de carriles, frenado progresivo e instrumentación de telemetría offline-first.',
    deliverables: ['Controlador de bicicleta y HUD', 'Tramos hasta Humedales', 'Persistencia y transporte resiliente']
  },
  {
    id: 'art-ui-ux',
    name: 'Arte 3D, Identidad Visual & UI/UX',
    accent: 'pink',
    contribution:
      'Dirección estética Neo-Arcade porteña con paleta de alto contraste, señalética inspirada en cronómetros deportivos e interfaz legible bajo alta velocidad.',
    deliverables: ['Identidad Frená a Tiempo', 'Entornos emblemáticos CABA', 'Sistema visual de HUD y feedback']
  },
  {
    id: 'backend-data-bi',
    name: 'Backend, Ingeniería de Datos & BI',
    accent: 'yellow',
    contribution:
      'Diseño end-to-end del pipeline analítico desde la validación de contratos en Node.js y modelado PostgreSQL hasta las vistas semánticas y el tablero DEMO en Looker Studio.',
    deliverables: ['API REST validada', 'Modelo relacional y vistas BI', 'Generador sintético reproducible DEMO']
  },
  {
    id: 'qa-automation',
    name: 'QA Testing & Automatización',
    accent: 'red',
    contribution:
      'Aseguramiento integral de jugabilidad en dispositivos reales, pruebas automatizadas de contratos de datos, auditoría de integridad analítica y validación responsive.',
    deliverables: ['Pruebas en dispositivos móviles', 'Suite de regresión API y UI', 'Conciliación de indicadores BI']
  },
  {
    id: 'product-pedagogy',
    name: 'Producto & Articulación Educativa',
    accent: 'green',
    contribution:
      'Coordinación interdisciplinaria del Equipo 17 para alinear experiencia jugable, ética de datos y utilidad real como disparador de conversación junto a Hablar es Ganar.',
    deliverables: ['Visión integral del producto', 'Encuadre ético no clínico', 'Articulación con el desafío LOTBA']
  }
];
