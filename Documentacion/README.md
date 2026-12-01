# Seguimiento Educativo — SOS-ciety

Aplicación WinForms (`net11.0-windows`) conectada a MySQL/Laragon, base
`sos_star`. El proyecto está en:

```
C:\Users\akums\Documents\SeguimientoEducativo
```

## Flujo actual

1. **Selección de rol** (`FrmSeleccionRol`): Docente o Administrador.
2. **Inicio de sesión** (`FrmLoginDocente`): se entra con **ID o correo**
   y contraseña. El sistema valida que la cuenta tenga el rol elegido.
3. **Lista de estudiantes** (`FrmListaEstudiantes`): se abre directamente
   después del login, sin pasar por un menú intermedio.
   - Búsqueda por nombre, apellido o código.
   - Botón **Añadir estudiante**.
   - Botón **Pasar lista** (Asistencia).
   - Doble clic o **Ver información** para abrir la ficha del estudiante.
   - **Cerrar sesión** vuelve a la selección de rol.

El **administrador hereda todo lo del docente** y además ve en el costado:

- **Docentes**: listado con ID, nombre, correo y materia asignada.
  Permite añadir docentes y asignarles una materia.
- **Materias**: listado con ID, materia, fecha, docente y número de alumnos.
  Permite crear materias, asignarles un docente e inscribir alumnos.
  Las materias creadas aparecen de inmediato y pueden asignarse a los
  estudiantes.

El **docente** no ve las secciones Docentes ni Materias.

## Credenciales de prueba

- **Administrador**: Oscar Bustamante Zurita
  - ID: `4`
  - Correo: `oscar.bustamante@estrellasenlacalle.org`
  - Contraseña: `S0s#Estrella!26`
  - Rol en la base: `admin`
- **Docente**: Lucía Fernanda Paredes Rojas
  - ID: `1`
  - Correo: `lucia.paredes.demo@estrellasenlacalle.org`
  - Contraseña: `Luci4#Aula!2026`
  - Rol en la base: `docente`
- **Docente**: Diego Marcelo Rojas Alarcón
  - ID: `2`
  - Correo: `diego.rojas.demo@estrellasenlacalle.org`
  - Contraseña: `D1ego!Taller#26`
  - Rol en la base: `docente`
- **Docente**: Valeria Natalia Flores Quispe
  - ID: `3`
  - Correo: `valeria.flores.demo@estrellasenlacalle.org`
  - Contraseña: `V4leria*Curso!26`
  - Rol en la base: `docente`
- **Docente**: Jenny Borda
  - ID: `5`
  - Correo: `jennyborda@gmail.com`
  - Contraseña: `Jenn7!Apoyo#26`
  - Rol en la base: `docente`

Las contraseñas requieren una mayúscula, un número, un símbolo y 7 caracteres como mínimo. Las cuentas nuevas guardan hashes PBKDF2-SHA256; las contraseñas antiguas se convierten al iniciar sesión correctamente.

Si restauras una copia SQL anterior, ejecuta `Documentacion/10_ACTUALIZAR_CONTRASENAS_DEMO.sql` después de la restauración para aplicar estas claves a las cuentas que existan. Los archivos de respaldo históricos conservan los valores originales.

## Cómo ejecutar

1. Abre **Laragon** y pulsa **Start All** (MySQL debe escuchar en
   `127.0.0.1:3306`), **o** haz doble clic en `Iniciar.bat`, que inicia
   MySQL si hace falta y luego abre la aplicación.
2. Si compilas desde consola:

   ```
   dotnet build SeguimientoEducativo.csproj -v minimal
   ```

   Cierra la aplicación antes de compilar: Windows bloquea el `.exe`.
3. Ejecuta:

   ```
   bin\Debug\net11.0-windows\SeguimientoEducativo.exe
   ```

## Solución de problemas

### “No se pudo conectar con MySQL”

MySQL no está iniciado. Abre Laragon y pulsa **Start All**, o usa
`Iniciar.bat`. La cadena de conexión está en `Conexion.cs`
(`127.0.0.1:3306`, usuario `root`, sin contraseña, base `sos_star`).

### Windows bloquea `SeguimientoEducativo.dll`

No es un virus. Es **Smart App Control** de Windows 11 bloqueando un
binario local sin firma digital. El evento de Code Integrity lo confirma:

```
Smart App Control Block Details
SeguimientoEducativo.exe intentó cargar SeguimientoEducativo.dll
```

Opciones:

1. **Desactivar Smart App Control**:
   Seguridad de Windows → Control de aplicaciones y navegador →
   Smart App Control → **Desactivar**.
   Advertencia: una vez desactivado, no se puede volver a activar sin
   reinstalar Windows.
2. **Firmar la aplicación** con un certificado de firma de código
   reconocido (no práctico para un proyecto escolar).
3. Mantener Smart App Control activo y usar la aplicación en un equipo
   donde esté desactivado.

Las exclusiones de Windows Defender no evitan el bloqueo de Smart App
Control porque son mecanismos distintos. No es necesario desactivar la
protección en tiempo real de Defender para este proyecto; si se
desactiva, conviene volver a activarla y resolver el bloqueo con la
opción 1 o 2.

## Lo que ya está terminado

- Selección de rol Docente/Administrador.
- Login por ID o correo + contraseña, con validación de rol.
- Lista de estudiantes con búsqueda, añadir estudiante y asistencia.
- Módulo **Docentes** (solo admin): listado, alta y asignación de materia.
- Módulo **Materias** (solo admin): alta, asignación de docente e
  inscripción de alumnos.
- Login del estudiante por **nombre completo + código**.
- Menú principal del estudiante (`FrmPrincipal`).
- Módulo **Datos personales** (datos reales de `estudiante` + cursos).
- Módulo **Asistencia** (registro diario del docente y consulta individual
  por materia desde la ficha del estudiante).
- Módulo **Cursos** (cursos inscritos, actividades por semana, inscripción
  a cursos disponibles y registro de actividades).
- Módulo **Observaciones** (historial y nuevas observaciones asociadas a
  una materia y al educador en sesión).
- Módulo **Progreso** (evaluaciones y promedio).
- Módulo **Reportes** (asistencia, evaluaciones y vista previa de impresión).
- `Sesion.cs` con el docente que inició sesión y su rol.
- Estilos compartidos en `Presentacion/Styles.cs`.
- Base con acentos correctos (María, José, López, etc.).

## Estructura de datos relevante

- `usuario`: `id_usuario`, `nombre`, `apellido`, `correo`, `contrasena`,
  `rol` (`admin` o `docente`).
- `curso`: `id_curso`, `nombre`, `fecha`, `descripcion`, `id_docente`
  (FK a `usuario`; un docente por materia).
- `estudiante`: `id_estudiante`, `codigo_estudiante`, `nombre`,
  `apellido`, `numero_contacto`, `direccion`.
- `inscripciones`: `id_inscripcion`, `fecha_inscripcion`, `id_estudiante`,
  `id_curso`; tiene `UNIQUE(id_estudiante, id_curso)`, por lo que un
  alumno no puede inscribirse dos veces en la misma materia.

## Piezas de datos pendientes de centralizar

Los formularios de Cursos y Observaciones ya están conectados al menú.
El módulo Cursos usa `Datos/RepositorioCursos.cs`; todavía se pueden
centralizar las consultas de estudiante y observaciones en repositorios
dedicados si se continúa el refactor de la capa de datos.

`Sesion.cs` se llena al iniciar sesión y se usa para asociar nuevas
observaciones con el educador actual.

## Reglas para todos

1. **No cambien la cadena de conexión**: usen siempre `Conexion.Abrir()`.
2. **Consultas parametrizadas**: nunca concatenen texto del usuario en SQL.
3. **No muestren `MessageBox` desde las clases de datos**: devuelvan un
   resultado y que el formulario decida qué mensaje mostrar.
4. **No editen archivos de otro compañero** sin avisar. Si dos personas
   tocan `FrmPrincipal.cs`, háganlo en momentos distintos.
5. **Compilen antes de entregar**:
   `dotnet build SeguimientoEducativo.csproj -v minimal`
   Cierren la aplicación antes de compilar.
6. **Cuiden la codificación**: guarden los `.cs` en UTF-8. Si ven `??` en
   nombres o tildes, algo se guardó mal; avisen antes de continuar.
7. **Estilo visual**: usen `Styles.Navy`, `Styles.Fondo`, `Styles.Azul`,
   `Styles.Borde`, `Styles.Boton(...)`, `Styles.EtiquetaFuerte(...)`.
8. **Navegación**: desde `FrmPrincipal` los módulos se abren con
   `.Show(this)`, no con `ShowDialog()`.

## Guías detalladas

- [Guía del módulo Observaciones](01_GUIA_OBSERVACIONES.md)
- [Guía del módulo Cursos](02_GUIA_CURSOS.md)
- [Guía de la lógica interna en C#](03_GUIA_LOGICA_INTERNA.md)

## Datos de prueba útiles

- Hay 12 cursos, 22 estudiantes, 10 docentes y 1 administrador.
  Los números pueden cambiar al usar la aplicación.
- Estudiante: **Luis Fernando Quispe Mamani**, código `SOS-00001`.
  Tiene 2 cursos y 2 observaciones.
- Estudiante: **María Elena Choquehuanca Flores**, código `SOS-00002`.
  Tiene 2 cursos y 1 observación.
- Estudiante: **Nayra Alejandra Ticona Vargas**, código `SOS-00004`.
  No tiene evaluaciones (sirve para probar el estado vacío de Progreso).
