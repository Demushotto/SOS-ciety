# Guía — Módulo Observaciones

**Responsable:** compañero/a A
**Objetivo:** que el educador vea las observaciones de un estudiante y
pueda registrar una observación nueva, guardándola en MySQL.

---

## 1. Historia de usuario

> Como educador, entro a la información de un estudiante, abro
> **Observaciones**, veo el historial de comentarios y puedo agregar uno
> nuevo indicando la fecha y el comentario. El sistema debe guardar
> automáticamente qué educador lo registró.

## 2. Alcance

### Obligatorio

- Listar las observaciones del estudiante seleccionado.
- Mostrar fecha, materia, educador y comentario.
- Registrar una observación nueva.
- Elegir una materia inscrita por el estudiante; el estudiante se toma
  automáticamente de la ficha abierta.
- Validar los datos antes de insertar.
- Refrescar la lista después de guardar.
- Mostrar un estado vacío cuando el estudiante no tenga observaciones.

### Opcional (solo si sobra tiempo)

- Eliminar una observación con confirmación.
- Filtrar por rango de fechas.
- Exportar a CSV.

No es necesario crear un CRUD de usuarios ni de estudiantes.

## 3. Archivos que debes crear

```
Presentacion/FrmObservaciones.cs
Presentacion/FrmNuevaObservacion.cs   (recomendado)
```

No modifiques `Conexion.cs`, `Styles.cs` ni los formularios que ya
funcionan. Para conectar el módulo, solo se agrega un `case` en
`FrmPrincipal.AbrirModulo` (ver punto 5).

## 4. Datos que ya existen

Tabla `observacion`:

| Columna | Tipo | Observación |
|---|---|---|
| `id_observacion` | INT AUTO_INCREMENT | PK |
| `fecha` | DATE | obligatoria |
| `comentario` | TEXT | obligatorio |
| `id_estudiante` | INT | FK a `estudiante` |
| `id_usuario` | INT | FK a `usuario` (educador) |
| `id_curso` | INT NULL | FK a la materia; NULL para observaciones anteriores |

La base existente requiere ejecutar una sola vez
`Documentacion/04_MIGRACION_OBSERVACIONES_MATERIA.sql`. El respaldo
`backup_sos_star.sql` ya incluye la columna opcional.

Tablas relacionadas:

- `estudiante(id_estudiante, codigo_estudiante, nombre, apellido, ...)`
- `usuario(id_usuario, nombre, apellido, correo, contrasena)`

Datos actuales: 15 observaciones. Luis Fernando (`SOS-00001`) tiene 2;
María Elena (`SOS-00002`) tiene 1.

## 5. Cómo se abre el módulo

`FrmPrincipal` ya tiene la tarjeta y el botón lateral **Observaciones**.
Actualmente muestran “módulo en construcción”. Debes agregar este caso
en `Presentacion/FrmPrincipal.cs`, dentro de `AbrirModulo`:

```csharp
case "Observaciones":
    new FrmObservaciones(_nombreEstudiante, _codigoEstudiante)
        .Show(this);
    break;
```

La firma del constructor debe ser exactamente:

```csharp
public FrmObservaciones(string nombreEstudiante, string codigoEstudiante)
```

Así el módulo recibe los mismos datos que Datos personales y Progreso.
No cambies la navegación a `ShowDialog()`: los módulos se abren con
`.Show(this)` para que el menú del estudiante siga disponible.

## 6. Pantalla sugerida

Usa el mismo lenguaje visual de `FrmDatosPersonales` y `FrmProgreso`.

- Tamaño: `1080 x 760`, mínimo `860 x 620`.
- `StartPosition = CenterScreen`, `Font = Styles.F("Segoe UI", 10F)`,
  `BackColor = Styles.Fondo`, `AutoScaleMode = Dpi`.
- Encabezado navy de 96 px:
  - Título “Observaciones” en blanco, 20 pt.
  - Subtítulo: `nombre · Código SOS-00001`, 9.5 pt, `Styles.TextoSuave`.
  - Botón de cerrar a la derecha (opcional).
- Contenido con `Padding = new Padding(28, 24, 28, 24)`.
- Fila de resumen de 3 tarjetas (alto 110):
  - **Total de observaciones**.
  - **Última observación** (fecha o “—”).
  - **Educador en sesión** (`Sesion.NombreDocente`).
- Tarjeta blanca con borde `Styles.Borde` que ocupa el resto.
- Dentro de la tarjeta:
  - Cabecera de 62 px: icono + “Historial de observaciones”.
  - `DataGridView` con columnas:
    - `Fecha` (14 %)
    - `Educador` (26 %)
    - `Comentario` (60 %)
  - El comentario puede ser largo: usa `AutoSizeRowsMode` o deja que
    se vea con puntos suspensivos y un tooltip; lo importante es que
    no se corte la fila.
- Pie de 64 px:
  - Texto “Las observaciones quedan asociadas al educador que las registra.”
  - Botón **Nueva observación** (azul) y **Cerrar** (contorno).

Para la tabla, copia el patrón de `FrmProgreso.CrearGrid()`:

```csharp
g.EnableHeadersVisualStyles = false;
g.ColumnHeadersDefaultCellStyle.BackColor = Styles.Navy;
g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
// y luego, por cada columna:
col.HeaderCell.Style.BackColor = Styles.Navy;
col.HeaderCell.Style.ForeColor = Color.White;
```

> **Regla de docking:** en WinForms, el último control agregado se
> acopla primero. Agrega siempre el panel `Fill` **antes** que los
> paneles `Top`/`Bottom`; si no, la cabecera tapa la tabla. Nos pasó en
> el módulo Progreso y se corrigió así.

## 7. Formulario “Nueva observación”

Puede ser un formulario aparte (`FrmNuevaObservacion`) o un panel dentro
de la misma ventana. Se recomienda formulario aparte para no complicar
el formulario principal.

- Tamaño `560 x 480`, mínimo `480 x 420`, `CenterParent`.
- Encabezado navy de 90 px: “Nueva observación” + nombre del estudiante.
- Contenido blanco con:
  - `DateTimePicker` para la fecha (formato corto).
  - `TextBox` multilínea para el comentario:
    `Multiline = true`, `ScrollBars = Vertical`, `MaxLength = 2000`.
  - Contador de caracteres opcional.
  - Botones **Guardar** (azul) y **Cancelar** (contorno).
- `AcceptButton` = Guardar; `CancelButton` = Cancelar.

Al guardar:

1. Validar fecha y comentario.
2. Llamar a `RepositorioObservaciones.Insertar(...)`.
3. Si `resultado.Ok`, cerrar con `DialogResult.OK`.
4. Si no, mostrar `resultado.Mensaje` y no cerrar.

El formulario padre recarga la lista al recibir `DialogResult.OK`:

```csharp
using (var dlg = new FrmNuevaObservacion(_idEstudiante,
                                        _nombreEstudiante))
{
    if (dlg.ShowDialog(this) == DialogResult.OK)
        CargarObservaciones();
}
```

## 8. Contrato con la lógica interna

No escribas SQL dentro del formulario si el compañero de lógica ya
entregó los repositorios. Usa estos métodos:

```csharp
using SeguimientoEducativo.Datos;

List<ObservacionItem> lista =
    RepositorioObservaciones.Listar(_idEstudiante);

ResultadoOperacion r = RepositorioObservaciones.Insertar(
    _idEstudiante,
    Sesion.IdDocente,
    fecha,
    comentario);

if (!r.Ok)
    MessageBox.Show(r.Mensaje, Text, MessageBoxButtons.OK,
        MessageBoxIcon.Warning);
```

Si el repositorio todavía no existe, puedes usar SQL directo **solo
como borrador**, pero avisa para no duplicar el trabajo. El contrato
completo está en `03_GUIA_LOGICA_INTERNA.md`.

### Cómo obtener el ID del estudiante

El formulario recibe el **código**, no el ID numérico. Resuélvelo al
cargar:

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

Si el repositorio aún no está listo, la consulta equivalente es:

```sql
SELECT id_estudiante
FROM estudiante
WHERE codigo_estudiante = @codigo
LIMIT 1;
```

### Educador que registra

`Sesion.IdDocente` se llena en `FrmLoginDocente` al iniciar sesión.
Si `Sesion.HayDocente` es `false`, no permitas guardar y muestra:

> “No hay un educador en sesión. Vuelve a iniciar sesión.”

No uses un ID fijo como `1` en el código final: la tabla `observacion`
tiene una clave foránea a `usuario`.

## 9. SQL de referencia

### Listar

```sql
SELECT o.id_observacion,
       o.fecha,
       o.comentario,
       o.id_usuario,
       CONCAT(u.nombre, ' ', u.apellido) AS educador
FROM observacion o
INNER JOIN usuario u ON u.id_usuario = o.id_usuario
WHERE o.id_estudiante = @idEstudiante
ORDER BY o.fecha DESC, o.id_observacion DESC;
```

### Insertar

```sql
INSERT INTO observacion
    (fecha, comentario, id_estudiante, id_usuario)
VALUES
    (@fecha, @comentario, @idEstudiante, @idUsuario);

SELECT LAST_INSERT_ID();
```

### Eliminar (opcional)

```sql
DELETE FROM observacion
WHERE id_observacion = @idObservacion;
```

Recuerda usar `MySqlCommand` con `Parameters.AddWithValue` y `using`
para conexión, comando y lector. No concatenes el comentario.

## 10. Validaciones

- Comentario obligatorio, sin espacios al inicio/final.
- Mínimo 5 caracteres y máximo 2000 (o el límite que acuerden).
- Fecha obligatoria; no permitir fechas futuras.
- El estudiante debe existir.
- El educador debe existir en sesión.
- Si la base falla, mostrar un mensaje claro y no cerrar el formulario.

Mensajes sugeridos:

- “Escribe un comentario antes de guardar.”
- “El comentario debe tener al menos 5 caracteres.”
- “La fecha no puede ser futura.”
- “No se pudo guardar la observación. Inténtalo nuevamente.”

## 11. Criterios de aceptación

- [ ] El módulo abre desde la tarjeta y desde el botón lateral.
- [ ] Muestra las 2 observaciones de Luis (`SOS-00001`) con tildes
      correctas: “Avanzó”, “lectura”, “recomienda”.
- [ ] Muestra la observación de María (`SOS-00002`).
- [ ] Un estudiante sin observaciones muestra un mensaje de estado vacío,
      no una tabla vacía sin explicación.
- [ ] “Nueva observación” guarda en MySQL y la fila aparece arriba.
- [ ] La observación queda con `id_usuario` del docente en sesión.
- [ ] Cancelar no inserta nada.
- [ ] Un comentario vacío o una fecha futura no se guardan.
- [ ] Al cerrar el módulo se vuelve a `FrmPrincipal` sin cerrar la app.
- [ ] `dotnet build SeguimientoEducativo.csproj -v minimal` termina con
      0 errores y 0 advertencias.
- [ ] No aparece `??` en ningún texto.

## 12. Errores comunes

| Síntoma | Causa probable | Solución |
|---|---|---|
| `Cannot add or update a child row` | `id_usuario` o `id_estudiante` inexistente | Validar `Sesion.IdDocente` y el código del estudiante |
| `??` en nombres | archivo guardado en ANSI | Guardar el `.cs` en UTF-8 |
| La cabecera tapa la tabla | orden de docking | agregar el `Fill` antes de `Top`/`Bottom` |
| El botón no hace nada | falta el `Click` o el `case` | revisar el evento y `AbrirModulo` |
| Se abre como diálogo y bloquea el menú | `ShowDialog()` | usar `.Show(this)` |
| El grid muestra encabezados azules del sistema | falta `EnableHeadersVisualStyles = false` | copiar el patrón de `FrmProgreso` |

## 13. Checklist de entrega

- [ ] `FrmObservaciones.cs` compila.
- [ ] `FrmNuevaObservacion.cs` compila (si lo hiciste).
- [ ] El `case "Observaciones"` está en `FrmPrincipal`.
- [ ] Probaste con Luis, María y un estudiante sin observaciones.
- [ ] Insertaste y verificaste la fila con MySQL.
- [ ] Revisaste tildes y signos de interrogación.
- [ ] Avisaste qué archivos tocaste para evitar conflictos.
