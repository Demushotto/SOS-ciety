# 9. Manual de usuario e instalación del sistema

**Proyecto:** Seguimiento Educativo — SOS-ciety  
**Tipo de aplicación:** escritorio Windows (WinForms, .NET 11) + MySQL 8  
**Entrega:** Semana 18 — P4  
**Versión del documento:** 2.0 — 02/12/2026

> **Decisión recomendada para los clientes:** no instalar Laragon ni MySQL en cada computadora. La aplicación se entrega como un único `SeguimientoEducativo.exe` y se conecta a **un MySQL central administrado (Aiven o similar)** mediante `dbsettings.json`. El cliente solo descomprime la carpeta, configura ese archivo y ejecuta la aplicación.

---

## 9.1 Guía de instalación y requisitos del entorno

### 9.1.1 Requisitos del sistema

| Componente | Mínimo | Recomendado |
|---|---|---|
| Sistema operativo | Windows 10 de 64 bits (1809 o superior) | Windows 11 de 64 bits |
| Procesador | 2 núcleos | 4 núcleos |
| Memoria RAM | 2 GB | 4 GB o más |
| Espacio libre en disco | 500 MB | 1 GB |
| Pantalla | 1280 × 720 | 1366 × 768 o superior |
| .NET | **No se instala aparte**: el EXE es autocontenido | — |
| MySQL | 8.0.16 o superior (remoto) | MySQL 8.4 administrado en Aiven |
| Internet | Conexión estable | 5 Mbps o superior |
| Permisos del usuario | Usuario estándar | — |
| Navegador / cliente SQL | Solo para el administrador de TI | MySQL Workbench o MySQL Shell |

**No se necesita Laragon en la computadora del cliente.** Laragon se usa únicamente en el equipo de desarrollo para levantar MySQL local.

### 9.1.2 Arquitectura de la solución

```
┌─────────────────────────────┐        Internet / TLS        ┌──────────────────────────┐
│  PC del docente o admin     │  ──────────────────────────▶ │  MySQL central (Aiven)   │
│  SeguimientoEducativo.exe   │                              │  base: sos_star          │
│  dbsettings.json + ca.pem   │  ◀────────────────────────── │  respaldos y usuarios    │
└─────────────────────────────┘                              └──────────────────────────┘
```

- **Cliente:** aplicación WinForms autocontenida. No requiere instalar .NET ni MySQL.
- **Servidor:** una sola base `sos_star` compartida por todos los equipos. Así todos ven los mismos estudiantes, asistencias, notas y avisos.
- **Configuración:** `dbsettings.json` indica host, puerto, base, usuario, contraseña y TLS. Se lee desde la misma carpeta del EXE (`AppContext.BaseDirectory`).
- **Por qué no instalar MySQL en cada PC:** requeriría permisos de administrador, abriría el puerto 3306 en cada equipo, duplicaría datos y haría imposible compartir asistencia, notas y notificaciones. Un MySQL central evita ese problema y permite respaldos y actualizaciones en un solo lugar.

### 9.1.3 Responsabilidades antes de instalar

| Responsable | Tarea |
|---|---|
| Administrador de TI / docente encargado | Crear el servicio MySQL central, la base `sos_star` y el usuario de la aplicación. |
| Administrador de TI | Importar `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` una sola vez. |
| Administrador de TI | Entregar al cliente la carpeta con el EXE, `dbsettings.json` y, si se usa Aiven, el certificado `ca.pem`. |
| Usuario final | Descomprimir la carpeta, ejecutar el EXE e iniciar sesión con las credenciales asignadas. |

### 9.1.4 Preparar MySQL central en Aiven (recomendado)

Aiven ofrece MySQL administrado con TLS, respaldos y acceso remoto. Los nombres de los botones pueden cambiar ligeramente con el tiempo; el orden lógico es el siguiente:

1. Crear una cuenta en <https://aiven.io> y un proyecto.
2. Crear un servicio **MySQL** con el plan gratuito o el plan más pequeño disponible. Elegir la región más cercana al cliente (por ejemplo, AWS São Paulo para Bolivia).
3. Esperar a que el servicio esté en estado **Running**.
4. En **Overview**, copiar estos datos:
   - **Host** (por ejemplo, `mysql-xxxxxxxx.aivencloud.com`)
   - **Port** (Aiven usa un puerto propio, no siempre 3306)
   - **User** (normalmente `avnadmin`)
   - **Password**
5. Descargar el **certificado CA** (`ca.pem`) desde la misma pantalla del servicio.
6. En **Databases**, crear la base `sos_star` con conjunto de caracteres `utf8mb4` y colación `utf8mb4_unicode_ci`. Si el plan ya trae `defaultdb`, se puede usar `sos_star` para que coincida con los scripts y las vistas.
7. Si el servicio tiene **Allowed IP addresses**, agregar la IP pública de la institución. No se recomienda dejar `0.0.0.0/0` en producción.
8. Importar la base con MySQL Workbench o MySQL Shell (ver 9.1.5).

> **Costo:** Aiven puede tener plan gratuito o de prueba. Si el plan gratuito no está disponible en el país o en la fecha de la entrega, usar el plan básico más económico o un MySQL en un servidor de la institución. Lo importante es que sea **un solo servidor central**, no una base por computadora.

### 9.1.5 Importar la base de datos

El archivo `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` contiene:

- estructura completa de las 11 tablas;
- llaves primarias, llaves foráneas, índices, restricciones `UNIQUE` y `CHECK`;
- las 4 vistas (`vw_porcentaje_asistencia`, `vw_inasistencias`, `vw_alertas_inasistencia`, `vw_progreso_educativo`);
- datos demo actuales para la presentación.

**Opción A — MySQL Workbench (recomendada para Windows):**

1. Crear una conexión con el host, puerto, usuario y contraseña de Aiven.
2. En la pestaña **SSL**, activar `Use SSL`, seleccionar `Require and Verify Identity` y cargar `ca.pem`.
3. Abrir el archivo `14_DESPLIEGUE_SOS_STAR.sql`.
4. Ejecutarlo completo (rayo de ejecución).
5. Verificar que aparezcan las tablas `usuario`, `curso`, `estudiante`, `asistencia`, `evaluacion`, `observacion`, `notificacion`, etc.

**Opción B — consola (si el administrador tiene MySQL Shell o el cliente `mysql`):**

```bat
mysql --host=HOST --port=PUERTO --user=avnadmin --password ^
  --ssl-mode=VERIFY_IDENTITY --ssl-ca=ca.pem ^
  sos_star < 14_DESPLIEGUE_SOS_STAR.sql
```

Si el usuario de Aiven no tiene permiso para crear bases, crear `sos_star` desde la consola de Aiven y quitar las líneas `CREATE DATABASE` y `USE` del inicio del script antes de importar.

**Opción C — MySQL local (solo desarrollo):**

```bat
mysql -u root -p < 14_DESPLIEGUE_SOS_STAR.sql
```

En Laragon, el archivo también se puede abrir con HeidiSQL y ejecutar sobre `sos_star`.

### 9.1.6 Configurar `dbsettings.json`

El archivo debe estar **en la misma carpeta que `SeguimientoEducativo.exe`**. Se edita con el Bloc de notas o Notepad++. Debe ser JSON válido: comillas dobles, sin comentarios y sin coma final.

| Campo | Descripción | Ejemplo local | Ejemplo Aiven |
|---|---|---|---|
| `server` | Host o IP del MySQL; no incluir `https://` | `127.0.0.1` | `mysql-xxxx.aivencloud.com` |
| `port` | Puerto del servidor | `3306` | El que muestra Aiven |
| `database` | Nombre de la base | `sos_star` | `sos_star` |
| `user` | Usuario de la base | `root` | `avnadmin` |
| `password` | Contraseña del usuario | `""` (vacía en desarrollo) | La de Aiven |
| `sslMode` | Modo TLS de MySqlConnector | `None` | `VerifyFull` |
| `sslCa` | Ruta al certificado CA; si es relativa, se busca junto al EXE | `""` | `ca.pem` |

**Ejemplo para Aiven:**

```json
{
  "server": "mysql-xxxxxxxx.aivencloud.com",
  "port": 12345,
  "database": "sos_star",
  "user": "avnadmin",
  "password": "TU_CONTRASENA_AQUI",
  "sslMode": "VerifyFull",
  "sslCa": "ca.pem"
}
```

**Ejemplo para MySQL local de desarrollo:**

```json
{
  "server": "127.0.0.1",
  "port": 3306,
  "database": "sos_star",
  "user": "root",
  "password": "",
  "sslMode": "None",
  "sslCa": ""
}
```

> **Seguridad:** `dbsettings.json` guarda la contraseña en texto plano. En un cliente real, usar un usuario de MySQL dedicado con permisos mínimos sobre `sos_star`, proteger el archivo con permisos NTFS y no subirlo a repositorios públicos. Para TLS, `VerifyFull` es el modo recomendado; `Required` cifra la conexión pero no verifica la identidad del servidor.

### 9.1.7 Instalar en la computadora del cliente

1. Descargar el ZIP `SeguimientoEducativo-Windows-x64.zip` desde el enlace de Drive.
2. Hacer clic derecho → **Extraer todo** en una carpeta propia, por ejemplo `C:\SeguimientoEducativo`. Evitar `Program Files`, OneDrive y carpetas de red: la aplicación necesita escribir y leer `dbsettings.json` sin problemas de permisos.
3. Verificar que la carpeta contenga:
   - `SeguimientoEducativo.exe`
   - `dbsettings.json`
   - `ca.pem` (solo si se usa Aiven/TLS)
   - `Documentacion` (opcional, para el manual)
4. Abrir `dbsettings.json` y reemplazar los valores por los del servidor. Guardar con codificación UTF-8.
5. Hacer doble clic en `SeguimientoEducativo.exe`.
6. Si Windows muestra SmartScreen o **Control de aplicaciones inteligentes (SAC)**:
   - SmartScreen: si el archivo vino de una fuente confiable, usar **Más información → Ejecutar de todas formas**.
   - SAC en Windows 11 actualizado: el control es reversible. Para una demostración, abrirlo en **Seguridad de Windows → Control de aplicaciones inteligentes**, desactivarlo solo mientras se prueba la aplicación y volver a activarlo al terminar. En versiones anteriores de Windows 11 el cambio podía requerir una reinstalación; no lo desactives sin comprobar antes que el equipo permite volver a activarlo.
   - No desactivar **Defender** ni las políticas de la organización. En equipos administrados, el área de TI debe autorizar o firmar el ejecutable.
7. Elegir **Administrador** o **Docente**, ingresar con ID o correo y contraseña.
8. Verificar en la ficha del estudiante que la barra inferior indique **“Conectado a MySQL”**.

### 9.1.8 Primer inicio y verificación

1. Entrar como administrador con la cuenta entregada.
2. Abrir **Lista de estudiantes** y comprobar que aparecen los estudiantes demo.
3. Abrir la ficha de un estudiante y revisar **Asistencia**, **Progreso** y **Reportes**.
4. Abrir la campana de **Notificaciones** y confirmar que carga sin errores.
5. En el costado, abrir **Docentes** y **Materias** (solo administrador).
6. Cerrar sesión y volver a entrar como docente para comprobar que no ve las opciones de administración.

### 9.1.9 Actualizar, respaldar y desinstalar

- **Actualizar la aplicación:** cerrar el EXE, reemplazar `SeguimientoEducativo.exe` por la versión nueva y conservar `dbsettings.json` y `ca.pem`. La base central no se toca.
- **Actualizar la base:** aplicar los scripts de `Documentacion` en orden. Para una instalación nueva, usar directamente `14_DESPLIEGUE_SOS_STAR.sql`.
- **Respaldo:** en Aiven, usar los respaldos del plan o exportar con MySQL Workbench (`Data Export`). En local, `mysqldump -u root -p sos_star > respaldo.sql`.
- **Restaurar:** crear una base vacía `sos_star` e importar el respaldo.
- **Desinstalar:** cerrar la aplicación y borrar la carpeta. La base central permanece y debe administrarse aparte.

### 9.1.10 Modo local para desarrollo (no para clientes)

En el equipo de desarrollo se puede usar Laragon:

```bat
Iniciar.bat
```

Ese archivo inicia MySQL local si el puerto 3306 no está escuchando y luego abre la aplicación. La configuración local usa `127.0.0.1:3306`, base `sos_star`, usuario `root` y contraseña vacía. **Esta configuración no se entrega a clientes**: es solo para pruebas.

---

## 9.2 Manual ilustrado de navegación operativa

La aplicación tiene un diseño de tarjetas y una barra lateral. El administrador ve todo lo del docente y además **Docentes** y **Materias**. El docente solo ve la lista de estudiantes, la asistencia y los módulos de cada estudiante.

| # | Pantalla / módulo | Pasos de operación | Comportamiento esperado / validaciones |
|---|---|---|---|
| 1 | **Selección de rol** | Abrir el EXE. Elegir la tarjeta **Docente** o **Administrador** y pulsar el botón correspondiente. | El sistema guarda el rol elegido y abre el login. El administrador tendrá opciones adicionales. |
| 2 | **Inicio de sesión** | Escribir el **ID numérico** (ej. `4`) o el **correo completo** y la contraseña. Pulsar **Ingresar**. | Valida la cuenta y que el rol coincida. Si la contraseña es antigua, se actualiza automáticamente a PBKDF2. Si falla, muestra un mensaje claro. |
| 3 | **Lista de estudiantes** | Usar el buscador por nombre, apellido o código. Seleccionar una fila y pulsar **Ver información**, o hacer doble clic. | Tabla con código, nombre, apellido, contacto y cantidad de cursos. El buscador filtra en tiempo real. |
| 4 | **Añadir estudiante** | Pulsar **Añadir estudiante**. Completar código, nombre, apellido, contacto y dirección. Pulsar **Guardar estudiante**. | Código, nombre y apellido son obligatorios. El código no puede repetirse. Al guardar, la lista se actualiza. |
| 5 | **Ficha / Resumen del estudiante** | Elegir un estudiante y abrir su ficha. Revisar las tarjetas de **Datos personales**, **Asistencia**, **Cursos**, **Observaciones**, **Progreso** y **Reportes**. | Muestra el nombre y código del estudiante, una barra lateral con los módulos y el estado de conexión. |
| 6 | **Datos personales** | Entrar al módulo **Datos personales**. | Muestra datos reales de `estudiante` (código, contacto, dirección) y los cursos inscritos. Si no hay datos, muestra un estado vacío. |
| 7 | **Asistencia** | En la lista, pulsar **Pasar lista**. Elegir el curso y la fecha, marcar **Presente** por estudiante y pulsar **Guardar asistencia**. | Usa los botones **Marcar todos** y **Limpiar** para agilizar. Guarda un registro por estudiante y curso; evita duplicados del mismo día. |
| 8 | **Historial de asistencia del estudiante** | En la ficha, abrir **Asistencia**. Revisar la tabla resumen por materia y el historial de clases. | Muestra clases registradas, asistencias, inasistencias y porcentaje. El detalle lista fecha, materia, actividad y estado. |
| 9 | **Cursos y actividades** | Abrir **Cursos**. Seleccionar un curso para ver sus actividades. Usar **Inscribir en curso** o **Agregar actividad** según corresponda. | Lista cursos inscritos, actividades por semana y descripción. Al inscribir, valida que el estudiante no esté ya en ese curso. |
| 10 | **Observaciones** | Abrir **Observaciones** y pulsar **Nueva observación**. Elegir fecha y materia, escribir el comentario y pulsar **Guardar**. | Guarda la observación asociada al estudiante y al educador en sesión. Muestra total, última observación e historial. |
| 11 | **Progreso y evaluaciones** | Abrir **Progreso**. Revisar el resumen, la gráfica por materia y la tabla de evaluaciones. Usar **Agregar evaluación**, **Editar nota** o **Eliminar** si se tiene permiso. | Calcula porcentajes de asistencia y notas. Valida puntajes (no negativos, máximo mayor que cero y puntaje ≤ máximo). |
| 12 | **Reportes** | Abrir **Reportes**. Revisar asistencia por curso y evaluaciones recientes. Pulsar **Imprimir reporte** si se necesita una copia. | Genera un resumen imprimible con los datos del estudiante. Si no hay registros, muestra un mensaje de estado vacío. |
| 13 | **Notificaciones** | Pulsar la **campana** en la barra superior. Revisar alertas y novedades. Seleccionar un aviso y pulsar **Marcar como leído**. | Muestra faltas repetidas, promedios menores al 60 %, nuevas materias y actividades. Las alertas se recalculan al abrir la ventana. |
| 14 | **Docentes** (solo admin) | En la barra lateral, abrir **Docentes**. Revisar la tabla. Pulsar **Añadir docente**, completar datos y asignar materia. | Lista ID, nombre, correo y materia asignada. Valida correo único y contraseña segura (7+, mayúscula, número y símbolo). |
| 15 | **Materias** (solo admin) | En la barra lateral, abrir **Materias**. Revisar la tabla. Crear una materia, asignarle docente e inscribir alumnos. | Lista ID, materia, fecha, docente y número de alumnos. El nombre de la materia no puede repetirse. |
| 16 | **Cerrar sesión** | Pulsar **Cerrar sesión** en la barra lateral o **Volver a estudiantes** en la ficha. | Vuelve a la selección de rol sin cerrar el programa. Los datos quedan guardados en MySQL. |

### 9.2.1 Flujo recomendado para la primera sesión

1. Abrir el EXE y elegir **Administrador**.
2. Iniciar sesión con la cuenta de administrador.
3. Revisar **Lista de estudiantes** y abrir un estudiante de prueba.
4. Revisar **Asistencia**, **Progreso** y **Reportes** para confirmar la conexión.
5. Abrir **Docentes** y **Materias** para verificar los permisos de administrador.
6. Cerrar sesión y entrar como **Docente** para comprobar que no aparecen las opciones de administración.
7. Entregar a cada docente su ID/correo y contraseña.

### 9.2.2 Convenciones de la interfaz

- **Barra lateral:** módulos del estudiante y, para el administrador, Docentes y Materias.
- **Campana:** notificaciones y alertas; el punto/contador indica avisos pendientes.
- **Doble clic:** abre la ficha del estudiante seleccionado.
- **Tablas:** los encabezados azules se pueden ordenar; las columnas se ajustan al contenido.
- **Estados vacíos:** cuando no hay datos, la pantalla muestra un mensaje en lugar de una tabla vacía.
- **Botones de acción:** azul para **Ver información**, verde para añadir/guardar, azul marino para **Pasar lista** y rojo para eliminar/alertas. Todos llevan borde y sombra para separarse del fondo.
- **Gráfico de Progreso:** barras horizontales por materia con OxyPlot, etiquetas de porcentaje y línea de referencia en 70 %.

### 9.2.3 Roles y permisos

| Función | Docente | Administrador |
|---|---|---|
| Ver lista de estudiantes | Sí | Sí |
| Añadir estudiante | Sí | Sí |
| Pasar lista | Sí | Sí |
| Ver ficha, asistencia, cursos, observaciones, progreso y reportes | Sí | Sí |
| Ver notificaciones | Sí | Sí |
| Ver/crear docentes | No | Sí |
| Ver/crear materias y asignar docentes | No | Sí |
| Asignar materias a estudiantes | No | Sí |

---

## 9.3 Solución de problemas frecuentes (FAQ técnico)

### “No se pudo conectar con MySQL”

**Causa:** el host, puerto o servicio no responde, o el firewall bloquea la salida.  
**Solución:**
1. Verificar que el servicio MySQL esté activo (Aiven: estado **Running**).
2. Confirmar `server`, `port` y `database` en `dbsettings.json`.
3. Probar el puerto desde PowerShell:
   ```powershell
   Test-NetConnection mysql-xxxx.aivencloud.com -Port 12345
   ```
4. En Aiven, revisar **Allowed IP addresses** y agregar la IP pública del cliente.
5. En una red corporativa, pedir a TI que permita el host y puerto de salida.

### “Access denied for user …”

**Causa:** usuario o contraseña incorrectos, o el usuario no tiene permisos sobre `sos_star`.  
**Solución:** revisar `user` y `password` en `dbsettings.json`; confirmar en Aiven que el usuario existe; otorgar permisos sobre `sos_star`; volver a intentar. Si la contraseña tiene caracteres especiales, escribirla tal cual dentro de las comillas del JSON.

### “Unknown database 'sos_star'”

**Causa:** la base no existe en el servidor.  
**Solución:** crearla en Aiven o ejecutar `14_DESPLIEGUE_SOS_STAR.sql`. Si el servidor usa otro nombre, cambiarlo en `database`.

### “Table 'sos_star.notificacion' doesn't exist” o la campana no carga

**Causa:** falta la migración de notificaciones.  
**Solución:** ejecutar una sola vez `Documentacion/13_MIGRACION_NOTIFICACIONES.sql`. La app muestra un aviso si la tabla no está instalada; las materias y actividades se siguen guardando aunque la tabla falte.

### “Falta actualizar la base de datos para UUID”

**Causa:** la base es anterior a la migración de UUID.  
**Solución:** ejecutar `Documentacion/11_MIGRACION_UUID_USUARIO.sql` y volver a iniciar sesión. No se deben borrar los usuarios: la migración conserva `id_usuario` y agrega `uuid_usuario`.

### “El estudiante ya está inscrito en este curso” (error 1062)

**Causa:** la tabla `inscripciones` tiene una restricción `UNIQUE (id_estudiante, id_curso)`.  
**Solución:** es el comportamiento correcto. Elegir otro curso o revisar la inscripción existente. No desactivar la restricción.

### “Ya existe un estudiante con ese código” / “Ya existe un usuario con ese correo” / “Ya existe una materia con ese nombre”

**Causa:** las restricciones `UNIQUE` impiden duplicados.  
**Solución:** usar un código, correo o nombre distinto. Si se migraron datos antiguos con duplicados, limpiarlos antes de aplicar `15_MIGRACION_UNICOS.sql`.

### “Cannot add or update a child row” (error 1452) o “Cannot delete or update a parent row” (error 1451)

**Causa:** se intentó guardar una relación con un estudiante/curso que no existe, o borrar un registro que tiene datos relacionados.  
**Solución:** verificar que el estudiante y el curso existan; no borrar cursos o usuarios con asistencia, evaluaciones u observaciones. Las llaves foráneas usan `ON DELETE RESTRICT` para proteger la información.

### “El valor sslMode de dbsettings.json no es válido”

**Causa:** el valor no es un modo TLS reconocido por MySqlConnector.  
**Solución:** usar `None`, `Preferred`, `Required`, `VerifyCA` o `VerifyFull`. Para Aiven, `VerifyFull` con `ca.pem`.

### “No se pudo leer dbsettings.json”

**Causa:** el archivo no es JSON válido, tiene comas finales o no está junto al EXE.  
**Solución:** validar el JSON en un editor; asegurarse de que el archivo se llame exactamente `dbsettings.json` y esté en la misma carpeta que `SeguimientoEducativo.exe`.

### La aplicación no abre y Windows muestra “Una directiva de Control de aplicaciones bloqueó este archivo”

**Causa:** Smart App Control (SAC) bloquea ejecutables sin firma en Windows 11.  
**Solución:** en las compilaciones recientes de Windows 11 el control es reversible. Abrir **Seguridad de Windows → Control de aplicaciones inteligentes**, desactivarlo solo durante la demostración, ejecutar la aplicación y volver a activarlo al terminar. No desactivar **Defender** ni las políticas de la organización. En equipos administrados, pedir a TI que autorice el ejecutable, lo firme digitalmente o aplique una regla aprobada. Es un tema de despliegue, no un error de la base ni del código.

### El login dice “ID/correo o contraseña incorrectos”

**Causa:** se escribió el nombre en lugar del ID/correo, la cuenta no tiene el rol elegido o la contraseña es incorrecta.  
**Solución:** usar el ID numérico o el correo completo; verificar el rol (Docente/Administrador); respetar mayúsculas y símbolos. Si se restauró una base antigua, ejecutar `10_ACTUALIZAR_CONTRASENAS_DEMO.sql` o crear una cuenta nueva desde **Docentes**.

### Los datos no aparecen en otra computadora

**Causa:** cada PC está usando una base local distinta.  
**Solución:** apuntar todas las PC al mismo MySQL central en `dbsettings.json`. Dos bases locales no comparten estudiantes, asistencias ni notificaciones.

### El reporte o la tabla aparecen vacíos

**Causa:** el estudiante no tiene asistencias/evaluaciones, o el curso no tiene actividades.  
**Solución:** registrar asistencia o evaluaciones; verificar que el estudiante esté inscrito en el curso. Los estados vacíos son intencionales.

### ¿Cómo cambio la contraseña de un usuario?

Esta versión no tiene pantalla de cambio de contraseña. El administrador técnico debe:
1. generar un hash PBKDF2 con la utilidad del proyecto, o
2. actualizar la cuenta con `10_ACTUALIZAR_CONTRASENAS_DEMO.sql` (solo para las cuentas demo), o
3. crear una cuenta nueva desde **Docentes** y desactivar la anterior.

Las contraseñas nuevas deben cumplir: **7 caracteres o más, una mayúscula, un número y un símbolo**.

---

## Anexo A. Cuentas demo (sin claves en el repositorio público)

> Las contraseñas no se publican en GitHub. Se entregan por un canal privado al equipo de demostración y deben cambiarse antes de una entrega real. Tampoco deben incluirse en el póster ni en el enlace que se comparte con clientes.

| Rol | ID | Correo | Clave |
|---|---|---|---|
| Administrador | `4` | `oscar.bustamante@estrellasenlacalle.org` | Entregada por el responsable |
| Docente | `1` | `lucia.paredes.demo@estrellasenlacalle.org` | Entregada por el responsable |
| Docente | `2` | `diego.rojas.demo@estrellasenlacalle.org` | Entregada por el responsable |
| Docente | `3` | `valeria.flores.demo@estrellasenlacalle.org` | Entregada por el responsable |
| Docente | `5` | `jennyborda@gmail.com` | Entregada por el responsable |

---

## Anexo B. Archivos importantes

| Archivo | Para qué sirve |
|---|---|
| `Distribucion/SeguimientoEducativo-Windows-x64.zip` | Paquete que se sube a Drive: EXE, LEEME y scripts SQL. |
| `Distribucion/Windows-x64/SeguimientoEducativo.exe` | Cliente autocontenido para Windows x64. |
| `Distribucion/Windows-x64/LEEME.txt` | Instrucciones rápidas de instalación y conexión a Aiven. |
| `dbsettings.json` | Configuración de conexión; debe ir junto al EXE. |
| `ca.pem` | Certificado CA de Aiven para TLS verificado. |
| `Documentacion/14_DESPLIEGUE_SOS_STAR.sql` | Script único: estructura + datos demo + vistas. |
| `Documentacion/15_MIGRACION_UNICOS.sql` | Correo, código de estudiante y nombre de materia únicos. |
| `Documentacion/Guia_Rapida_SeguimientoEducativo.png` | Póster/guía rápida para compartir en Drive. |
| `Documentacion/11_MIGRACION_UUID_USUARIO.sql` | Agrega `uuid_usuario` sin romper las FKs. |
| `Documentacion/13_MIGRACION_NOTIFICACIONES.sql` | Crea la tabla `notificacion`. |
| `Documentacion/10_ACTUALIZAR_CONTRASENAS_DEMO.sql` | Actualiza las claves demo a hashes PBKDF2. |
| `Conexion.cs` | Lee `dbsettings.json`, arma la cadena y traduce errores de conexión. |
| `Presentacion/PasswordHasher.cs` | Hash PBKDF2-SHA256 y migración de claves antiguas. |
| `Presentacion/PasswordPolicy.cs` | Reglas de complejidad de contraseñas. |
| `Datos/RepositorioCursos.cs` | Consultas de cursos, inscripciones y actividades. |
| `Datos/RepositorioProgreso.cs` | Consultas de asistencia, evaluaciones y progreso. |
| `Datos/ServicioNotificaciones.cs` | Alertas y avisos compartidos. |

---

## Anexo C. Checklist de entrega

- [ ] Base `sos_star` creada en Aiven o servidor central.
- [ ] `14_DESPLIEGUE_SOS_STAR.sql` importado sin errores.
- [ ] `15_MIGRACION_UNICOS.sql` aplicado (si la base es anterior).
- [ ] `dbsettings.json` con host, puerto, base, usuario, contraseña y TLS correctos.
- [ ] `ca.pem` junto al EXE (si se usa Aiven).
- [ ] EXE probado en una PC cliente con usuario estándar.
- [ ] Login de administrador y docente probado.
- [ ] Lista, asistencia, progreso, reportes y notificaciones probados.
- [ ] Docentes y materias visibles solo para administrador.
- [ ] Contraseñas demo cambiadas o cuentas demo deshabilitadas.
- [ ] Respaldo de la base generado.
- [ ] Manual y póster PNG compartidos en Drive.
