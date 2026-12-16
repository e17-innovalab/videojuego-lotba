# Constitución del Frontend — Frená a Tiempo (`frontend/`)

## 1. Propósito e Identidad Rectora

1. **Naturaleza del sitio:** Este proyecto es la **página pública oficial de lanzamiento y presentación** del videojuego **Frená a Tiempo**, desarrollado por el **Equipo 17** en el marco de **innova.lab** (2da Edición) ante el desafío impulsado por **LOTBA (Lotería de la Ciudad de Buenos Aires)**.
2. **Protagonismo de marca:** **Frená a Tiempo** es la marca protagonista absoluta. **NO** debe diseñarse ni redactarse como un portal gubernamental, una intranet institucional de LOTBA, un panel administrativo ni un tablero corporativo.
3. **Rol pedagógico, no clínico:** El sitio debe comunicar con claridad que el videojuego actúa como **disparador de una conversación educativa y preventiva** (vinculada a *Hablar es Ganar*) para adolescentes de escuela secundaria, y **no** constituye un diagnóstico psicológico, perfilado individual ni evaluación clínica.

## 2. Límites Estrictos de Repositorio y Aislamiento

1. **Alcance exclusivo en `frontend/`:** Todo archivo de código, configuración, activos web, tests y artefactos de Spec Kit pertenece estrictamente a `videojuego-lotba/frontend/`.
2. **Inmutabilidad del resto del monorepo:** Queda terminantemente prohibido modificar, mover o eliminar archivos en `game/`, `backend/`, `desing/`, `gamedesing/`, `tester/` o configuraciones raíz ajenas.
3. **Independencia operativa total:** El frontend es una aplicación estática (SPA/SSG con Vite) desplegada de forma autónoma como **Render Static Site** (`Root Directory: frontend`, `npm ci && npm run build`, `dist`), sin dependencia en tiempo de compilación ni ejecución respecto del servidor Express en Render ni de Supabase.
4. **Cero autenticación y cero captura de datos:** No se incluirán logins, formularios de registro, cookies de rastreo personal, bases de datos adicionales, paneles internos ni el modo presentación de Demo Day en esta entrega inicial.

## 3. Reglas de Seguridad y Exposición de Analytics

1. **Exclusividad de Analytics DEMO:** Únicamente puede enlazarse o embeberse el informe público **Analytics DEMO** (`72c07b8d-1ffe-4d28-8183-345f8f3529e0`), acompañado siempre de una leyenda visible que aclare que exhibe **datos 100% ficticios y anónimos** generados para demostración.
2. **Prohibición absoluta de entornos internos:** Jamás deben figurar en el código fuente, variables de entorno ni textos del frontend referencias a **Analytics QA**, **Supabase DEV (`lotba-dev`)**, URLs del backend en **Render**, tokens Bearer, claves de API ni datos personales no autorizados.
3. **Consentimiento para datos del equipo y descargas:** Solo se publicarán fotografías, nombres completos y enlaces profesionales (LinkedIn, GitHub, Portfolio) expresamente autorizados por los integrantes del Equipo 17. Los accesos a descarga de APK o versión WebGL permanecerán controlados por configuración (`showcaseConfig.ts`) y deshabilitados por defecto hasta contar con autorización explícita.

## 4. Dirección Estética y Estándares Técnicos

1. **Sistema visual fiel al videojuego (`LotbaBrandSettings`):**
   - Paleta base oscura de alto contraste urbano: Negro asfalto `#141414`, Blanco cálido `#FEFFF3`, Amarillo cronómetro `#FFD400`, Rosa neón `#FF73CD`, Verde lima eléctrico `#8EEF29` y Rojo sobrecarga `#FC3D24`.
   - Tipografías con licencia web verificada (`SIL Open Font License 1.1`): `Barlow Condensed` (`@fontsource/barlow-condensed`, `700`/`800`/`900`) para titulares de impacto y HUD neo-arcade —en reemplazo web legal de `PPNeueCorp-NarrowUltrabold.otf`, cuya licencia Pangram Pangram requiere licencia Webfont comercial separada—; y `Archivo` (`Regular` y `Bold`, auto-hospedadas desde el proyecto bajo `SIL OFL 1.1`) para cuerpo de lectura, tarjetas técnicas y accesibilidad.
   - Lenguaje morfológico: contenedores con chaflanes/bordes biselados inspirados en el HUD de *Frená a Tiempo*, sensación de velocidad urbana nocturna/diurna (Buenos Aires: Reserva Ecológica, La Boca, Obelisco, Palermo) y transición visual hacia la calma en el cierre reflexivo.
2. **Stack obligatorio:** React + Vite + TypeScript (modo `strict`) + Tailwind CSS, gestionado mediante Spec Kit.
3. **Calidad de portfolio:** Diseño *mobile-first* y 100% responsive (`360px` a `1920px+`), semántica HTML5 accesible (contraste WCAG AA, navegación por teclado, `prefers-reduced-motion`), metadatos Open Graph listos para compartir en LinkedIn/portfolios, `0` errores de TypeScript/ESLint y build limpio con `npm run build`.
4. **Manifiesto de cierre inalterable:** La sección 7 (*Reflexión final*) debe presentar de forma íntegra y textual las cuatro líneas obligatorias definidas por el equipo.
