# Backend de Telemetría — Ingesta de `SessionReport`

Backend en **Node.js + Express** para recibir, validar y persistir los reportes de partida (`SessionReport`) generados por el juego Unity, habilitando su análisis posterior en PostgreSQL / Supabase.

## 1. Objetivo

El backend centraliza la ingesta de telemetría sin acoplar la ejecución del juego a la red:

```text
Unity
  → SessionReport JSON
  → Node/Express
  → Supabase RPC
  → PostgreSQL
  → Analytics Views
  → BI Views
```

> [!NOTE]
> El gameplay funciona completamente **offline**. El backend **no es requerido para jugar**.

## 2. Stack

- **Node.js 20** (`>= 20.0.0`, probado en `v20.19.0`)
- **Express** (`^4.21.2`)
- **`express-rate-limit`** (`^8.7.5`)
- **`@supabase/supabase-js`** (`^2.109.0`)
- **PostgreSQL / Supabase**
- **Node test runner** (`node:test` y `node:assert`)

## 3. Endpoints

Por defecto escucha en `0.0.0.0:3000` (configurable con `PORT` y `HOST`; Render inyecta `PORT` automáticamente).

### `GET /api/health`

Verifica que el servicio esté activo (utilizado por el health check de Render y por **Probar conexión** en Unity).

- **Autenticación:** no requiere token.
- **Rate limiting:** exento de límite por IP.
- **`200 OK`**:
  ```json
  { "status": "ok" }
  ```

### `POST /api/v1/sessions`

Recibe un `SessionReport` en JSON, valida autenticación y estructura, y lo persiste de forma idempotente usando `metadata.runId`.

- **Autenticación:** encabezado `Authorization: Bearer <TELEMETRY_API_TOKEN>` obligatorio (comparación en tiempo constante mediante `SHA-256` + `crypto.timingSafeEqual`).
- **Rate limiting:** por defecto `60` solicitudes por minuto por IP (`RATE_LIMIT_MAX=60`, `RATE_LIMIT_WINDOW_MS=60000`), detrás de `TRUST_PROXY_HOPS=1`.
- **Concurrencia máxima en vuelo:** por defecto `2` ingestas simultáneas (`MAX_CONCURRENT_INGESTIONS=2`), evaluada después de Bearer auth y **antes** de `express.json` para evitar acumulación de cuerpos grandes en RAM.
- **Límite de tamaño:** `10 MiB` (`10.485.760` bytes, configurable con `MAX_PAYLOAD_LIMIT=10mb`)
- **Idempotencia:** por `metadata.runId`

Respuestas:

| Estado | Código interno | Descripción |
| --- | --- | --- |
| `201 Created` | `created` | Primera ingesta de la sesión (`{ "status": "created", "runId": "..." }`) |
| `200 OK` | `already_exists` | Sesión duplicada ya registrada (`{ "status": "already_exists", "runId": "..." }`) |
| `400 Bad Request` | `invalid_payload` | Payload inválido (`{ "error": "invalid_payload", "details": [...] }`) |
| `400 Bad Request` | `invalid_json` | JSON malformado (`{ "error": "invalid_json", "details": [...] }`) |
| `401 Unauthorized` | `unauthorized` | Token Bearer ausente o inválido (`{ "error": "unauthorized" }`) |
| `413 Payload Too Large` | `payload_too_large` | El cuerpo supera `MAX_PAYLOAD_LIMIT` (`10 MiB` por defecto) (`{ "error": "payload_too_large" }`) |
| `429 Too Many Requests` | `rate_limit_exceeded` | Límite por IP superado (`{ "error": "rate_limit_exceeded", "retryAfterSeconds": N }` + header `Retry-After`) |
| `500 Internal Server Error` | `internal_server_error` | Error inesperado (`{ "error": "internal_server_error" }`) |
| `503 Service Unavailable` | `server_busy` | Semáforo de concurrencia saturado (`{ "error": "server_busy", "retryAfterSeconds": N }` + header `Retry-After`) |

## 4. Variables de entorno y modos de almacenamiento

Copiá `backend/.env.example` a `backend/.env` para desarrollo local (nunca subir `.env` a Git):

| Variable | Obligatoria en Cloud/Render | Valor por defecto | Descripción |
| --- | --- | --- | --- |
| `NODE_ENV` | Sí (`production`) | `development` | Activa validaciones estrictas de arranque cloud (`production`, `RENDER` o `RENDER_SERVICE_ID`). |
| `PORT` | Inyectada por Render | `3000` | Puerto HTTP en el que escucha Express (`0.0.0.0:$PORT`). |
| `SUPABASE_URL` | Sí | — | URL del proyecto Supabase (p. ej. `lotba-dev`). |
| `SUPABASE_SECRET_KEY` | Sí | — | Clave `service_role` server-side de Supabase. **Nunca incluir en Unity ni en Git.** |
| `TELEMETRY_API_TOKEN` | Sí | — | Token secreto compartido para `Authorization: Bearer <TOKEN>` en `POST /api/v1/sessions`. |
| `MAX_PAYLOAD_LIMIT` | No | `10mb` (`10 MiB`) | Tamaño máximo del cuerpo JSON en `POST /api/v1/sessions` (bytes o `kb`/`mb`/`mib`). |
| `MAX_CONCURRENT_INGESTIONS` | No | `2` | Máximo de ingestas concurrentes antes de responder `HTTP 503` + `Retry-After`. |
| `CONCURRENCY_RETRY_AFTER_SECONDS` | No | `15` | Segundos informados en `Retry-After` ante respuesta `503 server_busy`. |
| `RATE_LIMIT_WINDOW_MS` | No | `60000` | Ventana de rate limiting en milisegundos (`1 min`). |
| `RATE_LIMIT_MAX` | No | `60` | Máximo de `POST /api/v1/sessions` por IP dentro de cada ventana. |
| `TRUST_PROXY_HOPS` | No | `1` | Saltos de proxy confiables (`1` para el balanceador de Render, evitando spoofing de `X-Forwarded-For`). |
| `ALLOW_UNAUTHENTICATED_LOCAL` | Prohibida en cloud | `false` | Solo para pruebas locales explícitas sin token (`ALLOW_UNAUTHENTICATED_LOCAL=true` fuera de `production`). |

### Generación recomendada de `TELEMETRY_API_TOKEN`

```bash
node -e "console.log(require('crypto').randomBytes(32).toString('base64url'))"
```

### Modos de almacenamiento y fail-fast en el arranque

- **Despliegue Cloud / Render (`NODE_ENV=production` o `RENDER=true`):** el servidor **aborta inmediatamente el arranque** (`process.exit(1)`) si falta cualquiera de `SUPABASE_URL`, `SUPABASE_SECRET_KEY` o `TELEMETRY_API_TOKEN`, o si `ALLOW_UNAUTHENTICATED_LOCAL=true`.
- **Modo Supabase (local o cloud):** cuando están definidas `SUPABASE_URL` y `SUPABASE_SECRET_KEY`, usa `supabaseSessionStore`. Si solo se define una de las dos, aborta el arranque.
- **Modo Archivo Local (desarrollo):** si no se definen `SUPABASE_URL` ni `SUPABASE_SECRET_KEY`, usa `localSessionStore` (`backend/data/sessions/session_<runId>.json`), exigiendo igualmente `TELEMETRY_API_TOKEN` salvo que se indique explícitamente `ALLOW_UNAUTHENTICATED_LOCAL=true`.

## 5. Comandos

Ejecutar desde `backend/`:

```bash
# Instalar dependencias
npm install

# Ejecutar suite de tests
npm test

# Iniciar servidor (modo normal)
npm start

# Iniciar servidor en modo desarrollo (--watch)
npm run dev

# Iniciar servidor cargando .env con Node 20 (--env-file=.env --watch)
npm run dev:supabase
```

## 6. Formato `SessionReport`

Cada reporte contiene tres bloques obligatorios y dos opcionales incorporados en `v0.5.0`:

- `metadata` (obligatorio)
- `summary` (obligatorio)
- `events` (obligatorio)
- `recoveryOpportunities` (opcional; ciclo completo por oportunidad de recupero en `v0.5.0`)
- `journey` (opcional; contexto operativo de visita escolar: `journeyId`, `schoolName`, `schoolShift`, `schoolDate`)

Detalles de versión y endings soportados:

- `reportVersion = "1.0"`
- Compatible con `schemaVersion = 13`, `19`, `20` temprano (`0.4.0` / `0.4.1`) y `20` definitivo (`0.5.0`)
- Objetos vacíos serializados por `JsonUtility` de Unity se normalizan a `NULL` en PostgreSQL, diferenciando `NULL` (no disponible históricamente) de `0` (medido en cero)
- Endings soportados:
  - `brake`
  - `route_complete`
  - `overload`

## 7. Base de datos PostgreSQL

- **`public.sessions`**: una fila por partida (metadatos, jornada escolar `journey_*` y resumen agregado).
- **`public.session_events`**: múltiples eventos asociados a una sesión (`sessions 1 → N session_events`).
- **`public.session_recovery_opportunities`**: oportunidades de recupero por sesión (`sessions 1 → N session_recovery_opportunities`).
- **`public.ingest_session_report(jsonb)`**: RPC transaccional e idempotente encargada de insertar la sesión, sus eventos y sus oportunidades de recupero en una única transacción.

## 8. Migraciones SQL

Las migraciones ubicadas en `backend/sql/` **deben aplicarse en orden** y **no deben reescribirse** una vez aplicadas:

1. **`001_session_storage.sql`**
   - Esquema inicial, tablas (`sessions`, `session_events`), índices, RPC `ingest_session_report` y permisos base.
2. **`002_schema_v19_columns.sql`**
   - Agrega columnas de CASI / pink gems / pink dodge, mantiene compatibilidad entre schema 13 y schema 19, y actualiza la RPC.
3. **`003_analytics_views.sql`**
   - Crea vistas analíticas base:
     - `vw_sessions_summary`
     - `vw_speed_decisions`
     - `vw_behavior_after_loss`
     - `vw_daily_metrics`
4. **`004_bi_views.sql`**
   - Crea vistas simplificadas para BI / dashboard:
     - `vw_bi_session_overview`
     - `vw_bi_behavior_metrics`
     - `vw_bi_speed_decisions`
5. **`005_schema_v20_columns.sql`**
   - Agrega columnas iniciales de `schemaVersion = 20` (`braking_*`, `recovery_boosts`, `brake_presses`, `brake_releases`, `brake_held_seconds` en `sessions`; `turbo_*` en `session_events`), actualiza `ingest_session_report` y extiende `vw_sessions_summary` y `vw_bi_session_overview`.
6. **`006_schema_v20_recovery_and_journey.sql`**
   - Completa el contrato `schemaVersion = 20` definitivo (`v0.5.0`): contexto de jornada escolar (`journey_*`), métricas de recupero y multiplicadores en `sessions`, campos nuevos por evento en `session_events`, tabla `session_recovery_opportunities`, normalización de objetos vacíos `JsonUtility`, diferenciación de decisiones en transición (`transition_decision_shown` y `recovery_entered` con `transition_choice`) y cuarta vista BI `vw_bi_recovery_opportunities`.
7. **`007_bi_readonly_role.sql`**
   - Encapsula las vistas bajo `lotba_bi_definer` (`NOLOGIN`, `security_invoker = false`) con RLS en las tres tablas base y configura `lotba_bi_readonly` (`LOGIN`, `CONNECTION LIMIT 10`, `default_transaction_read_only = on`) con acceso `SELECT` exclusivamente sobre las cuatro vistas BI (`vw_bi_session_overview`, `vw_bi_behavior_metrics`, `vw_bi_speed_decisions`, `vw_bi_recovery_opportunities`), sin almacenar ni alterar contraseñas existentes.

## 9. Seguridad

- **Autenticación de ingesta (`TELEMETRY_API_TOKEN`):** `POST /api/v1/sessions` exige `Authorization: Bearer <TOKEN>` antes de parsear el cuerpo JSON, comparando hashes `SHA-256` mediante `crypto.timingSafeEqual` en tiempo constante y sin registrar encabezados ni tokens en logs.
- **Rate limiting (`express-rate-limit`):** `POST /api/v1/sessions` aplica límite configurable por IP (`60 req/min` por defecto) con `trust proxy = 1` para el balanceador de Render y respuesta `HTTP 429` + `Retry-After`. `GET /api/health` queda exento de autenticación y de rate limiting.
- **RPC `ingest_session_report(jsonb)`:** declarada con `SECURITY INVOKER` y permisos `EXECUTE` restringidos a `service_role`.
- **Aislamiento en PostgreSQL:** RLS habilitado en `sessions`, `session_events` y `session_recovery_opportunities`; `anon` y `authenticated` sin privilegios sobre tablas, secuencias, funciones ni vistas. `service_role` utilizado exclusivamente por el backend.
- **Rol BI:** el rol externo `lotba_bi_readonly` accede únicamente a las 4 vistas `vw_bi_*` mediante `lotba_bi_definer` (`CONNECTION LIMIT 10`, timeouts acotados y `default_transaction_read_only = on`). **Nunca exponer `SUPABASE_SECRET_KEY` ni credenciales en código o herramientas BI.**
- **Transporte HTTPS sin redirecciones:** el cliente Unity exige HTTPS en builds finales y mantiene `redirectLimit = 0` en `POST /api/v1/sessions` (evita pérdida del cuerpo POST o filtración del header `Authorization` hacia otro origen). La URL configurada debe apuntar al origen **HTTPS canónico sin redirects** (`301`/`302`/`308`).

## 10. Preparación para despliegue en Render (`lotba-backend-dev`)

Configuración objetivo para el servicio Web Service en Render conectado a Supabase DEV (`lotba-dev`):

- **Nombre sugerido:** `lotba-backend-dev`
- **Repositorio / Rama:** `e17-innovalab/videojuego-lotba` → `main` (una vez mergeado el PR de seguridad)
- **Root Directory:** `backend`
- **Build Command:** `npm ci`
- **Start Command:** `npm start`
- **Health Check Path:** `/api/health`
- **Instance Type:** `Free`

Variables de entorno en Render (cargar en el panel *Environment*, nunca en Git):

- `NODE_ENV=production`
- `SUPABASE_URL` *(URL del proyecto `lotba-dev`)*
- `SUPABASE_SECRET_KEY` *(Secret Key `service_role` de `lotba-dev`)*
- `TELEMETRY_API_TOKEN` *(token aleatorio de >= 32 bytes compartido con el equipo QA)*
- Opcionales con valor por defecto seguro: `RATE_LIMIT_WINDOW_MS=60000`, `RATE_LIMIT_MAX=60`, `TRUST_PROXY_HOPS=1`.

### Configuración en Unity para QA (Android y Editor)

`SessionReportTransport.DefaultBaseUrl` apunta por defecto a `https://lotba-backend-dev.onrender.com` y `LOTBA_DEVELOPMENT_TOOLS` está habilitado en Android/Standalone para el ciclo QA. El token `TELEMETRY_API_TOKEN` se mantiene **fuera de Git** y puede suministrarse de dos maneras complementarias:

- **Opción A — Pre-cargado al generar el APK (recomendado para no tipearlo en cada dispositivo):**
  1. En Unity Editor, abrir el menú superior **`LOTBA → QA telemetry token...`**.
  2. Pegar `TELEMETRY_API_TOKEN` y presionar **Guardar local para Build** (escribe `Assets/_LOTBA_Game/Resources/TelemetryQaToken.txt`, ignorado por `.gitignore`).
  3. Generar el APK normalmente: cada instalación iniciará con la URL de Render y el token listos automáticamente.
- **Opción B — Desde el dispositivo Android o para rotar el token sin recompilar:**
  1. Abrir el panel de **Herramientas de desarrollo** dentro del juego (`https://lotba-backend-dev.onrender.com` ya aparece precargado).
  2. En **Token QA (Bearer)**, pegar `TELEMETRY_API_TOKEN` y presionar **Guardar** (habilita automáticamente cualquier partida local pendiente, incluidas las pausadas por `HTTP 401`).
  3. Presionar **Probar conexión** para verificar `GET /api/health` (`Conexión exitosa · Token QA listo.`).

## 11. Tests y validaciones

- Tests automatizados del backend: `npm test` (cubre autenticación Bearer válida/ausente/inválida, no exposición en logs, rate limiting `429` + `Retry-After`, protección anti-spoofing de `X-Forwarded-For`, exención de `/api/health`, fail-fast de configuración cloud, idempotencia `201`/`200`, compatibilidad `schemaVersion` `13`/`19`/`20` y recuperación de pendientes tras `401`).
- Validación en PostgreSQL (`001`–`007`):
  - Compatibilidad de `schemaVersion = 13`, `19`, `20` temprano y `20` definitivo (`v0.5.0`)
  - Ingesta atómica e idempotente de `sessions`, `session_events` y `session_recovery_opportunities`
  - Reconciliación entre payload JSON, tablas base y vistas analíticas/BI
  - Verificación de permisos efectivos permitidos y denegados para `service_role`, `lotba_bi_readonly`, `anon` y `authenticated`

## 12. Estado del entorno

- Proyecto Supabase utilizado para QA: **DEV (`lotba-dev`)**.
- Todavía **no existe deploy de producción** definitivo.
- No publicar Secret Keys ni tokens en Git.
- No almacenar ni enviar datos personales de alumnos (únicamente el contexto institucional agregado de jornada/colegio/turno/fecha).

## 13. Limitaciones conocidas (seguridad QA, infraestructura y dominio)

- **Alcance del Bearer token compartido en cliente:** un token compartido almacenado en `PlayerPrefs` o en un cliente móvil es **una barrera operativa temporal para QA/DEV** (evita ingesta accidental o escaneos oportunistas contra el endpoint público de Render), pero es extraíble por un usuario con acceso físico/root al dispositivo o decompilación. Para producción final se recomienda evolucionar hacia credenciales efímeras por jornada/dispositivo o atestación de plataforma, manteniendo siempre validación estricta server-side y aislamiento de `SUPABASE_SECRET_KEY` en el backend.
- **Cold start en Render `Free`:** el plan gratuito de Render suspende el contenedor tras ~15 minutos sin tráfico; la primera solicitud posterior puede demorar ~30–60 s en responder, superando el timeout de `20 s` de Unity. El transporte local absorbe este escenario sin pérdida de datos: conserva el `SessionReport` en disco como `pending`, despierta la instancia con ese primer intento y completa la entrega en el reintento automático tras el cooldown de `45 s` (o al presionar **Probar conexión** antes de enviar).
- **IP pública compartida en escuelas (NAT):** varias tablets conectadas a la misma red Wi-Fi escolar comparten IP de salida. Con `RATE_LIMIT_MAX=60` req/min alcanza holgadamente para decenas de partidas por minuto; si se sincronizaran masivamente colas offline grandes al final de una jornada desde la misma IP, `HTTP 429` + `Retry-After` dosifica la entrega como fallo transitorio sin rechazar ni perder reportes (y puede ampliarse `RATE_LIMIT_MAX` por variable de entorno).
- **Captura e inmutabilidad de `journey`:** en Unity (`GameController`), el contexto `journey` se exige al iniciar la partida y el botón de administración de jornada permanece oculto durante la carrera, pero el `Snapshot()` se toma al guardar el `SessionReport` al finalizar la partida (`RunState.Finished`). Una vez persistido en disco (`session_<runId>.json`), el archivo es inmutable ante cierres o cambios posteriores de jornada.
- **Velocidad cero en transiciones (`transition_decision_shown`):** en `v0.5.0`, el corredor se detiene físicamente (`speedKmh = 0`) antes de registrar el evento de transición; por ello `speed_kmh_at_offer` se expone como `NULL` (no `0`) y la velocidad crucero previa se refleja en `base_speed_kmh_at_offer`.
- **Ventana de salida de transición (`RecoverySourceSection` en `RunSession.Transitions.cs`):** cada sección de transición (`Transition = true`) se extiende unos metros después del punto `Stop` hasta cruzar `zone_entered` hacia el tramo jugable siguiente. Si ocurriera una colisión dentro de esa franja de salida, `AddLossToLedger` la registra en la sección de transición, mientras que la transición siguiente consulta únicamente `RecoverySourceSection` (retrocediendo sobre secciones `Transition = true`); por tanto, esa pérdida suma a `summary.pointsLost` / `gemsLost` pero no se ofrece en `trans-offer-*` (conviene tenerlo presente al contrastar `points_lost` total frente a `SUM(offered_points)`).
- **Campo legado `summary.recoveryBoosts` en `v0.5.0`:** permanece en `0` en `v0.5.0` porque el rediseño de zonas de recupero lo reemplazó funcionalmente por `recoveryOffers`, `recoveryAttempts`, `recoverySucceeded`, `recoveryFailed`, `recoveryDeclined`, `recoveryInterrupted` y `recoveryOffersClosed`; la columna `recovery_boosts` se conserva para compatibilidad con reportes `v0.4.1`.
- **Centinela `transitionSection = -1`:** dado que `JsonUtility` no serializa `int?` nulo, Unity emite `transitionSection = -1` en los eventos posteriores a la última transición planificada de la ruta (y el índice `>= 0` mientras exista una transición futura).
- El near-miss de obstáculos comunes todavía no existe.
