-- Datos de demostración más variados para las pantallas de asistencia y
-- progreso. Repetible: no duplica la misma clase por alumno, materia y fecha.
-- Solo inserta asistencias para seis estudiantes y modifica evaluaciones
-- claramente marcadas como demo/muestra; no altera notas reales.

INSERT INTO asistencia (fecha, estado, id_estudiante, id_curso, id_actividad)
SELECT d.fecha,
       CASE
           WHEN e.codigo_estudiante IN ('SOS-00002','SOS-00005','SOS-00012','SOS-00022')
                AND MOD(DAYOFMONTH(d.fecha) + i.id_curso, 3) <> 0
               THEN 'no asistio'
           WHEN MOD(e.id_estudiante * 3 + i.id_curso + DAYOFMONTH(d.fecha), 5) = 0
               THEN 'no asistio'
           ELSE 'asistio'
       END,
       i.id_estudiante,
       i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso = i.id_curso)
FROM inscripciones i
JOIN estudiante e ON e.id_estudiante = i.id_estudiante
CROSS JOIN (
    SELECT DATE('2026-11-26') AS fecha UNION ALL
    SELECT DATE('2026-11-27') UNION ALL
    SELECT DATE('2026-11-30') UNION ALL
    SELECT DATE('2026-12-01') UNION ALL
    SELECT DATE('2026-12-02')
) d
WHERE e.codigo_estudiante IN
      ('SOS-00001','SOS-00002','SOS-00005','SOS-00008','SOS-00012','SOS-00022')
  AND NOT EXISTS (
      SELECT 1 FROM asistencia x
      WHERE x.id_estudiante = i.id_estudiante
        AND x.id_curso = i.id_curso
        AND x.fecha = d.fecha
  );

UPDATE evaluacion
SET puntaje = 35 + MOD(id_estudiante * 17 + id_curso * 11 + DAYOFMONTH(fecha) * 7, 66),
    observacion = CONCAT(COALESCE(observacion, ''),
                         ' Puntaje de muestra variado para demostración.')
WHERE (tipo_evaluacion LIKE '%demo%' OR tipo_evaluacion LIKE '%muestra%')
  AND observacion NOT LIKE '%Puntaje de muestra variado para demostración.%';
