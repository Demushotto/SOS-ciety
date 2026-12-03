# Defensa del proyecto — preguntas de código y respuestas

**Proyecto:** Seguimiento Educativo — SOS-ciety  
**Tecnologías:** C# / WinForms / .NET 11 + MySQL 8 + OxyPlot 2.2.0  
**Uso:** respuestas cortas para la defensa, con el archivo y la línea exacta donde está el código.

> **Consejo:** en la defensa no leas el código línea por línea. Di primero la idea, luego abre el archivo y muestra el bloque. Las rutas de este documento son relativas a `C:\Users\akums\Documents\SeguimientoEducativo`.

---

## 1. ¿Qué tipos de excepciones usan?

En el proyecto se usan excepciones del sistema y excepciones específicas de MySQL. La idea es **capturar cerca del origen** y mostrar un mensaje claro al usuario.

| Tipo de excepción | ¿Dónde se usa? | Ejemplo / para qué |
|---|---|---|
| `MySqlException` | Acceso a datos | Errores del servidor MySQL: conexión, credenciales, duplicados, llaves foráneas, tablas faltantes. |
| `ArgumentException` | Validación en repositorios | IDs inválidos (`idEstudiante <= 0`, `idCurso <= 0`). |
| `InvalidOperationException` | Configuración | `dbsettings.json` ilegible o `sslMode` inválido; recursos de fuente faltantes. |
| `FormatException` | Hash de contraseñas | Base64 inválido al leer un hash PBKDF2. |
| `Exception` | Frontera de la interfaz | Último recurso para no cerrar la app; se traduce con `Conexion.MensajeError`. |
| `ResultadoOperacion` | Errores de negocio esperados | No es una excepción: devuelve `Ok/Mensaje` para validaciones como “ya está inscrito”. |

### 1.1. `MySqlException` con filtros por número de error

En `Datos/RepositorioCursos.cs`:

- **Línea 105:** `catch (MySqlException ex) when (ex.Number == 1062)` → inscripción duplicada.
- **Línea 109:** `catch (MySqlException ex) when (ex.Number == 1452)` → estudiante o curso inexistente (FK).
- **Línea 113:** `catch (Exception)` → error genérico de conexión/escritura.
- **Línea 154:** `catch (MySqlException ex) when (ex.Number == 1452)` → curso inexistente al registrar actividad.

En `Presentacion/FrmAgregarDocente.cs`:

- **Línea 253:** `catch (MySqlException ex) when (ex.Number == 1062)` → correo duplicado.
- **Línea 259:** `catch (MySqlException ex) when (ex.Number == 1054 && ... "uuid_usuario")` → falta la migración de UUID.
- **Línea 267:** `catch (Exception ex)` → mensaje amigable con `Conexion.MensajeError`.

En `Presentacion/FrmLoginDocente.cs`:

- **Línea 284:** `catch (MySqlException ex) when (ex.Number == 1054 && ... "uuid_usuario")` → base desactualizada.
- **Línea 294:** `catch (Exception ex)` → credenciales, conexión o SSL.

En `Presentacion/FrmNotificaciones.cs`:

- **Línea 165:** `catch (MySqlException ex) when (ex.Number == 1146)` → tabla `notificacion` no instalada.

### 1.2. `ArgumentException` en repositorios

En `Datos/RepositorioCursos.cs`:

- **Línea 23:** `if (idEstudiante <= 0) throw new ArgumentException("Estudiante inválido.");`
- **Línea 44:** igual para listar cursos disponibles.
- **Línea 64:** `if (idCurso <= 0) throw new ArgumentException("Curso inválido.");`

### 1.3. `InvalidOperationException` en configuración

En `Conexion.cs`:

- **Línea 39:** no se pudo leer `dbsettings.json`.
- **Línea 50:** `sslMode` no es un valor válido de `MySqlSslMode`.

En `Presentacion/FontManager.cs`:

- **Líneas 129, 133 y 147:** recursos de fuente inexistentes o no legibles.

### 1.4. `FormatException` y `ArgumentException` al verificar el hash

En `Presentacion/PasswordHasher.cs`:

- **Línea 44:** `catch (FormatException) { return false; }` → el hash guardado no es Base64 válido.
- **Línea 45:** `catch (ArgumentException) { return false; }` → sal o tamaño de hash inválido.

### 1.5. `Exception` en la frontera de la interfaz

En `Program.cs`:

- **Líneas 33–41:** si falla la apertura de la lista después del login, se muestra un `MessageBox` y el ciclo de sesión continúa.

En los formularios se repite el patrón:

- `Presentacion/FrmListaEstudiantes.cs`, línea 454.
- `Presentacion/FrmAsistencia.cs`, líneas 354, 386, 435 y 550.
- `Presentacion/FrmProgreso.cs`, líneas 613 y 802.
- `Presentacion/FrmReportes.cs`, línea 171.

### 1.6. `ResultadoOperacion`: errores esperados sin excepción

En `Datos/ResultadoOperacion.cs`:

- **Líneas 4–22:** clase con `Ok`, `Mensaje` e `Id`, y los métodos `Bien(...)` / `Error(...)`.

Se usa en:

- `Datos/RepositorioCursos.cs`, líneas 88–116 y 119–161.
- `Datos/RepositorioProgreso.cs`, líneas 244–288, 293–362 y 364–382.

**Respuesta corta:** “Usamos `MySqlException` para errores de MySQL, `ArgumentException` para validar IDs, `InvalidOperationException` para configuración, `FormatException`/`ArgumentException` al leer hashes, y `Exception` como red de seguridad en la interfaz. Los errores de negocio esperados se devuelven con `ResultadoOperacion`, no con excepciones.”

---

## 2. ¿Dónde se usó herencia?

### 2.1. Herencia de formularios: `BentoForm : Form`

En `Presentacion/BentoForm.cs`:

- **Línea 10:** `public class BentoForm : Form`
- **Líneas 12–16:** constructor con `DoubleBuffered = true` y `AutoScaleMode = Dpi`.
- **Líneas 18–22:** `OnShown` aplica el tema.
- **Líneas 24–27:** `ApplyBentoStyle()` llama a `Theme.Apply(this)`.

Todos estos formularios heredan de `BentoForm` y reciben el mismo tema, escalado y doble buffer:

- `FrmSeleccionRol` (`Presentacion/FrmSeleccionRol.cs`, línea 12).
- `FrmLoginDocente` (`Presentacion/FrmLoginDocente.cs`, línea 14).
- `FrmListaEstudiantes` (`Presentacion/FrmListaEstudiantes.cs`, línea 14).
- `FrmPrincipal` (`Presentacion/FrmPrincipal.cs`, línea 8).
- `FrmAsistencia` (`Presentacion/FrmAsistencia.cs`, línea 13).
- `FrmAsistenciaEstudiante` (`Presentacion/FrmAsistenciaEstudiante.cs`, línea 9).
- `FrmCursos` (`Presentacion/FrmCursos.cs`, línea 11).
- `FrmObservaciones` (`Presentacion/FrmObservaciones.cs`, línea 9).
- `FrmProgreso` (`Presentacion/FrmProgreso.cs`, línea 19).
- `FrmReportes` (`Presentacion/FrmReportes.cs`, línea 11).
- `FrmDocentes` (`Presentacion/FrmDocentes.cs`, línea 14).
- `FrmMaterias` (`Presentacion/FrmMaterias.cs`, línea 14).
- `FrmNotificaciones` (`Presentacion/FrmNotificaciones.cs`, línea 9).
- `FrmMenuDocente` (`Presentacion/FrmMenuDocente.cs`, línea 17).
- `FrmAgregarDocente`, `FrmAgregarEstudiante`, `FrmAgregarMateria`, `FrmEditarEvaluacion`, `FrmHorarioMaterias`, `FrmDatosPersonales`, `FrmLoginEstudiante`.

### 2.2. Herencia de administración: `FrmAdmin : FrmMenuDocente`

En `Presentacion/FrmAdmin.cs`:

- **Línea 10:** `public class FrmAdmin : FrmMenuDocente`

Esto es el ejemplo más claro de reutilización: el administrador **hereda todo el menú y comportamiento del docente** y agrega la gestión de docentes, materias y estudiantes. No se duplicó el menú.

### 2.3. Herencia de controles personalizados

| Clase base | Clase derivada | Archivo / línea |
|---|---|---|
| `Button` | `RoundedButton` | `Presentacion/RoundedButton.cs`, línea 10 |
| `Panel` | `BentoCard` | `Presentacion/BentoCard.cs`, línea 10 |
| `Panel` | `GraficoProgreso` | `Presentacion/GraficoProgreso.cs`, línea 20 |
| `Panel` | `BufferedPanel` | `Presentacion/BufferedControls.cs`, línea 8 |
| `TableLayoutPanel` | `BufferedTableLayoutPanel` | `Presentacion/BufferedControls.cs`, línea 24 |
| `FlowLayoutPanel` | `BufferedFlowLayoutPanel` | `Presentacion/BufferedControls.cs`, línea 40 |
| `DataGridView` | `WavyHeaderGridView` | `Presentacion/BufferedControls.cs`, línea 57 |
| `UserControl` | `AnimatedSearchBox` | `Presentacion/BufferedControls.cs`, línea 73 |
| `StatusStrip` | `AccentStatusStrip` | `Presentacion/BufferedControls.cs`, línea 224 |
| `TableLayoutPanel` | `SidebarNavigationPanel` | `Presentacion/BufferedControls.cs`, línea 268 |
| `TextBox` | `AnimatedTextBox` | `Presentacion/BufferedControls.cs`, línea 352 |
| `Panel` | `AvatarPanel` | `Presentacion/FrmDatosPersonales.cs`, línea 523 |
| `Control` | `InsigniaIcono` | `Presentacion/FrmPrincipal.cs`, línea 363 |

**Respuesta corta:** “Usamos herencia en dos niveles: formularios que heredan de `BentoForm` para compartir tema y escalado, y `FrmAdmin` que hereda de `FrmMenuDocente` para reutilizar todo el menú del docente. También creamos controles propios heredando de `Button`, `Panel`, `DataGridView`, etc.”

---

## 3. ¿Dónde está el código principal?

| Función | Archivo | Líneas |
|---|---|---|
| Punto de entrada y ciclo de sesión | `Program.cs` | 17–42 |
| Lectura de `dbsettings.json` y cadena de conexión | `Conexion.cs` | 25–70 |
| Abrir conexión | `Conexion.cs` | 73–76 |
| Mensaje amigable si MySQL no responde | `Conexion.cs` | 82–100 |
| Login por ID/correo, rol y hash | `Presentacion/FrmLoginDocente.cs` | 214–303 |
| Verificación PBKDF2 y migración de clave antigua | `Presentacion/PasswordHasher.cs` | 11–52 |
| Reglas de contraseña | `Presentacion/PasswordPolicy.cs` | 11–17 |
| Datos de la sesión actual | `Sesion.cs` | 8–16 |
| Lista de estudiantes y búsqueda | `Presentacion/FrmListaEstudiantes.cs` | 420–509 |
| Alta de estudiante | `Presentacion/FrmAgregarEstudiante.cs` | 172–238 |
| Asistencia diaria | `Presentacion/FrmAsistencia.cs` | 183–310 |
| Historial de asistencia por estudiante | `Presentacion/FrmAsistenciaEstudiante.cs` | 60–223 |
| Cursos, inscripciones y actividades | `Datos/RepositorioCursos.cs` | 10–175 |
| Pantalla de cursos | `Presentacion/FrmCursos.cs` | 28–260 |
| Observaciones | `Presentacion/FrmObservaciones.cs` | 21–160 |
| Progreso, evaluaciones y gráfica | `Presentacion/FrmProgreso.cs` | 38–180, 240–460 |
| Consultas de progreso | `Datos/RepositorioProgreso.cs` | 93–240 |
| Editar/eliminar asistencia y evaluaciones | `Datos/RepositorioProgreso.cs` | 244–382 |
| Reportes e impresión | `Presentacion/FrmReportes.cs` | 22–180 |
| Notificaciones | `Presentacion/FrmNotificaciones.cs` | 15–200 |
| Lógica de alertas/avisos | `Datos/ServicioNotificaciones.cs` | 19–173 |
| Panel de administración | `Presentacion/FrmAdmin.cs` | 10–250 |
| Docentes | `Presentacion/FrmDocentes.cs` | 24–500 |
| Materias | `Presentacion/FrmMaterias.cs` | 24–630 |
| Esquema y datos de la base | `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` | 1–543 |
| Migraciones | `Documentacion/05`, `06`, `11`, `13`, `15` | — |

**Respuesta corta:** “La entrada está en `Program.cs`; la conexión y configuración en `Conexion.cs`; el acceso a datos en `Datos/`; la interfaz en `Presentacion/`; la seguridad en `PasswordHasher.cs`, `PasswordPolicy.cs` y `Sesion.cs`; y el esquema en `Documentacion/14_DESPLIEGUE_SOS_STAR.sql`.”

---

## 4. ¿Qué seguridad están usando?

### 4.1. Autenticación y roles

En `Presentacion/FrmLoginDocente.cs`:

- **Línea 214:** `string rolEsperado = EsAdmin ? "admin" : "docente";`
- **Líneas 225–232:** consulta parametrizada por `id_usuario` o `correo`.
- **Línea 242:** `PasswordHasher.Verify(password, storedPassword, out upgradedPassword)`.
- **Líneas 255–262:** si la clave era antigua, se actualiza a PBKDF2.
- **Líneas 264–275:** se valida que el rol de la base coincida con el rol elegido.
- **Líneas 277–282:** se llena `Sesion` con ID, UUID, nombre y rol.

La UI también restringe: en `Presentacion/FrmListaEstudiantes.cs`, **líneas 104–120**, Docentes y Materias solo se agregan si `_esAdmin` es verdadero.

### 4.2. Contraseñas con PBKDF2-SHA256

En `Presentacion/PasswordHasher.cs`:

- **Línea 11:** prefijo `pbkdf2-sha256`.
- **Línea 12:** **210,000 iteraciones**.
- **Línea 13:** sal de **16 bytes**.
- **Línea 14:** hash de **32 bytes**.
- **Líneas 18–22:** sal aleatoria con `RandomNumberGenerator.GetBytes`, derivación con `Rfc2898DeriveBytes.Pbkdf2` y formato `prefijo$iteraciones$sal$hash`.
- **Línea 42:** comparación en tiempo constante con `CryptographicOperations.FixedTimeEquals`.
- **Líneas 48–52:** compatibilidad con contraseñas antiguas: si coinciden, se genera el hash nuevo (`upgradedValue`) y se actualiza en el login.

En `Presentacion/PasswordPolicy.cs`, **líneas 11–17**: mínimo 7 caracteres, una mayúscula, un número y un símbolo.

### 4.3. Prevención de inyección SQL

Todas las consultas usan parámetros `@nombre` con `MySqlCommand.Parameters.AddWithValue`; no se concatena texto del usuario. Ejemplos:

- `Presentacion/FrmLoginDocente.cs`, líneas 225–232.
- `Datos/RepositorioCursos.cs`, líneas 14–17 y 96–102.
- `Presentacion/FrmAgregarDocente.cs`, líneas 236–246.
- `Presentacion/FrmAgregarMateria.cs`, líneas 194–202.
- `Datos/RepositorioProgreso.cs`, líneas 251–256 y 321–351.
- `Datos/ServicioNotificaciones.cs`, líneas 41–50.

### 4.4. Integridad y permisos en la base

- Llaves foráneas con `ON DELETE RESTRICT` / `CASCADE` / `SET NULL`.
- `UNIQUE` en correo, código de estudiante, nombre de materia, UUID, inscripción y notificación.
- `CHECK` en evaluación: puntaje ≥ 0, máximo > 0, puntaje ≤ máximo.
- `ENUM` para estados de asistencia y niveles de habilidad.
- InnoDB y `utf8mb4` en todas las tablas.
- Usuario de base dedicado y TLS en Aiven (`sslMode: VerifyFull`, `sslCa: ca.pem`).

### 4.5. Limitaciones que conviene reconocer

- `dbsettings.json` guarda la contraseña en texto plano; se protege con permisos del sistema de archivos, no con cifrado propio.
- El control de roles es a nivel de aplicación; la base usa un usuario compartido. Para mayor aislamiento se podría usar un backend o usuarios de BD por rol.
- No hay pantalla de cambio de contraseña, bloqueo por intentos fallidos ni bitácora de auditoría.
- El ejecutable no está firmado digitalmente; Smart App Control puede bloquearlo.

**Respuesta corta:** “Usamos autenticación por ID/correo + contraseña, roles validados en el login, PBKDF2-SHA256 con 210,000 iteraciones y sal aleatoria, comparación en tiempo constante, política de complejidad, consultas parametrizadas, llaves foráneas, `UNIQUE`, `CHECK` y TLS con Aiven. Como mejoras pendientes: cifrar la configuración, firmar el EXE y agregar auditoría.”

---

## 5. ¿Cómo y dónde aplican la normalización de datos?

### 5.1. Idea general

La base está normalizada hasta **tercera forma normal (3NF)**:

- **1NF:** cada columna es atómica; no hay listas separadas por comas ni grupos repetidos. Cada asistencia, evaluación u observación es una fila.
- **2NF:** cada tabla tiene una clave primaria; los datos que dependen de una relación many-to-many se guardan en tablas intermedias.
- **3NF:** no hay dependencias transitivas; por ejemplo, en `asistencia` no se repite el nombre del estudiante ni el nombre del curso, solo sus IDs.

### 5.2. Tablas y relaciones

| Tabla | Función | Clave / relación |
|---|---|---|
| `usuario` | Docentes y administradores | PK `id_usuario`; UUID único; correo único. |
| `estudiante` | Datos del estudiante | PK `id_estudiante`; código único. |
| `curso` | Materias/cursos | PK `id_curso`; `id_docente` → `usuario`; nombre único. |
| `inscripciones` | Relación M:N estudiante–curso | PK propia; `UNIQUE (id_estudiante, id_curso)`; FKs. |
| `actividad` | Actividades de un curso | `id_curso` → `curso` (1:N). |
| `asistencia` | Asistencia por estudiante/curso/actividad | FKs a estudiante, curso y actividad. |
| `evaluacion` | Notas por estudiante/curso/actividad | FKs + `CHECK` de puntajes. |
| `observacion` | Comentarios del educador | FKs a estudiante, usuario y curso. |
| `habilidad` | Catálogo de habilidades | PK; nombre único. |
| `estudiante_habilidad` | Relación M:N estudiante–habilidad–actividad | `UNIQUE (id_estudiante, id_habilidad, id_actividad)`; FKs. |
| `notificacion` | Avisos por usuario | FK a usuario; `UNIQUE (id_usuario_destino, uuid_evento)`. |

### 5.3. Dónde está aplicada en el SQL

En `Documentacion/14_DESPLIEGUE_SOS_STAR.sql`:

- **`inscripciones`**: líneas 273–282. La línea 279 tiene `UNIQUE KEY id_estudiante (id_estudiante, id_curso)`. Eso resuelve el many-to-many y evita doble inscripción.
- **`estudiante_habilidad`**: líneas 172–186. La línea 181 tiene `UNIQUE (id_estudiante, id_habilidad, id_actividad)`.
- **`evaluacion`**: líneas 206–228. Las líneas 226–228 tienen los `CHECK` de puntajes.
- **`asistencia`**: líneas 81–95. FKs a estudiante, curso y actividad.
- **`curso`**: líneas 115–124. `id_docente` es FK a `usuario`; no se repite el nombre del docente en cada curso.
- **`usuario`**: líneas 366–376. `uuid_usuario` y `correo` son únicos.
- **`notificacion`**: líneas 302–314. `UNIQUE (id_usuario_destino, uuid_evento)` evita duplicar el mismo aviso.

### 5.4. Dónde está aplicada en C#

- `Datos/RepositorioCursos.cs` usa `JOIN` entre `inscripciones` y `curso` (líneas 25–32) y `NOT EXISTS` para cursos disponibles (líneas 46–52).
- `Datos/RepositorioProgreso.cs` calcula asistencia y notas con `JOIN` y `GROUP BY` (líneas 165–240); no guarda totales duplicados.
- `Datos/ServicioNotificaciones.cs` genera alertas consultando `asistencia`, `evaluacion`, `estudiante` y `curso` (líneas 96–160), en lugar de almacenar copias de esos datos.
- Las vistas `vw_porcentaje_asistencia`, `vw_inasistencias`, `vw_alertas_inasistencia` y `vw_progreso_educativo` (al final del SQL, desde la línea 477) calculan datos derivados; no se almacenan como columnas redundantes.

### 5.5. Excepción intencional: `notificacion`

`notificacion` guarda `titulo` y `mensaje` como una **foto del evento** en el momento en que se generó. No es una violación de 3NF: es un registro histórico que debe conservar el texto original aunque luego cambie el nombre de la materia o del estudiante. La relación con el usuario sí está normalizada mediante `id_usuario_destino`.

**Respuesta corta:** “Aplicamos 1NF evitando grupos repetidos y listas en columnas; 2NF con claves primarias y tablas intermedias para many-to-many (`inscripciones` y `estudiante_habilidad`); y 3NF evitando dependencias transitivas, por ejemplo guardando solo `id_docente` en `curso` y solo IDs en `asistencia` y `evaluacion`. Los cálculos derivados van en vistas, no en columnas duplicadas. La única excepción intencional es `notificacion`, que guarda el texto del evento como historial.”

---

## 6. Preguntas extra que probablemente hagan

### ¿Por qué MySQL y no SQLite?

Porque el sistema es multiusuario y necesita una base central: varios docentes conectados al mismo tiempo, llaves foráneas, vistas, respaldos y acceso remoto con TLS. SQLite es un archivo local y no está pensado para varios equipos escribiendo a la vez. MySQL en Aiven permite centralizar los datos y administrar respaldos.

### ¿Por qué WinForms y no una aplicación web?

Porque el requisito era una aplicación de escritorio para Windows, con acceso directo a MySQL y despliegue sencillo en las computadoras de la fundación. WinForms permite construir la interfaz rápidamente con los conocimientos del equipo. Una versión web sería una mejora futura para acceso desde cualquier dispositivo.

### ¿Qué arquitectura tienen?

Una separación en capas:

- **Presentación:** formularios en `Presentacion/`.
- **Datos:** repositorios y servicios en `Datos/`.
- **Configuración/dominio:** `Conexion.cs`, `Sesion.cs`, `Program.cs`, modelos.
- **Base de datos:** scripts en `Documentacion/` y `base de datos/`.

No es MVC puro, pero mantiene separación de responsabilidades: los formularios no deberían armar SQL complejo; los repositorios no muestran `MessageBox`.

### ¿Cómo funciona el login paso a paso?

1. El usuario elige Docente o Administrador (`FrmSeleccionRol`).
2. Escribe ID o correo y contraseña (`FrmLoginDocente`).
3. Se busca el usuario con una consulta parametrizada.
4. Se verifica la contraseña con `PasswordHasher.Verify`.
5. Si el hash es antiguo, se actualiza a PBKDF2.
6. Se compara el rol de la base con el rol elegido.
7. Se llena `Sesion` y se abre `FrmListaEstudiantes`.
8. Al cerrar la lista, `Program.cs` vuelve a la selección de rol.

### ¿Cómo evitan la doble inscripción?

Con `UNIQUE (id_estudiante, id_curso)` en `inscripciones` y el `catch (MySqlException ex) when (ex.Number == 1062)` en `RepositorioCursos.cs` (línea 105). La base es la última defensa; la interfaz muestra “El estudiante ya está inscrito en este curso”.

### ¿Cómo calculan el progreso?

Con consultas SQL que suman puntajes y máximos por curso, y con `CalculosProgreso.Porcentaje` (`RepositorioProgreso.cs`, líneas 14–30). La vista `vw_progreso_educativo` compara la primera y la última evaluación. La gráfica se dibuja en `GraficoProgreso.cs` con OxyPlot.

### ¿Qué librería gráfica usan y por qué?

**OxyPlot.WindowsForms 2.2.0** (paquete NuGet, licencia MIT). `GraficoProgreso.cs` crea un `PlotModel` con `CategoryAxis` para las materias, `LinearAxis` de 0 a 100 para los porcentajes y un `BarSeries` horizontal. Cada `BarItem` se colorea según el promedio: verde ≥ 70, ámbar ≥ 50 y rojo < 50, igual que la tabla. El eje marca una línea de referencia en 70 %. Se eligió OxyPlot porque es liviano, funciona con WinForms y se publica dentro del EXE autocontenido sin dependencias nativas.

### ¿Cómo funcionan las notificaciones?

`ServicioNotificaciones` tiene dos fuentes:

1. **Avisos guardados:** nuevas materias/actividades se insertan en `notificacion` para todos los docentes y administradores (`Publicar`, líneas 34–58).
2. **Alertas calculadas:** al abrir la ventana, se consultan faltas repetidas y promedios menores al 60 % (`CargarAlertasDeAsistencia` y `CargarAlertasDeNotas`, líneas 96–160).

La tabla tiene `UNIQUE (id_usuario_destino, uuid_evento)` para no duplicar el mismo evento.

### ¿Qué pasa si MySQL está caído?

`Conexion.MensajeError` (`Conexion.cs`, líneas 82–100) detecta el error de conexión y muestra un mensaje que indica revisar `dbsettings.json`, el servidor, el host/puerto y los permisos. La app no se cierra; el usuario puede corregir y volver a intentar.

### ¿Cómo se protege la contraseña en la base?

No se guarda la contraseña, sino un hash PBKDF2-SHA256 con sal aleatoria y 210,000 iteraciones. En el login se deriva el hash con la misma sal y se compara en tiempo constante. Si la base se filtra, no se pueden leer las contraseñas directamente.

### ¿Qué es `uuid_usuario` y por qué lo agregaron?

Es un identificador estable y no secuencial para usuarios/docentes. `id_usuario` sigue siendo la clave interna y la FK de las demás tablas; el UUID sirve para identificar al usuario sin exponer el ID incremental y para integraciones futuras. La migración está en `Documentacion/11_MIGRACION_UUID_USUARIO.sql`.

### ¿Qué es `ResultadoOperacion`?

Es una clase que devuelve `Ok`, `Mensaje` e `Id` para operaciones de escritura. Permite que el repositorio informe un error de negocio (“curso inválido”, “ya inscrito”) sin lanzar una excepción y sin mostrar `MessageBox` desde la capa de datos. Está en `Datos/ResultadoOperacion.cs`.

### ¿Qué es `BentoForm`?

Es la clase base de los formularios. Hereda de `Form`, activa doble buffer, escalado DPI y aplica el tema visual (`Theme.Apply`) cuando la ventana se muestra. Así todos los formularios comparten el mismo estilo sin repetir código.

### ¿Cómo se despliega en un cliente?

Se entrega el EXE autocontenido, `dbsettings.json` y `ca.pem`; el cliente descomprime y ejecuta. La base vive en Aiven o en un MySQL central. No se instala Laragon ni MySQL en cada PC. El manual completo está en `Documentacion/Manual_Usuario_Instalacion.md`.

### ¿Qué mejorarían si tuvieran más tiempo?

- Cifrar o proteger con DPAPI la contraseña de `dbsettings.json`.
- Firmar digitalmente el EXE para evitar bloqueos de Smart App Control.
- Agregar pantalla de cambio de contraseña y bloqueo por intentos fallidos.
- Agregar auditoría (quién cambió qué y cuándo).
- Mover la lógica a un backend/API para no exponer MySQL al cliente.
- Agregar pruebas automatizadas de repositorios y validaciones.
- Un instalador o asistente de primera ejecución que configure la conexión.

---

## 7. Mapa rápido para abrir en la defensa

| Si preguntan… | Abrir… |
|---|---|
| Excepciones | `Datos/RepositorioCursos.cs` (105–116), `Presentacion/FrmLoginDocente.cs` (284–300), `Presentacion/PasswordHasher.cs` (44–45) |
| Herencia | `Presentacion/BentoForm.cs` (10–27), `Presentacion/FrmAdmin.cs` (10) |
| Login y seguridad | `Presentacion/FrmLoginDocente.cs` (214–303), `Presentacion/PasswordHasher.cs` (11–52), `Presentacion/PasswordPolicy.cs` (11–17) |
| Conexión | `Conexion.cs` (25–100), `dbsettings.json` |
| Normalización | `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` (tablas y FKs), `Datos/RepositorioCursos.cs` (25–52) |
| Notificaciones | `Datos/ServicioNotificaciones.cs` (34–160), `Presentacion/FrmNotificaciones.cs` (15–200) |
| Progreso | `Datos/RepositorioProgreso.cs` (93–240), `Presentacion/FrmProgreso.cs` (38–180) |
| Despliegue | `Documentacion/Manual_Usuario_Instalacion.md`, `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` |

---

## 8. Respuesta de 30 segundos para cerrar

“Seguimiento Educativo es una aplicación WinForms conectada a MySQL. La entrada está en `Program.cs`; la conexión se configura en `dbsettings.json` y se arma en `Conexion.cs`; la interfaz está en `Presentacion/` y el acceso a datos en `Datos/`. Usamos herencia de `BentoForm` para el tema y de `FrmMenuDocente` para el panel de administración. La seguridad se basa en PBKDF2-SHA256 con 210,000 iteraciones, sal aleatoria, comparación en tiempo constante, política de contraseñas, roles validados en el login y consultas parametrizadas. La base está en 3NF, con tablas intermedias para inscripciones y habilidades, llaves foráneas, `UNIQUE`, `CHECK` y vistas para los cálculos. Para el cliente, el EXE se conecta a un MySQL central en Aiven con TLS; no se instala Laragon en cada PC.”
