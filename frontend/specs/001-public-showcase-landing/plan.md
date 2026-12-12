# Plan Técnico de Implementación (`plan.md`) — Frontend Showcase *Frená a Tiempo*

- **Feature ID:** `001-public-showcase-landing`
- **Rama de trabajo:** `feat/frontend-showcase`
- **Root Directory (Desarrollo y Vercel):** `frontend/`

---

## 1. Stack Tecnológico y Decisiones de Arquitectura

| Capa | Elección | Justificación |
| --- | --- | --- |
| **UI Runtime** | **React 19** + **TypeScript 5 (`strict: true`)** | Tipado estricto para contratos de contenido (`team`, `mechanics`, `analyticsDemo`, `showcaseConfig`) y mantenibilidad por todo el equipo. |
| **Bundler / Dev Server** | **Vite 6** (`@vitejs/plugin-react`) | Arranque instantáneo, compilación estática para **Render Static Site** (`dist/`), carga eficiente de fuentes `.ttf`/`.woff2` y optimización de assets. |
| **Estilos y Tokens** | **Tailwind CSS v4** (`@tailwindcss/vite`) | Configuración CSS-first con `@theme` mapeando exactamente los colores de `LotbaBrandSettings` y las familias `Barlow Condensed` (`@fontsource/barlow-condensed`, `SIL OFL 1.1`, reemplazo legal web de `PPNeueCorp`) + `Archivo` (`SIL OFL 1.1`). |
| **Iconografía complementaria** | **`lucide-react`** + **Sprites HUD originales del juego** | Combina los iconos genuinos del HUD de *Frená a Tiempo* (gemas, freno, turbo, banderas) con iconos limpios de UI web (enlaces externos, GitHub, indicadores técnicos). |
| **Testing / Verificación** | **Vitest** + **Testing Library** + **Playwright E2E** + `tsc -b` | Verificación automatizada unitaria y E2E multi-dispositivo (desktop + mobile) de las 7 secciones, cierre obligatorio literal, cero imágenes inventadas, exclusión de URLs QA/DEV y build limpio. |
| **Metodología SDD** | **Spec Kit** (`frontend/.specify/` + `frontend/specs/`) | Gobernanza de alcance y trazabilidad completa dentro de `frontend/` sin contaminar la raíz del monorepo. |

---

## 2. Estructura de Archivos Propuesta dentro de `frontend/`

```text
frontend/
├── .gitignore
├── .specify/
│   ├── feature.json
│   └── memory/
│       └── constitution.md
├── specs/
│   └── 001-public-showcase-landing/
│       ├── spec.md
│       ├── plan.md
│       └── tasks.md
├── public/
│   ├── favicon.png                      # Isotipo Frená a Tiempo
│   ├── og-cover.png                     # Imagen Open Graph para LinkedIn / redes
│   ├── fonts/
│   │   ├── PPNeueCorp-NarrowUltrabold.otf
│   │   ├── Archivo-Regular.ttf
│   │   └── Archivo-Bold.ttf
│   └── assets/
│       ├── branding/                    # Logos Frená a Tiempo, innova.lab Equipo 17, Hablar es Ganar
│       └── hud/                         # Gemas, anillo de freno, rayo turbo, velocímetro, banderas
├── src/
│   ├── main.tsx
│   ├── App.tsx
│   ├── index.css                        # @font-face + Tailwind @theme tokens + utilidades neo-arcade (chaflanes/glows)
│   ├── types/
│   │   └── showcase.ts                  # Interfaces tipadas (TeamMember, MechanicCard, ArchitectureLayer, etc.)
│   ├── data/
│   │   ├── showcaseConfig.ts            # URLs públicas (Trailer, Dashboard DEMO, Repo, flags opcionales APK/WebGL)
│   │   ├── mechanics.ts                 # Mecánicas del juego + paralelismo educativo y finales (Frenar / Meta / Sobrecarga)
│   │   ├── analyticsDemo.ts             # Explicación de las 4 vistas DEMO + métricas de referencia 100% ficticias
│   │   ├── architecture.ts              # Capas técnicas (Unity 6, Express, Supabase PostgreSQL, Looker Studio) y disciplinas
│   │   └── team.ts                      # Integrantes del Equipo 17 (preparado para fotos, roles y links autorizados)
│   ├── components/
│   │   ├── layout/
│   │   │   ├── Navbar.tsx               # Navegación sticky estilo HUD urbano
│   │   │   └── Footer.tsx               # Créditos Frená a Tiempo, Equipo 17, innova.lab, LOTBA y Hablar es Ganar
│   │   ├── sections/
│   │   │   ├── HeroSection.tsx          # 1. Logo protagonista, mensaje, CTAs y reproductor/modal de Trailer
│   │   │   ├── PurposeSection.tsx       # 2. Problemática adolescente y enfoque pedagógico no clínico (5–8 min)
│   │   │   ├── GameplaySection.tsx      # 3. Ruta La Boca → Obelisco, explorador interactivo de mecánicas y botón FRENAR
│   │   │   ├── AnalyticsSection.tsx     # 4. Valor preventivo de los datos + Explorador interactivo Looker Studio DEMO
│   │   │   ├── TechnologySection.tsx    # 5. Arquitectura offline-first end-to-end y disciplinas involucradas
│   │   │   ├── TeamSection.tsx          # 6. Tarjetas profesionales del Equipo 17
│   │   │   └── ReflectionSection.tsx    # 7. Cierre reflexivo desacelerado con las 4 frases obligatorias textuales
│   │   └── ui/
│   │       ├── ArcadeCard.tsx           # Contenedor con borde biselado/chaflán fiel al HUD del juego
│   │       └── SectionHeading.tsx       # Encabezados consistentes con etiqueta de tramo/sección
│   └── __tests__/
│       └── App.test.tsx                 # Tests de regresión sobre estructura, cierre obligatorio y seguridad DEMO-only
├── index.html                           # Lang="es-AR", título, descripción y meta tags Open Graph / Twitter
├── package.json
├── package-lock.json                    # Requerido para `npm ci` en Vercel
├── tsconfig.json
├── tsconfig.app.json
├── tsconfig.node.json
├── vercel.json                          # Cabeceras de seguridad y caché de fuentes/assets estáticos
├── vite.config.ts
└── README.md                            # Documentación completa de instalación, scripts, estructura y deploy en Vercel
```

---

## 3. Diseño del Sistema Visual (*Neo-Arcade Urbano con Impacto Social*)

1. **Tokens de color (`LotbaBrandSettings` en `src/index.css`):**
   - `--color-asphalt`: `#141414` (fondo principal nocturno urbano)
   - `--color-asphalt-elevated`: `#1D1F24` / `#252830` (superficies de tarjetas HUD con contraste limpio)
   - `--color-ivory`: `#FEFFF3` (texto principal de alta legibilidad)
   - `--color-chrono-yellow`: `#FFD400` (acento primario de marca, velocidad y foco)
   - `--color-neon-pink`: `#FF73CD` (acento de rachas, gemas rosas y «casi ganar»)
   - `--color-brake-green`: `#8EEF29` (acento positivo de decisión consciente, frenado voluntario y reflexión)
   - `--color-overload-red`: `#FC3D24` (alerta de colisión, sobrecarga y persecución de pérdidas)
2. **Lenguaje morfológico y micro-interacciones:**
   - Bordes biselados (`clip-path` sutil o marcos inspirados en `logo-lotba-game.png` y `HUD Borde cuatro esquinas.png`) con filetes sólidos de alto contraste estilo cómic/arcade moderno.
   - **Ritmo narrativo del scroll:** Las secciones 1 a 3 tienen energía cinética (líneas de velocidad sutiles, indicadores tipo velocímetro); las secciones 4 a 6 combinan claridad técnica y calidez humana; la **Sección 7 (Reflexión Final)** desacelera deliberadamente el fondo a oscuridad serena con luz verde lima `#8EEF29` y blanco cálido `#FEFFF3`, replicando la baja de estimulación del cierre real del videojuego.
   - Respeto total a `@media (prefers-reduced-motion: reduce)` desactivando animaciones continuas.

---

## 4. Estrategia para la Sección Analytics DEMO (Seguridad y UX)

- **Fuente única permitida:**
  - Link público directo: `https://datastudio.google.com/u/0/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`
  - URL de embed oficial de Looker Studio: `https://lookerstudio.google.com/embed/reporting/72c07b8d-1ffe-4d28-8183-345f8f3529e0/page/knOEG`
- **Diseño resiliente de doble capa:**
  1. **Modo Vista Previa Guiada + Selector de las 4 Páginas del Tablero:** Permite que cualquier visitante (especialmente en celular o si bloqueadores de terceros restringen cookies de Google) entienda de inmediato qué responde cada página del dashboard (*Resumen ejecutivo*, *Toma de decisiones y frenado*, *Pérdidas y recuperación*, *Análisis institucional*) con indicadores ilustrativos del dataset DEMO (`107` partidas ficticias, `12` jornadas simuladas, `0` datos personales).
  2. **Modo Tablero Interactivo en Vivo (`<iframe>` bajo demanda o pestaña activa + botón `Abrir en pantalla completa`):** Carga el informe DEMO real de Looker Studio con aviso visible de **Datos Ficticios de Demostración**, evitando bloquear el tiempo de carga inicial (`LCP`) de la landing.

---

## 5. Configuración de Despliegue Oficial en Render (Static Site)

- **Parámetros exactos en Render:**
  - **Service Type:** `Static Site`
  - **Branch:** `main`
  - **Root Directory:** `frontend`
  - **Build Command:** `npm ci && npm run build`
  - **Publish Directory:** `dist`
  - **Auto-Deploy:** `On Commit` (habilitado)
  - **Rewrite SPA:** `/*` → `/index.html` (`Action: Rewrite`)
- **Cabeceras de seguridad y caché en Render:** `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, `Cache-Control: no-cache` en `/index.html` y caché revalidable (`must-revalidate`, **sin `immutable`**) para `/assets/branding/*`, `/assets/hud/*` y `/fonts/*` al no poseer hash en el nombre de archivo.

---

## 6. Verificación y Puertas de Calidad Pre-PR

1. **Verificación de aislamiento Git:** `git status` y `git diff origin/main --stat` deben confirmar `0` archivos tocados fuera de `frontend/`.
2. **Auditoría de secretos y entornos internos:** Test automatizado que escanea `frontend/src` y `frontend/index.html` asegurando la ausencia de IDs de QA, URLs de Render/Supabase o tokens.
3. **Validación de compilación reproducible:** Ejecución limpia de `npm ci`, `npm test` (Vitest) y `npm run build` verificando tamaños de bundle y carga correcta de fuentes y assets.

---

## 7. Evolución Multipágina (`Phase 2` — React Router + Vercel SPA Rewrites)

| Aspecto | Implementación |
| --- | --- |
| **Enrutamiento** | `react-router-dom` (`BrowserRouter` en `main.tsx`, `Routes` en `App.tsx`) con rutas `/`, `/juego`, `/proposito`, `/analytics`, `/tecnologia`, `/equipo` y `*` (`NotFoundPage`). |
| **Code Splitting** | `React.lazy` + `Suspense` para todas las páginas internas y 404; `HomePage` permanece en el bundle inicial para carga inmediata en `/`. |
| **Layout y UX** | `MainLayout.tsx` (Navbar persistente + `Outlet` con transición `.page-transition` + Footer), `ScrollToTop.tsx` (scroll arriba + actualización dinámica de `document.title` y meta tags), `PageHeader.tsx` (introducción visual y retorno a `/`). |
| **Progreso del recorrido** | Adaptado en `src/data/routes.ts`: cada ruta representa un tramo de **La Boca → Obelisco** (`16%` a `100%`) sin depender del scroll global. |
| **Analytics ampliado** | `AnalyticsSection.tsx` y `AnalyticsPage.tsx` integran directamente el `iframe` oficial de Looker Studio DEMO (`1440 × 1000`, `max-w-[1440px]`, `aspect-[1440/1000]`) con indicador de carga Neo-Arcade, Fullscreen API (`Pantalla completa` / `Salir de pantalla completa`), enlace externo `Abrir dashboard` y limpieza del módulo provisional `analyticsDemo.ts`. |
| **Logo LOTBA** | Incorporado en `public/assets/branding/lotba-logo.jpg` y enlazado en `showcaseConfig.ts` (`lotbaLogoUrl`) para `Footer.tsx`. |
| **Vercel SPA** | `frontend/vercel.json` añade `rewrites` `/(.*) -> /index.html` preservando cabeceras de seguridad y caché inmutable de `/fonts/*` y `/assets/*`. |
| **Recorrido oficial (`Phase 4`)** | `src/data/mechanics.ts` y `GameplaySection.tsx` representan las 5 zonas efectivas de `Route_ReservaToPalermo.asset` (`Reserva Ecológica → La Boca → Obelisco → Palermo → Humedales`) y destacan `Humedales: la prueba final.` |
| **Galería y portada (`/juego`)** | Portada promocional `game-cover.webp` (`fetchPriority="high"`, relación original `1024×819`) y `GameplayGallery.tsx` con marcos de smartphone oscuros, 4/2/1 capturas visibles según breakpoint, carrusel táctil con flechas y Lightbox accesible (`Escape` + botón cerrar). |
