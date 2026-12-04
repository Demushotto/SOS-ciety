                                                                        
                                                                
ALTER TABLE usuario
    ADD COLUMN rol VARCHAR(20) NOT NULL DEFAULT 'docente' AFTER contrasena;

UPDATE usuario
SET rol = 'admin'
WHERE id_usuario = 1;
