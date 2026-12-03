# Registro de versionado y checklist final — Semana 18

**Proyecto:** Seguimiento Educativo — SOS-ciety  
**Repositorio:** <https://github.com/Demushotto/SOS-ciety>  
**Rama:** `main`  
**Subproducto:** P4 — cierre de la Semana 18  
**Responsable:** Ethan Bidopia  
**Fecha de cierre:** 3 de diciembre de 2026

## 11.1 Registro de versionado y trazabilidad en GitHub

Los cambios de la Semana 18 se publicaron en tres commits temáticos sobre la rama `main`. Cada commit agrupa una actividad completa y se puede revisar en GitHub con el enlace indicado.

| Fecha | Commit | Autor / desarrollador | Descripción de la refactorización o mejora |
|---|---|---|---|
| 2026-12-02 18:00 (-04:00) | [`76a8a56`](https://github.com/Demushotto/SOS-ciety/commit/76a8a56578412516b4176c6674765824d3f9c6f8) | Ethan Bidopia (`est.ethanjesus.bidopia.ma@unifranz.edu.bo`) | **S18-1 — Refactorización del módulo de persistencia:** consultas parametrizadas con `MySqlCommand` y `AddWithValue`; conexión centralizada y parámetros TLS en `dbsettings.json`; migración de asistencia, evaluaciones, cursos y notificaciones; scripts de despliegue, UUID, notificaciones e índices únicos. |
| 2026-12-03 10:30 (-04:00) | [`64e47e5`](https://github.com/Demushotto/SOS-ciety/commit/64e47e5855a0a0afc2b49f5d34d8713b27e8b43b) | Ethan Bidopia (`est.ethanjesus.bidopia.ma@unifranz.edu.bo`) | **S18-2 — Corrección de excepciones del módulo matemático y prueba de límites:** `CalculosProgreso.Porcentaje` evita la división entre cero y limita el resultado a `0..100`; validación de puntajes negativos o mayores al máximo; gráfico de progreso con OxyPlot, notificaciones y contraste de botones; 12/12 pruebas de borde correctas. |
| 2026-12-03 12:00 (-04:00) | [`b983447`](https://github.com/Demushotto/SOS-ciety/commit/b983447a3399fa4597aebd9ff5ae120c5fe386ee) | Ethan Bidopia (`est.ethanjesus.bidopia.ma@unifranz.edu.bo`) | **S18-3 — Actualización del README.md y carga del borrador del Manual de Usuario:** manual de usuario e instalación, guía rápida ilustrada, 13 capturas reales, plan de pruebas QA, documento de defensa y retiro de las contraseñas demo del contenido público. |

> El commit **S18-4** corresponde a este registro y al checklist final. Su hash se consulta con `git log -1 -- Documentacion/11_Registro_Versionado_Checklist_S18.md`.

### Evidencia de los commits

```text
b983447 S18-3: actualiza README y carga el borrador del manual de usuario
64e47e5 S18-2: corrige excepciones del modulo matematico y prueba limites
76a8a56 S18-1: refactoriza persistencia con consultas parametrizadas
```

- **S18-1:** 12 archivos, 1291 inserciones y 30 eliminaciones.
- **S18-2:** 16 archivos, 1684 inserciones y 316 eliminaciones.
- **S18-3:** 21 archivos, 1813 inserciones y 70 eliminaciones.

## 11.2 Checklist de autoevaluación final del subproducto P4

**Semana 18 — Peso: 5 % grupal**

- [x] **Plan de Pruebas QA:** se ejecutaron y documentaron los casos de prueba para ingesta, cálculos y persistencia SQL.  
  Evidencia: [`Plan_Pruebas_QA_S18.md`](Plan_Pruebas_QA_S18.md). Se ejecutaron 9 casos (QA-01 a QA-09) con resultado favorable: alta con `ROLLBACK` (1 → 0 filas), código duplicado rechazado con error 1062, llave foránea inválida rechazada con error 1452, vistas de cálculo con 35 y 36 filas, y 12/12 pruebas de límites matemáticos.

- [x] **Manual de Usuario:** el manual incluye capturas explicativas y pasos claros de instalación para la Mipyme/ONG.  
  Evidencia: [`Manual_Usuario_Instalacion.md`](Manual_Usuario_Instalacion.md), con secciones 9.1, 9.2 y 9.3, instalación del paquete Windows, configuración de MySQL/Aiven, uso de los módulos y solución de problemas. Las capturas están en [`capturas/`](capturas/) y la guía rápida en [`Guia_Rapida_SeguimientoEducativo.png`](Guia_Rapida_SeguimientoEducativo.png).

- [x] **Seguridad OWASP:** el código previene la inyección SQL mediante consultas parametrizadas y maneja excepciones.  
  Evidencia: 59 comandos `MySqlCommand` y 88 usos de `AddWithValue` en `Datos/` y `Presentacion/`; no se encontraron asignaciones dinámicas a `CommandText` ni SQL construido con interpolación. Las operaciones capturan excepciones y devuelven `ResultadoOperacion` con mensajes controlados. Las contraseñas se almacenan con PBKDF2-SHA256 y las claves demo ya no se publican en el repositorio.

- [x] **Estabilidad en conectividad limitada:** el prototipo opera correctamente de forma local sin depender de Internet continuo.  
  Evidencia: el EXE autocontenido funciona con MySQL local (`127.0.0.1:3306`) y no requiere Laragon ni MySQL instalado en la PC del cliente. Aiven es solo una opción para centralizar la base; la operación diaria no depende de servicios en la nube. Prueba QA-09 documentada.

- [x] **Repositorio GitHub:** el historial de commits refleja las actividades de refactorización de la Semana 18.  
  Evidencia: commits `76a8a56` (persistencia), `64e47e5` (matemática, excepciones e interfaz) y `b983447` (README y manual), visibles en <https://github.com/Demushotto/SOS-ciety/commits/main>.

## Entregables y hashes del paquete

| Entregable | Ruta | Tamaño | SHA-256 |
|---|---|---|---|
| Ejecutable autocontenido | `Distribucion/Windows-x64/SeguimientoEducativo.exe` | 56 443 379 bytes | `EED4DEB7399DCA23DD7131C8B443A0DDF4076B60641D4CD0785139716377962F` |
| Paquete ZIP | `Distribucion/SeguimientoEducativo-Windows-x64.zip` | 50 479 753 bytes | `7FB01F9BB8E1245AC02570D6B6DCA7C6213A5FF6441B9102B86B4A750C9C98F6` |

El EXE y el ZIP no se versionan en GitHub por su tamaño; se publican en Drive o en el medio de entrega acordado. El repositorio conserva el código fuente, los scripts SQL y la documentación.

## Observaciones de seguridad

- Las contraseñas demo fueron retiradas de `README.md` y del Anexo A del manual. El archivo local `Documentacion/CREDENCIALES_DEMO_PRIVADAS.txt` está excluido mediante `.git/info/exclude` y no debe publicarse.
- Los commits anteriores de la rama `main` todavía conservan las claves antiguas en su historial. Por eso se recomienda **rotar las contraseñas demo** en la base antes de una entrega real.
- `dbsettings.json` se mantiene fuera del repositorio cuando contiene credenciales reales; el paquete de ejemplo solo incluye la configuración local de desarrollo.

## Conclusión

El subproducto P4 cumple los cinco criterios del checklist. La refactorización quedó trazada en commits reales, las pruebas de ingesta, cálculos y persistencia se ejecutaron con evidencia, el manual y la guía están disponibles para la Mipyme/ONG, y el prototipo funciona en modo local con MySQL sin depender de Internet continuo.
