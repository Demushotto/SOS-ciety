# Plan y ejecución de pruebas QA — Semana 18

**Proyecto:** Seguimiento Educativo — SOS-ciety  
**Subproducto:** P4, cierre de la Semana 18  
**Fecha de ejecución:** 3 de diciembre de 2026  
**Responsable:** Ethan Bidopia (desarrollo y QA)  
**Ambiente:** Windows 11 x64, .NET 11, MySQL 8.4.3 local, base `sos_star`

## 1. Alcance

Se verificaron los tres frentes que exige el checklist P4:

1. **Ingesta:** alta de un estudiante de prueba y rollback controlado.
2. **Cálculos:** porcentajes de asistencia, promedios y límites del módulo matemático.
3. **Persistencia SQL:** restricciones de integridad, consultas parametrizadas y recuperación ante errores.

También se comprobó el arranque del ejecutable publicado, los accesos por rol y la operación local sin dependencia de Internet.

## 2. Casos ejecutados

| ID | Caso | Procedimiento | Resultado esperado | Resultado | Evidencia |
|---|---|---|---|---|---|
| QA-01 | Compilación y arranque | `dotnet build -c Debug` y apertura del EXE desde una carpeta limpia | 0 errores, ventana de selección de rol | **Pasa** | Compilación 0 errores / 0 advertencias; captura `01_rol.png` |
| QA-02 | Login y roles | Inicio como administrador y recorrido de módulos | Login válido y permisos de administrador | **Pasa** | Capturas `02_login.png`, `03_lista.png`, `09_docentes.png`, `10_materias.png` |
| QA-03 | Ingesta con rollback | `START TRANSACTION`; alta de `SOS-QA-S18`; `SELECT`; `ROLLBACK`; nuevo `SELECT` | 1 fila antes del rollback y 0 después | **Pasa** | `encontrados = 1`, `despues_rollback = 0` |
| QA-04 | Código de estudiante único | Insertar un código existente (`SOS-00001`) | Error 1062, sin fila nueva | **Pasa** | `Duplicate entry 'SOS-00001' for key 'estudiante.uq_estudiante_codigo'` |
| QA-05 | Integridad referencial | Insertar una inscripción con estudiante y curso inexistentes | Error 1452, sin fila nueva | **Pasa** | `inscripciones_ibfk_1`; consulta posterior devuelve 0 filas inválidas |
| QA-06 | Límites del módulo matemático | 12 casos de borde sobre `CalculosProgreso.Porcentaje` y `HayAlerta` | Sin división entre cero; resultados en 0..100; redondeo a 2 decimales | **Pasa** | `12/12 casos correctos` |
| QA-07 | Cálculo con datos reales | Progreso de Luis Fernando Quispe Mamani | Asistencia 82.35 %, promedio 76.38 %, 6 cursos | **Pasa** | Captura `06_progreso.png` y consultas SQL |
| QA-08 | Persistencia parametrizada | Revisión de los 59 comandos `MySqlCommand` del proyecto | Todos los valores llegan por parámetros; sin SQL dinámico | **Pasa** | 88 usos de `AddWithValue`; 0 `CommandText` dinámicos; 0 interpolaciones en SQL |
| QA-09 | Operación local | Ejecutar el ZIP extraído con MySQL local y sin Aiven | Módulos operativos con la base local | **Pasa** | Prueba de arranque y capturas de los 13 módulos |

**Resumen:** 9 de 9 casos ejecutados correctamente.

## 3. Detalle de los límites matemáticos

Se ejecutó un arnés de consola contra la clase pública `CalculosProgreso`:

| Entrada (parte / total) | Salida esperada | Salida obtenida |
|---|---|---|
| 0 / 0 | 0 | 0 |
| 5 / 0 | 0 | 0 |
| 5 / -10 | 0 | 0 |
| -5 / 10 | 0 | 0 |
| 0 / 10 | 0 | 0 |
| 5 / 10 | 50 | 50 |
| 10 / 10 | 100 | 100 |
| 11 / 10 | 100 | 100 |
| 1 / 3 | 33.33 | 33.33 |
| 2 / 3 | 66.67 | 66.67 |
| 1 falta | Sin alerta | Sin alerta |
| 2 faltas | Alerta | Alerta |

La función evita la división entre cero y limita el resultado a `0..100` cuando la base trae datos inconsistentes. La validación de la interfaz impide guardar puntajes negativos o mayores al máximo (`FrmEditarEvaluacion` y `RepositorioProgreso.GuardarEvaluacion`).

## 4. Evidencia de seguridad SQL

- Todos los valores de entrada se envían con `cmd.Parameters.AddWithValue(...)`.
- No se encontraron asignaciones a `CommandText` ni SQL construido con interpolación de cadenas.
- Las búsquedas y el login usan parámetros (`@codigo`, `@usuario`, `@password`, etc.).
- La base refuerza la integridad con códigos únicos y llaves foráneas `ON DELETE RESTRICT`.
- Las contraseñas se almacenan con PBKDF2-SHA256; las claves demo no se publican en el repositorio.

## 5. Evidencia visual

Las capturas de la ejecución final están en `Documentacion/capturas/`:

- `01_rol.png`, `02_login.png`, `03_lista.png`, `04_ficha.png`
- `05_pasar_lista.png`, `05_asistencia.png`, `06_progreso.png`
- `07_reportes.png`, `08_notificaciones.png`
- `09_docentes.png`, `10_materias.png`, `11_cursos.png`, `12_observaciones.png`

## 6. Conclusión

El prototipo cumple los criterios de QA del subproducto P4: la ingesta y la persistencia respetan las restricciones de la base, el módulo matemático está probado en sus límites, las consultas son parametrizadas y la aplicación funciona en modo local con MySQL, sin depender de Internet continuo.
