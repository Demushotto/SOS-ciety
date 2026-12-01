-- Ejecutar una sola vez en sos_star. Las cuentas existentes quedan como
-- docentes; la cuenta principal ID 1 queda como administradora.
ALTER TABLE usuario
    ADD COLUMN rol VARCHAR(20) NOT NULL DEFAULT 'docente' AFTER contrasena;

UPDATE usuario
SET rol = 'admin'
WHERE id_usuario = 1;
