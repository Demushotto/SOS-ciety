# Guía — Módulo Cursos

**Responsable:** compañero/a B
**Objetivo:** mostrar los cursos en los que está inscrito el estudiante,
sus actividades y permitir inscribirlo en otro curso disponible.

---

## 1. Historia de usuario

> Como educador, abro la información de un estudiante, entro a
> **Cursos**, veo los talleres en los que está inscrito, la descripción y
> las actividades de cada uno, y puedo inscribirlo en un curso nuevo sin
> repetir uno que ya tenga.

## 2. Alcance

### Obligatorio

- Listar los cursos inscritos del estudiante.
- Mostrar nombre, fecha, descripción, cantidad de actividades y de
  evaluaciones.
- Al seleccionar un curso, mostrar sus actividades.
- Inscribir al estudiante en un curso disponible.
- Impedir duplicados.
- Refrescar la lista después de inscribir.
- Mostrar estado vacío si no tiene cursos.
- Registrar una actividad en el curso seleccionado. La semana y el año
  se calculan a partir de la fecha, sin agregar columnas a la base.

### Opcional (solo si sobra tiempo)

- Crear/editar cursos (esto ya sería una pantalla de administración).
- Eliminar una inscripción (con confirmación).
- Buscar cursos por nombre.
- Exportar la lista de cursos.

No implementes “eliminar curso”: la base tiene `ON DELETE RESTRICT` y
podría fallar si el curso tiene inscripciones, actividades o
evaluaciones. Para el alcance de este módulo no hace falta.

## 3. Archivos que debes crear

```
Presentacion/FrmCursos.cs
Presentacion/FrmCursoDetalle.cs        (opcional)
Presentacion/FrmInscribirCurso.cs      (recomendado)
```

No modifiques `Conexion.cs`, `Styles.cs` ni los módulos que ya
funcionan. La conexión al menú se hace con un `case` en
`FrmPrincipal.AbrirModulo` (ver punto 5).

## 4. Datos que ya existen

### `curso`

| Columna | Tipo | Observación |
|---|---|---|
| `id_curso` | INT AUTO_INCREMENT | PK |
| `nombre` | VARCHAR(150) | obligatorio |
| `fecha` | DATE | puede ser NULL |
| `descripcion` | TEXT | puede ser NULL |

### `inscripciones`

| Columna | Tipo | Observación |
|---|---|---|
| `id_inscripcion` | INT AUTO_INCREMENT | PK |
| `fecha_inscripcion` | DATE | obligatoria |
| `id_estudiante` | INT | FK a `estudiante` |
| `id_curso` | INT | FK a `curso` |

Tiene `UNIQUE (id_estudiante, id_curso)`: un estudiante no puede estar
inscrito dos veces al mismo curso.

### `actividad`

| Columna | Tipo | Observación |
|---|---|---|
| `id_actividad` | INT AUTO_INCREMENT | PK |
| `nombre` | VARCHAR(150) | obligatorio |
| `descripcion` | TEXT | puede ser NULL |
| `fecha` | DATE | obligatoria |
| `id_curso` | INT | FK a `curso` |

### `evaluacion`

Se usa solo para contar evaluaciones por curso. No necesitas mostrar
las notas aquí; eso ya lo hace el módulo Progreso.

Datos actuales: 9 cursos, 25 inscripciones, 12 actividades.
Luis Fernando (`SOS-00001`) tiene:
- **Apoyo escolar y nivelación primaria** (4 actividades).
- **Taller de música: charango y guitarra** (0 actividades).

## 5. Cómo se abre el módulo

`FrmPrincipal` ya tiene la tarjeta y el botón lateral **Cursos**.
Actualmente muestran “módulo en construcción”. Agrega este caso en
`Presentacion/FrmPrincipal.cs`, dentro de `AbrirModulo`:

```csharp
case "Cursos":
    new FrmCursos(_nombreEstudiante, _codigoEstudiante)
        .Show(this);
    break;
```

La firma del constructor debe ser:

```csharp
public FrmCursos(string nombreEstudiante, string codigoEstudiante)
```

No uses `ShowDialog()`; los módulos se abren con `.Show(this)` para no
bloquear el menú del estudiante.

## 6. Pantalla sugerida

Mantén el estilo de `FrmDatosPersonales`, `FrmAsistencia` y
`FrmProgreso`.

- Tamaño `1120 x 760`, mínimo `900 x 620`.
- `StartPosition = CenterScreen`, `Font = Styles.F("Segoe UI", 10F)`,
  `BackColor = Styles.Fondo`, `AutoScaleMode = Dpi`.
- Encabezado navy de 96 px:
  - “Cursos” en blanco, 20 pt.
  - Subtítulo: `nombre · Código SOS-00001`.
- Contenido con `Padding = new Padding(28, 24, 28, 24)`.
- Tres tarjetas de resumen (alto 110):
  - **Cursos inscritos**.
  - **Actividades** (suma de actividades de sus cursos).
  - **Evaluaciones** (conteo total).
- Zona principal dividida en dos columnas:
  - **Izquierda (40 %)**: tarjeta “Mis cursos” con un `ListBox` o
    `DataGridView` de cursos inscritos. Cada elemento muestra el nombre
    y la fecha. Al seleccionar, se actualiza el detalle.
  - **Derecha (60 %)**: tarjeta “Detalle del curso” con:
    - Nombre del curso.
    - Fecha (“Sin fecha” si es NULL).
    - Descripción (con `Label` multilínea o `TextBox` de solo lectura).
    - Mini tabla de actividades: `Fecha`, `Actividad`, `Descripción`.
- Pie de 64 px:
  - Texto “Inscripciones y actividades registradas en sos_star.”
  - Botón **Inscribir en curso** (azul) y **Cerrar** (contorno).

Si prefieres una sola tabla, también es válido: una grilla de cursos
arriba y otra de actividades abajo. Lo importante es que el detalle se
entienda y que no se corte la información.

> **Regla de docking:** agrega el panel `Fill` antes que los paneles
> `Top`/`Bottom`. Si agregas la cabecera primero, esta tapa la tabla
> (nos pasó en Progreso). Usa el patrón de `FrmProgreso.CrearTarjetaEvaluaciones`.

### Estado vacío

Si el estudiante no tiene cursos, muestra un panel blanco con:

> “Este estudiante todavía no está inscrito en ningún curso.”

Y deja visible el botón **Inscribir en curso**.

## 7. Formulario “Inscribir en curso”

- Tamaño `600 x 520`, mínimo `520 x 460`, `CenterParent`.
- Encabezado navy: “Inscribir en curso” + nombre del estudiante.
- `ComboBox` con los cursos disponibles (`DropDownList`).
- Al seleccionar un curso, muestra fecha, descripción y cantidad de
  actividades.
- Botones **Inscribir** (azul) y **Cancelar** (contorno).
- Si no hay cursos disponibles, muestra “El estudiante ya está inscrito
  en todos los cursos” y deshabilita el botón.

Al confirmar:

1. Validar que haya un curso seleccionado.
2. Llamar a `RepositorioCursos.Inscribir(idEstudiante, idCurso)`.
3. Si `resultado.Ok`, cerrar con `DialogResult.OK`.
4. Si el curso ya estaba inscrito, mostrar el mensaje del repositorio
   y no cerrar.
5. El formulario padre recarga la lista y selecciona el curso nuevo.

## 8. Contrato con la lógica interna

Usa los repositorios del compañero de lógica:

```csharp
using SeguimientoEducativo.Datos;

List<CursoResumen> cursos =
    RepositorioCursos.ListarDelEstudiante(_idEstudiante);

List<ActividadItem> actividades =
    RepositorioCursos.ListarActividades(idCurso);

List<CursoResumen> disponibles =
    RepositorioCursos.ListarDisponibles(_idEstudiante);

ResultadoOperacion r =
    RepositorioCursos.Inscribir(_idEstudiante, idCurso);
```

### Cómo obtener el ID del estudiante

```csharp
var est = RepositorioEstudiantes.ObtenerPorCodigo(_codigoEstudiante);
if (est == null)
{
    MessageBox.Show("No se encontró el estudiante.", Text,
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
    Close();
    return;
}
_idEstudiante = est.Id;
```

## 9. SQL de referencia

### Cursos inscritos

```sql
SELECT c.id_curso,
       c.nombre,
       c.fecha,
       c.descripcion,
       (SELECT COUNT(*)
          FROM actividad a
         WHERE a.id_curso = c.id_curso) AS actividades,
       (SELECT COUNT(*)
          FROM evaluacion e
         WHERE e.id_curso = c.id_curso
           AND e.id_estudiante = @idEstudiante) AS evaluaciones
FROM inscripciones i
INNER JOIN curso c ON c.id_curso = i.id_curso
WHERE i.id_estudiante = @idEstudiante
ORDER BY c.fecha DESC, c.nombre;
```

### Cursos disponibles

```sql
SELECT c.id_curso,
       c.nombre,
       c.fecha,
       c.descripcion,
       (SELECT COUNT(*)
          FROM actividad a
         WHERE a.id_curso = c.id_curso) AS actividades
FROM curso c
WHERE NOT EXISTS (
    SELECT 1
    FROM inscripciones i
    WHERE i.id_curso = c.id_curso
      AND i.id_estudiante = @idEstudiante
)
ORDER BY c.nombre;
```

### Actividades de un curso

```sql
SELECT id_actividad, nombre, descripcion, fecha
FROM actividad
WHERE id_curso = @idCurso
ORDER BY fecha DESC, id_actividad DESC;
```

### Inscribir

```sql
INSERT INTO inscripciones
    (fecha_inscripcion, id_estudiante, id_curso)
VALUES
    (@fecha, @idEstudiante, @idCurso);
```

Usa `DateTime.Today` para `@fecha`. La restricción `UNIQUE` evita
duplicados; si se intenta repetir, MySQL devuelve el error **1062**.
El repositorio debe traducirlo a:

> “El estudiante ya está inscrito en este curso.”

No hagas `SELECT` + `INSERT` sin manejar la carrera: igual puede fallar
la restricción. Es mejor intentar el `INSERT` y capturar el error.

## 10. Validaciones

- Estudiante existente.
- Curso existente.
- No inscribir dos veces el mismo curso.
- Fecha de inscripción = hoy.
- No permitir inscribir si el curso ya no existe.
- Si la base falla, mostrar mensaje y no cerrar el formulario.

## 11. Criterios de aceptación

- [ ] El módulo abre desde la tarjeta y desde el botón lateral.
- [ ] Luis (`SOS-00001`) muestra **2 cursos**: Apoyo escolar y Música.
- [ ] Apoyo escolar muestra **4 actividades**.
- [ ] Música muestra el estado “Sin actividades registradas”.
- [ ] Se puede registrar una actividad y verla en la semana/año
      correspondientes a su fecha.
- [ ] Los nombres con tildes se ven bien: “nivelación”, “música”,
      “panadería”, “carpintería”.
- [ ] “Inscribir en curso” muestra solo cursos no inscritos.
- [ ] Al inscribir, la lista se actualiza y el curso aparece.
- [ ] Intentar inscribir el mismo curso otra vez muestra un mensaje y
      no duplica la fila.
- [ ] Un estudiante sin cursos muestra el estado vacío.
- [ ] Al cerrar se vuelve a `FrmPrincipal`.
- [ ] `dotnet build SeguimientoEducativo.csproj -v minimal` termina con
      0 errores.
- [ ] No aparece `??`.

## 12. Prueba de base de datos

Para verificar una inscripción:

```sql
SELECT i.id_inscripcion, i.fecha_inscripcion,
       e.codigo_estudiante, e.nombre, e.apellido,
       c.nombre AS curso
FROM inscripciones i
INNER JOIN estudiante e ON e.id_estudiante = i.id_estudiante
INNER JOIN curso c ON c.id_curso = i.id_curso
WHERE e.codigo_estudiante = 'SOS-00001'
ORDER BY c.nombre;
```

Si hiciste una prueba y quieres limpiar:

```sql
DELETE FROM inscripciones
WHERE id_estudiante = 1
  AND id_curso = 2;   -- solo el curso que agregaste de prueba
```

No borres inscripciones reales sin avisar.

## 13. Errores comunes

| Síntoma | Causa probable | Solución |
|---|---|---|
| `Duplicate entry` | ya estaba inscrito | capturar `MySqlException.Number == 1062` |
| `Cannot add or update a child row` | curso o estudiante inexistente | validar IDs antes |
| El detalle no cambia | falta `SelectedIndexChanged` | conectar el evento del listado |
| La cabecera tapa la tabla | orden de docking | agregar `Fill` antes de `Top` |
| Se duplican cursos en el combo | consulta sin `NOT EXISTS` | usar la consulta de disponibles |
| `??` en los nombres | archivo ANSI | guardar en UTF-8 |

## 14. Checklist de entrega

- [ ] `FrmCursos.cs` compila.
- [ ] `FrmInscribirCurso.cs` compila (si lo hiciste).
- [ ] El `case "Cursos"` está en `FrmPrincipal`.
- [ ] Probaste con Luis y con un estudiante sin cursos.
- [ ] Probaste inscribir y repetir la inscripción.
- [ ] Revisaste tildes y el estado vacío.
- [ ] Avisaste qué archivos tocaste.
