# Frená a Tiempo — Página Pública Oficial (`frontend/`)

Sitio público oficial de lanzamiento y presentación de **Frená a Tiempo**, el videojuego móvil *runner* 3D urbano con impacto educativo y preventivo desarrollado por el **Equipo 17** en **innova.lab (2da Edición)** a partir del desafío impulsado por **LOTBA — Lotería de la Ciudad de Buenos Aires**, en articulación con **Hablar es Ganar**.

---

## 1. Propósito y Alcance

- **Carta de presentación pública del videojuego:** Diseñada con dirección estética **Neo-Arcade Buenos Aires** utilizando la paleta oficial de `LotbaBrandSettings` y activos gráficos originales exportados desde Unity 6.
- **Narrativa visual progresiva:** Acompaña el recorrido urbano desde **Reserva Ecológica** hasta el desafío final en **Humedales** pasando por movimiento inicial, aceleración, exposición al riesgo y una **desaceleración visual deliberada** en la reflexión final.
- **Independencia total dentro del monorepo:** Todo el código, activos web, tests y especificaciones viven exclusivamente en `frontend/`, sin acoplamiento en tiempo de compilación ni ejecución con `backend/` ni `game/`.
- **Seguridad y privacidad por diseño:**
  - Enlaza y embebe **exclusivamente** el tablero público **Analytics DEMO** (`107` partidas sintéticas en `12` jornadas simuladas, `0` datos personales), etiquetado explícitamente como datos ficticios.
  - Cero autenticación, cero formularios de captura de datos personales y cero referencias a entornos internos (QA/DEV/Render/Supabase).

---

## 2. Stack Tecnológico

- **Runtime & UI:** React 19 + TypeScript 5 (`strict: true`)
- **Bundler:** Vite 6 (`@vitejs/plugin-react`)
- **Estilos:** Tailwind CSS v4 (`@tailwindcss/vite`)
- **Tipografías con licencia web abierta (`SIL Open Font License 1.1`):**
  - `Barlow Condensed` (`700`, `800`, `900`) vía `@fontsource/barlow-condensed` para titulares Neo-Arcade de alto impacto (seleccionada tras auditar que `PPNeueCorp-NarrowUltrabold.otf` de Pangram Pangram posee licencia comercial/trial no apta para auto-hospedaje web público sin licencia Webfont paga).
  - `Archivo` (`Regular` y `Bold`) auto-hospedada en `public/fonts/` bajo licencia `SIL OFL 1.1` verificada (ver `public/fonts/LICENSE-FONTS.txt`).
- **Calidad y Testing:** ESLint 9, Vitest + React Testing Library (unitarios/integración) y Playwright (E2E multi-dispositivo Desktop + Mobile).
- **Spec-Driven Development:** Artefactos Spec Kit aislados en `frontend/.specify/` y `frontend/specs/001-public-showcase-landing/`.

---

## 3. Requisitos e Instalación Local

Requisitos previos: **Node.js 20+** y **npm 10+** para compilación y ejecución estándar; para ejecutar la suite unitaria con **Vitest 5.1.2** se requiere **Node.js `22.12+` o `24+`** (`^22.12.0 || ^24.0.0 || >=26.0.0`).

```bash
cd frontend
npm ci
npm run dev
```

El servidor de desarrollo quedará disponible en `http://localhost:5173`.

### Scripts disponibles

| Comando | Descripción |
| --- | --- |
| `npm run dev` | Inicia el servidor local de desarrollo con Vite (`localhost:5173`). |
| `npm run typecheck` | Ejecuta validación estricta de tipos TypeScript (`tsc -b`). |
| `npm run lint` | Ejecuta análisis estático con ESLint 9 sobre `src/` y `e2e/`. |
| `npm test` | Corre la suite unitaria y de integración con Vitest + Testing Library. |
| `npm run build` | Compila y optimiza el bundle estático de producción en `frontend/dist/`. |
| `npm run preview` | Sirve localmente el build de producción (`localhost:4173`). |
| `npm run test:e2e` | Ejecuta la suite E2E con Playwright en perfiles Desktop (`1440×900`) y Mobile (`390×844`). |

---

## 4. Arquitectura Multipágina y Carpetas

El sitio utiliza **React Router** (`react-router-dom`) con carga diferida (`React.lazy`) para sus rutas internas y un `MainLayout` compartido:

- `/` — Inicio compacto (Hero, escenario de trailer, síntesis del propósito y accesos visuales)
- `/juego` — Videojuego, recorrido completo hasta Humedales, mecánicas HUD y botón FRENAR
- `/proposito` — Propósito educativo no clínico (*Hablar es Ganar*) y reflexión final
- `/analytics` — Dashboard público **Analytics DEMO** (con modo de visualización ampliada)
- `/tecnologia` — Recorrido completo del dato en 6 etapas e integración multidisciplinaria
- `/equipo` — Integrantes del **Equipo 17** con jerarquía horizontal

```text
frontend/
├── .specify/                        # Constitución y metadatos Spec Kit (alcance exclusivo frontend)
├── specs/001-public-showcase-landing/ # spec.md, plan.md y tasks.md
├── e2e/
│   └── showcase.spec.ts             # Pruebas E2E Playwright (desktop, mobile, accesibilidad y seguridad)
├── public/
│   ├── favicon.png
│   ├── assets/
│   │   ├── branding/                # Logos originales: Frená a Tiempo, Equipo 17 innova.lab, Hablar es Ganar
│   │   └── hud/                     # Sprites originales exportados del HUD de Unity
│   └── fonts/                       # Archivo-Regular.ttf, Archivo-Bold.ttf y LICENSE-FONTS.txt (SIL OFL 1.1)
├── src/
│   ├── components/
│   │   ├── layout/                  # Navbar.tsx (HUD sticky + progreso) y Footer.tsx
│   │   ├── sections/                # Las 7 secciones obligatorias de la página
│   │   └── ui/                      # ArcadeCard.tsx y SectionHeading.tsx
│   ├── data/
│   │   ├── showcaseConfig.ts        # Configuración centralizada pública (trailer, capturas, DEMO URL, flags)
│   │   ├── mechanics.ts             # Tramos reales (Reserva Ecológica → Humedales), 5 mecánicas HUD y 3 desenlaces
│   │   ├── architecture.ts          # Recorrido del dato en 6 etapas y disciplinas del proyecto
│   │   └── team.ts                  # Roster parametrizable del Equipo 17 con jerarquía uniforme
│   ├── types/
│   │   └── showcase.ts              # Contratos TypeScript de toda la página
│   ├── __tests__/
│   │   └── App.test.tsx             # Pruebas Vitest de estructura, manifiesto literal y aislamiento DEMO
│   ├── App.tsx
│   ├── index.css
│   └── main.tsx
└── vite.config.ts
```

---

## 5. Cómo Completar Activos Definitivos (Trailer, Capturas, Equipo 17 y Logos)

1. **Trailer oficial (`src/data/showcaseConfig.ts`):**
   - Para video directo `.mp4`/`.webm`, configurar `trailerDirectVideoUrl` (o variable `VITE_TRAILER_VIDEO_URL`).
   - Para embed (YouTube/Vimeo), configurar `trailerEmbedUrl` (o variable `VITE_TRAILER_EMBED_URL`).
2. **Capturas reales in-game (`src/data/showcaseConfig.ts`):**
   - Guardar las capturas reales de Unity en `public/assets/captures/` y agregarlas al arreglo `gameplayCaptures`. La galería se activará automáticamente.
3. **Integrantes del Equipo 17 (`src/data/team.ts`):**
   - Fotos WebP optimizadas (`<= 512 px`, `< 100 KB`) en `public/assets/team/<nombre-apellido>.webp` y objetos en `TEAM_MEMBERS` ordenados alfabéticamente por apellido con `id`, `name`, `role`, `photo` y los opcionales `bio`, `linkedin`, `github`. Todas las tarjetas conservan exactamente la misma jerarquía visual.
4. **Logo institucional opcional de LOTBA (`src/data/showcaseConfig.ts`):**
   - Colocar el archivo autorizado en `public/assets/branding/` y asignar su ruta en `lotbaLogoUrl`.
5. **Enlaces opcionales a APK / WebGL (`src/data/showcaseConfig.ts`):**
   - Deshabilitados por defecto (`null`). Solo habilitar bajo autorización expresa asignando `distribution.apkDownloadUrl` o `distribution.webglPlayUrl`.

---

## 6. Despliegue Oficial en Render (Static Site)

**Render Static Site** es la plataforma oficial de despliegue del frontend, independiente del backend y de Unity:

- **Service Type:** `Static Site`
- **Repository:** `https://github.com/e17-innovalab/videojuego-lotba`
- **Branch:** `main`
- **Root Directory:** `frontend`
- **Build Command:** `npm ci && npm run build`
- **Publish Directory:** `dist`
- **Auto-Deploy:** `On Commit` (habilitado; al tener `Root Directory: frontend`, cada push/merge en `main` dispara el build estático automáticamente).
- **Variables de entorno obligatorias:** *Ninguna* (opcionalmente `VITE_TRAILER_EMBED_URL`, `VITE_TRAILER_VIDEO_URL`, `VITE_APK_DOWNLOAD_URL`, `VITE_WEBGL_PLAY_URL`).

### Regla de Rewrite obligatoria para React Router

En **Render → Redirects/Rewrites**, configurar la siguiente regla para habilitar acceso directo por URL y recarga en rutas internas (`/juego`, `/proposito`, `/analytics`, `/tecnologia`, `/equipo`):

| Source | Destination | Action |
| --- | --- | --- |
| `/*` | `/index.html` | `Rewrite` |

### Reglas de Seguridad y Caché en Render (`Settings → Headers`)

| Path | Header | Value | Criterio técnico |
| --- | --- | --- | --- |
| `/*` | `X-Content-Type-Options` | `nosniff` | Previene *MIME sniffing*. |
| `/*` | `Referrer-Policy` | `strict-origin-when-cross-origin` | Protege privacidad en enlaces salientes y embeds. |
| `/index.html` | `Cache-Control` | `no-cache` | Fuerza revalidación del HTML tras cada despliegue en `main`. |
| `/assets/branding/*` | `Cache-Control` | `public, max-age=3600, must-revalidate` | **Sin `immutable`**: logos e isotipos no tienen hash en el nombre de archivo. |
| `/assets/hud/*` | `Cache-Control` | `public, max-age=3600, must-revalidate` | **Sin `immutable`**: sprites estáticos sin hash en `public/assets/hud/`. |
| `/assets/captures/*` | `Cache-Control` | `public, max-age=3600, must-revalidate` | **Sin `immutable`**: portada y capturas WebP sin hash en `public/assets/captures/`. |
| `/assets/video/*` | `Cache-Control` | `public, max-age=3600, must-revalidate` | **Sin `immutable`**: video oficial MP4 (`faststart`) sin hash en el nombre. |
| `/fonts/*` | `Cache-Control` | `public, max-age=86400, must-revalidate` | Tipografías auto-hospedadas sin hash; revalidación diaria sin bloqueo permanente. |

> **Nota sobre caché inmutable:** No aplicar `Cache-Control: ... immutable` de forma global sobre `/assets/*`, ya que Vite emite en `dist/assets/` tanto los bundles con hash (`index-*.js`, `index-*.css`, `barlow-condensed-*.woff2`) como los recursos sin hash copiados desde `public/assets/branding/` y `public/assets/hud/`. Mantener revalidación controlada garantiza que cualquier actualización de logos o imágenes se refleje de inmediato.
