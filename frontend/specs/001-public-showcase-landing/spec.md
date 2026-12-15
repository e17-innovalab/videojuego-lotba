# Especificación de Producto (`spec.md`) — Página Pública Oficial de *Frená a Tiempo*

- **Feature ID:** `001-public-showcase-landing`
- **Rama Git:** `feat/frontend-showcase`
- **Directorio raíz del módulo:** `frontend/`

---

## 1. Visión General y Posicionamiento

**Frená a Tiempo** es un videojuego *runner* 3D urbano en bicicleta (recorrido continuo por hitos de Buenos Aires, desde La Boca hasta el Obelisco) desarrollado por el **Equipo 17 de innova.lab (2da Edición)** a partir de un desafío impulsado por **LOTBA**.

La página web pública constituye la **carta de presentación oficial del lanzamiento del videojuego** ante el público general, asistentes al Demo Day, instituciones educativas, reclutadores IT/gaming, profesionales de tecnología y potenciales colaboradores. Debe transmitir la energía visual de un lanzamiento indie con impacto social —**nunca** la apariencia de un trámite estatal, portal institucional o backoffice administrativo— y ser una pieza que cada integrante del Equipo 17 pueda compartir con orgullo en su LinkedIn o portfolio profesional.

---

## 2. Perfiles de Usuario e Historias Clave

1. **US-01 — Visitante general / Asistente al Demo Day:**
   - *Como* visitante que escanea un QR o recibe el enlace del proyecto, *quiero* comprender en menos de 15 segundos qué es *Frená a Tiempo*, ver su estética/trailer y entender por qué frenar voluntariamente es una mecánica central, *para* conectar con la propuesta lúdica y su mensaje preventivo.
2. **US-02 — Docente / Referente de institución educativa:**
   - *Como* educador de nivel secundario, *quiero* entender cómo una partida de 5 a 8 minutos traduce mecanismos de las apuestas (recompensa inmediata, racha, «casi ganar», intento de recuperar pérdidas y presión por seguir) en un disparador de conversación grupal no clínico, *para* valorar su aplicación en talleres escolares junto a *Hablar es Ganar*.
3. **US-03 — Profesional de tecnología / Recruiter / Jurado técnico:**
   - *Como* evaluador técnico o recruiter, *quiero* explorar la arquitectura integral del producto (Unity 6 Android offline-first, ingesta resiliente en Node/Express, modelo relacional e idempotente en PostgreSQL/Supabase y capa BI) y probar el dashboard **Analytics DEMO**, *para* apreciar la solidez multidisciplinaria y la calidad de ingeniería del Equipo 17.
4. **US-04 — Integrante del Equipo 17:**
   - *Como* miembro del equipo creador, *quiero* contar con una sección dedicada a las disciplinas, roles, fotografías y enlaces profesionales autorizados del Equipo 17, con previsualización impecable en redes (Open Graph), *para* exhibir el proyecto como caso real en mi portfolio y LinkedIn.

---

## 3. Arquitectura de Información Definitiva (7 Secciones + Footer)

### Navegación Superior (Sticky HUD Bar)
- Barra flotante translúcida con estética HUD neo-arcade: logo de **Frená a Tiempo**, anclas suaves a `Propósito`, `Gameplay`, `Analytics DEMO`, `Tecnología` y `Equipo 17`, más CTA rápido **Ver Trailer** / **Explorar Demo BI**.

### Sección 1 — Hero: Lanzamiento, Identidad y Trailer
- **Protagonista:** Logo oficial de **Frená a Tiempo**, badge contextual sutil (*«Un proyecto del Equipo 17 · innova.lab 2da Edición · Desafío impulsado por LOTBA»*).
- **Mensaje principal:** Titular de alto impacto en `PP Neue Corp Narrow Ultrabold` sobre recorrer la ciudad a toda velocidad, enfrentar la tentación de seguir arriesgando y descubrir que **tener el control también es elegir cuándo frenar**.
- **Showcase audiovisual (Trailer):** Reproductor destacado en marco biselado estilo arcade para el trailer oficial (`16:9` o formato adaptable con modo *Cinema/Modal* y estado visual curado con arte/HUD oficial mientras se integra la URL definitiva del video).
- **CTAs principales:** `Ver trailer`, `Conocer las mecánicas` y `Explorar Analytics DEMO` *(más slot opcional parametrizado para descarga de APK / WebGL sujeto a autorización)*.

### Sección 2 — Propósito y Problemática
- **El contexto:** La exposición temprana de adolescentes a dinámicas de apuestas digitales diseñadas para sostener la permanencia (recompensas intermitentes, ilusión de control, persecución de pérdidas).
- **El enfoque de *Frená a Tiempo*:** En lugar de sermones teóricos o tests diagnósticos, propone **vivir en primera persona** esas tensiones dentro de una metáfora segura (una carrera urbana en bicicleta con gemas y puntos, sin dinero real ni simbología de casino) durante **5 a 8 minutos**, habilitando luego una conversación honesta en el aula o en familia en sintonía con **Hablar es Ganar**.
- **Aclaración ética explícita:** El videojuego es un **disparador pedagógico y preventivo**; no mide adicción, no etiqueta conductas individuales ni constituye una evaluación clínica.

### Sección 3 — El Videojuego: Recorrido, Gameplay y Mecánicas
- **Recorrido urbano por Buenos Aires:** Progresión visual continua en bicicleta por carriles urbanos reconocibles (desde **La Boca** hasta el **Obelisco**, integrando zonas y transiciones dinámicas de la ciudad).
- **Mecánicas interactivas explicadas como espejo preventivo (tarjetas interactivas / selector de mecánicas con iconografía real del HUD):**
  1. **Gemas, Rachas y Multiplicadores:** La atracción de la recompensa inmediata y el costo emocional de no dejar caer una racha activa.
  2. **Gemas Rosas y «Casi Ganar» (*Near-Miss*):** La sensación de haber estado a centímetros de lograrlo que empuja a intentar «una más».
  3. **Aceleración Progresiva y Decisiones en Transición:** Elegir entre mantener el ritmo o comprar más velocidad asumiendo menor margen de reacción.
  4. **Zonas de Recupero tras una Pérdida (*Loss Chasing*):** Tras chocar y perder puntos/gemas, la bifurcación tienta a entrar en un reto más exigente para recuperar lo perdido, exponiendo a nuevas pérdidas.
  5. **Frenado Voluntario Siempre Disponible:** El botón **FRENAR** está presente en todo momento sin castigos ni trabas: detenerse a tiempo es un cierre válido y consciente de la partida (*«Vos marcaste el final»*), contrastado con la llegada a meta o la pérdida de control por sobrecarga de choques.

### Sección 4 — Analytics: De la Partida a la Estrategia Educativa (Exclusivo DEMO)
- **Narrativa de valor:** Explicación clara de cómo las decisiones anónimas tomadas durante una jornada escolar (tendencia a acelerar tras perder, tasa de aceptación de recupero, momentos de frenado voluntario) se transforman en indicadores agregados que ayudan a educadores y equipos preventivos a orientar talleres y futuras estrategias educativas, **sin recolectar jamás datos personales de estudiantes**.
- **Aviso obligatorio y prominente de Datos Ficticios:** Badge e indicador explícito: *«Entorno Analytics DEMO — Visualización pública construida exclusivamente con datos sintéticos y ficticios (107 partidas en 12 jornadas simuladas)»*.
- **Exploración interactiva del Dashboard DEMO:**
  - Visor interactivo embebido del dashboard oficial **Looker Studio DEMO** (`https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`) con controles de vista completa y botón directo **Abrir Dashboard DEMO en nueva pestaña** (`https://datastudio.google.com/u/0/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`).
  - Guía rápida de las 4 páginas del tablero (*Resumen ejecutivo*, *Toma de decisiones y frenado*, *Pérdidas y recuperación* y *Análisis institucional*) con cifras de referencia del lote DEMO para guiar la lectura del visitante incluso desde móvil.

### Sección 5 — Tecnología y Disciplinas
- **Diagrama visual de arquitectura desacoplada y *offline-first*:**
  `Unity 6 (C# · Android · Offline-First Queue)` → `API Ingesta (Node.js · Express · Validación & Idempotencia)` → `PostgreSQL / Supabase (RPC Transaccional & RLS)` → `Capa Analítica y BI (Vistas Seguras · Looker Studio)`.
- **Diferenciales de ingeniería destacados (lenguaje apto para recruiters y pares técnicos):**
  - Juego 100% funcional sin conexión en escuelas con conectividad inestable, con cola persistente local, compactación JSON sin pérdida y sincronización idempotente por `runId`.
  - Privacidad por diseño (*Privacy by Design*): cero PII, separación estricta de roles de base de datos y vistas analíticas de solo lectura.
  - Trabajo interdisciplinario real: **Game Design**, **Desarrollo Unity 3D & Shaders**, **Arte 3D & UI/UX**, **Backend & Ingeniería de Datos / BI**, **QA & Automatización** y **Gestión de Producto**.

### Sección 6 — Equipo 17
- Presentación del **Equipo 17 de innova.lab (2da Edición)**.
- Grilla de tarjetas profesionales con soporte para **fotografía**, **nombre**, **rol / especialidad** y **enlaces profesionales autorizados** (LinkedIn, GitHub, Behance/Portfolio), alimentada desde un único módulo tipado `src/data/team.ts` para actualización inmediata sin tocar componentes.

### Sección 7 — Reflexión Final (Cierre Obligatorio)
- Transición visual deliberada que baja la velocidad y el estímulo visual (inspirada en la pantalla de reflexión post-partida del propio juego), presentando con máxima jerarquía tipográfica el texto obligatorio **exacto**:

> Llegar no siempre es ganar.
>
> Continuar no siempre es avanzar.
>
> Detenerse no siempre es perder.
>
> Tener el control también significa saber renunciar.

- Conexión respetuosa con el programa preventivo **Hablar es Ganar**.

### Footer — Créditos e Institucionalidad
- Marca **Frená a Tiempo** (protagonista).
- Créditos claros de ecosistema:
  - Desarrollado por **Equipo 17** en **innova.lab · 2da Edición** (con logo `Splash.png` oficial).
  - Desafío impulsado por **LOTBA — Lotería de la Ciudad de Buenos Aires** y programa **Hablar es Ganar** (con logo `HablarEsGanar.png` y espacio para logo institucional de LOTBA).
- Enlace al repositorio público en GitHub (`e17-innovalab/videojuego-lotba`) y aclaración ética sobre uso educativo y datos ficticios del tablero DEMO.

---

## 4. Requisitos Funcionales y No Funcionales

- **FR-001:** Renderizar las 7 secciones obligatorias y el footer en el orden establecido, manteniendo a *Frená a Tiempo* como marca principal.
- **FR-002:** Aplicar tipografías con licencia web pública verificada (`SIL Open Font License 1.1`): `Archivo` (`Regular`/`Bold`) servida localmente desde `frontend/public/fonts/` y `Barlow Condensed` (`@fontsource/barlow-condensed`) para titulares condensados Neo-Arcade (excluyendo `PPNeueCorp-NarrowUltrabold.otf` por tratarse de una fuente comercial/trial sin licencia Webfont pública), junto con la paleta oficial de `LotbaBrandSettings`.
- **FR-003:** Soportar reproducción embebida o modal del trailer (YouTube/Vimeo/MP4 local configurable) con poster visual de alta calidad cuando el video aún no esté cargado.
- **FR-004:** Permitir explorar interactivamente las mecánicas clave del juego y su paralelismo educativo mediante controles accesibles por clic y teclado.
- **FR-005:** Integrar exclusivamente el dashboard **Analytics DEMO** con identificación inequívoca de datos ficticios, iframe responsivo con carga diferida (`loading="lazy"`) y botón de apertura directa externa.
- **FR-006:** Excluir al 100% cualquier URL, ID o mención operativa de Analytics QA, Supabase DEV, Render o credenciales.
- **FR-007:** Parametrizar en `src/data/showcaseConfig.ts` los activos aún pendientes de cierre por el equipo (URL final del trailer, fotos/links autorizados de integrantes, logo LOTBA y flag opcional de descarga APK/WebGL).
- **FR-008:** Incluir literalmente las cuatro frases obligatorias de la Sección 7 sin alteraciones de puntuación ni redacción.
- **NFR-001 (Aislamiento):** Cero cambios fuera de `frontend/`; compilación exitosa mediante `npm ci && npm run build` generando `frontend/dist/`.
- **NFR-002 (Responsive & Accesibilidad):** Layout fluido sin scroll horizontal desde `360px` hasta `1920px+`, soporte para `prefers-reduced-motion`, atributos `alt` descriptivos y navegación por teclado visible.

---

## 5. Auditoría de Recursos Existentes vs. Pendientes de Confirmación

### 5.1 Recursos ya verificados en el repositorio (se copiarán a `frontend/public/` sin modificar `game/`)
- **Logos y emblemas:**
  - `Foreground-432.png` (isotipo oficial *Frená a Tiempo* con cronómetro y rayos fucsias)
  - `logo-lotba-game.png` (placa neo-arcade biselada con cronómetro)
  - `Splash.png` (logo oficial *innova.lab · 2da Edición » Equipo 17*)
  - `HablarEsGanar.png` (wordmark oficial *HABLAR ES GANAR*)
  - Banner horizontal `README.md` (`1859×846`)
- **Tipografías:** `PPNeueCorp-NarrowUltrabold.otf`, `Archivo-Regular.ttf`, `Archivo-Bold.ttf`.
- **Iconos HUD de mecánicas:** `Diamante HUD.png`, `Turbo Bolt.png`, `Brake Ring Arrow.png`, `Speed Dial Arc.png`, `Result Flag.png`, `Result Recover.png`, `Result Warning.png`, `trophy-icon.png`, `wheel-icon.png`.
- **URL verificada de Analytics DEMO:** `https://datastudio.google.com/u/0/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`.

### 5.2 Recursos a confirmar/aportar por el Equipo 17 (parametrizados en `showcaseConfig.ts`)
1. **Trailer oficial y/o capturas 3D en carrera:** URL de YouTube/Vimeo o archivo `.mp4` + 3–4 screenshots in-game de La Boca / Obelisco / Bifurcación de Recupero.
2. **Listado definitivo autorizado del Equipo 17:** nombre visible, rol, foto cuadrada (`1:1`) y links profesionales autorizados (LinkedIn / GitHub / Portfolio) de cada integrante.
3. **Logo institucional de LOTBA** (SVG/PNG fondo transparente) para la franja de créditos del footer.
4. **Habilitación de Embed en Looker Studio DEMO:** verificar en Looker Studio (*Archivo → Insertar informe / Embed report*) si el embedding en `<iframe>` está activado para que el visor integrado cargue inline además del botón *Abrir Dashboard DEMO*.
5. **Autorización de descarga de APK o link WebGL** (desactivado por defecto en el alcance inicial).

---

## 6. Criterios de Aceptación Observables

- [x] `git diff origin/main --name-only` muestra cambios **únicamente** bajo `frontend/`.
- [x] `npm ci`, `npm run lint`, `npm run typecheck` (o `tsc -b`) y `npm run build` finalizan con código `0` dentro de `frontend/`.
- [x] Las 7 secciones y el footer se visualizan correctamente en móvil (`375×812`), tablet (`768×1024`) y escritorio (`1440×900`).
- [x] Búsqueda estática sobre `frontend/` confirma `0` apariciones de `e276afa7` (ID dashboard QA), `rjwwjiotjectdclrpjcn` (Supabase DEV), `onrender.com` o tokens.
- [x] La Sección 7 renderiza exactamente las 4 oraciones obligatorias de cierre.

---

## 7. Evolución Arquitectónica — Sitio Multipágina con React Router (`Phase 2`)

Para evitar una landing page excesivamente extensa en desplazamiento vertical manteniendo íntegra la estética *Neo-Arcade Buenos Aires*, la identidad visual y los componentes implementados en la primera entrega, el sitio evoluciona hacia una **arquitectura multipágina** con `react-router-dom`:

### 7.1 Mapa de Rutas y Composición
- **`/` (`HomePage`):** Portada compacta con el Hero original, presentación breve del producto, escenario preparado para el trailer oficial, síntesis concisa del propósito y tarjetas de acceso visual hacia las cinco rutas internas, más `Footer`. No duplica el contenido completo de las páginas internas.
- **`/juego` (`GamePage`):** Introducción visual de ruta + `GameplaySection` (recorrido La Boca → Obelisco, 5 mecánicas HUD interactivas, widget **FRENAR**, 3 desenlaces y slot de capturas reales).
- **`/proposito` (`PurposePage`):** Introducción visual de ruta + `PurposeSection` (enfoque pedagógico no clínico y *Hablar es Ganar*) + `ReflectionSection` (desaceleración visual y las 4 frases literales obligatorias).
- **`/analytics` (`AnalyticsPage`):** Introducción visual de ruta + `AnalyticsSection` con espacio amplio dedicado al tablero DEMO, modo de visualización ampliada (`Modo ampliado` / `Vista estándar`), aviso prominente de datos 100% ficticios y exclusión absoluta de QA/DEV.
- **`/tecnologia` (`TechnologyPage`):** Introducción visual de ruta + `TechnologySection` (recorrido de 6 etapas `Unity → Persistencia local → Backend → PostgreSQL → Vistas analíticas → Looker Studio` y convergencia interdisciplinaria).
- **`/equipo` (`TeamPage`):** Introducción visual de ruta + `TeamSection` (grilla horizontal de jerarquía uniforme para el Equipo 17).
- **`*` (`NotFoundPage`):** Página 404 con identidad Neo-Arcade y retorno directo a `/`.

### 7.2 Navegación, Experiencia y Despliegue
- `MainLayout` compartido con `Navbar` persistente (identificación visual de ruta activa mediante `NavLink`, indicador de progreso del recorrido adaptado al tramo de cada ruta, menú móvil accesible) y `Footer` con logo oficial de **LOTBA** (`lotba-logo.jpg`).
- `ScrollToTop` al cambiar de ruta, compatibilidad nativa con historial del navegador, carga diferida (`React.lazy` + `Suspense`) de rutas internas, transición suave respetando `prefers-reduced-motion` y títulos/metadatos diferenciados por ruta.
- `frontend/vercel.json` actualizado con `rewrites` hacia `/index.html` para soportar recarga y acceso directo a rutas internas en Vercel sin errores 404.

### 7.3 Ajustes de Jerarquía Visual y Marca (`Phase 2.1`)
- **Versión transparente del logo oficial:** Se derivó `frena-a-tiempo-logo-transparent.png` (`220×201`) a partir de `Foreground-432.png` removiendo exclusivamente el fondo cuadrado y el margen de zona segura del ícono Android, preservando íntegramente el contorno negro y los colores originales.
- **Tamaños efectivos sin márgenes muertos:** Logo del `Navbar` en `62px` en escritorio y `48px` en móviles (`h-12 lg:h-[62px]`); logo principal del `Hero` en `232px` en escritorio y `168px` en móviles (`w-[168px] sm:w-[200px] lg:w-[232px]`) con halo amarillo sutil (`drop-shadow`) y sin fondo cuadrado.
- **Composición compacta de primera pantalla:** El logo del Hero y los badges de contexto comparten fila en escritorio/tablet para mantener el titular, la propuesta de valor, ambos CTAs y el escenario oficial del trailer visibles en la primera pantalla sin recortes.

---

## 8. Integración Definitiva de Analytics DEMO (`Phase 3`)

- **URLs oficiales centralizadas en `src/data/showcaseConfig.ts`:**
  - Dashboard público: `https://datastudio.google.com/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0`
  - Embed `iframe`: `https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`
- **Protagonismo absoluto en `/analytics`:**
  - El informe embebido se renderiza directamente al ingresar a `/analytics`, sin requerir clic previo y sin tarjetas/KPIs redundantes que dupliquen métricas ya presentes dentro del tablero.
  - Se eliminó el módulo provisional `src/data/analyticsDemo.ts`.
  - Contenedor responsive `max-w-[1440px]` que respeta la proporción original `1440 × 1000` (`aspect-[1440/1000]` en tablet/escritorio, `min-h-[480px]` en móviles), sin recortes ni overflow horizontal.
- **Contenido y controles:**
  - Título `Comprender para prevenir.`, descripción educativa, las cuatro dimensiones (`Resumen ejecutivo`, `Comportamiento`, `Decisiones`, `Recuperación`) y aviso obligatorio de datos 100% ficticios y alcance no clínico.
  - Indicador de carga integrado con estética Neo-Arcade, botón **Pantalla completa** / **Salir de pantalla completa** vía Fullscreen API y botón **Abrir dashboard** en nueva pestaña (también como alternativa recomendada en móviles o redes restrictivas).
- **Criterios de aceptación:**
  - Carga efectiva sin autenticación verificada en navegador incógnito.
  - `0` referencias a QA, DEV, Legacy, PostgreSQL directo o credenciales.
  - Pruebas automatizadas del contenedor frontend distinguidas de la verificación manual/incógnito del contenido cross-origin del `iframe`.

---

## 9. Corrección del Recorrido Oficial: Destino Final Humedales (`Phase 4`)

### 9.1 Resultado de la Auditoría en Unity (solo lectura)
- `Scenes/Game.unity` asigna a `RoadStreamer.route` el asset **`Route_ReservaToPalermo.asset`** (GUID `9e0aa7f659574c54bd4eed216afff3f5`), cuyo trazado efectivo recorre **5 zonas principales**:
  1. `Zone_ReservaEcologica` (75 módulos) → transición `Zone_Transition_ReservaToLaBoca` (14 módulos)
  2. `Zone_LaBoca` (175 módulos) → transición `Zone_Transition_LaBocaToObelisco` (14 módulos)
  3. `Zone_Obelisco` (220 módulos) → transición `Zone_Transition_ObeliscoToPalermo` (16 módulos)
  4. `Zone_Palermo` (245 módulos) → transición hacia `Zone_Humedales` (21 módulos)
  5. **`Zone_Humedales`** (610 módulos + transición + tramo final `finalSectionFinishModule: 1220`, `EncounterProfile_Humedales.asset` y `ObstacleSet_Humedales.asset` con lluvia, niebla, pulso cromático por cambio de carril y aceleración progresiva).
- **Discrepancia documentada (sin modificar Unity):** La documentación histórica menciona *La Boca → Obelisco*, mientras que el `RouteDefinition` activo en `Game.unity` se denomina `Route_ReservaToPalermo`, comienza en **Reserva Ecológica** y finaliza en **Humedales**. En el sitio web se alinea el Hero a **`Reserva Ecológica → Humedales · Runner 3D`** (con **`Salida: Reserva Ecológica`** y **`Desafío Final: Humedales`** en el trailer) y en `/juego` se representa la secuencia completa real de 5 zonas (**Reserva Ecológica → La Boca → Obelisco → Palermo → Humedales**) destacando **`Humedales: la prueba final.`**

### 9.2 Consistencia Global
- Se actualizó toda referencia que presentaba al Obelisco como destino final (`HeroSection`, `GameplaySection`, `GamePage`, `TeamPage`, `Footer`, `routes.ts`, `architecture.ts`, `team.ts` e `index.html`), manteniendo al Obelisco como tramo intermedio y conservando intactas las 4 frases obligatorias de `ReflectionSection` y `/analytics`.

---

## 10. Release 1.0 y Pendientes para Próxima Versión

- **Despliegue objetivo:** Render Static Site (`Branch: main`, `Root Directory: frontend`, `Build Command: npm ci && npm run build`, `Publish Directory: dist`, `Auto-Deploy: On Commit`, `Rewrite: /* -> /index.html`).
- **Pendientes para v1.1:** Capturas reales in-game del videojuego y perfiles definitivos autorizados del Equipo 17 en `src/data/team.ts`, manteniendo intacto Analytics DEMO y todas las funcionalidades aprobadas.

---

## 11. Video Oficial de Presentación en el Hero (`Conocé Frená a Tiempo`)

- **Reproductor HTML5 nativo (sin YouTube):** Se integró el archivo oficial `/assets/video/frena-a-tiempo-presentacion.mp4` (`1920×1080`, H.264/AAC optimizado con `moov` `faststart` al inicio) mediante `<video controls playsInline preload="metadata">` en `src/data/showcaseConfig.ts` y `HeroSection.tsx`, eliminando el embed de YouTube para preservar la autoría colectiva del Equipo 17 sin atribución a un canal individual.
- **Sección y estética:** Título **`Conocé Frená a Tiempo`**, reproductor responsive `16:9` con controles nativos y pantalla completa, sin autoplay y con descripción **`Una experiencia interactiva que conecta educación, tecnología y prevención`**.

---

## 14. Portada Promocional Retro 16-bit y Galería Oficial en `/juego` (`feat/frontend-gameplay-gallery`)

- **Activos optimizados en WebP (`public/assets/captures/`):**
  - Portada promocional: `game-cover.webp` (arte retro 16-bit sin recortar logos institucionales ni superponer texto sobre la ilustración, identificada discretamente como *arte promocional*, con carga prioritaria `fetchPriority="high"`).
  - 6 capturas reales verticales en orden narrativo:
    1. `game-menu.webp` — *Comenzá tu recorrido: menú principal.*
    2. `game-reserva.webp` — *Explorá Buenos Aires: Reserva Ecológica.*
    3. `game-decisiones.webp` — *Elegí tu ritmo: decisiones y oportunidades de recuperación.*
    4. `game-obelisco.webp` — *Atravesá la ciudad: recorrido por el Obelisco.*
    5. `game-recompensas.webp` — *Enfrentá nuevos desafíos: gemas y multiplicadores.*
    6. `game-prevencion.webp` — *Hablar es ganar: mensaje de prevención.*
- **Componente reutilizable `GameplayGallery`:**
  - Marcos de smartphone oscuros y discretos (sin marcas comerciales de consolas), conservando proporción vertical original sin deformación ni recorte, con `loading="lazy"`, `width`/`height` explícitos y respeto de `prefers-reduced-motion`.
  - Distribución responsive: 4 capturas visibles en escritorio, 2 capturas visibles en tablet y carrusel horizontal táctil con flechas de navegación en móviles.
  - Ampliación mediante **Lightbox** accesible al seleccionar cualquier captura, con cierre por tecla `Escape`, clic en fondo y botón visible de cierre.

---

## 12. Consolidación Render Static Site y Seguridad v1.0.1 (`chore/render-consolidation-v101`)

- **Consolidación de plataforma:** Se retiró `frontend/vercel.json` y se consolidó **Render Static Site** como única plataforma oficial de despliegue del frontend, documentando las reglas equivalentes de seguridad (`X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`), `Rewrite` (`/* -> /index.html`), `Auto-Deploy` (`On Commit`) y caché controlada **sin `immutable` en logos, sprites y fuentes sin hash** (`/assets/branding/*`, `/assets/hud/*`, `/fonts/*`).
- **Consolidación de seguridad v1.0.1:** La corrección previa en `fix/frontend-security-audit` no había sido mergeada a `main`, por lo que `main` aún mantenía `vitest@^3.0.5` (`3.2.7`) con 3 vulnerabilidades de desarrollo (`@vitest/mocker`, `tinypool`). Se consolidó `version: "1.0.1"` y `vitest@^5.1.2` (`5.1.2`, eliminando `tinypool`), logrando `0` vulnerabilidades en `npm audit` y `npm audit --omit=dev`.

---

## 13. Fix Responsive — Mecánicas del Juego en Móviles (`fix/mobile-game-mechanics`)

- **Causa raíz identificada:** En `GameplaySection.tsx`, los ítems del grid de 2 columnas (`lg:grid-cols-12`) carecían de `min-w-0`, por lo que el `truncate` (`white-space: nowrap`) de los títulos de mecánicas expandía la grilla a `404 px` en viewports menores a `430 px` (quedando recortados por `overflow-hidden` de la sección en `320`, `360` y `390 px`). Además, la cabecera de icono y título del panel activo se alineaba a la izquierda al envolver en pantallas pequeñas.
- **Solución aplicada (solo breakpoints móviles):** Se añadió `min-w-0` a ambos ítems de la grilla y botones de pestaña, envoltura limpia de títulos en `< sm` manteniendo `sm:truncate`, padding `p-4 sm:p-8` y centrado móvil `flex-col items-center text-center sm:flex-row sm:text-left` en el encabezado del panel activo, preservando sin cambios la apariencia aprobada en escritorio (`1440 px` y `1920 px`).
- **Regresión automatizada:** `e2e/game-mechanics-responsive.spec.ts` valida contención tarjeta-por-tarjeta en `320`, `360`, `390`, `430`, `768`, `1440` y `1920 px`.

---

## 14. Integración Definitiva de Perfiles del Equipo 17 (`feat/frontend-team-profiles` y `feat/frontend-add-analia-ruiz`)

- **Perfiles reales autorizados (`src/data/team.ts`):** Nómina definitiva de los **8 integrantes** reales del **Equipo 17** ordenados alfabéticamente por apellido (`Bossio`, `Camacho`, `Churruarin`, `Cristal`, `Pereyra`, `Ruiz`, `Sanchez`, `Scagliusi`), con esquema tipado (`id`, `name`, `role`, `bio?`, `photo`, `linkedin?`, `github?`).
- **Fotografías optimizadas (`public/assets/team/*.webp`):** Conversión a WebP (`<= 512×512 px`, orientación EXIF corregida, sin ampliación artificial, peso `< 35 KB` por archivo).
- **Perfiles parciales y accesibilidad (`TeamSection.tsx`):** Encabezado **`Las personas detrás del desafío`**, grilla uniforme (`3` columnas en escritorio, `2` en tablet, `1` en móvil), enlaces externos en nueva pestaña (`rel="noopener noreferrer"`) con iconos accesibles de LinkedIn y GitHub, respeto a `prefers-reduced-motion`, y omisión limpia de biografía o enlaces cuando no están disponibles (sin botones deshabilitados ni texto inventado).

---

## 15. Descarga Oficial del Juego en `/juego` (`feat/frontend-game-download`)

- **Centralización (`src/data/showcaseConfig.ts`):** Se configuró `distribution.apkDownloadUrl` con el enlace oficial de Google Drive (`https://drive.google.com/drive/folders/11H1d9AVhVszU01qSrgyOvfl2chJRO8Oi?usp=drive_link`, sobreescribible vía `VITE_APK_DOWNLOAD_URL`).
- **CTA en `/juego` (`GameplaySection.tsx`):** Botón destacado **«Descargar juego»** con icono de descarga (`Download`) debajo de la portada promocional y antes de la galería de capturas, acompañado de la leyenda **`Disponible para Android · APK`**, apertura en nueva pestaña (`target="_blank"`, `rel="noopener noreferrer"`) y estética Neo-Arcade responsive.
