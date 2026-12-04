CREATE DATABASE IF NOT EXISTS sos_star
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE sos_star;

CREATE TABLE usuario (
  id_usuario INT AUTO_INCREMENT PRIMARY KEY,
  uuid_usuario VARCHAR(36) NOT NULL UNIQUE,
  nombre VARCHAR(100) NOT NULL,
  apellido VARCHAR(100) NOT NULL,
  correo VARCHAR(150) NOT NULL UNIQUE,
  contrasena VARCHAR(255) NOT NULL,
  rol VARCHAR(20) NOT NULL DEFAULT 'docente'
);

CREATE TABLE estudiante (
  id_estudiante INT AUTO_INCREMENT PRIMARY KEY,
  codigo_estudiante VARCHAR(20) NOT NULL UNIQUE,
  nombre VARCHAR(100) NOT NULL,
  apellido VARCHAR(100) NOT NULL,
  numero_contacto VARCHAR(30),
  direccion VARCHAR(200)
);

CREATE TABLE habilidad (
  id_habilidad INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(100) NOT NULL UNIQUE,
  descripcion TEXT
);

CREATE TABLE curso (
  id_curso INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(150) NOT NULL UNIQUE,
  fecha DATE,
  descripcion TEXT,
  id_docente INT,
  FOREIGN KEY (id_docente) REFERENCES usuario(id_usuario) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE TABLE actividad (
  id_actividad INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(150) NOT NULL,
  descripcion TEXT,
  fecha DATE NOT NULL,
  id_curso INT NOT NULL,
  FOREIGN KEY (id_curso) REFERENCES curso(id_curso) ON UPDATE CASCADE
);

CREATE TABLE inscripciones (
  id_inscripcion INT AUTO_INCREMENT PRIMARY KEY,
  fecha_inscripcion DATE NOT NULL,
  id_estudiante INT NOT NULL,
  id_curso INT NOT NULL,
  UNIQUE (id_estudiante, id_curso),
  FOREIGN KEY (id_estudiante) REFERENCES estudiante(id_estudiante) ON UPDATE CASCADE,
  FOREIGN KEY (id_curso) REFERENCES curso(id_curso) ON UPDATE CASCADE
);

CREATE TABLE asistencia (
  id_asistencia INT AUTO_INCREMENT PRIMARY KEY,
  fecha DATE NOT NULL,
  estado ENUM('asistio', 'no asistio') NOT NULL,
  id_estudiante INT NOT NULL,
  id_curso INT NOT NULL,
  id_actividad INT,
  FOREIGN KEY (id_estudiante) REFERENCES estudiante(id_estudiante) ON UPDATE CASCADE,
  FOREIGN KEY (id_curso) REFERENCES curso(id_curso) ON UPDATE CASCADE,
  FOREIGN KEY (id_actividad) REFERENCES actividad(id_actividad) ON UPDATE CASCADE
);

CREATE TABLE estudiante_habilidad (
  id_estudiante_habilidad INT AUTO_INCREMENT PRIMARY KEY,
  id_estudiante INT NOT NULL,
  id_habilidad INT NOT NULL,
  id_actividad INT,
  nivel ENUM('basico', 'intermedio', 'avanzado') NOT NULL DEFAULT 'basico',
  fecha_registro DATE NOT NULL DEFAULT (CURRENT_DATE),
  observacion TEXT,
  UNIQUE (id_estudiante, id_habilidad, id_actividad),
  FOREIGN KEY (id_estudiante) REFERENCES estudiante(id_estudiante) ON UPDATE CASCADE,
  FOREIGN KEY (id_habilidad) REFERENCES habilidad(id_habilidad) ON UPDATE CASCADE,
  FOREIGN KEY (id_actividad) REFERENCES actividad(id_actividad) ON UPDATE CASCADE
);

CREATE TABLE evaluacion (
  id_evaluacion INT AUTO_INCREMENT PRIMARY KEY,
  id_estudiante INT NOT NULL,
  id_curso INT NOT NULL,
  id_actividad INT,
  id_usuario INT NOT NULL,
  fecha DATE NOT NULL,
  tipo_evaluacion VARCHAR(100) NOT NULL,
  puntaje DECIMAL(8,2) NOT NULL,
  puntaje_maximo DECIMAL(8,2) NOT NULL,
  observacion TEXT,
  CHECK (puntaje >= 0),
  CHECK (puntaje_maximo > 0),
  CHECK (puntaje <= puntaje_maximo),
  FOREIGN KEY (id_estudiante) REFERENCES estudiante(id_estudiante) ON UPDATE CASCADE,
  FOREIGN KEY (id_curso) REFERENCES curso(id_curso) ON UPDATE CASCADE,
  FOREIGN KEY (id_actividad) REFERENCES actividad(id_actividad) ON UPDATE CASCADE,
  FOREIGN KEY (id_usuario) REFERENCES usuario(id_usuario) ON UPDATE CASCADE
);

CREATE TABLE observacion (
  id_observacion INT AUTO_INCREMENT PRIMARY KEY,
  fecha DATE NOT NULL,
  comentario TEXT NOT NULL,
  id_estudiante INT NOT NULL,
  id_usuario INT NOT NULL,
  id_curso INT,
  FOREIGN KEY (id_estudiante) REFERENCES estudiante(id_estudiante) ON UPDATE CASCADE,
  FOREIGN KEY (id_usuario) REFERENCES usuario(id_usuario) ON UPDATE CASCADE,
  FOREIGN KEY (id_curso) REFERENCES curso(id_curso) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE TABLE notificacion (
  id_notificacion INT AUTO_INCREMENT PRIMARY KEY,
  uuid_evento VARCHAR(36) NOT NULL,
  id_usuario_destino INT NOT NULL,
  tipo VARCHAR(30) NOT NULL,
  titulo VARCHAR(120) NOT NULL,
  mensaje VARCHAR(500) NOT NULL,
  fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  leida TINYINT(1) NOT NULL DEFAULT 0,
  UNIQUE (id_usuario_destino, uuid_evento),
  FOREIGN KEY (id_usuario_destino) REFERENCES usuario(id_usuario) ON DELETE CASCADE ON UPDATE CASCADE
);



-- cuenta cuantas faltas tiene cada estudiante por curso
CREATE VIEW vw_inasistencias AS
SELECT
  e.id_estudiante,
  e.codigo_estudiante,
  e.nombre,
  e.apellido,
  c.id_curso,
  c.nombre AS curso,
  COUNT(a.id_asistencia) AS cantidad_inasistencias
FROM estudiante e
JOIN asistencia a ON e.id_estudiante = a.id_estudiante
JOIN curso c ON a.id_curso = c.id_curso
WHERE a.estado = 'no asistio'
GROUP BY e.id_estudiante, e.codigo_estudiante, e.nombre, e.apellido, c.id_curso, c.nombre;

-- avisa si un estudiante tiene 3 o mas faltas
CREATE VIEW vw_alertas_inasistencia AS
SELECT
  id_estudiante,
  codigo_estudiante,
  nombre,
  apellido,
  id_curso,
  curso,
  cantidad_inasistencias,
  IF(cantidad_inasistencias >= 3, 'ALERTA', 'SIN ALERTA') AS estado_alerta
FROM vw_inasistencias
WHERE cantidad_inasistencias >= 3;

-- saca el porcentaje de asistencia
CREATE VIEW vw_porcentaje_asistencia AS
SELECT
  e.id_estudiante,
  e.codigo_estudiante,
  e.nombre,
  e.apellido,
  c.id_curso,
  c.nombre AS curso,
  COUNT(a.id_asistencia) AS total_registros,
  SUM(IF(a.estado = 'asistio', 1, 0)) AS asistencias,
  SUM(IF(a.estado = 'no asistio', 1, 0)) AS inasistencias,
  ROUND((SUM(IF(a.estado = 'asistio', 1, 0)) * 100.0) / NULLIF(COUNT(a.id_asistencia), 0), 2) AS porcentaje_asistencia
FROM estudiante e
JOIN asistencia a ON e.id_estudiante = a.id_estudiante
JOIN curso c ON a.id_curso = c.id_curso
GROUP BY e.id_estudiante, e.codigo_estudiante, e.nombre, e.apellido, c.id_curso, c.nombre;

-- ve si el estudiante subio o bajo su nota desde la primera evaluacion
CREATE VIEW vw_progreso_educativo AS
SELECT
  e.id_estudiante,
  e.codigo_estudiante,
  e.nombre,
  e.apellido,
  c.id_curso,
  c.nombre AS curso,
  inicial.fecha AS fecha_inicial,
  inicial.puntaje AS calificacion_inicial,
  actual.fecha AS fecha_actual,
  actual.puntaje AS calificacion_actual,
  ROUND(actual.puntaje - inicial.puntaje, 2) AS progreso
FROM estudiante e
JOIN curso c ON EXISTS (
  SELECT 1 FROM evaluacion ev WHERE ev.id_estudiante = e.id_estudiante AND ev.id_curso = c.id_curso
)
JOIN evaluacion inicial ON inicial.id_estudiante = e.id_estudiante AND inicial.id_curso = c.id_curso
JOIN evaluacion actual ON actual.id_estudiante = e.id_estudiante AND actual.id_curso = c.id_curso
WHERE NOT EXISTS (
  SELECT 1 FROM evaluacion anterior
  WHERE anterior.id_estudiante = inicial.id_estudiante AND anterior.id_curso = inicial.id_curso
  AND (anterior.fecha < inicial.fecha OR (anterior.fecha = inicial.fecha AND anterior.id_evaluacion < inicial.id_evaluacion))
)
AND NOT EXISTS (
  SELECT 1 FROM evaluacion posterior
  WHERE posterior.id_estudiante = actual.id_estudiante AND posterior.id_curso = actual.id_curso
  AND (posterior.fecha > actual.fecha OR (posterior.fecha = actual.fecha AND posterior.id_evaluacion > actual.id_evaluacion))
);