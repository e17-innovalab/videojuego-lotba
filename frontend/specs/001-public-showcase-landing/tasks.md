# Lista de Tareas Ejecutables (`tasks.md`) — `001-public-showcase-landing`

> Todas las tareas se ejecutan exclusivamente dentro de `frontend/` sobre la rama `feat/frontend-showcase`.

---

## Fase 1 — Inicialización del Proyecto y Sistema de Diseño

- [x] **T001:** Inicializar `package.json`, TypeScript (`tsconfig*.json`), Vite (`vite.config.ts`) y Tailwind CSS v4 dentro de `frontend/`, generando `package-lock.json` compatible con `npm ci`.
- [x] **T002:** Auditar licencias tipográficas y copiar (sin mover ni alterar `game/`) únicamente las fuentes con licencia web abierta verificada (`Archivo-Regular.ttf`, `Archivo-Bold.ttf` bajo `SIL OFL 1.1`, incorporando `@fontsource/barlow-condensed` `SIL OFL 1.1` en lugar de `PPNeueCorp-NarrowUltrabold.otf` comercial) y los activos gráficos originales de Unity hacia `frontend/public/fonts/` y `frontend/public/assets/`.
- [x] **T003:** Configurar `frontend/index.html` (`lang="es-AR"`, favicon, título oficial, descripción y etiquetas Open Graph para LinkedIn/portfolios) y `frontend/src/index.css` (`@font-face`, tokens `@theme` de `LotbaBrandSettings`, utilidades de bordes biselados neo-arcade, ritmo visual y soporte `prefers-reduced-motion`).

## Fase 2 — Contratos de Datos y Configuración Parametrizable

- [x] **T004:** Crear `src/types/showcase.ts` y `src/data/showcaseConfig.ts` centralizando enlaces públicos (URL de Analytics DEMO, URL de embed DEMO, repositorio oficial, slots configurables para trailer/capturas reales y flags opcionales desactivados por defecto para descarga APK/WebGL).
- [x] **T005:** Crear los módulos de contenido curado `src/data/mechanics.ts`, `src/data/analyticsDemo.ts`, `src/data/architecture.ts` (recorrido completo de 6 etapas `Unity → Persistencia local → Backend → PostgreSQL → Vistas analíticas → Looker Studio`) y `src/data/team.ts` (jerarquía uniforme parametrizada para el Equipo 17).

## Fase 3 — Implementación de Componentes y las 7 Secciones + Footer

- [x] **T006:** Implementar primitivas visuales reutilizables (`ArcadeCard.tsx`, `SectionHeading.tsx`) y navegación superior `Navbar.tsx` (responsive con progreso del recorrido y menú móvil accesible).
- [x] **T007:** Implementar **Sección 1 (`HeroSection.tsx`)**: marca *Frená a Tiempo* protagonista, propuesta de valor, escenario de trailer preparado con activos reales del HUD (sin imágenes inventadas) y CTAs de exploración.
- [x] **T008:** Implementar **Sección 2 (`PurposeSection.tsx`)**: problemática de mecanismos de apuestas en adolescentes, experiencia de 5–8 minutos como disparador pedagógico junto a *Hablar es Ganar* y aclaración explícita de alcance no clínico.
- [x] **T009:** Implementar **Sección 3 (`GameplaySection.tsx`)**: recorrido urbano en bicicleta (La Boca → Obelisco), explorador interactivo de mecánicas con sprites reales del HUD, simulador conceptual del botón **FRENAR**, los tres desenlaces y slot preparado para capturas reales.
- [x] **T010:** Implementar **Sección 4 (`AnalyticsSection.tsx`)**: transformación de decisiones de juego en insumos preventivos, aviso prominente de **Datos 100% Ficticios (DEMO)**, guía interactiva de las 4 páginas del tablero, visor diferido bajo demanda y enlace externo a **Looker Studio DEMO**.
- [x] **T011:** Implementar **Sección 5 (`TechnologySection.tsx`)**: diagrama visual de las 6 etapas del recorrido del dato (`Unity → Persistencia local → Backend → PostgreSQL → Vistas analíticas → Looker Studio`), privacidad por diseño y convergencia interdisciplinaria como logro colectivo.
- [x] **T012:** Implementar **Sección 6 (`TeamSection.tsx`)**: presentación del **Equipo 17** con idéntica jerarquía visual entre todos sus integrantes independientemente de la disciplina.
- [x] **T013:** Implementar **Sección 7 (`ReflectionSection.tsx`)** con desaceleración visual deliberada y las cuatro líneas obligatorias textuales, seguida de **`Footer.tsx`** con créditos completos (*Frená a Tiempo*, *Equipo 17*, *innova.lab*, *LOTBA* y *Hablar es Ganar*).

## Fase 4 — Testing, Optimización Vercel y Documentación

- [x] **T014:** Configurar Vitest + Testing Library (`src/__tests__/App.test.tsx`) y Playwright E2E multi-dispositivo (`e2e/showcase.spec.ts`) validando renderizado de las 7 secciones, responsive sin overflow, exactitud literal del manifiesto de cierre, presencia del aviso de datos ficticios DEMO y ausencia total de referencias a QA/DEV/credenciales.
- [x] **T015:** Crear `frontend/vercel.json`, `frontend/.gitignore` y `frontend/README.md` con guía de instalación, comandos, arquitectura, licencias tipográficas, parametrización de trailer/capturas/equipo y pasos exactos de despliegue en Vercel.
- [x] **T016:** Ejecutar verificación integral (`npm run typecheck`, `npm run lint`, `npm test`, `npm run build`, `npm run test:e2e` y auditoría de `git status` / `git diff origin/main`) confirmando `0` cambios fuera de `frontend/` y entregar versión funcional en `localhost` para revisión conjunta.

## Fase 5 — Evolución Multipágina (React Router) y Revisión Conjunta

- [x] **T017:** Incorporar `react-router-dom`, definir metadatos e indicador de progreso por ruta (`src/data/routes.ts`), incorporar `lotba-logo.jpg` en `Footer.tsx` y construir `MainLayout`, `ScrollToTop` y `PageHeader`.
- [x] **T018:** Refactorizar `/` (`HomePage.tsx` compacto con Hero, trailer, síntesis del propósito y accesos visuales a rutas internas) y crear páginas independientes con carga diferida (`GamePage`, `PurposePage`, `AnalyticsPage` con modo ampliado, `TechnologyPage`, `TeamPage` y `NotFoundPage` 404).
- [x] **T019:** Actualizar `frontend/vercel.json` con `rewrites` SPA para soportar recarga y acceso directo a rutas internas, y actualizar `spec.md`, `plan.md`, `tasks.md` y `README.md`.
- [x] **T020:** Actualizar suites Vitest y Playwright (navegación entre las 6 rutas, recarga/acceso directo, navegación móvil, estado activo, 404, accesibilidad, cero QA/DEV), ejecutar `typecheck`, `lint`, `test`, `build` y `test:e2e`, y presentar en `localhost` para revisión visual.
- [x] **T020b:** Ajustar jerarquía visual de marca: derivar `frena-a-tiempo-logo-transparent.png` sin márgenes muertos, escalar logo del Navbar (`62px` desktop / `48px` móvil) y Hero (`232px` desktop / `168px` móvil) con halo amarillo sutil, compactar el Hero para visibilidad en primera pantalla y validar con `e2e/hero-hierarchy.spec.ts`.
- [x] **T021 (Phase 3):** Revalidar inserción pública de Looker Studio DEMO en incógnito sin autenticación, eliminar el placeholder `src/data/analyticsDemo.ts`, integrar el `iframe` oficial `1440 × 1000` directamente en `/analytics` con Fullscreen API, indicador de carga, enlace `Abrir dashboard`, actualización de Spec Kit/README y validaciones completas.
- [x] **T022 (Phase 4):** Auditar en solo lectura `Game.unity`, `RoadStreamer`, `RouteDefinition` y `Zone_Humedales`; actualizar Hero (`Reserva Ecológica → Humedales · Runner 3D`, `Salida: Reserva Ecológica`, `Desafío Final: Humedales`), `/juego` (5 zonas reales + `Humedales: la prueba final.`) y consistencia global sin modificar `/analytics` ni Unity/backend.
- [x] **T023 (Release 1.0):** Ejecutar auditoría previa (`origin/main`, aislamiento en `frontend/`, ausencia de secretos/`localhost`), documentar despliegue **Render Static Site** (`/* -> /index.html`), correr batería completa de validaciones, crear commit `feat(frontend): release public showcase v1.0`, publicar `feat/frontend-showcase` y abrir PR hacia `main` para revisión final.
- [x] **T024:** Reemplazar logo oficial por variante horizontal transparente (`942×446`) e integrar el video oficial de presentación (`youtube-nocookie.com/embed/94LVSYI25qg`, `16:9`, sin autoplay, título `Conocé Frená a Tiempo`) en `HeroSection.tsx` y `showcaseConfig.ts`.
- [x] **T025:** Retirar `frontend/vercel.json`, consolidar **Render Static Site** (`/* -> /index.html`, `Auto-Deploy`, cabeceras de seguridad y caché sin `immutable` en recursos sin hash) en `README.md` y Spec Kit, consolidar `v1.0.1` (`vitest@^5.1.2`, `0` vulnerabilidades) y abrir PR desde `chore/render-consolidation-v101`.
- [x] **T026 (`fix/mobile-game-mechanics`):** Corregir desbordamiento responsive en `/juego` (mecánicas del HUD en `320`, `360` y `390 px`) mediante `min-w-0` y centrado en `< sm` sin alterar desktop (`1440`/`1920 px`), incorporar `e2e/game-mechanics-responsive.spec.ts`, actualizar Spec Kit y abrir PR hacia `main`.
- [x] **T027:** Reemplazar embed de YouTube por reproductor HTML5 `<video>` nativo con el archivo local `frena-a-tiempo-presentacion.mp4` (`faststart` sin pérdida, `1920×1080`, sin marca de canal individual) en `HeroSection.tsx` y `showcaseConfig.ts`.
- [x] **T028 (`feat/frontend-gameplay-gallery`):** Convertir portada retro y 6 capturas reales a WebP en `public/assets/captures/`, incorporar la portada promocional en `/juego`, implementar `GameplayGallery.tsx` (marcos smartphone, 4/2/carrusel táctil + flechas + Lightbox accesible con trampa de foco y bloqueo de scroll), actualizar tests unitarios/E2E y validar desktop, tablet y mobile antes de abrir PR.
- [x] **T029 (`feat/frontend-team-profiles`):** Procesar las 7 fotografías autorizadas del Equipo 17 a WebP (`public/assets/team/*.webp`, `<= 512 px`, `< 100 KB`), actualizar `TeamMember` y `src/data/team.ts` en orden alfabético por apellido, actualizar `TeamSection.tsx` con iconos LinkedIn/GitHub y soporte limpio de perfiles incompletos, y validar en desktop/tablet/móvil.
- [x] **T030 (`feat/frontend-add-analia-ruiz`):** Incorporar a **Analia Ruiz** (`public/assets/team/analia-ruiz.webp`, `src/data/team.ts`) entre Maximiliano Pereyra y Stefania Sanchez, actualizar pruebas unitarias/E2E y Spec Kit para los 8 integrantes, y validar en desktop, tablet y móvil.
- [x] **T031 (`feat/frontend-game-download`):** Centralizar el enlace oficial de Google Drive en `showcaseConfig.ts` (`distribution.apkDownloadUrl`), incorporar el botón destacado «Descargar juego» con icono y leyenda «Disponible para Android · APK» debajo de la portada en `GameplaySection.tsx`, actualizar Spec Kit y pruebas unitarias/E2E, y validar en desktop y móvil.
