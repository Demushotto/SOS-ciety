-- Refuerza la integridad que los formularios ya validan.
-- Ejecutar una sola vez en sos_star después de revisar que no existan
-- correos, códigos de estudiante o nombres de materia duplicados.
--
-- Consultas de verificación (deben devolver 0 filas):
--   SELECT correo, COUNT(*) FROM usuario GROUP BY correo HAVING COUNT(*) > 1;
--   SELECT codigo_estudiante, COUNT(*) FROM estudiante
--     GROUP BY codigo_estudiante HAVING COUNT(*) > 1;
--   SELECT nombre, COUNT(*) FROM curso GROUP BY nombre HAVING COUNT(*) > 1;

ALTER TABLE usuario
    ADD UNIQUE KEY uq_usuario_correo (correo);

ALTER TABLE estudiante
    ADD UNIQUE KEY uq_estudiante_codigo (codigo_estudiante);

ALTER TABLE curso
    ADD UNIQUE KEY uq_curso_nombre (nombre);
