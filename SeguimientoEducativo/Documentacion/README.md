# Reparto de trabajo — Seguimiento Educativo

Aplicación WinForms (`net11.0-windows`) conectada a MySQL/Laragon, base
`sos_star`. El proyecto está en:

```
C:\Users\akums\Documents\SeguimientoEducativo
```

## Lo que ya está terminado

- Login del docente (ID, nombre y contraseña) contra la tabla `usuario`.
- Menú del docente con **Lista** e **Info de estudiante**.
- Lista de estudiantes en ventana independiente, con búsqueda y doble clic.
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
- `Sesion.cs` con el docente que inició sesión.
- Estilos compartidos en `Presentacion/Styles.cs`.
- Base reimportada con acentos correctos (María, José, López, etc.).

## Piezas de datos pendientes de centralizar

Los formularios de Cursos y Observaciones ya están conectados al menú.
El módulo Cursos usa `Datos/RepositorioCursos.cs`; todavía se pueden
centralizar las consultas de estudiante y observaciones en repositorios
dedicados si se continúa el refactor de la capa de datos.

`Sesion.cs` ya se llena al iniciar sesión y se usa para asociar nuevas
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
   Cierren la aplicación antes de compilar (Windows bloquea el `.exe`).
6. **Cuiden la codificación**: guarden los `.cs` en UTF-8. Si ven `??` en
   nombres o tildes, algo se guardó mal; avisen antes de continuar.
7. **Estilo visual**: usen `Styles.Navy`, `Styles.Fondo`, `Styles.Azul`,
   `Styles.Borde`, `Styles.Boton(...)`, `Styles.EtiquetaFuerte(...)`.
8. **Navegación**: desde `FrmPrincipal` los módulos se abren con
   `.Show(this)`, no con `ShowDialog()`.

## Orden recomendado

1. El amigo de lógica crea los modelos, contratos y repositorios.
2. Los dos compañeros arman sus formularios contra esos métodos.
3. Se agregan los dos `case` en `FrmPrincipal.AbrirModulo`.
4. Se prueba todo junto y se revisa que no haya `??` ni datos cortados.

## Guías detalladas

- [Guía del módulo Observaciones](01_GUIA_OBSERVACIONES.md)
- [Guía del módulo Cursos](02_GUIA_CURSOS.md)
- [Guía de la lógica interna en C#](03_GUIA_LOGICA_INTERNA.md)

## Datos de prueba útiles

- Docente: **Oscar Bustamante Zurita**, ID `1`, contraseña `12345678`
  (el login ya la precarga).
- Estudiante: **Luis Fernando Quispe Mamani**, código `SOS-00001`.
  Tiene 2 cursos y 2 observaciones.
- Estudiante: **María Elena Choquehuanca Flores**, código `SOS-00002`.
  Tiene 2 cursos y 1 observación.
- Estudiante: **Nayra Alejandra Ticona Vargas**, código `SOS-00004`.
  No tiene evaluaciones (sirve para probar el estado vacío de Progreso).
- Hay 22 estudiantes, 9 cursos, 25 inscripciones, 15 observaciones y
  8 evaluaciones.
