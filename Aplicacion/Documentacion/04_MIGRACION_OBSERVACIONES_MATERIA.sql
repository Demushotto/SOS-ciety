-- Ejecutar una sola vez en la base sos_star para asociar cada nueva
-- observación con una materia. Las filas antiguas quedan sin materia.
ALTER TABLE observacion
    ADD COLUMN id_curso INT NULL AFTER id_usuario,
    ADD INDEX idx_observacion_curso (id_curso),
    ADD CONSTRAINT observacion_ibfk_3
        FOREIGN KEY (id_curso) REFERENCES curso (id_curso)
        ON DELETE SET NULL ON UPDATE CASCADE;
