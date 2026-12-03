# Seguimiento Educativo — SOS-ciety

Aplicación WinForms (`net11.0-windows`) conectada a MySQL, base
`sos_star`. El proyecto está en:

```
C:\Users\akums\Documents\SeguimientoEducativo
```

## Documentación de entrega

- [Manual de usuario e instalación (9.1, 9.2 y 9.3)](Manual_Usuario_Instalacion.md)
- [Guía rápida ilustrada para Drive (PNG)](Guia_Rapida_SeguimientoEducativo.png)
- [Versión editable del póster (HTML)](Guia_Rapida_Ilustrada.html)
- [Defensa: excepciones, herencia, seguridad y normalización](Defensa_Preguntas_Codigo.md)
- [Plan de pruebas QA de la Semana 18](Plan_Pruebas_QA_S18.md)
- [Registro de versionado y checklist final S18](11_Registro_Versionado_Checklist_S18.md)
- [Script único de despliegue MySQL](14_DESPLIEGUE_SOS_STAR.sql)
- [Migración de correo, código y materia únicos](15_MIGRACION_UNICOS.sql)

El paquete del cliente se genera en `Distribucion/SeguimientoEducativo-Windows-x64.zip`; no se versiona en GitHub por su tamaño (EXE autocontenido de ~54 MB).

> Para los clientes se recomienda un **MySQL central** (Aiven o un servidor equivalente) y el EXE autocontenido. No se instala Laragon ni MySQL en cada PC. El PNG se sube a Drive como enlace separado.
>
> El paquete para Drive está en la carpeta `Distribucion` del proyecto: `SeguimientoEducativo-Windows-x64.zip` (EXE, LEEME y scripts SQL). El manual, la guía PNG y la defensa se comparten aparte para no incluir credenciales demo dentro del ZIP del cliente.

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

## Acceso de demostración

La base demo incluye las cuentas que se listan abajo. Por seguridad, **las contraseñas no se publican en este repositorio**: el responsable de la demostración las entrega por un canal privado y deben cambiarse antes de una entrega real. El detalle de uso interno está en el Anexo A del manual, sin claves en texto claro.

| Rol | ID | Correo |
|---|---|---|
| Administrador | `4` | `oscar.bustamante@estrellasenlacalle.org` |
| Docente | `1` | `lucia.paredes.demo@estrellasenlacalle.org` |
| Docente | `2` | `diego.rojas.demo@estrellasenlacalle.org` |
| Docente | `3` | `valeria.flores.demo@estrellasenlacalle.org` |
| Docente | `5` | `jennyborda@gmail.com` |

Las contraseñas requieren una mayúscula, un número, un símbolo y 7 caracteres como mínimo. Las cuentas nuevas guardan hashes PBKDF2-SHA256; las contraseñas antiguas se convierten al iniciar sesión correctamente.

Si restauras una copia SQL anterior, ejecuta `Documentacion/10_ACTUALIZAR_CONTRASENAS_DEMO.sql` después de la restauración para aplicar las claves demo a las cuentas que existan. Los archivos de respaldo históricos conservan los valores originales.

### UUID de usuarios/docentes y registros demo variados

Después de restaurar la base y aplicar las migraciones de roles y docente-materia (`05` y `06`), ejecuta una sola vez `Documentacion/11_MIGRACION_UUID_USUARIO.sql`. Agrega un UUID único a cada usuario existente sin reemplazar `id_usuario`, que sigue siendo la clave interna de las relaciones. El alta de docentes crea UUID automáticamente y el inicio de sesión lo carga en `Sesion.UuidUsuario`.

Para preparar los datos de muestra, ejecuta `07_CARGA_DATOS_DEMO.sql` o `08_CARGA_DEMO_COMPLETA.sql` después de la migración de UUID y luego `12_DATOS_DEMO_VARIADOS.sql`. Esta última agrega clases de muestra para seis estudiantes y modifica únicamente evaluaciones cuyo tipo dice `demo` o `muestra`; usa puntajes de 35 a 100 y marca algunos estudiantes con más inasistencias. Se puede volver a ejecutar sin duplicar esas clases ni volver a cambiar las notas.

### Avisos compartidos

Ejecuta una vez `Documentacion/13_MIGRACION_NOTIFICACIONES.sql`. La campana de las pantallas de docente y administrador muestra faltas repetidas, promedios inferiores al 60% y avisos guardados cuando se crea una materia o actividad. Para que varios equipos compartan los mismos avisos deben conectarse al mismo servidor MySQL; dos bases locales distintas no comparten eventos.

### Ejecutable para Windows x64

`Distribucion/Windows-x64/SeguimientoEducativo.exe` es un ejecutable único para Windows x64 con .NET incluido. Eso no instala ni ejecuta MySQL: se requiere un servidor `sos_star` preparado aparte y `dbsettings.json` junto al EXE. `sslMode` acepta valores de MySqlConnector, por ejemplo `None` para MySQL local o `VerifyFull` con `sslCa` apuntando al certificado CA PEM para TLS verificado en un servidor remoto. Las credenciales del JSON son texto sin cifrar: en un servidor compartido usa un usuario de BD dedicado con permisos mínimos y protege el archivo. Para varios equipos, conecta todos a un servidor central; varias bases locales no comparten registros ni avisos. La directiva Device Guard del equipo de desarrollo puede bloquear el ejecutable publicado; una compilación portable no reemplaza la autorización de TI. Para la entrega al cliente, sigue el [Manual de usuario e instalación](Manual_Usuario_Instalacion.md) y usa Aiven o un MySQL central equivalente.

## Cómo ejecutar

1. Inicia el servicio MySQL configurado (por ejemplo MySQL Server, Laragon o el proveedor remoto) y verifica los valores de `dbsettings.json`. En modo local la configuración predeterminada usa `127.0.0.1:3306`, usuario `root` y contraseña vacía; es una configuración de desarrollo, no para entregar a clientes.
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

El servidor indicado en `dbsettings.json` no responde. Comprueba el host, puerto, servicio, credenciales y permisos de la cuenta. Para una base remota, revisa también `sslMode` y el certificado indicado en `sslCa`.

### Windows bloquea el inicio de la aplicación

En Windows 11 puede intervenir **Smart App Control (SAC)**, que bloquea ejecutables sin firma. No es un error de compilación ni de la conexión MySQL. En las compilaciones recientes de Windows 11 el control es reversible: abrir **Seguridad de Windows → Control de aplicaciones inteligentes**, desactivarlo solo durante la demostración, ejecutar la aplicación y volver a activarlo al terminar. No desactivar **Defender** ni las políticas de la organización. En equipos administrados, TI debe autorizar el ejecutable, firmarlo digitalmente o aplicar una regla aprobada.

El ejecutable autocontenido para el cliente está en `Distribucion/Windows-x64/SeguimientoEducativo.exe` (56 443 379 bytes, .NET incluido y comprimido en un solo archivo). Su SHA-256 actual es `EED4DEB7399DCA23DD7131C8B443A0DDF4076B60641D4CD0785139716377962F`. El ZIP de entrega `Distribucion/SeguimientoEducativo-Windows-x64.zip` (50 479 753 bytes, 48.1 MB) tiene SHA-256 `7FB01F9BB8E1245AC02570D6B6DCA7C6213A5FF6441B9102B86B4A750C9C98F6`. Si se vuelve a compilar o a comprimir, los hashes cambiarán y habrá que comunicar los nuevos valores a soporte.

## Lo que ya está terminado

- Selección de rol Docente/Administrador.
- Login por ID o correo + contraseña, con validación de rol.
- Lista de estudiantes con búsqueda, añadir estudiante y asistencia.
- Módulo **Docentes** (solo admin): listado, alta y asignación de materia.
- Módulo **Materias** (solo admin): alta, asignación de docente e
  inscripción de alumnos.
- Acceso a la ficha del estudiante desde la lista (doble clic o **Ver información**).
- Menú principal del estudiante (`FrmPrincipal`).
- Módulo **Datos personales** (datos reales de `estudiante` + cursos).
- Módulo **Asistencia** (registro diario del docente y consulta individual
  por materia desde la ficha del estudiante).
- Módulo **Cursos** (cursos inscritos, actividades por semana, inscripción
  a cursos disponibles y registro de actividades).
- Módulo **Observaciones** (historial y nuevas observaciones asociadas a
  una materia y al educador en sesión).
- Módulo **Progreso** (resumen de asistencia, notas, edición de evaluaciones y gráfico de barras por materia con **OxyPlot.WindowsForms 2.2.0**).
- Módulo **Reportes** (asistencia, evaluaciones y vista previa de impresión).
- Campana de notificaciones con alertas actuales y novedades compartidas.
- `Sesion.cs` con el docente que inició sesión, su UUID y su rol.
- Estilos compartidos en `Presentacion/Styles.cs`.
- Base con acentos correctos (María, José, López, etc.).

## Estructura de datos relevante

- `usuario`: `id_usuario` (clave interna), `uuid_usuario` (identificador
  estable), `nombre`, `apellido`, `correo`, `contrasena`, `rol` (`admin`
  o `docente`).
- `curso`: `id_curso`, `nombre`, `fecha`, `descripcion`, `id_docente`
  (FK a `usuario`; un docente por materia).
- `estudiante`: `id_estudiante`, `codigo_estudiante`, `nombre`,
  `apellido`, `numero_contacto`, `direccion`.
- `inscripciones`: `id_inscripcion`, `fecha_inscripcion`, `id_estudiante`,
  `id_curso`; tiene `UNIQUE(id_estudiante, id_curso)`, por lo que un
  alumno no puede inscribirse dos veces en la misma materia.
- `notificacion`: novedades por destinatario con estado de lectura; las
  alertas de faltas y calificaciones se calculan con los registros actuales.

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

- Hay 12 cursos, 22 estudiantes y 5 usuarios (1 administrador y 4 docentes).
  Los números pueden cambiar al usar la aplicación.
- Estudiante: **Luis Fernando Quispe Mamani**, código `SOS-00001`.
  Tiene 6 cursos, 8 evaluaciones y 8 observaciones; es el caso recomendado
  para mostrar el gráfico de Progreso en la demostración.
- Estudiante: **María Elena Choquehuanca Flores**, código `SOS-00002`.
  Tiene 5 cursos y evaluaciones en 4 materias.
- Estudiante: **Nayra Alejandra Ticona Vargas**, código `SOS-00004`.
  No tiene evaluaciones (sirve para probar el estado vacío de Progreso).
