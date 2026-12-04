-- Ejecutar una sola vez. Vincula cada materia con un docente de usuario.
ALTER TABLE curso
    ADD COLUMN id_docente INT NULL AFTER descripcion,
    ADD INDEX idx_curso_docente (id_docente),
    ADD CONSTRAINT curso_ibfk_docente
        FOREIGN KEY (id_docente) REFERENCES usuario (id_usuario)
        ON DELETE SET NULL ON UPDATE CASCADE;
