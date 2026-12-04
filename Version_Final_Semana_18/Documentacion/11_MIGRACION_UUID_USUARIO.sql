                                                                   
                                                                            
ALTER TABLE usuario
    ADD COLUMN uuid_usuario CHAR(36) NULL AFTER id_usuario;

UPDATE usuario
SET uuid_usuario = UUID()
WHERE uuid_usuario IS NULL OR uuid_usuario = '';

ALTER TABLE usuario
    MODIFY COLUMN uuid_usuario CHAR(36) NOT NULL,
    ADD UNIQUE KEY uq_usuario_uuid (uuid_usuario);
