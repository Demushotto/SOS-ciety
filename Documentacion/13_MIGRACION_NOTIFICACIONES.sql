                                                                          
                                                                           
CREATE TABLE IF NOT EXISTS notificacion (
    id_notificacion INT NOT NULL AUTO_INCREMENT,
    uuid_evento CHAR(36) NOT NULL,
    id_usuario_destino INT NOT NULL,
    tipo VARCHAR(30) NOT NULL,
    titulo VARCHAR(120) NOT NULL,
    mensaje VARCHAR(500) NOT NULL,
    fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    leida TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_notificacion),
    UNIQUE KEY uq_notificacion_destino_evento (id_usuario_destino, uuid_evento),
    KEY idx_notificacion_usuario_estado_fecha (id_usuario_destino, leida, fecha),
    CONSTRAINT fk_notificacion_usuario
        FOREIGN KEY (id_usuario_destino) REFERENCES usuario (id_usuario)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
