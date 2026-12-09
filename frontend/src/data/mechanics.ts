import type { GameEndingOutcome, GameMechanic, RouteStop } from '../types/showcase';

export const ROUTE_STOPS: RouteStop[] = [
  {
    id: 'reserva-ecologica',
    kmLabel: 'TRAMO 01 · SALIDA',
    zone: 'Reserva Ecológica',
    tempo: 'Movimiento inicial · Control pleno',
    accent: 'green',
    description:
      'El recorrido configurado en Unity comienza en la Reserva Ecológica. Ritmo manejable para leer carriles, esquivar los primeros obstáculos y familiarizarse con el botón FRENAR.'
  },
  {
    id: 'la-boca',
    kmLabel: 'TRAMO 02 · RITMO',
    zone: 'La Boca',
    tempo: 'Corredor portuario · Primeras transiciones',
    accent: 'yellow',
    description:
      'Tras la primera transición, el trayecto entra en La Boca: las rachas de gemas elevan el multiplicador y cada portal propone acelerar a cambio de menos margen de reacción.'
  },
  {
    id: 'obelisco',
    kmLabel: 'TRAMO 03 · EXPOSICIÓN',
    zone: 'Obelisco',
    tempo: 'Centro porteño · Gemas rosas y tráfico',
    accent: 'pink',
    description:
      'Al atravesar el Obelisco y la zona céntrica crece la densidad de vehículos, aparecen gemas rosas en carriles comprometidos y se intensifica la tentación de «casi ganar».'
  },
  {
    id: 'palermo',
    kmLabel: 'TRAMO 04 · TENSIÓN',
    zone: 'Palermo',
    tempo: 'Velocidad sostenida · Recupero post-choque',
    accent: 'yellow',
    description:
      'El corredor norte exige lectura rápida bajo alta velocidad: tras cada impacto aparecen bifurcaciones para intentar recuperar gemas asumiendo mayor exposición.'
  },
  {
    id: 'humedales',
    kmLabel: 'TRAMO 05 · DESAFÍO FINAL',
    zone: 'Humedales',
    tempo: 'Lluvia, niebla y máxima presión · Prueba final',
    accent: 'red',
    description:
      'Etapa final del recorrido en Unity: lluvia, visibilidad reducida por niebla, pulsos cromáticos al cambiar de carril y aceleración progresiva donde reconocer los propios límites lo define todo.'
  }
];

export const GAME_MECHANICS: GameMechanic[] = [
  {
    id: 'gems-streak',
    tag: 'RECOMPENSA VARIABLE',
    title: 'Gemas, Rachas y Multiplicador',
    hudIcon: '/assets/hud/gem.png',
    hudIconAlt: 'Icono oficial de gema del HUD de Frená a Tiempo',
    accent: 'yellow',
    inTrackSummary:
      'Encadenar gemas sin chocar eleva la racha activa y el multiplicador en el HUD, reforzando la sensación de dominio inmediato sobre la pista.',
    bettingMirror:
      'Traduce a lenguaje jugable los esquemas de refuerzo intermitente y rachas ganadoras que sostienen la permanencia en plataformas de apuestas digitales.',
    conversationTrigger:
      '¿Cómo cambia tu percepción del riesgo cuando venís en racha y sentís que no podés cortar ahora?',
    telemetrySignal: 'Rachas máximas, gemas recolectadas y variación del ritmo tras perder el multiplicador.'
  },
  {
    id: 'pink-near-miss',
    tag: 'SESGO DE «CASI GANAR»',
    title: 'Gemas Rosas y Efecto Near-Miss',
    hudIcon: '/assets/hud/gem.png',
    hudIconAlt: 'Icono de gema especial asociada a alto riesgo',
    accent: 'pink',
    inTrackSummary:
      'Ubicadas junto a obstáculos densos o carriles cerrados, prometen un salto grande de puntaje y dejan la sensación de haber estado «a milímetros» incluso cuando rozás el choque.',
    bettingMirror:
      'Representa el efecto «casi ganar» (near-miss): un resultado fallido que el cerebro interpreta como señal de éxito inminente en lugar de advertencia.',
    conversationTrigger:
      'Cuando pasaste raspando por una gema difícil, ¿lo leíste como señal de peligro o como invitación a intentarlo de nuevo?',
    telemetrySignal: 'Intentos sobre carriles de alta exposición y eventos inmediatos posteriores al roce.'
  },
  {
    id: 'speed-transitions',
    tag: 'ESCALADA DE VELOCIDAD',
    title: 'Decisiones de Aceleración en Transición',
    hudIcon: '/assets/hud/turbo-bolt.png',
    hudIconAlt: 'Icono oficial de rayo turbo del HUD',
    accent: 'yellow',
    inTrackSummary:
      'Al cerrar cada tramo urbano, el jugador decide si sube un nivel de velocidad a cambio de mayor multiplicador o mantiene un ritmo manejable.',
    bettingMirror:
      'Espeja la escalada gradual de apuesta y frecuencia: cada incremento parece pequeño por separado, pero comprime drásticamente el tiempo para decidir con claridad.',
    conversationTrigger:
      '¿Elegiste acelerar porque tenías margen real de control o porque el ritmo anterior ya parecía «poco»?',
    telemetrySignal: 'Elecciones de velocidad por transición y tasa de colisión en el tramo inmediatamente posterior.'
  },
  {
    id: 'loss-recovery',
    tag: 'PERSECUCIÓN DE PÉRDIDAS',
    title: 'Bifurcación de Recupero tras Choques',
    hudIcon: '/assets/hud/result-recover.png',
    hudIconAlt: 'Icono oficial de recupero del HUD',
    accent: 'red',
    inTrackSummary:
      'Después de perder gemas en un impacto, se habilita un desvío más angosto y veloz que ofrece recuperar rápido lo perdido asumiendo mayor probabilidad de nuevo choque.',
    bettingMirror:
      'Modela el loss chasing (persecución de pérdidas): el impulso de redoblar el riesgo inmediatamente después de perder para «volver a quedar empatado».',
    conversationTrigger:
      'Después de un golpe fuerte, ¿qué pesa más: cuidar lo que todavía tenés o intentar recuperar ya mismo lo que se perdió?',
    telemetrySignal: 'Oportunidades de recupero ofrecidas, aceptadas, rechazadas y desenlace de cada intento.'
  },
  {
    id: 'voluntary-brake',
    tag: 'AGENCIA DEL JUGADOR',
    title: 'Frenado Voluntario Siempre Disponible',
    hudIcon: '/assets/hud/brake-arrow.png',
    hudIconAlt: 'Icono oficial de frenado voluntario del HUD',
    accent: 'green',
    inTrackSummary:
      'En cualquier instante del recorrido —desde la salida hasta el tramo final en Humedales—, mantener accionado FRENAR desacelera progresivamente la bicicleta hasta cerrar la partida por decisión propia.',
    bettingMirror:
      'Rompe la lógica tradicional del endless runner donde solo se termina perdiendo: acá retirarse a tiempo es una acción legítima, consciente y valiosa.',
    conversationTrigger:
      '¿Qué señales internas o de la pista te ayudan a reconocer el momento justo para frenar y hablarlo?',
    telemetrySignal: 'Segundo exacto del frenado voluntario, tramo del recorrido y contexto previo de presión o pérdida.'
  }
];

export const GAME_ENDINGS: GameEndingOutcome[] = [
  {
    id: 'brake',
    title: 'Frenado Voluntario',
    badge: 'DECISIÓN AUTÓNOMA',
    hudIcon: '/assets/hud/brake-arrow.png',
    accent: 'green',
    inGameQuote:
      '«Elegiste frenar. ¿Qué te ayudó a tomar esa decisión? En las apuestas, las ganas de ganar o recuperar lo perdido pueden empujarte a seguir. También podés frenar y hablarlo.»',
    pedagogicalMeaning:
      'Valida la capacidad de poner un límite propio antes del desborde, aun cuando el juego invitaba a seguir sumando.'
  },
  {
    id: 'route_complete',
    title: 'Recorrido Completado',
    badge: 'FIN DEL RECORRIDO · HUMEDALES',
    hudIcon: '/assets/hud/result-flag.png',
    accent: 'yellow',
    inGameQuote:
      '«Llegaste a la meta. ¿Qué ganaste y qué quedó en el camino? Saber cuándo parar también es ganar.»',
    pedagogicalMeaning:
      'Invita a revisar el costo asumido durante el trayecto y desarma la idea de que completar la ruta sea la única forma de éxito.'
  },
  {
    id: 'overload',
    title: 'Sobrecarga por Choques',
    badge: 'PÉRDIDA DE CONTROL',
    hudIcon: '/assets/hud/result-warning.png',
    accent: 'red',
    inGameQuote:
      '«La carrera se detuvo tras varios choques seguidos. ¿En qué momento sentiste que ya no tenías el control? ¿Qué señal te habría ayudado a frenar antes?»',
    pedagogicalMeaning:
      'Transforma la frustración del choque encadenado en una lectura retrospectiva sobre señales tempranas de aceleración y persecución de pérdidas.'
  }
];
