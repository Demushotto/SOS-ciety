-- Carga repetible para una base SOS_star recién restaurada.
-- Las cuentas usan hashes PBKDF2; contraseñas para la defensa en README.md.

INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Oscar','Bustamante Zurita','oscar.bustamante@estrellasenlacalle.org','pbkdf2-sha256$210000$4FyiwWU1YCYpg6OzSCAwEw==$lrg0uGpUL91NxQK3xHlmZVlQj/FhhOIYWN0uX0KaIos=','admin'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='oscar.bustamante@estrellasenlacalle.org');
UPDATE usuario SET rol='admin', contrasena='pbkdf2-sha256$210000$4FyiwWU1YCYpg6OzSCAwEw==$lrg0uGpUL91NxQK3xHlmZVlQj/FhhOIYWN0uX0KaIos=' WHERE correo='oscar.bustamante@estrellasenlacalle.org';

INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Lucía Fernanda','Paredes Rojas','lucia.paredes.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='lucia.paredes.demo@estrellasenlacalle.org');
INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Diego Marcelo','Rojas Alarcón','diego.rojas.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='diego.rojas.demo@estrellasenlacalle.org');
INSERT INTO usuario (uuid_usuario,nombre,apellido,correo,contrasena,rol)
SELECT UUID(),'Valeria Natalia','Flores Quispe','valeria.flores.demo@estrellasenlacalle.org','pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714=','docente'
WHERE NOT EXISTS (SELECT 1 FROM usuario WHERE correo='valeria.flores.demo@estrellasenlacalle.org');
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$sRHzHLUuvODcBwnSCXR4qA==$MrxdGiq8MPjnZopvWBl28MDKoXG7mLXBdBYBu0RGSZs=' WHERE correo='lucia.paredes.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$FfiaTT7/fYoszvphpObHwQ==$TnrCNqEy5ehZG6ZiIXumPe2K7o6+FYI3jWNCaDcqUFE=' WHERE correo='diego.rojas.demo@estrellasenlacalle.org';
UPDATE usuario SET contrasena='pbkdf2-sha256$210000$SfcoPWLIUyXDTV5b5PJsxA==$UK8HRiOzcH1hZ8lZx8TqlSGRMmP5StvL9fbdx+qT714=' WHERE correo='valeria.flores.demo@estrellasenlacalle.org';

INSERT INTO estudiante (codigo_estudiante,nombre,apellido,numero_contacto,direccion)
SELECT 'SOS-00001','Luis Fernando','Quispe Mamani','70010001','Zona Central' WHERE NOT EXISTS (SELECT 1 FROM estudiante WHERE codigo_estudiante='SOS-00001');
INSERT INTO estudiante (codigo_estudiante,nombre,apellido,numero_contacto,direccion)
SELECT 'SOS-00002','María Elena','Choquehuanca Flores','70010002','Villa Esperanza' WHERE NOT EXISTS (SELECT 1 FROM estudiante WHERE codigo_estudiante='SOS-00002');
INSERT INTO estudiante (codigo_estudiante,nombre,apellido,numero_contacto,direccion)
SELECT 'SOS-00003','José Miguel','Condori Huanca','70010003','Barrio Norte' WHERE NOT EXISTS (SELECT 1 FROM estudiante WHERE codigo_estudiante='SOS-00003');
INSERT INTO estudiante (codigo_estudiante,nombre,apellido,numero_contacto,direccion)
SELECT 'SOS-00004','Nayra Alejandra','Ticona Vargas','70010004','Villa Fátima' WHERE NOT EXISTS (SELECT 1 FROM estudiante WHERE codigo_estudiante='SOS-00004');
INSERT INTO estudiante (codigo_estudiante,nombre,apellido,numero_contacto,direccion)
SELECT 'SOS-00005','Juan Carlos','Colque Ramos','70010005','Plan 3000' WHERE NOT EXISTS (SELECT 1 FROM estudiante WHERE codigo_estudiante='SOS-00005');

INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Apoyo escolar y nivelación primaria',NULL,'Refuerzo en lectura, escritura y matemáticas.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Apoyo escolar y nivelación primaria');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de panadería y repostería',NULL,'Preparación de alimentos, pastelería e higiene.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de panadería y repostería');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de carpintería básica',NULL,'Herramientas, seguridad y proyectos manuales.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de carpintería básica');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de arte, pintura y muralismo',NULL,'Expresión artística y trabajo colaborativo.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de arte, pintura y muralismo');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de música: charango y guitarra',NULL,'Ritmo, práctica instrumental y ensamble.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de música: charango y guitarra');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Alfabetización digital y computación básica',NULL,'Uso seguro de herramientas digitales.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Alfabetización digital y computación básica');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de tejido y manualidades',NULL,'Técnicas textiles y creatividad.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de tejido y manualidades');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Fútbol y deporte recreativo',NULL,'Actividad física, convivencia y juego limpio.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Fútbol y deporte recreativo');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Taller de emprendimiento y habilidades para la vida',NULL,'Planificación, costos y habilidades de emprendimiento.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Taller de emprendimiento y habilidades para la vida');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Apoyo en humanidades',NULL,'Lectura, escritura, comunicación y acompañamiento académico.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Apoyo en humanidades');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Producción agrícola',NULL,'Huertos, cultivo sostenible y producción de alimentos.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Producción agrícola');
INSERT INTO curso (nombre,fecha,descripcion) SELECT 'Prevención y salud',NULL,'Autocuidado, prevención y hábitos saludables.' WHERE NOT EXISTS (SELECT 1 FROM curso WHERE nombre='Prevención y salud');

UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='lucia.paredes.demo@estrellasenlacalle.org') WHERE nombre IN ('Apoyo escolar y nivelación primaria','Taller de arte, pintura y muralismo','Apoyo en humanidades','Taller de carpintería básica');
UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='diego.rojas.demo@estrellasenlacalle.org') WHERE nombre IN ('Taller de panadería y repostería','Taller de música: charango y guitarra','Producción agrícola','Taller de tejido y manualidades');
UPDATE curso SET id_docente=(SELECT id_usuario FROM usuario WHERE correo='valeria.flores.demo@estrellasenlacalle.org') WHERE nombre IN ('Alfabetización digital y computación básica','Fútbol y deporte recreativo','Prevención y salud','Taller de emprendimiento y habilidades para la vida');

INSERT INTO actividad (nombre,descripcion,fecha,id_curso)
SELECT CONCAT('Clase demo: ',c.nombre),'Actividad de demostración para mostrar el historial del curso.','2026-11-04',c.id_curso
FROM curso c WHERE NOT EXISTS (SELECT 1 FROM actividad a WHERE a.id_curso=c.id_curso AND a.nombre=CONCAT('Clase demo: ',c.nombre));

INSERT INTO inscripciones (fecha_inscripcion,id_estudiante,id_curso)
SELECT '2026-10-01',e.id_estudiante,c.id_curso FROM estudiante e
CROSS JOIN curso c
WHERE e.codigo_estudiante IN ('SOS-00001','SOS-00002','SOS-00003','SOS-00004','SOS-00005')
AND c.nombre IN ('Apoyo escolar y nivelación primaria','Taller de panadería y repostería','Taller de música: charango y guitarra','Apoyo en humanidades','Producción agrícola','Prevención y salud')
AND NOT EXISTS (SELECT 1 FROM inscripciones i WHERE i.id_estudiante=e.id_estudiante AND i.id_curso=c.id_curso);

INSERT INTO asistencia (fecha,estado,id_estudiante,id_curso,id_actividad)
SELECT d.fecha,IF(MOD(i.id_estudiante+i.id_curso+DAYOFMONTH(d.fecha),5)=0,'no asistio','asistio'),i.id_estudiante,i.id_curso,
       (SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso)
FROM inscripciones i CROSS JOIN (SELECT DATE('2026-10-28') fecha UNION ALL SELECT '2026-11-04' UNION ALL SELECT '2026-11-11' UNION ALL SELECT '2026-11-18' UNION ALL SELECT '2026-11-25') d
WHERE i.id_estudiante IN (SELECT id_estudiante FROM estudiante WHERE codigo_estudiante LIKE 'SOS-0000%')
AND NOT EXISTS (SELECT 1 FROM asistencia x WHERE x.id_estudiante=i.id_estudiante AND x.id_curso=i.id_curso AND x.fecha=d.fecha);

INSERT INTO evaluacion (id_estudiante,id_curso,id_actividad,id_usuario,fecha,tipo_evaluacion,puntaje,puntaje_maximo,observacion)
SELECT i.id_estudiante,i.id_curso,(SELECT MIN(a.id_actividad) FROM actividad a WHERE a.id_curso=i.id_curso),COALESCE(c.id_docente,1),
       DATE_ADD('2026-11-03',INTERVAL MOD(i.id_estudiante+i.id_curso,10) DAY),'Seguimiento formativo - demo',70+MOD(i.id_estudiante*3+i.id_curso,31),100,'Evaluación de demostración para la defensa.'
FROM inscripciones i JOIN curso c ON c.id_curso=i.id_curso
WHERE i.id_estudiante IN (SELECT id_estudiante FROM estudiante WHERE codigo_estudiante LIKE 'SOS-0000%')
AND NOT EXISTS (SELECT 1 FROM evaluacion v WHERE v.id_estudiante=i.id_estudiante AND v.id_curso=i.id_curso AND v.tipo_evaluacion='Seguimiento formativo - demo');

INSERT INTO observacion (fecha,comentario,id_estudiante,id_usuario,id_curso)
SELECT '2026-11-10',CONCAT('Observación demo: seguimiento de participación en ',c.nombre,'.'),i.id_estudiante,COALESCE(c.id_docente,1),i.id_curso
FROM inscripciones i JOIN curso c ON c.id_curso=i.id_curso
WHERE i.id_estudiante IN (SELECT id_estudiante FROM estudiante WHERE codigo_estudiante LIKE 'SOS-0000%')
AND NOT EXISTS (SELECT 1 FROM observacion o WHERE o.id_estudiante=i.id_estudiante AND o.id_curso=i.id_curso AND o.comentario LIKE 'Observación demo:%');
