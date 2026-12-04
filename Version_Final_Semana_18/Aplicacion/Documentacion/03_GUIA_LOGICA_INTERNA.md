# Guía — Lógica interna en C#

**Responsable:** amigo/a C
**Objetivo:** centralizar el acceso a MySQL, las validaciones y los
modelos que van a usar los módulos de **Cursos** y **Observaciones**.
No te encargas de diseñar pantallas; tu código debe poder probarse sin
abrir un formulario.

---

## 1. Regla de oro

Los formularios **no deben escribir SQL**. Los formularios piden datos,
muestran resultados y avisan errores. Tú te encargas de:

- Abrir y cerrar conexiones correctamente.
- Hacer consultas parametrizadas.
- Convertir filas de MySQL a objetos C#.
- Validar reglas de negocio.
- Devolver un resultado claro (`Ok` / `Mensaje`) en vez de lanzar
  excepciones sin control.

Todo el código nuevo de datos va en la carpeta `Datos/`, con el
namespace:

```csharp
namespace SeguimientoEducativo.Datos
{
    ...
}
```

La conexión se toma siempre de:

```csharp
using SeguimientoEducativo;   // para Conexion y Sesion
using var conn = Conexion.Abrir();
conn.Open();
```

No crees otra cadena de conexión ni cambies `Conexion.cs`.

## 2. Estructura de archivos

```
SeguimientoEducativo/
├── Conexion.cs                 (ya existe; no tocar)
├── Sesion.cs                   (ya existe; la llenó el login)
├── Datos/
│   ├── Modelos.cs
│   ├── ResultadoOperacion.cs
│   ├── Validador.cs
│   ├── RepositorioEstudiantes.cs
│   ├── RepositorioCursos.cs
│   └── RepositorioObservaciones.cs
└── Presentacion/
    ├── FrmPrincipal.cs         (solo se le agregan los case)
    ├── FrmCursos.cs            (lo hace el compañero B)
    └── FrmObservaciones.cs     (lo hace el compañero A)
```

El proyecto es SDK-style: los `.cs` nuevos se incluyen solos, no hace
falta editar el `.csproj`.

## 3. Modelos (`Datos/Modelos.cs`)

Crea clases simples, sin lógica de UI:

```csharp
using System;

namespace SeguimientoEducativo.Datos
{
    public sealed class EstudianteResumen
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public string NombreCompleto =>
            (Nombre + " " + Apellido).Trim();
    }

    public sealed class CursoResumen
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime? Fecha { get; set; }
        public string Descripcion { get; set; }
        public int Actividades { get; set; }
        public int Evaluaciones { get; set; }
    }

    public sealed class ActividadItem
    {
        public int Id { get; set; }
        public int IdCurso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }

    public sealed class ObservacionItem
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Comentario { get; set; }
        public int IdUsuario { get; set; }
        public string Educador { get; set; }
    }
}
```

Puedes agregar `EvaluacionItem` si luego se necesita para Reportes,
pero el módulo Progreso ya consulta sus datos directamente.

## 4. Resultado de una operación (`Datos/ResultadoOperacion.cs`)

Sirve para que la UI sepa si salió bien y qué mensaje mostrar:

```csharp
namespace SeguimientoEducativo.Datos
{
    public sealed class ResultadoOperacion
    {
        public bool Ok { get; private set; }
        public string Mensaje { get; private set; }
        public int Id { get; private set; }

        private ResultadoOperacion(bool ok, string mensaje, int id)
        {
            Ok = ok;
            Mensaje = mensaje ?? "";
            Id = id;
        }

        public static ResultadoOperacion Bien(string mensaje = "", int id = 0)
            => new ResultadoOperacion(true, mensaje, id);

        public static ResultadoOperacion Error(string mensaje)
            => new ResultadoOperacion(false, mensaje, 0);
    }
}
```

Regla: el repositorio **no** llama a `MessageBox`. Solo devuelve
`ResultadoOperacion.Error("...")`.

## 5. Sesión (`Sesion.cs`, ya existe)

```csharp
namespace SeguimientoEducativo
{
    public static class Sesion
    {
        public static int IdDocente { get; set; }
        public static string NombreDocente { get; set; }
        public static bool HayDocente => IdDocente > 0;
    }
}
```

Ya se llena en `FrmLoginDocente` después de validar el usuario. Para
las observaciones:

```csharp
if (!Sesion.HayDocente)
    return ResultadoOperacion.Error(
        "No hay un educador en sesión. Vuelve a iniciar sesión.");

int idUsuario = Sesion.IdDocente;
```

No uses un ID fijo (`1`) en el código final. La tabla `observacion`
tiene FK a `usuario`.

## 6. Repositorio de estudiantes

```csharp
using System;
using MySqlConnector;
using SeguimientoEducativo;

namespace SeguimientoEducativo.Datos
{
    public static class RepositorioEstudiantes
    {
        public static EstudianteResumen ObtenerPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return null;

            using var conn = Conexion.Abrir();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT id_estudiante, codigo_estudiante, nombre, " +
                "apellido, numero_contacto, direccion " +
                "FROM estudiante WHERE codigo_estudiante = @codigo " +
                "LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@codigo", codigo.Trim());

            using var dr = cmd.ExecuteReader();
            if (!dr.Read()) return null;

            return new EstudianteResumen
            {
                Id = Convert.ToInt32(dr["id_estudiante"]),
                Codigo = dr["codigo_estudiante"].ToString(),
                Nombre = dr["nombre"].ToString(),
                Apellido = dr["apellido"].ToString(),
                Telefono = dr.IsDBNull(dr.GetOrdinal("numero_contacto"))
                    ? "" : dr["numero_contacto"].ToString(),
                Direccion = dr.IsDBNull(dr.GetOrdinal("direccion"))
                    ? "" : dr["direccion"].ToString()
            };
        }
    }
}
```

Los formularios usan este método para convertir el código
(`SOS-00001`) en el `id_estudiante` numérico.

## 7. Repositorio de cursos

Contrato que deben usar el compañero B y sus formularios:

```csharp
public static class RepositorioCursos
{
    public static List<CursoResumen> ListarDelEstudiante(int idEstudiante);
    public static List<CursoResumen> ListarDisponibles(int idEstudiante);
    public static List<ActividadItem> ListarActividades(int idCurso);
    public static ResultadoOperacion Inscribir(int idEstudiante, int idCurso);
}
```

### Listar cursos inscritos

```sql
SELECT c.id_curso, c.nombre, c.fecha, c.descripcion,
       (SELECT COUNT(*) FROM actividad a
         WHERE a.id_curso = c.id_curso) AS actividades,
       (SELECT COUNT(*) FROM evaluacion e
         WHERE e.id_curso = c.id_curso
           AND e.id_estudiante = @idEstudiante) AS evaluaciones
FROM inscripciones i
INNER JOIN curso c ON c.id_curso = i.id_curso
WHERE i.id_estudiante = @idEstudiante
ORDER BY c.fecha DESC, c.nombre;
```

### Listar cursos disponibles

```sql
SELECT c.id_curso, c.nombre, c.fecha, c.descripcion,
       (SELECT COUNT(*) FROM actividad a
         WHERE a.id_curso = c.id_curso) AS actividades
FROM curso c
WHERE NOT EXISTS (
    SELECT 1 FROM inscripciones i
    WHERE i.id_curso = c.id_curso
      AND i.id_estudiante = @idEstudiante
)
ORDER BY c.nombre;
```

### Listar actividades

```sql
SELECT id_actividad, id_curso, nombre, descripcion, fecha
FROM actividad
WHERE id_curso = @idCurso
ORDER BY fecha DESC, id_actividad DESC;
```

### Inscribir

```csharp
public static ResultadoOperacion Inscribir(int idEstudiante, int idCurso)
{
    if (idEstudiante <= 0 || idCurso <= 0)
        return ResultadoOperacion.Error("Datos de inscripción inválidos.");

    try
    {
        using var conn = Conexion.Abrir();
        conn.Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO inscripciones " +
            "(fecha_inscripcion, id_estudiante, id_curso) " +
            "VALUES (@fecha, @estudiante, @curso)", conn);
        cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
        cmd.Parameters.AddWithValue("@estudiante", idEstudiante);
        cmd.Parameters.AddWithValue("@curso", idCurso);
        cmd.ExecuteNonQuery();

        return ResultadoOperacion.Bien("Inscripción registrada.");
    }
    catch (MySqlException ex) when (ex.Number == 1062)
    {
        return ResultadoOperacion.Error(
            "El estudiante ya está inscrito en este curso.");
    }
    catch (MySqlException ex) when (ex.Number == 1452)
    {
        return ResultadoOperacion.Error(
            "El estudiante o el curso ya no existe.");
    }
    catch (Exception ex)
    {
        return ResultadoOperacion.Error(
            "No se pudo inscribir: " + ex.Message);
    }
}
```

Códigos MySQL útiles:

- `1062`: entrada duplicada (inscripción repetida).
- `1451`: no se puede borrar porque tiene referencias.
- `1452`: no se puede insertar porque la FK no existe.

## 8. Repositorio de observaciones

Contrato que debe usar el compañero A:

```csharp
public static class RepositorioObservaciones
{
    public static List<ObservacionItem> Listar(int idEstudiante);
    public static ResultadoOperacion Insertar(
        int idEstudiante, int idUsuario, DateTime fecha, string comentario);
    public static ResultadoOperacion Eliminar(int idObservacion);
}
```

### Listar

```sql
SELECT o.id_observacion, o.fecha, o.comentario, o.id_usuario,
       CONCAT(u.nombre, ' ', u.apellido) AS educador
FROM observacion o
INNER JOIN usuario u ON u.id_usuario = o.id_usuario
WHERE o.id_estudiante = @idEstudiante
ORDER BY o.fecha DESC, o.id_observacion DESC;
```

### Insertar

```csharp
public static ResultadoOperacion Insertar(
    int idEstudiante, int idUsuario, DateTime fecha, string comentario)
{
    if (idEstudiante <= 0)
        return ResultadoOperacion.Error("Estudiante inválido.");
    if (idUsuario <= 0)
        return ResultadoOperacion.Error(
            "No hay un educador en sesión. Vuelve a iniciar sesión.");
    if (fecha.Date > DateTime.Today)
        return ResultadoOperacion.Error("La fecha no puede ser futura.");

    string texto = (comentario ?? "").Trim();
    if (texto.Length < 5)
        return ResultadoOperacion.Error(
            "El comentario debe tener al menos 5 caracteres.");
    if (texto.Length > 2000)
        return ResultadoOperacion.Error(
            "El comentario no puede superar los 2000 caracteres.");

    try
    {
        using var conn = Conexion.Abrir();
        conn.Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO observacion " +
            "(fecha, comentario, id_estudiante, id_usuario) " +
            "VALUES (@fecha, @comentario, @estudiante, @usuario)", conn);
        cmd.Parameters.AddWithValue("@fecha", fecha.Date);
        cmd.Parameters.AddWithValue("@comentario", texto);
        cmd.Parameters.AddWithValue("@estudiante", idEstudiante);
        cmd.Parameters.AddWithValue("@usuario", idUsuario);
        cmd.ExecuteNonQuery();

        int id = (int)cmd.LastInsertedId;
        return ResultadoOperacion.Bien("Observación guardada.", id);
    }
    catch (MySqlException ex) when (ex.Number == 1452)
    {
        return ResultadoOperacion.Error(
            "El estudiante o el educador ya no existe.");
    }
    catch (Exception ex)
    {
        return ResultadoOperacion.Error(
            "No se pudo guardar la observación: " + ex.Message);
    }
}
```

### Eliminar (opcional)

```csharp
public static ResultadoOperacion Eliminar(int idObservacion)
{
    if (idObservacion <= 0)
        return ResultadoOperacion.Error("Observación inválida.");

    try
    {
        using var conn = Conexion.Abrir();
        conn.Open();
        using var cmd = new MySqlCommand(
            "DELETE FROM observacion WHERE id_observacion = @id", conn);
        cmd.Parameters.AddWithValue("@id", idObservacion);
        int filas = cmd.ExecuteNonQuery();

        return filas == 0
            ? ResultadoOperacion.Error("La observación ya no existe.")
            : ResultadoOperacion.Bien("Observación eliminada.");
    }
    catch (Exception ex)
    {
        return ResultadoOperacion.Error(
            "No se pudo eliminar: " + ex.Message);
    }
}
```

## 9. Validador (`Datos/Validador.cs`)

Centraliza las reglas para no repetirlas en los formularios:

```csharp
namespace SeguimientoEducativo.Datos
{
    public static class Validador
    {
        public static bool Comentario(string texto, out string error)
        {
            error = null;
            string limpio = (texto ?? "").Trim();
            if (limpio.Length == 0)
            {
                error = "Escribe un comentario.";
                return false;
            }
            if (limpio.Length < 5)
            {
                error = "El comentario debe tener al menos 5 caracteres.";
                return false;
            }
            if (limpio.Length > 2000)
            {
                error = "El comentario no puede superar los 2000 caracteres.";
                return false;
            }
            return true;
        }

        public static bool FechaNoFutura(DateTime fecha, out string error)
        {
            error = null;
            if (fecha.Date > System.DateTime.Today)
            {
                error = "La fecha no puede ser futura.";
                return false;
            }
            return true;
        }
    }
}
```

Los repositorios pueden usar el validador o repetir la validación
básica; lo importante es que la regla esté en un solo lugar.

## 10. Patrones de implementación

### Conexión y comandos

```csharp
using var conn = Conexion.Abrir();
conn.Open();
using var cmd = new MySqlCommand("SELECT ...", conn);
cmd.Parameters.AddWithValue("@id", id);
using var dr = cmd.ExecuteReader();
while (dr.Read())
{
    // ...
}
```

- `using var` cierra y libera solo.
- No dejes conexiones abiertas.
- No uses `SELECT *`; pide solo las columnas necesarias.
- No concatenes parámetros:

```csharp
// MAL
"WHERE nombre = '" + nombre + "'"

// BIEN
"WHERE nombre = @nombre"
cmd.Parameters.AddWithValue("@nombre", nombre);
```

### Conversiones seguras

```csharp
int id = Convert.ToInt32(dr["id_curso"]);
DateTime fecha = Convert.ToDateTime(dr["fecha"]);
decimal nota = Convert.ToDecimal(dr["puntaje"]);

string texto = dr.IsDBNull(dr.GetOrdinal("descripcion"))
    ? ""
    : dr["descripcion"].ToString();
```

### Fechas

- Para columnas `DATE`, pasa `fecha.Date`.
- Para “hoy”, usa `DateTime.Today`.
- No formatees fechas a string para la base; usa `DateTime`.
- En la UI, muestra `dd/MM/yyyy`.

### Transacciones

Solo son necesarias si una operación hace **dos o más cambios** que
deben ser todo-o-nada. Ejemplo: crear un curso y sus actividades. Para
una inscripción o una observación alcanza con un `INSERT`.

```csharp
using var tx = conn.BeginTransaction();
try
{
    using var cmd1 = new MySqlCommand("...", conn, tx);
    // ...
    using var cmd2 = new MySqlCommand("...", conn, tx);
    // ...
    tx.Commit();
}
catch
{
    tx.Rollback();
    throw;
}
```

### Errores

- Captura `MySqlException` para traducir errores de negocio.
- Captura `Exception` para no romper la app.
- Devuelve mensajes en español, claros, sin datos sensibles.
- No muestres la contraseña ni la cadena de conexión.

## 11. Integración con los formularios

### `FrmPrincipal`

Cuando los dos formularios existan, agrega los casos:

```csharp
case "Cursos":
    new FrmCursos(_nombreEstudiante, _codigoEstudiante).Show(this);
    break;
case "Observaciones":
    new FrmObservaciones(_nombreEstudiante, _codigoEstudiante)
        .Show(this);
    break;
```

Los botones laterales y las tarjetas ya llaman a `AbrirModulo`, no hay
que tocarlos.

### Formularios

Patrón de carga:

```csharp
void Cargar()
{
    var est = RepositorioEstudiantes.ObtenerPorCodigo(_codigoEstudiante);
    if (est == null)
    {
        MessageBox.Show("No se encontró el estudiante.", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Close();
        return;
    }

    _idEstudiante = est.Id;
    var datos = RepositorioCursos.ListarDelEstudiante(_idEstudiante);
    // llenar la grilla o el combo
}
```

Patrón de guardado:

```csharp
var r = RepositorioObservaciones.Insertar(
    _idEstudiante, Sesion.IdDocente, fecha, comentario);

if (!r.Ok)
{
    MessageBox.Show(r.Mensaje, Text, MessageBoxButtons.OK,
        MessageBoxIcon.Warning);
    return;
}

DialogResult = DialogResult.OK;
Close();
```

Los `MessageBox` van en el formulario, no en `Datos/`.

### Pruebas sin login

El proyecto de pruebas `TestForms` está fuera de la carpeta de entrega.
Si lo usas para probar Observaciones, puedes hacer:

```csharp
Sesion.IdDocente = 1;
Sesion.NombreDocente = "Oscar Bustamante Zurita";
```

Solo en el arnés de pruebas, nunca en el código final.

## 12. Plan de pruebas

### Pruebas de datos

1. `ObtenerPorCodigo("SOS-00001")` devuelve a Luis.
2. `ObtenerPorCodigo("NO-EXISTE")` devuelve `null`.
3. `ListarDelEstudiante(1)` devuelve 2 cursos.
4. `ListarActividades(1)` devuelve 4 actividades.
5. `ListarDisponibles(1)` no incluye los cursos 1 ni 5.
6. `Inscribir(1, 2)` devuelve `Ok`.
7. `Inscribir(1, 2)` otra vez devuelve error de duplicado.
8. `Listar(1)` devuelve 2 observaciones.
9. `Insertar(1, 1, DateTime.Today, "Prueba")` devuelve `Ok` y un ID.
10. `Insertar(1, 0, ...)` devuelve error de sesión.
11. `Insertar(1, 1, DateTime.Today.AddDays(1), ...)` devuelve error
    de fecha futura.

### Pruebas de SQL

```sql
-- Cursos de Luis
SELECT c.nombre
FROM inscripciones i
JOIN curso c ON c.id_curso = i.id_curso
WHERE i.id_estudiante = 1;

-- Observaciones de Luis
SELECT o.fecha, u.nombre, o.comentario
FROM observacion o
JOIN usuario u ON u.id_usuario = o.id_usuario
WHERE o.id_estudiante = 1
ORDER BY o.fecha DESC;

-- Verificar que no se duplicó
SELECT id_estudiante, id_curso, COUNT(*)
FROM inscripciones
GROUP BY id_estudiante, id_curso
HAVING COUNT(*) > 1;
```

### Pruebas de interfaz

- Abrir Cursos y Observaciones desde el menú.
- Ver tildes: “nivelación”, “música”, “panadería”, “Céspedes”.
- Ver estados vacíos.
- Guardar y volver a abrir para confirmar persistencia.
- Cerrar el módulo y verificar que `FrmPrincipal` sigue abierto.
- Compilar con 0 errores y 0 advertencias.

## 13. Coordinación con los compañeros

### Contratos congelados

Estas firmas no deben cambiar sin avisar a los dos compañeros:

```csharp
RepositorioEstudiantes.ObtenerPorCodigo(string codigo)

RepositorioCursos.ListarDelEstudiante(int idEstudiante)
RepositorioCursos.ListarDisponibles(int idEstudiante)
RepositorioCursos.ListarActividades(int idCurso)
RepositorioCursos.Inscribir(int idEstudiante, int idCurso)

RepositorioObservaciones.Listar(int idEstudiante)
RepositorioObservaciones.Insertar(int idEstudiante, int idUsuario,
                                  DateTime fecha, string comentario)
RepositorioObservaciones.Eliminar(int idObservacion)
```

Si necesitas cambiar un nombre o un parámetro, avisa antes y actualiza
las dos guías.

### Archivos que cada uno toca

| Persona | Archivos |
|---|---|
| Lógica | `Datos/*.cs`, `Sesion.cs` (revisar, no duplicar) |
| Observaciones | `Presentacion/FrmObservaciones.cs`, `FrmNuevaObservacion.cs` |
| Cursos | `Presentacion/FrmCursos.cs`, `FrmInscribirCurso.cs`, `FrmCursoDetalle.cs` |
| Todos | `FrmPrincipal.cs` solo para su `case`; avisar antes |

### Si no usan Git

El proyecto no está en un repositorio Git. Para trabajar en paralelo:

1. Hagan una copia de respaldo de la carpeta antes de empezar.
2. Cada uno trabaja en su archivo.
3. Al final, copien los archivos nuevos a la carpeta principal.
4. Compilen y prueben todo junto.
5. Si algo falla, revisen primero el último archivo agregado.

Si el profesor lo permite, inicialicen Git:

```bash
git init
git add .
git commit -m "Version inicial"
```

Y cada uno trabaja en una rama.

## 14. Checklist de entrega

- [ ] `Datos/Modelos.cs` creado.
- [ ] `Datos/ResultadoOperacion.cs` creado.
- [ ] `Datos/Validador.cs` creado.
- [ ] `Datos/RepositorioEstudiantes.cs` creado.
- [ ] `Datos/RepositorioCursos.cs` creado.
- [ ] `Datos/RepositorioObservaciones.cs` creado.
- [ ] No hay `MessageBox` dentro de `Datos/`.
- [ ] No hay SQL concatenado con datos del usuario.
- [ ] Se manejan duplicados y claves foráneas.
- [ ] Se usa `Sesion.IdDocente` para las observaciones.
- [ ] Los métodos devuelven `ResultadoOperacion` cuando corresponde.
- [ ] `dotnet build SeguimientoEducativo.csproj -v minimal` compila.
- [ ] Probaste los casos felices y los casos de error.
- [ ] Avisaste a los compañeros cualquier cambio de contrato.
